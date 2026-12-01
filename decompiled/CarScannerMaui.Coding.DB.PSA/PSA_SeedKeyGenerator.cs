using System;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.PSA;

internal static class PSA_SeedKeyGenerator
{
	private static string _password = "";

	public static string getKey(string seedTXT, string appKeyTXT)
	{
		string[] array = new string[4]
		{
			seedTXT.Substring(0, 2),
			seedTXT.Substring(2, 2),
			seedTXT.Substring(4, 2),
			seedTXT.Substring(6, 2)
		};
		string[] array2 = new string[2]
		{
			appKeyTXT.Substring(0, 2),
			appKeyTXT.Substring(2, 2)
		};
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		long num6 = 0L;
		long num7 = 0L;
		num = int.Parse(array2[0] + array2[1], NumberStyles.HexNumber);
		long num8 = int.Parse(array2[1] + "00" + array2[0] + array2[1], NumberStyles.HexNumber) * 170;
		if (num > 32767)
		{
			num2 = 3088515809u * (0xFFFFFFFF0000L | num) >> 32;
			num2 = ((0xFFFF0000u | (num2 & 0xFFFF)) >> 7) + 4261412864u;
		}
		else
		{
			num2 = 3088515809u * num >> 32 >> 7;
		}
		num3 = ((num2 + (num2 >> 31)) & 0xFFFF) * 30323;
		num4 = num8 - num3;
		if ((num4 & 0xFFFF) > 32767)
		{
			num4 += 30323;
		}
		num5 = num4 & 0xFFFF;
		num = int.Parse(array[0] + array[3], NumberStyles.HexNumber);
		long num9 = num * 171;
		if (num > 32767)
		{
			num2 = 3105965051u * (0xFFFFFFFF0000L | num) >> 32;
			num2 = ((0xFFFF0000u | (num2 & 0xFFFF)) >> 7) + 4261412864u;
		}
		else
		{
			num2 = 3105965051u * num >> 32 >> 7;
		}
		num3 = ((num2 + (num2 >> 31)) & 0xFFFF) * 30269;
		num4 = num9 - num3;
		if ((num4 & 0xFFFF) > 32767)
		{
			num4 += 30269;
		}
		num4 &= 0xFFFF;
		num6 = num4 | num5;
		num = int.Parse(array[1] + array[2], NumberStyles.HexNumber);
		long num10 = num * 170;
		if (num > 32767)
		{
			num2 = 3088515809u * (0xFFFFFFFF0000L | num) >> 32;
			num2 = ((0xFFFF0000u | (num2 & 0xFFFF)) >> 7) + 4261412864u;
		}
		else
		{
			num2 = 3088515809u * num >> 32 >> 7;
		}
		num3 = ((num2 + (num2 >> 31)) & 0xFFFF) * 30323;
		num4 = num10 - num3;
		if ((num4 & 0xFFFF) > 32767)
		{
			num4 += 30323;
		}
		num4 &= 0xFFFF;
		long num11 = num4;
		num = num6 & 0xFFFF;
		long num12 = num * 171;
		if (num > 32767)
		{
			num2 = 3105965051u * (0xFFFFFFFF0000L | num) >> 32;
			num2 = ((0xFFFF0000u | (num2 & 0xFFFF)) >> 7) + 4261412864u;
		}
		else
		{
			num2 = 3105965051u * num >> 32 >> 7;
		}
		num3 = ((num2 + (num2 >> 31)) & 0xFFFF) * 30269;
		num4 = num12 - num3;
		if ((num4 & 0xFFFF) > 32767)
		{
			num4 += 30269;
		}
		num4 &= 0xFFFF;
		return num6.ToString("X4") + (num11 | num4).ToString("X4");
	}

	public static void SetPasswordDecodeFor2703(OBDRequest req, string password)
	{
		_password = password;
		if (req.Command == "2703")
		{
			req.ResponseMarker = "6703";
			req.ResponseDecoded += Req2703_ResponseDecoded;
			req.DoNotDecode = false;
		}
	}

	private static void Req2703_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		try
		{
			if (data == null || data.Length == 0)
			{
				return;
			}
			OBDRequest oBDRequest = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest2) => oBDRequest2.Command == "2704");
			if (oBDRequest != null)
			{
				string seedTXT = BitHelpers.ByteArrayToHexString(data);
				try
				{
					string key = getKey(seedTXT, _password);
					oBDRequest.Command = "2704" + key;
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
