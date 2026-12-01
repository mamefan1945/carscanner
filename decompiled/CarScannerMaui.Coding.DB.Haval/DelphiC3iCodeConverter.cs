using System.Collections.Generic;
using System.Text;

namespace CarScannerMaui.Coding.DB.Haval;

internal static class DelphiC3iCodeConverter
{
	private static Dictionary<char, byte> dict = new Dictionary<char, byte>
	{
		{ '0', 0 },
		{ '1', 1 },
		{ '2', 2 },
		{ '3', 3 },
		{ '4', 4 },
		{ '5', 5 },
		{ '6', 6 },
		{ '7', 7 },
		{ '8', 8 },
		{ '9', 9 },
		{ 'A', 10 },
		{ 'B', 11 },
		{ 'C', 12 },
		{ 'D', 13 },
		{ 'E', 14 },
		{ 'F', 15 },
		{ 'G', 16 },
		{ 'J', 18 },
		{ 'K', 19 },
		{ 'L', 20 },
		{ 'M', 21 },
		{ 'N', 22 },
		{ 'P', 23 },
		{ 'R', 24 },
		{ 'S', 25 },
		{ 'T', 26 },
		{ 'U', 27 },
		{ 'W', 28 },
		{ 'X', 29 },
		{ 'Y', 30 },
		{ 'Z', 31 }
	};

	private static byte CharToCode(char c)
	{
		if (dict.TryGetValue(c, out var value))
		{
			return value;
		}
		return byte.MaxValue;
	}

	private static char ByteToChar(byte b)
	{
		foreach (KeyValuePair<char, byte> item in dict)
		{
			if (item.Value == b)
			{
				return item.Key;
			}
		}
		return '-';
	}

	public static string BytesToCode(byte[] data)
	{
		StringBuilder stringBuilder = new StringBuilder(data.Length);
		for (int i = 0; i < data.Length; i++)
		{
			stringBuilder.Append(ByteToChar(data[i]));
		}
		return stringBuilder.ToString();
	}

	public static byte[] CodeToBytes(string code)
	{
		byte[] array = new byte[code.Length];
		for (int i = 0; i < code.Length; i++)
		{
			byte b = CharToCode(code[i]);
			array[i] = b;
		}
		return array;
	}
}
