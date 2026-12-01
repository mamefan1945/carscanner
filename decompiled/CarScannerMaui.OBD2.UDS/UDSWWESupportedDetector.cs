using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.ECUModels;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.UDS;

internal class UDSWWESupportedDetector
{
	public UDSWWESupportedDetector(IECU ecu)
	{
	}

	public List<string> DecodeSupported(string command, byte[] data)
	{
		int num = BitHelpers.ConvertHexToInt(command) + 1;
		bool[] array = new bool[32];
		for (int num2 = 0; num2 < 4; num2++)
		{
			BitArrayReverse bitArrayReverse = new BitArrayReverse(new BitArray(new byte[1] { data[num2] }));
			bool[] array2 = new bool[8];
			for (int num3 = 0; num3 < 8; num3++)
			{
				array2[num3] = bitArrayReverse[num3];
			}
			Array.Copy(array2, 0, array, num2 * 8, 8);
		}
		List<string> list = new List<string>();
		for (int num4 = 0; num4 < array.Length; num4++)
		{
			if (array[num4])
			{
				list.Add((num + num4).ToString("X6"));
			}
		}
		return list;
	}

	public static async Task<List<string>> DetectSupportedIdsForHeader(string pattern, string header, string beforeCommands, string afterCommands)
	{
		int counter = 0;
		List<string> result = new List<string>();
		bool nextPartIsSupported = false;
		do
		{
			nextPartIsSupported = false;
			OBDRequest oBDRequest = new OBDRequest(string.Format(pattern, counter.ToString("X2")), header, beforeCommands, afterCommands, Repeat: false);
			oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data.Length >= 4)
				{
					bool[] array = new bool[32];
					for (int num = 0; num < 4; num++)
					{
						BitArrayReverse bitArrayReverse = new BitArrayReverse(new BitArray(new byte[1] { data[num] }));
						bool[] array2 = new bool[8];
						for (int num2 = 0; num2 < 8; num2++)
						{
							array2[num2] = bitArrayReverse[num2];
						}
						Array.Copy(array2, 0, array, num * 8, 8);
					}
					for (int num3 = counter + 1; num3 < array.Length - 1; num3++)
					{
						if (array[num3])
						{
							result.Add(num3.ToString("X2"));
						}
					}
					nextPartIsSupported = array[^1];
				}
			};
			App.OBDReader.ReplaceQueue(oBDRequest);
			await App.OBDReader.WaitForCommandQueue();
			counter += 32;
		}
		while (nextPartIsSupported);
		return result;
	}

	public static List<CustomPID> BuildPidsFromSupportedList(List<string> supportedList, string pattern, string header, string beforeCommands, string afterCommands)
	{
		List<CustomPID> list = new List<CustomPID>();
		int num = 10000;
		if (header.Length == 3)
		{
			num = int.Parse(header, NumberStyles.HexNumber);
		}
		else if (header.Length > 3)
		{
			num = int.Parse(new string(header.TakeLast(4).ToArray()), NumberStyles.HexNumber);
		}
		for (int num2 = 0; num2 < supportedList.Count; num2++)
		{
			string text = supportedList[num2];
			string mode01cmd = SharedSettings.Current.Mode01Prefix + text;
			string command = string.Format(pattern, text);
			foreach (PIDWithFloatValueFormula item in from pID in App.OBDReader.CurrentCarData.LiveDataPIDs
				where pID is PIDWithFloatValueFormula && pID.Command == mode01cmd
				select (PIDWithFloatValueFormula)pID)
			{
				CustomPID customPID = new CustomPID(item.Name, item.ShortName, command, header, "", item.Units, item.Minimum, item.Maximum, beforeCommands, afterCommands, IsAction: false, item.Role, CustomPIDType.InternalOBD2, 0, 0, 0.0, 0.0, 0.0, IsSigned: false, IsFormulaHidden: true);
				customPID.SetInternalFormual(item.GetFormula());
				list.Add(customPID);
				customPID.Id = 10000 + num + num2;
			}
		}
		return list;
	}

	public static async Task<List<CustomPID>> DetectSupportedPidsForHeader(string pattern, string header, string beforeCommands, string afterCommands)
	{
		return BuildPidsFromSupportedList(await DetectSupportedIdsForHeader(pattern, header, beforeCommands, afterCommands), pattern, header, beforeCommands, afterCommands);
	}
}
