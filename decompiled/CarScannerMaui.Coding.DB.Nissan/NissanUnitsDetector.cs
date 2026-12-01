using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.ECUModels;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Nissan;

internal class NissanUnitsDetector
{
	private OBDRequest GetOBDRequestForUnit(string cmd, string requestHeader, string responseHeader)
	{
		string text = "";
		string text2 = "";
		text = "ATFCSH" + requestHeader + ";ATFCSD300010;ATFCSM1;ATAL;ATCRA" + responseHeader;
		text2 = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0;ATSTDEF";
		return new OBDRequest(cmd, requestHeader, text, text2, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
	}

	public async Task ReadAllUnits(IProgress<string> progress)
	{
		List<KeyValuePair<string, string>> headers = NissanCANECU.ECUs.Select((IECU iECU) => new KeyValuePair<string, string>(iECU.RequestHeader, iECU.ResponseHeader)).ToList();
		List<OBDRequest> list = new List<OBDRequest>(headers.Count * 3);
		int progressCounter = 1;
		foreach (KeyValuePair<string, string> item in headers)
		{
			try
			{
				string[] cmds = new string[5] { "10C0", "2183", "22F150", "22F18A", "22F18B" };
				string[] array = cmds;
				foreach (string cmd in array)
				{
					OBDRequest oBDRequestForUnit = GetOBDRequestForUnit(cmd, item.Key, item.Value);
					oBDRequestForUnit.ForceManualFlowControl = false;
					oBDRequestForUnit.ResponseReceived += (OBDRequest req, string response) =>
					{
						progress?.Report($"{progressCounter * 100 / (headers.Count * cmds.Length)}%");
						int num2 = progressCounter;
						progressCounter = num2 + 1;
					};
					list.Add(oBDRequestForUnit);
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
