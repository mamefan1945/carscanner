using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MQBSwapActivation : CustomizableCodingTemplate
{
	private string vinHex = "";

	private string vcrnHex = "";

	private string vinASCII = "";

	public MQBSwapActivation()
	{
		Name = "SWaP code: transfer code";
		Description = "You shoould have VALID SWaP code or unlocked MIB.";
		Translations.Add(new TranslationItem("ru", "SWaP code: запись кода", "Вам потребуется действительный SWaP код, либо взломанная мультимедийная система, принимающая недействительные коды."));
		RequestHeader = "773";
		ResponseHeader = "7DD";
		PasswordVisible = true;
		Password = "20103";
		PasswordHint = "20103";
		MakeChangesToInitialData = false;
		ReadModeAndAddress = "";
		WriteModeAndAddress = "2E3C01";
		OpenSessionCommand = "1040";
		PreWriteCommands = "22F198;22F199;22F1A0;22F1A1;2703;2704;2EF198;2EF199;2EF1A0;2EF1A1";
		PostWriteCommands = "3101C001";
		ValueType = AdaptationValueTypes.InputTextType;
		Group = CodingGroup.Multimedia;
		HasCurrentState = true;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		vinHex = "";
		vcrnHex = "";
		vinASCII = "";
		OBDRequest oBDRequest = new OBDRequest("0902", Repeat: false);
		oBDRequest.ResponseDecoded += VinReq_ResponseDecoded;
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest2 = new OBDRequest("223C0A", "773", BeforeCommands + ";ATSTFE", AfterCommands + ";ATSTDEF", Repeat: false);
		oBDRequest2.ResponseDecoded += VcrnReq_ResponseDecoded;
		App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest2 });
		await App.OBDReader.WaitForCommandQueue();
		if (string.IsNullOrEmpty(vinHex) && string.IsNullOrEmpty(vcrnHex))
		{
			CurrentState = "VIN=" + vinASCII + " VCRN=" + vcrnHex;
			return CodingRequestResult.Success;
		}
		return CodingRequestResult.UnknownError;
	}

	private void VcrnReq_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length != 0)
		{
			vcrnHex = BitHelpers.ByteArrayToHexString(data);
		}
	}

	private void VinReq_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length != 0)
		{
			vinHex = BitHelpers.ByteArrayToHexString(data.Skip(1).ToArray());
			vinASCII = Encoding.ASCII.GetString(data, 1, data.Length - 1);
		}
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (string.IsNullOrEmpty(value))
		{
			return CodingRequestResult.WrongInputValue;
		}
		string checked_value = value.Trim().Replace(" ", "");
		if (!string.IsNullOrEmpty(vinHex) && !IsVINCorrect(checked_value) && await (App.GetCurrentPage()?.DisplayAlert("WARNING!", "Your SWaP code contains VIN code, that is different from your car VIN.\nWould you like Car Scanner to put your car VIN code in the SWaP code?\nFixed SWaP code:\n" + ApplyVINToSWAP(checked_value), "Yes", "No, continue with my code")))
		{
			checked_value = ApplyVINToSWAP(checked_value);
		}
		if (!string.IsNullOrEmpty(vcrnHex) && !IsVCRNCorrect(checked_value) && await (App.GetCurrentPage()?.DisplayAlert("WARNING!", "Your SWaP code contains VCRN code, that is different from your MMI unit VCRN.\nWould you like Car Scanner to put correct VCRN code in the SWaP code?\nFixed SWaP code:\n" + ApplyVCRNToSWAP(checked_value), "Yes", "No, continue with my code")))
		{
			checked_value = ApplyVCRNToSWAP(checked_value);
		}
		try
		{
			BitHelpers.ConvertHexToBytesX(checked_value);
		}
		catch (Exception)
		{
			return CodingRequestResult.WrongInputValue;
		}
		return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, checked_value);
	}

	private string ApplyVCRNToSWAP(string swapcode)
	{
		try
		{
			return string.Concat(swapcode.Substring(0, 14), str2: swapcode.Substring(24), str1: vcrnHex);
		}
		catch (Exception)
		{
			return swapcode;
		}
	}

	private bool IsVCRNCorrect(string swapcode)
	{
		if (ApplyVCRNToSWAP(swapcode).Equals(swapcode))
		{
			return true;
		}
		return false;
	}

	private string ApplyVINToSWAP(string swapcode)
	{
		try
		{
			return string.Concat(swapcode.Substring(0, 24), str2: swapcode.Substring(58), str1: vinHex);
		}
		catch (Exception)
		{
			return swapcode;
		}
	}

	private bool IsVINCorrect(string swapcode)
	{
		if (ApplyVINToSWAP(swapcode).Equals(swapcode))
		{
			return true;
		}
		return false;
	}
}
