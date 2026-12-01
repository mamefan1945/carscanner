using System;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class KiaBCM27Generator
{
	private static void calc(byte[] inBuf8, byte[] outBuf8)
	{
		byte[] array = new byte[8];
		Array.Copy(inBuf8, array, 8);
		int num = 0;
		for (int num2 = 0; num2 < 8; num2++)
		{
			num ^= inBuf8[num2];
		}
		for (int num3 = 0; num3 < 382; num3++)
		{
			byte b2 = (byte)(rotate(summ(array[1], array[0]), 1) ^ array[2]);
			byte b3 = (byte)(rotate(summ(array[1], b2), 2) ^ array[3]);
			byte b4 = (byte)(rotate(summ(b3, b2), 5) ^ array[4]);
			byte b5 = (byte)(rotate(summ(b4, b3), 7) ^ array[5]);
			byte b6 = (byte)(rotate(summ(b5, b4), 3) ^ array[6]);
			byte b7 = (byte)(rotate(summ(b6, b5), 6) ^ array[7]);
			byte b8 = (byte)(rotate(summ(b7, b6), 4) ^ array[0]);
			byte b9 = (byte)(rotate(summ(b3, b8), 3) ^ array[1]);
			array[0] = b7;
			array[1] = b8;
			array[2] = b9;
			array[3] = b2;
			array[4] = b3;
			array[5] = b4;
			array[6] = b5;
			array[7] = b6;
			if (num3 == num + 52 - 1)
			{
				Array.Copy(array, outBuf8, 8);
			}
		}
	}

	private static byte summ(byte b1, byte b2)
	{
		return (byte)(b1 + b2);
	}

	private static byte rotate(int val, int shift)
	{
		return (byte)((val >> 8 - shift) | (val << shift));
	}

	private static string GetKey(string seed)
	{
		byte[] inBuf = BitHelpers.ConvertHexToBytesX(seed);
		byte[] array = new byte[8];
		calc(inBuf, array);
		return BitHelpers.ByteArrayToHexString(array);
	}

	public static void SetPasswordDecodeFor2711(OBDRequest req)
	{
		if (req.Command == "2711" && req.Header == "7A0")
		{
			req.ResponseMarker = "6711";
			req.ResponseDecoded += Req2711_ResponseDecoded;
			req.DoNotDecode = false;
		}
	}

	private static void Req2711_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		try
		{
			if (data == null || data.Length < 8)
			{
				return;
			}
			OBDRequest oBDRequest = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest2) => oBDRequest2.Command == "2712");
			if (oBDRequest != null)
			{
				string text = BitHelpers.ByteArrayToHexString(data);
				if (text.Length > 16)
				{
					text = text.Substring(0, 16);
				}
				string key = GetKey(text);
				oBDRequest.Command = "2712" + key;
			}
		}
		catch (Exception)
		{
		}
	}

	public static void Test()
	{
		byte[] inBuf = new byte[8] { 94, 254, 237, 227, 253, 205, 225, 189 };
		byte[] outBuf = new byte[8];
		calc(inBuf, outBuf);
	}
}
