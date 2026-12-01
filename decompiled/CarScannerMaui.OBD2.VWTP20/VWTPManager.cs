using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarScannerMaui.OBD2.VWTP20;

internal class VWTPManager : IVWTPManager
{
	public static readonly char[] CmdSplitter = new char[1] { ':' };

	private Dictionary<string, VWTPECU> ECUs = new Dictionary<string, VWTPECU>();

	public void Clear()
	{
		ECUs.Clear();
	}

	public int GetFreeCRAChannel()
	{
		VWTPECU[] source = ECUs.Values.Where((VWTPECU vWTPECU) => vWTPECU.CurrentState != VWTPECU.ECUState.Disconnected).ToArray();
		for (int num = 768; num < 1023; num++)
		{
			string hex = num.ToString("X3");
			if (!source.Any((VWTPECU vWTPECU) => vWTPECU.ResponseHeader == hex))
			{
				return num;
			}
		}
		return 1023;
	}

	public async ValueTask<string> SendCommand(string cmd)
	{
		string[] array = cmd.Split(CmdSplitter, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 3)
		{
			return "NO DATA";
		}
		if (array[0] != "VWTP")
		{
			return "NO DATA";
		}
		string text = array[1];
		string cmd2 = array[2];
		if (!ECUs.TryGetValue(text, out VWTPECU value))
		{
			value = new VWTPECU(text, this);
			ECUs.Add(text, value);
		}
		string result = await value.SendCommand(cmd2);
		App.OBDReader.SetELM327_LastSentHeader("000");
		return result;
	}

	public static string UnitToCANAddress(string hex)
	{
		if (string.IsNullOrEmpty(hex))
		{
			return "";
		}
		hex = hex.ToUpperInvariant();
		switch (hex)
		{
		case "01":
		case "02":
		case "03":
			return hex;
		case "04":
			return "13";
		case "05":
			return "31";
		case "06":
			return "35";
		case "07":
			return "3F";
		case "08":
			return "2C";
		case "09":
			return "20";
		case "0D":
			return "24";
		case "0E":
			return "58";
		case "0F":
			return "4F";
		case "10":
			return "1D";
		case "11":
			return "15";
		case "13":
			return "0B";
		case "14":
			return "0C";
		case "15":
			return "05";
		case "16":
			return "2A";
		case "17":
			return "07";
		case "18":
			return "2F";
		case "19":
			return "1F";
		case "1C":
			return "40";
		case "1B":
			return "1E";
		case "1D":
			return "2B";
		case "1E":
			return "50";
		case "1F":
			return "5F";
		case "20":
			return "16";
		case "22":
			return "0A";
		case "23":
			return "0D";
		case "25":
			return "14";
		case "26":
			return "30";
		case "27":
			return "3E";
		case "28":
			return "45";
		case "29":
			return "38";
		case "2D":
			return "59";
		case "2E":
			return "54";
		case "2F":
			return "4C";
		case "32":
			return "18";
		case "34":
			return "04";
		case "36":
			return "26";
		case "37":
			return "5B";
		case "38":
			return "27";
		case "39":
			return "39";
		case "3C":
			return "1C";
		case "3D":
			return "3A";
		case "3E":
			return "62";
		case "42":
			return "22";
		case "44":
			return "09";
		case "46":
			return "21";
		case "47":
			return "53";
		case "48":
			return "37";
		case "4E":
			return "4C";
		case "4C":
			return "08";
		case "4F":
			return "28";
		case "52":
			return "23";
		case "53":
			return "19";
		case "55":
			return "06";
		case "56":
			return "52";
		case "57":
			return "57";
		case "59":
			return "41";
		case "5C":
			return "1A";
		case "5D":
			return "4B";
		case "5E":
			return "5E";
		case "5F":
			return "4D";
		case "61":
			return "33";
		case "62":
			return "24";
		case "63":
			return "46";
		case "65":
			return "29";
		case "66":
			return "36";
		case "67":
			return "5C";
		case "68":
			return "32";
		case "69":
			return "43";
		case "6C":
			return "49";
		case "6E":
			return "3D";
		case "6D":
			return "34";
		case "6F":
			return "3C";
		case "71":
			return "0E";
		case "72":
			return "25";
		case "73":
			return "47";
		case "74":
			return "1B";
		case "75":
			return "55";
		case "76":
			return "2D";
		case "77":
			return "5A";
		case "78":
			return "25";
		case "7D":
			return "2E";
		case "7E":
			return "48";
		case "7F":
			return "4E";
		default:
			return "";
		}
	}

