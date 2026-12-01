using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding;

internal static class CustomizableFormulaDB
{
	public static string INSERT_ZERO_BYTE(string inputHex, params string[] args)
	{
		List<byte> list = BitHelpers.ConvertHexToBytesX(inputHex).ToList();
		for (int i = 0; i < args.Length; i++)
		{
			int index = int.Parse(args[i], CultureInfo.InvariantCulture);
			list.Insert(index, 0);
		}
		return BitHelpers.ByteArrayToHexString(list.ToArray());
	}

	public static string INSERT_BYTES(string inputHex, params string[] args)
	{
		List<byte> list = BitHelpers.ConvertHexToBytesX(inputHex).ToList();
		for (int i = 0; i < args.Length; i += 2)
		{
			int index = int.Parse(args[i], CultureInfo.InvariantCulture);
			byte item = byte.Parse(args[i + 1], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			list.Insert(index, item);
		}
		return BitHelpers.ByteArrayToHexString(list.ToArray());
	}
}
