using System;

namespace CarScannerMaui.OBD2.PIDS;

public class PID0150_MAFMaxValues : PID_MaxValues
{
	public PID0150_MAFMaxValues()
		: base(PID.GetResourceString("PID_0150"), "0150")
	{
	}

	public override void Decode(byte[] data, TimeSpan timeSpan, string response_header)
	{
		TimeStamp = timeSpan;
		if (data[0] > 0)
		{
			PIDWithFloatValueFormula.MAFScalingPerBit = (double)(int)data[0] * 10.0 / 65535.0;
		}
		else if (data[0] == 0)
		{
			PIDWithFloatValueFormula.MAFScalingPerBit = 0.01;
		}
	}
}
