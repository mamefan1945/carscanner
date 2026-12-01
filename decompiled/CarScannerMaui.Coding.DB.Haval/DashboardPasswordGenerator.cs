using System;
using System.Linq;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.Haval;

internal class DashboardPasswordGenerator
{
	public static void SetPasswordDecodeFor2701(OBDRequest req)
	{
		if (req != null && App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && (SharedSettings.Current.ProfileUpdateAlias == "17e35e3c0b974724b2a7d6533c755aac" || SharedSettings.Current.ProfileUpdateAlias == "6dcaa7bc7c5948ddb5aab6530fbd6575" || SharedSettings.Current.ProfileUpdateAlias == "6cc38fcd23fc4017a78f18ba2b45b352") && req.Command == "2701" && (req.Header == "766" || req.Header == "7E0" || req.Header == "765"))
		{
			req.ResponseMarker = "6701";
			req.ResponseDecoded += Req_ResponseDecoded;
			req.DoNotDecode = false;
		}
	}

	private static void Req_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		try
		{
			if (data != null && data.Length >= 2)
			{
				OBDRequest oBDRequest = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest2) => oBDRequest2.Command == "2702");
				if (oBDRequest != null)
				{
					oBDRequest.Command = "2702" + data[1].ToString("X2") + data[0].ToString("X2");
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
