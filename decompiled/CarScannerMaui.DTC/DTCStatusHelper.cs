using System.Collections.Generic;
using System.Text;

namespace CarScannerMaui.DTC;

public static class DTCStatusHelper
{
	public enum DTCStatus
	{
		uds_bit0_testFailed,
		uds_bit1_testFailedThisOperationCycle,
		uds_bit2_pendingDTC,
		uds_bit3_confirmedDTC,
		uds_bit4_testNotCompletedSinceLastClear,
		uds_bit5_testFailedSinceLastClear,
		uds_bit6_testNotCompletedThisOperationCycle,
		uds_bit7_warningIndicatorRequested,
		obd_0A_permanent,
		kwp2000_bit0_pendingFaultPresent,
		kwp2000_bit1_pendingFaultState,
		kwp2000_bit2_testRunning,
		kwp2000_bit3_testInhibit,
		kwp2000_bit4_testReadiness,
		kwp2000_bit5_DTCStorageState,
		kwp2000_bit6_validatedFaultPresent,
		kwp2000_bit7_validatedFaultState,
		GM_Failure,
		GM_bit7_warningIndicatorRequestedState,
		GM_bit6_currentDTCSincePowerUp,
		GM_bit5_testNotPassedSinceCurrentPowerUp,
		GM_bit4_historyDTC,
		GM_bit3_testFailedSinceDTCCleared,
		GM_bit2_testNotPassedSinceDTCCleared,
		GM_bit1_currentDTC,
		GM_bit0_DTCSupportedByCalibration
	}

	public static List<DTCStatus> GetStatuses(byte data, string command)
	{
		if (string.IsNullOrEmpty(command))
		{
			return new List<DTCStatus>(0);
		}
		if (command.StartsWith("19") && App.OBDReader.CurrentProtocolNumber != 1 && App.OBDReader.CurrentProtocolNumber != 2)
		{
			return GetUDSStatuses(data);
		}
		if (command.StartsWith("18") || command.StartsWith("17") || command.StartsWith("13"))
		{
			return GetKWP2000Statuses(data);
		}
		if (command == "0A")
		{
			return new List<DTCStatus>(1) { DTCStatus.obd_0A_permanent };
		}
		if (command.StartsWith("19") && (App.OBDReader.CurrentProtocolNumber == 1 || App.OBDReader.CurrentProtocolNumber == 2))
		{
			return GetKWP2000Statuses(data);
		}
		if (command.StartsWith("A981") || command.StartsWith("03A981"))
		{
			return GetGMA981Status(data);
		}
		return new List<DTCStatus>(0);
	}

	public static List<DTCStatus> GetGMA981Status(byte flags)
	{
		List<DTCStatus> list = new List<DTCStatus>(8);
		if ((flags & 1) == 1)
		{
			list.Add(DTCStatus.GM_bit0_DTCSupportedByCalibration);
		}
		if ((flags & 2) == 2)
		{
			list.Add(DTCStatus.GM_bit1_currentDTC);
		}
		if ((flags & 4) == 4)
		{
			list.Add(DTCStatus.GM_bit2_testNotPassedSinceDTCCleared);
		}
		if ((flags & 8) == 8)
		{
			list.Add(DTCStatus.GM_bit3_testFailedSinceDTCCleared);
		}
		if ((flags & 0x10) == 16)
		{
			list.Add(DTCStatus.GM_bit4_historyDTC);
		}
		if ((flags & 0x20) == 32)
		{
			list.Add(DTCStatus.GM_bit5_testNotPassedSinceCurrentPowerUp);
		}
		if ((flags & 0x40) == 64)
		{
			list.Add(DTCStatus.GM_bit6_currentDTCSincePowerUp);
		}
		if ((flags & 0x80) == 128)
		{
			list.Add(DTCStatus.GM_bit7_warningIndicatorRequestedState);
		}
		return list;
	}

