using System;
using System.Collections.Generic;
using System.IO;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.DTC;

internal static class DTCDecoder
{
	public static List<DTCItemV2> DecodeData(OBDRequest request, string header, byte[] data)
	{
		DTCReadingMode dTCReadingMode = DTCReadingMode.Auto;
		List<DTCItemV2> result = new List<DTCItemV2>();
		if (!(request.Command == "03") && !(request.Command == "07") && !(request.Command == "0A") && !(request.Command == "13"))
		{
			if (request.Command == "19004000" && SharedSettings.Current.SelectedBrand == "KTM")
			{
				dTCReadingMode = DTCReadingMode.KWPMode18;
			}
			else if (request.Command.StartsWith("19", StringComparison.OrdinalIgnoreCase))
			{
				dTCReadingMode = DTCReadingMode.UDSMode19;
			}
			else if (request.Command.StartsWith("18", StringComparison.OrdinalIgnoreCase))
			{
				dTCReadingMode = DTCReadingMode.KWPMode18;
			}
			else if (request.Command.StartsWith("17", StringComparison.OrdinalIgnoreCase))
			{
				dTCReadingMode = DTCReadingMode.KWPMode18;
			}
			else if (request.Command.StartsWith("13", StringComparison.OrdinalIgnoreCase))
			{
				dTCReadingMode = ((request.ELMFormat == ELMFormat.CAN11bit || request.ELMFormat == ELMFormat.CAN29bit) ? DTCReadingMode.CAN : DTCReadingMode.ISO);
			}
			else if (App.OBDReader.IsNissanConsult2Protocol || request.Command == "A3")
			{
				dTCReadingMode = DTCReadingMode.NissanConsult2;
			}
			else
			{
				dTCReadingMode = ((!(request.Command == "1201")) ? DTCReadingMode.KWP_VAZ : DTCReadingMode.GM12);
			}
		}
		else
		{
			dTCReadingMode = ((App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit || App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit) ? DTCReadingMode.CAN : DTCReadingMode.ISO);
		}
		using (MemoryStream ms = new MemoryStream(data))
		{
			switch (dTCReadingMode)
			{
			case DTCReadingMode.CAN:
				DecodeCAN(ms, result, request, header);
				break;
			case DTCReadingMode.ISO:
				DecodeISO(ms, result, request, header);
				break;
			case DTCReadingMode.NissanConsult2:
				DecodeNissanConsult2(ms, result, request, header);
				break;
			case DTCReadingMode.UDSMode19:
				if (request.Command.StartsWith("190F") && SharedSettings.Current.HideArchiveDTC)
				{
					return result;
				}
				DecodeUDSMode19(ms, result, request, header);
				break;
			case DTCReadingMode.KWPMode18:
				DecodeKWPMode18(ms, result, request, header);
				break;
			case DTCReadingMode.GM12:
				DecodeGM12(ms, result, request, header);
				break;
			case DTCReadingMode.KWP_VAZ:
				break;
			}
		}
		return result;
	}

