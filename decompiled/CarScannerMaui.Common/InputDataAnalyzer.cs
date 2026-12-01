using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CarScannerMaui.Backup;
using CarScannerMaui.Coding;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.OBD2.PIDS;
using Newtonsoft.Json;

namespace CarScannerMaui.Common;

public static class InputDataAnalyzer
{
	public enum InputDataTypes
	{
		Unknown,
		BRC,
		CSV,
		CBZ,
		CSP,
		CSC
	}

	public static InputDataTypes GetDataTypeFromStream(Stream stream)
	{
		if (stream.Length > 4)
		{
			stream.Seek(0L, SeekOrigin.Begin);
			byte[] array = new byte[4];
			stream.Read(array, 0, array.Length);
			stream.Seek(0L, SeekOrigin.Begin);
			if (array[0] == 80 && array[1] == 75 && ((array[2] == 3 && array[3] == 4) || (array[2] == 5 && array[3] == 6) || (array[2] == 7 && array[3] == 8)) && BackupManager.IsBackupValid(stream))
			{
				stream.Seek(0L, SeekOrigin.Begin);
				return InputDataTypes.CBZ;
			}
		}
		if (CheckIsCSP(stream))
		{
			stream.Seek(0L, SeekOrigin.Begin);
			return InputDataTypes.CSP;
		}
		if (CheckIsCSC(stream))
		{
			stream.Seek(0L, SeekOrigin.Begin);
			return InputDataTypes.CSC;
		}
		if (CheckIsBrc(stream))
		{
			stream.Seek(0L, SeekOrigin.Begin);
			return InputDataTypes.BRC;
		}
		if (CheckIsCsv(stream))
		{
			stream.Seek(0L, SeekOrigin.Begin);
			return InputDataTypes.CSV;
		}
		return InputDataTypes.Unknown;
	}

	private static bool CheckIsCSP(Stream stream)
	{
		try
		{
			stream.Seek(0L, SeekOrigin.Begin);
			using StreamReader reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, 16384, leaveOpen: true);
			using JsonTextReader reader2 = new JsonTextReader(reader);
			if (new JsonSerializer().Deserialize<List<CustomPID>>(reader2).Count > 0)
			{
				return true;
			}
		}
		catch (Exception)
		{
			return false;
		}
		return false;
	}

	private static bool CheckIsCSC(Stream stream)
	{
		try
		{
			stream.Seek(0L, SeekOrigin.Begin);
			using StreamReader reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, 16384, leaveOpen: true);
			using JsonTextReader reader2 = new JsonTextReader(reader);
			if (new JsonSerializer().Deserialize<List<CustomizableCodingTemplate>>(reader2).Count > 0)
			{
				return true;
			}
		}
		catch (Exception)
		{
			return false;
		}
		return false;
	}

	private static bool CheckIsBrc(Stream stream)
	{
		try
		{
			BRCHelper.BRCType version = BRCHelper.GetVersion(stream);
			stream.Seek(0L, SeekOrigin.Begin);
			if (version == BRCHelper.BRCType.V2)
			{
				return true;
			}
			CarScannerMaui.DataRecorder.DataRecorder.LoadFromStream(stream, keepOpen: true);
			stream.Seek(0L, SeekOrigin.Begin);
			return true;
		}
		catch (Exception)
		{
			stream.Seek(0L, SeekOrigin.Begin);
			return false;
		}
	}

	private static bool CheckIsCsv(Stream stream)
	{
		bool result = false;
		using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, 2048, leaveOpen: true))
		{
			string? source = streamReader.ReadLine();
			if (source.Count((char c2) => c2 == ',') >= 4)
			{
				result = true;
			}
			if (source.Count((char c2) => c2 == ';') >= 4)
			{
				result = true;
			}
		}
		stream.Seek(0L, SeekOrigin.Begin);
		return result;
	}
}
