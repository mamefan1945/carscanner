using System;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.Coding.DB.Nissan;

internal class NissanLeafBattery : CustomizableCodingTemplate
{
	private string Battery79B = "";

	private string Battery797 = "";

	private bool _HasCurrentState = true;

	public override bool HasCurrentState
	{
		get
		{
			return _HasCurrentState;
		}
		set
		{
			_HasCurrentState = value;
			OnPropertyChanged("HasCurrentState");
		}
	}

	public NissanLeafBattery()
	{
		Name = Translate.GetString("codingDB_NissanLeafBatteryPairing_Name");
		InnerDescription = Translate.GetString("codingDB_NissanLeafBatteryPairing_InnerDescription");
		ValueType = AdaptationValueTypes.OptionType;
		MakeChangesToInitialData = false;
		ReadModeAndAddress = "";
		WriteModeAndAddress = "3B1F";
		PreWriteCommands = "10C0";
		PostWriteCommands = "ATFCSH79B;ATFCSD300000;ATFCSM1;ATCRA7BB;2101";
		HasCurrentState = true;
		RequestHeader = "797";
		ResponseHeader = "79A";
		PasswordVisible = false;
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		Group = CodingGroup.Battery;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		Battery797 = "";
		Battery79B = "";
		OBDRequest oBDRequest = new OBDRequest("2190", "79B", "ATFCSH79B;ATFCSD300000;ATFCSM1;ATCRA7BB;10C0", "ATAR", Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit,
			CheckLength = true
		};
		oBDRequest.ResponseDecoded += Req79b_ResponseDecoded;
		OBDRequest oBDRequest2 = new OBDRequest("22125C", "797", "ATFCSH797;ATFCSD300000;ATFCSM1;ATCRA79A;10C0", "ATAR", Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit,
			CheckLength = true
		};
		oBDRequest2.ResponseDecoded += Req797_ResponseDecoded;
		OBDRequest oBDRequest3 = new OBDRequest("2101", "79B", "ATFCSH79B;ATFCSD300000;ATFCSM1;ATCRA7BB;10C0", "", Repeat: false);
		App.OBDReader.ReplaceQueue(new OBDRequest[3] { oBDRequest2, oBDRequest, oBDRequest3 });
		await App.OBDReader.WaitForCommandQueue();
		if (string.IsNullOrEmpty(Battery79B) || string.IsNullOrEmpty(Battery797))
		{
			CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
			return CodingRequestResult.UnknownError;
		}
		await MainThread.InvokeOnMainThreadAsync(() =>
		{
			Options.Clear();
			Options.Add(new MQBAdaptationOption(Translate.GetString("codingDB_opt_Start"), BitHelpers.ByteArrayToHexString(Encoding.ASCII.GetBytes(Battery79B))));
			string text = "\nV=" + Battery797 + "\nB=" + Battery79B;
			text = ((!(Battery797 == Battery79B)) ? (text + "\n" + Translate.GetString("codingDB_PairingStatus") + " " + Translate.GetString("codingDB_PairingStatus_NotPaired")) : (text + "\n" + Translate.GetString("codingDB_PairingStatus") + " OK"));
			CurrentState = text;
		});
		return CodingRequestResult.Success;
	}

	private void Req79b_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		Battery79B = Encoding.ASCII.GetString(data);
	}

	private void Req797_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		Battery797 = Encoding.ASCII.GetString(data);
	}
}
