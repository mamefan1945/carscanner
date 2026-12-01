using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Renault;

internal class RenaultFapVer1 : RenaultService31Base
{
	private enum RegenStates
	{
		Wait_0,
		Heating_1,
		Regeneration_2,
		Cooling_3,
		SuccessFinish_4,
		Fail_5
	}

	private MQBAdaptationOption opt_start;

	private MQBAdaptationOption opt_stop;

	private double RPM;

	private double COOLANT;

	private double SOOT;

	private RegenStates STATE;

	public RenaultFapVer1()
	{
		Name = Translate.GetString("codingDB_DpfServiceRegenerationWhileStanding_Name");
		Description = Translate.GetString("coding_Renault_Warning");
		InnerDescription = Translate.GetString("coding_Renault_DPFRegen_InnerDescription");
		Group = CodingGroup.EngineAndPowertrain;
		RequestHeader = "7E0";
		ResponseHeader = "7E8";
		PasswordVisible = false;
		CloseSessionCommand = "10C0";
		WriteModeAndAddress = "";
		ReadModeAndAddress = "";
		HasCurrentState = true;
		MakeChangesToInitialData = false;
		Protocol = "6";
		ATST = "DEF";
		opt_start = new MQBAdaptationOption(Translate.GetString("coding_Start"), "310D00");
		opt_stop = new MQBAdaptationOption(Translate.GetString("coding_Stop"), "320D00");
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(opt_start);
		Options.Add(opt_stop);
		RPM = double.NaN;
		COOLANT = double.NaN;
		SOOT = double.NaN;
	}

	protected override void OnStatusUpdateRequested()
	{
		OBDRequest oBDRequest = new OBDRequest("22242C", "7E0", BeforeCommands, AfterCommands, Repeat: true);
		oBDRequest.ResponseDecoded += Soot_Request_ResponseDecoded;
		OBDRequest oBDRequest2 = new OBDRequest("010C", Repeat: true);
		oBDRequest2.ResponseDecoded += Rpm_request_ResponseDecoded;
		OBDRequest oBDRequest3 = new OBDRequest("0105", Repeat: true);
		oBDRequest3.ResponseDecoded += Coolant_request_ResponseDecoded;
		OBDRequest oBDRequest4 = new OBDRequest("222434", "7E0", BeforeCommands, AfterCommands, Repeat: true);
		oBDRequest4.ResponseDecoded += RegenState_request_ResponseDecoded;
		App.OBDReader.ReplaceQueue(new OBDRequest[4] { oBDRequest, oBDRequest4, oBDRequest2, oBDRequest3 });
	}

	private void RegenState_request_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length >= 1)
		{
			switch (data[0])
			{
			case 0:
				STATE = RegenStates.Wait_0;
				break;
			case 1:
				STATE = RegenStates.Heating_1;
				break;
			case 2:
				STATE = RegenStates.Regeneration_2;
				break;
			case 3:
				STATE = RegenStates.Cooling_3;
				break;
			case 4:
				STATE = RegenStates.SuccessFinish_4;
				break;
			case 5:
				STATE = RegenStates.Fail_5;
				break;
			}
		}
		UpdateStatusString();
	}

	private void Coolant_request_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length >= 1)
		{
			COOLANT = data[0] - 40;
		}
		else
		{
			COOLANT = double.NaN;
		}
		UpdateStatusString();
	}

	private void Rpm_request_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length >= 2)
		{
			double num = data[0] * 256 + data[1];
			RPM = num / 4.0;
		}
		else
		{
			RPM = double.NaN;
		}
		UpdateStatusString();
	}

	private void Soot_Request_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length >= 2)
		{
			double num = data[0] * 256 + data[1];
			SOOT = num / 100.0;
		}
		else
		{
			SOOT = double.NaN;
		}
		UpdateStatusString();
	}

	private void UpdateStatusString()
	{
		StringBuilder stringBuilder = new StringBuilder(16);
		stringBuilder.Append("\n");
		stringBuilder.Append(Translate.GetString("coding_Renault_RegenState"));
		stringBuilder.Append(" ");
		switch (STATE)
		{
		case RegenStates.Wait_0:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_waiting"));
			break;
		case RegenStates.Heating_1:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_heating"));
			break;
		case RegenStates.Regeneration_2:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_regeneration"));
			break;
		case RegenStates.Cooling_3:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_cooling"));
			break;
		case RegenStates.SuccessFinish_4:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_success"));
			break;
		case RegenStates.Fail_5:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_fail"));
			break;
		}
		stringBuilder.Append("\n");
		stringBuilder.Append(Translate.GetString("PID_010C"));
		stringBuilder.Append(": ");
		if (double.IsNaN(RPM))
		{
			stringBuilder.Append("n/a");
		}
		else
		{
			stringBuilder.Append(RPM.ToString());
		}
		stringBuilder.Append("\n");
		stringBuilder.Append(Translate.GetString("PID_0105"));
		stringBuilder.Append(": ");
		if (double.IsNaN(COOLANT))
		{
			stringBuilder.Append("n/a");
		}
		else
		{
			stringBuilder.Append(COOLANT.ToString());
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("DPF Soot: ");
		if (double.IsNaN(SOOT))
		{
			stringBuilder.Append("n/a");
		}
		else
		{
			stringBuilder.Append(SOOT.ToString());
		}
		string result = stringBuilder.ToString();
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			CurrentState = result;
		});
	}
}
