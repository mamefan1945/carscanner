using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Renault;

internal class RenaultFapVer2 : RenaultService31Base
{
	protected enum RegenStates
	{
		Finished,
		Aborted,
		Started,
		Unknown
	}

	protected string regenStateCommand = "3103020D00";

	protected MQBAdaptationOption opt_start;

	protected MQBAdaptationOption opt_stop;

	private double RPM;

	private double COOLANT;

	private double SOOT;

	protected RegenStates STATE = RegenStates.Unknown;

	public RenaultFapVer2()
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
		opt_start = new MQBAdaptationOption(Translate.GetString("coding_Start"), "3101020D00");
		opt_stop = new MQBAdaptationOption(Translate.GetString("coding_Stop"), "3102020D00");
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
		OBDRequest oBDRequest4 = new OBDRequest(regenStateCommand, "7E0", BeforeCommands, AfterCommands, Repeat: true);
		oBDRequest4.ResponseDecoded += RegenState_request_ResponseDecoded;
		oBDRequest4.ResponseMarker = "71";
		App.OBDReader.ReplaceQueue(new OBDRequest[4] { oBDRequest, oBDRequest4, oBDRequest2, oBDRequest3 });
	}

	protected virtual void RegenState_request_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length >= 4)
		{
			switch (data[3])
			{
			case 0:
				STATE = RegenStates.Finished;
				break;
			case 1:
				STATE = RegenStates.Aborted;
				break;
			case 2:
				STATE = RegenStates.Started;
				break;
			default:
				STATE = RegenStates.Unknown;
				break;
			}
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

	protected void UpdateStatusString()
	{
		StringBuilder stringBuilder = new StringBuilder(16);
		stringBuilder.Append("\n");
		stringBuilder.Append(Translate.GetString("coding_Renault_RegenState"));
		stringBuilder.Append(" ");
		switch (STATE)
		{
		case RegenStates.Finished:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_finished_not_started"));
			break;
		case RegenStates.Aborted:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_aborted"));
			break;
		case RegenStates.Started:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_started"));
			break;
		case RegenStates.Unknown:
			stringBuilder.Append(Translate.GetString("coding_Renault_RegenState_unknown"));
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
