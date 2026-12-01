using System;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Service
{
	public static ICodingContainer ResetOilService()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("2243", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				for (int num = 0; num < array.Length; num++)
				{
					array[num] = 0;
				}
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("2244", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				for (int num = 0; num < array.Length; num++)
				{
					array[num] = 0;
				}
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("2232", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 0;
			}
			return array;
		});
		MQBMultipleCoding mQBMultipleCoding = new MQBMultipleCoding(CodingGroup.ServiceReminderReset, Translate.GetString("codingDB_ResetOilServiceReminder_Name"), Translate.GetString("codingDB_ResetOilServiceReminder_Description"), true, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3);
		mQBMultipleCoding.PasswordVisible = true;
		mQBMultipleCoding.PasswordHint = Translate.GetString("coding_PasswordNotRequired") + "\nMQB: 20103, PQ26: 25327, 20103";
		mQBMultipleCoding.Options.Clear();
		mQBMultipleCoding.Options.Add(new MQBAdaptationOption(Translate.GetString("coding_Start"), MQBAdaptationTemplate.EnableOption.Value));
		mQBMultipleCoding.HasCurrentState = false;
		return mQBMultipleCoding;
	}

	public static ICodingContainer ResetInspectionService()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("22A6", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 0;
				array[1] = 0;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("22A7", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 0;
				array[1] = 0;
			}
			return array;
		});
		MQBMultipleCoding mQBMultipleCoding = new MQBMultipleCoding(CodingGroup.ServiceReminderReset, Translate.GetString("codingDB_ResetInspectionServiceReminder_Name"), Translate.GetString("codingDB_ResetInspectionServiceReminder_Description"), true, mQBEasyCodingItem, mQBEasyCodingItem2);
		mQBMultipleCoding.PasswordVisible = true;
		mQBMultipleCoding.PasswordHint = Translate.GetString("coding_PasswordNotRequired") + "\nMQB: 20103, PQ26: 25327, 20103";
		mQBMultipleCoding.Options.Clear();
		mQBMultipleCoding.Options.Add(new MQBAdaptationOption(Translate.GetString("coding_Start"), MQBAdaptationTemplate.EnableOption.Value));
		mQBMultipleCoding.HasCurrentState = false;
		return mQBMultipleCoding;
	}
}
