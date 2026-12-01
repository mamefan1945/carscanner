using System;
using System.Linq;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2;

internal static class CAN29bitHelper
{
	public static string GetPossibleResponseHeaderFilter(string requestHeader, string brand, OBDRequest request)
	{
		if (request != null && request.BeforeCommands != null && request.BeforeCommands.Length != 0)
		{
			string text = request.BeforeCommands.FirstOrDefault((string text2) => text2.StartsWith("ATCRA", StringComparison.OrdinalIgnoreCase));
			if (text != null)
			{
				return text.ToUpperInvariant().Replace(" ", "").Replace("ATCRA", "")
					.Substring(6, 2);
			}
			if (request.BeforeCommands.FirstOrDefault((string text2) => text2.StartsWith("ATCF", StringComparison.OrdinalIgnoreCase)) != null && request.BeforeCommands.FirstOrDefault((string text2) => text2.StartsWith("ATCM", StringComparison.OrdinalIgnoreCase)) != null)
			{
				return "??";
			}
		}
		if (requestHeader.Length == 6)
		{
			return requestHeader.Substring(2, 2);
		}
		if (requestHeader.Length == 8)
		{
			return requestHeader.Substring(4, 2);
		}
		return "";
	}

	public static string GetPossibleResponseHeader(string requestHeader, string brand, OBDRequest request)
	{
		if (request != null && request.BeforeCommands != null && request.BeforeCommands.Length != 0)
		{
			string text = request.BeforeCommands.FirstOrDefault((string text2) => text2.StartsWith("ATCRA", StringComparison.OrdinalIgnoreCase));
			if (text != null)
			{
				return text.ToUpperInvariant().Replace(" ", "").Replace("ATCRA", "");
			}
			if (request.BeforeCommands.FirstOrDefault((string text2) => text2.StartsWith("ATCF", StringComparison.OrdinalIgnoreCase)) != null && request.BeforeCommands.FirstOrDefault((string text2) => text2.StartsWith("ATCM", StringComparison.OrdinalIgnoreCase)) != null)
			{
				return "??";
			}
		}
		if (requestHeader.Length == 6)
		{
			return App.OBDReader.ELMStatus.CAN29bitPriority + requestHeader.Substring(0, 2) + requestHeader.Substring(4, 2) + requestHeader.Substring(2, 2);
		}
		if (requestHeader.Length == 8)
		{
			return requestHeader.Substring(0, 4) + requestHeader.Substring(6, 2) + requestHeader.Substring(4, 2);
		}
		return "";
	}

	internal static void SetKeysForSTN(OBDRequest req)
	{
		string[] beforeCommands = req.BeforeCommands;
		if (beforeCommands != null && beforeCommands.Length != 0)
		{
			string header = req.Header;
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = beforeCommands.FirstOrDefault((string text9) => text9.StartsWith("ATCRA", StringComparison.OrdinalIgnoreCase));
			string text5 = beforeCommands.FirstOrDefault((string text9) => text9.StartsWith("ATCEA", StringComparison.OrdinalIgnoreCase) && text9 != "ATCEA");
			text3 = ((text4 == null) ? GetPossibleResponseHeader(header, SharedSettings.Current.SelectedBrand, req) : text4.Substring(5));
			text = ((text5 == null) ? "" : text5.Substring(5));
			string text6 = beforeCommands.FirstOrDefault((string text9) => text9.StartsWith("ATTA", StringComparison.OrdinalIgnoreCase));
			text2 = ((text6 == null) ? "" : text6.Substring(4));
			string text7 = beforeCommands.FirstOrDefault((string text9) => text9.StartsWith("ATFCSH", StringComparison.OrdinalIgnoreCase));
			string text8 = "";
			if (text7 != null)
			{
				text8 = text7.Substring(6);
				req.Keys["FC_HEADER"] = text8;
				req.Keys["RCV_HEADER"] = text3;
				req.Keys["EXT_ADDR"] = text;
				req.Keys["EXT_TA"] = text2;
				req.Keys["ST_FC_REQ"] = text8 + text;
				req.Keys["ST_FC_RES"] = text3 + text2;
			}
			if (!string.IsNullOrEmpty(text5))
			{
				string value = "STCAF1," + text;
				req.Keys[text5] = value;
			}
		}
	}
}
