using System;

namespace CarScannerMaui.Coding.DB.MLB_A4B9;

internal static class Dashboard
{
	public static ICodingContainer WheelCircumference()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			int num2 = data[3];
			num2 &= 0xE0;
			num2 += int.Parse(value);
			array[3] = (byte)num2;
			return array;
		});
		mQBEasyCodingItem.Options.Clear();
		for (int num = 0; num <= 31; num++)
		{
			MQBAdaptationOption item = new MQBAdaptationOption((num + 1).ToString(), num.ToString());
			mQBEasyCodingItem.Options.Add(item);
		}
		return mQBEasyCodingItem;
	}
}
