using System;
using System.IO;

namespace CarScannerMaui.Common;

public static class Crc32
{
	public static byte[] Calculate(byte[] source)
	{
		uint[] array = new uint[256];
		uint num2;
		for (uint num = 0u; num < 256; num++)
		{
			num2 = num;
			for (uint num3 = 0u; num3 < 8; num3++)
			{
				num2 = (((num2 & 1) != 0) ? ((num2 >> 1) ^ 0xEDB88320u) : (num2 >> 1));
			}
			array[num] = num2;
		}
		num2 = uint.MaxValue;
		foreach (byte b in source)
		{
			num2 = array[(num2 ^ b) & 0xFF] ^ (num2 >> 8);
		}
		num2 ^= 0xFFFFFFFFu;
		byte[] bytes = BitConverter.GetBytes(num2);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static byte[] Calculate(Stream stream)
	{
		uint[] array = new uint[256];
		uint num2;
		for (uint num = 0u; num < 256; num++)
		{
			num2 = num;
			for (uint num3 = 0u; num3 < 8; num3++)
			{
				num2 = (((num2 & 1) != 0) ? ((num2 >> 1) ^ 0xEDB88320u) : (num2 >> 1));
			}
			array[num] = num2;
		}
		num2 = uint.MaxValue;
		while (stream.Position < stream.Length)
		{
			int num4 = stream.ReadByte();
			if (num4 >= 0)
			{
				byte b = (byte)num4;
				num2 = array[(num2 ^ b) & 0xFF] ^ (num2 >> 8);
			}
		}
		num2 ^= 0xFFFFFFFFu;
		byte[] bytes = BitConverter.GetBytes(num2);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static uint CalculateUint(byte[] source)
	{
		byte[] array = Calculate(source);
		return (uint)(array[0] * 256 * 256 * 256 + array[1] * 256 * 256 + array[2] * 256 + array[3]);
	}

	public static int CalculateInt(byte[] source)
	{
		byte[] array = Calculate(source);
		return array[0] * 256 * 256 * 256 + array[1] * 256 * 256 + array[2] * 256 + array[3];
	}
}