	public static List<DTCStatus> GetKWP2000Statuses(byte KWP2000Flags)
	{
		List<DTCStatus> list = new List<DTCStatus>(8);
		if ((KWP2000Flags & 1) == 1)
		{
			list.Add(DTCStatus.kwp2000_bit0_pendingFaultPresent);
		}
		if ((KWP2000Flags & 2) == 2)
		{
			list.Add(DTCStatus.kwp2000_bit1_pendingFaultState);
		}
		if ((KWP2000Flags & 4) == 4)
		{
			list.Add(DTCStatus.kwp2000_bit2_testRunning);
		}
		if ((KWP2000Flags & 8) == 8)
		{
			list.Add(DTCStatus.kwp2000_bit3_testInhibit);
		}
		if ((KWP2000Flags & 0x10) == 16)
		{
			list.Add(DTCStatus.kwp2000_bit4_testReadiness);
		}
		if ((KWP2000Flags & 0x20) == 32)
		{
			list.Add(DTCStatus.kwp2000_bit5_DTCStorageState);
		}
		if ((KWP2000Flags & 0x40) == 64)
		{
			list.Add(DTCStatus.kwp2000_bit6_validatedFaultPresent);
		}
		if ((KWP2000Flags & 0x80) == 128)
		{
			list.Add(DTCStatus.kwp2000_bit7_validatedFaultState);
		}
		return list;
	}

	public static List<DTCStatus> GetUDSStatuses(byte UDSFlags)
	{
		List<DTCStatus> list = new List<DTCStatus>(8);
		if ((UDSFlags & 1) == 1)
		{
			list.Add(DTCStatus.uds_bit0_testFailed);
		}
		if ((UDSFlags & 2) == 2)
		{
			list.Add(DTCStatus.uds_bit1_testFailedThisOperationCycle);
		}
		if ((UDSFlags & 4) == 4)
		{
			list.Add(DTCStatus.uds_bit2_pendingDTC);
		}
		if ((UDSFlags & 8) == 8)
		{
			list.Add(DTCStatus.uds_bit3_confirmedDTC);
		}
		if ((UDSFlags & 0x10) == 16)
		{
			list.Add(DTCStatus.uds_bit4_testNotCompletedSinceLastClear);
		}
		if ((UDSFlags & 0x20) == 32)
		{
			list.Add(DTCStatus.uds_bit5_testFailedSinceLastClear);
		}
		if ((UDSFlags & 0x40) == 64)
		{
			list.Add(DTCStatus.uds_bit6_testNotCompletedThisOperationCycle);
		}
		if ((UDSFlags & 0x80) == 128)
		{
			list.Add(DTCStatus.uds_bit7_warningIndicatorRequested);
		}
		return list;
	}

	public static string GetTitle(DTCStatus status)
	{
		switch (status)
		{
		case DTCStatus.uds_bit0_testFailed:
			return Translate.GetString("dtc_uds_bit0_testFailed");
		case DTCStatus.uds_bit1_testFailedThisOperationCycle:
			return Translate.GetString("dtc_uds_bit1_testFailedThisOperationCycle");
		case DTCStatus.uds_bit2_pendingDTC:
			return Translate.GetString("dtc_uds_bit2_pendingDTC");
		case DTCStatus.uds_bit3_confirmedDTC:
			return Translate.GetString("dtc_uds_bit3_confirmedDTC");
		case DTCStatus.uds_bit4_testNotCompletedSinceLastClear:
			return Translate.GetString("dtc_uds_bit4_testNotCompletedSinceLastClear");
		case DTCStatus.uds_bit5_testFailedSinceLastClear:
			return Translate.GetString("dtc_uds_bit5_testFailedSinceLastClear");
		case DTCStatus.uds_bit6_testNotCompletedThisOperationCycle:
			return Translate.GetString("dtc_uds_bit6_testNotCompletedThisOperationCycle");
		case DTCStatus.uds_bit7_warningIndicatorRequested:
			return Translate.GetString("dtc_uds_bit7_warningIndicatorRequested");
		case DTCStatus.obd_0A_permanent:
			return Translate.GetString("dtc_PermanentDTC");
		case DTCStatus.GM_Failure:
			return "GM failure record";
		default:
		{
			string key = status.ToString();
			if (Translate.HasString(key))
			{
				return Translate.GetString(key);
			}
			return "";
		}
		}
	}

	private static string GetUDSFlagsString(byte UDSFlags)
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
