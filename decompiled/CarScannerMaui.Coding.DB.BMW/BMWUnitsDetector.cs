using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.ECUModels;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.BMW;

internal class BMWUnitsDetector
{
	private OBDRequest GetOBDRequestForUnitWithExtAddress(string cmd, string extenededAddress)
	{
		string text = "6" + extenededAddress;
		string text2 = "";
		string text3 = "";
		if (string.IsNullOrEmpty(extenededAddress))
		{
			text2 = "ATFCSH6F1;ATFCSD300010;ATFCSM1;ATAL;ATCRA" + text;
			text3 = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0;ATSTDEF";
		}
		else
		{
			text2 = $"ATFCSH6F1;ATFCSD{extenededAddress}300010;ATFCSM1;ATAL;ATCRA{text};ATCEA{extenededAddress};ATTAF1";
			text3 = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0;ATSTDEF";
		}
		return new OBDRequest(cmd, "6F1", text2, text3, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
	}

	public async Task ReadAllUnits(IProgress<string> progress)
	{
		List<string> headers = BMWGatewayCANECU.ECUs.Select((IECU iECU) => iECU.ExtendedAddress).ToList();
		List<OBDRequest> list = new List<OBDRequest>(headers.Count * 3);
		int progressCounter = 1;
		foreach (string item in headers)
		{
			try
			{
				string[] cmds = new string[5] { "1A80", "22F101", "22F150", "22F18A", "22F18B" };
				string[] array = cmds;
				foreach (string cmd in array)
				{
					OBDRequest oBDRequestForUnitWithExtAddress = GetOBDRequestForUnitWithExtAddress(cmd, item);
					oBDRequestForUnitWithExtAddress.ForceManualFlowControl = false;
					oBDRequestForUnitWithExtAddress.ResponseReceived += (OBDRequest req, string response) =>
					{
						progress?.Report($"{progressCounter * 100 / (headers.Count * cmds.Length)}%");
						int num2 = progressCounter;
						progressCounter = num2 + 1;
					};
					list.Add(oBDRequestForUnitWithExtAddress);
				}
			}
			catch (Exception)
			{
			}
		}
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
	}
}
