using System;

namespace CarScannerMaui.OBD2.PIDS;

public class PID014F_MaxValues : PID_MaxValues
{
	public PID014F_MaxValues()
		: base(PID.GetResourceString("PID_014F"), "014F")
	{
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		if (data[0] > 0)
		{
			PIDWithFloatValueFormula.EquivalenceRatioScalingPerBit = (double)(int)data[0] / 65535.0;
		}
		if (data[1] > 0)
		{
			PIDWithFloatValueFormula.OxygenSensorVoltageScalingPerBit = (double)(int)data[1] / 65535.0;
		}
		if (data[2] > 0)
		{
			PIDWithFloatValueFormula.OxygenSensorCurrentScalingPerBit = (double)(int)data[2] / 32768.0;
		}
		if (data[3] > 0)
		{
			PIDWithFloatValueFormula.IntakeManifoldAbsolutPressureScalingPerBit = (double)(int)data[3] * 10.0 / 255.0;
		}
	}
}
