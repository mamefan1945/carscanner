using System.Collections.Generic;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.ECUModels;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.DTC;

internal static class ReportGenerator
{
	public static string CreateReport(IEnumerable<IECU> ecus)
	{
		ecus.ToList();
		string appMarketTag = PlatformHelper.AppMarketTag;
		DTCCodeToStringConverter dTCCodeToStringConverter = new DTCCodeToStringConverter();
		DTCStatusCollectionToStringConverter dTCStatusCollectionToStringConverter = new DTCStatusCollectionToStringConverter();
		DTCDescriptionCollectionToStringConverter dTCDescriptionCollectionToStringConverter = new DTCDescriptionCollectionToStringConverter();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Car Scanner ELM OBD2" + $"\nVersion: {App.Version}/{App.Build}/{appMarketTag}" + "\nDTC report\nConnection profile: " + SharedSettings.Current.BrandAndProfile);
		stringBuilder.Append("Date: " + DateTimeNowHelper.NowSafe);
		if (App.OBDReader.CarInfoModel != null && App.OBDReader.CarInfoModel.IsVINAvailable && !string.IsNullOrEmpty(App.OBDReader.CarInfoModel.VIN))
		{
			stringBuilder.Append("\nVIN: " + App.OBDReader.CarInfoModel.VIN);
		}
		foreach (IECU ecu in ecus)
		{
			stringBuilder.Append("\n============================\n");
			stringBuilder.Append(ecu.Name);
			if (ecu.DTCCollection == null || ecu.DTCCollection.Count == 0)
			{
				stringBuilder.Append('\n');
				stringBuilder.Append(Translate.GetString("dtc_NoDTC"));
				continue;
			}
			stringBuilder.Append(ecu.Name);
			stringBuilder.Append("\nDTCs: " + ecu.DTCCollection.Count);
			foreach (DTCItemV2 item in ecu.DTCCollection)
			{
				stringBuilder.Append("\n----------------------------");
				stringBuilder.Append("\n" + (string)dTCCodeToStringConverter.Convert(item.Code, null, null, null));
				stringBuilder.Append(" [0x" + item.RawCode + "]");
				if (item.IsArchive)
				{
					stringBuilder.Append(" " + Translate.GetString("dtc_Archive"));
				}
				if (item.DescriptionsVisible)
				{
					stringBuilder.Append("\n");
					foreach (Span span in ((FormattedString)dTCDescriptionCollectionToStringConverter.Convert(item.Descriptions, null, null, null)).Spans)
					{
						stringBuilder.Append(span.Text);
					}
				}
				if (!string.IsNullOrEmpty(item.Payload))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append(item.Payload);
				}
				if (!item.StatusVisible || item.Statuses == null || item.Statuses.Count <= 0)
				{
					continue;
				}
				stringBuilder.Append("\n");
				foreach (Span span2 in ((FormattedString)dTCStatusCollectionToStringConverter.Convert(item.Statuses, null, null, null)).Spans)
				{
					stringBuilder.Append(span2.Text);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static string CreateReport(IEnumerable<DTCItemV2> dtcs)
	{
		if (dtcs == null)
		{
			return "";
		}
		List<DTCItemV2> list = dtcs.ToList();
		if (list.Count == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Car Scanner ELM OBD2\nDTC report\nSelected brand: " + list[0].SelectedBrand);
		if (App.OBDReader.CarInfoModel != null && App.OBDReader.CarInfoModel.IsVINAvailable && !string.IsNullOrEmpty(App.OBDReader.CarInfoModel.VIN))
		{
			stringBuilder.Append("\nVIN: " + App.OBDReader.CarInfoModel.VIN);
		}
		string format = "============{0}==============";
		stringBuilder.Append("\n\n");
		DTCCodeToStringConverter dTCCodeToStringConverter = new DTCCodeToStringConverter();
		DTCStatusCollectionToStringConverter dTCStatusCollectionToStringConverter = new DTCStatusCollectionToStringConverter();
		DTCDescriptionCollectionToStringConverter dTCDescriptionCollectionToStringConverter = new DTCDescriptionCollectionToStringConverter();
		for (int i = 0; i < list.Count; i++)
		{
			DTCItemV2 dTCItemV = list[i];
			stringBuilder.Append(string.Format(format, (i + 1).ToString()));
			stringBuilder.Append("\n" + (string)dTCCodeToStringConverter.Convert(dTCItemV.Code, null, null, null));
			stringBuilder.Append("\nRaw code: " + dTCItemV.RawCode);
			stringBuilder.Append("\nECU: " + dTCItemV.ECU);
			if (dTCItemV.IsArchive)
			{
				stringBuilder.Append("[" + Translate.GetString("dtc_Archive") + "]");
			}
			if (dTCItemV.StatusVisible && dTCItemV.Statuses != null && dTCItemV.Statuses.Count > 0)
			{
				stringBuilder.Append("\n");
				foreach (Span span in ((FormattedString)dTCStatusCollectionToStringConverter.Convert(dTCItemV.Statuses, null, null, null)).Spans)
				{
					stringBuilder.Append(span.Text);
				}
			}
			if (dTCItemV.DescriptionsVisible)
			{
				stringBuilder.Append("\n");
				foreach (Span span2 in ((FormattedString)dTCDescriptionCollectionToStringConverter.Convert(dTCItemV.Descriptions, null, null, null)).Spans)
				{
					stringBuilder.Append(span2.Text);
				}
			}
			stringBuilder.Append("\n");
			if (!string.IsNullOrEmpty(dTCItemV.Payload))
			{
				stringBuilder.Append(dTCItemV.Payload);
			}
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString();
	}
}
