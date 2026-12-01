using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.SpeedTest;
using Newtonsoft.Json;

namespace CarScannerMaui.DataRecorder;

public class DataRecorder : IDataRecordContainer
{
	private enum DataIds : byte
	{
		None,
		RecorderStart,
		RecorderEnd,
		VIN,
		TimeStarted,
		TimeEnded,
		ConnectionProfile,
		Device,
		RecordsStart,
		RecordsEnd,
		RecordStart,
		RecordEnd,
		PID_Id,
		Name,
		ShortName,
		Units,
		ElementsStart,
		ElementsEnd,
		ElementStart,
		ElementEnd,
		Value,
		Seconds,
		BINVersion
	}

	private bool isRecording;

	public string Title => Path.GetFileNameWithoutExtension(Filename);

	public string VIN { get; set; }

	public DateTime TimeStarted { get; set; }

	public string ConnectionProfile { get; set; }

	public string CarName { get; set; }

	public string Device { get; set; }

	public DateTime TimeEnded { get; set; }

	private ConcurrentBag<DataRecord> _Records { get; set; }

	public List<DTCItemV2> DTCs { get; private set; } = new List<DTCItemV2>(0);

	public List<DataRecord> Records { get; set; }

	[JsonIgnore]
	public string DateTimeString
	{
		get
		{
			InlineArray4<object> buffer = default;
			buffer[0] = TimeStarted.ToShortDateString();
			buffer[1] = TimeStarted.ToShortTimeString();
			buffer[2] = TimeEnded.ToShortDateString();
			buffer[3] = TimeEnded.ToShortTimeString();
			return string.Format("{0} {1} - {2} {3}", (ReadOnlySpan<object?>)buffer);
		}
	}

	[JsonIgnore]
	public string Filename { get; set; }

	public bool HasDTC => false;

	public List<ProxySpeedTest> SpeedTests => new List<ProxySpeedTest>(0);

	public bool HasSpeedTests => false;

	public bool HasGeolocationData => false;

	public List<PointWithTime> Positions => new List<PointWithTime>(0);

	public DataRecorder()
	{
		_Records = new ConcurrentBag<DataRecord>();
		Records = new List<DataRecord>();
	}

	public void Synchronize()
	{
		_Records = new ConcurrentBag<DataRecord>(Records);
	}

	private string GetDefaultFilename()
	{
		return TimeStarted.ToString("yyyy-MM-dd HH-mm-ss", CultureInfo.InvariantCulture);
	}

	public void Load()
	{
		throw new NotImplementedException();
	}

	public void Record(IPIDFloatValue pid, double TimeStampSeconds)
	{
		if (!isRecording)
		{
			return;
		}
		double value = pid.Value;
		int id = pid.Id;
		if (double.IsInfinity(value))
		{
			return;
		}
		DataRecord dataRecord = null;
		foreach (DataRecord record in _Records)
		{
			if (record.PID_Id == id)
			{
				dataRecord = record;
				break;
			}
		}
		if (dataRecord == null)
		{
			dataRecord = new DataRecord
			{
				Name = pid.Name,
				ShortName = pid.ShortName,
				PID_Id = pid.Id,
				Units = pid.Units
			};
			if (!SharedSettings.Current.AndroidChartRenderingSafeMode)
			{
				dataRecord.AddElement(double.NaN, 0.0);
			}
			_Records.Add(dataRecord);
		}
		dataRecord.AddElement(pid.Value, TimeStampSeconds);
	}

	private bool HasData()
	{
		if (_Records != null && _Records.Count == 0)
		{
			foreach (DataRecord record in _Records)
			{
				if (record.Elements.Count > 0)
				{
					return true;
				}
			}
		}
		if (DTCs != null && DTCs.Count > 0)
		{
			return true;
		}
		if (SpeedTests != null && SpeedTests.Count > 0)
		{
			return true;
		}
		return false;
	}

