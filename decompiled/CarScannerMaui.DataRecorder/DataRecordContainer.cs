using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.SpeedTest;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;
using ZLinq;
using ZLinq.Linq;

namespace CarScannerMaui.DataRecorder;

internal class DataRecordContainer : IDataRecordContainer
{
	public int Version { get; set; }

	public string VIN { get; set; }

	public string CarName { get; set; }

	public string ConnectionProfile { get; set; }

	public string Device { get; set; }

	public DateTime TimeEnded { get; set; }

	public long TimeStartedTicks
	{
		get
		{
			return TimeStarted.Ticks;
		}
		set
		{
			TimeStarted = new DateTime(value);
		}
	}

	public DateTime TimeStarted { get; set; }

	public List<DataRecord> Records { get; private set; } = new List<DataRecord>();

	public List<DTCItemV2> DTCs { get; private set; } = new List<DTCItemV2>();

	public List<PointWithTime> Positions { get; private set; } = new List<PointWithTime>();

	public List<ProxySpeedTest> SpeedTests { get; private set; } = new List<ProxySpeedTest>();

	public bool HasDTC => DTCs.Count > 0;

	public bool HasSpeedTests => SpeedTests.Count > 0;

	public string Filename { get; private set; }

	public string Title => Path.GetFileNameWithoutExtension(Filename);

	public bool HasGeolocationData { get; private set; }

