using System;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal static class KiaUMCRDI27Generator
{
	private static int calc(int seed)
	{
		for (int num = 0; num <= 34; num++)
		{
			seed = (((seed & 0x80000000u) != 2147483648u) ? (seed << 1) : ((seed << 1) ^ 0x77982990));
		}
		return seed;
	}

	private static string GetKey(string seed)
	{
		byte[] bytes = BitConverter.GetBytes(calc(BitHelpers.ConvertHexToInt(seed)));
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return BitHelpers.ByteArrayToHexString(bytes);
	}

	public static void SetPasswordDecodeFor2701(OBDRequest req)
	{
		if (req.Command == "2701" && (req.Header == "7E0" || req.Header == "7E1"))
		{
			req.ResponseMarker = "6701";
			req.ResponseDecoded += Req2701_ResponseDecoded;
			req.DoNotDecode = false;
		}
	}

	private static void Req2701_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		try
		{
			if (data == null || data.Length < 4)
			{
				return;
			}
			OBDRequest oBDRequest = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest2) => oBDRequest2.Command == "2702");
			if (oBDRequest != null)
			{
				string text = BitHelpers.ByteArrayToHexString(data);
				if (text.Length > 8)
				{
					text = text.Substring(0, 8);
				}
				string key = GetKey(text);
				oBDRequest.Command = "2702" + key;
			}
		}
		catch (Exception)
		{
		}
	}
}
