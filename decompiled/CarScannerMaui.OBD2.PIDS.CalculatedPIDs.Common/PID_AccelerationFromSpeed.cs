using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_AccelerationFromSpeed : CalculatedPIDV2
{
	private List<KeyValuePair<TimeSpan, double>> DataCollection = new List<KeyValuePair<TimeSpan, double>>(SharedSettings.Current.AccelerationItems);

	private IPIDFloatValue SpeedPID;

	public PID_AccelerationFromSpeed()
		: base(PID.GetResourceString("PID_ACCELERATION"), "ACCELERATION_FROM_SPEED", UnitsHelper.Units.m_sec2)
	{
		Minimum = 0.0;
		Maximum = 150.0;
		Command = "ACCELERATION_FROM_SPEED";
		Id = 236;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		DataCollection.Add(new KeyValuePair<TimeSpan, double>(SpeedPID.TimeStamp, SpeedPID.Value));
		if (DataCollection.Count > SharedSettings.Current.AccelerationItems)
		{
			DataCollection.RemoveAt(0);
		}
		if (DataCollection.Count < SharedSettings.Current.AccelerationItems)
		{
			result = 0.0;
			return false;
		}
		bool flag = true;
		double num = DataCollection[0].Value;
		for (int num2 = 1; num2 < DataCollection.Count; num2++)
		{
			double value = DataCollection[num2].Value;
			if (value >= num)
			{
				num = value;
				continue;
			}
			flag = false;
			break;
		}
		bool flag2 = true;
		if (!flag)
		{
			for (int num3 = 1; num3 < DataCollection.Count; num3++)
			{
				double value2 = DataCollection[num3].Value;
				if (value2 <= num)
				{
					num = value2;
					continue;
				}
				flag2 = false;
				break;
			}
		}
		if (flag | flag2)
		{
			double value3 = DataCollection[0].Value;
			double num4 = (DataCollection[DataCollection.Count - 1].Value - value3) / 3.6;
			double totalSeconds = (DataCollection[DataCollection.Count - 1].Key - DataCollection[0].Key).TotalSeconds;
			double num5 = num4 / totalSeconds;
			result = num5;
			return true;
		}
		result = 0.0;
		return false;
	}

	public override void Initialize()
	{
		SpeedPID = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed, App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 13) as IPIDFloatValue);
		DependencyPID = SpeedPID;
		base.Initialize();
	}

	public override void ResetValues()
	{
		DataCollection.Clear();
		SetValue(0.0);
	}
}
