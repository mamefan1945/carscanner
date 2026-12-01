using System;
using System.Globalization;
using System.Text;

namespace CarScannerMaui.Common;

public static class BitHelpers
{
	private static readonly byte[,] ByteLookup = new byte[2, 16]
	{
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			10, 11, 12, 13, 14, 15
		},
		{
			0, 16, 32, 48, 64, 80, 96, 112, 128, 144,
			160, 176, 192, 208, 224, 240
		}
	};

	public static byte ReverseByte(this byte inByte)
	{
		return (byte)(((inByte * 8623620610L) & 0x10884422010L) % 1023);
	}

	public static void SwitchBitInByte(byte[] data, int byteIdx, int bitIdx, bool bitValue)
	{
		data[byteIdx] = SetBit(data[byteIdx], bitIdx, bitValue);
	}

	public static void SwitchBitInByte(byte[] data, int byteIdx, int bitIdx, int bitValue)
	{
		data[byteIdx] = SetBit(data[byteIdx], bitIdx, bitValue != 0);
	}

	public static bool GetBit_0_7(byte b, int bitNumber)
	{
		return (b & (1 << bitNumber)) != 0;
	}

	public static bool GetBit_1_8(byte b, int bitNumber)
	{
		return (b & (1 << bitNumber - 1)) != 0;
	}

	private static int HexToInt(char c)
	{
		switch (c)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		case 'A':
		case 'a':
			return 10;
		case 'B':
		case 'b':
			return 11;
		case 'C':
		case 'c':
			return 12;
		case 'D':
		case 'd':
			return 13;
		case 'E':
		case 'e':
			return 14;
		case 'F':
		case 'f':
			return 15;
		default:
			throw new FormatException("Unrecognized hex char " + c);
		}
	}

	public static byte[] ConvertHexToBytesX(string input, int startIdx, int length)
	{
		ReadOnlySpan<char> readOnlySpan = ((ReadOnlySpan<char>)input).Slice(startIdx, length);
		byte[] array = new byte[readOnlySpan.Length + 1 >> 1];
		int num = array.Length - 1;
		int num2 = readOnlySpan.Length - 1;
		for (int num3 = 0; num3 < readOnlySpan.Length; num3++)
		{
			array[num - (num3 >> 1)] |= ByteLookup[num3 & 1, HexToInt(readOnlySpan[num2 - num3])];
		}
		return array;
	}

	public static byte[] ConvertHexToBytesX(string input)
	{
		byte[] array = new byte[input.Length + 1 >> 1];
		int num = array.Length - 1;
		int num2 = input.Length - 1;
		for (int num3 = 0; num3 < input.Length; num3++)
		{
			array[num - (num3 >> 1)] |= ByteLookup[num3 & 1, HexToInt(input[num2 - num3])];
		}
		return array;
	}

	public static int ConvertHexToInt(string input)
	{
		return int.Parse(input, NumberStyles.HexNumber);
	}

	public static int GetChecksumm(byte[] data)
	{
		byte b2 = 0;
		for (int num = 0; num < data.Length; num++)
		{
			b2 += data[num];
		}
		return b2;
	}

	public static int GetChecksumm(string HexString)
	{
		return GetChecksumm(ConvertHexToBytesX(HexString));
	}

	public static string GetCheckSummHex(string HexString)
	{
		return GetChecksumm(HexString).ToString("X2", CultureInfo.InvariantCulture);
	}

	public static byte SetBit(byte aByte, int pos, bool value)
	{
		if (value)
		{
			aByte = (byte)(aByte | (1 << pos));
			return aByte;
		}
		aByte = (byte)(aByte & ~(1 << pos));
		return aByte;
	}

	public static short BytesToShort(byte[] bytes)
	{
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return BitConverter.ToInt16(bytes, 0);
	}

	public static string ByteArrayToHexString(byte[] Bytes)
	{
		StringBuilder stringBuilder = new StringBuilder(Bytes.Length * 2);
		string text = "0123456789ABCDEF";
		foreach (byte b2 in Bytes)
		{
			stringBuilder.Append(text[b2 >> 4]);
			stringBuilder.Append(text[b2 & 0xF]);
		}
		return stringBuilder.ToString();
	}

	public static byte[] HexStringToByteArray(string Hex)
	{
		byte[] array = new byte[Hex.Length / 2];
		int[] array2 = new int[23]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			0, 0, 0, 0, 0, 0, 0, 10, 11, 12,
			13, 14, 15
		};
		int num = 0;
		int num2 = 0;
		while (num2 < Hex.Length)
		{
			array[num] = (byte)((array2[char.ToUpper(Hex[num2]) - 48] << 4) | array2[char.ToUpper(Hex[num2 + 1]) - 48]);
			num2 += 2;
			num++;
		}
		return array;
	}

	public static short GetInt16BigEndian(byte highByte, byte lowByte)
	{
		return (short)((highByte << 8) | lowByte);
	}

	public static int GetInt32BigEndian(byte byte1, byte byte2, byte byte3, byte byte4)
	{
		return (byte1 << 24) | (byte2 << 16) | (byte3 << 8) | byte4;
	}
}
