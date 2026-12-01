using System.Text;

namespace CarScannerMaui.OBD2.PIDS;

public class DTCPIDItem
{
	public string Code { get; set; }

	public string Flags { get; set; } = "";

	public DTCPIDItem(string code)
	{
		Code = code;
	}

	public DTCPIDItem()
	{
	}

	public DTCPIDItem(string code, byte UDSFlags)
	{
		Code = code;
		Flags = GetUDSFlagsString(UDSFlags);
	}

	public static string GetUDSFlagsString(byte UDSFlags)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Translate.GetString("dtc_Status"));
		if ((UDSFlags & 1) == 1)
		{
			stringBuilder.AppendLine(Translate.GetString("dtc_uds_bit0_testFailed"));
		}
		if ((UDSFlags & 2) == 2)
		{
			stringBuilder.AppendLine(Translate.GetString("dtc_uds_bit1_testFailedThisOperationCycle"));
		}
		if ((UDSFlags & 4) == 4)
		{
			stringBuilder.AppendLine(Translate.GetString("dtc_uds_bit2_pendingDTC"));
		}
		if ((UDSFlags & 8) == 8)
		{
			stringBuilder.AppendLine(Translate.GetString("dtc_uds_bit3_confirmedDTC"));
		}
		if ((UDSFlags & 0x10) == 16)
		{
			stringBuilder.AppendLine(Translate.GetString("dtc_uds_bit4_testNotCompletedSinceLastClear"));
		}
		if ((UDSFlags & 0x20) == 32)
		{
			stringBuilder.AppendLine(Translate.GetString("dtc_uds_bit5_testFailedSinceLastClear"));
		}
		if ((UDSFlags & 0x40) == 64)
		{
			stringBuilder.AppendLine(Translate.GetString("dtc_uds_bit6_testNotCompletedThisOperationCycle"));
		}
		if ((UDSFlags & 0x80) == 128)
		{
			stringBuilder.AppendLine(Translate.GetString("dtc_uds_bit7_warningIndicatorRequested"));
		}
		return stringBuilder.ToString();
	}
}
