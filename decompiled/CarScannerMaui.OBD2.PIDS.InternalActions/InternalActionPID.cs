namespace CarScannerMaui.OBD2.PIDS.InternalActions;

internal class InternalActionPID : CustomPID
{
	public override bool IsAvailable
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public static CustomPID PID_ActionReset()
	{
		return new InternalActionPID(Translate.GetString("PID_Action_ResetTrip"), Translate.GetString("PID_Action_ResetTripShort"), "INTERNAL:RESETFUELDISTANCESPEED")
		{
			Id = 904
		};
	}

	public InternalActionPID(string Name, string ShortName, string Command)
		: base(Name, ShortName, Command, "", "", UnitsHelper.Units.None, 0.0, 0.0, "", "", IsAction: true, Roles.None, CustomPIDType.Action, 0, 0, 0.0, 0.0, 0.0, IsSigned: false, IsFormulaHidden: false)
	{
	}
}
