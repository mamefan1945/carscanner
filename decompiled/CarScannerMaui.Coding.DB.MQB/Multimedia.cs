using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Multimedia
{
	public static ICodingContainer MQB_5F_RearCameraInstalled()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0600", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 19, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 19, 4, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_RearCameraInstalled_Name") + " (MIB2)", Translate.GetString("codingDB_RearCameraInstalled_Description"), "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB);
	}

	public static ICodingContainer MQB_5F_RearCameraInstalledMIB3()
	{
		MQBAdaptationOption opt_no = MQBAdaptationTemplate.DisableOption;
		MQBAdaptationOption opt_no_legal_screen = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (no legal screen)", "01");
		MQBAdaptationOption opt_legal_screen = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (legal screen)", "10");
		MQBAlternativeContainerFor5FMIB3 item = new MQBAlternativeContainerFor5FMIB3("0505", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == opt_no.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			else if (value == opt_no_legal_screen.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
			}
			else if (value == opt_legal_screen.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_RearCameraInstalled_Name") + " (MIB3)", Translate.GetString("codingDB_RearCameraInstalled_Description"), "773", "7DD", "20103", opt_no, opt_no_legal_screen, opt_legal_screen)
		{
			Alternatives = { (MQBAlternativeContainer)item }
		};
	}

	public static ICodingContainer MQB_5F_AMRadio()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0600", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 14, 1, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 14, 1, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0559", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_AmRadio_Name"), "Enable or disable AM radio", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
	}

	public static ICodingContainer MQB_5F_AUXInEnable()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0600", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 8, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 8, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0559", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_AuxInputActivation_Name"), "", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
	}

	public static ICodingContainer MQB_5F_DashboardDisplayPictures()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0B5A", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0B5A", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_DisplayCallPicturesAlbumCoversAndRadiostationsArtOnActiveInfoDisplayAid_Name"), "", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
	}

	public static ICodingContainer MQB_5F_OffroadModeDisplayInMMI_Var2()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 16, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 16, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 16, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 16, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("773", "7DD", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3D", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 21, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 21, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1D", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 21, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 21, 6, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 21, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 21, 6, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 21, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 21, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("773", "7DD", mQBAlternativeContainer3, mQBAlternativeContainer4);
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0600", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 24, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 24, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0558", "20103", (byte[] data, string value, MQBAlternativeCoding coding) =>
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
		MQBAlternativeCoding mQBAlternativeCoding3 = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
		mQBAlternativeCoding3.PostWriteCommands = "1102";
		return new MQBMultipleCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_ShowOffroadScreenInMultimediaSystem_Name"), "", false, mQBAlternativeCoding, mQBAlternativeCoding2, mQBAlternativeCoding3)
		{
			InnerDescription = Translate.GetString("codingDB_ShowOffroadScreenInMultimediaSystem_InnerDescription")
		};
	}

	public static ICodingContainer MQB_5F_TripComputerAvailableWithIgnitionOff()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 1, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 10, 6, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 10, 6, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_AccessTripComputerInMultimediaWhenIgnitionTurnedOff_Name"), "", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2)
		{
			RequiresPro = false
		};
	}

	public static MQBEasyCodingItem MQB_5F_DeveloperModeActivation()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, Translate.GetString("codingDB_MultimediaDeveloperModeActivation_Name"), "", "243F", "773", "7DD", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 1;
			}
			else
			{
				array[0] = 0;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			PreWriteCommands = "104F",
			InnerDescription = Translate.GetString("codingDB_MultimediaDeveloperModeActivation_InnerDescription")
		};
	}

	public static ICodingContainer MQB_5F_EcoDriving()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 37, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 37, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 37, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 37, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 37, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 37, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 37, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 37, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 35, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 35, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 35, 5, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 35, 4, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 35, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 35, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 35, 5, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 35, 4, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 35, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 35, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 35, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 35, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 35, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 35, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 35, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 35, 3, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_EcoDrivingStatisticsDisplayGreenBlueMenu_Name"), "", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer MQB_5F_OilLevel()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 18, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 18, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 18, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 18, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 18, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 18, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 18, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 18, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 18, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 18, 6, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 18, 5, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 18, 4, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 18, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 18, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 18, 5, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 18, 4, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 18, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 18, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 18, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 18, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 18, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 18, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 18, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 18, 3, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_DisplayOilLevelInMultimediaSystem_Name"), "Audi TT", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer MQB_5F_DrivingSchool()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[34] = 5;
			}
			else
			{
				array[34] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 34, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 34, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 34, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 34, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[34] = 5;
			}
			else
			{
				array[34] = 0;
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_DisplayDrivingSchoolModeInMmi_Name"), "", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2)
		{
			PostWriteCommands = "1102",
			RequiresPro = false
		};
	}

	public static MQBEasyCodingItem ConfirmInstallationChanges()
	{
		MQBAdaptationOption mQBAdaptationOption = new MQBAdaptationOption(Translate.GetString("codingDB_Confirm_Name"), "01");
		return new MQBEasyCodingItem(CodingGroup.Multimedia, Translate.GetString("codingDB_ConfirmationOfInstallationChanges_Name"), Translate.GetString("codingDB_ConfirmationOfInstallationChanges_Description"), "0B2E", VagUnitHelper.GetRequestHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = (byte)(array[0] ^ 0xC9);
				array[1] = (byte)(array[1] ^ 0xD2);
			}
			return array;
		}, null, mQBAdaptationOption)
		{
			HasCurrentState = false
		};
	}

	public static ICodingContainer MQB_5F_CDRipping()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0600", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 24, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 24, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0557", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_CdRipping_Name"), Translate.GetString("codingDB_CdRipping_Description"), "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
	}

	public static IEnumerable<ICodingContainer> MIB2_HMI_SpeedByOneByte()
	{
		List<ICodingContainer> list = new List<ICodingContainer>(26);
		for (int num = 0; num < 26; num++)
		{
			VIM_MIB2TestOneByte item = new VIM_MIB2TestOneByte(num);
			list.Add(item);
		}
		return list;
	}

	public static ICodingContainer MIB3_WirelessAppleCarPlay()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0516", "5F", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0B43", "5F", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0555", "5F", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0517", "5F", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem5 = new MQBEasyCodingItem("0518", "5F", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Multimedia, "Wireless connectivity for Apple CarPlay (MIB3)", "Use this to activate wireless connectivity for Apple CarPlay. On some units enables wireless Android Auto too. MIB3 only!", false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem5)
		{
			InnerDescription = "Compatiblity and abbility to activate this features depends on your multimedia unit, car selling region and on your phone.\nOn some cars CarPlay activates, but AndroidAuto doesn't.",
			Translations = 
			{
				new TranslationItem("ru", "Беспроводное подключение для Apple CarPlay (MIB3)", "Используйте для активации беспроводного подключения к Apple CarPlay. На Skoda Rapid 2020-2021 при этом активируется и беспроводной Android Auto. Только для MIB3!", "Совместимость и возможность активации этих функций зависит от вашего мультимедийного устройства, от региона продажи автомобиля и от возможностей вашего телефона.\nНа некоторых автомобилях активируется только беспроводное подключение к Apple CarPlay, но не к Android Auto.\nВНИМАНИЕ! Эта функция не активирует Car Play или Android Auto, а только беспроводное подключение к ним. Эти функции должны быть у вас уже активированы с завода.\nSWING не поддерживается.")
			}
		};
	}

	public static ICodingContainer MQB_5F_SecondPhoneSupport()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("22AD", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0553", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.Multimedia, "", "", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "17", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 11, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 11, 6, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Multimedia, Translate.GetString("codingDB_SecondPhone"), "", false, mQBAlternativeCoding, mQBEasyCodingItem);
	}

	public static ICodingContainer MQB_5F_NHTSA_NoSoftKeyboard()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("052A", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("052A", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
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
		return new MQBAlternativeCoding(CodingGroup.Multimedia, "Apple CarPlay software keyboard limitation", "nhtsa_limitation_switches_for_carplay_no_softKeyboard", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2)
		{
			InnerDescription = "MIB2, MIB3 supported, MIB1 not supported"
		};
	}

	public static ICodingContainer MQB_5F_RadioArtDB()
	{
		MQBAdaptationOption[] options = new MQBAdaptationOption[54]
		{
			new MQBAdaptationOption(MQBAdaptationTemplate.DisableOption.Title, "0"),
			new MQBAdaptationOption("AUTO", "1"),
			new MQBAdaptationOption("Belarus", "2"),
			new MQBAdaptationOption("Belgium", "3"),
			new MQBAdaptationOption("Bosnia and Herzegovina", "4"),
			new MQBAdaptationOption("Bulgaria", "5"),
			new MQBAdaptationOption("Denmark", "6"),
			new MQBAdaptationOption("Germany", "7"),
			new MQBAdaptationOption("Estonia", "8"),
			new MQBAdaptationOption("Finland", "9"),
			new MQBAdaptationOption("France", "10"),
			new MQBAdaptationOption("Greece", "11"),
			new MQBAdaptationOption("Ireland", "12"),
			new MQBAdaptationOption("Iceland", "13"),
			new MQBAdaptationOption("Italy", "14"),
			new MQBAdaptationOption("Croatia", "15"),
			new MQBAdaptationOption("Liechtenstein", "16"),
			new MQBAdaptationOption("Lithuania", "17"),
			new MQBAdaptationOption("Luxembourg", "18"),
			new MQBAdaptationOption("Monaco", "20"),
			new MQBAdaptationOption("Montenegro", "21"),
			new MQBAdaptationOption("Netherlands", "22"),
			new MQBAdaptationOption("Norway", "23"),
			new MQBAdaptationOption("Austria", "24"),
			new MQBAdaptationOption("Poland", "25"),
			new MQBAdaptationOption("Portugal", "26"),
			new MQBAdaptationOption("Romania", "27"),
			new MQBAdaptationOption("Russia ", "28"),
			new MQBAdaptationOption("Sweden", "30"),
			new MQBAdaptationOption("Switzerland", "31"),
			new MQBAdaptationOption("Serbia", "32"),
			new MQBAdaptationOption("Slovakia", "33"),
			new MQBAdaptationOption("Slovenia", "34"),
			new MQBAdaptationOption("Spain", "35"),
			new MQBAdaptationOption("Czech Republic", "36"),
			new MQBAdaptationOption("Turkey", "37"),
			new MQBAdaptationOption("Ukraine", "38"),
			new MQBAdaptationOption("Hungary", "39"),
			new MQBAdaptationOption("United Kingdom", "41"),
			new MQBAdaptationOption("Cyprus", "42"),
			new MQBAdaptationOption("Moldova", "43"),
			new MQBAdaptationOption("Latvia", "44"),
			new MQBAdaptationOption("Macedonia ", "45"),
			new MQBAdaptationOption("Faeroes", "46"),
			new MQBAdaptationOption("Albania", "47"),
			new MQBAdaptationOption("Gibraltar", "48"),
			new MQBAdaptationOption("Andorra", "49"),
			new MQBAdaptationOption("Kosovo", "50"),
			new MQBAdaptationOption("Moscow", "51"),
			new MQBAdaptationOption("Saint Petersburg", "52"),
			new MQBAdaptationOption("Novosibirsk", "53"),
			new MQBAdaptationOption("Yekaterinburg", "54"),
			new MQBAdaptationOption("Nizhny Novgorod", "55"),
			new MQBAdaptationOption("Europe", "69")
		};
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("22AD", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array2 = new byte[data.Length];
			Array.Copy(data, 0, array2, 0, data.Length);
			byte b2 = (byte)int.Parse(value, CultureInfo.InvariantCulture);
			array2[6] = b2;
			return array2;
		}, (byte[] data, MQBAlternativeCoding coding2) =>
		{
			coding2.StartByteId = 6;
			byte b2 = data[coding2.StartByteId];
			string s_byte = b2.ToString(CultureInfo.InvariantCulture);
			MQBAdaptationOption mQBAdaptationOption = options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption2) => mQBAdaptationOption2.Value == s_byte);
			return (mQBAdaptationOption != null) ? mQBAdaptationOption.Title : MQBAdaptationTemplate.UNKNOWN_TITLE;
		});
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0559", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array2 = new byte[data.Length];
			Array.Copy(data, 0, array2, 0, data.Length);
			byte b2 = (byte)int.Parse(value, CultureInfo.InvariantCulture);
			array2[0] = b2;
			return array2;
		}, (byte[] data, MQBAlternativeCoding coding2) =>
		{
			coding2.StartByteId = 0;
			byte b2 = data[coding2.StartByteId];
			string s_byte = b2.ToString(CultureInfo.InvariantCulture);
			MQBAdaptationOption mQBAdaptationOption = options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption2) => mQBAdaptationOption2.Value == s_byte);
			return (mQBAdaptationOption != null) ? mQBAdaptationOption.Title : MQBAdaptationTemplate.UNKNOWN_TITLE;
		});
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.Multimedia, Translate.GetString("coding_DB_RadioArtCoverDB_Name"), "", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
		mQBAlternativeCoding.Options.Clear();
		MQBAdaptationOption[] array = options;
		foreach (MQBAdaptationOption item in array)
		{
			mQBAlternativeCoding.Options.Add(item);
		}
		return mQBAlternativeCoding;
	}

	public static ICodingContainer ResetToFactorySettings_FactorySettings()
	{
		MQBAdaptationOption mQBAdaptationOption = new MQBAdaptationOption("Stop", "310203E7");
		return new MQBServiceProcedure
		{
			Group = CodingGroup.Multimedia,
			Name = "Reset to factory setting",
			Description = "Basic settings",
			Unit = "5F",
			CancelOption = mQBAdaptationOption,
			Options = 
			{
				new MQBAdaptationOption("Factory setting", "310103E7040000"),
				new MQBAdaptationOption("Internal measured values", "310103E7040001"),
				new MQBAdaptationOption("Active noise reduction", "310103E7040002"),
				mQBAdaptationOption
			}
		};
	}

	public static ICodingContainer MQB_5F_DisplayCharismaDriveMode()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[17] = 5;
			}
			else
			{
				array[17] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[17] = 160;
				}
				else
				{
					array[17] = 0;
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[17] = 5;
			}
			else
			{
				array[17] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("5F", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[23] = 9;
			}
			else
			{
				array[23] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[23] = 66;
				}
				else
				{
					array[23] = 0;
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[23] = 33;
			}
			else
			{
				array[23] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("5F", mQBAlternativeContainer3, mQBAlternativeContainer4);
		return new MQBMultipleCoding(CodingGroup.Multimedia, "Display Drive mode selection in MMI", "Requires Drive Mode to be activated in Gateway", false, mQBAlternativeCoding, mQBAlternativeCoding2);
	}

	public static ICodingContainer MQB_5F_DisplayStartStopInfo()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[39] = 5;
			}
			else
			{
				array[39] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[39] = 160;
				}
				else
				{
					array[39] = 0;
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[39] = 5;
			}
			else
			{
				array[39] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("5F", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[39] = 9;
			}
			else
			{
				array[39] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[39] = 66;
				}
				else
				{
					array[39] = 0;
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[39] = 33;
			}
			else
			{
				array[39] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("5F", mQBAlternativeContainer3, mQBAlternativeContainer4);
		return new MQBMultipleCoding(CodingGroup.Multimedia, "Display Start Stop information in MMI", "", false, mQBAlternativeCoding, mQBAlternativeCoding2);
	}
}
