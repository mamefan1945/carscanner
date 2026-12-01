using System.Collections.Generic;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;

internal class PID_EV_MinCellVoltage : CalculatedPIDV2
{
	private List<IPIDFloatValue> cells = new List<IPIDFloatValue>();

	public PID_EV_MinCellVoltage()
		: base("Min Cell Voltage", "EV_MIN_CELL_VOLTAGE", UnitsHelper.Units.volts, 0.0, 800.0, Roles.EV_MinCellVoltage)
	{
		Id = 803;
		ShortName = Name;
	}

	public override void Initialize()
	{
		cells.Clear();
		cells.AddRange(App.OBDReader.CurrentCarData.FindPIDsByRole(Roles.EV_CellVoltage));
		foreach (IPIDFloatValue cell in cells)
		{
			requiredPIDs.Add(cell);
		}
		if (cells.Count > 0)
		{
			DependencyPID = cells[cells.Count - 1];
		}
		if (SharedSettings.Current.ProfileUpdateAlias == "cc94f7e67ba44df38627d945c6e74220")
		{
			IsAvailable = false;
			requiredPIDs.Clear();
		}
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pid == DependencyPID)
		{
			double num = double.NaN;
			foreach (IPIDFloatValue cell in cells)
			{
				double num2 = cell.Value;
				if (cell.Units == UnitsHelper.Units.mV)
				{
					num2 /= 1000.0;
				}
				if (num2 != 0.0 && !(num2 >= 4.89) && double.IsFinite(num2))
				{
					if (double.IsNaN(num))
					{
						num = num2;
					}
					else if (double.IsFinite(num2) && num2 < num)
					{
						num = num2;
					}
				}
			}
			result = num;
			return true;
		}
		result = 0.0;
		return false;
	}
}
