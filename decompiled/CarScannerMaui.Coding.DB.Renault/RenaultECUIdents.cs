using System;
using System.Globalization;
using System.Text;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.Renault;

internal class RenaultECUIdents
{
	public string RequestHeader { get; set; } = "";

	public int diagversion { get; set; } = -1;

	public string supplier { get; set; } = "";

	public string version { get; set; } = "";

	public string soft { get; set; } = "";

	public bool IsEmpty
	{
		get
		{
			if (diagversion == -1 && supplier == "" && version == "" && soft == "")
			{
				return true;
			}
			return false;
		}
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is RenaultECUIdents))
		{
			return false;
		}
		RenaultECUIdents renaultECUIdents = (RenaultECUIdents)obj;
		if (RequestHeader == renaultECUIdents.RequestHeader && diagversion == renaultECUIdents.diagversion && supplier == renaultECUIdents.supplier && version == renaultECUIdents.version && soft == renaultECUIdents.soft)
		{
			return true;
		}
		return false;
	}

	public int PartiallyEqualsPoints(RenaultECUIdents target)
	{
		if (target == null)
		{
			return 0;
		}
		if (target.IsEmpty)
		{
			return 0;
		}
		if (RequestHeader != target.RequestHeader)
		{
			return 0;
		}
		int num = 0;
		int result;
		int result2;
		if (soft == target.soft)
		{
			num++;
		}
		else if (int.TryParse(soft, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result) && int.TryParse(target.soft, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2) && result == result2)
		{
			num++;
		}
		if (supplier == target.supplier)
		{
			num++;
		}
		int result3;
		int result4;
		if (version == target.version)
		{
			num++;
		}
		else if (int.TryParse(version, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result3) && int.TryParse(target.version, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result4) && result3 == result4)
		{
			num++;
		}
		if (diagversion == target.diagversion)
		{
			num++;
		}
		return num;
	}

	public bool PartiallyEquals(RenaultECUIdents target)
	{
		if (target == null)
		{
			return false;
		}
		if (target.IsEmpty)
		{
			return false;
		}
		if (RequestHeader != target.RequestHeader)
		{
			return false;
		}
		int num = 0;
		int result;
		int result2;
		if (soft == target.soft)
		{
			num++;
		}
		else if (int.TryParse(soft, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result) && int.TryParse(target.soft, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2) && result == result2)
		{
			num++;
		}
		if (supplier == target.supplier)
		{
			num++;
		}
		int result3;
		int result4;
		if (version == target.version)
		{
			num++;
		}
		else if (int.TryParse(version, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result3) && int.TryParse(target.version, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result4) && result3 == result4)
		{
			num++;
		}
		if (diagversion == target.diagversion)
		{
			num++;
		}
		if (num >= 3)
		{
			return true;
		}
		if (num >= 2 && supplier == target.supplier)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return 437812 * (diagversion.GetHashCode() + supplier.GetHashCode() + version.GetHashCode() + soft.GetHashCode());
	}

	public override string ToString()
	{
		return $"Header: {RequestHeader} {{diagversion: \"{diagversion}\" supplier: \"{supplier.Replace("\n", "\\n").Replace("\r", "\\r").Replace("\0", "")}\" version: \"{version.Replace("\n", "\\n").Replace("\r", "\\r").Replace("\0", "")}\" soft: \"{soft.Replace("\n", "\\n").Replace("\r", "\\r").Replace("\0", "")}\"}}";
	}

	public static RenaultECUIdents From2180(string requestHeader, byte[] data)
	{
		RenaultECUIdents renaultECUIdents = new RenaultECUIdents();
		try
		{
			renaultECUIdents.RequestHeader = requestHeader;
			renaultECUIdents.diagversion = data[5];
			renaultECUIdents.supplier = BitHelpers.ByteArrayToHexString(new byte[3]
			{
				data[6],
				data[7],
				data[8]
			});
			renaultECUIdents.soft = data[14].ToString("X2") + data[15].ToString("X2");
			renaultECUIdents.version = data[16].ToString("X2") + data[17].ToString("X2");
		}
		catch (Exception)
		{
		}
		return renaultECUIdents;
	}

	public static RenaultECUIdents FromLada220121(string requestHeader, byte[] data220121)
	{
		RenaultECUIdents renaultECUIdents = new RenaultECUIdents();
		try
		{
			char c = (char)data220121[5];
			if (char.IsNumber(c))
			{
				renaultECUIdents.diagversion = int.Parse(c.ToString());
			}
			renaultECUIdents.supplier = Encoding.ASCII.GetString(data220121).Trim().Replace("\0", "");
			renaultECUIdents.version = Encoding.ASCII.GetString(data220121).Trim().Replace("\0", "");
			renaultECUIdents.RequestHeader = requestHeader;
		}
		catch (Exception)
		{
		}
		return renaultECUIdents;
	}

	public static string GetSoftFromLada220125(byte[] data220125)
	{
		try
		{
			return BitHelpers.ByteArrayToHexString(data220125);
		}
		catch (Exception)
		{
			return "";
		}
	}
}
