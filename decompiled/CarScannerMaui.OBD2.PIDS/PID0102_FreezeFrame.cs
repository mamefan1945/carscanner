using System;
using System.Globalization;

namespace CarScannerMaui.OBD2.PIDS;

internal class PID0102_FreezeFrame : PIDWithStringValue
{
	public PID0102_FreezeFrame()
		: base(PID.GetResourceString("PID_FreezeFrameDTC"), "0102", (byte[] data) => string.Empty)
	{
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = TimeStamp;
		foreach (byte b2 in data)
		{
			Value += b2.ToString("X2", CultureInfo.InvariantCulture);
		}
		OnValueChanged();
	}
}
