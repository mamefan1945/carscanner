using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.DataRecorder;

public static class Brc2CsvConverter
{
	private class CSVRecord
	{
		public double Seconds;

		public string Name;

		public double Value;

		public string Units;

		public double Latitude;

		public double Longtitude;
	}

	public static async void RemoveTemporaryCSV()
	{
		try
		{
			string localFilePath = FileSystemHelper.GetLocalFilePath("csv");
			if (Directory.Exists(localFilePath))
			{
				string[] files = Directory.GetFiles(localFilePath);
				foreach (string path in files)
				{
					try
					{
						File.Delete(path);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			string cacheFilePath = FileSystemHelper.GetCacheFilePath("exported_records.zip");
			if (File.Exists(cacheFilePath))
			{
				File.Delete(cacheFilePath);
			}
		}
		catch
		{
		}
	}

	public static string Convert(IDataRecordContainer recorder, string input_name, IProgress<int> progress, CSVFormatVersion format_version)
	{
		string localFilePath = FileSystemHelper.GetLocalFilePath("csv");
		if (!Directory.Exists(localFilePath))
		{
			Directory.CreateDirectory(localFilePath);
		}
		string text = Path.Combine(localFilePath, input_name + ".csv");
		try
		{
			using (FileStream fileStream = File.Open(text, FileMode.Create))
			{
				using BufferedStream bufferedStream = new BufferedStream(fileStream, 262144);
				using StreamWriter sw = new StreamWriter(bufferedStream);
				switch (format_version)
				{
				case CSVFormatVersion.V1_Vertical:
					WriteV1(recorder, sw, progress);
					break;
				case CSVFormatVersion.V2_Horizontal:
					WriteV2(recorder, sw, progress);
					break;
				case CSVFormatVersion.V3_HorizontalFillLastValue:
					WriteV3_Fill(recorder, sw, progress);
					break;
				}
				bufferedStream.Flush();
				fileStream.Flush();
			}
			return text;
		}
		catch (Exception ex)
		{
			return "ERROR!\n" + ex.ToString();
		}
	}

	private static void WriteV1(IDataRecordContainer recorder, StreamWriter sw, IProgress<int> progress)
	{
		sw.Write(GetQuotedString("SECONDS"));
		sw.Write(";");
		sw.Write(GetQuotedString("PID"));
		sw.Write(";");
		sw.Write(GetQuotedString("VALUE"));
		sw.Write(";");
		sw.Write(GetQuotedString("UNITS"));
		sw.Write(";");
		if (recorder.HasGeolocationData)
		{
			sw.Write(GetQuotedString("LATITUDE"));
			sw.Write(";");
			sw.Write(GetQuotedString("LONGTITUDE"));
			sw.Write(";");
		}
		sw.WriteLine();
		List<CSVRecord> cSVRecordsFromRecorder = GetCSVRecordsFromRecorder(recorder);
		long num = cSVRecordsFromRecorder.LongCount();
		long num2 = 0L;
		foreach (CSVRecord item in cSVRecordsFromRecorder)
		{
			num2++;
			if (double.IsFinite(item.Value))
			{
				sw.Write(GetQuotedString(item.Seconds.ToString(CultureInfo.InvariantCulture.NumberFormat)));
				sw.Write(";");
				sw.Write(GetQuotedString(item.Name));
				sw.Write(";");
				sw.Write(GetQuotedString(item.Value.ToString(CultureInfo.InvariantCulture.NumberFormat)));
				sw.Write(";");
				sw.Write(GetQuotedString(item.Units));
				sw.Write(";");
				if (recorder.HasGeolocationData)
				{
					sw.Write(GetQuotedString(item.Latitude.ToString(CultureInfo.InvariantCulture.NumberFormat)));
					sw.Write(";");
					sw.Write(GetQuotedString(item.Longtitude.ToString(CultureInfo.InvariantCulture.NumberFormat)));
					sw.Write(";");
				}
				sw.Write('\r');
				sw.Write('\n');
				if (num2 % 500 == 0L)
				{
					long num3 = num2 * 100 / num;
					progress?.Report((int)num3);
				}
			}
		}
	}

	private static string GetQuotedString(string s)
	{
		return "\"" + s + "\"";
	}

	private static List<CSVRecord> GetCSVRecordsFromRecorder(IDataRecordContainer recorder)
	{
		List<CSVRecord> list = new List<CSVRecord>();
		foreach (DataRecord record in recorder.Records)
		{
			foreach (DataRecordElement element in record.Elements)
			{
				if (!double.IsNaN(element.Value) && !double.IsInfinity(element.Value))
				{
					CSVRecord item = new CSVRecord
					{
						Seconds = element.SecondsAdded,
						Value = UnitsHelper.GetValue(element.Value, record.Units),
						Units = UnitsHelper.GetCaption(record.Units),
						Name = record.Name,
						Latitude = element.Position.X,
						Longtitude = element.Position.Y
					};
					list.Add(item);
				}
			}
		}
		return list.OrderBy((CSVRecord cSVRecord) => cSVRecord.Seconds).ToList();
	}

	private static void WriteV3_Fill(IDataRecordContainer recorder, StreamWriter sw, IProgress<int> progress)
	{
		new Dictionary<int, int>();
		HashSet<double> hashSet = new HashSet<double>(2048);
		int num = recorder.Records.Count + 1;
		if (recorder.HasGeolocationData)
		{
			num = recorder.Records.Count + 3;
		}
		string[] array = new string[num];
		if (recorder.HasGeolocationData)
		{
			array[^1] = "Longtitude";
			array[^2] = "Latitude";
		}
		int row_longtitude = array.Length - 1;
		int row_latitude = array.Length - 2;
		array[0] = "time";
		for (int num2 = 0; num2 < recorder.Records.Count; num2++)
		{
			array[num2 + 1] = $"\"{recorder.Records[num2].Name} ({UnitsHelper.GetCaption(recorder.Records[num2].Units)})\"";
			foreach (DataRecordElement element in recorder.Records[num2].Elements)
			{
				if (double.IsFinite(element.Value))
				{
					hashSet.Add(element.SecondsAdded);
				}
			}
		}
		WriteLineV2(array, sw);
		double[] array2 = hashSet.OrderBy((double result) => result).ToArray();
		Dictionary<double, string> dictionary = new Dictionary<double, string>(array2.Length);
		double[] array3 = array2;
		foreach (double num4 in array3)
		{
			string value = recorder.TimeStarted.Date.AddSeconds(num4).ToString("HH:mm:ss.fff");
			dictionary.Add(num4, value);
		}
		Parallel.ForEach(recorder.Records, (DataRecord dataRecord) =>
		{
			for (int num7 = 0; num7 < dataRecord.Elements.Count; num7++)
			{
				DataRecordElement dataRecordElement = dataRecord.Elements[num7];
				dataRecordElement.Value = UnitsHelper.GetValue(dataRecord.Elements[num7].Value, dataRecord.Units);
				dataRecord.Elements[num7] = dataRecordElement;
			}
		});
		int[] skips = new int[recorder.Records.Count];
		string[] lastValues = new string[recorder.Records.Count];
		for (int num5 = 0; num5 < lastValues.Length; num5++)
		{
			lastValues[num5] = "";
		}
		for (int num6 = 0; num6 < array2.Length; num6++)
		{
			double time = array2[num6];
			string[] line = new string[num];
			line[0] = dictionary[time];
			Parallel.For(1, recorder.Records.Count + 1, (int num7) =>
			{
				DataRecord dataRecord = recorder.Records[num7 - 1];
				int num8 = FastFindElement(dataRecord.Elements, skips[num7 - 1], time);
				if (num8 >= 0)
				{
					DataRecordElement dataRecordElement = dataRecord.Elements[num8];
					skips[num7 - 1] = num8;
					double value3 = dataRecordElement.Value;
					if (double.IsFinite(value3))
					{
						line[num7] = value3.ToString(CultureInfo.InvariantCulture.NumberFormat);
						lastValues[num7 - 1] = line[num7];
						if (recorder.HasGeolocationData)
						{
							if (!dataRecordElement.Position.IsEmpty)
							{
								line[row_latitude] = dataRecordElement.Position.X.ToString(CultureInfo.InvariantCulture.NumberFormat);
								line[row_longtitude] = dataRecordElement.Position.Y.ToString(CultureInfo.InvariantCulture.NumberFormat);
							}
							else
							{
								line[row_latitude] = "";
								line[row_longtitude] = "";
							}
						}
					}
					else
					{
						line[num7] = lastValues[num7 - 1];
					}
				}
				else
				{
					line[num7] = lastValues[num7 - 1];
				}
			});
			WriteLineV2(line, sw);
			if (num6 % 500 == 0)
			{
				int value2 = num6 * 100 / array2.Length;
				progress?.Report(value2);
			}
		}
	}

	private static void WriteV2(IDataRecordContainer recorder, StreamWriter sw, IProgress<int> progress)
	{
		new Dictionary<int, int>();
		HashSet<double> hashSet = new HashSet<double>(2048);
		int num = recorder.Records.Count + 1;
		if (recorder.HasGeolocationData)
		{
			num = recorder.Records.Count + 3;
		}
		string[] array = new string[num];
		if (recorder.HasGeolocationData)
		{
			array[^1] = "Longtitude";
			array[^2] = "Latitude";
		}
		int row_longtitude = array.Length - 1;
		int row_latitude = array.Length - 2;
		array[0] = "time";
		for (int num2 = 0; num2 < recorder.Records.Count; num2++)
		{
			array[num2 + 1] = $"\"{recorder.Records[num2].Name} ({UnitsHelper.GetCaption(recorder.Records[num2].Units)})\"";
			foreach (DataRecordElement element in recorder.Records[num2].Elements)
			{
				if (double.IsFinite(element.Value))
				{
					hashSet.Add(element.SecondsAdded);
				}
			}
		}
		WriteLineV2(array, sw);
		double[] array2 = hashSet.OrderBy((double result) => result).ToArray();
		Dictionary<double, string> dictionary = new Dictionary<double, string>(array2.Length);
		double[] array3 = array2;
		foreach (double num4 in array3)
		{
			string value = recorder.TimeStarted.Date.AddSeconds(num4).ToString("HH:mm:ss.fff");
			dictionary.Add(num4, value);
		}
		Parallel.ForEach(recorder.Records, (DataRecord dataRecord) =>
		{
			for (int num6 = 0; num6 < dataRecord.Elements.Count; num6++)
			{
				DataRecordElement dataRecordElement = dataRecord.Elements[num6];
				dataRecordElement.Value = UnitsHelper.GetValue(dataRecord.Elements[num6].Value, dataRecord.Units);
				dataRecord.Elements[num6] = dataRecordElement;
			}
		});
		int[] skips = new int[recorder.Records.Count];
		for (int num5 = 0; num5 < array2.Length; num5++)
		{
			double time = array2[num5];
			string[] line = new string[num];
			line[0] = dictionary[time];
			Parallel.For(1, recorder.Records.Count + 1, (int num6) =>
			{
				DataRecord dataRecord = recorder.Records[num6 - 1];
				int num7 = FastFindElement(dataRecord.Elements, skips[num6 - 1], time);
				if (num7 >= 0)
				{
					DataRecordElement dataRecordElement = dataRecord.Elements[num7];
					skips[num6 - 1] = num7;
					double value3 = dataRecordElement.Value;
					if (double.IsFinite(value3))
					{
						line[num6] = value3.ToString(CultureInfo.InvariantCulture.NumberFormat);
						if (recorder.HasGeolocationData)
						{
							if (!dataRecordElement.Position.IsEmpty)
							{
								line[row_latitude] = dataRecordElement.Position.X.ToString(CultureInfo.InvariantCulture.NumberFormat);
								line[row_longtitude] = dataRecordElement.Position.Y.ToString(CultureInfo.InvariantCulture.NumberFormat);
							}
							else
							{
								line[row_latitude] = "";
								line[row_longtitude] = "";
							}
						}
					}
					else
					{
						line[num6] = "";
					}
				}
				else
				{
					line[num6] = "";
				}
			});
			WriteLineV2(line, sw);
			if (num5 % 500 == 0)
			{
				int value2 = num5 * 100 / array2.Length;
				progress?.Report(value2);
			}
		}
	}

	private static int FastFindElement(List<DataRecordElement> elements, int startIndex, double time)
	{
		if (startIndex < 0 || startIndex >= elements.Count)
		{
			return -1;
		}
		for (int num = startIndex; num < elements.Count; num++)
		{
			if (elements[num].SecondsAdded == time)
			{
				return num;
			}
			if (elements[num].SecondsAdded > time)
			{
				return -1;
			}
		}
		return -1;
	}

	private static int FastFindPreviousValue(List<DataRecordElement> elements, int startIndex)
	{
		if (startIndex < 0 || startIndex >= elements.Count)
		{
			return -1;
		}
		for (int num = startIndex; num >= 0; num--)
		{
			if (double.IsFinite(elements[num].Value))
			{
				return num;
			}
		}
		return -1;
	}

	private static void WriteLineV2(string[] line_contents, StreamWriter sw)
	{
		foreach (string text in line_contents)
		{
			if (text == null)
			{
				sw.Write("");
			}
			else
			{
				sw.Write(text);
			}
			sw.Write(",");
		}
		sw.WriteLine();
	}
}