	public void Save()
	{
		if (!HasData())
		{
			return;
		}
		double totalSeconds = App.OBDReader.stopwatch.Elapsed.TotalSeconds;
		foreach (DataRecord record in _Records)
		{
			record.AddElement(double.NaN, totalSeconds);
		}
		SaveBin();
	}

	private void SaveBin()
	{
		try
		{
			using FileStream output = File.Open(Path.Combine(FileSystemHelper.LocalStoragePath, Filename + ".brc"), FileMode.Create);
			using BinaryWriter writer = new BinaryWriter(output, Encoding.UTF8);
			WriteRecorder(this, writer);
		}
		catch (Exception)
		{
		}
	}

	private async Task SaveJson()
	{
		using FileStream stream = File.Open(Path.Combine(FileSystemHelper.LocalStoragePath, Filename + ".rec"), FileMode.Create);
		using StreamWriter textWriter = new StreamWriter(stream);
		using JsonTextWriter jsonTextWriter = new JsonTextWriter(textWriter);
		jsonTextWriter.Culture = CultureInfo.InvariantCulture;
		WriteToStreamDataRecorder(jsonTextWriter);
	}

	public void Start(string VIN)
	{
		Filename = GetDefaultFilename();
		TimeStarted = DateTimeNowHelper.NowSafe;
		this.VIN = VIN;
		ConnectionProfile = SharedSettings.Current.BrandAndProfile;
		switch (SharedSettings.Current.ConnectionType)
		{
		case ConnectionTypes.WiFi:
			Device = "Wi-Fi " + SharedSettings.Current.WiFiServer + ":" + SharedSettings.Current.WiFiPort;
			break;
		case ConnectionTypes.BluetoothLE:
			Device = "BTLE " + SharedSettings.Current.BTLEDeviceName;
			break;
		}
		isRecording = true;
	}

	public void Stop()
	{
		TimeEnded = DateTimeNowHelper.NowSafe;
		isRecording = false;
	}

	public static void AdaptToNewUnits(IDataRecordContainer recorder)
	{
		for (int num = 0; num < recorder.Records.Count; num++)
		{
			UnitsHelper.Units units = recorder.Records[num].Units;
			int pID_Id = recorder.Records[num].PID_Id;
			PIDOverride value = null;
			UnitsHelper.Units units2 = UnitsHelper.Units.None;
			if (PIDOverrideDictionary.Instance.TryGetValue(pID_Id, out value) && value.Unit != UnitsHelper.Units.None)
			{
				units2 = value.Unit;
				recorder.Records[num].Units = units2;
			}
			for (int num2 = 0; num2 < recorder.Records[num].Elements.Count; num2++)
			{
				double value2 = recorder.Records[num].Elements[num2].Value;
				if (!double.IsInfinity(value2))
				{
					double value3 = ((units2 != UnitsHelper.Units.None) ? UnitsHelper.Convert(value2, units, units2) : UnitsHelper.GetValue(value2, units));
					if (double.IsInfinity(value3))
					{
						recorder.Records[num].Elements[num2].Value = double.NaN;
					}
					else
					{
						recorder.Records[num].Elements[num2].Value = value3;
					}
				}
				else
				{
					recorder.Records[num].Elements[num2].Value = double.NaN;
				}
			}
		}
	}

