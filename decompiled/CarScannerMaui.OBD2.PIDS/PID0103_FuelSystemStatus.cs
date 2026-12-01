using System;

namespace CarScannerMaui.OBD2.PIDS;

public class PID0103_FuelSystemStatus : PID
{
	public enum FuelSystemStatuses
	{
		OpenLoopDueToInsufficientEngineTemperature,
		ClosedLoopOK,
		OpenLoopDueToEngineLoadOrFuelCut,
		OpenLoopDueToSystemFailure,
		ClosedLoopButFail,
		None
	}

	private static string[] Fss_strings = new string[5]
	{
		PID.GetResourceString("PID_FSS_OpenLoopLowTemp"),
		PID.GetResourceString("PID_FSS_ClosedOK"),
		PID.GetResourceString("PID_FSS_OpenLoadOrFuelCut"),
		PID.GetResourceString("PID_FSS_OpenLoopFail"),
		PID.GetResourceString("PID_FSS_ClosedButFail")
	};

	private FuelSystemStatuses[] _Value = new FuelSystemStatuses[2]
	{
		FuelSystemStatuses.None,
		FuelSystemStatuses.None
	};

	public FuelSystemStatuses[] Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
			OnValueChanged();
		}
	}

	public PID0103_FuelSystemStatus()
		: base(PID.GetResourceString("PID_0103"), "0103")
	{
		Value = new FuelSystemStatuses[2]
		{
			FuelSystemStatuses.None,
			FuelSystemStatuses.None
		};
	}

	public static string GetFullCaption(FuelSystemStatuses fss)
	{
		if ((int)fss < Fss_strings.Length)
		{
			return Fss_strings[(int)fss];
		}
		return "Unknown";
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		FuelSystemStatuses[] array = new FuelSystemStatuses[2];
		switch (data[0])
		{
		case 1:
			array[0] = FuelSystemStatuses.OpenLoopDueToInsufficientEngineTemperature;
			break;
		case 2:
			array[0] = FuelSystemStatuses.ClosedLoopOK;
			break;
		case 4:
			array[0] = FuelSystemStatuses.OpenLoopDueToEngineLoadOrFuelCut;
			break;
		case 8:
			array[0] = FuelSystemStatuses.OpenLoopDueToSystemFailure;
			break;
		case 16:
			array[0] = FuelSystemStatuses.ClosedLoopButFail;
			break;
		default:
			array[0] = FuelSystemStatuses.None;
			break;
		}
		if (data.Length > 1)
		{
			switch (data[1])
			{
			case 1:
				array[1] = FuelSystemStatuses.OpenLoopDueToInsufficientEngineTemperature;
				break;
			case 2:
				array[1] = FuelSystemStatuses.ClosedLoopOK;
				break;
			case 4:
				array[1] = FuelSystemStatuses.OpenLoopDueToEngineLoadOrFuelCut;
				break;
			case 8:
				array[1] = FuelSystemStatuses.OpenLoopDueToSystemFailure;
				break;
			case 16:
				array[1] = FuelSystemStatuses.ClosedLoopButFail;
				break;
			default:
				array[1] = FuelSystemStatuses.None;
				break;
			}
		}
		else
		{
			array[1] = FuelSystemStatuses.None;
		}
		Value = array;
	}
}