	public static DataRecordContainer LoadFromFile(string filepath, bool readOnlyTitle, bool roundValues)
	{
		DataRecordContainer dataRecordContainer = null;
		using (FileStream input = File.Open(filepath, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8);
			if (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
			{
				if (binaryReader.ReadString() != "CARSCANNERRECORD")
				{
					throw new Exception("Wrong file format");
				}
				binaryReader.ReadInt32();
				_ = 2;
				dataRecordContainer = ReadVersion2(binaryReader, readOnlyTitle);
				SetTimeEnded(dataRecordContainer);
				dataRecordContainer.Filename = filepath;
				if (roundValues)
				{
					RoundValues(dataRecordContainer);
				}
				return dataRecordContainer;
			}
		}
		throw new Exception("Error reading data record file");
	}

	public static void RemoveNaNs(IDataRecordContainer drc)
	{
		if (!SharedSettings.Current.AndroidChartRenderingSafeMode)
		{
			return;
		}
		foreach (DataRecord record in drc.Records)
		{
			record.Elements.RemoveAll((DataRecordElement dataRecordElement) => !double.IsFinite(dataRecordElement.Value));
		}
	}

	private static void SetTimeEnded(DataRecordContainer drc)
	{
		double num = 0.0;
		foreach (DataRecord record in drc.Records)
		{
			if (record.Elements.Count > 0 && num < record.Elements[record.Elements.Count - 1].SecondsAdded)
			{
				num = record.Elements[record.Elements.Count - 1].SecondsAdded;
			}
		}
		if (!SharedSettings.Current.AndroidChartRenderingSafeMode)
		{
			foreach (DataRecord record2 in drc.Records)
			{
				record2.Elements.Add(new DataRecordElement(double.NaN, num));
			}
		}
		drc.TimeEnded = new DateTime((new TimeSpan(drc.TimeStarted.Ticks) + TimeSpan.FromSeconds(num)).Ticks);
	}

	private static DataRecordContainer ReadVersion2(BinaryReader br, bool readOnlyTitle)
	{
		DataRecordContainer dataRecordContainer = new DataRecordContainer();
		bool androidChartRenderingSafeMode = SharedSettings.Current.AndroidChartRenderingSafeMode;
		dataRecordContainer.Version = 2;
		dataRecordContainer.VIN = br.ReadString();
		dataRecordContainer.CarName = br.ReadString();
		dataRecordContainer.ConnectionProfile = br.ReadString();
		dataRecordContainer.Device = br.ReadString();
		dataRecordContainer.TimeStartedTicks = br.ReadInt64();
		dataRecordContainer.HasGeolocationData = false;
		PointWithTime pointWithTime = PointWithTime.Zero;
		Dictionary<int, DataRecord> dictionary = new Dictionary<int, DataRecord>();
		if (readOnlyTitle)
		{
			return dataRecordContainer;
		}
		try
		{
			int num = SharedSettings.Current.DataRecordLineSplitterTime;
			if (num == 0)
			{
				num = int.MaxValue;
			}
			while (br.BaseStream.Position < br.BaseStream.Length)
			{
				switch (br.ReadInt32())
				{
				case 13984144:
				{
					DataRecord dataRecord = new DataRecord();
					dataRecord.PID_Id = br.ReadInt32();
					dataRecord.Name = br.ReadString();
					dataRecord.ShortName = br.ReadString();
					dataRecord.Units = (UnitsHelper.Units)br.ReadInt32();
					if (!SharedSettings.Current.AndroidChartRenderingSafeMode)
					{
						dataRecord.Elements.Add(new DataRecordElement(double.NaN, dataRecordContainer.TimeStarted.TimeOfDay.TotalSeconds));
					}
					dataRecordContainer.Records.Add(dataRecord);
					dictionary[dataRecord.PID_Id] = dataRecord;
					break;
				}
				case 19350352:
				{
					double value3 = br.ReadDouble();
					int key = br.ReadInt32();
					double value4 = br.ReadDouble();
					if (androidChartRenderingSafeMode && !double.IsFinite(value4))
					{
						break;
					}
					DataRecord dataRecord2 = dictionary[key];
					TimeSpan timeSpan = dataRecordContainer.TimeStarted.TimeOfDay + TimeSpan.FromSeconds(value3);
					if (dataRecord2 == null)
					{
						break;
					}
					DataRecordElement dataRecordElement = new DataRecordElement(value4, timeSpan.TotalSeconds);
					if (!pointWithTime.IsEmpty)
					{
						dataRecordElement.Position = pointWithTime.ToPoint();
					}
					if (dataRecord2.Elements.Count > 1 && num > 0 && !SharedSettings.Current.AndroidChartRenderingSafeMode)
					{
						DataRecordElement dataRecordElement2 = dataRecord2.Elements[dataRecord2.Elements.Count - 1];
						DataRecordElement dataRecordElement3 = dataRecord2.Elements[dataRecord2.Elements.Count - 2];
						if (double.IsFinite(dataRecordElement.Value) && double.IsFinite(dataRecordElement2.Value) && dataRecordElement.SecondsAdded - dataRecordElement2.SecondsAdded > (double)num)
						{
							if (!double.IsFinite(dataRecordElement3.Value))
							{
								DataRecordElement item3 = new DataRecordElement(dataRecordElement2.Value, dataRecordElement2.SecondsAdded - 0.01);
								dataRecord2.Elements.Add(item3);
							}
							DataRecordElement dataRecordElement4 = new DataRecordElement(double.NaN, dataRecordElement2.SecondsAdded + 0.0001);
							dataRecordElement4.Position = dataRecordElement2.Position;
							DataRecordElement dataRecordElement5 = new DataRecordElement(double.NaN, dataRecordElement.SecondsAdded - 0.0001);
							dataRecordElement5.Position = dataRecordElement.Position;
							dataRecord2.Elements.Add(dataRecordElement4);
							dataRecord2.Elements.Add(dataRecordElement5);
						}
					}
					dataRecord2.Elements.Add(dataRecordElement);
					break;
				}
				case 383857192:
				{
					br.ReadInt64();
					string value2 = br.ReadString();
					try
					{
						DTCItemV2 item2 = JsonConvert.DeserializeObject<DTCItemV2>(value2);
						dataRecordContainer.DTCs.Add(item2);
					}
					catch (Exception)
					{
					}
					break;
				}
				case 527891292:
				{
					double num2 = br.ReadDouble();
					double num3 = br.ReadDouble();
					double num4 = br.ReadDouble();
					PointWithTime pointWithTime2 = new PointWithTime(num3, num4, dataRecordContainer.TimeStarted.TimeOfDay.TotalSeconds + num2);
					dataRecordContainer.Positions.Add(pointWithTime2);
					pointWithTime = pointWithTime2;
					Point position = pointWithTime.ToPoint();
					if (dataRecordContainer.HasGeolocationData)
					{
						break;
					}
					dataRecordContainer.HasGeolocationData = true;
					foreach (DataRecord record in dataRecordContainer.Records)
					{
						foreach (DataRecordElement element in record.Elements)
						{
							element.Position = position;
						}
					}
					break;
				}
				case 59201502:
				{
					br.ReadDouble();
					string value = br.ReadString();
					try
					{
						ProxySpeedTest item = JsonConvert.DeserializeObject<ProxySpeedTest>(value);
						dataRecordContainer.SpeedTests.Add(item);
					}
					catch (Exception)
					{
					}
					break;
				}
				}
			}
		}
		catch (Exception)
		{
		}
		List<DataRecord> records = (from dataRecord3 in dataRecordContainer.Records.AsValueEnumerable()
			where dataRecord3.Elements.Any((DataRecordElement el) => double.IsFinite(el.Value))
			orderby dataRecord3.Name
			select dataRecord3).ToList<OrderBy<ListWhere<DataRecord>, DataRecord, string>, DataRecord>();
		dataRecordContainer.Records = records;
		return dataRecordContainer;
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

	public static void RoundValues(IDataRecordContainer container)
	{
		foreach (DataRecord record in container.Records)
		{
			double num = double.PositiveInfinity;
			double num2 = double.NegativeInfinity;
			foreach (DataRecordElement element in record.Elements)
			{
				if (double.IsFinite(element.Value))
				{
					if (element.Value < num)
					{
						num = element.Value;
					}
					if (element.Value > num2)
					{
						num2 = element.Value;
					}
				}
			}
			if (!double.IsFinite(num) || !double.IsFinite(num2))
			{
				continue;
			}
			int digits = ComputeRoundingDigits(num, num2);
			foreach (DataRecordElement element2 in record.Elements)
			{
				if (double.IsFinite(element2.Value))
				{
					element2.Value = Math.Round(element2.Value, digits);
				}
			}
		}
	}

	private static int ComputeRoundingDigits(double min, double max)
	{
		double num = Math.Abs(max - min);
		if (num <= 0.0 || double.IsNaN(num) || double.IsInfinity(num))
		{
			return 3;
		}
		double num2 = Math.Floor(Math.Log10(num));
		return Math.Clamp((int)(2.0 - num2), 0, 6);
	}
}
