using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using CarScannerMaui.Common;

namespace CarScannerMaui.ViewModels;

public class SupportedPID
{
	private int start_value;

	private int end_value;

	public string Command { get; set; }

	public bool[] Value { get; set; }

	public SupportedPID(string Command)
	{
		this.Command = Command;
		UpdateInterval();
	}

	public void UpdateInterval()
	{
		Value = new bool[32];
		start_value = BitHelpers.ConvertHexToInt(Command) + 1;
		end_value = start_value + 31;
	}

	public void PrintSupported()
	{
		for (int i = 0; i < Value.Length; i++)
		{
			if (Value[i])
			{
				Console.WriteLine((start_value + i).ToString("X4"));
			}
		}
	}

	public List<string> GetSupported()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < Value.Length; i++)
		{
			if (Value[i])
			{
				list.Add((start_value + i).ToString("X4"));
			}
		}
		return list;
	}

	public List<string> GetSupported(string data)
	{
		Decode(data);
		return GetSupported();
	}

	public List<string> GetSupported(byte[] data)
	{
		Decode(data);
		return GetSupported();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(" [" + start_value.ToString("X4", CultureInfo.InvariantCulture) + ".." + end_value.ToString("X4", CultureInfo.InvariantCulture) + "]\n");
		bool[] value = Value;
		for (int i = 0; i < value.Length; i++)
		{
			if (value[i])
			{
				stringBuilder.Append("1");
			}
			else
			{
				stringBuilder.Append("0");
			}
		}
		for (int j = 0; j < Value.Length; j++)
		{
			int num = start_value + j;
			stringBuilder.Append("\n");
			stringBuilder.Append(num.ToString("X4"));
			stringBuilder.Append(":");
			stringBuilder.Append(Value[j].ToString());
		}
		return stringBuilder.ToString();
	}

	public void Decode(string data)
	{
		data = data.Replace(" ", "");
		byte[] data2 = BitHelpers.ConvertHexToBytesX(data);
		Decode(data2);
	}

	public void Decode(byte[] data)
	{
		bool[] array = new bool[32];
		for (int i = 0; i < 4; i++)
		{
			BitArrayReverse bitArrayReverse = new BitArrayReverse(new BitArray(new byte[1] { data[i] }));
			bool[] array2 = new bool[8];
			for (int j = 0; j < 8; j++)
			{
				array2[j] = bitArrayReverse[j];
			}
			Array.Copy(array2, 0, array, i * 8, 8);
		}
		Value = array;
	}
}
