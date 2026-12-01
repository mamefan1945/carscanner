using System;
using System.Collections;

namespace CarScannerMaui.OBD2.PIDS;

internal class PID_OxygenSensorsPresent : PID
{
	public bool[] Value { get; set; }

	public PID_OxygenSensorsPresent(string Command)
		: base("Oxygen sensors present", Command)
	{
		Value = new bool[8];
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		BitArray bitArray = new BitArray(data);
		for (int i = 0; i < Value.Length; i++)
		{
			Value[i] = bitArray.Get(i);
		}
		OnValueChanged();
	}
}
