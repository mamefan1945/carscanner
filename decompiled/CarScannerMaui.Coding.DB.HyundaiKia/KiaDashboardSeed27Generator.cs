using System;
using System.Linq;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal static class KiaDashboardSeed27Generator
{
	public static void SetPasswordDecodeFor2701(OBDRequest req)
	{
		if (req.Command == "2701" && req.Header == "7C6")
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
			if (data == null || data.Length < 2)
			{
				return;
			}
			OBDRequest oBDRequest = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest2) => oBDRequest2.Command == "2702");
			if (oBDRequest != null)
			{
				bool flag = false;
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(data);
				}
				int num = BitConverter.ToInt32(data, 0);
				if (num == 0)
				{
					flag = true;
				}
				if (!flag)
				{
					string text = (12 - num).ToString("X8");
					oBDRequest.Command = "2702" + text;
				}
				else
				{
					oBDRequest.Command = "3E";
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
