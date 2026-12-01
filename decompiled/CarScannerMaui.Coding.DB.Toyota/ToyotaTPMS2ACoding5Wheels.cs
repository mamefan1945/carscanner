using System;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Toyota;

internal class ToyotaTPMS2ACoding5Wheels : TPMSCodingBase
{
	public ToyotaTPMS2ACoding5Wheels()
	{
		Name = "TPMS sensors registration (5 wheels)";
		Description = "Experimental feature!";
		InnerDescription = "";
		RequiresPro = false;
		RequestHeader = "750";
		ResponseHeader = "758";
		ExtendedAddress = "2A";
		TesterAddress = "2A";
		ReadModeAndAddress = "";
		WriteModeAndAddress = "3B0E";
		Protocol = "6";
		ATST = "96";
		PreReadCommands = "";
		PreWriteCommands = "105F;211B;2109;2106";
		MakeChangesToInitialData = false;
		ValueType = AdaptationValueTypes.TPMS;
		Group = CodingGroup.TPMS;
		ID1Title = "Wheel 1";
		ID2Title = "Wheel 2";
		ID3Title = "Wheel 3";
		ID4Title = "Wheel 4";
		ID5Title = "Wheel 5";
		ID1Visible = true;
		ID2Visible = true;
		ID3Visible = true;
		ID4Visible = true;
		ID5Visible = true;
		PasswordVisible = false;
	}

	private static byte[] ParseSensorId(string id, int wheelNumber)
	{
		id = (id ?? "").Trim();
		if (id.Length != 7 || !id.All(Uri.IsHexDigit))
		{
			throw new ArgumentException($"Wheel {wheelNumber}: Invalid TPMS sensor ID. " + "Expected exactly 7 hexadecimal characters (0-9, A-F).");
		}
		return BitHelpers.ConvertHexToBytesX(id);
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		ID1 = "";
		ID2 = "";
		ID3 = "";
		ID4 = "";
		ID5 = "";
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest = new OBDRequest("210F", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest("2110", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest3 = new OBDRequest("2111", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest4 = new OBDRequest("2112", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest5 = new OBDRequest("2113", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseDecoded += Get_ResponseDecoded;
		oBDRequest2.ResponseDecoded += Get_ResponseDecoded;
		oBDRequest3.ResponseDecoded += Get_ResponseDecoded;
		oBDRequest4.ResponseDecoded += Get_ResponseDecoded;
		oBDRequest5.ResponseDecoded += Get_ResponseDecoded;
		App.OBDReader.ReplaceQueue(new OBDRequest[5] { oBDRequest, oBDRequest2, oBDRequest3, oBDRequest4, oBDRequest5 });
		await App.OBDReader.WaitForCommandQueue();
		return CodingRequestResult.Success;
	}

	private void Get_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data == null || data.Length < 4)
		{
			return;
		}
		string ascii = BitHelpers.ByteArrayToHexString(data);
		while (ascii.Length > 7)
		{
			ascii = ascii.Substring(1);
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			switch (request.Command)
			{
			case "210F":
				ID1 = ascii;
				break;
			case "2110":
				ID2 = ascii;
				break;
			case "2111":
				ID3 = ascii;
				break;
			case "2112":
				ID4 = ascii;
				break;
			case "2113":
				ID5 = ascii;
				break;
			}
		});
	}

	private string BuildExecuteCommand()
	{
		byte[] first = new byte[2] { 0, 5 };
		byte[] second = ParseSensorId(ID1, 1);
		byte[] second2 = ParseSensorId(ID2, 2);
		byte[] second3 = ParseSensorId(ID3, 3);
		byte[] second4 = ParseSensorId(ID4, 4);
		string text = BitHelpers.ByteArrayToHexString(Enumerable.Concat(second: ParseSensorId(ID5, 5), first: first.Concat(second).Concat(second2).Concat(second3)
			.Concat(second4)).ToArray());
		if (PreWriteDataProcessor != null)
		{
			try
			{
				byte[] input = BitHelpers.ConvertHexToBytesX(text);
				text = BitHelpers.ByteArrayToHexString(PreWriteDataProcessor.ProcessData(input));
			}
			catch (Exception)
			{
			}
		}
		return text;
	}

	public override Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		string value2 = BuildExecuteCommand();
		return base.Execute(password, value2, UserFriendlyValue, progress, originalData, skipIfTheSameData);
	}
}
