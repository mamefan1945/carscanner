using System;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Nissan;

internal class NissanLeafBatterySoHCountersReset
{
	private const int X2766 = 33825;

	private const int MAGIC_N = 6;

	public static void SetPasswordDecodeFor2701(OBDRequest req)
	{
		if (req.Command == "2765" && req.Header == "79B")
		{
			req.ResponseMarker = "6765";
			req.ResponseDecoded += Req_ResponseDecoded;
			req.DoNotDecode = false;
		}
	}

	private static void Req_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		try
		{
			if (data != null && data.Length >= 4)
			{
				OBDRequest oBDRequest = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest2) => oBDRequest2.Command == "2766");
				if (oBDRequest != null)
				{
					byte[] bytes = KeyCalculator(data);
					oBDRequest.Command = "2766" + BitHelpers.ByteArrayToHexString(bytes);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal static byte[] KeyCalculator(byte[] seedBytes)
	{
		int seed = seedBytes[0] * 256 * 256 * 256 + seedBytes[1] * 256 * 256 + seedBytes[2] * 256 + seedBytes[3];
		byte[] array = new byte[8];
		genkeytobuf(seed, array, 33825);
		return array;
	}

	private static int genkeytobuf(int seed, byte[] resp, int K)
	{
		int num = 1424571133;
		int num2 = funcgen(num >> 16, num & 0xFFFF, seed >> 16, K);
		int num3 = funcgen(seed & 0xFFFF, seed >> 16, num >> 16, K);
		resp[0] = (byte)(num2 & 0xFF);
		resp[1] = (byte)(num3 & 0xFF);
		resp[2] = (byte)((num3 >> 8) & 0xFF);
		resp[3] = (byte)((num2 >> 8) & 0xFF);
		resp[4] = (byte)((num3 >> 16) & 0xFF);
		resp[5] = (byte)((num2 >> 16) & 0xFF);
		resp[6] = (byte)((num3 >> 24) & 0xFF);
		resp[7] = (byte)((num2 >> 24) & 0xFF);
		return 0;
	}

	private static int funcgen(int b1, int b2, int b3, int k)
	{
		int b4 = stage1(b2, b3);
		int num = stage2(b2, b3);
		b4 = stage3(b1, b4, num);
		num = stage3(b1, num, b4);
		int num2 = stage4(b4, k);
		return stage4(num, k) | (num2 << 16);
	}

	private static int stage1(int b1, int b2)
	{
		int num = (6 | b1) & b2 & 0xF;
		int num2 = ((b1 >> num) | (b1 << 16 - num)) & 0xFFFF;
		int num3 = ((b2 << num) | (b2 >> 16 - num)) & 0xFFFF;
		return (num2 * num3) & 0xFFFF;
	}

	private static int stage2(int b1, int b2)
	{
		int num = (b1 * 6 + b2) & 0xFF;
		return ((b1 + num) * (b2 + num)) & 0xFFFF;
	}

	private static int stage3(int b1, int b2, int b3)
	{
		int num = ((b2 ^ 0x8FE7) | (b3 ^ 0x7F88)) & 0xFFFF;
		int num2 = (b1 ^ (b1 >> 8)) & 0xFF;
		return (num * num2) & 0xFFFF;
	}

	private static int stage4(int b1, int b2)
	{
		int num = 65535;
		for (int num2 = 0; num2 < 16; num2++)
		{
			int num3 = b1 & 1 & 0xFFFF;
			b1 >>= 1;
			num = (num << 1) & 0xFFFF;
			num = ((num3 != 1) ? (num ^ b2) : (num ^ b1));
		}
		return num & 0xFFFF;
	}
}
