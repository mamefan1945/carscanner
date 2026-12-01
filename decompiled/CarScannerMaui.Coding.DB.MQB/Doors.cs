using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Doors
{
	public static ICodingContainer EnableKeyFobWhileEngineRunning()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A65", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_EnableKeyOpenCloseFunctionsWhileEngineRunning_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer EnableEasyOpenPart1()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A68", "31347", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D0D", "31347", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 5, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 5, 7, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		string password = "20103";
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0D57", "05", password, "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 34;
			}
			else
			{
				array[0] = 254;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0D57", "05", password, "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 34;
			}
			else
			{
				array[0] = 254;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0579", "05", password, "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			return array;
		});
		mQBEasyCodingItem3.PostWriteCommands = "2F040503FFFFFFFF;1102";
		return new MQBMultipleCoding(CodingGroup.Doors, Translate.GetString("codingDB_ActivateEasyOpenPart1_Name"), Translate.GetString("codingDB_ActivateEasyOpenPart1_Description"), false, mQBAlternativeCoding, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3)
		{
			InnerDescription = Translate.GetString("codingDB_ActivateEasyOpenPart1_InnerDescription")
		};
	}

	public static ICodingContainer EnableEasyOpenPart2()
	{
		string password = "20103";
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0D30", "05", password, "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 69;
			}
			else
			{
				array[0] = 5;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0D3C", "05", password, "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 9;
			}
			else
			{
				array[0] = 0;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0D3D", "05", password, "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 34;
			}
			else
			{
				array[0] = 226;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0D53", "05", password, "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 34;
			}
			else
			{
				array[0] = byte.MaxValue;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem5 = new MQBEasyCodingItem("0D54", "05", password, "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 24;
			}
			else
			{
				array[0] = 108;
			}
			return array;
		});
		mQBEasyCodingItem5.PostWriteCommands = "2F040503FFFFFFFF";
		return new MQBMultipleCoding(CodingGroup.Doors, Translate.GetString("codingDB_ActivateEasyOpenPart2_Name"), Translate.GetString("codingDB_ActivateEasyOpenPart1_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem5)
		{
			InnerDescription = Translate.GetString("codingDB_ActivateEasyOpenPart1_InnerDescription")
		};
	}

	public static ICodingContainer EasyOpenPart3_Kodiaq()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0D4C", "B7", "20103", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 0;
				array[1] = 30;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0D57", "B7", "20103", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 54;
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Doors, Translate.GetString("codingDB_ActivateEasyOpenPart3Kodiaq_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer MQB_DriverElectricWindowTimeAfterIgnitionTurnedOff()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A69", "31347", 1, 1, 5.0, 0.0);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", "31347", 4, 1, 5.0, 0.0);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_DriverDoorPowerWindowShutOffDelayAfterIgnitionWasTurnedOffSeconds_Name"), Translate.GetString("codingDB_DriverDoorPowerWindowShutOffDelayAfterIgnitionWasTurnedOffSeconds_Description"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}

	public static MQBEasyCodingItem MQB_05_DisableKessyFrontDoors()
	{
		return new MQBEasyCodingItem(CodingGroup.Doors, Translate.GetString("codingDB_PreventFrontDoorOpeningWithKessy_Name"), Translate.GetString("codingDB_PreventFrontDoorOpeningWithKessy_Description"), "0600", "732", "79C", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static MQBEasyCodingItem MQB_05_DisableKessyAllDoors()
	{
		return new MQBEasyCodingItem(CodingGroup.Doors, Translate.GetString("codingDB_PreventAllDoorOpeningWithKessy_Name"), Translate.GetString("codingDB_PreventFrontDoorOpeningWithKessy_Description"), "0600", "732", "79C", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static ICodingContainer MQB_05_AutomaticallyLockCarDoors()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0570", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0600", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_AutomaticallyLockCarDoorsWhenKeyIsOutsideOfTheCarAndAllDoorsAreClosed_Name"), "", "732", "79C", "20103", mQBAlternativeContainer, mQBAlternativeContainer2);
	}

	public static ICodingContainer Lock_AutolockRear()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6A", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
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
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_AutolockRearPartOfTheVehicle_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer Lock_AutoUnlock()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6A", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_AutoUnlockDoors_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer Lock_AutolockAtSpeed()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6A", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_AutoLockDoorsAfterSpeedThresholdWasReached_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer Lock_AutoUnlockWhenSelectorInParking_NAR()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6A", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 3, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_AutoUnlockDoorsWhenSelectorInParking_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer Lock_LockMenu()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A65", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_LockMenuInMmi_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer Lock_Unlockmenu()
	{
		MQBAdaptationOption opt_off = MQBAdaptationTemplate.DisableOption;
		MQBAdaptationOption opt_vis = new MQBAdaptationOption(Translate.GetString("codingDB_VisibleOnly_Name"), "01");
		MQBAdaptationOption opt_adj = new MQBAdaptationOption(Translate.GetString("codingDB_Adjustable_Name"), "10");
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6A", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			else if (value == opt_vis.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			else if (value == opt_adj.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			else if (value == opt_vis.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
			}
			else if (value == opt_adj.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_UnlockMenuInMmi_Name"), "", "70E", "778", "31347", opt_off, opt_vis, opt_adj)
		{
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer Lock_UnlockDoorsVariants()
	{
		MQBAdaptationOption opt_all = new MQBAdaptationOption(Translate.GetString("codingDB_AllDoors_Name"), "01");
		MQBAdaptationOption opt_driver = new MQBAdaptationOption(Translate.GetString("codingDB_DriverDoorOnly_Name"), "10");
		MQBAdaptationOption opt_one_side = new MQBAdaptationOption(Translate.GetString("codingDB_DoorsOnOneSide_Name"), "10");
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A65", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_all.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			else if (value == opt_driver.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
			}
			else if (value == opt_one_side.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_all.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			else if (value == opt_driver.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
			}
			else if (value == opt_one_side.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, Translate.GetString("codingDB_UnlockDoorsOptions_Name"), "", "70E", "778", "31347", opt_all, opt_driver, opt_one_side)
		{
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer RaiseAndLowerWindowsWithKeyFob()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A69", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit3 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A9A", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit4 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			return array;
		}, null);
		new MQBAlternativeCoding("70E", "778", "31347", mQBAlternativeContainerForUnit3, mQBAlternativeContainerForUnit4);
		return new MQBMultipleCoding(CodingGroup.Doors, Translate.GetString("codingDB_OpenAndCloseWindowsHoldingKeyFobButtons_Name"), "", false, mQBAlternativeCoding);
	}

	public static ICodingContainer EasyOpen_Unit09_Part()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A68", "31347", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D0D", "31347", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 5, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 5, 7, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Name = "Easy open: Unit 09: Virtual pedal",
			InnerDescription = "Verdecksteuergeraet:\r\n- Virtuelles_Pedal_HMI_einstellba\r\n- Virtuelles_Pedal_Verbau\r\n- Virtuelles_Pedal",
			Group = CodingGroup.Boot
		};
	}

	public static ICodingContainer FuelTankLockSystemType()
	{
		MQBAdaptationOption opt_Bidirectional = new MQBAdaptationOption("Bidirectional", "00");
		MQBAdaptationOption item = new MQBAdaptationOption("Unidirectional", "01");
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A65", "31347", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == opt_Bidirectional.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0600", "31347", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == opt_Bidirectional.Value)
			{
				BitHelpers.SwitchBitInByte(array, 9, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 9, 3, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		mQBAlternativeCoding.Name = Translate.GetString("coding_mqb_FuelTankLockSystemType");
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(opt_Bidirectional);
		mQBAlternativeCoding.Options.Add(item);
		mQBAlternativeCoding.Group = CodingGroup.Doors;
		return mQBAlternativeCoding;
	}
}