	private static void DecodeUDSMode19(MemoryStream ms, List<DTCItemV2> result, OBDRequest request, string header)
	{
		if (!request.Command.StartsWith("19D2") || (App.OBDReader.CurrentProtocolNumber != 1 && App.OBDReader.CurrentProtocolNumber != 2))
		{
			ms.ReadByte();
		}
		while (ms.Position <= ms.Length - 4)
		{
			try
			{
				byte[] array = new byte[3];
				ms.Read(array, 0, 3);
				byte statusByte = (byte)ms.ReadByte();
				if ((array[0] != 170 || array[1] != 170 || array[2] != 170) && (array[0] != 0 || array[1] != 0 || array[2] != 0) && (array[0] != 0 || array[1] != 0 || !request.Command.StartsWith("19D2") || (App.OBDReader.CurrentProtocolNumber != 1 && App.OBDReader.CurrentProtocolNumber != 2)))
				{
					if (request.Command.StartsWith("19") && (App.OBDReader.CurrentProtocolNumber == 1 || App.OBDReader.CurrentProtocolNumber == 2))
					{
						DTCItemV2 item = new DTCItemV2(new byte[2]
						{
							array[0],
							array[1]
						}, statusByte: array[2], requestHeader: request.Header, responseHeader: header, requestCommand: request.Command, extendedAddress: request.Payload);
						result.Add(item);
					}
					else
					{
						DTCItemV2 item2 = new DTCItemV2(array, request.Header, header, request.Command, statusByte, request.Payload);
						result.Add(item2);
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private static void DecodeKWPMode18(MemoryStream ms, List<DTCItemV2> result, OBDRequest request, string header)
	{
		ELMFormat eLMFormat = request.ELMFormat;
		if (eLMFormat == ELMFormat.Unknown)
		{
			eLMFormat = App.OBDReader.CurrentELMFormat;
		}
		if (request.Command == "18FFFFFF" && eLMFormat == ELMFormat.KWP && (SharedSettings.Current.SelectedBrand == "BMW" || SharedSettings.Current.SelectedBrand == "Mini"))
		{
			while (ms.Position <= ms.Length - 3)
			{
				byte[] array = new byte[2];
				ms.Read(array, 0, 2);
				byte statusByte = (byte)ms.ReadByte();
				if ((array[0] != 170 || array[1] != 170 || array[3] != 170) && (array[0] != 0 || array[1] != 0))
				{
					DTCItemV2 item = new DTCItemV2(array, request.Header, header, request.Command, statusByte, request.Payload);
					result.Add(item);
				}
			}
			return;
		}
		int num = ms.ReadByte();
		if (num == 0)
		{
			return;
		}
		int num2 = 0;
		while (ms.Position <= ms.Length - 3 && num2 < num)
		{
			byte[] array2 = new byte[2];
			ms.Read(array2, 0, 2);
			byte statusByte2 = (byte)ms.ReadByte();
			if ((array2[0] != 170 || array2[1] != 170 || array2[3] != 170) && (array2[0] != 0 || array2[1] != 0))
			{
				DTCItemV2 item2 = new DTCItemV2(array2, request.Header, header, request.Command, statusByte2, request.Payload);
				result.Add(item2);
			}
			num2++;
		}
	}

	private static void DecodeCAN(MemoryStream ms, List<DTCItemV2> result, OBDRequest request, string header)
	{
		int num = ms.ReadByte();
		if (num == 0)
		{
			return;
		}
		while (ms.Position <= ms.Length - 2)
		{
			byte[] array = new byte[2];
			ms.Read(array, 0, 2);
			if ((array[0] != 0 || array[1] != 0) && (array[0] != 170 || array[1] != 170))
			{
				DTCStatusHelper.DTCStatus status = DTCStatusHelper.DTCStatus.uds_bit3_confirmedDTC;
				if (request.Command == "07")
				{
					status = DTCStatusHelper.DTCStatus.uds_bit2_pendingDTC;
				}
				else if (request.Command == "0A")
				{
					status = DTCStatusHelper.DTCStatus.obd_0A_permanent;
				}
				DTCItemV2 item = new DTCItemV2(array, request.Header, header, request.Command, status, request.Payload);
				result.Add(item);
			}
			if (result.Count == num)
			{
				break;
			}
		}
	}

	private static void DecodeISO(MemoryStream ms, List<DTCItemV2> result, OBDRequest request, string header)
	{
		while (ms.Position <= ms.Length - 2)
		{
			byte[] array = new byte[2];
			ms.Read(array, 0, 2);
			if (array[0] != 0 || array[1] != 0)
			{
				DTCStatusHelper.DTCStatus status = DTCStatusHelper.DTCStatus.uds_bit3_confirmedDTC;
				if (request.Command == "07")
				{
					status = DTCStatusHelper.DTCStatus.uds_bit2_pendingDTC;
				}
				else if (request.Command == "0A")
				{
					status = DTCStatusHelper.DTCStatus.obd_0A_permanent;
				}
				DTCItemV2 item = new DTCItemV2(array, request.Header, header, request.Command, status, request.Payload);
				result.Add(item);
			}
		}
	}

	private static void DecodeNissanConsult2(MemoryStream ms, List<DTCItemV2> result, OBDRequest request, string header)
	{
		int num = ms.ReadByte();
		while (ms.Position <= ms.Length - 3)
		{
			byte[] array = new byte[3];
			ms.Read(array, 0, 3);
			_ = array[2];
			if (array[0] != 0 || array[1] != 0)
			{
				DTCStatusHelper.DTCStatus status = DTCStatusHelper.DTCStatus.uds_bit3_confirmedDTC;
				DTCItemV2 item = new DTCItemV2(array, request.Header, header, request.Command, status, request.Payload);
				result.Add(item);
			}
			if (result.Count == num)
			{
				break;
			}
		}
	}

	internal static DTCItemV2 DecodeGMA981(byte[] data, OBDRequest request, string header)
	{
		try
		{
			if (data == null || data.Length < 5)
			{
				return null;
			}
			if (data[0] != 129)
			{
				return null;
			}
			if (data[1] == 0 && data[2] == 0)
			{
				return null;
			}
			byte[] rawCode = new byte[2]
			{
				data[1],
				data[2]
			};
			byte b = data[3];
			DTCItemV2 dTCItemV = new DTCItemV2(statusByte: data[4], rawCode: rawCode, requestHeader: request.Header, responseHeader: header, requestCommand: request.Command, extendedAddress: "");
			string gMFailureType = GetGMFailureType(b);
			dTCItemV.Payload = gMFailureType;
			return dTCItemV;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void DecodeGM12(MemoryStream ms, List<DTCItemV2> result, OBDRequest request, string header)
	{
		if (ms.Position >= ms.Length)
		{
			return;
		}
		ms.ReadByte();
		while (ms.Position <= ms.Length - 4)
		{
			ms.ReadByte();
			byte[] array = new byte[2];
			ms.Read(array, 0, 2);
			int b = ms.ReadByte();
			if (array[0] != 0 || array[1] != 0)
			{
				DTCItemV2 dTCItemV = new DTCItemV2(array, request.Header, header, request.Command, DTCStatusHelper.DTCStatus.GM_Failure, request.Payload);
				string gMFailureType = GetGMFailureType(b);
				dTCItemV.Payload = gMFailureType;
				result.Add(dTCItemV);
			}
		}
	}

	private static string GetGMFailureType(int b)
	{
		int num = b >> 4;
		string text = "";
		switch (num)
		{
		case 0:
			text = "General Electrical Failures";
			break;
		case 1:
			text = "Additional General Electrical Failures";
			break;
		case 2:
			text = "FM/PWM (Frequency/Pulse Width Modulated) Failures";
			break;
		case 3:
			text = "ECU Internal Failures";
			break;
		case 4:
			text = "ECU Programming Failures";
			break;
		case 5:
			text = "Algorithm Based Failures";
			break;
		case 6:
			text = "Mechanical Failures";
			break;
		case 7:
			text = "Bus Signal/Message Failures";
			break;
		}
		string text2 = "";
		switch (b)
		{
		case 1:
			text2 = "short to battery";
			break;
		case 2:
			text2 = "short to ground";
			break;
		case 3:
			text2 = "voltage below threshold";
			break;
		case 4:
			text2 = "open circuit";
			break;
		case 5:
			text2 = "short to battery or open";
			break;
		case 6:
			text2 = "short to ground or open";
			break;
		case 7:
			text2 = "voltage above threshold";
			break;
		case 8:
			text2 = "signal invalid";
			break;
		case 9:
			text2 = "rate of change above threshold";
			break;
		case 10:
			text2 = "rate of change below threshold";
			break;
		case 11:
			text2 = "current above threshold";
			break;
		case 12:
			text2 = "current below threshold";
			break;
		case 13:
			text2 = "resistance above threshold";
			break;
		case 14:
			text2 = "resistance below threshold";
			break;
		case 15:
			text2 = "erratic";
			break;
		case 17:
			text2 = "above maximum threshold ";
			break;
		case 18:
			text2 = "below minimum threshold";
			break;
		case 19:
			text2 = "voltage low/high temperature ";
			break;
		case 20:
			text2 = "voltage high/low temperature";
			break;
		case 21:
			text2 = "signal rising time failure";
			break;
		case 22:
			text2 = "signal falling time failure";
			break;
		case 23:
			text2 = "signal shape/ waveform failure ";
			break;
		case 24:
			text2 = "signal amplitude < minimum";
			break;
		case 25:
			text2 = "signal amplitude > maximum ";
			break;
		case 26:
			text2 = "bias level out of range";
			break;
		case 27:
			text2 = "signal cross coupled";
			break;
		case 31:
			text2 = "intermittent";
			break;
		case 33:
			text2 = "incorrect period";
			break;
		case 34:
			text2 = "low time < minimum";
			break;
		case 35:
			text2 = "low time > maximum ";
			break;
		case 36:
			text2 = "high time < minimum";
			break;
		case 37:
			text2 = "high time > maximum";
			break;
		case 38:
			text2 = "frequency too low";
			break;
		case 39:
			text2 = "frequency too high";
			break;
		case 40:
			text2 = "incorrect frequency";
			break;
		case 41:
			text2 = "too few pulses";
			break;
		case 42:
			text2 = "too many pulses";
			break;
		case 43:
			text2 = "missing reference";
			break;
		case 49:
			text2 = "general checksum failure";
			break;
		case 50:
			text2 = "general memory failure ";
			break;
		case 51:
			text2 = "special memory failure ";
			break;
		case 52:
			text2 = "RAM failure";
			break;
		case 53:
			text2 = "ROM failure";
			break;
		case 54:
			text2 = "EEPROM failure";
			break;
		case 55:
			text2 = "watchdog/safety µC failure";
			break;
		case 56:
			text2 = "supervision software failure ";
			break;
		case 57:
			text2 = "internal electronic failure";
			break;
		case 58:
			text2 = "incorrect component installed ";
			break;
		case 59:
			text2 = "Internal Self Test Failed";
			break;
		case 60:
			text2 = "Internal Communications Failure";
			break;
		case 65:
			text2 = "operational software/calibration set not programmed";
			break;
		case 66:
			text2 = "calibration data set not programmed";
			break;
		case 67:
			text2 = "EEPROM error";
			break;
		case 68:
			text2 = "security access not activated ";
			break;
		case 69:
			text2 = "variant not programmed";
			break;
		case 70:
			text2 = "vehicle configuration not programmed";
			break;
		case 71:
			text2 = "VIN not programmed";
			break;
		case 72:
			text2 = "theft/security data not programmed";
			break;
		case 73:
			text2 = "RAM error";
			break;
		case 74:
			text2 = "checksum error";
			break;
		case 75:
			text2 = "calibration not learned";
			break;
		case 76:
			text2 = "DTC memory full";
			break;
		case 77:
			text2 = "stack overflow";
			break;
		case 83:
			text2 = "temperature low ";
			break;
		case 84:
			text2 = "temperature high";
			break;
		case 85:
			text2 = "expected number of transitions/events not reached";
			break;
		case 86:
			text2 = "allowable number of transitions/events exceeded";
			break;
		case 88:
			text2 = "incorrect reaction after event";
			break;
		case 89:
			text2 = "circuit/component protection time-out";
			break;
		case 90:
			text2 = "plausibility failure";
			break;
		case 97:
			text2 = "actuator stuck";
			break;
		case 98:
			text2 = "actuator stuck open";
			break;
		case 99:
			text2 = "actuator stuck closed";
			break;
		case 100:
			text2 = "actuator slipping";
			break;
		case 101:
			text2 = "emergency position not reachable";
			break;
		case 102:
			text2 = "wrong mounting position";
			break;
		case 103:
			text2 = "incorrect assembly ";
			break;
		case 113:
			text2 = "invalid serial data received";
			break;
		case 114:
			text2 = "alive counter incorrect/not updated";
			break;
		case 115:
			text2 = "parity error";
			break;
		case 116:
			text2 = "value of signal protection calculation incorrect";
			break;
		case 117:
			text2 = "signal above allowable range ";
			break;
		case 118:
			text2 = "signal below allowable range";
			break;
		case 127:
			text2 = "Erratic";
			break;
		}
		string text3 = text;
		if (!string.IsNullOrEmpty(text2))
		{
			text3 = text3 + ": " + text2;
		}
		text3 = text3.Trim();
		return text3 + " [0x" + b.ToString("X2") + "]";
	}
}
