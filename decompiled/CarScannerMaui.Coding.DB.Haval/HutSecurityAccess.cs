using System;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.Haval;

public static class HutSecurityAccess
{
	public static void SetPasswordDecodeFor2701(OBDRequest req, string passwordInputString)
	{
		if (req == null || (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && (SharedSettings.Current.ProfileUpdateAlias == "17e35e3c0b974724b2a7d6533c755aac" || SharedSettings.Current.ProfileUpdateAlias == "6dcaa7bc7c5948ddb5aab6530fbd6575" || SharedSettings.Current.ProfileUpdateAlias == "6cc38fcd23fc4017a78f18ba2b45b352")) || !(req.Command == "2701"))
		{
			return;
		}
		ResponseDecodedDelegate value = (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			try
			{
				if (data != null && data.Length >= 4)
				{
					OBDRequest oBDRequest = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest3) => oBDRequest3.Command == "2702");
					if (oBDRequest != null)
					{
						GWM_Calc gWM_Calc = new GWM_Calc();
						if (string.IsNullOrEmpty(passwordInputString))
						{
							switch (request.Header)
							{
							case "7E0":
								gWM_Calc.PolyL01 = 541410125u;
								break;
							case "7E1":
								gWM_Calc.PolyL01 = 2837021757u;
								break;
							case "782":
								gWM_Calc.PolyL01 = 541414224u;
								break;
							case "768":
								gWM_Calc.PolyL01 = 1346719827u;
								break;
							case "766":
								gWM_Calc.PolyL01 = 538986832u;
								break;
							case "761":
								gWM_Calc.PolyL01 = 538986327u;
								break;
							case "763":
								gWM_Calc.PolyL01 = 538984771u;
								break;
							case "775":
								gWM_Calc.PolyL01 = 542396228u;
								break;
							case "786":
								gWM_Calc.PolyL01 = 553263699u;
								break;
							case "783":
								gWM_Calc.PolyL01 = 573131030u;
								break;
							case "721":
								gWM_Calc.PolyL01 = 1162879059u;
								break;
							case "769":
								gWM_Calc.PolyL01 = 1163084620u;
								break;
							case "6D2":
								gWM_Calc.PolyL01 = 572739602u;
								break;
							case "6D3":
								gWM_Calc.PolyL01 = 573919304u;
								break;
							case "777":
								gWM_Calc.PolyL01 = 680542776u;
								break;
							case "773":
								gWM_Calc.PolyL01 = 1210078548u;
								break;
							case "77A":
								gWM_Calc.PolyL01 = 1179862593u;
								break;
							case "76E":
								gWM_Calc.PolyL01 = 1128416061u;
								break;
							case "76F":
								gWM_Calc.PolyL01 = 1128416061u;
								break;
							case "77E":
								gWM_Calc.PolyL01 = 1413631832u;
								break;
							case "76C":
								gWM_Calc.PolyL01 = 1414548819u;
								break;
							case "671":
								gWM_Calc.PolyL01 = 542593091u;
								break;
							case "765":
								gWM_Calc.PolyL01 = 541213517u;
								break;
							}
						}
						else
						{
							uint polyL = uint.Parse(passwordInputString, NumberStyles.HexNumber);
							gWM_Calc.PolyL01 = polyL;
						}
						string text = BitHelpers.ByteArrayToHexString(gWM_Calc.ComputeKeyBytesFromSeed(data));
						oBDRequest.Command = "2702" + text;
					}
				}
				else if (data != null && data.Length == 2)
				{
					OBDRequest oBDRequest2 = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest3) => oBDRequest3.Command == "2702");
					if (oBDRequest2 != null)
					{
						oBDRequest2.Command = "2702" + data[1].ToString("X2") + data[0].ToString("X2");
					}
				}
			}
			catch (Exception)
			{
			}
		};
		req.ResponseMarker = "6701";
		req.ResponseDecoded += value;
		req.DoNotDecode = false;
	}
}
