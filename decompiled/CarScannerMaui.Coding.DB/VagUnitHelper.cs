using System;
using System.Globalization;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB;

internal static class VagUnitHelper
{
	public static bool IsVag(string brand)
	{
		if (!(brand == "Audi") && !(brand == "Bentley") && !(brand == "Bugatti") && !(brand == "Jetta"))
		{
			switch (brand)
			{
			case "Porsche":
			case "Seat":
			case "Skoda":
			case "Volkswagen":
			case "Jetta":
			case "Cupra":
				break;
			default:
				return false;
			}
		}
		return true;
	}

	public static string BrandToVAG(string brand)
	{
		if (IsVag(brand))
		{
			return "VAG";
		}
		return brand;
	}

	public static string GetResponseHeaderForMQBUnit(string unit)
	{
		unit = unit.ToUpperInvariant();
		if (unit.Length == 3)
		{
			return GetResponseHeaderForMQBUnitFromRequestHeader(unit);
		}
		return GetResponseHeaderForMQBUnitFromRequestHeader(GetRequestHeaderForMQBUnit(unit));
	}

	private static string GetResponseHeaderForMQBUnitFromRequestHeader(string requestHeader)
	{
		if (requestHeader.Length == 8 && uint.TryParse(requestHeader, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return (result + 131072).ToString("X8");
		}
		return CAN11bitHelper.GetPossibleResponseHeader(requestHeader, "Audi", null);
	}

	public static string GetRequestHeaderForMQBUnit(string unit)
	{
		unit = unit.ToUpperInvariant();
		if (unit.Length < 2)
		{
			unit = "0" + unit;
		}
		return unit switch
		{
			"01" => "7E0", 
			"02" => "7E1", 
			"03" => "713", 
			"04" => "712", 
			"05" => "732", 
			"06" => "74D", 
			"08" => "746", 
			"09" => "70E", 
			"0E" => "770", 
			"10" => "70A", 
			"11" => "7E2", 
			"13" => "757", 
			"14" => "772", 
			"15" => "715", 
			"16" => "70C", 
			"17" => "714", 
			"18" => "76A", 
			"19" => "710", 
			"1B" => "716", 
			"20" => "730", 
			"21" => "728", 
			"22" => "70F", 
			"23" => "73B", 
			"25" => "711", 
			"26" => "72D", 
			"28" => "71A", 
			"32" => "71E", 
			"34" => "755", 
			"36" => "74C", 
			"37" => "76C", 
			"3C" => "74E", 
			"3D" => "72C", 
			"42" => "74A", 
			"44" => "712", 
			"47" => "76F", 
			"52" => "74B", 
			"55" => "754", 
			"57" => "76D", 
			"51" => "7E6", 
			"53" => "752", 
			"5F" => "773", 
			"65" => "70B", 
			"69" => "747", 
			"6C" => "769", 
			"6С" => "6B8", 
			"6D" => "723", 
			"6F" => "745", 
			"71" => "71D", 
			"75" => "767", 
			"76" => "70A", 
			"77" => "76B", 
			"7F" => "75A", 
			"82" => "71B", 
			"94" => "6BC", 
			"95" => "784", 
			"A5" => "74F", 
			"BB" => "73E", 
			"BC" => "73F", 
			"B7" => "732", 
			"46" => "17FC008B", 
			"4B" => "17FC00A9", 
			"74" => "17FC0080", 
			_ => throw new Exception("Unknown VAG unit " + unit), 
		};
	}

	internal static string GetUnitIdFromRequestHeader(string requestHeader)
	{
		return requestHeader switch
		{
			"7E0" => "01", 
			"7E1" => "02", 
			"713" => "03", 
			"712" => "44", 
			"732" => "05", 
			"74D" => "06", 
			"746" => "08", 
			"70E" => "09", 
			"770" => "0E", 
			"70A" => "10", 
			"7E2" => "11", 
			"757" => "13", 
			"772" => "14", 
			"715" => "15", 
			"70C" => "16", 
			"714" => "17", 
			"76A" => "18", 
			"710" => "19", 
			"716" => "1B", 
			"730" => "20", 
			"728" => "21", 
			"70F" => "22", 
			"73B" => "23", 
			"711" => "25", 
			"72D" => "26", 
			"71A" => "28", 
			"71E" => "32", 
			"755" => "34", 
			"74C" => "36", 
			"76C" => "37", 
			"74E" => "3C", 
			"72C" => "3D", 
			"74A" => "42", 
			"76F" => "47", 
			"74B" => "52", 
			"754" => "55", 
			"76D" => "57", 
			"7E6" => "51", 
			"752" => "53", 
			"773" => "5F", 
			"70B" => "65", 
			"747" => "69", 
			"769" => "6C", 
			"6B8" => "6С", 
			"723" => "6D", 
			"745" => "6F", 
			"71D" => "71", 
			"767" => "75", 
			"76B" => "77", 
			"75A" => "7F", 
			"71B" => "82", 
			"6BC" => "94", 
			"784" => "95", 
			"74F" => "A5", 
			"73E" => "BB", 
			"73F" => "BC", 
			"17FC008B" => "46", 
			"17FC00A9" => "4B", 
			"17FC0080" => "74", 
			_ => "", 
		};
	}
}
