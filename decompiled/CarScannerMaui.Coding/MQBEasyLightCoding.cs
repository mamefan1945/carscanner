using System;

namespace CarScannerMaui.Coding;

internal class MQBEasyLightCoding : MQBEasyCodingItem
{
	public MQBEasyLightCoding(string Address, Action<MQB_LightConfiguration> enableAction, Action<MQB_LightConfiguration> disableAction, Func<MQB_LightConfiguration, bool> checkState)
		: this("", "", Address, enableAction, disableAction, checkState)
	{
	}

	public MQBEasyLightCoding(string Name, string Description, string Address, Action<MQB_LightConfiguration> enableAction, Action<MQB_LightConfiguration> disableAction, Func<MQB_LightConfiguration, bool> checkState)
		: base(CodingGroup.ExteriorLights, Name, Description, Address, "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration();
			mQB_LightConfiguration.LoadFromData(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				enableAction(mQB_LightConfiguration);
			}
			else
			{
				disableAction(mQB_LightConfiguration);
			}
			return mQB_LightConfiguration.ApplyToData();
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (checkState == null)
			{
				return codingItem.DefaultGetStateDelegate(data, codingItem);
			}
			MQB_LightConfiguration arg = new MQB_LightConfiguration(data);
			return checkState(arg) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
	{
	}
}