	public static string CANAddressToUnit(string hex)
	{
		if (string.IsNullOrEmpty(hex))
		{
			return "";
		}
		hex = hex.ToUpperInvariant();
		switch (hex)
		{
		case "01":
		case "02":
		case "03":
			return hex;
		case "13":
			return "04";
		case "31":
			return "05";
		case "35":
			return "06";
		case "3F":
			return "07";
		case "2C":
			return "08";
		case "20":
			return "09";
		case "24":
			return "0D";
		case "58":
			return "0E";
		case "4F":
			return "0F";
		case "1D":
			return "10";
		case "15":
			return "11";
		case "0B":
			return "13";
		case "0C":
			return "14";
		case "05":
			return "15";
		case "2A":
			return "16";
		case "07":
			return "17";
		case "2F":
			return "18";
		case "1F":
			return "19";
		case "40":
			return "1C";
		case "1E":
			return "1B";
		case "2B":
			return "1D";
		case "50":
			return "1E";
		case "5F":
			return "1F";
		case "16":
			return "20";
		case "0A":
			return "22";
		case "0D":
			return "23";
		case "14":
			return "25";
		case "30":
			return "26";
		case "3E":
			return "27";
		case "45":
			return "28";
		case "38":
			return "29";
		case "59":
			return "2D";
		case "54":
			return "2E";
		case "4C":
			return "2F";
		case "18":
			return "32";
		case "04":
			return "34";
		case "26":
			return "36";
		case "5B":
			return "37";
		case "27":
			return "38";
		case "39":
			return "39";
		case "1C":
			return "3C";
		case "3A":
			return "3D";
		case "62":
			return "3E";
		case "22":
			return "42";
		case "09":
			return "44";
		case "21":
			return "46";
		case "53":
			return "47";
		case "37":
			return "48";
		case "08":
			return "4C";
		case "28":
			return "4F";
		case "23":
			return "52";
		case "19":
			return "53";
		case "06":
			return "55";
		case "52":
			return "56";
		case "57":
			return "57";
		case "41":
			return "59";
		case "1A":
			return "5C";
		case "4B":
			return "5D";
		case "5E":
			return "5E";
		case "4D":
			return "5F";
		case "33":
			return "61";
		case "46":
			return "63";
		case "29":
			return "65";
		case "36":
			return "66";
		case "5C":
			return "67";
		case "32":
			return "68";
		case "43":
			return "69";
		case "49":
			return "6C";
		case "3D":
			return "6E";
		case "34":
			return "6D";
		case "3C":
			return "6F";
		case "0E":
			return "71";
		case "25":
			return "72";
		case "47":
			return "73";
		case "1B":
			return "74";
		case "55":
			return "75";
		case "2D":
			return "76";
		case "5A":
			return "77";
		case "2E":
			return "7D";
		case "48":
			return "7E";
		case "4E":
			return "7F";
		default:
			return "";
		}
	}

	public static OBDRequest BuildRequest(string command, string unit, bool repeat)
	{
		return new OBDRequest("VWTP:" + unit + ":" + command, "000", "ATCAF0;ATV1;ATSP6;ATCM000", "ATSPDEF;ATCAF1;ATV0;ATAR", repeat);
	}
}
