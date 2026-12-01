using System;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.Subaru;

internal class SubaruResetSaS : CustomizableCodingTemplate
{
	public override bool HasCurrentState
	{
		get
		{
			return true;
		}
		set
		{
			base.HasCurrentState = value;
		}
	}

	public SubaruResetSaS()
	{
		Name = "VSC (VDC) Steering Angle Centering Mode";
		Description = "Compatibility not tested, highly possible 2014-2019 MY";
		InnerDescription = "C1711 steering angle sensor\r\nC0071 steering angle sensor malfunction\r\nNO SIGNAL FROM STEERING ANGLE SENSOR";
		RequestHeader = "7B0";
		ResponseHeader = "7B8";
		Options.Add(new MQBAdaptationOption("Start", "24", new TranslationItem("ru", "Запуск")));
		MakeChangesToInitialData = false;
		WriteModeAndAddress = "310100";
		ReadModeAndAddress = "";
		PostWriteCommands = "3E;3E;31030024";
		PasswordVisible = false;
	}

	public override Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		OBDRequest oBDRequest = new OBDRequest("221029", "7B0", "", "", Repeat: true);
		oBDRequest.ResponseDecoded += Req_ResponseDecoded;
		App.OBDReader.ReplaceQueue(oBDRequest);
		return base.UpdateCurrentState(password, progress);
	}

	private void Req_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length >= 2)
		{
			short value = (short)(data[0] * 256 + data[1]);
			CurrentState = $"Current angle = {value}°";
		}
		else
		{
			CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		}
	}
}
