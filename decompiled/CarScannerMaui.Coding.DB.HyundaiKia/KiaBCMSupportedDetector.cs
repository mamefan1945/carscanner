using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class KiaBCMSupportedDetector
{
	public static async Task<List<CustomizableCodingTemplate>> GetSupportedIds(List<CustomizableCodingTemplate> allCodings)
	{
		OBDRequest oBDRequest = new OBDRequest("22B001", "7A0", "1003", "", Repeat: false);
		List<CustomizableCodingTemplate> result = new List<CustomizableCodingTemplate>(0);
		oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			result = ParseResponse(allCodings, data);
		};
		App.OBDReader.ReplaceQueue(oBDRequest);
		await App.OBDReader.WaitForCommandQueue();
		return result;
	}

	private static List<CustomizableCodingTemplate> ParseResponse(List<CustomizableCodingTemplate> allCodings, byte[] data)
	{
		if (data == null || data.Length < 16)
		{
			return new List<CustomizableCodingTemplate>(0);
		}
		List<CustomizableCodingTemplate> list = new List<CustomizableCodingTemplate>();
		try
		{
			byte[] array = new byte[4];
			Array.Copy(data, 0, array, 0, 4);
			bool[] array2 = new bool[32];
			for (int num = 0; num < array.Length; num++)
			{
				for (int num2 = 7; num2 >= 0; num2--)
				{
					bool bit_0_ = BitHelpers.GetBit_0_7(array[num], num2);
					array2[num * 8 + (7 - num2)] = bit_0_;
				}
			}
			for (int num3 = 0; num3 < array2.Length; num3++)
			{
				if (!array2[num3])
				{
					continue;
				}
				string pattern = "12A0" + (num3 + 1).ToString("X2");
				CustomizableCodingTemplate[] collection = allCodings.Where((CustomizableCodingTemplate coding) => coding.Options.Any((MQBAdaptationOption opt) => opt.Value.StartsWith(pattern))).ToArray();
				list.AddRange(collection);
			}
			foreach (CustomizableCodingTemplate item in list)
			{
				item.InnerDescription += SupportedItemsDetectorBase.GetAccessKeyWarning;
			}
		}
		catch (Exception)
		{
		}
		return list;
	}
}
