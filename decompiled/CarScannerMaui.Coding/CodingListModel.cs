using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Coding.DB.Haval;
using CarScannerMaui.Coding.DB.HyundaiKia;
using CarScannerMaui.Coding.DB.MLB;
using CarScannerMaui.Coding.DB.MLB_A4B9;
using CarScannerMaui.Coding.DB.MLB_EVO;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Coding.DB.Nissan;
using CarScannerMaui.Coding.DB.PQ26;
using CarScannerMaui.Coding.DB.PQ26_NewRapid2020;
using CarScannerMaui.Coding.DB.PQ35;
using CarScannerMaui.Coding.DB.Renault;
using CarScannerMaui.Coding.DB.Subaru;
using CarScannerMaui.Coding.DB.Toyota;
using CarScannerMaui.Coding.DB.VAG_OTHER;
using CarScannerMaui.Coding.DB.Volvo;
using CarScannerMaui.Coding.DB.VWTP;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding;

public class CodingListModel : INotifyPropertyChanged
{
	private bool _IsPlatformSelectorVisible;

	private ValueItemWithTranslation _CurrentPlatform = new ValueItemWithTranslation();

	private List<ICodingContainer> LoadedCollection = new List<ICodingContainer>();

	private List<ICodingContainer> CodingCollection = new List<ICodingContainer>();

	private string _Filter = "";

	public string WarningSpecific { get; set; } = "";

	public bool IsPlatformSelectorVisible
	{
		get
		{
			return _IsPlatformSelectorVisible;
		}
		set
		{
			_IsPlatformSelectorVisible = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsPlatformSelectorVisible"));
		}
	}

	public ValueItemWithTranslation CurrentPlatform
	{
		get
		{
			return _CurrentPlatform;
		}
		set
		{
			_CurrentPlatform = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentPlatform"));
		}
	}

	public ObservableCollection<ValueItemWithTranslation> Platforms { get; private set; } = new ObservableCollection<ValueItemWithTranslation>();

	public ObservableCollection<ICodingContainer> FilteredCollection { get; private set; } = new ObservableCollection<ICodingContainer>();

