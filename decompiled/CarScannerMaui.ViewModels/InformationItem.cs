using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.ViewModels;

public class InformationItem
{
	public string Title { get; set; }

	public string Value { get; set; }

	public string PID { get; set; }

	public string Header { get; set; }

	public byte[] RawData { get; set; }

	public void Decode()
	{
		Title = "";
		Value = "";
		string text = PID.Substring(PID.Length - 2, 2);
		string text2 = PID.Substring(0, PID.Length - 2);
		if (RawData == null || RawData.Length == 0)
		{
			return;
		}
		switch (text2)
		{
		case "09":
		case "22F8":
		{
			_ = RawData[0];
			byte[] rawData = RawData.Skip(1).ToArray();
			RawData = rawData;
			switch (text)
			{
			case "02":
				Title = "VIN";
				Value = PIDWithStringValue.FilterVin(PIDWithStringValue.Mode09TextFormula(RawData));
				break;
			case "04":
				Title = Translate.GetString("PID_0904");
				Value = PIDWithStringValue.Mode09TextFormula(RawData).Trim();
				break;
			case "06":
				Title = Translate.GetString("PID_0906");
				Value = BitHelpers.ByteArrayToHexString(RawData).Trim();
				break;
			case "08":
			{
				int num5 = RawData.Length;
				if (num5 > 56)
				{
					num5 = 56;
				}
				Title = Translate.GetString("PID_0908");
				List<PIDWithFloatValueFormula> list2 = new List<PIDWithFloatValueFormula>(num5);
				for (int num6 = 0; num6 < num5; num6 += 2)
				{
					try
					{
						PIDWithFloatValueFormula pID = PIDWithFloatValueFormula.GetPID0908(num6);
						list2.Add(pID);
					}
					catch (Exception)
					{
					}
				}
				StringBuilder stringBuilder9 = new StringBuilder(num5 * 5);
				for (int num7 = 0; num7 < list2.Count; num7++)
				{
					try
					{
						PIDWithFloatValueFormula pIDWithFloatValueFormula2 = list2[num7];
						pIDWithFloatValueFormula2.Decode(RawData, TimeSpan.Zero, Header);
						StringBuilder stringBuilder6 = stringBuilder9;
						StringBuilder stringBuilder10 = stringBuilder6;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(5, 3, stringBuilder6);
						handler.AppendFormatted(pIDWithFloatValueFormula2.Name);
						handler.AppendLiteral(" [");
						handler.AppendFormatted(pIDWithFloatValueFormula2.ShortName);
						handler.AppendLiteral("]: ");
						handler.AppendFormatted(pIDWithFloatValueFormula2.Value);
						stringBuilder10.Append(ref handler);
						if (num7 < list2.Count - 1)
						{
							stringBuilder9.Append("\n");
						}
					}
					catch (Exception)
					{
					}
				}
				Value = stringBuilder9.ToString();
				break;
			}
			case "0A":
				Title = Translate.GetString("PID_090A");
				Value = PIDWithStringValue.Mode09TextFormula(RawData).Trim();
				break;
			case "0B":
			{
				Title = Translate.GetString("PID_090B");
				List<PIDWithFloatValueFormula> list = new List<PIDWithFloatValueFormula>(40);
				for (int l = 0; l < 36; l += 2)
				{
					try
					{
						list.Add(PIDWithFloatValueFormula.GetPID090B(l));
					}
					catch (Exception)
					{
					}
				}
				StringBuilder stringBuilder5 = new StringBuilder(144);
				for (int m = 0; m < list.Count; m++)
				{
					try
					{
						PIDWithFloatValueFormula pIDWithFloatValueFormula = list[m];
						pIDWithFloatValueFormula.Decode(RawData, TimeSpan.Zero, Header);
						StringBuilder stringBuilder6 = stringBuilder5;
						StringBuilder stringBuilder7 = stringBuilder6;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(5, 3, stringBuilder6);
						handler.AppendFormatted(pIDWithFloatValueFormula.Name);
						handler.AppendLiteral(" [");
						handler.AppendFormatted(pIDWithFloatValueFormula.ShortName);
						handler.AppendLiteral("]: ");
						handler.AppendFormatted(pIDWithFloatValueFormula.Value);
						stringBuilder7.Append(ref handler);
						if (m < list.Count - 1)
						{
							stringBuilder5.Append("\n");
						}
					}
					catch (Exception)
					{
					}
				}
				Value = stringBuilder5.ToString();
				break;
			}
			case "0D":
				Title = Translate.GetString("PID_090D");
				Value = PIDWithStringValue.Mode09TextFormula(RawData).Trim();
				break;
			case "0F":
				Title = Translate.GetString("PID_090F");
				Value = PIDWithStringValue.Mode09TextFormula(RawData).Trim();
				break;
			case "11":
				Title = Translate.GetString("PID_0911");
				Value = PIDWithStringValue.Mode09TextFormula(RawData).Trim();
				break;
			case "12":
				Title = Translate.GetString("PID_0912");
				Value = (RawData[0] * 256 + RawData[1]).ToString();
				break;
			case "13":
				Title = Translate.GetString("PID_0913");
				Value = PIDWithStringValue.Mode09TextFormula(RawData);
				break;
			case "14":
				Title = Translate.GetString("PID_0914");
				Value = UnitsHelper.GetValue(RawData[0] * 256 + RawData[1], UnitsHelper.Units.km) + " " + UnitsHelper.GetCaption(UnitsHelper.Units.km);
				break;
			case "16":
			{
				Title = Translate.GetString("PID_0916");
				int num8 = 8;
				StringBuilder stringBuilder19 = new StringBuilder(num8 * 4);
				for (int num9 = 0; num9 < num8; num9++)
				{
					stringBuilder19.Append(Translate.GetString("PID_0916_" + num9));
					stringBuilder19.Append(": ");
					stringBuilder19.Append(FourBytesToUInt(RawData, num9 * 4).ToString());
					if (num9 < num8)
					{
						stringBuilder19.Append("\n");
					}
				}
				Value = stringBuilder19.ToString();
				break;
			}
			case "17":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder15 = new StringBuilder(4 * 4);
				stringBuilder15.Append(Translate.GetString("PID_0917_0"));
				stringBuilder15.Append(": ");
				stringBuilder15.Append(((double)FourBytesToUInt(RawData, 0) * 0.1).ToString());
				stringBuilder15.Append("\n");
				stringBuilder15.Append(Translate.GetString("PID_0917_1"));
				stringBuilder15.Append(": ");
				stringBuilder15.Append(((double)FourBytesToUInt(RawData, 4) * 0.1).ToString());
				stringBuilder15.Append("\n");
				stringBuilder15.Append(Translate.GetString("PID_0917_2"));
				stringBuilder15.Append(": ");
				stringBuilder15.Append(((double)FourBytesToUInt(RawData, 8) * 0.01).ToString());
				stringBuilder15.Append("\n");
				stringBuilder15.Append(Translate.GetString("PID_0917_3"));
				stringBuilder15.Append(": ");
				stringBuilder15.Append(((double)FourBytesToUInt(RawData, 12) * 0.01).ToString());
				Value = stringBuilder15.ToString();
				break;
			}
			case "18":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder17 = new StringBuilder(4 * 4);
				stringBuilder17.Append(Translate.GetString("PID_0918_0"));
				stringBuilder17.Append(": ");
				stringBuilder17.Append(((double)FourBytesToUInt(RawData, 0)).ToString());
				stringBuilder17.Append("\n");
				stringBuilder17.Append(Translate.GetString("PID_0918_1"));
				stringBuilder17.Append(": ");
				stringBuilder17.Append(((double)FourBytesToUInt(RawData, 4)).ToString());
				stringBuilder17.Append("\n");
				stringBuilder17.Append(Translate.GetString("PID_0918_2"));
				stringBuilder17.Append(": ");
				stringBuilder17.Append(((double)FourBytesToUInt(RawData, 8) * 0.1).ToString());
				stringBuilder17.Append("\n");
				stringBuilder17.Append(Translate.GetString("PID_0918_3"));
				stringBuilder17.Append(": ");
				stringBuilder17.Append(((double)FourBytesToUInt(RawData, 12) * 0.1).ToString());
				Value = stringBuilder17.ToString();
				break;
			}
			case "19":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder18 = new StringBuilder(6 * 4);
				stringBuilder18.Append(Translate.GetString("PID_0919_0"));
				stringBuilder18.Append(": ");
				stringBuilder18.Append(((double)FourBytesToUInt(RawData, 0)).ToString());
				stringBuilder18.Append("\n");
				stringBuilder18.Append(Translate.GetString("PID_0919_1"));
				stringBuilder18.Append(": ");
				stringBuilder18.Append(((double)FourBytesToUInt(RawData, 4)).ToString());
				stringBuilder18.Append("\n");
				stringBuilder18.Append(Translate.GetString("PID_0919_2"));
				stringBuilder18.Append(": ");
				stringBuilder18.Append(((double)FourBytesToUInt(RawData, 8)).ToString());
				stringBuilder18.Append("\n");
				stringBuilder18.Append(Translate.GetString("PID_0919_3"));
				stringBuilder18.Append(": ");
				stringBuilder18.Append(((double)FourBytesToUInt(RawData, 12)).ToString());
				stringBuilder18.Append("\n");
				stringBuilder18.Append(Translate.GetString("PID_0919_4"));
				stringBuilder18.Append(": ");
				stringBuilder18.Append(((double)FourBytesToUInt(RawData, 16)).ToString());
				stringBuilder18.Append("\n");
				stringBuilder18.Append(Translate.GetString("PID_0919_5"));
				stringBuilder18.Append(": ");
				stringBuilder18.Append(((double)FourBytesToUInt(RawData, 20)).ToString());
				Value = stringBuilder18.ToString();
				break;
			}
			case "1A":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder12 = new StringBuilder(6 * 4);
				stringBuilder12.Append(Translate.GetString("PID_091A_0"));
				stringBuilder12.Append(": ");
				stringBuilder12.Append(((double)FourBytesToUInt(RawData, 0) * 0.1).ToString());
				stringBuilder12.Append("\n");
				stringBuilder12.Append(Translate.GetString("PID_091A_1"));
				stringBuilder12.Append(": ");
				stringBuilder12.Append(((double)FourBytesToUInt(RawData, 4) * 0.1).ToString());
				stringBuilder12.Append("\n");
				stringBuilder12.Append(Translate.GetString("PID_091A_2"));
				stringBuilder12.Append(": ");
				stringBuilder12.Append(((double)FourBytesToUInt(RawData, 8) * 0.1).ToString());
				stringBuilder12.Append("\n");
				stringBuilder12.Append(Translate.GetString("PID_091A_3"));
				stringBuilder12.Append(": ");
				stringBuilder12.Append(((double)FourBytesToUInt(RawData, 12) * 0.1).ToString());
				stringBuilder12.Append("\n");
				stringBuilder12.Append(Translate.GetString("PID_091A_4"));
				stringBuilder12.Append(": ");
				stringBuilder12.Append(((double)FourBytesToUInt(RawData, 16) * 0.1).ToString());
				stringBuilder12.Append("\n");
				stringBuilder12.Append(Translate.GetString("PID_091A_5"));
				stringBuilder12.Append(": ");
				stringBuilder12.Append(((double)FourBytesToUInt(RawData, 20) * 0.1).ToString());
				Value = stringBuilder12.ToString();
				break;
			}
			case "1B":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder14 = new StringBuilder(4 * 4);
				stringBuilder14.Append(Translate.GetString("PID_091B_0"));
				stringBuilder14.Append(": ");
				stringBuilder14.Append(((double)FourBytesToUInt(RawData, 0) * 0.01).ToString());
				stringBuilder14.Append("\n");
				stringBuilder14.Append(Translate.GetString("PID_091B_1"));
				stringBuilder14.Append(": ");
				stringBuilder14.Append(((double)FourBytesToUInt(RawData, 4) * 0.01).ToString());
				stringBuilder14.Append("\n");
				stringBuilder14.Append(Translate.GetString("PID_091B_2"));
				stringBuilder14.Append(": ");
				stringBuilder14.Append(((double)FourBytesToUInt(RawData, 8) * 0.01).ToString());
				stringBuilder14.Append("\n");
				stringBuilder14.Append(Translate.GetString("PID_091B_3"));
				stringBuilder14.Append(": ");
				stringBuilder14.Append(((double)FourBytesToUInt(RawData, 12) * 0.01).ToString());
				Value = stringBuilder14.ToString();
				break;
			}
			case "1C":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder13 = new StringBuilder(6 * 4);
				stringBuilder13.Append(Translate.GetString("PID_091C_0"));
				stringBuilder13.Append(": ");
				stringBuilder13.Append(((double)FourBytesToUInt(RawData, 0) * 0.1).ToString());
				stringBuilder13.Append("\n");
				stringBuilder13.Append(Translate.GetString("PID_091C_1"));
				stringBuilder13.Append(": ");
				stringBuilder13.Append(((double)FourBytesToUInt(RawData, 4) * 0.1).ToString());
				stringBuilder13.Append("\n");
				stringBuilder13.Append(Translate.GetString("PID_091C_2"));
				stringBuilder13.Append(": ");
				stringBuilder13.Append(((double)FourBytesToUInt(RawData, 8) * 0.1).ToString());
				stringBuilder13.Append("\n");
				stringBuilder13.Append(Translate.GetString("PID_091C_3"));
				stringBuilder13.Append(": ");
				stringBuilder13.Append(((double)FourBytesToUInt(RawData, 12) * 0.1).ToString());
				stringBuilder13.Append("\n");
				stringBuilder13.Append(Translate.GetString("PID_091C_4"));
				stringBuilder13.Append(": ");
				stringBuilder13.Append(((double)FourBytesToUInt(RawData, 16) * 0.1).ToString());
				stringBuilder13.Append("\n");
				stringBuilder13.Append(Translate.GetString("PID_091C_5"));
				stringBuilder13.Append(": ");
				stringBuilder13.Append(((double)FourBytesToUInt(RawData, 20) * 0.1).ToString());
				Value = stringBuilder13.ToString();
				break;
			}
			case "1D":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder3 = new StringBuilder(8 * 4);
				stringBuilder3.Append(Translate.GetString("PID_091D_0"));
				stringBuilder3.Append(": ");
				if (Is0xFFFFFFFF(RawData, 0))
				{
					stringBuilder3.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder3.Append(((double)FourBytesToUInt(RawData, 0) * 1.0).ToString());
				}
				stringBuilder3.Append("\n");
				stringBuilder3.Append(Translate.GetString("PID_091D_1"));
				stringBuilder3.Append(": ");
				if (Is0xFFFFFFFF(RawData, 4))
				{
					stringBuilder3.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder3.Append(((double)FourBytesToUInt(RawData, 4) * 1.0).ToString());
				}
				stringBuilder3.Append("\n");
				stringBuilder3.Append(Translate.GetString("PID_091D_2"));
				stringBuilder3.Append(": ");
				if (Is0xFFFFFFFF(RawData, 8))
				{
					stringBuilder3.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder3.Append(((double)FourBytesToUInt(RawData, 8) * 1.0).ToString());
				}
				stringBuilder3.Append("\n");
				stringBuilder3.Append(Translate.GetString("PID_091D_3"));
				stringBuilder3.Append(": ");
				if (Is0xFFFFFFFF(RawData, 12))
				{
					stringBuilder3.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder3.Append(((double)FourBytesToUInt(RawData, 12) * 1.0).ToString());
				}
				stringBuilder3.Append("\n");
				stringBuilder3.Append(Translate.GetString("PID_091D_4"));
				stringBuilder3.Append(": ");
				if (Is0xFFFFFFFF(RawData, 16))
				{
					stringBuilder3.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder3.Append(((double)FourBytesToUInt(RawData, 16) * 1.0).ToString());
				}
				stringBuilder3.Append("\n");
				stringBuilder3.Append(Translate.GetString("PID_091D_5"));
				stringBuilder3.Append(": ");
				if (Is0xFFFFFFFF(RawData, 20))
				{
					stringBuilder3.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder3.Append(((double)FourBytesToUInt(RawData, 20) * 1.0).ToString());
				}
				stringBuilder3.Append("\n");
				stringBuilder3.Append(Translate.GetString("PID_091D_6"));
				stringBuilder3.Append(": ");
				if (Is0xFFFFFFFF(RawData, 24))
				{
					stringBuilder3.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder3.Append(((double)FourBytesToUInt(RawData, 24) * 1.0).ToString());
				}
				stringBuilder3.Append("\n");
				stringBuilder3.Append(Translate.GetString("PID_091D_7"));
				stringBuilder3.Append(": ");
				if (Is0xFFFFFFFF(RawData, 28))
				{
					stringBuilder3.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder3.Append(((double)FourBytesToUInt(RawData, 28) * 1.0).ToString());
				}
				stringBuilder3.Append("\n");
				Value = stringBuilder3.ToString();
				break;
			}
			case "1E":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder16 = new StringBuilder(4 * 4);
				stringBuilder16.Append(Translate.GetString("PID_091E_0"));
				stringBuilder16.Append(": ");
				if (Is0xFFFFFFFF(RawData, 0))
				{
					stringBuilder16.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder16.Append(((double)FourBytesToUInt(RawData, 0) * 1.0).ToString());
				}
				stringBuilder16.Append("\n");
				stringBuilder16.Append(Translate.GetString("PID_091E_1"));
				stringBuilder16.Append(": ");
				if (Is0xFFFFFFFF(RawData, 4))
				{
					stringBuilder16.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder16.Append(((double)FourBytesToUInt(RawData, 4) * 1.0).ToString());
				}
				stringBuilder16.Append("\n");
				stringBuilder16.Append(Translate.GetString("PID_091E_2"));
				stringBuilder16.Append(": ");
				if (Is0xFFFFFFFF(RawData, 8))
				{
					stringBuilder16.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder16.Append(((double)FourBytesToUInt(RawData, 8) * 1.0).ToString());
				}
				stringBuilder16.Append("\n");
				stringBuilder16.Append(Translate.GetString("PID_091E_3"));
				stringBuilder16.Append(": ");
				if (Is0xFFFFFFFF(RawData, 12))
				{
					stringBuilder16.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder16.Append(((double)FourBytesToUInt(RawData, 12) * 1.0).ToString());
				}
				Value = stringBuilder16.ToString();
				break;
			}
			case "1F":
			{
				Title = Translate.GetString("PID_09" + text);
				StringBuilder stringBuilder11 = new StringBuilder(8 * 4);
				stringBuilder11.Append(Translate.GetString("PID_091F_0"));
				stringBuilder11.Append(": ");
				if (Is0xFFFFFFFF(RawData, 0))
				{
					stringBuilder11.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder11.Append(((double)FourBytesToUInt(RawData, 0) * 1.0).ToString());
				}
				stringBuilder11.Append("\n");
				stringBuilder11.Append(Translate.GetString("PID_091F_1"));
				stringBuilder11.Append(": ");
				if (Is0xFFFFFFFF(RawData, 4))
				{
					stringBuilder11.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder11.Append(((double)FourBytesToUInt(RawData, 4) * 1.0).ToString());
				}
				stringBuilder11.Append("\n");
				stringBuilder11.Append(Translate.GetString("PID_091F_2"));
				stringBuilder11.Append(": ");
				if (Is0xFFFFFFFF(RawData, 8))
				{
					stringBuilder11.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder11.Append(((double)FourBytesToUInt(RawData, 8) * 1.0).ToString());
				}
				stringBuilder11.Append("\n");
				stringBuilder11.Append(Translate.GetString("PID_091F_3"));
				stringBuilder11.Append(": ");
				if (Is0xFFFFFFFF(RawData, 12))
				{
					stringBuilder11.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder11.Append(((double)FourBytesToUInt(RawData, 12) * 1.0).ToString());
				}
				stringBuilder11.Append("\n");
				stringBuilder11.Append(Translate.GetString("PID_091F_4"));
				stringBuilder11.Append(": ");
				if (Is0xFFFFFFFF(RawData, 16))
				{
					stringBuilder11.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder11.Append(((double)FourBytesToUInt(RawData, 16) * 1.0).ToString());
				}
				stringBuilder11.Append("\n");
				stringBuilder11.Append(Translate.GetString("PID_091F_5"));
				stringBuilder11.Append(": ");
				if (Is0xFFFFFFFF(RawData, 20))
				{
					stringBuilder11.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder11.Append(((double)FourBytesToUInt(RawData, 20) * 1.0).ToString());
				}
				stringBuilder11.Append("\n");
				stringBuilder11.Append(Translate.GetString("PID_091F_6"));
				stringBuilder11.Append(": ");
				if (Is0xFFFFFFFF(RawData, 24))
				{
					stringBuilder11.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder11.Append(((double)FourBytesToUInt(RawData, 24) * 1.0).ToString());
				}
				stringBuilder11.Append("\n");
				stringBuilder11.Append(Translate.GetString("PID_091F_7"));
				stringBuilder11.Append(": ");
				if (Is0xFFFFFFFF(RawData, 28))
				{
					stringBuilder11.Append(Translate.GetString("PID_Val_NotAvailable"));
				}
				else
				{
					stringBuilder11.Append(((double)FourBytesToUInt(RawData, 28) * 1.0).ToString());
				}
				stringBuilder11.Append("\n");
				Value = stringBuilder11.ToString();
				break;
			}
			case "21":
			{
				Title = Translate.GetString("PID_09" + text);
				int num4 = 10;
				StringBuilder stringBuilder8 = new StringBuilder(num4 * 4);
				for (int n = 0; n < num4; n++)
				{
					stringBuilder8.Append(Translate.GetString("PID_09" + text + "_" + n));
					stringBuilder8.Append(": ");
					if (Is0xFFFFFFFF(RawData, n * 4))
					{
						stringBuilder8.Append(Translate.GetString("PID_Val_NotAvailable"));
					}
					else
					{
						stringBuilder8.Append(FourBytesToUInt(RawData, n * 4).ToString());
					}
					if (n < num4)
					{
						stringBuilder8.Append("\n");
					}
				}
				Value = stringBuilder8.ToString();
				break;
			}
			case "22":
			{
				Title = Translate.GetString("PID_09" + text);
				int num3 = 6;
				StringBuilder stringBuilder4 = new StringBuilder(num3 * 4);
				for (int k = 0; k < num3; k++)
				{
					stringBuilder4.Append(Translate.GetString("PID_09" + text + "_" + k));
					stringBuilder4.Append(": ");
					if (Is0xFFFFFFFF(RawData, k * 4))
					{
						stringBuilder4.Append(Translate.GetString("PID_Val_NotAvailable"));
					}
					else
					{
						stringBuilder4.Append(FourBytesToUInt(RawData, k * 4).ToString());
					}
					if (k < num3)
					{
						stringBuilder4.Append("\n");
					}
				}
				Value = stringBuilder4.ToString();
				break;
			}
			case "23":
			{
				Title = Translate.GetString("PID_09" + text);
				int num2 = 12;
				StringBuilder stringBuilder2 = new StringBuilder(num2 * 4);
				for (int j = 0; j < num2; j++)
				{
					stringBuilder2.Append(Translate.GetString("PID_09" + text + "_" + j));
					stringBuilder2.Append(": ");
					if (Is0xFFFFFFFF(RawData, j * 4))
					{
						stringBuilder2.Append(Translate.GetString("PID_Val_NotAvailable"));
					}
					else
					{
						stringBuilder2.Append(FourBytesToUInt(RawData, j * 4).ToString());
					}
					if (j < num2)
					{
						stringBuilder2.Append("\n");
					}
				}
				Value = stringBuilder2.ToString();
				break;
			}
			case "24":
			case "26":
			case "28":
			case "2A":
			case "27":
			case "29":
			case "25":
			{
				Title = Translate.GetString("PID_09" + text);
				int num = 4;
				StringBuilder stringBuilder = new StringBuilder(num * 4);
				for (int i = 0; i < num; i++)
				{
					stringBuilder.Append(Translate.GetString("PID_09" + text + "_" + i));
					stringBuilder.Append(": ");
					if (Is0xFFFFFFFF(RawData, i * 4))
					{
						stringBuilder.Append(Translate.GetString("PID_Val_NotAvailable"));
					}
					else
					{
						stringBuilder.Append(FourBytesToUInt(RawData, i * 4).ToString());
					}
					if (i < num)
					{
						stringBuilder.Append("\n");
					}
				}
				Value = stringBuilder.ToString();
				break;
			}
			default:
				Value = "";
				Title = "";
				break;
			}
			break;
		}
		case "1A":
			if (PID == "1A90")
			{
				Title = "VIN";
				Value = PIDWithStringValue.FilterVin(Encoding.ASCII.GetString(RawData));
			}
			break;
		case "22F1":
			if (text == "90")
			{
				Title = "VIN";
				Value = PIDWithStringValue.FilterVin(Encoding.ASCII.GetString(RawData));
			}
			break;
		}
	}

	private static uint FourBytesToUInt(byte[] data, int offset)
	{
		ArgumentNullException.ThrowIfNull(data, "data");
		if (offset < 0 || offset > data.Length - 4)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		return (uint)((data[offset] << 24) | (data[offset + 1] << 16) | (data[offset + 2] << 8) | data[offset + 3]);
	}

	private static bool Is0xFFFFFFFF(byte[] data, int offset)
	{
		if (data == null || offset < 0 || offset > data.Length - 4)
		{
			return false;
		}
		return FourBytesToUInt(data, offset) == uint.MaxValue;
	}
}
