using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Toyota;

internal static class ToyotaA8Parser
{
	internal static List<ToyotaA8Item> ParseResponse(OBDRequest request, string extendedAddress, string message)
	{
		List<ToyotaA8Item> list = new List<ToyotaA8Item>();
		if (message == null)
		{
			return list;
		}
		if (message.Contains("NO DATA") || message.Contains("ERROR"))
		{
			return list;
		}
		try
		{
			string responseHeader = CAN11bitHelper.GetPossibleResponseHeader(request.Header, "Toyota", request);
			string[] array = (from text3 in OBDDataReader.FilterHexAndNewLineOnly(message).Split(new char[2] { '\r', '\n' })
				where !string.IsNullOrEmpty(text3)
				where text3.StartsWith(responseHeader)
				select text3).ToArray();
			int startIndex = 3;
			if (!string.IsNullOrEmpty(extendedAddress))
			{
				startIndex = 5;
			}
			for (int num = 0; num < array.Length; num++)
			{
				array[num] = array[num].Substring(startIndex);
			}
			List<string> list2 = new List<string>();
			List<string> list3 = array.ToList();
			while (list3.Count > 0)
			{
				string text = list3[0];
				if (IsSingleFrame(text))
				{
					int lengthFromFrame = GetLengthFromFrame(text);
					text = text.Substring(2, lengthFromFrame * 2);
					if (text.StartsWith("7F" + request.Command.Substring(0, 2)))
					{
						list3.RemoveAt(0);
						continue;
					}
					list2.Add(text);
					list3.RemoveAt(0);
				}
				else if (IsFirstFrame(text))
				{
					string[] array2 = list3.Take(1).Concat(list3.Skip(1).TakeWhile((string text3) => text3.Length >= 4 && !IsFirstFrame(text3) && !IsSingleFrame(text3))).ToArray();
					list3 = list3.Skip(array2.Length).ToList();
					StringBuilder stringBuilder = new StringBuilder(array2.Length);
					for (int num2 = 0; num2 < array2.Length; num2++)
					{
						if (num2 == 0)
						{
							stringBuilder.Append(array2[num2]);
						}
						else
						{
							stringBuilder.Append(array2[num2].Substring(2));
						}
					}
					string text2 = stringBuilder.ToString();
					int lengthFromFrame2 = GetLengthFromFrame(text2);
					string item = text2.Substring(4)[..(lengthFromFrame2 * 2)];
					list2.Add(item);
				}
				else
				{
					list3.RemoveAt(0);
				}
			}
			foreach (string item3 in list2)
			{
				byte[] array3 = BitHelpers.ConvertHexToBytesX(item3.Substring(4));
				while (array3.Length != 0)
				{
					try
					{
						int num3 = array3[1];
						byte[] data = array3.Take(2 + num3).ToArray();
						array3 = array3.Skip(2 + num3).ToArray();
						ToyotaA8Item item2 = new ToyotaA8Item(request.Command, request.Header, extendedAddress, data);
						list.Add(item2);
					}
					catch (Exception)
					{
						break;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private static bool IsFirstFrame(string dataframe)
	{
		if (dataframe[0] == '1')
		{
			return true;
		}
		return false;
	}

	private static bool IsSingleFrame(string dataframe)
	{
		if (dataframe[0] == '0')
		{
			return true;
		}
		return false;
	}

	private static int GetLengthFromFrame(string frame)
	{
		string input = "00";
		if (IsSingleFrame(frame))
		{
			input = frame.Substring(0, 2);
		}
		else if (IsFirstFrame(frame))
		{
			input = "0" + frame.Substring(1, 3);
		}
		return BitHelpers.ConvertHexToInt(input);
	}
}
