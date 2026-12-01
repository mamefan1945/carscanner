using System.Globalization;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui;

public class PIDAdapter
{
	public string Name { get; set; }

	public string Value { get; set; }

	public string Units { get; set; }

	public PIDAdapter(PID pid)
	{
		Value = "";
		Units = "";
		Name = pid.Name;
		if (pid is IPIDFloatValue)
		{
			IPIDFloatValue iPIDFloatValue = pid as IPIDFloatValue;
			Value = UnitsHelper.GetValue(iPIDFloatValue.Value, iPIDFloatValue.Units).ToString(CultureInfo.InvariantCulture);
			Units = UnitsHelper.GetCaption(iPIDFloatValue.Units).ToString();
		}
		else if (pid is PIDWithStringValue)
		{
			Value = (pid as PIDWithStringValue).Value;
		}
		else if (pid is PID_Status)
		{
			PID0101DataItem value = (pid as PID_Status).Value;
			if (value != null)
			{
				Value = value.ToString();
			}
		}
		else if (pid is PID0103_FuelSystemStatus)
		{
			PID0103_FuelSystemStatus pID0103_FuelSystemStatus = pid as PID0103_FuelSystemStatus;
			Value = PID0103_FuelSystemStatus.GetFullCaption(pID0103_FuelSystemStatus.Value[0]);
			if (pID0103_FuelSystemStatus.Value[1] != PID0103_FuelSystemStatus.FuelSystemStatuses.None)
			{
				Value = Value + "\r\n" + PID0103_FuelSystemStatus.GetFullCaption(pID0103_FuelSystemStatus.Value[1]);
			}
		}
	}
}
