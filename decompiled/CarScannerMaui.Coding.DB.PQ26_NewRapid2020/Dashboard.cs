using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.PQ26_NewRapid2020;

internal static class Dashboard
{
	public static ICodingContainer DigitalDashboardConfigurationInMMI()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0B1D", "5F", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 69, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 69, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 69, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 69, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 69, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 69, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 69, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 69, 0, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0B1B", "5F", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 56, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 56, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 56, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 56, 5, bitValue: false);
			}
			return array;
		});
		mQBEasyCodingItem2.PostWriteCommands = "1102";
		return new MQBMultipleCoding(CodingGroup.Dashboard, Translate.GetString("codingDB_DigitalLcdDashboardConfigurationMenuInMultimediaSystem_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = Translate.GetString("codingDB_DigitalLcdDashboardConfigurationMenuInMultimediaSystem_InnerDescription"),
			RequiresPro = false
		};
	}
}
