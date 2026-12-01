using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CarScannerMaui.Common;

namespace ECUSIM2000v2.Primitives;

public class CANFrameRaw
{
	public enum FrameFormat
	{
		Can11bit,
		Can29bit
	}

	public readonly FrameFormat Format;

	public string CanIdHex { get; set; }

	public byte[] CanId { get; set; }

	public int DLC { get; set; }

	public byte[] Data { get; set; }

	public string DataHex { get; set; }

	public int Delay { get; set; }

	public string TimeStr => Timestamp.TotalSeconds.ToString("00.000");

	public TimeSpan Timestamp { get; set; } = TimeSpan.Zero;

	public CANFrameRaw(string header, int dlc, string data)
	{
		if (header.Length == 3)
		{
			Format = FrameFormat.Can11bit;
		}
		else
		{
			if (header.Length != 8)
			{
				throw new ArgumentException("Wrong header format");
			}
			Format = FrameFormat.Can29bit;
		}
		DLC = dlc;
		data = data.Replace(" ", "");
		DataHex = data;
		Data = BitHelpers.ConvertHexToBytesX(data);
		CanIdHex = header;
		CanId = BitHelpers.ConvertHexToBytesX(CanIdHex);
	}

	public CANFrameRaw(string header, int dlc, byte[] data)
		: this(header, dlc, BitHelpers.ByteArrayToHexString(data))
	{
	}

	public CANFrameRaw(string header, byte[] data)
		: this(header, data.Length, BitHelpers.ByteArrayToHexString(data))
	{
	}

	public static CANFrameRaw FromCanHackerLogLine(string frame)
	{
		try
		{
			string[] array = frame.Split(new char[1] { '\t' }, StringSplitOptions.RemoveEmptyEntries);
			string header = array[3];
			int num = int.Parse(array[4]);
			string data = array[5].Replace(" ", "").Substring(0, num * 2);
			return new CANFrameRaw(header, num, data);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static CANFrameRaw CreateFrameFromCanHackerMessage(string canHackerMessage)
	{
		try
		{
			return new CANFrameRaw(canHackerMessage);
		}
		catch (Exception)
		{
			return null;
		}
	}

	protected CANFrameRaw(string canHackerMessage)
	{
		try
		{
			switch (canHackerMessage[0])
			{
			case 't':
				Format = FrameFormat.Can11bit;
				CanIdHex = canHackerMessage.Substring(2, 3);
				DLC = int.Parse(canHackerMessage[5].ToString(), NumberStyles.HexNumber);
				DataHex = canHackerMessage.Substring(6);
				DataHex = DataHex.Substring(0, DLC * 2);
				break;
			case 'T':
				Format = FrameFormat.Can29bit;
				CanIdHex = canHackerMessage.Substring(2, 8);
				DLC = int.Parse(canHackerMessage[10].ToString(), NumberStyles.HexNumber);
				DataHex = canHackerMessage.Substring(11);
				DataHex = DataHex.Substring(0, DLC * 2);
				break;
			}
			CanId = BitHelpers.ConvertHexToBytesX(CanIdHex);
			Data = BitHelpers.ConvertHexToBytesX(DataHex);
		}
		catch (Exception)
		{
			throw new ArgumentException();
		}
	}

	public string ToCanHackerTransferMessage(bool fillTo8Bytes, string fillByteStr)
	{
		if (fillTo8Bytes && DataHex.Length < 16)
		{
			while (DataHex.Length < 16)
			{
				DataHex += fillByteStr;
			}
		}
		string value = ((Format == FrameFormat.Can11bit) ? "t" : "T");
		return $"{value}1{CanIdHex}{DLC.ToString("X1")}{DataHex}";
	}

	public static List<CANFrameRaw> MessageToFrames(string canId, string dataHex, bool variableDLC, string extendedAddress)
	{
		if (string.IsNullOrEmpty(dataHex) || string.IsNullOrEmpty(canId))
		{
			return new List<CANFrameRaw>(0);
		}
		byte[] array = BitHelpers.ConvertHexToBytesX(dataHex);
		if (dataHex.StartsWith("81"))
		{
			byte[] data = BitHelpers.ConvertHexToBytesX(dataHex);
			CANFrameRaw item = new CANFrameRaw(canId, data);
			return new List<CANFrameRaw>(1) { item };
		}
		int num = 7;
		int num2 = 6;
		if (!string.IsNullOrEmpty(extendedAddress))
		{
			num = 6;
			num2 = 5;
		}
		else
		{
			extendedAddress = "";
		}
		if (array.Length <= num)
		{
			int dlc = 8;
			string text = extendedAddress + array.Length.ToString("X2") + BitHelpers.ByteArrayToHexString(array);
			if (variableDLC)
			{
				dlc = text.Length / 2;
			}
			CANFrameRaw item2 = new CANFrameRaw(canId, dlc, text);
			return new List<CANFrameRaw> { item2 };
		}
		string text2 = "1" + array.Length.ToString("X3");
		MemoryStream memoryStream = new MemoryStream(array);
		List<CANFrameRaw> list = new List<CANFrameRaw>();
		string data2 = extendedAddress + text2 + dataHex.Substring(0, num2 * 2);
		CANFrameRaw item3 = new CANFrameRaw(canId, 8, data2);
		list.Add(item3);
		memoryStream.Seek(num2, SeekOrigin.Begin);
		int num3 = 1;
		while (memoryStream.Position < memoryStream.Length)
		{
			byte[] array2 = new byte[num];
			long num4 = memoryStream.Read(array2, 0, array2.Length);
			string text3 = BitHelpers.ByteArrayToHexString(array2);
			int dlc2 = 8;
			if (variableDLC)
			{
				text3 = text3.Substring(0, (int)num4 * 2);
				text3 = extendedAddress + "2" + num3.ToString("X1") + text3;
				dlc2 = text3.Length / 2;
			}
			else
			{
				text3 = extendedAddress + "2" + num3.ToString("X1") + text3;
			}
			CANFrameRaw item4 = new CANFrameRaw(canId, dlc2, text3);
			list.Add(item4);
			num3++;
			if (num3 > 15)
			{
				num3 = 0;
			}
		}
		return list;
	}

	public override string ToString()
	{
		string text = $"{CanIdHex} {DLC} ";
		string text2 = "";
		byte[] data = Data;
		foreach (byte b in data)
		{
			text2 = text2 + b.ToString("X2") + " ";
		}
		text2 = text2.Trim();
		return text + text2;
	}
}