	public string Filter
	{
		get
		{
			return _Filter;
		}
		set
		{
			if (!(_Filter != value))
			{
				return;
			}
			_Filter = value;
			if (string.IsNullOrEmpty(_Filter))
			{
				SetFilteredCollection(CodingCollection);
				return;
			}
			List<ICodingContainer> list = new List<ICodingContainer>(CodingCollection);
			string[] array = Filter.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string word in array)
			{
				list = list.Where((ICodingContainer codingContainer) => (!string.IsNullOrEmpty(codingContainer.Name) && codingContainer.Name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(codingContainer.Description) && codingContainer.Description.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
			}
			SetFilteredCollection(list);
		}
	}

	public ObservableCollection<CodingGroupCollection> Groups { get; private set; } = new ObservableCollection<CodingGroupCollection>();

	public event PropertyChangedEventHandler? PropertyChanged;

	public static bool IsCodingAvailable(bool checkVin)
	{
		if (SharedSettings.Current.ShowExperimental)
		{
			CustomCodingsListViewModel customCodingsListViewModel = new CustomCodingsListViewModel();
			customCodingsListViewModel.Load();
			if (customCodingsListViewModel.Count > 0)
			{
				return true;
			}
		}
		try
		{
			if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU && !App.OBDSimulator.IsActive)
			{
				string text = SharedSettings.Current.BrandForDTC;
				if (string.IsNullOrEmpty(text))
				{
					text = SharedSettings.Current.SelectedBrand;
				}
				if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && !string.IsNullOrEmpty(text) && VagUnitHelper.IsVag(text))
				{
					string vIN = App.OBDReader.CarInfoModel.VIN;
					if (!checkVin)
					{
						return true;
					}
					if (!string.IsNullOrEmpty(vIN) && vIN.Length >= 10 && vIN[9] >= 'C')
					{
						return true;
					}
				}
				if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit && SharedSettings.Current.ShowExperimental && !string.IsNullOrEmpty(text) && VagUnitHelper.IsVag(text))
				{
					return true;
				}
				if (((App.OBDReader.CurrentELMFormat == ELMFormat.KWP) & checkVin) && !string.IsNullOrEmpty(text) && VagUnitHelper.IsVag(text))
				{
					string vIN2 = App.OBDReader.CarInfoModel.VIN;
					if (!string.IsNullOrEmpty(vIN2) && vIN2.Length >= 10 && vIN2[9] >= '9')
					{
						return true;
					}
				}
				else
				{
					if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP && (SharedSettings.Current.ProfileUpdateAlias == "c83763c04180489992fd1fedd17eaec5" || SharedSettings.Current.ProfileUpdateAlias == "Sirius D42 (EN)" || SharedSettings.Current.ProfileUpdateAlias == "6d7cef6bb26b48bb8f31cdfeba9e289f" || SharedSettings.Current.ProfileUpdateAlias == "Sirius D42 (RU)"))
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
					{
						switch (text)
						{
						case "Opel":
						case "Chevrolet":
						case "Vauxhall":
						case "Daewoo":
						case "Holden":
							return true;
						}
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && text == "Mitsubishi")
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && text == "Nissan" && SharedSettings.Current.ShowExperimental)
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && text == "Nissan" && SharedSettings.Current.SelectedProfileV2Name.Contains("Leaf"))
					{
						return true;
					}
					if (new string[7] { "6e121b9dbd814f6bbf48df31c44bbcf5", "Nissan X-Trail T31 2.0", "fe6c577e35d3481cb0224323bbf90860", "698734883a5d461ca3e016bc3ba1fe3b", "Nissan X-Trail T31 2.5", "293952d48d9240c588356e57a0d9b94a", "Nissan X-Trail T31 CVT" }.Contains(SharedSettings.Current.ProfileUpdateAlias) && (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit || App.OBDReader.CurrentELMFormat == ELMFormat.KWP))
					{
						return true;
					}
					if (new string[17]
					{
						"Qashqai J11", "d5c487cd83354b52a8245759aa2ffce4", "Qashqai J11 1.5dci K9K 636 [EN]", "896225c9ee8f48abbdb9b48bf135f2da", "Qashqai J11 1.5dci K9K 636 [RU]", "c3f57cd35c1e4fd9aa3cc7b57cf254a9", "Rogue T32 2014-2020", "513ecb4ac8eb4df5addf1acf6887f8f8", "X-Trail T32", "d4d7c86928de468c9259bcff2c2d95fe",
						"X-Trail T32 (NT32) 2.0 MR20DD [EN]", "X-Trail T32 (NT32) 2.0 MR20DD [RU]", "aa016831f2ce473483f6c02463038a47", "X-Trail T32, Qashqai 1.6 dCi R9M [EN]", "02316b1b16344ee7922a4f9e7140aa24", "X-Trail T32, Qashqai 1.6 dCi R9M [RU]", "03fa97678ac0457fa6bdd8780903875f"
					}.Contains(SharedSettings.Current.ProfileUpdateAlias) && App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && (text == "Hyundai" || text == "Kia"))
					{
						return true;
					}
					if ((text == "Renault" || text == "Dacia") && (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit || App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit || App.OBDReader.CurrentELMFormat == ELMFormat.KWP))
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
					{
						switch (text)
						{
						case "Lada":
						case "Лада":
						case "ВАЗ":
						case "VAZ":
							return true;
						}
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && text == "Toyota")
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && text == "Lexus")
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && text == "Volvo")
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit && (text == "Honda" || text == "Acura"))
					{
						return true;
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
					{
						switch (text)
						{
						case "Haval":
						case "Hover":
						case "Great Wall":
							if (SharedSettings.Current.ProfileUpdateAlias == "17e35e3c0b974724b2a7d6533c755aac" || SharedSettings.Current.ProfileUpdateAlias == "6dcaa7bc7c5948ddb5aab6530fbd6575" || SharedSettings.Current.ProfileUpdateAlias == "6cc38fcd23fc4017a78f18ba2b45b352")
							{
								return true;
							}
							break;
						}
					}
					if (SharedSettings.Current.ShowExperimental && App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
					{
						switch (text)
						{
						case "Haval":
						case "Great Wall":
						case "Ora":
						case "Tank":
						case "WEY":
							return true;
						}
					}
					if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && text == "Subaru")
					{
						return true;
					}
				}
			}
		}
		catch (Exception)
		{
			return false;
		}
		return false;
	}

	public CodingListModel()
	{
		SetBrandSpecificValues();
	}

	private void SetBrandSpecificValues()
	{
		switch (SharedSettings.Current.SelectedBrand)
		{
		case "Audi":
		case "Skoda":
		case "Seat":
		case "Volkswagen":
		case "Jetta":
		{
			WarningSpecific = Translate.GetString("coding_WarningVAG");
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WarningSpecific"));
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				IsPlatformSelectorVisible = true;
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit)
			{
				IsPlatformSelectorVisible = false;
			}
			List<ValueItemWithTranslation> list = PackageFileReader.DeserilzeFromEmbeddedFile<List<ValueItemWithTranslation>>("vagplatforms.db");
			Platforms.Clear();
			foreach (ValueItemWithTranslation item2 in list)
			{
				Platforms.Add(item2);
			}
			ValueItemWithTranslation item = new ValueItemWithTranslation
			{
				Title = Translate.GetString("coding_Group_Other"),
				Description = Translate.GetString("coding_vag_other_platform"),
				Value = "VAG_OTHER"
			};
			Platforms.Add(item);
			break;
		}
		default:
			WarningSpecific = "";
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("WarningSpecific"));
			IsPlatformSelectorVisible = false;
			Platforms.Clear();
			break;
		}
	}

	private void SetFilteredCollection(IEnumerable<ICodingContainer> input)
	{
		FilteredCollection.Clear();
		foreach (ICodingContainer item in input)
		{
			FilteredCollection.Add(item);
		}
	}

	private void LoadVAG_MLB_A4B9()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("a4b9adaptations.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		ICodingContainer[] collection2 = new ICodingContainer[21]
		{
			CarScannerMaui.Coding.DB.MLB_A4B9.Assistance.HighBeamAssistance(),
			CarScannerMaui.Coding.DB.MLB_A4B9.Assistance.LaneAssist(),
			Service.ResetOilService(),
			Service.ResetInspectionService(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DrivingSchool(),
			new MQBMultimediaRestart(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_OilTemperatureDisplay(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_FreeSpaceInFuelTankDisplay(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_AccelerationDisplay(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ConfirmInstallationChanges(),
			new ThrottleAdaptationRoutine(),
			new VagUDSMassErrorReset(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ResetToFactorySettings_FactorySettings(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayCharismaDriveMode(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayStartStopInfo(),
			new FuelPumpTest(),
			new VIM_MIB2(),
			new VIM_MIB3v2(),
			new MIM_MIB2(),
			new MIM_MIB3v2(),
			new DPFServiceRegenerationWhileDriving(" #2")
		};
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.AddRange(collection2);
		LoadedCollection.Add(new DPFServiceRegeneration());
		LoadedCollection.Add(new DPFServiceRegenerationCVMD());
		LoadedCollection.AddRange(VagBrakeBleeding.BuildBrakeBleed_MLBEVO_A4B9());
		LoadedCollection.AddRange(VagBrakeBleeding.BuildParkingBrake_MLBEVO_A4B9());
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MLB_A4B9.Multimedia.UserSelectionScreen_MMI_MIB3());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MLB_A4B9.Multimedia.PrivacyWarningScreen_MMI_MIB3());
		List<ICodingContainer> collection3 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("q7mq8.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
		LoadedCollection.AddRange(collection3);
		LoadedCollection.Add(new ParkingBrakeRoutine_MLBEVO());
		LoadedCollection.Add(new MH2P_PartitionFormat());
		LoadedCollection.AddRange(MQBUnitBackupCreator.BuildBackupCreators("mlbevo"));
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MLB_EVO.Brakes.BrakePressureSensorBasicAdaptation());
		LoadedCollection.Add(AT.ZH8HP_QuickAdaptation());
		LoadedCollection.Add(AT.ZH8HP_ResetSystemSpecificAdaptationValues());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MLB_A4B9.Multimedia.MIB2SoundDataset_audio_parameter_sound_0x3000());
		if (SharedSettings.Current.ShowExperimental)
		{
			LoadedCollection.AddRange(DatasetDumps.Create5FDatasetDumps());
			LoadedCollection.AddRange(new ICodingContainer[22]
			{
				DatasetDumps.DataSet_65_0x7E0800(),
				DatasetDumps.DataSet_47(),
				new MQBMode22ParametrizeSilentDump("13", "7200"),
				new MQBMode22ParametrizeSilentDump("13", "7201"),
				new MQBMode22ParametrizeSilentDump("13", "7202"),
				new MQBMode22ParametrizeSilentDump("13", "7203"),
				new MQBMode22ParametrizeSilentDump("5F", "7201"),
				new MQBMode22ParametrizeSilentDump("5F", "7202"),
				new MQBMode22ParametrizeSilentDump("5F", "7203"),
				new MQBMode22ParametrizeSilentDump("5F", "7204"),
				new MQBMode22ParametrizeSilentDump("5F", "7205"),
				new MQBMode22ParametrizeSilentDump("5F", "7206"),
				new MQBMode22ParametrizeSilentDump("5F", "720B"),
				new MQBMode22ParametrizeSilentDump("5F", "720C"),
				new MQBMode22ParametrizeSilentDump("5F", "720D"),
				new MQBMode22ParametrizeSilentDump("5F", "7210"),
				new MQBMode22ParametrizeSilentDump("5F", "7211"),
				new MQBMode22ParametrizeSilentDump("5F", "7212"),
				new MQBMode22ParametrizeSilentDump("5F", "7213"),
				new MQBMode22ParametrizeSilentDump("5F", "7214"),
				new MQBMode22ParametrizeSilentDump("5F", "7215"),
				new MQBMode22ParametrizeSilentDump("5F", "7216")
			});
		}
	}

	private void LoadVAG_MQB()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("mqbadaptations.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		List<ICodingContainer> collection2 = new List<ICodingContainer>
		{
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_A5_AdaptavieLaneAssist(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_A5_AdaptavieLaneAssistPatch(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_A5_HighBeamAssistVariants(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_13_OvertakingRightPrevention(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_17_RoadSignDetectionCamera_3Q0_980_654_Navi(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_17_RoadSignDetectionCamera_3Q0_980_654_NoNavi(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_LaneAssist_3Q0980654(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_13_ActiveCruiseControlAlgorythmSelection(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_LaneAssist_2Q0980654(),
			CarScannerMaui.Coding.DB.MQB.Assistance.HighBeamAssistantSaveState(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_LaneAssist_5Q0980653(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_17_RoadSignDetectionCamera_5Q0(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_13_ACC_OperationMode(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_A5_LaneAssistSaveState(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_09_HighBeamAssistStep2(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_09_HighBeamAssistantMenu(),
			CarScannerMaui.Coding.DB.MQB.Brakes.MQB_03_ESCMenu(),
			CarScannerMaui.Coding.DB.MQB.Brakes.MQB_03_HillHoldControlActivation(),
			CarScannerMaui.Coding.DB.MQB.Brakes.MQB_03_XDS_Activation(),
			CarScannerMaui.Coding.DB.MQB.Brakes.MQB_ForceEnableAutoHoldWithoutButtonControl(),
			CarScannerMaui.Coding.DB.MQB.Brakes.BrakePressureSensorBasicAdaptation(),
			CarScannerMaui.Coding.DB.MQB.TPMS.MQB_TPMS_Indirect(),
			CarScannerMaui.Coding.DB.MQB.TPMS.MQB_TPMS_Indirect_PatchForParkAssist(),
			CarScannerMaui.Coding.DB.MQB.TPMS.TPMSDisplayInMMI(),
			CarScannerMaui.Coding.DB.MQB.TPMS.MQB_DisableDirectTPMSSystem(),
			new TPMSResetRoutine(),
			CarScannerMaui.Coding.DB.MQB.Climate.MQB_08_BlowerDisplayInAuto(),
			CarScannerMaui.Coding.DB.MQB.Climate.MQB_08_AutomaticWheelHeat(),
			CarScannerMaui.Coding.DB.MQB.Climate.MQB_08_AutomaticWheelHeat2021PatchOnly(),
			CarScannerMaui.Coding.DB.MQB.Climate.FlapAdaptations(),
			CarScannerMaui.Coding.DB.MQB.Climate.WindshieldHeaterAutoOnThreshold(),
			WebastoProcedures.DisengageHeater(),
			WebastoProcedures.UnlockHeater(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.DisableTurnOnLightWarning_09(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_FreeSpaceInFuelTankDisplay(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_PointerTest(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_Time24HoursFormat(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_LapTimerDisplay(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_OilTemperatureDisplay(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_AccelerationDisplay(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_OutsideTemperatureDisplay(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_WarningWhen120kmh(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_WarnAboutRearFogLightsSpeedLimit(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_DisplaySoC(),
			EngineAndPowertrain.MQB_44_TorqueSteeringCompensation(),
			EngineAndPowertrain.IdleRPMAdaptationDiesel(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.MQB_09_RearLightsWhenDayLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.MQB_09_CornerActivation_NOT_LED(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.MQB_09_FogLightWithHighBeam_LED_Only(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.MQB_09_FogLightBlinkWithHighBeamBlink_LED_Only(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.MQB_09_FogLightOnAndBlinkWithHighBeam_LED_Only(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.BlinkRearTurnLightsWithRearLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnOffDRLWhenParkingBrakeOn(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnLightsPoliteBlinks(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnOffDRLWhenLightSwitchOff(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.DRLSteupInMMI(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.MirrorLightsWithAreaView(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.SkodaKodiaqDRLLigthsWithStripes(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.MQB_09_Kodiaq_RearSideLightAudiStyle(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.BlinkFrontTurnLightsWithDRL(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.DimmDRLWhenFrontTurnLight_AudiStyle(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.CornerUpperSpeedThreshold(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.CornerRegulation(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.MQB_09_LightSwitchWithAutoMode(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.OctaviaA7_SecondsRearFogLight(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.KodiaqHalogenDisableFrontSideLightWhenHeadlightsEngaged(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.KodiaqBlinkStripesWithTurnLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TiguanIIBlinkRearSideLightsWithTurnLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.Tiguan3DLED_RearLightsWhenDayLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TiguanBASIC_LED_RearLightsWhenDayLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.EmergencyBrakingLightsWithTurnSignals(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.EmergencyBrakingLightsWithBrakeLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.EmergencyBrakingLightsWithBrakeLightsPhase2(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnOnFogLightsWhenReversing(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.SkodaSuperB_MK3_2019(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.Tiguan3DLED_RearLightsAudiStyle(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.FogLights_ActivateAndBlinkWithHighBeam(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.FogLights_ActivateWithHighBeam(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.FogLights_BlinkWithHighBeam(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.LimitMaxFrontLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnLights_USStyleHalogenOnly(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.ComingHomeLamps(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.LicensePlate_LampsType(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.SeatLeon5F_BlinkRearSideLightWithTurnSignals(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.ComingHomeActivationEvents(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.ComingHomeActivation(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.ReduceDRLBrightness(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.DrivingLightsByDay(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.DynamicTurnLights_Tiguan2FL(),
			InteriorLights.SmoothButtonsLight(),
			InteriorLights.MQB_09_AmbientLight30Colors_Alt_DashMMI(),
			InteriorLights.MQB_09_AmbientLight30Colors_Alt_Doors(),
			InteriorLights.MQB_09_AmbientLight30ColorsVar2_DashMMI(),
			InteriorLights.MQB_09_AmbientLight30ColorsVar2_Doors(),
			InteriorLights.MQB_09_AmbientLight10Colors_DashboardAndMMI(),
			InteriorLights.MQB_09_AmbientLight10Colors_Doors(),
			InteriorLights.StartButtonHeartBit(),
			InteriorLights.DontTurnOnInteriorLightsWhenTailgateOpened(),
			InteriorLights.MQB_AmbientColorWithDriveModeSelectionVar1(),
			InteriorLights.MQB_AmbientColorWithDriveModeSelectionVar2(),
			InteriorLights.AmbientLightColorsList1(),
			InteriorLights.AmbientLightColorsList1LIN(),
			InteriorLights.AmbientLightColorsList2(),
			InteriorLights.AmbientLightColorsList2LIN(),
			InteriorLights.FootwellLightsInstalled(),
			Mirrors.CloseMirrorsHoldingKeylessDoor(),
			Mirrors.MQB_09_OpenSideMirrorsWithUnlocking(),
			Mirrors.MQB_09_RightMirrorGoDownWhenReversWithMemmory(),
			Mirrors.MQB_09_RightMirrorGoDownWhenReversWithoutMemmory(),
			Mirrors.MQB_MirrorLightsWhenFolded(),
			Mirrors.Mirrors_FoldingMirrorsWhenRepeatLocking(),
			Mirrors.Mirrors_FoldingOptionsInMMI(),
			Mirrors.Mirrors_FunkSpiegelanklappen(),
			Mirrors.Mirrors_ProfilfunctionForFoldingMirrors(),
			Mirrors.Mirrors_SyncMenu(),
			Mirrors.Mirrors_HeaterAlwasyActive(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_RearCameraInstalled(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_RearCameraInstalledMIB3(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_AMRadio(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_AUXInEnable(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DashboardDisplayPictures(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_OffroadModeDisplayInMMI_Var2(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_TripComputerAvailableWithIgnitionOff(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DeveloperModeActivation(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_EcoDriving(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_OilLevel(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DrivingSchool(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MIB3_WirelessAppleCarPlay(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_NHTSA_NoSoftKeyboard(),
			CarScannerMaui.Coding.DB.MQB.Dashboard.DigitalDashboardConfigurationInMMI(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_RadioArtDB(),
			CarScannerMaui.Coding.DB.MLB_A4B9.Multimedia.UserSelectionScreen_MMI_MIB3(),
			CarScannerMaui.Coding.DB.MLB_A4B9.Multimedia.PrivacyWarningScreen_MMI_MIB3(),
			new MQBMultimediaRestart(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ConfirmInstallationChanges(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_SecondPhoneSupport(),
			new MH2P_PartitionFormat(),
			CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MQB_5F_BetterSoundBolero(),
			CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MQB_47_AcousticSystemCoding(),
			new VIM_MIB2(),
			new VIM_MIB3v2(),
			new MIM_MIB2(),
			new MIM_MIB3v2(),
			CarScannerMaui.Coding.DB.MQB.Other.CloseWindowsWhenRainy(),
			CarScannerMaui.Coding.DB.MQB.Other.PersonalizationActivation(),
			CarScannerMaui.Coding.DB.MQB.Other.PersonalizationSeatsPatch(),
			CarScannerMaui.Coding.DB.MQB.Other.LightsSwitchWithFogLightsInstalled(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.LightSensorInstalled(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.LightSensorSensivity(),
			Seats.MQB_36_ComfortEntryDriverSide(),
			Seats.MQB_06_ComfortEntryPassengerSide(),
			Seats.BasicSettingsDriverSeat(),
			Seats.BasicSettingsPassengerSeat(),
			MassageProcedure.MassageRoutineDriverSeat(),
			MassageProcedure.MassageRoutinePassengerSeat(),
			CarScannerMaui.Coding.DB.MQB.SoundsAndAlarm.MQB_6D_TailgateSound(),
			Washer.ReduceWasherDelay(),
			Washer.DropsTear_FrontWiper(),
			Washer.DropsTear_RearWiper(),
			Washer.MQB_09_ComfortRearWiper(),
			Washer.MQB_09_AutoRearWiper(),
			Washer.WipersServicePositionMenu(),
			Washer.ParkWipersAfterIgnitionTurnedOff(),
			Washer.MQB_HeadlightWasherInterval(),
			Washer.MQB_DelayBeforeHeadlightWasher(),
			Washer.MQB_HeadlightWasherDutyDuration(),
			Washer.MQB_StopWiperWhenHoodOpened(),
			Washer.MQB_ParkWiperWhenHoodOpened(),
			Washer.MIB3_DisplayWiperMenu(),
			Washer.MQB_09_RearCameraWashHMI(),
			Washer.LowWasherLevelSensorInstalled(),
			Washer.MQB_HeadlightWasher_DelayBetweenFirstAndSecondWash(),
			Washer.MQB_HeadlightWasher_SecondWashDuration(),
			Washer.MQB_HeadlightWasher_UseWasherWithLowLevel(),
			CarScannerMaui.Coding.DB.MQB.Doors.EasyOpenPart3_Kodiaq(),
			CarScannerMaui.Coding.DB.MQB.Doors.MQB_DriverElectricWindowTimeAfterIgnitionTurnedOff(),
			CarScannerMaui.Coding.DB.MQB.Doors.MQB_05_DisableKessyFrontDoors(),
			CarScannerMaui.Coding.DB.MQB.Doors.MQB_05_DisableKessyAllDoors(),
			CarScannerMaui.Coding.DB.MQB.Doors.MQB_05_AutomaticallyLockCarDoors(),
			CarScannerMaui.Coding.DB.MQB.Doors.EnableKeyFobWhileEngineRunning(),
			CarScannerMaui.Coding.DB.MQB.Doors.Lock_AutolockAtSpeed(),
			CarScannerMaui.Coding.DB.MQB.Doors.Lock_AutolockRear(),
			CarScannerMaui.Coding.DB.MQB.Doors.Lock_AutoUnlock(),
			CarScannerMaui.Coding.DB.MQB.Doors.Lock_AutoUnlockWhenSelectorInParking_NAR(),
			CarScannerMaui.Coding.DB.MQB.Doors.Lock_LockMenu(),
			CarScannerMaui.Coding.DB.MQB.Doors.Lock_UnlockDoorsVariants(),
			CarScannerMaui.Coding.DB.MQB.Doors.Lock_Unlockmenu(),
			CarScannerMaui.Coding.DB.MQB.Doors.RaiseAndLowerWindowsWithKeyFob(),
			new ParkingBrakeRoutineMQB(),
			new DSGAdaptationRoutine(),
			new DSGDQ381AdaptationRoutine(),
			new DPFServiceRegeneration(),
			new MQBAisinProcedures(),
			new FuelPumpTest(),
			new Haldex5FuelPumpTest(),
			Service.ResetOilService(),
			Service.ResetInspectionService(),
			Roof.AutomaticallyOpenAndCloseSunroofHoldingKeyFobKeys(),
			FeedbackSignals.AcousticFeedbackDurationOfAcousticFeedbackFromSimpleHorn(),
			FeedbackSignals.AcousticFeedbackForTheSecondCloseCommand(),
			FeedbackSignals.AcousticFeedbackGlobal(),
			FeedbackSignals.AcousticFeedbackLockAcousticFeedback(),
			FeedbackSignals.AcousticFeedbackMenu(),
			FeedbackSignals.AcousticFeedbackSignalHorn(),
			FeedbackSignals.AcousticFeedbackWhenUnlocking(),
			FeedbackSignals.MQB_09_SoundConfirmationOfLockAndUnlock(),
			FeedbackSignals.OpticalFeedback3rdBrakeLight(),
			FeedbackSignals.OpticalFeedbackComfortClosing(),
			FeedbackSignals.OpticalFeedbackWhenLocking(),
			AntiTheft.Alarm_ActivateAntiTheftAlarm(),
			AntiTheft.Alarm_AlarmSignal(),
			AntiTheft.Alarm_CamperMode(),
			AntiTheft.Alarm_DeactivateAntiTheftByUnlockCylinder(),
			AntiTheft.Alarm_DeactivationSensorsHMI(),
			AntiTheft.Alarm_DelayBeforeActivation(),
			AntiTheft.Alarm_DisableCabinAlarmSensor(),
			AntiTheft.Alarm_MonitoringInsideLockingLeaver(),
			AntiTheft.Alarm_PanicAlarmDelay(),
			AntiTheft.Alarm_ParkingHeaterInstalled(),
			AntiTheft.Alarm_RearWindowBreakSensor(),
			AntiTheft.Alarm_RearWindowBreakSensorForInteriorMonitoring(),
			AntiTheft.Alarm_SirenAlarms(),
			AntiTheft.Alarm_SoundOut(),
			AntiTheft.Alarm_TiltSensor(),
			AntiTheft.Alarm_UseSignalhorn(),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_13_SimpleCruiseControlActivation(),
			Roof.EnableRoofInteriorLights(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.DRL_Mode(),
			new DieselExhaustFlapAdaptation_Koidaq(),
			new ThrottleAdaptationRoutine(),
			new VagUDSMassErrorReset(),
			new FPACoding(),
			new FPAUserFriendlyCoding(),
			new A5Parametrize(),
			CarScannerMaui.Coding.DB.MQB.Assistance.EmergencyAssist(),
			new RKDSDatasetCoding(),
			new DPFServiceRegenerationWhileDriving(" #2"),
			CarScannerMaui.Coding.DB.MQB.Assistance.MQB_A5_2Q0LaneAssistTJAActivation(),
			new A5ParametrizeV2(),
			new EngineAutomaticTestsProcedure(),
			new RDKSSensorPositionLearning(1),
			new RDKSSensorPositionLearning(2),
			new RDKSSensorPositionLearning(3),
			new RDKSSensorPositionLearning(4),
			new RDKSSensorIDLearning(0),
			new RDKSSensorIDLearning(1),
			new RDKSSensorIDLearning(2),
			new RDKSSensorIDLearning(3),
			new EA288_LowTemperatureCircuitBleeding(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ResetToFactorySettings_FactorySettings(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayCharismaDriveMode(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayStartStopInfo(),
			CarScannerMaui.Coding.DB.MQB.Doors.EasyOpen_Unit09_Part(),
			new ControlSupplyVoltageTest(),
			CarScannerMaui.Coding.DB.MQB.Doors.FuelTankLockSystemType()
		};
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.AddRange(collection2);
		LoadedCollection.AddRange(MQB_LightConfigurationCoding.GetLightConfigurationMQB());
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_sound_0x3000());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_individual_sound_processing_0x0700());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_individual_sound_processing_0x7100());
		LoadedCollection.Add(new MQBAudioDataSetMIB3());
		LoadedCollection.Add(new TailGateParametrizeCustomizationCoding());
		LoadedCollection.Add(new MQBSwapActivation());
		LoadedCollection.AddRange(((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("mqb_camera_fusion.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList());
		if (!SharedSettings.Current.ShowExperimental)
		{
			LoadedCollection.RemoveAll((ICodingContainer codingContainer) => codingContainer.Group == CodingGroup.DashboardDimming);
		}
		LoadedCollection.AddRange(MQBUnitBackupCreator.BuildBackupCreators("mqb"));
		if (SharedSettings.Current.ShowExperimental)
		{
			LoadedCollection.Add(new MQBCantonDataSetMIB2());
			LoadedCollection.AddRange(DatasetDumps.Create5FDatasetDumps());
			LoadedCollection.AddRange(MIB2PowerManagement.GetMIB2PowerManagementCollection());
			LoadedCollection.AddRange(new ICodingContainer[23]
			{
				DatasetDumps.DataSet_65_0x7E0800(),
				DatasetDumps.DataSet_47(),
				new MQBMode22ParametrizeSilentDump("13", "7200"),
				new MQBMode22ParametrizeSilentDump("13", "7201"),
				new MQBMode22ParametrizeSilentDump("13", "7202"),
				new MQBMode22ParametrizeSilentDump("13", "7203"),
				new MQBMode22ParametrizeSilentDump("5F", "7201"),
				new MQBMode22ParametrizeSilentDump("5F", "7202"),
				new MQBMode22ParametrizeSilentDump("5F", "7203"),
				new MQBMode22ParametrizeSilentDump("5F", "7204"),
				new MQBMode22ParametrizeSilentDump("5F", "7205"),
				new MQBMode22ParametrizeSilentDump("5F", "7206"),
				new MQBMode22ParametrizeSilentDump("5F", "720B"),
				new MQBMode22ParametrizeSilentDump("5F", "720C"),
				new MQBMode22ParametrizeSilentDump("5F", "720D"),
				new MQBMode22ParametrizeSilentDump("5F", "7210"),
				new MQBMode22ParametrizeSilentDump("5F", "7211"),
				new MQBMode22ParametrizeSilentDump("5F", "7212"),
				new MQBMode22ParametrizeSilentDump("5F", "7213"),
				new MQBMode22ParametrizeSilentDump("5F", "7214"),
				new MQBMode22ParametrizeSilentDump("5F", "7215"),
				new MQBMode22ParametrizeSilentDump("5F", "7216"),
				CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB1SoundDataset_audio_parameter_sound_0x1000()
			});
			LoadedCollection.AddRange(SFDBuilder.BuildSFD());
		}
		if (SharedSettings.Current.SelectedBrand == "Audi")
		{
			LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.Dashboard.AudiVC1GenSportLayout());
		}
		LoadedCollection.AddRange(VagBrakeBleeding.BuildBrakeBleed_MQB());
	}

	public async Task LoadEasyCodingCollection(IProgress<string> progress)
	{
		string text = SharedSettings.Current.BrandForDTC;
		if (string.IsNullOrEmpty(text))
		{
			text = SharedSettings.Current.SelectedBrand;
		}
		CodingCollection.Clear();
		LoadedCollection.Clear();
		switch (text)
		{
		case "Seat":
		case "Audi":
		case "Skoda":
		case "Jetta":
		case "Volkswagen":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit && SharedSettings.Current.ShowExperimental)
			{
				LoadVAG_MEB();
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				switch (CurrentPlatform.Value)
				{
				case "MQB":
					LoadVAG_MQB();
					break;
				case "PQ26":
					LoadVAG_PQ26();
					break;
				case "MLB-EVO-A4B9":
					LoadVAG_MLB_A4B9();
					break;
				case "FABIANJ":
					LoadVAG_PQ26_FabiaNJ();
					break;
				case "PQ26NEWRAPID2020":
					LoadVAG_PQ26_NewRapid2020();
					break;
				case "TNFFL":
					LoadVAG_TouaregNFFL();
					break;
				case "TIGUAN1FL":
					LoadVAG_Tiguan1FL();
					break;
				case "YETI":
					LoadVAG_Yeti();
					break;
				default:
					LoadVAG_Other();
					break;
				}
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
			{
				LoadedCollection.Clear();
				LoadedCollection.AddRange(VWLongCoding.BuildLongCodingList());
			}
			break;
		case "Opel":
		case "Daewoo":
		case "Holden":
		case "Chevrolet":
		case "Vauxhall":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				LoadedCollection.Add(new GMResetServiceCANVar1());
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP && (SharedSettings.Current.ProfileUpdateAlias == "c83763c04180489992fd1fedd17eaec5" || SharedSettings.Current.ProfileUpdateAlias == "Sirius D42 (EN)" || SharedSettings.Current.ProfileUpdateAlias == "6d7cef6bb26b48bb8f31cdfeba9e289f" || SharedSettings.Current.ProfileUpdateAlias == "Sirius D42 (RU)"))
			{
				LoadedCollection.Add(new SiriusD42ResetThrottle());
			}
			break;
		case "Hyundai":
		case "Kia":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				LoadedCollection.Add(new HyundaiReset6AT());
				LoadedCollection.Add(new HyundaiReset4AT());
				LoadedCollection.Add(new ResetEngineAdaptation());
				LoadedCollection.Add(new HyundaKiaResetServiceReminder());
				LoadedCollection.Add(BrakeBleed.CeratoYD());
				LoadedCollection.Add(BrakeBleed.PicantoJA());
				LoadedCollection.Add(BrakeBleed.PicantoTA());
				LoadedCollection.Add(BrakeBleed.RioFB());
				LoadedCollection.Add(BrakeBleed.RioQBR());
				LoadedCollection.Add(new CRDIFuelPump_SorentoUMFL());
				LoadedCollection.Add(new CRDIFuelPump_SportageSL());
				LoadedCollection.Add(new SportageQLThrottleAdaptationReset());
				LoadedCollection.Add(new SportageQL_ESP_Wheel_Calibration());
				LoadedCollection.Add(new SportageQL_MDPS_Calibration());
				LoadedCollection.Add(new ElectricParkingBrakeService_SportageQL());
				LoadedCollection.Add(new ElectricParkingBrakeService_OptimaJF());
				LoadedCollection.Add(new ElectricParkingBrakeService_OptimaTF());
				LoadedCollection.Add(new ElectricParkingBrakeService_CeedJD());
				List<CustomizableCodingTemplate> engineActuators = await EngineActuatorTestsDetector.GetSupportedActuators();
				List<CustomizableCodingTemplate> collection8 = await SmartJunktionUnitTestDetector.GetSupportedActuators();
				List<ICodingContainer> list3 = ((IEnumerable<HyundaiKiaUDSCoding>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<HyundaiKiaUDSCoding>>("kiaservice.db", rootIsArray: true)).Select((Func<HyundaiKiaUDSCoding, ICodingContainer>)((HyundaiKiaUDSCoding result) => result)).ToList();
				list3.AddRange(engineActuators);
				list3.AddRange(collection8);
				LoadedCollection.AddRange(list3);
				LoadedCollection.AddRange(((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("kiadashboardvariant.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList());
				LoadedCollection.AddRange(((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("kiatpms.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList());
				List<CustomizableCodingTemplate> list4 = await KiaBCMSupportedDetector.GetSupportedIds(PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("kiabcm.db", rootIsArray: true).ToList());
				if (list4 != null)
				{
					LoadedCollection.AddRange(list4);
				}
				List<CustomizableCodingTemplate> collection9 = PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("hyundaiparkingbrake.db", rootIsArray: true).ToList();
				LoadedCollection.AddRange(collection9);
				LoadedCollection.Add(new CretaTPMSCoding());
				LoadedCollection.Add(new HyundaiDPFRegen());
				if (SharedSettings.Current.ShowExperimental)
				{
					LoadedCollection.Add(DCTAdaptation.CreateDTCAdaptation());
				}
			}
			break;
		case "Mitsubishi":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				LoadedCollection.Add(new MitsuCVTOilReset());
			}
			break;
		case "Nissan":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && SharedSettings.Current.SelectedProfileV2Name.Contains("Leaf"))
			{
				LoadedCollection.Add(new NissanLeafBattery());
				List<ICodingContainer> collection12 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("leafze0.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
				LoadedCollection.AddRange(collection12);
			}
			else if (new string[7] { "6e121b9dbd814f6bbf48df31c44bbcf5", "Nissan X-Trail T31 2.0", "fe6c577e35d3481cb0224323bbf90860", "698734883a5d461ca3e016bc3ba1fe3b", "Nissan X-Trail T31 2.5", "293952d48d9240c588356e57a0d9b94a", "Nissan X-Trail T31 CVT" }.Contains(SharedSettings.Current.ProfileUpdateAlias) && (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit || App.OBDReader.CurrentELMFormat == ELMFormat.KWP))
			{
				LoadedCollection.Add(new NissanCVTReset());
			}
			else if (new string[17]
			{
				"Qashqai J11", "d5c487cd83354b52a8245759aa2ffce4", "Qashqai J11 1.5dci K9K 636 [EN]", "896225c9ee8f48abbdb9b48bf135f2da", "Qashqai J11 1.5dci K9K 636 [RU]", "c3f57cd35c1e4fd9aa3cc7b57cf254a9", "Rogue T32 2014-2020", "513ecb4ac8eb4df5addf1acf6887f8f8", "X-Trail T32", "d4d7c86928de468c9259bcff2c2d95fe",
				"X-Trail T32 (NT32) 2.0 MR20DD [EN]", "X-Trail T32 (NT32) 2.0 MR20DD [RU]", "aa016831f2ce473483f6c02463038a47", "X-Trail T32, Qashqai 1.6 dCi R9M [EN]", "02316b1b16344ee7922a4f9e7140aa24", "X-Trail T32, Qashqai 1.6 dCi R9M [RU]", "03fa97678ac0457fa6bdd8780903875f"
			}.Contains(SharedSettings.Current.ProfileUpdateAlias) && App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				LoadedCollection.Clear();
				LoadedCollection.AddRange(PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("t32.db", rootIsArray: true));
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && SharedSettings.Current.ShowExperimental)
			{
				LoadedCollection.Add(new NissanCVTReset());
			}
			break;
		case "Dacia":
		case "Renault":
		{
			if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit && App.OBDReader.CurrentELMFormat != ELMFormat.CAN29bit && App.OBDReader.CurrentELMFormat != ELMFormat.KWP)
			{
				break;
			}
			string[] array = await new RenaultUnitsDetector().GetFileNames(progress);
			foreach (string text3 in array)
			{
				switch (text3)
				{
				case "RenaultFapVer1":
					LoadedCollection.Add(new RenaultFapVer1());
					continue;
				case "RenaultFapVer2":
					LoadedCollection.Add(new RenaultFapVer2());
					continue;
				case "RenaultFapVer3":
					LoadedCollection.Add(new RenaultFapVer3());
					continue;
				}
				try
				{
					List<ICodingContainer> collection10 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("Renault." + text3, rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
					LoadedCollection.AddRange(collection10);
				}
				catch (Exception)
				{
				}
				if (text3 == "ABSESC_X_ALL_10C0.db")
				{
					LoadedCollection.Add(new VestaRenaultDriveWheelPositionSensor("10C0"));
				}
				if (text3 == "ABSESC_X_ALL_1003.db")
				{
					LoadedCollection.Add(new VestaRenaultDriveWheelPositionSensor("1003"));
				}
				if (text3 == "CMFB_CEPS_JTEKT_V3.2_20181030T122041.db")
				{
					LoadedCollection.Add(new EPSBackup());
					LoadedCollection.Add(new ESPConfigAutoRestore());
				}
			}
			if (LoadedCollection.Count <= 0)
			{
				break;
			}
			LoadedCollection.Add(new DaciaServiceReset());
			try
			{
				if (!(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName.ToUpper() == "RU"))
				{
					break;
				}
				bool hasAmtResponse2 = false;
				OBDRequest oBDRequest2 = new OBDRequest("222E0C", "7E1", "", "", Repeat: false);
				oBDRequest2.ResponseDecoded += (OBDRequest clutchreq2, byte[] data, bool decodeResult, string responseHeader) =>
				{
					if (data != null && data.Length == 2)
					{
						hasAmtResponse2 = true;
					}
				};
				App.OBDReader.ReplaceQueue(oBDRequest2);
				await App.OBDReader.WaitForCommandQueue();
				if (hasAmtResponse2)
				{
					LoadedCollection.AddRange(VestaAMTProcedure.VestaAMTProcedures());
				}
			}
			catch (Exception)
			{
			}
			break;
		}
		case "Лада":
		case "Lada":
		case "VAZ":
		case "ВАЗ":
		{
			if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
			{
				break;
			}
			string[] array = await new RenaultUnitsDetector().GetFileNames(progress);
			foreach (string text2 in array)
			{
				try
				{
					List<ICodingContainer> collection3 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("Renault." + text2, rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
					LoadedCollection.AddRange(collection3);
				}
				catch (Exception)
				{
				}
				if (text2 == "ABSESC_X_ALL_10C0.db")
				{
					LoadedCollection.Add(new VestaRenaultDriveWheelPositionSensor("10C0"));
				}
				if (text2 == "ABSESC_X_ALL_1003.db")
				{
					LoadedCollection.Add(new VestaRenaultDriveWheelPositionSensor("1003"));
				}
			}
			if (LoadedCollection.Count == 0)
			{
				bool hasAmtResponse = false;
				OBDRequest oBDRequest = new OBDRequest("222E0C", "7E1", "", "", Repeat: false);
				oBDRequest.ResponseDecoded += (OBDRequest clutchreq2, byte[] data, bool decodeResult, string responseHeader) =>
				{
					if (data != null && data.Length == 2)
					{
						hasAmtResponse = true;
					}
				};
				App.OBDReader.ReplaceQueue(oBDRequest);
				await App.OBDReader.WaitForCommandQueue();
				if (hasAmtResponse)
				{
					LoadedCollection.AddRange(VestaAMTProcedure.VestaAMTProcedures());
				}
			}
			else
			{
				LoadedCollection.AddRange(VestaAMTProcedure.VestaAMTProcedures());
			}
			if (LoadedCollection.Count > 0)
			{
				List<ICodingContainer> collection4 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("vestam86.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
				LoadedCollection.AddRange(collection4);
			}
			if (SharedSettings.Current.ProfileUpdateAlias == "bdae95afb9d44d1b825011e7144af5ba" || SharedSettings.Current.ProfileUpdateAlias == "66ed536069554560ae1b6a27c27b31c4")
			{
				LoadedCollection.Add(VestaRenaultCVTReset.VestaRenaultCVTSetDateOfServiceProcedure());
				LoadedCollection.Add(VestaRenaultCVTReset.VestaRenaultCVTResetProcedure());
				LoadedCollection.Add(VestaRenaultCVTReset.VestaRenaultCVTResetECU());
			}
			if (SharedSettings.Current.ProfileUpdateAlias == "780429f87d044ba2ab5d00064a72367d" || SharedSettings.Current.ProfileUpdateAlias == "587c1d092acc4576a737d2f50287baa0")
			{
				LoadedCollection.Clear();
				List<ICodingContainer> collection5 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("vestang.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
				LoadedCollection.AddRange(collection5);
				List<ICodingContainer> collection6 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("Renault.PP_vesta_ng.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
				LoadedCollection.AddRange(collection6);
			}
			break;
		}
		case "Lexus":
		case "Toyota":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				try
				{
					List<CustomizableCodingTemplate> list = PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("tlcprado150.db", rootIsArray: true);
					list.Add(new ToyotaTPMS2ACoding());
					list.Add(new ToyotaTPMS2ACoding5Wheels());
					List<CustomizableCodingTemplate> collection2 = await new ToyotaUnitsDetector().CheckAvailableCodings(list, progress);
					LoadedCollection.AddRange(collection2);
				}
				catch (Exception)
				{
					LoadedCollection.Clear();
				}
			}
			break;
		case "Volvo":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				List<ICodingContainer> collection11 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("volvo.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
				LoadedCollection.AddRange(collection11);
				LoadedCollection.Add(new VolvoP3SetTimeDashboard());
			}
			break;
		case "Tank":
		case "Haval":
		case "Hover":
		case "Great Wall":
		case "WEY":
		case "Ora":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && (SharedSettings.Current.ProfileUpdateAlias == "17e35e3c0b974724b2a7d6533c755aac" || SharedSettings.Current.ProfileUpdateAlias == "6dcaa7bc7c5948ddb5aab6530fbd6575" || SharedSettings.Current.ProfileUpdateAlias == "6cc38fcd23fc4017a78f18ba2b45b352"))
			{
				List<ICodingContainer> collection7 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("havalh5.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
				LoadedCollection.AddRange(collection7);
				if (SharedSettings.Current.ProfileUpdateAlias == "6cc38fcd23fc4017a78f18ba2b45b352")
				{
					LoadedCollection.Add(new DelphiInjectorCoding(1, "22FDE1", "2EFDE1"));
					LoadedCollection.Add(new DelphiInjectorCoding(2, "22FDE2", "2EFDE2"));
					LoadedCollection.Add(new DelphiInjectorCoding(3, "22FDE3", "2EFDE3"));
					LoadedCollection.Add(new DelphiInjectorCoding(4, "22FDE4", "2EFDE4"));
				}
			}
			else
			{
				if (!SharedSettings.Current.ShowExperimental)
				{
					break;
				}
				List<ICodingContainer> list2 = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("haval_hut.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
				if (SharedSettings.Current.ATSTIdx > 0)
				{
					foreach (ICodingContainer item in list2)
					{
						if (item is CustomizableCodingTemplate customizableCodingTemplate)
						{
							customizableCodingTemplate.ATST = SharedSettings.Current.GetATST();
						}
					}
				}
				LoadedCollection.AddRange(list2);
			}
			break;
		case "Honda":
		case "Acura":
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit)
			{
				List<ICodingContainer> collection = ((IEnumerable<CustomizableCodingTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<CustomizableCodingTemplate>>("hondareset.db", rootIsArray: true)).Select((Func<CustomizableCodingTemplate, ICodingContainer>)((CustomizableCodingTemplate result) => result)).ToList();
				LoadedCollection.AddRange(collection);
			}
			break;
		case "Subaru":
			LoadedCollection.Add(new SubaruResetSaS());
			break;
		}
		if (SharedSettings.Current.ShowExperimental)
		{
			CustomCodingsListViewModel customCodingsListViewModel = new CustomCodingsListViewModel();
			customCodingsListViewModel.Load();
			LoadedCollection.AddRange(customCodingsListViewModel);
		}
		CreateGroupCollections(LoadedCollection);
	}

	private void LoadVAG_MEB()
	{
		List<ICodingContainer> list = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("vagmeb.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		foreach (ICodingContainer item in list)
		{
			(item as MQBAdaptationTemplate).Protocol = "6";
		}
		LoadedCollection.Clear();
		LoadedCollection.AddRange(list);
		if (SharedSettings.Current.ShowExperimental)
		{
			LoadedCollection.AddRange(SFDBuilder.BuildSFD());
		}
	}

	private void LoadVAG_Yeti()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("yeti.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.Add(Service.ResetOilService());
		LoadedCollection.Add(Service.ResetInspectionService());
		LoadedCollection.Add(new EngineAutomaticTestsProcedure());
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
	}

	private void LoadVAG_Tiguan1FL()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("tiguan1fl.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.Add(Service.ResetOilService());
		LoadedCollection.Add(Service.ResetInspectionService());
		LoadedCollection.Add(new Haldex5FuelPumpTest());
		LoadedCollection.Add(new EngineAutomaticTestsProcedure());
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
	}

	private void LoadVAG_TouaregNFFL()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("tnffl.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.Add(Service.ResetOilService());
		LoadedCollection.Add(Service.ResetInspectionService());
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
		LoadedCollection.Add(TouaregNF.TouaregNF_BrakeDiskDrying());
	}

	private void LoadVAG_Other()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("pq35adaptations.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
		LoadedCollection.Add(Service.ResetOilService());
		LoadedCollection.Add(Service.ResetInspectionService());
		LoadedCollection.Add(new FuelPumpTest());
		LoadedCollection.Add(new ParkingBrakeRoutine_AudiQ3_5N0614109());
		LoadedCollection.Add(new MLB_DPF_ServiceReset());
		if (SharedSettings.Current.ShowExperimental)
		{
			LoadedCollection.AddRange(VWLongCoding.BuildLongCodingList());
		}
	}

	private void LoadVAG_PQ26()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("pq26adaptations.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		ICodingContainer[] collection2 = new ICodingContainer[118]
		{
			new FuelPumpTest(),
			CarScannerMaui.Coding.DB.PQ26.TPMS.TPMS_ActivationStep1(),
			CarScannerMaui.Coding.DB.PQ26.TPMS.TPMS_ActivationStep2(),
			new TPMSResetRoutine(),
			CarScannerMaui.Coding.DB.PQ26.Climate.PQ26_08_RememberLastRecyrculationPositionClimate(),
			CarScannerMaui.Coding.DB.PQ26.Climate.PQ26_08_RememberLastRecyrculationPositionAC(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_PointerTest(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_Time24HoursFormat(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_LapTimerDisplay(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_RemoveKeyWarning(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_ShowECOHints(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_17_FreeSpaceInFuelTankDisplay(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_WarnAboutRearFogLightsSpeedLimit(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_17_OilTemperatureDisplay(),
			Engine.MQB_01_AcceleratorPedalSensivity(),
			ExteriorLight.PQ26_DisableLicensePlateLightWhenTailgateIsOpened(),
			ExteriorLight.PQ26_Corner(),
			ExteriorLight.CornerRegulation(),
			ExteriorLight.PQ26_RearSideLightsAsDRL(),
			ExteriorLight.PQ26_StroboscopeEffectFogLightHighBeam(),
			ExteriorLight.PQ26_StroboscopeEffectLowBeamHighBeam(),
			ExteriorLight.PQ26_StroboscopeEffectLEDDRLHighBeam(),
			ExteriorLight.CornerUpperSpeedThreshold(),
			ExteriorLight.PQ26_LEDDRL_WithLowBeam(),
			ExteriorLight.PQ26_DimmingDRLWhenTurnLightsOn(),
			ExteriorLight.PQ26_FrontSideLightDimmingWithTurnLights(),
			ExteriorLight.PQ26_USStandlichts(),
			ExteriorLight.PQ26_USStandlichtsOnlyWhenLightInSideLightsPosition(),
			ExteriorLight.PQ26_TurnOnStopSignalWhenDoorOpened(),
			ExteriorLight.PQ26_TurnOnSideTurnlightsWhenTailgateOpened(),
			ExteriorLight.TurnOffDRLWhenParkingBrakeOn(),
			ExteriorLight.TurnOffDRLWhenLightSwitchOff(),
			ExteriorLight.DRLSteupInMMI(),
			ExteriorLight.LimitMaxFrontLights(),
			ExteriorLight.ComingHomeWithLightSensor(),
			ExteriorLight.ComingHomeWithoutLightSensor(),
			ExteriorLight.PQ26_09_LightSensorSensivity(),
			ExteriorLight.TurnLightsPoliteBlinks(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnOnFogLightsWhenReversing(),
			ExteriorLight.PQ26_ComingHomeLeavingHomeReverseLight(),
			ExteriorLight.ComingHomeLamps(),
			ExteriorLight.EmergencyBrakingLightsWithTurnSignals(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.LicensePlate_LampsType(),
			InteriorLights.SmoothButtonsLight(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_AMRadio(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_AUXInEnable(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_OffroadModeDisplayInMMI(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_OffroadModeDisplayInMMI_Var2(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.MQB_5F_BetterSoundBolero(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_DrivingSchool(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ConfirmInstallationChanges(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_TripComputerAvailableWithIgnitionOff(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_DisplayComfortUsage(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.MQB_5F_RearSpeakersActivation_6_speakers(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.MQB_5F_RearSpeakersActivation_8_speakers(),
			new VIM_MIB2(),
			new VIM_MIB3v2(),
			new MIM_MIB2(),
			new MIM_MIB3v2(),
			new MQBMultimediaRestart(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_AutomaticLockUnlockDoorsForLowTrims(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_AutomaticLockkDoorsAt15kmhUnlockKeyRemoved(),
			CarScannerMaui.Coding.DB.PQ26.Other.EnableKeyFobWhileEngineRunning(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_ElectricWindowsWithoutIgnition(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_CloseDriverWindowAfterClosingCarMY19(),
			CarScannerMaui.Coding.DB.PQ26.Other.MQB_DriverElectricWindowTimeAfterIgnitionTurnedOff(),
			CarScannerMaui.Coding.DB.PQ26.SoundsAndAlarm.PQ26_SignalWhenIgnitionOff(),
			CarScannerMaui.Coding.DB.PQ26.SoundsAndAlarm.ActivateAntiTheftAlarm(),
			Washers.ParkWipersAfterIgnitionTurnedOff(),
			Washers.WipersServicePositionMenu(),
			Washers.TearDropWindshield(),
			Washers.TearDropRearGlass(),
			Washers.MQB_09_ComfortRearWiper(),
			Washers.MQB_09_AutoRearWiper(),
			Washers.MQB_HeadlightWasherInterval(),
			Washers.MQB_DelayBeforeHeadlightWasher(),
			Washers.MQB_HeadlightWasherDutyDuration(),
			Washers.PQ26_WipersDefrostPosition(),
			Washers.PQ26_StopWiperWhenHoodOpened(),
			Washers.PQ26_ParkWiperWhenHoodOpened(),
			Washer.LowWasherLevelSensorInstalled(),
			new DSGAdaptationRoutine(),
			new MQBAisinProcedures(),
			CarScannerMaui.Coding.DB.PQ26.Doors.PQ26_ElectricWindowsComfort(),
			CarScannerMaui.Coding.DB.PQ26.Doors.Lock_AutolockAtSpeed(),
			CarScannerMaui.Coding.DB.PQ26.Doors.Lock_AutolockRear(),
			CarScannerMaui.Coding.DB.PQ26.Doors.Lock_AutoUnlock(),
			CarScannerMaui.Coding.DB.PQ26.Doors.Lock_AutoUnlockWhenSelectorInParking_NAR(),
			CarScannerMaui.Coding.DB.PQ26.Doors.Lock_LockMenu(),
			CarScannerMaui.Coding.DB.PQ26.Doors.Lock_UnlockDoorsVariantsNewBCM(),
			CarScannerMaui.Coding.DB.PQ26.Doors.Lock_UnlockDoorsVariantsOldBCM(),
			Service.ResetOilService(),
			Service.ResetInspectionService(),
			FeedbackSignals.AcousticFeedbackDurationOfAcousticFeedbackFromSimpleHorn(),
			FeedbackSignals.AcousticFeedbackForTheSecondCloseCommand(),
			FeedbackSignals.AcousticFeedbackGlobal(),
			FeedbackSignals.AcousticFeedbackLockAcousticFeedback(),
			FeedbackSignals.AcousticFeedbackMenu(),
			FeedbackSignals.AcousticFeedbackSignalHorn(),
			FeedbackSignals.AcousticFeedbackWhenUnlocking(),
			FeedbackSignals.MQB_09_SoundConfirmationOfLockAndUnlock(),
			FeedbackSignals.OpticalFeedback3rdBrakeLight(),
			FeedbackSignals.OpticalFeedbackComfortClosing(),
			FeedbackSignals.OpticalFeedbackWhenLocking(),
			new ThrottleAdaptationRoutine(),
			new VagUDSMassErrorReset(),
			new EngineAutomaticTestsProcedure(),
			new RDKSSensorPositionLearning(1),
			new RDKSSensorPositionLearning(2),
			new RDKSSensorPositionLearning(3),
			new RDKSSensorPositionLearning(4),
			new RDKSSensorIDLearning(0),
			new RDKSSensorIDLearning(1),
			new RDKSSensorIDLearning(2),
			new RDKSSensorIDLearning(3),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ResetToFactorySettings_FactorySettings(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayCharismaDriveMode(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayStartStopInfo()
		};
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.AddRange(collection2);
		LoadedCollection.AddRange(MQB_LightConfigurationCoding.GetLightConfigurationPQ26());
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
		LoadedCollection.AddRange(MQBUnitBackupCreator.BuildBackupCreators("pq26"));
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_sound_0x3000());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_individual_sound_processing_0x0700());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_individual_sound_processing_0x7100());
		LoadedCollection.Add(new MQBSwapActivation());
		if (SharedSettings.Current.ShowExperimental)
		{
			LoadedCollection.AddRange(DatasetDumps.Create5FDatasetDumps());
		}
	}

	private void LoadVAG_PQ26_FabiaNJ()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("fabianj.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		ICodingContainer[] collection2 = new ICodingContainer[99]
		{
			new FuelPumpTest(),
			new TPMSResetRoutine(),
			CarScannerMaui.Coding.DB.PQ26.Climate.PQ26_08_RememberLastRecyrculationPositionClimate(),
			CarScannerMaui.Coding.DB.PQ26.Climate.PQ26_08_RememberLastRecyrculationPositionAC(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_PointerTest(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_Time24HoursFormat(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_LapTimerDisplay(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_RemoveKeyWarning(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_ShowECOHints(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_17_FreeSpaceInFuelTankDisplay(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_WarnAboutRearFogLightsSpeedLimit(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_17_OilTemperatureDisplay(),
			Engine.MQB_01_AcceleratorPedalSensivity(),
			ExteriorLight.PQ26_DisableLicensePlateLightWhenTailgateIsOpened(),
			ExteriorLight.PQ26_Corner(),
			ExteriorLight.CornerRegulation(),
			ExteriorLight.PQ26_RearSideLightsAsDRL(),
			ExteriorLight.PQ26_StroboscopeEffectFogLightHighBeam(),
			ExteriorLight.PQ26_StroboscopeEffectLowBeamHighBeam(),
			ExteriorLight.PQ26_StroboscopeEffectLEDDRLHighBeam(),
			ExteriorLight.CornerUpperSpeedThreshold(),
			ExteriorLight.PQ26_LEDDRL_WithLowBeam(),
			ExteriorLight.PQ26_DimmingDRLWhenTurnLightsOn(),
			ExteriorLight.PQ26_FrontSideLightDimmingWithTurnLights(),
			ExteriorLight.PQ26_TurnOnStopSignalWhenDoorOpened(),
			ExteriorLight.PQ26_TurnOnSideTurnlightsWhenTailgateOpened(),
			ExteriorLight.TurnOffDRLWhenParkingBrakeOn(),
			ExteriorLight.TurnOffDRLWhenLightSwitchOff(),
			ExteriorLight.DRLSteupInMMI(),
			ExteriorLight.LimitMaxFrontLights(),
			ExteriorLight.ComingHomeWithLightSensor(),
			ExteriorLight.ComingHomeWithoutLightSensor(),
			ExteriorLight.PQ26_09_LightSensorSensivity(),
			ExteriorLight.TurnLightsPoliteBlinks(),
			ExteriorLight.ComingHomeLamps(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnOnFogLightsWhenReversing(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.LicensePlate_LampsType(),
			ExteriorLight.EmergencyBrakingLightsWithTurnSignals(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_AMRadio(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_AUXInEnable(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_OffroadModeDisplayInMMI(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_OffroadModeDisplayInMMI_Var2(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.MQB_5F_BetterSoundBolero(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_DrivingSchool(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ConfirmInstallationChanges(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_TripComputerAvailableWithIgnitionOff(),
			CarScannerMaui.Coding.DB.PQ26.Multimedia.PQ26_5F_DisplayComfortUsage(),
			new MQBMultimediaRestart(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_AutomaticLockUnlockDoorsForLowTrims(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_AutomaticLockkDoorsAt15kmhUnlockKeyRemoved(),
			CarScannerMaui.Coding.DB.PQ26.Other.EnableKeyFobWhileEngineRunning(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_ElectricWindowsWithoutIgnition(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_CloseDriverWindowAfterClosingCarMY19(),
			CarScannerMaui.Coding.DB.PQ26.Other.MQB_DriverElectricWindowTimeAfterIgnitionTurnedOff(),
			CarScannerMaui.Coding.DB.PQ26.SoundsAndAlarm.PQ26_SignalWhenIgnitionOff(),
			Washers.WipersServicePositionMenu(),
			Washers.ParkWipersAfterIgnitionTurnedOff(),
			Washers.TearDropWindshield(),
			Washers.TearDropRearGlass(),
			Washers.MQB_09_ComfortRearWiper(),
			Washers.MQB_09_AutoRearWiper(),
			Washers.MQB_HeadlightWasherInterval(),
			Washers.MQB_DelayBeforeHeadlightWasher(),
			Washers.MQB_HeadlightWasherDutyDuration(),
			Washers.PQ26_WipersDefrostPosition(),
			Washers.PQ26_StopWiperWhenHoodOpened(),
			Washers.PQ26_ParkWiperWhenHoodOpened(),
			Washer.LowWasherLevelSensorInstalled(),
			new DSGAdaptationRoutine(),
			CarScannerMaui.Coding.DB.PQ26.Doors.PQ26_ElectricWindowsComfort(),
			new DPFServiceRegeneration(),
			new DPFServiceRegenerationWhileDriving(),
			Service.ResetOilService(),
			Service.ResetInspectionService(),
			new VIM_MIB2(),
			new VIM_MIB3v2(),
			new MIM_MIB2(),
			new MIM_MIB3v2(),
			FeedbackSignals.AcousticFeedbackDurationOfAcousticFeedbackFromSimpleHorn(),
			FeedbackSignals.AcousticFeedbackForTheSecondCloseCommand(),
			FeedbackSignals.AcousticFeedbackGlobal(),
			FeedbackSignals.AcousticFeedbackLockAcousticFeedback(),
			FeedbackSignals.AcousticFeedbackMenu(),
			FeedbackSignals.AcousticFeedbackSignalHorn(),
			FeedbackSignals.AcousticFeedbackWhenUnlocking(),
			FeedbackSignals.MQB_09_SoundConfirmationOfLockAndUnlock(),
			FeedbackSignals.OpticalFeedback3rdBrakeLight(),
			FeedbackSignals.OpticalFeedbackComfortClosing(),
			FeedbackSignals.OpticalFeedbackWhenLocking(),
			new ThrottleAdaptationRoutine(),
			new VagUDSMassErrorReset(),
			new EngineAutomaticTestsProcedure(),
			new RDKSSensorPositionLearning(1),
			new RDKSSensorPositionLearning(2),
			new RDKSSensorPositionLearning(3),
			new RDKSSensorPositionLearning(4),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ResetToFactorySettings_FactorySettings(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayCharismaDriveMode(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayStartStopInfo()
		};
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.AddRange(collection2);
		LoadedCollection.AddRange(MQB_LightConfigurationCoding.GetLightConfigurationPQ26());
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
		LoadedCollection.AddRange(MQBUnitBackupCreator.BuildBackupCreators("pq26"));
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_sound_0x3000());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_individual_sound_processing_0x0700());
		LoadedCollection.Add(CarScannerMaui.Coding.DB.MQB.MultimediaSoundQuality.MIB2SoundDataset_audio_parameter_individual_sound_processing_0x7100());
		LoadedCollection.Add(new MQBSwapActivation());
		if (SharedSettings.Current.ShowExperimental)
		{
			LoadedCollection.AddRange(DatasetDumps.Create5FDatasetDumps());
		}
	}

	private void LoadVAG_PQ26_NewRapid2020()
	{
		List<ICodingContainer> collection = ((IEnumerable<MQBAdaptationTemplate>)PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<MQBAdaptationTemplate>>("pq26newrapid2020.db", rootIsArray: true)).Select((Func<MQBAdaptationTemplate, ICodingContainer>)((MQBAdaptationTemplate result) => result)).ToList();
		ICodingContainer[] collection2 = new ICodingContainer[107]
		{
			new FuelPumpTest(),
			new TPMSResetRoutine(),
			CarScannerMaui.Coding.DB.PQ26.Climate.PQ26_08_RememberLastRecyrculationPositionClimate(),
			CarScannerMaui.Coding.DB.PQ26.Climate.PQ26_08_RememberLastRecyrculationPositionAC(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_PointerTest(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_Time24HoursFormat(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_17_LapTimerDisplay(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_RemoveKeyWarning(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.PQ26_ShowECOHints(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_17_FreeSpaceInFuelTankDisplay(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_WarnAboutRearFogLightsSpeedLimit(),
			CarScannerMaui.Coding.DB.PQ26.Dashboard.MQB_17_OilTemperatureDisplay(),
			ExteriorLight.PQ26_DisableLicensePlateLightWhenTailgateIsOpened(),
			ExteriorLight.PQ26_Corner(),
			ExteriorLight.CornerRegulation(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.ExteriorLights.PQ26_RearSideLightsAsDRL_Rapid2020(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.ExteriorLights.PQ26_RearSideLightsAsDRL_VWPolo2020(),
			ExteriorLight.PQ26_StroboscopeEffectFogLightHighBeam(),
			ExteriorLight.PQ26_StroboscopeEffectLowBeamHighBeam(),
			ExteriorLight.PQ26_StroboscopeEffectLEDDRLHighBeam(),
			ExteriorLight.CornerUpperSpeedThreshold(),
			ExteriorLight.PQ26_LEDDRL_WithLowBeam(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.ExteriorLights.PQ26_DimmingDRLWhenTurnLightsOn(),
			ExteriorLight.PQ26_FrontSideLightDimmingWithTurnLights(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.ExteriorLights.PQ26_TurnOnStopSignalWhenDoorOpened(),
			ExteriorLight.PQ26_TurnOnSideTurnlightsWhenTailgateOpened(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnOffDRLWhenParkingBrakeOn(),
			ExteriorLight.TurnOffDRLWhenLightSwitchOff(),
			ExteriorLight.DRLSteupInMMI(),
			ExteriorLight.LimitMaxFrontLights(),
			ExteriorLight.ComingHomeWithLightSensor(),
			ExteriorLight.ComingHomeWithoutLightSensor(),
			ExteriorLight.PQ26_09_LightSensorSensivity(),
			ExteriorLight.TurnLightsPoliteBlinks(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.TurnOnFogLightsWhenReversing(),
			CarScannerMaui.Coding.DB.MQB.ExteriorLights.LicensePlate_LampsType(),
			ExteriorLight.ComingHomeLamps(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.ExteriorLights.PQ26_DimmRearSideLightsWithTurnLight(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.ExteriorLights.PQ26_BlinkRearSideLightsWithTurnLight(),
			ExteriorLight.EmergencyBrakingLightsWithTurnSignals(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Multimedia.MQB_5F_AMRadio(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Multimedia.PQ26_5F_AUXInEnable(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Multimedia.PQ26_5F_OffroadModeDisplayInMMI(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Multimedia.PQ262020_5F_DrivingSchool(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Multimedia.MQB_5F_TripComputerAvailableWithIgnitionOff(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Multimedia.PQ26_5F_DisplayComfortUsage(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Multimedia.PQ262020_5F_EcoDriving(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ConfirmInstallationChanges(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MIB3_WirelessAppleCarPlay(),
			CarScannerMaui.Coding.DB.MLB_A4B9.Multimedia.UserSelectionScreen_MMI_MIB3(),
			CarScannerMaui.Coding.DB.MLB_A4B9.Multimedia.PrivacyWarningScreen_MMI_MIB3(),
			new MQBMultimediaRestart(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_AutomaticLockUnlockDoorsForLowTrims(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_AutomaticLockkDoorsAt15kmhUnlockKeyRemoved(),
			CarScannerMaui.Coding.DB.PQ26.Other.EnableKeyFobWhileEngineRunning(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_ElectricWindowsWithoutIgnition(),
			CarScannerMaui.Coding.DB.PQ26.Other.PQ26_CloseDriverWindowAfterClosingCarMY19(),
			CarScannerMaui.Coding.DB.PQ26.Other.MQB_DriverElectricWindowTimeAfterIgnitionTurnedOff(),
			CarScannerMaui.Coding.DB.PQ26.SoundsAndAlarm.PQ26_SignalWhenIgnitionOff(),
			CarScannerMaui.Coding.DB.PQ26.SoundsAndAlarm.ActivateAntiTheftAlarm(),
			Washers.WipersServicePositionMenu(),
			Washers.ParkWipersAfterIgnitionTurnedOff(),
			Washers.TearDropWindshield(),
			Washers.TearDropRearGlass(),
			Washers.MQB_09_ComfortRearWiper(),
			Washers.MQB_09_AutoRearWiper(),
			Washers.MQB_HeadlightWasherInterval(),
			Washers.MQB_DelayBeforeHeadlightWasher(),
			Washers.MQB_HeadlightWasherDutyDuration(),
			Washers.PQ26_WipersDefrostPosition(),
			Washers.PQ26_StopWiperWhenHoodOpened(),
			Washers.PQ26_ParkWiperWhenHoodOpened(),
			Washer.LowWasherLevelSensorInstalled(),
			new DSGAdaptationRoutine(),
			CarScannerMaui.Coding.DB.PQ26.Doors.PQ26_ElectricWindowsComfort(),
			Service.ResetOilService(),
			Service.ResetInspectionService(),
			FeedbackSignals.AcousticFeedbackDurationOfAcousticFeedbackFromSimpleHorn(),
			FeedbackSignals.AcousticFeedbackForTheSecondCloseCommand(),
			FeedbackSignals.AcousticFeedbackGlobal(),
			FeedbackSignals.AcousticFeedbackLockAcousticFeedback(),
			FeedbackSignals.AcousticFeedbackMenu(),
			FeedbackSignals.AcousticFeedbackSignalHorn(),
			FeedbackSignals.AcousticFeedbackWhenUnlocking(),
			FeedbackSignals.MQB_09_SoundConfirmationOfLockAndUnlock(),
			FeedbackSignals.OpticalFeedback3rdBrakeLight(),
			FeedbackSignals.OpticalFeedbackComfortClosing(),
			FeedbackSignals.OpticalFeedbackWhenLocking(),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Brakes.PQ26_2020_HillHoldControlActivation(),
			new ThrottleAdaptationRoutine(),
			new VagUDSMassErrorReset(),
			new MIM_MIB3PQ26WriteOnly(),
			InteriorLights.SmoothButtonsLight(),
			new EngineAutomaticTestsProcedure(),
			new RDKSSensorPositionLearning(1),
			new RDKSSensorPositionLearning(2),
			new RDKSSensorPositionLearning(3),
			new RDKSSensorPositionLearning(4),
			new RDKSSensorIDLearning(0),
			new RDKSSensorIDLearning(1),
			new RDKSSensorIDLearning(2),
			new RDKSSensorIDLearning(3),
			CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Dashboard.DigitalDashboardConfigurationInMMI(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.ResetToFactorySettings_FactorySettings(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayCharismaDriveMode(),
			CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_DisplayStartStopInfo(),
			CarScannerMaui.Coding.DB.MQB.Doors.FuelTankLockSystemType()
		};
		LoadedCollection.Clear();
		LoadedCollection.AddRange(collection);
		LoadedCollection.AddRange(collection2);
		LoadedCollection.AddRange(MQB_LightConfigurationCoding.GetLightConfigurationPQ26());
		LoadedCollection.AddRange(LoadMQBLongCodingCollection());
		LoadedCollection.AddRange(MQBUnitBackupCreator.BuildBackupCreators("pq262020"));
		LoadedCollection.Add(new MQBSwapActivation());
		if (SharedSettings.Current.ShowExperimental)
		{
			LoadedCollection.Add(new DPFServiceRegeneration());
			LoadedCollection.Add(CarScannerMaui.Coding.DB.PQ26_NewRapid2020.Assistance.PQ26_SpeedLimiter());
			LoadedCollection.Add(CarScannerMaui.Coding.DB.PQ26_NewRapid2020.MultimediaSoundQuality.PQ26AudioDatasets());
			LoadedCollection.Add(CarScannerMaui.Coding.DB.PQ26_NewRapid2020.MultimediaSoundQuality.Rapid2020SoundAnn7202());
		}
		LoadedCollection.AddRange(VagBrakeBleeding.BuildBrakeBleed_PQ262020());
	}

	public void SetGroup(CodingGroup group)
	{
		CodingGroupCollection codingGroupCollection = Groups.FirstOrDefault((CodingGroupCollection codingGroupCollection2) => codingGroupCollection2.Group == group);
		if (codingGroupCollection != null)
		{
			CodingCollection.Clear();
			CodingCollection.AddRange(codingGroupCollection);
			Filter = "";
			SetFilteredCollection(CodingCollection);
		}
	}

	public void CreateGroupCollections(IEnumerable<ICodingContainer> codings)
	{
		List<CodingGroupCollection> tempList = new List<CodingGroupCollection>();
		foreach (ICodingContainer coding in codings)
		{
			CodingGroupCollection codingGroupCollection = tempList.FirstOrDefault((CodingGroupCollection codingGroupCollection3) => codingGroupCollection3.Group == coding.Group);
			if (codingGroupCollection == null)
			{
				codingGroupCollection = new CodingGroupCollection();
				codingGroupCollection.Group = coding.Group;
				tempList.Add(codingGroupCollection);
			}
			codingGroupCollection.Add(coding);
		}
		for (int num = 0; num < tempList.Count; num++)
		{
			if (tempList[num].Group != CodingGroup.ManualLightConfiguration || tempList[num].Group != CodingGroup.SFD)
			{
				CodingGroupCollection codingGroupCollection2 = new CodingGroupCollection();
				codingGroupCollection2.Group = tempList[num].Group;
				ICodingContainer[] array = tempList[num].OrderBy((ICodingContainer codingContainer) => codingContainer.Name).ToArray();
				if (SharedSettings.Current.SelectedBrand == "Hyundai" || SharedSettings.Current.SelectedBrand == "Kia")
				{
					array = tempList[num].ToArray();
				}
				ICodingContainer[] array2 = array;
				foreach (ICodingContainer item in array2)
				{
					codingGroupCollection2.Add(item);
				}
				tempList[num] = codingGroupCollection2;
			}
		}
		tempList = (from codingGroupCollection3 in tempList
			orderby codingGroupCollection3.Group == CodingGroup.BackupCreator descending, codingGroupCollection3.Group == CodingGroup.Other, codingGroupCollection3.Name
			select codingGroupCollection3).ToList();
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			try
			{
				Groups.Clear();
				foreach (CodingGroupCollection item2 in tempList)
				{
					Groups.Add(item2);
				}
			}
			catch (Exception)
			{
			}
		});
	}

	public IEnumerable<ICodingContainer> LoadMQBLongCodingCollection()
	{
		MQBLongCoding[] array = new MQBLongCoding[60]
		{
			new MQBLongCoding
			{
				Name = "01. Engine",
				RequestHeader = "7E0",
				ResponseHeader = "7E8",
				Password = "27971"
			},
			new MQBLongCoding
			{
				Name = "02. Transmission",
				RequestHeader = "7E1",
				ResponseHeader = "7E9",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "03. Braking system",
				RequestHeader = "713",
				ResponseHeader = "77D",
				Password = "11966",
				PasswordHint = "20103, 40168, 11966, 25004"
			},
			new MQBLongCoding
			{
				Name = "04. Power steering",
				RequestHeader = "712",
				ResponseHeader = "77C",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "05. Authorization system for access and starting the engine",
				RequestHeader = "732",
				ResponseHeader = "79C",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "06. Front passenger seat",
				RequestHeader = "74D",
				ResponseHeader = "7B7",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "08. Heater and climate",
				RequestHeader = "746",
				ResponseHeader = "7B0",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "09. Onboard supply control unit",
				RequestHeader = "70E",
				ResponseHeader = "778",
				Password = "31347"
			},
			new MQBLongCoding
			{
				Address = "6001",
				Name = "09. Onboard supply control unit -> Subsystem 1 (Wipers/Rain sensor)",
				RequestHeader = "70E",
				ResponseHeader = "778",
				Password = "31347"
			},
			new MQBLongCoding
			{
				Address = "6002",
				Name = "09. Onboard supply control unit -> Subsystem 2 (RLHS)",
				RequestHeader = "70E",
				ResponseHeader = "778",
				Password = "31347"
			},
			new MQBLongCoding
			{
				Name = "0E. Media player 1",
				RequestHeader = "770",
				ResponseHeader = "7DA",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "10. Parking Assistant 2",
				RequestHeader = "70A",
				ResponseHeader = "774",
				Password = "71679"
			},
			new MQBLongCoding
			{
				Name = "11. Engine Electronics No. 2",
				RequestHeader = "7E2",
				ResponseHeader = "84C",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "13. Active cruise control",
				RequestHeader = "757",
				ResponseHeader = "7C1",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "14. Email system / Damping controls",
				RequestHeader = "772",
				ResponseHeader = "7DC",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "15. Srs",
				RequestHeader = "715",
				ResponseHeader = "77F",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "16. Steering column",
				RequestHeader = "70C",
				ResponseHeader = "776",
				Password = "20103"
			},
			new MQBLongCoding
			{
				Name = "17. Dashboard",
				RequestHeader = "714",
				ResponseHeader = "77E",
				Password = "20103"
			},
			new MQBLongCoding
			{
				Name = "18. Additional heater",
				RequestHeader = "76A",
				ResponseHeader = "7D4",
				Password = "80782"
			},
			new MQBLongCoding
			{
				Name = "19. CAN Gateway",
				RequestHeader = "710",
				ResponseHeader = "77A",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "1B. Active steering",
				RequestHeader = "716",
				ResponseHeader = "780",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "20. FLA",
				RequestHeader = "730",
				ResponseHeader = "79A",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "21. Energy Management 2",
				RequestHeader = "728",
				ResponseHeader = "792",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "22. Four-wheel drive",
				RequestHeader = "70F",
				ResponseHeader = "779",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "23. Increased braking force",
				RequestHeader = "73B",
				ResponseHeader = "7A5",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "25. Immobilizer",
				RequestHeader = "711",
				ResponseHeader = "77B",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "26. Electric folding roof",
				RequestHeader = "72D",
				ResponseHeader = "797",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "28. Climate Control Panel",
				RequestHeader = "71A",
				ResponseHeader = "784",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "32. Differential lock electronics",
				RequestHeader = "71E",
				ResponseHeader = "788",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "34. Ride height control system",
				RequestHeader = "755",
				ResponseHeader = "7BF",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "36. Driver seat adjustment",
				RequestHeader = "74C",
				ResponseHeader = "7B6",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "37. Navigation system",
				RequestHeader = "76C",
				ResponseHeader = "7D6",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "3C. Lane change assistant",
				RequestHeader = "74E",
				ResponseHeader = "7B8",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "3D. Special function",
				RequestHeader = "72C",
				ResponseHeader = "796",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "42. Driver door electronic equipment",
				RequestHeader = "74A",
				ResponseHeader = "7B4",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "44. Power steering",
				RequestHeader = "712",
				ResponseHeader = "77C",
				Password = "19249"
			},
			new MQBLongCoding
			{
				Name = "47. Acoustic system",
				RequestHeader = "76F",
				ResponseHeader = "7D9",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "51. Electric drive",
				RequestHeader = "7E6",
				ResponseHeader = "850",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "52. Front passenger door electronics",
				RequestHeader = "74B",
				ResponseHeader = "7B5",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "53. Parking brake",
				RequestHeader = "752",
				ResponseHeader = "7BC",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "55. Headlights corrector",
				RequestHeader = "754",
				ResponseHeader = "7BE",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "57. Tv tuner",
				RequestHeader = "76D",
				ResponseHeader = "7D7",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "5F. Electronic Information System 1",
				RequestHeader = "773",
				ResponseHeader = "7DD",
				Password = "20103"
			},
			new MQBLongCoding
			{
				Name = "65. TPMS",
				RequestHeader = "70B",
				ResponseHeader = "775",
				Password = "20103"
			},
			new MQBLongCoding
			{
				Name = "69. Trailer functions",
				RequestHeader = "747",
				ResponseHeader = "7B1",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "6C. Rear view camera system var.1",
				RequestHeader = "769",
				ResponseHeader = "7D3",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "6С. Rear view camera system var.2",
				RequestHeader = "6B8",
				ResponseHeader = "722",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "6D. Boot lid",
				RequestHeader = "723",
				ResponseHeader = "78D",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "6F. Comfort system central module 2",
				RequestHeader = "745",
				ResponseHeader = "7AF",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "71. Charger",
				RequestHeader = "71D",
				ResponseHeader = "787",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "75. Emergency Call and Communication Module",
				RequestHeader = "767",
				ResponseHeader = "7D1",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "76. Parking assistant",
				RequestHeader = "70A",
				ResponseHeader = "774",
				Password = "71679"
			},
			new MQBLongCoding
			{
				Name = "77. Telephone",
				RequestHeader = "76B",
				ResponseHeader = "7D5",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "7F. Electronic Information System 2",
				RequestHeader = "75A",
				ResponseHeader = "7C4",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "82. HUD",
				RequestHeader = "71B",
				ResponseHeader = "785",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "94. Srs",
				RequestHeader = "6BC",
				ResponseHeader = "726",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "95. Esp",
				RequestHeader = "784",
				ResponseHeader = "7EE",
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "A5. Front Assistant A5",
				RequestHeader = "74F",
				ResponseHeader = "7B9",
				Password = "20103"
			},
			new MQBLongCoding
			{
				Name = "BB. Rear door behind driver",
				RequestHeader = "73E",
				ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader("73E", "Audi", null),
				Password = ""
			},
			new MQBLongCoding
			{
				Name = "BC. Rear door behind passenger",
				RequestHeader = "73F",
				ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader("73F", "Audi", null),
				Password = ""
			}
		};
		MQBLongCoding[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].Group = CodingGroup.LongCoding;
		}
		return array;
	}
}
