using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class AntiTheft
{
	public static ICodingContainer Alarm_ActivateAntiTheftAlarm()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemActivation_Name"), "", "0D07", 1, 1, "0600", 12, 0);
		mQBAlternativeCoding.InnerDescription = Translate.GetString("codingDB_AntiTheftAlarmSystemActivation_InnerDescription");
		return mQBAlternativeCoding;
	}

	public static ICodingContainer Alarm_DisableCabinAlarmSensor()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemDisableCabinAlarmSensorByDoubleClickOnLockButton_Name"), "", "0D07", 2, 3, "", 99999, 0);
	}

	public static ICodingContainer Alarm_ParkingHeaterInstalled()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemParkingHeaterWebasto_Name"), "", "0D07", 2, 1, "", 9999, 0);
	}

	public static ICodingContainer Alarm_UseSignalhorn()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemUseSignalHornForAlarms_Name"), "", "0D07", 0, 7, "0D07", 0, 7);
	}

	public static ICodingContainer Alarm_AlarmSignal()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemAlarmSignalStyle_Name"), "", "0D07", 0, 7, "0D07", 0, 7);
		MQBAdaptationOption item = new MQBAdaptationOption(Translate.GetString("codingDB_FrequencyModulated_Name"), MQBAdaptationTemplate.DisableOption.Value);
		MQBAdaptationOption item2 = new MQBAdaptationOption(Translate.GetString("codingDB_Discontinuous_Name"), MQBAdaptationTemplate.EnableOption.Value);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(item);
		mQBAlternativeCoding.Options.Add(item2);
		return mQBAlternativeCoding;
	}

	public static ICodingContainer Alarm_DeactivationSensorsHMI()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemDeactivateSensorsInHmi_Name"), "", "0D07", 1, 3, "", 999999, 7);
		mQBAlternativeCoding.Translations.Add(new TranslationItem("ru", "Заводская охранная система: отключение датчиков в меню"));
		return mQBAlternativeCoding;
	}

	public static ICodingContainer Alarm_DelayBeforeActivation()
	{
		MQBAdaptationOption opt_driver_door_contact = new MQBAdaptationOption(Translate.GetString("codingDB_AfterDriverDoorLockBySignal_Name"), "01");
		MQBAdaptationOption opt_driver_door_lock_cylinder = new MQBAdaptationOption(Translate.GetString("codingDB_AfterDriverDoorMechanicalLock_Name"), "10");
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D07", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.DisableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			else if (value == opt_driver_door_contact.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else if (value == opt_driver_door_lock_cylinder.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D07", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.DisableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			else if (value == opt_driver_door_contact.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else if (value == opt_driver_door_lock_cylinder.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.Assistance, Translate.GetString("codingDB_AntiTheftAlarmSystemDelayBeforeAlarmSystemActivatedAfterLockingCar_Name"), "", VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(MQBAdaptationTemplate.DisableOption);
		mQBAlternativeCoding.Options.Add(opt_driver_door_contact);
		mQBAlternativeCoding.Options.Add(opt_driver_door_lock_cylinder);
		return mQBAlternativeCoding;
	}

	public static ICodingContainer Alarm_CamperMode()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemCamperMode_Name"), "", "0D07", 0, 4, "0D07", 0, 4);
	}

	public static ICodingContainer Alarm_SoundOut()
	{
		MQBAdaptationOption opt_horn = new MQBAdaptationOption(Translate.GetString("codingDB_SignalHorn_Name"), "01");
		MQBAdaptationOption opt_siren = new MQBAdaptationOption(Translate.GetString("codingDB_Siren_Name"), "10");
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D07", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.DisableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
			}
			else if (value == opt_horn.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
			}
			else if (value == opt_siren.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0600", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.DisableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 12, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: false);
			}
			else if (value == opt_horn.Value)
			{
				BitHelpers.SwitchBitInByte(array, 12, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: true);
			}
			else if (value == opt_siren.Value)
			{
				BitHelpers.SwitchBitInByte(array, 12, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemSoundDevice"), "", VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(MQBAdaptationTemplate.DisableOption);
		mQBAlternativeCoding.Options.Add(opt_horn);
		mQBAlternativeCoding.Options.Add(opt_siren);
		mQBAlternativeCoding.InnerDescription = Translate.GetString("codingDB_AntiTheftAlarmSystemSoundDevice_InnerDescription");
		return mQBAlternativeCoding;
	}

	public static ICodingContainer Alarm_RearWindowBreakSensor()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemRearWindowBreakSensor_Name"), "", "0D07", 1, 2, "0600", 12, 1);
	}

	public static ICodingContainer Alarm_DeactivateAntiTheftByUnlockCylinder()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D07", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0600", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 12, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 12, 6, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemDeactivateByOpeningDoorLock_Name"), Translate.GetString("codingDB_AntiTheftAlarmSystemDeactivateByOpeningDoorLock_Description"), "70E", "778", "", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer Alarm_RearWindowBreakSensorForInteriorMonitoring()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemSensorForInteriorMonitoring_Name"), "", "0D07", 2, 0, "", 999999, 1);
	}

	public static ICodingContainer Alarm_SirenAlarms()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemSirenAlarms_Name"), "", "0D07", 0, 6, "0D07", 0, 6);
		MQBAdaptationOption item = new MQBAdaptationOption(Translate.GetString("codingDB_10Alarms_Name"), MQBAdaptationTemplate.DisableOption.Value);
		MQBAdaptationOption item2 = new MQBAdaptationOption(Translate.GetString("codingDB_1Alarm_Name"), MQBAdaptationTemplate.EnableOption.Value);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(item);
		mQBAlternativeCoding.Options.Add(item2);
		return mQBAlternativeCoding;
	}

	public static ICodingContainer Alarm_TiltSensor()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemTiltSensor_Name"), "", "0D07", 1, 6, "0600", 12, 7);
	}

	public static ICodingContainer Alarm_MonitoringInsideLockingLeaver()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, Translate.GetString("codingDB_AntiTheftAlarmSystemMonitorInsideLockingLeaver_Name"), "", "0D07", 0, 5, "0D07", 0, 5);
	}

	public static ICodingContainer Alarm_PanicAlarmDelay()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, "Anti-theft alarm system: panic alarm delay", "", "0D07", 0, 1, "0D07", 0, 1);
		mQBAlternativeCoding.Translations.Add(new TranslationItem("ru", Translate.GetString("codingDB_AntiTheftAlarmSystemPanicAlarmDelay_Name")));
		MQBAdaptationOption item = new MQBAdaptationOption(Translate.GetString("codingDB_2SecondsDelay_Name"), MQBAdaptationTemplate.EnableOption.Value);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(MQBAdaptationTemplate.DisableOption);
		mQBAlternativeCoding.Options.Add(item);
		return mQBAlternativeCoding;
	}
}