	public void WriteToStreamDataRecorder(JsonTextWriter writer)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("VIN");
		writer.WriteValue(VIN);
		writer.WritePropertyName("TimeStarted");
		writer.WriteValue(TimeStarted);
		writer.WritePropertyName("ConnectionProfile");
		writer.WriteValue(ConnectionProfile);
		writer.WritePropertyName("Device");
		writer.WriteValue(Device);
		writer.WritePropertyName("TimeEnded");
		writer.WriteValue(TimeEnded);
		writer.WritePropertyName("Records");
		writer.WriteStartArray();
		foreach (DataRecord record in _Records)
		{
			record.WriteToStreamDataRecord(writer);
		}
		writer.WriteEndArray();
		writer.WriteEndObject();
	}

	private static void WriteRecorder(DataRecorder recorder, BinaryWriter writer)
	{
		Write(writer, DataIds.BINVersion, 1);
		writer.Write((byte)1);
		Write(writer, DataIds.VIN, recorder.VIN);
		Write(writer, DataIds.TimeStarted, recorder.TimeStarted.Ticks);
		Write(writer, DataIds.TimeEnded, recorder.TimeEnded.Ticks);
		Write(writer, DataIds.ConnectionProfile, recorder.ConnectionProfile);
		Write(writer, DataIds.Device, recorder.Device);
		Write(writer, DataIds.RecordsStart, recorder._Records.Count);
		foreach (DataRecord record in recorder._Records)
		{
			WriteRecord(record, writer);
		}
		writer.Write((byte)9);
		writer.Write((byte)2);
	}

	private static void WriteRecord(DataRecord rec, BinaryWriter writer)
	{
		writer.Write((byte)10);
		Write(writer, DataIds.PID_Id, rec.PID_Id);
		Write(writer, DataIds.Name, rec.Name);
		Write(writer, DataIds.ShortName, rec.ShortName);
		Write(writer, DataIds.Units, rec.Units);
		Write(writer, DataIds.ElementsStart, rec.Elements.Count);
		foreach (DataRecordElement element in rec.Elements)
		{
			WriteElement(element, writer);
		}
		writer.Write((byte)17);
		writer.Write((byte)11);
	}

	private static void WriteElement(DataRecordElement element, BinaryWriter writer)
	{
		writer.Write(element.Value);
		writer.Write(element.SecondsAdded);
	}

	public static DataRecorder LoadFromFile(string fileName, bool roundValues)
	{
		try
		{
			using FileStream fstream = File.Open(fileName, FileMode.Open, FileAccess.Read);
			DataRecorder dataRecorder = LoadFromStream(fstream);
			dataRecorder.Filename = fileName;
			if (roundValues)
			{
				DataRecordContainer.RoundValues(dataRecorder);
			}
			return dataRecorder;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static DataRecorder LoadFromStream(Stream fstream, bool keepOpen = false)
	{
		using BinaryReader binaryReader = new BinaryReader(fstream, Encoding.UTF8, keepOpen);
		if (binaryReader.ReadByte() == 22)
		{
			binaryReader.ReadInt32();
			_ = 1;
			return ReadRecorder(binaryReader);
		}
		return null;
	}

	private static DataRecorder ReadRecorder(BinaryReader br)
	{
		DataRecorder dataRecorder = new DataRecorder();
		DataIds dataIds = DataIds.None;
		do
		{
			dataIds = (DataIds)br.ReadByte();
			switch (dataIds)
			{
			case DataIds.VIN:
				dataRecorder.VIN = br.ReadString();
				break;
			case DataIds.ConnectionProfile:
				dataRecorder.ConnectionProfile = br.ReadString();
				break;
			case DataIds.Device:
				dataRecorder.Device = br.ReadString();
				break;
			case DataIds.TimeStarted:
				dataRecorder.TimeStarted = new DateTime(br.ReadInt64());
				break;
			case DataIds.TimeEnded:
				dataRecorder.TimeEnded = new DateTime(br.ReadInt64());
				break;
			case DataIds.RecordsStart:
			{
				br.ReadInt32();
				DataIds dataIds2 = DataIds.None;
				do
				{
					dataIds2 = (DataIds)br.ReadByte();
					if (dataIds2 != DataIds.RecordStart)
					{
						break;
					}
					DataRecord dataRecord = ReadRecord(br);
					if (dataRecord.Elements.Count != Enumerable.Count(dataRecord.Elements, (DataRecordElement dataRecordElement) => !double.IsFinite(dataRecordElement.Value)))
					{
						dataRecorder.Records.Add(dataRecord);
					}
				}
				while (dataIds2 == DataIds.RecordStart);
				break;
			}
			}
		}
		while (dataIds != DataIds.RecorderEnd || br.BaseStream.Position < br.BaseStream.Length);
		dataRecorder.Records = dataRecorder.Records.OrderBy((DataRecord dataRecord2) => dataRecord2.Name).ToList();
		dataRecorder.Synchronize();
		double totalSeconds = dataRecorder.TimeStarted.TimeOfDay.TotalSeconds;
		foreach (DataRecord record in dataRecorder.Records)
		{
			foreach (DataRecordElement element in record.Elements)
			{
				element.SecondsAdded += totalSeconds;
			}
		}
		return dataRecorder;
	}

	private static DataRecord ReadRecord(BinaryReader br)
	{
		bool androidChartRenderingSafeMode = SharedSettings.Current.AndroidChartRenderingSafeMode;
		DataRecord dataRecord = new DataRecord();
		DataIds dataIds = DataIds.None;
		do
		{
			dataIds = (DataIds)br.ReadByte();
			switch (dataIds)
			{
			case DataIds.PID_Id:
				dataRecord.PID_Id = br.ReadInt32();
				break;
			case DataIds.Name:
				dataRecord.Name = br.ReadString();
				break;
			case DataIds.ShortName:
				dataRecord.ShortName = br.ReadString();
				break;
			case DataIds.Units:
				dataRecord.Units = (UnitsHelper.Units)br.ReadInt32();
				break;
			case DataIds.ElementsStart:
			{
				int num = br.ReadInt32();
				for (int num2 = 0; num2 < num; num2++)
				{
					DataRecordElement dataRecordElement = ReadElement(br);
					if ((!androidChartRenderingSafeMode || double.IsFinite(dataRecordElement.Value)) && !double.IsInfinity(dataRecordElement.Value))
					{
						dataRecord.Elements.Add(dataRecordElement);
					}
				}
				break;
			}
			}
		}
		while (dataIds != DataIds.RecordEnd || br.BaseStream.Position == br.BaseStream.Length);
		return dataRecord;
	}

	private static DataRecordElement ReadElement(BinaryReader br)
	{
		return new DataRecordElement
		{
			Value = br.ReadDouble(),
			SecondsAdded = br.ReadDouble()
		};
	}

	private static void Write(BinaryWriter writer, DataIds id, long value)
	{
		writer.Write((byte)id);
		writer.Write(value);
	}

	private static void Write(BinaryWriter writer, DataIds id, double value)
	{
		writer.Write((byte)id);
		writer.Write(value);
	}

	private static void Write(BinaryWriter writer, DataIds id, int value)
	{
		writer.Write((byte)id);
		writer.Write(value);
	}

	private static void Write(BinaryWriter writer, DataIds id, string value)
	{
		writer.Write((byte)id);
		if (string.IsNullOrEmpty(value))
		{
			writer.Write("");
		}
		else
		{
			writer.Write(value);
		}
	}

	private static void Write(BinaryWriter writer, DataIds id, byte value)
	{
		writer.Write((byte)id);
		writer.Write(value);
	}

	private static void Write(BinaryWriter writer, DataIds id, UnitsHelper.Units value)
	{
		writer.Write((byte)id);
		writer.Write((int)value);
	}

	public void AlignByTime(double alignmentStepSeconds)
	{
		if (Records == null || alignmentStepSeconds <= 0.0)
		{
			return;
		}
		foreach (DataRecord record in Records)
		{
			if (record?.Elements == null)
			{
				continue;
			}
			foreach (DataRecordElement element in record.Elements)
			{
				double num = Math.Round(element.SecondsAdded / alignmentStepSeconds, MidpointRounding.AwayFromZero);
				element.SecondsAdded = num * alignmentStepSeconds;
				element.SecondsAdded = Math.Round(element.SecondsAdded, 6);
			}
		}
	}
}
