using System.Globalization;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;

namespace CarScannerMaui.OBD2;

internal class OBDResponseAnalyzer
{
	public static ELMFormat AnalyzeResponse(string cmd, string reply0100)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string reply_marker = GetResponseMarkerFromCommand(cmd);
		string[] array = (from text in reply0100.Replace(" ", string.Empty).Split('\r')
			select OBDDataReader.FilterHexAndNewLineOnly(text.Trim()) into text
			where text.Length > 3 && text.Contains(reply_marker)
			select text).ToArray();
		string[] array2 = array;
		foreach (string line in array2)
		{
			num += GetCAN11bitPoints(reply_marker, line);
		}
		array2 = array;
		foreach (string line2 in array2)
		{
			num2 += GetCAN29bitPoints(reply_marker, line2);
		}
		array2 = array;
		foreach (string line3 in array2)
		{
			num3 += GetKWPPoints(reply_marker, line3);
		}
		if (num > num2 && num > num3)
		{
			return ELMFormat.CAN11bit;
		}
		if (num2 > num && num2 > num3)
		{
			return ELMFormat.CAN29bit;
		}
		if (num3 > num && num3 > num)
		{
			return ELMFormat.KWP;
		}
		return ELMFormat.Unknown;
	}

	private static int GetCAN11bitPoints(string response_marker, string line)
	{
		int num = 0;
		int num2 = line.IndexOf(response_marker);
		if (line[0] == '7')
		{
			num += 2;
		}
		if (line.Length % 2 != 0)
		{
			num += 2;
		}
		if (num2 == 5)
		{
			num += 2;
			int num3 = int.Parse(line.Substring(num2 - 2, 2), NumberStyles.AllowHexSpecifier);
			if ((line.Length - num2) / 2 == num3)
			{
				num += 2;
			}
		}
		if (num2 == 7 && line[3] == '1' && line[4] == '0')
		{
			num += 2;
		}
		if (line[1] == '7')
		{
			num = ((line[line.Length - 1] != line[0]) ? (num + 1) : (num + 2));
			if (num2 == 6)
			{
				num += 2;
			}
			if (num2 == 8 && line[4] == '1' && line[5] == '0')
			{
				num += 2;
			}
		}
		return num;
	}

	private static int GetCAN29bitPoints(string response_marker, string line)
	{
		int num = 0;
		int num2 = line.IndexOf(response_marker);
		if (line.Length % 2 == 0)
		{
			num++;
		}
		if (num2 == 10)
		{
			num += 2;
			int num3 = int.Parse(line.Substring(num2 - 2, 2), NumberStyles.AllowHexSpecifier);
			if ((line.Length - num2) / 2 == num3)
			{
				num += 2;
			}
		}
		if (num2 == 12 && line[8] == '1' && line[9] == '0')
		{
			num += 2;
		}
		return num;
	}

	private static int GetKWPPoints(string response_marker, string line)
	{
		int num = 0;
		int num2 = line.IndexOf(response_marker);
		if (line.Length % 2 == 0)
		{
			num++;
		}
		if (num2 == 6)
		{
			num += 2;
		}
		string text = line.Substring(line.Length - 2);
		if (BitHelpers.GetCheckSummHex(line.Substring(0, line.Length - 2)) == text)
		{
			num += 2;
		}
		return num;
	}

	private static string GetResponseMarkerFromCommand(string cmd)
	{
		int num = BitHelpers.ConvertHexToInt(cmd.Substring(0, 2));
		num += 64;
		if (cmd.Length == 2)
		{
			return num.ToString("X2", CultureInfo.InvariantCulture);
		}
		if (cmd.Length == 6)
		{
			if (cmd[0] == '0')
			{
				return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2);
			}
			return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2, 2);
		}
		return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2);
	}

	public static ELMFormat GetELMFormatFromProtocolNumber(int ProtocolNumber)
	{
		switch (ProtocolNumber)
		{
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 11:
			return ELMFormat.KWP;
		case 6:
		case 8:
		case 10:
		case 43:
			return ELMFormat.CAN11bit;
		case 7:
		case 9:
			return ELMFormat.CAN29bit;
		default:
			return ELMFormat.Unknown;
		}
	}

	public static int GetProtocolNumberFromInitString(string init_string)
	{
		int num = init_string.ToUpperInvariant().LastIndexOf("ATSP");
		if (num == -1)
		{
			return 0;
		}
		if (init_string.Length < num + 5)
		{
			return 0;
		}
		string input = init_string.Substring(num + 4, 1);
		try
		{
			return BitHelpers.ConvertHexToInt(input);
		}
		catch
		{
			return 0;
		}
	}

	public static int ParseProtocolNumberResponseString(string reply)
	{
		if (string.IsNullOrEmpty(reply))
		{
			return 0;
		}
		reply = reply.Replace("SEARCHING", "").Replace("STOPPED", "");
		StringBuilder stringBuilder = new StringBuilder(reply.Length);
		for (int num = 0; num < reply.Length; num++)
		{
			if (char.IsLetterOrDigit(reply, num))
			{
				stringBuilder.Append(reply[num]);
			}
		}
		reply = stringBuilder.ToString();
		return "0123456789ABCDEF".IndexOf(char.ToUpper(reply[reply.Length - 1]));
	}
}
