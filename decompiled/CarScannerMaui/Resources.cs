using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace CarScannerMaui;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("CarScannerMaui.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string AllSensors_LoadingSensorsList => ResourceManager.GetString("AllSensors_LoadingSensorsList", resourceCulture);

	internal static string backup_CreateBackup => ResourceManager.GetString("backup_CreateBackup", resourceCulture);

	internal static string backup_RestoreBackup => ResourceManager.GetString("backup_RestoreBackup", resourceCulture);

	internal static string backup_RestoreBackupConfirmationText => ResourceManager.GetString("backup_RestoreBackupConfirmationText", resourceCulture);

	internal static string backup_RestoreBackupConfirmationTitle => ResourceManager.GetString("backup_RestoreBackupConfirmationTitle", resourceCulture);

	internal static string backup_RestoreFinishedText => ResourceManager.GetString("backup_RestoreFinishedText", resourceCulture);

	internal static string backup_RestoreFinishedTitle => ResourceManager.GetString("backup_RestoreFinishedTitle", resourceCulture);

	internal static string carPlay_Acceleration => ResourceManager.GetString("carPlay_Acceleration", resourceCulture);

	internal static string carPlay_Connection => ResourceManager.GetString("carPlay_Connection", resourceCulture);

	internal static string carPlay_DashboardOnlyFirst3AvailableInFree => ResourceManager.GetString("carPlay_DashboardOnlyFirst3AvailableInFree", resourceCulture);

	internal static string carPlay_EmptyDashboardPage1 => ResourceManager.GetString("carPlay_EmptyDashboardPage1", resourceCulture);

	internal static string carPlay_EmptyDashboardPage2 => ResourceManager.GetString("carPlay_EmptyDashboardPage2", resourceCulture);

	internal static string carPlay_FirstConnectionRequired => ResourceManager.GetString("carPlay_FirstConnectionRequired", resourceCulture);

	internal static string carPlay_NextPages => ResourceManager.GetString("carPlay_NextPages", resourceCulture);

	internal static string carPlay_NotAvailableInCoding => ResourceManager.GetString("carPlay_NotAvailableInCoding", resourceCulture);

	internal static string carPlay_NotAvailableInDTC => ResourceManager.GetString("carPlay_NotAvailableInDTC", resourceCulture);

	internal static string carPlay_PrevPages => ResourceManager.GetString("carPlay_PrevPages", resourceCulture);

	internal static string carPlay_ResetResults => ResourceManager.GetString("carPlay_ResetResults", resourceCulture);

	internal static string cdp_AnswerAlreadyPurchased => ResourceManager.GetString("cdp_AnswerAlreadyPurchased", resourceCulture);

	internal static string cdp_AnswerAlreadyPurchased_AppStore => ResourceManager.GetString("cdp_AnswerAlreadyPurchased_AppStore", resourceCulture);

	internal static string cdp_AnswerAlreadyPurchased_Google => ResourceManager.GetString("cdp_AnswerAlreadyPurchased_Google", resourceCulture);

	internal static string cdp_AnswerAlreadyPurchased_HMS => ResourceManager.GetString("cdp_AnswerAlreadyPurchased_HMS", resourceCulture);

	internal static string cdp_AnswerAlreadyPurchased_RUS => ResourceManager.GetString("cdp_AnswerAlreadyPurchased_RUS", resourceCulture);

	internal static string cdp_AnswerAlreadyPurchased_Rustore => ResourceManager.GetString("cdp_AnswerAlreadyPurchased_Rustore", resourceCulture);

	internal static string cdp_AnswerAlreadyPurchasedMarket => ResourceManager.GetString("cdp_AnswerAlreadyPurchasedMarket", resourceCulture);

	internal static string cdp_AnswerCodingIssues => ResourceManager.GetString("cdp_AnswerCodingIssues", resourceCulture);

	internal static string cdp_AnswerCodingSupport => ResourceManager.GetString("cdp_AnswerCodingSupport", resourceCulture);

	internal static string cdp_AnswerCodingSupportLink => ResourceManager.GetString("cdp_AnswerCodingSupportLink", resourceCulture);

	internal static string cdp_AnswerConnectionAdapterIssueAndroid => ResourceManager.GetString("cdp_AnswerConnectionAdapterIssueAndroid", resourceCulture);

	internal static string cdp_AnswerConnectionAdapterIssueConnectedBefore => ResourceManager.GetString("cdp_AnswerConnectionAdapterIssueConnectedBefore", resourceCulture);

	internal static string cdp_AnswerConnectionAdapterIssueiOS => ResourceManager.GetString("cdp_AnswerConnectionAdapterIssueiOS", resourceCulture);

	internal static string cdp_AnswerConnectionECUIssueTitle => ResourceManager.GetString("cdp_AnswerConnectionECUIssueTitle", resourceCulture);

	internal static string cdp_AnswerConnectionECUText => ResourceManager.GetString("cdp_AnswerConnectionECUText", resourceCulture);

	internal static string cdp_AnswerConnectionIssueELMTitle => ResourceManager.GetString("cdp_AnswerConnectionIssueELMTitle", resourceCulture);

	internal static string cdp_AnswerConnectionIssueStartText => ResourceManager.GetString("cdp_AnswerConnectionIssueStartText", resourceCulture);

	internal static string cdp_AnswerConsumptionIssue => ResourceManager.GetString("cdp_AnswerConsumptionIssue", resourceCulture);

	internal static string cdp_AnswerConsumptionIssueWrongMethod => ResourceManager.GetString("cdp_AnswerConsumptionIssueWrongMethod", resourceCulture);

	internal static string cdp_AnsweriOSWiFiFAQ => ResourceManager.GetString("cdp_AnsweriOSWiFiFAQ", resourceCulture);

	internal static string cdp_AnswerLinkBTFAQ => ResourceManager.GetString("cdp_AnswerLinkBTFAQ", resourceCulture);

	internal static string cdp_AnswerNotPurchasedApple_Restore => ResourceManager.GetString("cdp_AnswerNotPurchasedApple_Restore", resourceCulture);

	internal static string cdp_AnswerNotPurchasedApple_RUS => ResourceManager.GetString("cdp_AnswerNotPurchasedApple_RUS", resourceCulture);

	internal static string cdp_AnswerNotPurchasedGP_Restore => ResourceManager.GetString("cdp_AnswerNotPurchasedGP_Restore", resourceCulture);

	internal static string cdp_AnswerNotPurchasedGP_Rus => ResourceManager.GetString("cdp_AnswerNotPurchasedGP_Rus", resourceCulture);

	internal static string cdp_AnswerNotPurchasedHMS_Rustore_Restore => ResourceManager.GetString("cdp_AnswerNotPurchasedHMS_Rustore_Restore", resourceCulture);

	internal static string cdp_AnswerNotPurchasedMarket_Purchase => ResourceManager.GetString("cdp_AnswerNotPurchasedMarket_Purchase", resourceCulture);

	internal static string cdp_AnswerNotPurchasedRUS_Purchase => ResourceManager.GetString("cdp_AnswerNotPurchasedRUS_Purchase", resourceCulture);

	internal static string cdp_AnswerNotPurchasedRUS_Restore => ResourceManager.GetString("cdp_AnswerNotPurchasedRUS_Restore", resourceCulture);

	internal static string cdp_AnswerValuesExplanationIssue => ResourceManager.GetString("cdp_AnswerValuesExplanationIssue", resourceCulture);

	internal static string cdp_CarBrand => ResourceManager.GetString("cdp_CarBrand", resourceCulture);

	internal static string cdp_CarModel => ResourceManager.GetString("cdp_CarModel", resourceCulture);

	internal static string cdp_CarYear => ResourceManager.GetString("cdp_CarYear", resourceCulture);

	internal static string cdp_ChooseIssueType => ResourceManager.GetString("cdp_ChooseIssueType", resourceCulture);

	internal static string cdp_CodingIssue => ResourceManager.GetString("cdp_CodingIssue", resourceCulture);

	internal static string cdp_ConnectionIssue => ResourceManager.GetString("cdp_ConnectionIssue", resourceCulture);

	internal static string cdp_ConsumptionIssue => ResourceManager.GetString("cdp_ConsumptionIssue", resourceCulture);

	internal static string cdp_DescribeProblem => ResourceManager.GetString("cdp_DescribeProblem", resourceCulture);

	internal static string cdp_EngineDisplacement => ResourceManager.GetString("cdp_EngineDisplacement", resourceCulture);

	internal static string cdp_EngineModel => ResourceManager.GetString("cdp_EngineModel", resourceCulture);

	internal static string cdp_EnterCarDetails => ResourceManager.GetString("cdp_EnterCarDetails", resourceCulture);

	internal static string cdp_OtherInfo => ResourceManager.GetString("cdp_OtherInfo", resourceCulture);

	internal static string cdp_OtherIssue => ResourceManager.GetString("cdp_OtherIssue", resourceCulture);

	internal static string cdp_PurchaseIssue => ResourceManager.GetString("cdp_PurchaseIssue", resourceCulture);

	internal static string cdp_RecordsIssue => ResourceManager.GetString("cdp_RecordsIssue", resourceCulture);

	internal static string cdp_ShareMessage => ResourceManager.GetString("cdp_ShareMessage", resourceCulture);

	internal static string cdp_TransmissionType => ResourceManager.GetString("cdp_TransmissionType", resourceCulture);

	internal static string cdp_ValuesExplanationIssue => ResourceManager.GetString("cdp_ValuesExplanationIssue", resourceCulture);

	internal static string coding_A5_HighBeamAssist => ResourceManager.GetString("coding_A5_HighBeamAssist", resourceCulture);

	internal static string coding_A5_HighBeamAssistOffSpeed => ResourceManager.GetString("coding_A5_HighBeamAssistOffSpeed", resourceCulture);

	internal static string coding_A5_HighBeamAssistOnSpeed => ResourceManager.GetString("coding_A5_HighBeamAssistOnSpeed", resourceCulture);

	internal static string coding_A5_LaneAssistStartSpeed => ResourceManager.GetString("coding_A5_LaneAssistStartSpeed", resourceCulture);

	internal static string coding_ActuatorTest => ResourceManager.GetString("coding_ActuatorTest", resourceCulture);

	internal static string coding_Apply => ResourceManager.GetString("coding_Apply", resourceCulture);

	internal static string coding_BackupShowHidden => ResourceManager.GetString("coding_BackupShowHidden", resourceCulture);

	internal static string coding_BackupUnit => ResourceManager.GetString("coding_BackupUnit", resourceCulture);

	internal static string coding_BackupUnit_InnerDescription => ResourceManager.GetString("coding_BackupUnit_InnerDescription", resourceCulture);

	internal static string coding_Byte => ResourceManager.GetString("coding_Byte", resourceCulture);

	internal static string coding_CarNotSupported => ResourceManager.GetString("coding_CarNotSupported", resourceCulture);

	internal static string coding_Category => ResourceManager.GetString("coding_Category", resourceCulture);

	internal static string coding_ChooseOption => ResourceManager.GetString("coding_ChooseOption", resourceCulture);

	internal static string coding_Coding => ResourceManager.GetString("coding_Coding", resourceCulture);

	internal static string coding_ConditionsNotCorrect => ResourceManager.GetString("coding_ConditionsNotCorrect", resourceCulture);

	internal static string coding_CurrentState => ResourceManager.GetString("coding_CurrentState", resourceCulture);

	internal static string coding_CustomAddress => ResourceManager.GetString("coding_CustomAddress", resourceCulture);

	internal static string coding_Data => ResourceManager.GetString("coding_Data", resourceCulture);

	internal static string coding_DatasetEmptyOrNotSupported => ResourceManager.GetString("coding_DatasetEmptyOrNotSupported", resourceCulture);

	internal static string coding_DB_RadioArtCoverDB_Name => ResourceManager.GetString("coding_DB_RadioArtCoverDB_Name", resourceCulture);

	internal static string coding_DimmingDirection => ResourceManager.GetString("coding_DimmingDirection", resourceCulture);

	internal static string coding_Dimmwert => ResourceManager.GetString("coding_Dimmwert", resourceCulture);

	internal static string coding_DisableOption => ResourceManager.GetString("coding_DisableOption", resourceCulture);

	internal static string coding_ECUReset => ResourceManager.GetString("coding_ECUReset", resourceCulture);

	internal static string coding_EnableOption => ResourceManager.GetString("coding_EnableOption", resourceCulture);

	internal static string coding_Error => ResourceManager.GetString("coding_Error", resourceCulture);

	internal static string coding_externalStorageRequestText => ResourceManager.GetString("coding_externalStorageRequestText", resourceCulture);

	internal static string coding_FinishedTimeout => ResourceManager.GetString("coding_FinishedTimeout", resourceCulture);

	internal static string coding_FreeCodingsFinished => ResourceManager.GetString("coding_FreeCodingsFinished", resourceCulture);

	internal static string coding_Function => ResourceManager.GetString("coding_Function", resourceCulture);

	internal static string coding_Group_AntiTheftAlarm => ResourceManager.GetString("coding_Group_AntiTheftAlarm", resourceCulture);

	internal static string coding_Group_Assistance => ResourceManager.GetString("coding_Group_Assistance", resourceCulture);

	internal static string coding_Group_AWD => ResourceManager.GetString("coding_Group_AWD", resourceCulture);

	internal static string coding_Group_BackupCreator => ResourceManager.GetString("coding_Group_BackupCreator", resourceCulture);

	internal static string coding_Group_Battery => ResourceManager.GetString("coding_Group_Battery", resourceCulture);

	internal static string coding_Group_Boot => ResourceManager.GetString("coding_Group_Boot", resourceCulture);

	internal static string coding_Group_Brakes => ResourceManager.GetString("coding_Group_Brakes", resourceCulture);

	internal static string coding_Group_Climate => ResourceManager.GetString("coding_Group_Climate", resourceCulture);

	internal static string coding_Group_Dashboard => ResourceManager.GetString("coding_Group_Dashboard", resourceCulture);

	internal static string coding_Group_DashboardDimming => ResourceManager.GetString("coding_Group_DashboardDimming", resourceCulture);

	internal static string coding_Group_DatasetDump => ResourceManager.GetString("coding_Group_DatasetDump", resourceCulture);

	internal static string coding_Group_Doors => ResourceManager.GetString("coding_Group_Doors", resourceCulture);

	internal static string coding_Group_EngineAndPowertrain => ResourceManager.GetString("coding_Group_EngineAndPowertrain", resourceCulture);

	internal static string coding_Group_ExteriorLights => ResourceManager.GetString("coding_Group_ExteriorLights", resourceCulture);

	internal static string coding_Group_FeedbackSignals => ResourceManager.GetString("coding_Group_FeedbackSignals", resourceCulture);

	internal static string coding_Group_InteriorLights => ResourceManager.GetString("coding_Group_InteriorLights", resourceCulture);

	internal static string coding_Group_LongCoding => ResourceManager.GetString("coding_Group_LongCoding", resourceCulture);

	internal static string coding_Group_ManualLightConfiguration => ResourceManager.GetString("coding_Group_ManualLightConfiguration", resourceCulture);

	internal static string coding_Group_Mirrors => ResourceManager.GetString("coding_Group_Mirrors", resourceCulture);

	internal static string coding_Group_Multimedia => ResourceManager.GetString("coding_Group_Multimedia", resourceCulture);

	internal static string coding_Group_MultimediaSoundQuality => ResourceManager.GetString("coding_Group_MultimediaSoundQuality", resourceCulture);

	internal static string coding_Group_Other => ResourceManager.GetString("coding_Group_Other", resourceCulture);

	internal static string coding_Group_ParkingSensors => ResourceManager.GetString("coding_Group_ParkingSensors", resourceCulture);

	internal static string coding_Group_Roof => ResourceManager.GetString("coding_Group_Roof", resourceCulture);

	internal static string coding_Group_Seats => ResourceManager.GetString("coding_Group_Seats", resourceCulture);

	internal static string coding_Group_Service => ResourceManager.GetString("coding_Group_Service", resourceCulture);

	internal static string coding_Group_ServiceProcedures => ResourceManager.GetString("coding_Group_ServiceProcedures", resourceCulture);

	internal static string coding_Group_ServiceReminderReset => ResourceManager.GetString("coding_Group_ServiceReminderReset", resourceCulture);

	internal static string coding_Group_SFD => ResourceManager.GetString("coding_Group_SFD", resourceCulture);

	internal static string coding_Group_SoundsAndAlarms => ResourceManager.GetString("coding_Group_SoundsAndAlarms", resourceCulture);

	internal static string coding_Group_Suspension => ResourceManager.GetString("coding_Group_Suspension", resourceCulture);

	internal static string coding_Group_TPMS => ResourceManager.GetString("coding_Group_TPMS", resourceCulture);

	internal static string coding_Group_Washer => ResourceManager.GetString("coding_Group_Washer", resourceCulture);

	internal static string coding_Group_Windows => ResourceManager.GetString("coding_Group_Windows", resourceCulture);

	internal static string coding_HardReset => ResourceManager.GetString("coding_HardReset", resourceCulture);

	internal static string coding_History => ResourceManager.GetString("coding_History", resourceCulture);

	internal static string coding_IfBootIsClosed => ResourceManager.GetString("coding_IfBootIsClosed", resourceCulture);

	internal static string coding_ignore_fails => ResourceManager.GetString("coding_ignore_fails", resourceCulture);

	internal static string coding_InitialDataIncorrect => ResourceManager.GetString("coding_InitialDataIncorrect", resourceCulture);

	internal static string coding_KeyOnOffReset => ResourceManager.GetString("coding_KeyOnOffReset", resourceCulture);

	internal static string coding_Lamp => ResourceManager.GetString("coding_Lamp", resourceCulture);

	internal static string coding_LampType => ResourceManager.GetString("coding_LampType", resourceCulture);

	internal static string coding_LightAlways => ResourceManager.GetString("coding_LightAlways", resourceCulture);

	internal static string coding_LightControlAB => ResourceManager.GetString("coding_LightControlAB", resourceCulture);

	internal static string coding_ManualLightCustomization => ResourceManager.GetString("coding_ManualLightCustomization", resourceCulture);

	internal static string coding_Maximize => ResourceManager.GetString("coding_Maximize", resourceCulture);

	internal static string coding_Minimize => ResourceManager.GetString("coding_Minimize", resourceCulture);

	internal static string coding_ModeNotSupportedText => ResourceManager.GetString("coding_ModeNotSupportedText", resourceCulture);

	internal static string coding_ModeNotSupportedTitle => ResourceManager.GetString("coding_ModeNotSupportedTitle", resourceCulture);

	internal static string coding_mqb_0104_0001 => ResourceManager.GetString("coding_mqb_0104_0001", resourceCulture);

	internal static string coding_mqb_0104_0002 => ResourceManager.GetString("coding_mqb_0104_0002", resourceCulture);

	internal static string coding_mqb_0104_0003 => ResourceManager.GetString("coding_mqb_0104_0003", resourceCulture);

	internal static string coding_mqb_0104_0004 => ResourceManager.GetString("coding_mqb_0104_0004", resourceCulture);

	internal static string coding_mqb_0104_0005 => ResourceManager.GetString("coding_mqb_0104_0005", resourceCulture);

	internal static string coding_mqb_0104_0006 => ResourceManager.GetString("coding_mqb_0104_0006", resourceCulture);

	internal static string coding_mqb_0104_0007 => ResourceManager.GetString("coding_mqb_0104_0007", resourceCulture);

	internal static string coding_mqb_0104_0008 => ResourceManager.GetString("coding_mqb_0104_0008", resourceCulture);

	internal static string coding_mqb_0104_0009 => ResourceManager.GetString("coding_mqb_0104_0009", resourceCulture);

	internal static string coding_mqb_0104_000A => ResourceManager.GetString("coding_mqb_0104_000A", resourceCulture);

	internal static string coding_mqb_0104_000B => ResourceManager.GetString("coding_mqb_0104_000B", resourceCulture);

	internal static string coding_mqb_0104_000C => ResourceManager.GetString("coding_mqb_0104_000C", resourceCulture);

	internal static string coding_mqb_0104_000D => ResourceManager.GetString("coding_mqb_0104_000D", resourceCulture);

	internal static string coding_mqb_0104_000E => ResourceManager.GetString("coding_mqb_0104_000E", resourceCulture);

	internal static string coding_mqb_0104_000F => ResourceManager.GetString("coding_mqb_0104_000F", resourceCulture);

	internal static string coding_mqb_0104_0010 => ResourceManager.GetString("coding_mqb_0104_0010", resourceCulture);

	internal static string coding_mqb_0104_0011 => ResourceManager.GetString("coding_mqb_0104_0011", resourceCulture);

	internal static string coding_mqb_0104_0012 => ResourceManager.GetString("coding_mqb_0104_0012", resourceCulture);

	internal static string coding_mqb_0104_0013 => ResourceManager.GetString("coding_mqb_0104_0013", resourceCulture);

	internal static string coding_mqb_0104_0014 => ResourceManager.GetString("coding_mqb_0104_0014", resourceCulture);

	internal static string coding_mqb_0104_0015 => ResourceManager.GetString("coding_mqb_0104_0015", resourceCulture);

	internal static string coding_mqb_0104_0016 => ResourceManager.GetString("coding_mqb_0104_0016", resourceCulture);

	internal static string coding_mqb_0104_0017 => ResourceManager.GetString("coding_mqb_0104_0017", resourceCulture);

	internal static string coding_mqb_0104_0018 => ResourceManager.GetString("coding_mqb_0104_0018", resourceCulture);

	internal static string coding_mqb_0104_0019 => ResourceManager.GetString("coding_mqb_0104_0019", resourceCulture);

	internal static string coding_mqb_0104_001A => ResourceManager.GetString("coding_mqb_0104_001A", resourceCulture);

	internal static string coding_mqb_0104_001B => ResourceManager.GetString("coding_mqb_0104_001B", resourceCulture);

	internal static string coding_mqb_0104_001C => ResourceManager.GetString("coding_mqb_0104_001C", resourceCulture);

	internal static string coding_mqb_0104_001D => ResourceManager.GetString("coding_mqb_0104_001D", resourceCulture);

	internal static string coding_mqb_0104_001E => ResourceManager.GetString("coding_mqb_0104_001E", resourceCulture);

	internal static string coding_mqb_0104_001F => ResourceManager.GetString("coding_mqb_0104_001F", resourceCulture);

	internal static string coding_mqb_0104_0020 => ResourceManager.GetString("coding_mqb_0104_0020", resourceCulture);

	internal static string coding_mqb_0104_0021 => ResourceManager.GetString("coding_mqb_0104_0021", resourceCulture);

	internal static string coding_mqb_0104_0022 => ResourceManager.GetString("coding_mqb_0104_0022", resourceCulture);

	internal static string coding_mqb_0104_0023 => ResourceManager.GetString("coding_mqb_0104_0023", resourceCulture);

	internal static string coding_mqb_0104_0024 => ResourceManager.GetString("coding_mqb_0104_0024", resourceCulture);

	internal static string coding_mqb_0104_0025 => ResourceManager.GetString("coding_mqb_0104_0025", resourceCulture);

	internal static string coding_mqb_0104_0026 => ResourceManager.GetString("coding_mqb_0104_0026", resourceCulture);

	internal static string coding_mqb_0104_0027 => ResourceManager.GetString("coding_mqb_0104_0027", resourceCulture);

	internal static string coding_mqb_0104_0028 => ResourceManager.GetString("coding_mqb_0104_0028", resourceCulture);

	internal static string coding_mqb_engine_automatic_tests_Description => ResourceManager.GetString("coding_mqb_engine_automatic_tests_Description", resourceCulture);

	internal static string coding_mqb_engine_automatic_tests_InnerDescription => ResourceManager.GetString("coding_mqb_engine_automatic_tests_InnerDescription", resourceCulture);

	internal static string coding_mqb_engine_automatic_tests_Title => ResourceManager.GetString("coding_mqb_engine_automatic_tests_Title", resourceCulture);

	internal static string coding_NotSupported => ResourceManager.GetString("coding_NotSupported", resourceCulture);

	internal static string coding_OperationCancelledDueToMalfunction => ResourceManager.GetString("coding_OperationCancelledDueToMalfunction", resourceCulture);

	internal static string coding_OperationCancelledDueToSecurityReasons => ResourceManager.GetString("coding_OperationCancelledDueToSecurityReasons", resourceCulture);

	internal static string coding_OperationFinished => ResourceManager.GetString("coding_OperationFinished", resourceCulture);

	internal static string coding_OperationInProgress => ResourceManager.GetString("coding_OperationInProgress", resourceCulture);

	internal static string coding_OperationNotStarted => ResourceManager.GetString("coding_OperationNotStarted", resourceCulture);

	internal static string coding_Password => ResourceManager.GetString("coding_Password", resourceCulture);

	internal static string coding_PasswordHint => ResourceManager.GetString("coding_PasswordHint", resourceCulture);

	internal static string coding_PasswordNotRequired => ResourceManager.GetString("coding_PasswordNotRequired", resourceCulture);

	internal static string coding_progress_ApplyingNewData => ResourceManager.GetString("coding_progress_ApplyingNewData", resourceCulture);

	internal static string coding_progress_DataAccepted => ResourceManager.GetString("coding_progress_DataAccepted", resourceCulture);

	internal static string coding_progress_DataRejected => ResourceManager.GetString("coding_progress_DataRejected", resourceCulture);

	internal static string coding_progress_RequestingOriginalData => ResourceManager.GetString("coding_progress_RequestingOriginalData", resourceCulture);

	internal static string coding_progress_SendingPassword => ResourceManager.GetString("coding_progress_SendingPassword", resourceCulture);

	internal static string coding_progress_step => ResourceManager.GetString("coding_progress_step", resourceCulture);

	internal static string coding_progress_SuccessPassword => ResourceManager.GetString("coding_progress_SuccessPassword", resourceCulture);

	internal static string coding_progress_WrongPassword => ResourceManager.GetString("coding_progress_WrongPassword", resourceCulture);

	internal static string coding_ReadyToRestoreText => ResourceManager.GetString("coding_ReadyToRestoreText", resourceCulture);

	internal static string coding_ReadyToRestoreTitle => ResourceManager.GetString("coding_ReadyToRestoreTitle", resourceCulture);

	internal static string coding_Renault_DPFRegen_InnerDescription => ResourceManager.GetString("coding_Renault_DPFRegen_InnerDescription", resourceCulture);

	internal static string coding_Renault_RegenState => ResourceManager.GetString("coding_Renault_RegenState", resourceCulture);

	internal static string coding_Renault_RegenState_aborted => ResourceManager.GetString("coding_Renault_RegenState_aborted", resourceCulture);

	internal static string coding_Renault_RegenState_cooling => ResourceManager.GetString("coding_Renault_RegenState_cooling", resourceCulture);

	internal static string coding_Renault_RegenState_fail => ResourceManager.GetString("coding_Renault_RegenState_fail", resourceCulture);

	internal static string coding_Renault_RegenState_finished_not_started => ResourceManager.GetString("coding_Renault_RegenState_finished_not_started", resourceCulture);

	internal static string coding_Renault_RegenState_heating => ResourceManager.GetString("coding_Renault_RegenState_heating", resourceCulture);

	internal static string coding_Renault_RegenState_regeneration => ResourceManager.GetString("coding_Renault_RegenState_regeneration", resourceCulture);

	internal static string coding_Renault_RegenState_started => ResourceManager.GetString("coding_Renault_RegenState_started", resourceCulture);

	internal static string coding_Renault_RegenState_success => ResourceManager.GetString("coding_Renault_RegenState_success", resourceCulture);

	internal static string coding_Renault_RegenState_unknown => ResourceManager.GetString("coding_Renault_RegenState_unknown", resourceCulture);

	internal static string coding_Renault_RegenState_waiting => ResourceManager.GetString("coding_Renault_RegenState_waiting", resourceCulture);

	internal static string coding_Renault_Warning => ResourceManager.GetString("coding_Renault_Warning", resourceCulture);

	internal static string coding_Restore => ResourceManager.GetString("coding_Restore", resourceCulture);

	internal static string coding_Restored => ResourceManager.GetString("coding_Restored", resourceCulture);

	internal static string coding_RestoreLog => ResourceManager.GetString("coding_RestoreLog", resourceCulture);

	internal static string coding_RestoreToInitialBtn => ResourceManager.GetString("coding_RestoreToInitialBtn", resourceCulture);

	internal static string coding_RestoreToInitialChooseVIN => ResourceManager.GetString("coding_RestoreToInitialChooseVIN", resourceCulture);

	internal static string coding_ShowCodingIfAvailable => ResourceManager.GetString("coding_ShowCodingIfAvailable", resourceCulture);

	internal static string coding_ShowHide => ResourceManager.GetString("coding_ShowHide", resourceCulture);

	internal static string coding_SkipItemsWithTheSameData => ResourceManager.GetString("coding_SkipItemsWithTheSameData", resourceCulture);

	internal static string coding_SoftReset => ResourceManager.GetString("coding_SoftReset", resourceCulture);

	internal static string coding_Start => ResourceManager.GetString("coding_Start", resourceCulture);

	internal static string coding_StartingOperation => ResourceManager.GetString("coding_StartingOperation", resourceCulture);

	internal static string coding_StateUnknown => ResourceManager.GetString("coding_StateUnknown", resourceCulture);

	internal static string coding_StateUnsupported => ResourceManager.GetString("coding_StateUnsupported", resourceCulture);

	internal static string coding_Step => ResourceManager.GetString("coding_Step", resourceCulture);

	internal static string coding_Stop => ResourceManager.GetString("coding_Stop", resourceCulture);

	internal static string coding_Success => ResourceManager.GetString("coding_Success", resourceCulture);

	internal static string coding_TypeNewValue => ResourceManager.GetString("coding_TypeNewValue", resourceCulture);

	internal static string coding_UnknownError => ResourceManager.GetString("coding_UnknownError", resourceCulture);

	internal static string coding_UnknownState => ResourceManager.GetString("coding_UnknownState", resourceCulture);

	internal static string coding_UseHistory => ResourceManager.GetString("coding_UseHistory", resourceCulture);

	internal static string coding_vag_choose_platform => ResourceManager.GetString("coding_vag_choose_platform", resourceCulture);

	internal static string coding_vag_other_platform => ResourceManager.GetString("coding_vag_other_platform", resourceCulture);

	internal static string coding_VagOpenHoodWarning => ResourceManager.GetString("coding_VagOpenHoodWarning", resourceCulture);

	internal static string coding_Variant => ResourceManager.GetString("coding_Variant", resourceCulture);

	internal static string coding_WarningText => ResourceManager.GetString("coding_WarningText", resourceCulture);

	internal static string coding_WarningVAG => ResourceManager.GetString("coding_WarningVAG", resourceCulture);

	internal static string coding_WrongDate => ResourceManager.GetString("coding_WrongDate", resourceCulture);

	internal static string coding_WrongDevice => ResourceManager.GetString("coding_WrongDevice", resourceCulture);

	internal static string coding_WrongInputData => ResourceManager.GetString("coding_WrongInputData", resourceCulture);

	internal static string coding_WrongInputFormatText => ResourceManager.GetString("coding_WrongInputFormatText", resourceCulture);

	internal static string coding_WrongInputFormatTitle => ResourceManager.GetString("coding_WrongInputFormatTitle", resourceCulture);

	internal static string coding_WrongPassword => ResourceManager.GetString("coding_WrongPassword", resourceCulture);

	internal static string codingDB_10Alarms_Name => ResourceManager.GetString("codingDB_10Alarms_Name", resourceCulture);

	internal static string codingDB_1Alarm_Name => ResourceManager.GetString("codingDB_1Alarm_Name", resourceCulture);

	internal static string codingDB_1OpenForBrakePadsReplacement_Name => ResourceManager.GetString("codingDB_1OpenForBrakePadsReplacement_Name", resourceCulture);

	internal static string codingDB_2CloseAfterPadsReplacement_Name => ResourceManager.GetString("codingDB_2CloseAfterPadsReplacement_Name", resourceCulture);

	internal static string codingDB_2SecondsDelay_Name => ResourceManager.GetString("codingDB_2SecondsDelay_Name", resourceCulture);

	internal static string codingDB_3TestParkingBrake_Name => ResourceManager.GetString("codingDB_3TestParkingBrake_Name", resourceCulture);

	internal static string codingDB_4ClearDtcCodes_Name => ResourceManager.GetString("codingDB_4ClearDtcCodes_Name", resourceCulture);

	internal static string codingDB_4WdOperationMode_Description => ResourceManager.GetString("codingDB_4WdOperationMode_Description", resourceCulture);

	internal static string codingDB_4WdOperationMode_Name => ResourceManager.GetString("codingDB_4WdOperationMode_Name", resourceCulture);

	internal static string codingDB_a5_datasetcustomization => ResourceManager.GetString("codingDB_a5_datasetcustomization", resourceCulture);

	internal static string codingDB_a5_laneAssistTimer => ResourceManager.GetString("codingDB_a5_laneAssistTimer", resourceCulture);

	internal static string codingDB_a5_sourceDataset => ResourceManager.GetString("codingDB_a5_sourceDataset", resourceCulture);

	internal static string codingDB_a5_TJA => ResourceManager.GetString("codingDB_a5_TJA", resourceCulture);

	internal static string codingDB_A5TJA_Description => ResourceManager.GetString("codingDB_A5TJA_Description", resourceCulture);

	internal static string codingDB_A5TJA_InnerDescription => ResourceManager.GetString("codingDB_A5TJA_InnerDescription", resourceCulture);

	internal static string codingDB_A5TJA_Name => ResourceManager.GetString("codingDB_A5TJA_Name", resourceCulture);

	internal static string codingDB_ACBlowerSpeedAtStartUp_Name => ResourceManager.GetString("codingDB_ACBlowerSpeedAtStartUp_Name", resourceCulture);

	internal static string codingDB_ACC_OperationMode_Description => ResourceManager.GetString("codingDB_ACC_OperationMode_Description", resourceCulture);

	internal static string codingDB_ACC_OperationMode_Name => ResourceManager.GetString("codingDB_ACC_OperationMode_Name", resourceCulture);

	internal static string codingDB_ACC_WaitTime_InnerDescription => ResourceManager.GetString("codingDB_ACC_WaitTime_InnerDescription", resourceCulture);

	internal static string codingDB_ACC_WaitTime_Name => ResourceManager.GetString("codingDB_ACC_WaitTime_Name", resourceCulture);

	internal static string codingDB_AcceleratorPedalResponseAlgorythm_Description => ResourceManager.GetString("codingDB_AcceleratorPedalResponseAlgorythm_Description", resourceCulture);

	internal static string codingDB_AcceleratorPedalResponseAlgorythm_Name => ResourceManager.GetString("codingDB_AcceleratorPedalResponseAlgorythm_Name", resourceCulture);

	internal static string codingDB_AcceleratorPedalResponseAlgorythmVariant2_Description => ResourceManager.GetString("codingDB_AcceleratorPedalResponseAlgorythmVariant2_Description", resourceCulture);

	internal static string codingDB_AcceleratorPedalResponseAlgorythmVariant2_Name => ResourceManager.GetString("codingDB_AcceleratorPedalResponseAlgorythmVariant2_Name", resourceCulture);

	internal static string codingDB_AccessTripComputerInMultimediaWhenIgnitionTurnedOff_Name => ResourceManager.GetString("codingDB_AccessTripComputerInMultimediaWhenIgnitionTurnedOff_Name", resourceCulture);

	internal static string codingDB_ACEcoMode_Name => ResourceManager.GetString("codingDB_ACEcoMode_Name", resourceCulture);

	internal static string codingDB_AcousticFeedbackActivationOrDeactivationGlobalSetting_Name => ResourceManager.GetString("codingDB_AcousticFeedbackActivationOrDeactivationGlobalSetting_Name", resourceCulture);

	internal static string codingDB_AcousticFeedbackDurationWhenUsingSignalHorn_Name => ResourceManager.GetString("codingDB_AcousticFeedbackDurationWhenUsingSignalHorn_Name", resourceCulture);

	internal static string codingDB_AcousticFeedbackMenuInMmi_Name => ResourceManager.GetString("codingDB_AcousticFeedbackMenuInMmi_Name", resourceCulture);

	internal static string codingDB_AcousticFeedbackUseSignalHorn_Name => ResourceManager.GetString("codingDB_AcousticFeedbackUseSignalHorn_Name", resourceCulture);

	internal static string codingDB_AcousticFeedbackWhenLocking_Name => ResourceManager.GetString("codingDB_AcousticFeedbackWhenLocking_Name", resourceCulture);

	internal static string codingDB_AcousticFeedbackWhenSecondCloseCommand_Name => ResourceManager.GetString("codingDB_AcousticFeedbackWhenSecondCloseCommand_Name", resourceCulture);

	internal static string codingDB_AcousticFeedbackWhenUnlocking_Name => ResourceManager.GetString("codingDB_AcousticFeedbackWhenUnlocking_Name", resourceCulture);

	internal static string codingDB_ACPower_Name => ResourceManager.GetString("codingDB_ACPower_Name", resourceCulture);

	internal static string codingDB_ActivateEasyOpenPart1_Description => ResourceManager.GetString("codingDB_ActivateEasyOpenPart1_Description", resourceCulture);

	internal static string codingDB_ActivateEasyOpenPart1_InnerDescription => ResourceManager.GetString("codingDB_ActivateEasyOpenPart1_InnerDescription", resourceCulture);

	internal static string codingDB_ActivateEasyOpenPart1_Name => ResourceManager.GetString("codingDB_ActivateEasyOpenPart1_Name", resourceCulture);

	internal static string codingDB_ActivateEasyOpenPart2_Name => ResourceManager.GetString("codingDB_ActivateEasyOpenPart2_Name", resourceCulture);

	internal static string codingDB_ActivateEasyOpenPart3Kodiaq_Name => ResourceManager.GetString("codingDB_ActivateEasyOpenPart3Kodiaq_Name", resourceCulture);

	internal static string codingDB_ActivateMirrorsHeatersWhenRearWindowHeaterActivated_Name => ResourceManager.GetString("codingDB_ActivateMirrorsHeatersWhenRearWindowHeaterActivated_Name", resourceCulture);

	internal static string codingDB_ActivateParkingBrakeWhenIgnitionTurnedOff_Name => ResourceManager.GetString("codingDB_ActivateParkingBrakeWhenIgnitionTurnedOff_Name", resourceCulture);

	internal static string codingDB_ActivateRoadSignRecognitionSystemCameraNavigationSystem_Description => ResourceManager.GetString("codingDB_ActivateRoadSignRecognitionSystemCameraNavigationSystem_Description", resourceCulture);

	internal static string codingDB_ActivateRoadSignRecognitionSystemCameraNavigationSystem_Name => ResourceManager.GetString("codingDB_ActivateRoadSignRecognitionSystemCameraNavigationSystem_Name", resourceCulture);

	internal static string codingDB_ActivateRoadSignRecognitionSystemForCamera5Q0980653_Description => ResourceManager.GetString("codingDB_ActivateRoadSignRecognitionSystemForCamera5Q0980653_Description", resourceCulture);

	internal static string codingDB_ActivateRoadSignRecognitionSystemForCamera5Q0980653_Name => ResourceManager.GetString("codingDB_ActivateRoadSignRecognitionSystemForCamera5Q0980653_Name", resourceCulture);

	internal static string codingDB_ActivateRoadSignRecognitionSystemUseOnlyCameraNoNavigationSystemInstalled_Description => ResourceManager.GetString("codingDB_ActivateRoadSignRecognitionSystemUseOnlyCameraNoNavigationSystemInstalled_Description", resourceCulture);

	internal static string codingDB_ActivateRoadSignRecognitionSystemUseOnlyCameraNoNavigationSystemInstalled_Name => ResourceManager.GetString("codingDB_ActivateRoadSignRecognitionSystemUseOnlyCameraNoNavigationSystemInstalled_Name", resourceCulture);

	internal static string codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_Description => ResourceManager.GetString("codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_Description", resourceCulture);

	internal static string codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_InnerDescription => ResourceManager.GetString("codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_InnerDescription", resourceCulture);

	internal static string codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_Name => ResourceManager.GetString("codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_Name", resourceCulture);

	internal static string codingDB_ActivateTaillightWithDrl_Name => ResourceManager.GetString("codingDB_ActivateTaillightWithDrl_Name", resourceCulture);

	internal static string codingDB_ActiveCruiseControlModeDependingOnDriveMode_Description => ResourceManager.GetString("codingDB_ActiveCruiseControlModeDependingOnDriveMode_Description", resourceCulture);

	internal static string codingDB_ActiveCruiseControlModeDependingOnDriveMode_Name => ResourceManager.GetString("codingDB_ActiveCruiseControlModeDependingOnDriveMode_Name", resourceCulture);

	internal static string codingDB_ActiveInfoDisplaySpeedometerStyle_Name => ResourceManager.GetString("codingDB_ActiveInfoDisplaySpeedometerStyle_Name", resourceCulture);

	internal static string codingDB_ActiveInfoDisplayTubesStyle_Description => ResourceManager.GetString("codingDB_ActiveInfoDisplayTubesStyle_Description", resourceCulture);

	internal static string codingDB_ActiveInfoDisplayTubesStyle_Name => ResourceManager.GetString("codingDB_ActiveInfoDisplayTubesStyle_Name", resourceCulture);

	internal static string codingDB_ActiveWithLearnedValue_Name => ResourceManager.GetString("codingDB_ActiveWithLearnedValue_Name", resourceCulture);

	internal static string codingDB_ActiveWithoutLearnedValue_Name => ResourceManager.GetString("codingDB_ActiveWithoutLearnedValue_Name", resourceCulture);

	internal static string codingDB_AdaptiveLaneAssist_Description => ResourceManager.GetString("codingDB_AdaptiveLaneAssist_Description", resourceCulture);

	internal static string codingDB_AdaptiveLaneAssist_Name => ResourceManager.GetString("codingDB_AdaptiveLaneAssist_Name", resourceCulture);

	internal static string codingDB_AdaptiveLaneAssistPatchForMenuItemActivation_Description => ResourceManager.GetString("codingDB_AdaptiveLaneAssistPatchForMenuItemActivation_Description", resourceCulture);

	internal static string codingDB_AdaptiveLaneAssistPatchForMenuItemActivation_Name => ResourceManager.GetString("codingDB_AdaptiveLaneAssistPatchForMenuItemActivation_Name", resourceCulture);

	internal static string codingDB_AddBlowerDirectionToFootwellWhenFaceDirectionSelected_Name => ResourceManager.GetString("codingDB_AddBlowerDirectionToFootwellWhenFaceDirectionSelected_Name", resourceCulture);

	internal static string codingDB_Adjustable_Name => ResourceManager.GetString("codingDB_Adjustable_Name", resourceCulture);

	internal static string codingDB_AfterDriverDoorLockBySignal_Name => ResourceManager.GetString("codingDB_AfterDriverDoorLockBySignal_Name", resourceCulture);

	internal static string codingDB_AfterDriverDoorMechanicalLock_Name => ResourceManager.GetString("codingDB_AfterDriverDoorMechanicalLock_Name", resourceCulture);

	internal static string codingDB_AfterLockingWithSmartKeyDisableUnlockingForAPeriodOfTime_Name => ResourceManager.GetString("codingDB_AfterLockingWithSmartKeyDisableUnlockingForAPeriodOfTime_Name", resourceCulture);

	internal static string codingDB_AircareSystemActivation_Description => ResourceManager.GetString("codingDB_AircareSystemActivation_Description", resourceCulture);

	internal static string codingDB_AircareSystemActivation_InnerDescription => ResourceManager.GetString("codingDB_AircareSystemActivation_InnerDescription", resourceCulture);

	internal static string codingDB_AircareSystemActivation_Name => ResourceManager.GetString("codingDB_AircareSystemActivation_Name", resourceCulture);

	internal static string codingDB_AirQualitySensorSensitivity_Name => ResourceManager.GetString("codingDB_AirQualitySensorSensitivity_Name", resourceCulture);

	internal static string codingDB_AlarmOnDoorOpeningWithIgnitionTurnedOn_Name => ResourceManager.GetString("codingDB_AlarmOnDoorOpeningWithIgnitionTurnedOn_Name", resourceCulture);

	internal static string codingDB_AllDoors_Name => ResourceManager.GetString("codingDB_AllDoors_Name", resourceCulture);

	internal static string codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_Description => ResourceManager.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_Description", resourceCulture);

	internal static string codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_InnerDescription => ResourceManager.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_InnerDescription", resourceCulture);

	internal static string codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_Name => ResourceManager.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_Name", resourceCulture);

	internal static string codingDB_AmbientColorsSetupDashboardAndMmiColors110_Description => ResourceManager.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors110_Description", resourceCulture);

	internal static string codingDB_AmbientColorsSetupDashboardAndMmiColors110_Name => ResourceManager.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors110_Name", resourceCulture);

	internal static string codingDB_AmbientColorsSetupDashboardAndMmiColors1130_Name => ResourceManager.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors1130_Name", resourceCulture);

	internal static string codingDB_AmbientColorsSetupDoorsColors110_Name => ResourceManager.GetString("codingDB_AmbientColorsSetupDoorsColors110_Name", resourceCulture);

	internal static string codingDB_AmbientColorsSetupDoorsColors1130_Name => ResourceManager.GetString("codingDB_AmbientColorsSetupDoorsColors1130_Name", resourceCulture);

	internal static string codingDB_AmbientLightColorSelection10DefaultColorsDashboardAndMultimedia_Name => ResourceManager.GetString("codingDB_AmbientLightColorSelection10DefaultColorsDashboardAndMultimedia_Name", resourceCulture);

	internal static string codingDB_AmbientLightColorSelection10DefaultColorsDoorsLights_Name => ResourceManager.GetString("codingDB_AmbientLightColorSelection10DefaultColorsDoorsLights_Name", resourceCulture);

	internal static string codingDB_AmbientLightColorSelection30ColorsAlternativeColorSetDashboardAndMultimediaSystem_Name => ResourceManager.GetString("codingDB_AmbientLightColorSelection30ColorsAlternativeColorSetDashboardAndMultimediaSystem_Name", resourceCulture);

	internal static string codingDB_AmbientLightColorSelection30ColorsAlternativeColorSetDoorsLights_Name => ResourceManager.GetString("codingDB_AmbientLightColorSelection30ColorsAlternativeColorSetDoorsLights_Name", resourceCulture);

	internal static string codingDB_AmbientLightColorSelection30ColorsDashboardAndMultimediaSystem_Name => ResourceManager.GetString("codingDB_AmbientLightColorSelection30ColorsDashboardAndMultimediaSystem_Name", resourceCulture);

	internal static string codingDB_AmbientLightColorSelection30ColorsDoorsLights_Name => ResourceManager.GetString("codingDB_AmbientLightColorSelection30ColorsDoorsLights_Name", resourceCulture);

	internal static string codingDB_AmRadio_Name => ResourceManager.GetString("codingDB_AmRadio_Name", resourceCulture);

	internal static string codingDB_AntiHumDieselGear4 => ResourceManager.GetString("codingDB_AntiHumDieselGear4", resourceCulture);

	internal static string codingDB_AntiHumDieselGear5 => ResourceManager.GetString("codingDB_AntiHumDieselGear5", resourceCulture);

	internal static string codingDB_AntiHumDieselGear6 => ResourceManager.GetString("codingDB_AntiHumDieselGear6", resourceCulture);

	internal static string codingDB_AntiHumDieselGear7 => ResourceManager.GetString("codingDB_AntiHumDieselGear7", resourceCulture);

	internal static string codingDB_AntiHumGasolineGear4 => ResourceManager.GetString("codingDB_AntiHumGasolineGear4", resourceCulture);

	internal static string codingDB_AntiHumGasolineGear5 => ResourceManager.GetString("codingDB_AntiHumGasolineGear5", resourceCulture);

	internal static string codingDB_AntiHumGasolineGear6 => ResourceManager.GetString("codingDB_AntiHumGasolineGear6", resourceCulture);

	internal static string codingDB_AntiHumGasolineGear7 => ResourceManager.GetString("codingDB_AntiHumGasolineGear7", resourceCulture);

	internal static string codingDB_AntiImpactDieselGear4 => ResourceManager.GetString("codingDB_AntiImpactDieselGear4", resourceCulture);

	internal static string codingDB_AntiImpactDieselGear5 => ResourceManager.GetString("codingDB_AntiImpactDieselGear5", resourceCulture);

	internal static string codingDB_AntiImpactDieselGear6 => ResourceManager.GetString("codingDB_AntiImpactDieselGear6", resourceCulture);

	internal static string codingDB_AntiImpactDieselGear7 => ResourceManager.GetString("codingDB_AntiImpactDieselGear7", resourceCulture);

	internal static string codingDB_AntiImpactGasolineGear4 => ResourceManager.GetString("codingDB_AntiImpactGasolineGear4", resourceCulture);

	internal static string codingDB_AntiImpactGasolineGear5 => ResourceManager.GetString("codingDB_AntiImpactGasolineGear5", resourceCulture);

	internal static string codingDB_AntiImpactGasolineGear6 => ResourceManager.GetString("codingDB_AntiImpactGasolineGear6", resourceCulture);

	internal static string codingDB_AntiImpactGasolineGear7 => ResourceManager.GetString("codingDB_AntiImpactGasolineGear7", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemActivation_InnerDescription => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemActivation_InnerDescription", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemActivation_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemActivation_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemAlarmSignalStyle_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemAlarmSignalStyle_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemCamperMode_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemCamperMode_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemDeactivateByOpeningDoorLock_Description => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemDeactivateByOpeningDoorLock_Description", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemDeactivateByOpeningDoorLock_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemDeactivateByOpeningDoorLock_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemDeactivateSensorsInHmi_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemDeactivateSensorsInHmi_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemDelayBeforeAlarmSystemActivatedAfterLockingCar_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemDelayBeforeAlarmSystemActivatedAfterLockingCar_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemDisableCabinAlarmSensorByDoubleClickOnLockButton_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemDisableCabinAlarmSensorByDoubleClickOnLockButton_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemMonitorInsideLockingLeaver_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemMonitorInsideLockingLeaver_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemPanicAlarmDelay_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemPanicAlarmDelay_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemParkingHeaterWebasto_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemParkingHeaterWebasto_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemRearWindowBreakSensor_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemRearWindowBreakSensor_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemSensorForInteriorMonitoring_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemSensorForInteriorMonitoring_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemSirenAlarms_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemSirenAlarms_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemSoundDevice => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemSoundDevice", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemSoundDevice_InnerDescription => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemSoundDevice_InnerDescription", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemTiltSensor_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemTiltSensor_Name", resourceCulture);

	internal static string codingDB_AntiTheftAlarmSystemUseSignalHornForAlarms_Name => ResourceManager.GetString("codingDB_AntiTheftAlarmSystemUseSignalHornForAlarms_Name", resourceCulture);

	internal static string codingDB_AsrSystemAdaptation_Name => ResourceManager.GetString("codingDB_AsrSystemAdaptation_Name", resourceCulture);

	internal static string codingDB_AutoLockDoorsAfterSpeedThresholdWasReached_Name => ResourceManager.GetString("codingDB_AutoLockDoorsAfterSpeedThresholdWasReached_Name", resourceCulture);

	internal static string codingDB_AutoLockDoorsWhenReachingCertainSpeed_Name => ResourceManager.GetString("codingDB_AutoLockDoorsWhenReachingCertainSpeed_Name", resourceCulture);

	internal static string codingDB_AutoLockDoorsWhenSelectorInDRPosition_Name => ResourceManager.GetString("codingDB_AutoLockDoorsWhenSelectorInDRPosition_Name", resourceCulture);

	internal static string codingDB_AutolockRearPartOfTheVehicle_Name => ResourceManager.GetString("codingDB_AutolockRearPartOfTheVehicle_Name", resourceCulture);

	internal static string codingDB_Automatic_Name => ResourceManager.GetString("codingDB_Automatic_Name", resourceCulture);

	internal static string codingDB_AutomaticActivationOfFrontWindshieldHeaterAtMaxDefrost_Name => ResourceManager.GetString("codingDB_AutomaticActivationOfFrontWindshieldHeaterAtMaxDefrost_Name", resourceCulture);

	internal static string codingDB_AutomaticallyCloseWindowsWhenRainy_Description => ResourceManager.GetString("codingDB_AutomaticallyCloseWindowsWhenRainy_Description", resourceCulture);

	internal static string codingDB_AutomaticallyCloseWindowsWhenRainy_Name => ResourceManager.GetString("codingDB_AutomaticallyCloseWindowsWhenRainy_Name", resourceCulture);

	internal static string codingDB_AutomaticallyIncreaseBlowerSpeedWhenFrontDefrosterIsOn_Name => ResourceManager.GetString("codingDB_AutomaticallyIncreaseBlowerSpeedWhenFrontDefrosterIsOn_Name", resourceCulture);

	internal static string codingDB_AutomaticallyLockCarDoorsWhenKeyIsOutsideOfTheCarAndAllDoorsAreClosed_Name => ResourceManager.GetString("codingDB_AutomaticallyLockCarDoorsWhenKeyIsOutsideOfTheCarAndAllDoorsAreClosed_Name", resourceCulture);

	internal static string codingDB_AutomaticallyLockDoorsAfterUnlockingWithWirelessKey_Name => ResourceManager.GetString("codingDB_AutomaticallyLockDoorsAfterUnlockingWithWirelessKey_Name", resourceCulture);

	internal static string codingDB_AutomaticallyTurnOnACWhenFrontDefrosterIsOn_Name => ResourceManager.GetString("codingDB_AutomaticallyTurnOnACWhenFrontDefrosterIsOn_Name", resourceCulture);

	internal static string codingDB_AutomaticallyTurnOnEscAfterReachingSpeed100KmH_Name => ResourceManager.GetString("codingDB_AutomaticallyTurnOnEscAfterReachingSpeed100KmH_Name", resourceCulture);

	internal static string codingDB_AutomaticallyTurnOnRecirculationWhenACIsOn_Name => ResourceManager.GetString("codingDB_AutomaticallyTurnOnRecirculationWhenACIsOn_Name", resourceCulture);

	internal static string codingDB_AutomaticDoorLockFunction_Name => ResourceManager.GetString("codingDB_AutomaticDoorLockFunction_Name", resourceCulture);

	internal static string codingDB_AutomaticDoorUnlockFunction_Name => ResourceManager.GetString("codingDB_AutomaticDoorUnlockFunction_Name", resourceCulture);

	internal static string codingDB_AutomaticDriveWheelHeater_2021Patch => ResourceManager.GetString("codingDB_AutomaticDriveWheelHeater_2021Patch", resourceCulture);

	internal static string codingDB_AutomaticDriveWheelHeater_Name => ResourceManager.GetString("codingDB_AutomaticDriveWheelHeater_Name", resourceCulture);

	internal static string codingDB_AutomaticDriveWheelHeater2021My_Description => ResourceManager.GetString("codingDB_AutomaticDriveWheelHeater2021My_Description", resourceCulture);

	internal static string codingDB_AutomaticHeadlightsActivationThreshold_Name => ResourceManager.GetString("codingDB_AutomaticHeadlightsActivationThreshold_Name", resourceCulture);

	internal static string codingDB_AutomaticHeadlightsActivationTime_Name => ResourceManager.GetString("codingDB_AutomaticHeadlightsActivationTime_Name", resourceCulture);

	internal static string codingDB_AutomaticTurnOnHeadlightsWhenWindshieldWipersAreOn_Name => ResourceManager.GetString("codingDB_AutomaticTurnOnHeadlightsWhenWindshieldWipersAreOn_Name", resourceCulture);

	internal static string codingDB_AutoUnlockDoors_Name => ResourceManager.GetString("codingDB_AutoUnlockDoors_Name", resourceCulture);

	internal static string codingDB_AutoUnlockDoorsWhenSelectorInParking_Name => ResourceManager.GetString("codingDB_AutoUnlockDoorsWhenSelectorInParking_Name", resourceCulture);

	internal static string codingDB_AutoUnlockDoorsWhenSelectorInPPosition_Name => ResourceManager.GetString("codingDB_AutoUnlockDoorsWhenSelectorInPPosition_Name", resourceCulture);

	internal static string codingDB_AuxHeaterEngineTemperaturePriority_Name => ResourceManager.GetString("codingDB_AuxHeaterEngineTemperaturePriority_Name", resourceCulture);

	internal static string codingDB_AuxInActivation_Name => ResourceManager.GetString("codingDB_AuxInActivation_Name", resourceCulture);

	internal static string codingDB_AuxInputActivation_Name => ResourceManager.GetString("codingDB_AuxInputActivation_Name", resourceCulture);

	internal static string codingDB_BatteryCapacityAh_Name => ResourceManager.GetString("codingDB_BatteryCapacityAh_Name", resourceCulture);

	internal static string codingDB_BatteryManufacturer_InnerDescription => ResourceManager.GetString("codingDB_BatteryManufacturer_InnerDescription", resourceCulture);

	internal static string codingDB_BatteryManufacturer_Name => ResourceManager.GetString("codingDB_BatteryManufacturer_Name", resourceCulture);

	internal static string codingDB_BatterySerialNumber_InnerDescription => ResourceManager.GetString("codingDB_BatterySerialNumber_InnerDescription", resourceCulture);

	internal static string codingDB_BatterySerialNumber_Name => ResourceManager.GetString("codingDB_BatterySerialNumber_Name", resourceCulture);

	internal static string codingDB_BatteryTechnology_Name => ResourceManager.GetString("codingDB_BatteryTechnology_Name", resourceCulture);

	internal static string codingDB_BlinkEngineStartStopButton_Name => ResourceManager.GetString("codingDB_BlinkEngineStartStopButton_Name", resourceCulture);

	internal static string codingDB_BlinkTurnSignalsWhenLockingUnlockingWithRemote_Name => ResourceManager.GetString("codingDB_BlinkTurnSignalsWhenLockingUnlockingWithRemote_Name", resourceCulture);

	internal static string codingDB_BlockDpfRegenerationsDieselOnly_Description => ResourceManager.GetString("codingDB_BlockDpfRegenerationsDieselOnly_Description", resourceCulture);

	internal static string codingDB_BlockDpfRegenerationsDieselOnly_Name => ResourceManager.GetString("codingDB_BlockDpfRegenerationsDieselOnly_Name", resourceCulture);

	internal static string codingDB_BlowerAdjustmentInAutoMode_Name => ResourceManager.GetString("codingDB_BlowerAdjustmentInAutoMode_Name", resourceCulture);

	internal static string codingDB_BrakeBoosterAdaptation_Description => ResourceManager.GetString("codingDB_BrakeBoosterAdaptation_Description", resourceCulture);

	internal static string codingDB_BrakeBoosterAdaptation_Name => ResourceManager.GetString("codingDB_BrakeBoosterAdaptation_Name", resourceCulture);

	internal static string codingDB_BrakeBoosterLevel_Description => ResourceManager.GetString("codingDB_BrakeBoosterLevel_Description", resourceCulture);

	internal static string codingDB_BrakeBoosterLevel_Name => ResourceManager.GetString("codingDB_BrakeBoosterLevel_Name", resourceCulture);

	internal static string codingDB_BrakeDiscDrying_Description => ResourceManager.GetString("codingDB_BrakeDiscDrying_Description", resourceCulture);

	internal static string codingDB_BrakeDiscDrying_Name => ResourceManager.GetString("codingDB_BrakeDiscDrying_Name", resourceCulture);

	internal static string codingDB_BrakeDiskDrying_Description => ResourceManager.GetString("codingDB_BrakeDiskDrying_Description", resourceCulture);

	internal static string codingDB_BrakeDiskDrying_Name => ResourceManager.GetString("codingDB_BrakeDiskDrying_Name", resourceCulture);

	internal static string codingDB_CdRipping_Description => ResourceManager.GetString("codingDB_CdRipping_Description", resourceCulture);

	internal static string codingDB_CdRipping_Name => ResourceManager.GetString("codingDB_CdRipping_Name", resourceCulture);

	internal static string codingDB_CentralConsoleLights_InnerDescription => ResourceManager.GetString("codingDB_CentralConsoleLights_InnerDescription", resourceCulture);

	internal static string codingDB_CentralConsoleLights_Name => ResourceManager.GetString("codingDB_CentralConsoleLights_Name", resourceCulture);

	internal static string codingDB_ChangeAcousticSystemCodingPresetMib2_Description => ResourceManager.GetString("codingDB_ChangeAcousticSystemCodingPresetMib2_Description", resourceCulture);

	internal static string codingDB_ChangeAcousticSystemCodingPresetMib2_Name => ResourceManager.GetString("codingDB_ChangeAcousticSystemCodingPresetMib2_Name", resourceCulture);

	internal static string codingDB_ChangeAcousticSystemCodingPresetMib3_Description => ResourceManager.GetString("codingDB_ChangeAcousticSystemCodingPresetMib3_Description", resourceCulture);

	internal static string codingDB_ChangeAcousticSystemCodingPresetMib3_InnerDescription => ResourceManager.GetString("codingDB_ChangeAcousticSystemCodingPresetMib3_InnerDescription", resourceCulture);

	internal static string codingDB_ChangeAcousticSystemCodingPresetMib3_Name => ResourceManager.GetString("codingDB_ChangeAcousticSystemCodingPresetMib3_Name", resourceCulture);

	internal static string codingDB_ClearDtcInAllUnits_Name => ResourceManager.GetString("codingDB_ClearDtcInAllUnits_Name", resourceCulture);

	internal static string codingDB_CloseMirrorsByHoldingDoorKeylessSensor_Name => ResourceManager.GetString("codingDB_CloseMirrorsByHoldingDoorKeylessSensor_Name", resourceCulture);

	internal static string codingDB_ClosePassengerSideWindowUsingSingleButtonPress_Name => ResourceManager.GetString("codingDB_ClosePassengerSideWindowUsingSingleButtonPress_Name", resourceCulture);

	internal static string codingDB_ClosePassengerSideWindowUsingSingleButtonPressFromDriversSwitch_Name => ResourceManager.GetString("codingDB_ClosePassengerSideWindowUsingSingleButtonPressFromDriversSwitch_Name", resourceCulture);

	internal static string codingDB_CloseRearLeftWindowUsingSingleButtonPress_Name => ResourceManager.GetString("codingDB_CloseRearLeftWindowUsingSingleButtonPress_Name", resourceCulture);

	internal static string codingDB_CloseRearLeftWindowUsingSingleButtonPressFromDriversSwitch_Name => ResourceManager.GetString("codingDB_CloseRearLeftWindowUsingSingleButtonPressFromDriversSwitch_Name", resourceCulture);

	internal static string codingDB_CloseRearRightWindowUsingSingleButtonPress_Name => ResourceManager.GetString("codingDB_CloseRearRightWindowUsingSingleButtonPress_Name", resourceCulture);

	internal static string codingDB_CloseRearRightWindowUsingSingleButtonPressFromDriversSwitch_Name => ResourceManager.GetString("codingDB_CloseRearRightWindowUsingSingleButtonPressFromDriversSwitch_Name", resourceCulture);

	internal static string codingDB_CloseWindowsUsingLongPressOnRemoteKey_Name => ResourceManager.GetString("codingDB_CloseWindowsUsingLongPressOnRemoteKey_Name", resourceCulture);

	internal static string codingDB_ComfortEntryDriverSeat_Name => ResourceManager.GetString("codingDB_ComfortEntryDriverSeat_Name", resourceCulture);

	internal static string codingDB_ComfortEntryPassengerSeat_Name => ResourceManager.GetString("codingDB_ComfortEntryPassengerSeat_Name", resourceCulture);

	internal static string codingDB_ComfortFrontAxlePressureX10Kpa_Description => ResourceManager.GetString("codingDB_ComfortFrontAxlePressureX10Kpa_Description", resourceCulture);

	internal static string codingDB_ComfortFrontAxlePressureX10Kpa_InnerDescription => ResourceManager.GetString("codingDB_ComfortFrontAxlePressureX10Kpa_InnerDescription", resourceCulture);

	internal static string codingDB_ComfortFrontAxlePressureX10Kpa_Name => ResourceManager.GetString("codingDB_ComfortFrontAxlePressureX10Kpa_Name", resourceCulture);

	internal static string codingDB_ComfortRearAxlePressureX10Kpa_Description => ResourceManager.GetString("codingDB_ComfortRearAxlePressureX10Kpa_Description", resourceCulture);

	internal static string codingDB_ComfortRearAxlePressureX10Kpa_InnerDescription => ResourceManager.GetString("codingDB_ComfortRearAxlePressureX10Kpa_InnerDescription", resourceCulture);

	internal static string codingDB_ComfortRearAxlePressureX10Kpa_Name => ResourceManager.GetString("codingDB_ComfortRearAxlePressureX10Kpa_Name", resourceCulture);

	internal static string codingDB_ComingHomeActivationAutomaticManual_Name => ResourceManager.GetString("codingDB_ComingHomeActivationAutomaticManual_Name", resourceCulture);

	internal static string codingDB_ComingHomeAutomaticActivationTrigger_Name => ResourceManager.GetString("codingDB_ComingHomeAutomaticActivationTrigger_Name", resourceCulture);

	internal static string codingDB_ComingHomeDuration_Name => ResourceManager.GetString("codingDB_ComingHomeDuration_Name", resourceCulture);

	internal static string codingDB_ComingHomeDurationS_Name => ResourceManager.GetString("codingDB_ComingHomeDurationS_Name", resourceCulture);

	internal static string codingDB_ComingHomeLeavingHomeLights_Name => ResourceManager.GetString("codingDB_ComingHomeLeavingHomeLights_Name", resourceCulture);

	internal static string codingDB_Confirm_Name => ResourceManager.GetString("codingDB_Confirm_Name", resourceCulture);

	internal static string codingDB_ConfirmationOfInstallationChanges_Description => ResourceManager.GetString("codingDB_ConfirmationOfInstallationChanges_Description", resourceCulture);

	internal static string codingDB_ConfirmationOfInstallationChanges_Name => ResourceManager.GetString("codingDB_ConfirmationOfInstallationChanges_Name", resourceCulture);

	internal static string codingDB_ConfirmationSoundWhenLockingAndUnlockingCentralLock_Name => ResourceManager.GetString("codingDB_ConfirmationSoundWhenLockingAndUnlockingCentralLock_Name", resourceCulture);

	internal static string codingDB_CornerBrakeControl_Name => ResourceManager.GetString("codingDB_CornerBrakeControl_Name", resourceCulture);

	internal static string codingDB_CornerFunctionActivation_Description => ResourceManager.GetString("codingDB_CornerFunctionActivation_Description", resourceCulture);

	internal static string codingDB_CornerFunctionActivation_InnerDescription => ResourceManager.GetString("codingDB_CornerFunctionActivation_InnerDescription", resourceCulture);

	internal static string codingDB_CornerFunctionActivation_Name => ResourceManager.GetString("codingDB_CornerFunctionActivation_Name", resourceCulture);

	internal static string codingDB_CornerFunctionRegulation_Description => ResourceManager.GetString("codingDB_CornerFunctionRegulation_Description", resourceCulture);

	internal static string codingDB_CornerFunctionRegulation_Name => ResourceManager.GetString("codingDB_CornerFunctionRegulation_Name", resourceCulture);

	internal static string codingDB_CornerFunctionUpperSpeedThreshold_Description => ResourceManager.GetString("codingDB_CornerFunctionUpperSpeedThreshold_Description", resourceCulture);

	internal static string codingDB_CornerFunctionUpperSpeedThreshold_Name => ResourceManager.GetString("codingDB_CornerFunctionUpperSpeedThreshold_Name", resourceCulture);

	internal static string codingDB_CruiseControlActivation_Description => ResourceManager.GetString("codingDB_CruiseControlActivation_Description", resourceCulture);

	internal static string codingDB_CruiseControlActivation_InnerDescription => ResourceManager.GetString("codingDB_CruiseControlActivation_InnerDescription", resourceCulture);

	internal static string codingDB_CruiseControlActivation_Title => ResourceManager.GetString("codingDB_CruiseControlActivation_Title", resourceCulture);

	internal static string codingDB_DashboardDialLightsAlwaysOn_Name => ResourceManager.GetString("codingDB_DashboardDialLightsAlwaysOn_Name", resourceCulture);

	internal static string codingDB_DashboardLanguage => ResourceManager.GetString("codingDB_DashboardLanguage", resourceCulture);

	internal static string codingDB_DashboardLcdDisplayBackgroundStyle_Name => ResourceManager.GetString("codingDB_DashboardLcdDisplayBackgroundStyle_Name", resourceCulture);

	internal static string codingDB_DashboardLightsDimmingSensivity_Name => ResourceManager.GetString("codingDB_DashboardLightsDimmingSensivity_Name", resourceCulture);

	internal static string codingDB_DashboardLightsRestoringSensivity_Name => ResourceManager.GetString("codingDB_DashboardLightsRestoringSensivity_Name", resourceCulture);

	internal static string codingDB_DashboardParkingSensorDisplayMode_Name => ResourceManager.GetString("codingDB_DashboardParkingSensorDisplayMode_Name", resourceCulture);

	internal static string codingDB_DashboardPointersLightsAlwaysOn_Name => ResourceManager.GetString("codingDB_DashboardPointersLightsAlwaysOn_Name", resourceCulture);

	internal static string codingDB_DashboardSportViewCombination_Description => ResourceManager.GetString("codingDB_DashboardSportViewCombination_Description", resourceCulture);

	internal static string codingDB_DashboardSportViewCombination_Name => ResourceManager.GetString("codingDB_DashboardSportViewCombination_Name", resourceCulture);

	internal static string codingDB_DeactivateSpeakersLightDriverSide_Name => ResourceManager.GetString("codingDB_DeactivateSpeakersLightDriverSide_Name", resourceCulture);

	internal static string codingDB_DeactivateSpeakersLightPassengerSide_Name => ResourceManager.GetString("codingDB_DeactivateSpeakersLightPassengerSide_Name", resourceCulture);

	internal static string codingDB_Decelerate_Name => ResourceManager.GetString("codingDB_Decelerate_Name", resourceCulture);

	internal static string codingDB_DigitalLcdDashboardConfigurationMenuInMultimediaSystem_InnerDescription => ResourceManager.GetString("codingDB_DigitalLcdDashboardConfigurationMenuInMultimediaSystem_InnerDescription", resourceCulture);

	internal static string codingDB_DigitalLcdDashboardConfigurationMenuInMultimediaSystem_Name => ResourceManager.GetString("codingDB_DigitalLcdDashboardConfigurationMenuInMultimediaSystem_Name", resourceCulture);

	internal static string codingDB_DisableAmRadio_Name => ResourceManager.GetString("codingDB_DisableAmRadio_Name", resourceCulture);

	internal static string codingDB_DisableDirectTpmsSystem_Description => ResourceManager.GetString("codingDB_DisableDirectTpmsSystem_Description", resourceCulture);

	internal static string codingDB_DisableDirectTpmsSystem_InnerDescription => ResourceManager.GetString("codingDB_DisableDirectTpmsSystem_InnerDescription", resourceCulture);

	internal static string codingDB_DisableDirectTpmsSystem_Name => ResourceManager.GetString("codingDB_DisableDirectTpmsSystem_Name", resourceCulture);

	internal static string codingDB_DisableRecirculationWhenIgnitionTurnedOff_Name => ResourceManager.GetString("codingDB_DisableRecirculationWhenIgnitionTurnedOff_Name", resourceCulture);

	internal static string codingDB_DisableTurnOnLightsWarning_Name => ResourceManager.GetString("codingDB_DisableTurnOnLightsWarning_Name", resourceCulture);

	internal static string codingDB_Discontinuous_Name => ResourceManager.GetString("codingDB_Discontinuous_Name", resourceCulture);

	internal static string codingDB_DisplayBlowerFanSpeedInAutoMode_Name => ResourceManager.GetString("codingDB_DisplayBlowerFanSpeedInAutoMode_Name", resourceCulture);

	internal static string codingDB_DisplayCallPicturesAlbumCoversAndRadiostationsArtOnActiveInfoDisplayAid_Name => ResourceManager.GetString("codingDB_DisplayCallPicturesAlbumCoversAndRadiostationsArtOnActiveInfoDisplayAid_Name", resourceCulture);

	internal static string codingDB_DisplayCompassOnDashboard => ResourceManager.GetString("codingDB_DisplayCompassOnDashboard", resourceCulture);

	internal static string codingDB_DisplayCompassPosition => ResourceManager.GetString("codingDB_DisplayCompassPosition", resourceCulture);

	internal static string codingDB_DisplayDrivingSchoolModeInMmi_Name => ResourceManager.GetString("codingDB_DisplayDrivingSchoolModeInMmi_Name", resourceCulture);

	internal static string codingDB_DisplayOdometerAfterIgnitionWasTurnedOff_Name => ResourceManager.GetString("codingDB_DisplayOdometerAfterIgnitionWasTurnedOff_Name", resourceCulture);

	internal static string codingDB_DisplayOilLevelInMultimediaSystem_Name => ResourceManager.GetString("codingDB_DisplayOilLevelInMultimediaSystem_Name", resourceCulture);

	internal static string codingDB_DisplayOilTemperature_Name => ResourceManager.GetString("codingDB_DisplayOilTemperature_Name", resourceCulture);

	internal static string codingDB_DisplayOilTemperatureVar2_Name => ResourceManager.GetString("codingDB_DisplayOilTemperatureVar2_Name", resourceCulture);

	internal static string codingDB_DisplayStateOfChargeSoc_Description => ResourceManager.GetString("codingDB_DisplayStateOfChargeSoc_Description", resourceCulture);

	internal static string codingDB_DisplayStateOfChargeSoc_InnerDescription => ResourceManager.GetString("codingDB_DisplayStateOfChargeSoc_InnerDescription", resourceCulture);

	internal static string codingDB_DisplayStateOfChargeSoc_Name => ResourceManager.GetString("codingDB_DisplayStateOfChargeSoc_Name", resourceCulture);

	internal static string codingDB_DistanceLeftForDeactivationOfTransportModePowerSavingMode_InnerDescription => ResourceManager.GetString("codingDB_DistanceLeftForDeactivationOfTransportModePowerSavingMode_InnerDescription", resourceCulture);

	internal static string codingDB_DistanceLeftForDeactivationOfTransportModePowerSavingMode_Name => ResourceManager.GetString("codingDB_DistanceLeftForDeactivationOfTransportModePowerSavingMode_Name", resourceCulture);

	internal static string codingDB_DistanceSinceLastMileageDependentInspectionKm_Name => ResourceManager.GetString("codingDB_DistanceSinceLastMileageDependentInspectionKm_Name", resourceCulture);

	internal static string codingDB_DistanceSinceLastServiceKm_Description => ResourceManager.GetString("codingDB_DistanceSinceLastServiceKm_Description", resourceCulture);

	internal static string codingDB_DistanceSinceLastServiceKm_Name => ResourceManager.GetString("codingDB_DistanceSinceLastServiceKm_Name", resourceCulture);

	internal static string codingDB_DoorHandleLightsAndCenterConsoleLightsBrighterWhenSelectorInPPositionDimWhileInDRPosition_Name => ResourceManager.GetString("codingDB_DoorHandleLightsAndCenterConsoleLightsBrighterWhenSelectorInPPositionDimWhileInDRPosition_Name", resourceCulture);

	internal static string codingDB_DoorKnobLightDimmingWhenSelectorInDR => ResourceManager.GetString("codingDB_DoorKnobLightDimmingWhenSelectorInDR", resourceCulture);

	internal static string codingDB_DoorsOnOneSide_Name => ResourceManager.GetString("codingDB_DoorsOnOneSide_Name", resourceCulture);

	internal static string codingDB_DpfServiceRegenerationWhileDriving_InnerDescription => ResourceManager.GetString("codingDB_DpfServiceRegenerationWhileDriving_InnerDescription", resourceCulture);

	internal static string codingDB_DpfServiceRegenerationWhileDriving_Name => ResourceManager.GetString("codingDB_DpfServiceRegenerationWhileDriving_Name", resourceCulture);

	internal static string codingDB_DpfServiceRegenerationWhileStanding_InnerDescription => ResourceManager.GetString("codingDB_DpfServiceRegenerationWhileStanding_InnerDescription", resourceCulture);

	internal static string codingDB_DpfServiceRegenerationWhileStanding_Name => ResourceManager.GetString("codingDB_DpfServiceRegenerationWhileStanding_Name", resourceCulture);

	internal static string codingDB_DriverDoorComfortClosingAndOpening_Description => ResourceManager.GetString("codingDB_DriverDoorComfortClosingAndOpening_Description", resourceCulture);

	internal static string codingDB_DriverDoorComfortClosingAndOpening_Name => ResourceManager.GetString("codingDB_DriverDoorComfortClosingAndOpening_Name", resourceCulture);

	internal static string codingDB_DriverDoorOnly_Name => ResourceManager.GetString("codingDB_DriverDoorOnly_Name", resourceCulture);

	internal static string codingDB_DriverDoorOpened_Name => ResourceManager.GetString("codingDB_DriverDoorOpened_Name", resourceCulture);

	internal static string codingDB_DriverDoorPowerWindowShutOffDelayAfterIgnitionWasTurnedOffSeconds_Description => ResourceManager.GetString("codingDB_DriverDoorPowerWindowShutOffDelayAfterIgnitionWasTurnedOffSeconds_Description", resourceCulture);

	internal static string codingDB_DriverDoorPowerWindowShutOffDelayAfterIgnitionWasTurnedOffSeconds_Name => ResourceManager.GetString("codingDB_DriverDoorPowerWindowShutOffDelayAfterIgnitionWasTurnedOffSeconds_Name", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel1HighThreshold_Description => ResourceManager.GetString("codingDB_DriverSeatFanLevel1HighThreshold_Description", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel1HighThreshold_Name => ResourceManager.GetString("codingDB_DriverSeatFanLevel1HighThreshold_Name", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel1LowThreshold_Description => ResourceManager.GetString("codingDB_DriverSeatFanLevel1LowThreshold_Description", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel1LowThreshold_Name => ResourceManager.GetString("codingDB_DriverSeatFanLevel1LowThreshold_Name", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel2HighThreshold_Description => ResourceManager.GetString("codingDB_DriverSeatFanLevel2HighThreshold_Description", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel2HighThreshold_Name => ResourceManager.GetString("codingDB_DriverSeatFanLevel2HighThreshold_Name", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel2LowThreshold_Description => ResourceManager.GetString("codingDB_DriverSeatFanLevel2LowThreshold_Description", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel2LowThreshold_Name => ResourceManager.GetString("codingDB_DriverSeatFanLevel2LowThreshold_Name", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel3HighThreshold_Description => ResourceManager.GetString("codingDB_DriverSeatFanLevel3HighThreshold_Description", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel3HighThreshold_Name => ResourceManager.GetString("codingDB_DriverSeatFanLevel3HighThreshold_Name", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel3LowThreshold_Description => ResourceManager.GetString("codingDB_DriverSeatFanLevel3LowThreshold_Description", resourceCulture);

	internal static string codingDB_DriverSeatFanLevel3LowThreshold_Name => ResourceManager.GetString("codingDB_DriverSeatFanLevel3LowThreshold_Name", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel1HighTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_DriverSeatHeatLevel1HighTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel1HighTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_DriverSeatHeatLevel1HighTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel1LowTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_DriverSeatHeatLevel1LowTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel1LowTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_DriverSeatHeatLevel1LowTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel2HighTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_DriverSeatHeatLevel2HighTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel2HighTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_DriverSeatHeatLevel2HighTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel2LowTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_DriverSeatHeatLevel2LowTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel2LowTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_DriverSeatHeatLevel2LowTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel3HighTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_DriverSeatHeatLevel3HighTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel3HighTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_DriverSeatHeatLevel3HighTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel3LowTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_DriverSeatHeatLevel3LowTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_DriverSeatHeatLevel3LowTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_DriverSeatHeatLevel3LowTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_DrivingLightsByDay_Description => ResourceManager.GetString("codingDB_DrivingLightsByDay_Description", resourceCulture);

	internal static string codingDB_DrivingLightsByDay_Title => ResourceManager.GetString("codingDB_DrivingLightsByDay_Title", resourceCulture);

	internal static string codingDB_DrivingProfile01AmbientColorAssignment_Description => ResourceManager.GetString("codingDB_DrivingProfile01AmbientColorAssignment_Description", resourceCulture);

	internal static string codingDB_DrivingProfile01AmbientColorAssignment_Name => ResourceManager.GetString("codingDB_DrivingProfile01AmbientColorAssignment_Name", resourceCulture);

	internal static string codingDB_DrivingProfile02AmbientColorAssignmentNormal_Description => ResourceManager.GetString("codingDB_DrivingProfile02AmbientColorAssignmentNormal_Description", resourceCulture);

	internal static string codingDB_DrivingProfile02AmbientColorAssignmentNormal_Name => ResourceManager.GetString("codingDB_DrivingProfile02AmbientColorAssignmentNormal_Name", resourceCulture);

	internal static string codingDB_DrivingProfile03AmbientColorAssignmentSport_Description => ResourceManager.GetString("codingDB_DrivingProfile03AmbientColorAssignmentSport_Description", resourceCulture);

	internal static string codingDB_DrivingProfile03AmbientColorAssignmentSport_Name => ResourceManager.GetString("codingDB_DrivingProfile03AmbientColorAssignmentSport_Name", resourceCulture);

	internal static string codingDB_DrivingProfile04AmbientColorAssignmentOffRoad_Description => ResourceManager.GetString("codingDB_DrivingProfile04AmbientColorAssignmentOffRoad_Description", resourceCulture);

	internal static string codingDB_DrivingProfile04AmbientColorAssignmentOffRoad_Name => ResourceManager.GetString("codingDB_DrivingProfile04AmbientColorAssignmentOffRoad_Name", resourceCulture);

	internal static string codingDB_DrivingProfile05AmbientColorAssignmentEco_Description => ResourceManager.GetString("codingDB_DrivingProfile05AmbientColorAssignmentEco_Description", resourceCulture);

	internal static string codingDB_DrivingProfile05AmbientColorAssignmentEco_Name => ResourceManager.GetString("codingDB_DrivingProfile05AmbientColorAssignmentEco_Name", resourceCulture);

	internal static string codingDB_DrivingProfile06AmbientColorAssignment_Description => ResourceManager.GetString("codingDB_DrivingProfile06AmbientColorAssignment_Description", resourceCulture);

	internal static string codingDB_DrivingProfile06AmbientColorAssignment_Name => ResourceManager.GetString("codingDB_DrivingProfile06AmbientColorAssignment_Name", resourceCulture);

	internal static string codingDB_DrivingProfile07AmbientColorAssignmentIndividual_Description => ResourceManager.GetString("codingDB_DrivingProfile07AmbientColorAssignmentIndividual_Description", resourceCulture);

	internal static string codingDB_DrivingProfile07AmbientColorAssignmentIndividual_Name => ResourceManager.GetString("codingDB_DrivingProfile07AmbientColorAssignmentIndividual_Name", resourceCulture);

	internal static string codingDB_DrivingProfile08AmbientColorAssignment_Description => ResourceManager.GetString("codingDB_DrivingProfile08AmbientColorAssignment_Description", resourceCulture);

	internal static string codingDB_DrivingProfile08AmbientColorAssignment_Name => ResourceManager.GetString("codingDB_DrivingProfile08AmbientColorAssignment_Name", resourceCulture);

	internal static string codingDB_DrivingProfile09AmbientColorAssignment_Description => ResourceManager.GetString("codingDB_DrivingProfile09AmbientColorAssignment_Description", resourceCulture);

	internal static string codingDB_DrivingProfile09AmbientColorAssignment_Name => ResourceManager.GetString("codingDB_DrivingProfile09AmbientColorAssignment_Name", resourceCulture);

	internal static string codingDB_DrivingProfile0AmbientColorAssignmentCarOff_Description => ResourceManager.GetString("codingDB_DrivingProfile0AmbientColorAssignmentCarOff_Description", resourceCulture);

	internal static string codingDB_DrivingProfile0AmbientColorAssignmentCarOff_Name => ResourceManager.GetString("codingDB_DrivingProfile0AmbientColorAssignmentCarOff_Name", resourceCulture);

	internal static string codingDB_DrivingProfile10AmbientColorAssignmentSnow_Description => ResourceManager.GetString("codingDB_DrivingProfile10AmbientColorAssignmentSnow_Description", resourceCulture);

	internal static string codingDB_DrivingProfile10AmbientColorAssignmentSnow_Name => ResourceManager.GetString("codingDB_DrivingProfile10AmbientColorAssignmentSnow_Name", resourceCulture);

	internal static string codingDB_DrivingProfile11AmbientColorAssignmentIndividualOffRoad_Description => ResourceManager.GetString("codingDB_DrivingProfile11AmbientColorAssignmentIndividualOffRoad_Description", resourceCulture);

	internal static string codingDB_DrivingProfile11AmbientColorAssignmentIndividualOffRoad_Name => ResourceManager.GetString("codingDB_DrivingProfile11AmbientColorAssignmentIndividualOffRoad_Name", resourceCulture);

	internal static string codingDB_DrivingProfile12AmbientColorAssignment_Description => ResourceManager.GetString("codingDB_DrivingProfile12AmbientColorAssignment_Description", resourceCulture);

	internal static string codingDB_DrivingProfile12AmbientColorAssignment_Name => ResourceManager.GetString("codingDB_DrivingProfile12AmbientColorAssignment_Name", resourceCulture);

	internal static string codingDB_DrivingProfile13AmbientColorAssignment_Description => ResourceManager.GetString("codingDB_DrivingProfile13AmbientColorAssignment_Description", resourceCulture);

	internal static string codingDB_DrivingProfile13AmbientColorAssignment_Name => ResourceManager.GetString("codingDB_DrivingProfile13AmbientColorAssignment_Name", resourceCulture);

	internal static string codingDB_DrivingProfile14AmbientColorAssignment_Description => ResourceManager.GetString("codingDB_DrivingProfile14AmbientColorAssignment_Description", resourceCulture);

	internal static string codingDB_DrivingProfile14AmbientColorAssignment_Name => ResourceManager.GetString("codingDB_DrivingProfile14AmbientColorAssignment_Name", resourceCulture);

	internal static string codingDB_DrivingProfile15AmbientColorAssignment_Description => ResourceManager.GetString("codingDB_DrivingProfile15AmbientColorAssignment_Description", resourceCulture);

	internal static string codingDB_DrivingProfile15AmbientColorAssignment_Name => ResourceManager.GetString("codingDB_DrivingProfile15AmbientColorAssignment_Name", resourceCulture);

	internal static string codingDB_DrlDimmingFrontDaytimeRunningLightsWhenTurnLightsActiveAudiStyle_Name => ResourceManager.GetString("codingDB_DrlDimmingFrontDaytimeRunningLightsWhenTurnLightsActiveAudiStyle_Name", resourceCulture);

	internal static string codingDB_DrlDrlMenuItemInMultimediaSystemMmi_Name => ResourceManager.GetString("codingDB_DrlDrlMenuItemInMultimediaSystemMmi_Name", resourceCulture);

	internal static string codingDB_DrlMenuInMmi_Name => ResourceManager.GetString("codingDB_DrlMenuInMmi_Name", resourceCulture);

	internal static string codingDB_DrlReduceBrightnessWhenActiveInDrlSidelightsMode_Name => ResourceManager.GetString("codingDB_DrlReduceBrightnessWhenActiveInDrlSidelightsMode_Name", resourceCulture);

	internal static string codingDB_DrlSmoothTurnOnDrlAfterTurnSignalWasTurnedOffCompatibilitySkodaSuperbMk3_Name => ResourceManager.GetString("codingDB_DrlSmoothTurnOnDrlAfterTurnSignalWasTurnedOffCompatibilitySkodaSuperbMk3_Name", resourceCulture);

	internal static string codingDB_DrlTurnOffDrlWhenParkingBrakeActivated_Name => ResourceManager.GetString("codingDB_DrlTurnOffDrlWhenParkingBrakeActivated_Name", resourceCulture);

	internal static string codingDB_DrlTurnOffWhenLightSwitchInOffPosition_Name => ResourceManager.GetString("codingDB_DrlTurnOffWhenLightSwitchInOffPosition_Name", resourceCulture);

	internal static string codingDB_DrlWinkWithTurnLights_InnerDescription => ResourceManager.GetString("codingDB_DrlWinkWithTurnLights_InnerDescription", resourceCulture);

	internal static string codingDB_DrlWinkWithTurnLights_Name => ResourceManager.GetString("codingDB_DrlWinkWithTurnLights_Name", resourceCulture);

	internal static string codingDB_DsgAdaptationDq200Dq250Dq500_InnerDescription => ResourceManager.GetString("codingDB_DsgAdaptationDq200Dq250Dq500_InnerDescription", resourceCulture);

	internal static string codingDB_DsgAdaptationDq200Dq250Dq500_Name => ResourceManager.GetString("codingDB_DsgAdaptationDq200Dq250Dq500_Name", resourceCulture);

	internal static string codingDB_DtcClearInMostOfUnits_Description => ResourceManager.GetString("codingDB_DtcClearInMostOfUnits_Description", resourceCulture);

	internal static string codingDB_DtcClearInMostOfUnits_InnerDescription => ResourceManager.GetString("codingDB_DtcClearInMostOfUnits_InnerDescription", resourceCulture);

	internal static string codingDB_DtcClearInMostOfUnits_Name => ResourceManager.GetString("codingDB_DtcClearInMostOfUnits_Name", resourceCulture);

	internal static string codingDB_DynamicLightAssistForCamera3Q0_Name => ResourceManager.GetString("codingDB_DynamicLightAssistForCamera3Q0_Name", resourceCulture);

	internal static string codingDB_DynamicStartingAssist_Description => ResourceManager.GetString("codingDB_DynamicStartingAssist_Description", resourceCulture);

	internal static string codingDB_DynamicStartingAssist_Name => ResourceManager.GetString("codingDB_DynamicStartingAssist_Name", resourceCulture);

	internal static string codingDB_EasyEntry_Name => ResourceManager.GetString("codingDB_EasyEntry_Name", resourceCulture);

	internal static string codingDB_EcoDriveIndicatorLight_Name => ResourceManager.GetString("codingDB_EcoDriveIndicatorLight_Name", resourceCulture);

	internal static string codingDB_EcoDriveIndicatorZone_Name => ResourceManager.GetString("codingDB_EcoDriveIndicatorZone_Name", resourceCulture);

	internal static string codingDB_EcoDrivingStatisticsDisplayGreenBlueMenu_Name => ResourceManager.GetString("codingDB_EcoDrivingStatisticsDisplayGreenBlueMenu_Name", resourceCulture);

	internal static string codingDB_EdsSystemSettings_Name => ResourceManager.GetString("codingDB_EdsSystemSettings_Name", resourceCulture);

	internal static string codingDB_ElectricParkingBrakeServiceRoutines_InnerDescription => ResourceManager.GetString("codingDB_ElectricParkingBrakeServiceRoutines_InnerDescription", resourceCulture);

	internal static string codingDB_ElectricParkingBrakeServiceRoutines_Name => ResourceManager.GetString("codingDB_ElectricParkingBrakeServiceRoutines_Name", resourceCulture);

	internal static string codingDB_ElectronicDifferentialLock_Description => ResourceManager.GetString("codingDB_ElectronicDifferentialLock_Description", resourceCulture);

	internal static string codingDB_ElectronicDifferentialLock_Name => ResourceManager.GetString("codingDB_ElectronicDifferentialLock_Name", resourceCulture);

	internal static string codingDB_EmergencyAssist_Description => ResourceManager.GetString("codingDB_EmergencyAssist_Description", resourceCulture);

	internal static string codingDB_EmergencyAssist_InnerDescription => ResourceManager.GetString("codingDB_EmergencyAssist_InnerDescription", resourceCulture);

	internal static string codingDB_EmergencyAssist_Name => ResourceManager.GetString("codingDB_EmergencyAssist_Name", resourceCulture);

	internal static string codingDB_EmergencyBrakingBlinkWithBrakeLights_Name => ResourceManager.GetString("codingDB_EmergencyBrakingBlinkWithBrakeLights_Name", resourceCulture);

	internal static string codingDB_EmergencyBrakingBlinkWithBrakeLightsPhase2_Name => ResourceManager.GetString("codingDB_EmergencyBrakingBlinkWithBrakeLightsPhase2_Name", resourceCulture);

	internal static string codingDB_EmergencyBrakingTurnOnHazardLights_Name => ResourceManager.GetString("codingDB_EmergencyBrakingTurnOnHazardLights_Name", resourceCulture);

	internal static string codingDB_EnableHighBeamAssistantSaveItsStateAfterTurningOffIgnition_Description => ResourceManager.GetString("codingDB_EnableHighBeamAssistantSaveItsStateAfterTurningOffIgnition_Description", resourceCulture);

	internal static string codingDB_EnableHighBeamAssistantSaveItsStateAfterTurningOffIgnition_InnerDescription => ResourceManager.GetString("codingDB_EnableHighBeamAssistantSaveItsStateAfterTurningOffIgnition_InnerDescription", resourceCulture);

	internal static string codingDB_EnableHighBeamAssistantSaveItsStateAfterTurningOffIgnition_Name => ResourceManager.GetString("codingDB_EnableHighBeamAssistantSaveItsStateAfterTurningOffIgnition_Name", resourceCulture);

	internal static string codingDB_EnableKeyOpenCloseFunctionsWhileEngineRunning_Name => ResourceManager.GetString("codingDB_EnableKeyOpenCloseFunctionsWhileEngineRunning_Name", resourceCulture);

	internal static string codingDB_EnableLightForLeftHandTrafficInTheMmi_Name => ResourceManager.GetString("codingDB_EnableLightForLeftHandTrafficInTheMmi_Name", resourceCulture);

	internal static string codingDB_EnableMenuItemForAutoLockInTheMmi_Name => ResourceManager.GetString("codingDB_EnableMenuItemForAutoLockInTheMmi_Name", resourceCulture);

	internal static string codingDB_EnableWirelessLockFunctionWhileDoorsOpen_Name => ResourceManager.GetString("codingDB_EnableWirelessLockFunctionWhileDoorsOpen_Name", resourceCulture);

	internal static string codingDB_EngineDragTorqueControl_Description => ResourceManager.GetString("codingDB_EngineDragTorqueControl_Description", resourceCulture);

	internal static string codingDB_EngineDragTorqueControl_Name => ResourceManager.GetString("codingDB_EngineDragTorqueControl_Name", resourceCulture);

	internal static string codingDB_EngineStartIndicator_Name => ResourceManager.GetString("codingDB_EngineStartIndicator_Name", resourceCulture);

	internal static string codingDB_EscOffMenu_Description => ResourceManager.GetString("codingDB_EscOffMenu_Description", resourceCulture);

	internal static string codingDB_EscOffMenu_Name => ResourceManager.GetString("codingDB_EscOffMenu_Name", resourceCulture);

	internal static string codingDB_ExteriorFootlighInMirrorsDuration_Name => ResourceManager.GetString("codingDB_ExteriorFootlighInMirrorsDuration_Name", resourceCulture);

	internal static string codingDB_ExteriorLightControl_Name => ResourceManager.GetString("codingDB_ExteriorLightControl_Name", resourceCulture);

	internal static string codingDB_FanSpeedReachesTargetSpeed_Name => ResourceManager.GetString("codingDB_FanSpeedReachesTargetSpeed_Name", resourceCulture);

	internal static string codingDB_FernlichtAssistentErweiterteFernlichtassistent_Description => ResourceManager.GetString("codingDB_FernlichtAssistentErweiterteFernlichtassistent_Description", resourceCulture);

	internal static string codingDB_FernlichtAssistentErweiterteFernlichtassistent_InnerDescription => ResourceManager.GetString("codingDB_FernlichtAssistentErweiterteFernlichtassistent_InnerDescription", resourceCulture);

	internal static string codingDB_FernlichtAssistentErweiterteFernlichtassistent_Name => ResourceManager.GetString("codingDB_FernlichtAssistentErweiterteFernlichtassistent_Name", resourceCulture);

	internal static string codingDB_FogLights_Name => ResourceManager.GetString("codingDB_FogLights_Name", resourceCulture);

	internal static string codingDB_FoldMirrorsWhenCarLocked_Name => ResourceManager.GetString("codingDB_FoldMirrorsWhenCarLocked_Name", resourceCulture);

	internal static string codingDB_FoldMirrorsWhenRelocking_Name => ResourceManager.GetString("codingDB_FoldMirrorsWhenRelocking_Name", resourceCulture);

	internal static string codingDB_FootwellLightInstalled_Name => ResourceManager.GetString("codingDB_FootwellLightInstalled_Name", resourceCulture);

	internal static string codingDB_FPAEasyCoding_Description => ResourceManager.GetString("codingDB_FPAEasyCoding_Description", resourceCulture);

	internal static string codingDB_FPAEasyCoding_InnerDescription => ResourceManager.GetString("codingDB_FPAEasyCoding_InnerDescription", resourceCulture);

	internal static string codingDB_FPAEasyCoding_Name => ResourceManager.GetString("codingDB_FPAEasyCoding_Name", resourceCulture);

	internal static string codingDB_FPAEditor_Description => ResourceManager.GetString("codingDB_FPAEditor_Description", resourceCulture);

	internal static string codingDB_FPAEditor_Name => ResourceManager.GetString("codingDB_FPAEditor_Name", resourceCulture);

	internal static string codingDB_FrequencyModulated_Name => ResourceManager.GetString("codingDB_FrequencyModulated_Name", resourceCulture);

	internal static string codingDB_FrontFogLightsActivateWithHighBeam_Name => ResourceManager.GetString("codingDB_FrontFogLightsActivateWithHighBeam_Name", resourceCulture);

	internal static string codingDB_FrontFogLightsActivateWithHighBeamAndBlinkWithHighBeamBlink_Name => ResourceManager.GetString("codingDB_FrontFogLightsActivateWithHighBeamAndBlinkWithHighBeamBlink_Name", resourceCulture);

	internal static string codingDB_FrontFogLightsActivateWithHighBeamBlinkFogLightsWhenHighBeamBlinksSkodaKodiaqKaroqWithLed_Name => ResourceManager.GetString("codingDB_FrontFogLightsActivateWithHighBeamBlinkFogLightsWhenHighBeamBlinksSkodaKodiaqKaroqWithLed_Name", resourceCulture);

	internal static string codingDB_FrontFogLightsActivateWithHighBeamSkodaKodiaqKaroqWithLed_Name => ResourceManager.GetString("codingDB_FrontFogLightsActivateWithHighBeamSkodaKodiaqKaroqWithLed_Name", resourceCulture);

	internal static string codingDB_FrontFogLightsBlinkWithHighBeamBlink_Name => ResourceManager.GetString("codingDB_FrontFogLightsBlinkWithHighBeamBlink_Name", resourceCulture);

	internal static string codingDB_FrontFogLightsBlinkWithHighBeamBlinkSkodaKodiaqKaroqWithLed_Name => ResourceManager.GetString("codingDB_FrontFogLightsBlinkWithHighBeamBlinkSkodaKodiaqKaroqWithLed_Name", resourceCulture);

	internal static string codingDB_FrontFogLightsTurnOnFogWhenReversing_Name => ResourceManager.GetString("codingDB_FrontFogLightsTurnOnFogWhenReversing_Name", resourceCulture);

	internal static string codingDB_FrontGlassHeaterTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_FrontGlassHeaterTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_FrontGlassHeaterTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_FrontGlassHeaterTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_FrontGlassHeaterTimeBeforeTurningOffSeconds_Description => ResourceManager.GetString("codingDB_FrontGlassHeaterTimeBeforeTurningOffSeconds_Description", resourceCulture);

	internal static string codingDB_FrontGlassHeaterTimeBeforeTurningOffSeconds_Name => ResourceManager.GetString("codingDB_FrontGlassHeaterTimeBeforeTurningOffSeconds_Name", resourceCulture);

	internal static string codingDB_FrontParkingSensorRange_Name => ResourceManager.GetString("codingDB_FrontParkingSensorRange_Name", resourceCulture);

	internal static string codingDB_FrontParkingSensorsActiveInReverseR_Name => ResourceManager.GetString("codingDB_FrontParkingSensorsActiveInReverseR_Name", resourceCulture);

	internal static string codingDB_FrontPdsAutomaticActivation_Name => ResourceManager.GetString("codingDB_FrontPdsAutomaticActivation_Name", resourceCulture);

	internal static string codingDB_FrontPdsBeepDistanceCm_Name => ResourceManager.GetString("codingDB_FrontPdsBeepDistanceCm_Name", resourceCulture);

	internal static string codingDB_FrontSideLightsDisableWhenHeadlightsOrHighBeamActiveSkodaKodiaqWithHalogenHeadlights_Description => ResourceManager.GetString("codingDB_FrontSideLightsDisableWhenHeadlightsOrHighBeamActiveSkodaKodiaqWithHalogenHeadlights_Description", resourceCulture);

	internal static string codingDB_FrontSideLightsDisableWhenHeadlightsOrHighBeamActiveSkodaKodiaqWithHalogenHeadlights_Name => ResourceManager.GetString("codingDB_FrontSideLightsDisableWhenHeadlightsOrHighBeamActiveSkodaKodiaqWithHalogenHeadlights_Name", resourceCulture);

	internal static string codingDB_FrontTurnLightsAlwaysActiveAtHalfPowerUsStyle_Description => ResourceManager.GetString("codingDB_FrontTurnLightsAlwaysActiveAtHalfPowerUsStyle_Description", resourceCulture);

	internal static string codingDB_FrontTurnLightsAlwaysActiveAtHalfPowerUsStyle_Name => ResourceManager.GetString("codingDB_FrontTurnLightsAlwaysActiveAtHalfPowerUsStyle_Name", resourceCulture);

	internal static string codingDB_FrontWipersEndPosition_Description => ResourceManager.GetString("codingDB_FrontWipersEndPosition_Description", resourceCulture);

	internal static string codingDB_FrontWipersEndPosition_Name => ResourceManager.GetString("codingDB_FrontWipersEndPosition_Name", resourceCulture);

	internal static string codingDB_FrontWipersServicePosition_Description => ResourceManager.GetString("codingDB_FrontWipersServicePosition_Description", resourceCulture);

	internal static string codingDB_FrontWipersServicePosition_Name => ResourceManager.GetString("codingDB_FrontWipersServicePosition_Name", resourceCulture);

	internal static string codingDB_FrontWipersStartPosition_Description => ResourceManager.GetString("codingDB_FrontWipersStartPosition_Description", resourceCulture);

	internal static string codingDB_FrontWipersStartPosition_Name => ResourceManager.GetString("codingDB_FrontWipersStartPosition_Name", resourceCulture);

	internal static string codingDB_FuelConsumptionCorrection_Description => ResourceManager.GetString("codingDB_FuelConsumptionCorrection_Description", resourceCulture);

	internal static string codingDB_FuelConsumptionCorrection_Name => ResourceManager.GetString("codingDB_FuelConsumptionCorrection_Name", resourceCulture);

	internal static string codingDB_FuelLevelCorrectionL_Name => ResourceManager.GetString("codingDB_FuelLevelCorrectionL_Name", resourceCulture);

	internal static string codingDB_FuelTankLevelCalibrationCompleteTankCalibration_Name => ResourceManager.GetString("codingDB_FuelTankLevelCalibrationCompleteTankCalibration_Name", resourceCulture);

	internal static string codingDB_FuelTankLevelCalibrationOffsetSensor1_Name => ResourceManager.GetString("codingDB_FuelTankLevelCalibrationOffsetSensor1_Name", resourceCulture);

	internal static string codingDB_FuelTankLevelCalibrationOffsetSensor2_Name => ResourceManager.GetString("codingDB_FuelTankLevelCalibrationOffsetSensor2_Name", resourceCulture);

	internal static string codingDB_FuelTankLevelCalibrationOffsetSensor3_Name => ResourceManager.GetString("codingDB_FuelTankLevelCalibrationOffsetSensor3_Name", resourceCulture);

	internal static string codingDB_FullyLoadedFrontAxlePressureX10Kpa_Description => ResourceManager.GetString("codingDB_FullyLoadedFrontAxlePressureX10Kpa_Description", resourceCulture);

	internal static string codingDB_FullyLoadedFrontAxlePressureX10Kpa_InnerDescription => ResourceManager.GetString("codingDB_FullyLoadedFrontAxlePressureX10Kpa_InnerDescription", resourceCulture);

	internal static string codingDB_FullyLoadedFrontAxlePressureX10Kpa_Name => ResourceManager.GetString("codingDB_FullyLoadedFrontAxlePressureX10Kpa_Name", resourceCulture);

	internal static string codingDB_FullyLoadedRearAxlePressureX10Kpa_Description => ResourceManager.GetString("codingDB_FullyLoadedRearAxlePressureX10Kpa_Description", resourceCulture);

	internal static string codingDB_FullyLoadedRearAxlePressureX10Kpa_InnerDescription => ResourceManager.GetString("codingDB_FullyLoadedRearAxlePressureX10Kpa_InnerDescription", resourceCulture);

	internal static string codingDB_FullyLoadedRearAxlePressureX10Kpa_Name => ResourceManager.GetString("codingDB_FullyLoadedRearAxlePressureX10Kpa_Name", resourceCulture);

	internal static string codingDB_HaldexVElectricPumpAdaptation_Description => ResourceManager.GetString("codingDB_HaldexVElectricPumpAdaptation_Description", resourceCulture);

	internal static string codingDB_HaldexVElectricPumpAdaptation_Name => ResourceManager.GetString("codingDB_HaldexVElectricPumpAdaptation_Name", resourceCulture);

	internal static string codingDB_HbaBrakeAssistAdaptation_Name => ResourceManager.GetString("codingDB_HbaBrakeAssistAdaptation_Name", resourceCulture);

	internal static string codingDB_HeadlightsIndicator_Name => ResourceManager.GetString("codingDB_HeadlightsIndicator_Name", resourceCulture);

	internal static string codingDB_HeadlightWasherDutyDuration_Name => ResourceManager.GetString("codingDB_HeadlightWasherDutyDuration_Name", resourceCulture);

	internal static string codingDB_HeadlightWasherInterval_Description => ResourceManager.GetString("codingDB_HeadlightWasherInterval_Description", resourceCulture);

	internal static string codingDB_HeadlightWasherInterval_Name => ResourceManager.GetString("codingDB_HeadlightWasherInterval_Name", resourceCulture);

	internal static string codingDB_HeadlightWashers_InnerDescription => ResourceManager.GetString("codingDB_HeadlightWashers_InnerDescription", resourceCulture);

	internal static string codingDB_HeadlightWashers_Name => ResourceManager.GetString("codingDB_HeadlightWashers_Name", resourceCulture);

	internal static string codingDB_HighBeamAssistStep1_Description => ResourceManager.GetString("codingDB_HighBeamAssistStep1_Description", resourceCulture);

	internal static string codingDB_HighBeamAssistStep1_Name => ResourceManager.GetString("codingDB_HighBeamAssistStep1_Name", resourceCulture);

	internal static string codingDB_HighBeamAssistStep3_Name => ResourceManager.GetString("codingDB_HighBeamAssistStep3_Name", resourceCulture);

	internal static string codingDB_HillHoldControlActivation_Description => ResourceManager.GetString("codingDB_HillHoldControlActivation_Description", resourceCulture);

	internal static string codingDB_HillHoldControlActivation_Name => ResourceManager.GetString("codingDB_HillHoldControlActivation_Name", resourceCulture);

	internal static string codingDB_HillHoldControlAdaptation_Name => ResourceManager.GetString("codingDB_HillHoldControlAdaptation_Name", resourceCulture);

	internal static string codingDB_HillStartAssistant_Description => ResourceManager.GetString("codingDB_HillStartAssistant_Description", resourceCulture);

	internal static string codingDB_HillStartAssistant_Name => ResourceManager.GetString("codingDB_HillStartAssistant_Name", resourceCulture);

	internal static string codingDB_HillStartAssistantActivationThreshold_Name => ResourceManager.GetString("codingDB_HillStartAssistantActivationThreshold_Name", resourceCulture);

	internal static string codingDB_HydraulicBrakeAssistant_InnerDescription => ResourceManager.GetString("codingDB_HydraulicBrakeAssistant_InnerDescription", resourceCulture);

	internal static string codingDB_HydraulicBrakeAssistant_Name => ResourceManager.GetString("codingDB_HydraulicBrakeAssistant_Name", resourceCulture);

	internal static string codingDB_IcyWeatherWarningLowThreshold_Name => ResourceManager.GetString("codingDB_IcyWeatherWarningLowThreshold_Name", resourceCulture);

	internal static string codingDB_IcyWeatherWarningUpperThreshold_Name => ResourceManager.GetString("codingDB_IcyWeatherWarningUpperThreshold_Name", resourceCulture);

	internal static string codingDB_Ignition_Name => ResourceManager.GetString("codingDB_Ignition_Name", resourceCulture);

	internal static string codingDB_IgnitionTurnedOff_Name => ResourceManager.GetString("codingDB_IgnitionTurnedOff_Name", resourceCulture);

	internal static string codingDB_IndirectTpmsSystemActivation_Description => ResourceManager.GetString("codingDB_IndirectTpmsSystemActivation_Description", resourceCulture);

	internal static string codingDB_IndirectTpmsSystemActivation_Name => ResourceManager.GetString("codingDB_IndirectTpmsSystemActivation_Name", resourceCulture);

	internal static string codingDB_IndirectTpmsSystemActivationPatchForParkingAssistParkPilot_Description => ResourceManager.GetString("codingDB_IndirectTpmsSystemActivationPatchForParkingAssistParkPilot_Description", resourceCulture);

	internal static string codingDB_IndirectTpmsSystemActivationPatchForParkingAssistParkPilot_Name => ResourceManager.GetString("codingDB_IndirectTpmsSystemActivationPatchForParkingAssistParkPilot_Name", resourceCulture);

	internal static string codingDB_InteriorFootlight_InnerDescription => ResourceManager.GetString("codingDB_InteriorFootlight_InnerDescription", resourceCulture);

	internal static string codingDB_InteriorFootlight_Name => ResourceManager.GetString("codingDB_InteriorFootlight_Name", resourceCulture);

	internal static string codingDB_InteriorLightControl_Name => ResourceManager.GetString("codingDB_InteriorLightControl_Name", resourceCulture);

	internal static string codingDB_IntrusionWhenWindowOpened_Name => ResourceManager.GetString("codingDB_IntrusionWhenWindowOpened_Name", resourceCulture);

	internal static string codingDB_IntursionSensorSensivity_Name => ResourceManager.GetString("codingDB_IntursionSensorSensivity_Name", resourceCulture);

	internal static string codingDB_KeepAircareOnAfterEngineRestart_Name => ResourceManager.GetString("codingDB_KeepAircareOnAfterEngineRestart_Name", resourceCulture);

	internal static string codingDB_KessyActiveWithIgnitionTurnedOn_Description => ResourceManager.GetString("codingDB_KessyActiveWithIgnitionTurnedOn_Description", resourceCulture);

	internal static string codingDB_KessyActiveWithIgnitionTurnedOn_Name => ResourceManager.GetString("codingDB_KessyActiveWithIgnitionTurnedOn_Name", resourceCulture);

	internal static string codingDB_KeyInIgnitionWarningSound_Name => ResourceManager.GetString("codingDB_KeyInIgnitionWarningSound_Name", resourceCulture);

	internal static string codingDB_KeylessEntryBuzzer_Name => ResourceManager.GetString("codingDB_KeylessEntryBuzzer_Name", resourceCulture);

	internal static string codingDB_LaneAssistActivationCamera3Q03Qd_Description => ResourceManager.GetString("codingDB_LaneAssistActivationCamera3Q03Qd_Description", resourceCulture);

	internal static string codingDB_LaneAssistActivationCamera3Q03Qd_Name => ResourceManager.GetString("codingDB_LaneAssistActivationCamera3Q03Qd_Name", resourceCulture);

	internal static string codingDB_LaneAssistActivationCamera5Q0_Description => ResourceManager.GetString("codingDB_LaneAssistActivationCamera5Q0_Description", resourceCulture);

	internal static string codingDB_LaneAssistActivationCamera5Q0_Name => ResourceManager.GetString("codingDB_LaneAssistActivationCamera5Q0_Name", resourceCulture);

	internal static string codingDB_LaneAssistActivationForNewCamera2Q0980653_Description => ResourceManager.GetString("codingDB_LaneAssistActivationForNewCamera2Q0980653_Description", resourceCulture);

	internal static string codingDB_LaneAssistActivationForNewCamera2Q0980653_Name => ResourceManager.GetString("codingDB_LaneAssistActivationForNewCamera2Q0980653_Name", resourceCulture);

	internal static string codingDB_LaneAssistDriverInactivityTimeThreshold_Name => ResourceManager.GetString("codingDB_LaneAssistDriverInactivityTimeThreshold_Name", resourceCulture);

	internal static string codingDB_LaneAssistPatchForSideAssist_Description => ResourceManager.GetString("codingDB_LaneAssistPatchForSideAssist_Description", resourceCulture);

	internal static string codingDB_LaneAssistPatchForSideAssist_Name => ResourceManager.GetString("codingDB_LaneAssistPatchForSideAssist_Name", resourceCulture);

	internal static string codingDB_LaneAssistPowerSteeringSupport_Name => ResourceManager.GetString("codingDB_LaneAssistPowerSteeringSupport_Name", resourceCulture);

	internal static string codingDB_LaneAssistSaveState_Name => ResourceManager.GetString("codingDB_LaneAssistSaveState_Name", resourceCulture);

	internal static string codingDB_LaneAssistSteeringWheelVibration_Description => ResourceManager.GetString("codingDB_LaneAssistSteeringWheelVibration_Description", resourceCulture);

	internal static string codingDB_LaneAssistSteeringWheelVibration_Name => ResourceManager.GetString("codingDB_LaneAssistSteeringWheelVibration_Name", resourceCulture);

	internal static string codingDB_LaneAssistSteeringWheelVibrations_InnerDescription => ResourceManager.GetString("codingDB_LaneAssistSteeringWheelVibrations_InnerDescription", resourceCulture);

	internal static string codingDB_LaneAssistSteeringWheelVibrations_Name => ResourceManager.GetString("codingDB_LaneAssistSteeringWheelVibrations_Name", resourceCulture);

	internal static string codingDB_Laptimer_Name => ResourceManager.GetString("codingDB_Laptimer_Name", resourceCulture);

	internal static string codingDB_LastSetting => ResourceManager.GetString("codingDB_LastSetting", resourceCulture);

	internal static string codingDB_LeavingWarning => ResourceManager.GetString("codingDB_LeavingWarning", resourceCulture);

	internal static string codingDB_LicensePlateLightTypeLed5W_Name => ResourceManager.GetString("codingDB_LicensePlateLightTypeLed5W_Name", resourceCulture);

	internal static string codingDB_LightSensorInstalled_Name => ResourceManager.GetString("codingDB_LightSensorInstalled_Name", resourceCulture);

	internal static string codingDB_LightSensorSensivity_Name => ResourceManager.GetString("codingDB_LightSensorSensivity_Name", resourceCulture);

	internal static string codingDB_LightSensorSensivityTurnOnHeadlightsLater_Description => ResourceManager.GetString("codingDB_LightSensorSensivityTurnOnHeadlightsLater_Description", resourceCulture);

	internal static string codingDB_LightSensorSensivityTurnOnHeadlightsLater_Name => ResourceManager.GetString("codingDB_LightSensorSensivityTurnOnHeadlightsLater_Name", resourceCulture);

	internal static string codingDB_LightSwitchWithAutoInstalled_Name => ResourceManager.GetString("codingDB_LightSwitchWithAutoInstalled_Name", resourceCulture);

	internal static string codingDB_LightSwitchWithFogLightsSwitchInstalled_Name => ResourceManager.GetString("codingDB_LightSwitchWithFogLightsSwitchInstalled_Name", resourceCulture);

	internal static string codingDB_LinkAirFlowToACOperation_Name => ResourceManager.GetString("codingDB_LinkAirFlowToACOperation_Name", resourceCulture);

	internal static string codingDB_LoadStatusSelected_Description => ResourceManager.GetString("codingDB_LoadStatusSelected_Description", resourceCulture);

	internal static string codingDB_LoadStatusSelected_InnerDescription => ResourceManager.GetString("codingDB_LoadStatusSelected_InnerDescription", resourceCulture);

	internal static string codingDB_LoadStatusSelected_Name => ResourceManager.GetString("codingDB_LoadStatusSelected_Name", resourceCulture);

	internal static string codingDB_LockMenuInMmi_Name => ResourceManager.GetString("codingDB_LockMenuInMmi_Name", resourceCulture);

	internal static string codingDB_LowBeam_Name => ResourceManager.GetString("codingDB_LowBeam_Name", resourceCulture);

	internal static string codingDB_LowWasherLevelSensorInstalled_Name => ResourceManager.GetString("codingDB_LowWasherLevelSensorInstalled_Name", resourceCulture);

	internal static string codingDB_LowWasherLevelSensorInstalled_ShortName => ResourceManager.GetString("codingDB_LowWasherLevelSensorInstalled_ShortName", resourceCulture);

	internal static string codingDB_Manual_Name => ResourceManager.GetString("codingDB_Manual_Name", resourceCulture);

	internal static string codingDB_MaxDistanceUntilNextMileageRelatedInspectionKm_Name => ResourceManager.GetString("codingDB_MaxDistanceUntilNextMileageRelatedInspectionKm_Name", resourceCulture);

	internal static string codingDB_MaximumDistanceBetweenServiceKm_Description => ResourceManager.GetString("codingDB_MaximumDistanceBetweenServiceKm_Description", resourceCulture);

	internal static string codingDB_MaximumDistanceBetweenServiceKm_Name => ResourceManager.GetString("codingDB_MaximumDistanceBetweenServiceKm_Name", resourceCulture);

	internal static string codingDB_MaximumDistanceToService_Description => ResourceManager.GetString("codingDB_MaximumDistanceToService_Description", resourceCulture);

	internal static string codingDB_MaximumDistanceToService_Name => ResourceManager.GetString("codingDB_MaximumDistanceToService_Name", resourceCulture);

	internal static string codingDB_MaximumTimeBetweenServiceDays_Name => ResourceManager.GetString("codingDB_MaximumTimeBetweenServiceDays_Name", resourceCulture);

	internal static string codingDB_MaximumValueOfTimeToService => ResourceManager.GetString("codingDB_MaximumValueOfTimeToService", resourceCulture);

	internal static string codingDB_MaxTimeUntilNextTimeDependentInspectionDays_Name => ResourceManager.GetString("codingDB_MaxTimeUntilNextTimeDependentInspectionDays_Name", resourceCulture);

	internal static string codingDB_MicrophoneSensivity_InnerDescription => ResourceManager.GetString("codingDB_MicrophoneSensivity_InnerDescription", resourceCulture);

	internal static string codingDB_MicrophoneSensivity_Name => ResourceManager.GetString("codingDB_MicrophoneSensivity_Name", resourceCulture);

	internal static string codingDB_MileageSinceLastServiceKm_Name => ResourceManager.GetString("codingDB_MileageSinceLastServiceKm_Name", resourceCulture);

	internal static string codingDB_MinimumDistanceBetweenServiceKm_Description => ResourceManager.GetString("codingDB_MinimumDistanceBetweenServiceKm_Description", resourceCulture);

	internal static string codingDB_MinimumDistanceBetweenServiceKm_Name => ResourceManager.GetString("codingDB_MinimumDistanceBetweenServiceKm_Name", resourceCulture);

	internal static string codingDB_MinimumStep10Ms_Name => ResourceManager.GetString("codingDB_MinimumStep10Ms_Name", resourceCulture);

	internal static string codingDB_MinimumTimeBetweenServiceDays_Name => ResourceManager.GetString("codingDB_MinimumTimeBetweenServiceDays_Name", resourceCulture);

	internal static string codingDB_MirrorFoldingOptionsInMmi_Name => ResourceManager.GetString("codingDB_MirrorFoldingOptionsInMmi_Name", resourceCulture);

	internal static string codingDB_MirrorLinkInMotionSpeedThresholdMib2_Description => ResourceManager.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib2_Description", resourceCulture);

	internal static string codingDB_MirrorLinkInMotionSpeedThresholdMib2_InnerDescription => ResourceManager.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib2_InnerDescription", resourceCulture);

	internal static string codingDB_MirrorLinkInMotionSpeedThresholdMib2_Name => ResourceManager.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib2_Name", resourceCulture);

	internal static string codingDB_MirrorLinkInMotionSpeedThresholdMib3Warning => ResourceManager.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib3Warning", resourceCulture);

	internal static string codingDB_MirrorsHeatersAlwaysActive_Name => ResourceManager.GetString("codingDB_MirrorsHeatersAlwaysActive_Name", resourceCulture);

	internal static string codingDB_MirrorSideLightActiveWhenMirrorsAreFolded_Name => ResourceManager.GetString("codingDB_MirrorSideLightActiveWhenMirrorsAreFolded_Name", resourceCulture);

	internal static string codingDB_MmiStartupScreenDisplayTimeSeconds_Description => ResourceManager.GetString("codingDB_MmiStartupScreenDisplayTimeSeconds_Description", resourceCulture);

	internal static string codingDB_MmiStartupScreenDisplayTimeSeconds_Name => ResourceManager.GetString("codingDB_MmiStartupScreenDisplayTimeSeconds_Name", resourceCulture);

	internal static string codingDB_MmiUsbActivation_InnerDescription => ResourceManager.GetString("codingDB_MmiUsbActivation_InnerDescription", resourceCulture);

	internal static string codingDB_MmiUsbActivation_Name => ResourceManager.GetString("codingDB_MmiUsbActivation_Name", resourceCulture);

	internal static string codingDB_MoveDriverSeatForEasyExit => ResourceManager.GetString("codingDB_MoveDriverSeatForEasyExit", resourceCulture);

	internal static string codingDB_MQB_HeadlightWasher_DelayBetweenFirstAndSecondWash => ResourceManager.GetString("codingDB_MQB_HeadlightWasher_DelayBetweenFirstAndSecondWash", resourceCulture);

	internal static string codingDB_MQB_HeadlightWasher_DisableWasherWithLowLevel => ResourceManager.GetString("codingDB_MQB_HeadlightWasher_DisableWasherWithLowLevel", resourceCulture);

	internal static string codingDB_MQB_HeadlightWasher_SecondWashDuration => ResourceManager.GetString("codingDB_MQB_HeadlightWasher_SecondWashDuration", resourceCulture);

	internal static string codingDB_MultimediaDeveloperModeActivation_InnerDescription => ResourceManager.GetString("codingDB_MultimediaDeveloperModeActivation_InnerDescription", resourceCulture);

	internal static string codingDB_MultimediaDeveloperModeActivation_Name => ResourceManager.GetString("codingDB_MultimediaDeveloperModeActivation_Name", resourceCulture);

	internal static string codingDB_MuteParkingSupportAlertPksaBeepWhenCarIsParked_Name => ResourceManager.GetString("codingDB_MuteParkingSupportAlertPksaBeepWhenCarIsParked_Name", resourceCulture);

	internal static string codingDB_NavigationCompasPositionOnTheDashboard_Name => ResourceManager.GetString("codingDB_NavigationCompasPositionOnTheDashboard_Name", resourceCulture);

	internal static string codingDB_NavigationDataRateHz_Description => ResourceManager.GetString("codingDB_NavigationDataRateHz_Description", resourceCulture);

	internal static string codingDB_NavigationDataRateHz_Name => ResourceManager.GetString("codingDB_NavigationDataRateHz_Name", resourceCulture);

	internal static string codingDB_NavigationDisplayCompassAndNavigationOnTheDashboard_Name => ResourceManager.GetString("codingDB_NavigationDisplayCompassAndNavigationOnTheDashboard_Name", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationBeidou_Description => ResourceManager.GetString("codingDB_NavigationGnssConfigurationBeidou_Description", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationBeidou_InnerDescription => ResourceManager.GetString("codingDB_NavigationGnssConfigurationBeidou_InnerDescription", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationBeidou_Name => ResourceManager.GetString("codingDB_NavigationGnssConfigurationBeidou_Name", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationDefaultReceiver_Description => ResourceManager.GetString("codingDB_NavigationGnssConfigurationDefaultReceiver_Description", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationDefaultReceiver_InnerDescription => ResourceManager.GetString("codingDB_NavigationGnssConfigurationDefaultReceiver_InnerDescription", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationDefaultReceiver_Name => ResourceManager.GetString("codingDB_NavigationGnssConfigurationDefaultReceiver_Name", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationExternalGps1_Description => ResourceManager.GetString("codingDB_NavigationGnssConfigurationExternalGps1_Description", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationExternalGps1_InnerDescription => ResourceManager.GetString("codingDB_NavigationGnssConfigurationExternalGps1_InnerDescription", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationExternalGps1_Name => ResourceManager.GetString("codingDB_NavigationGnssConfigurationExternalGps1_Name", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationExternalGps2_Description => ResourceManager.GetString("codingDB_NavigationGnssConfigurationExternalGps2_Description", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationExternalGps2_InnerDescription => ResourceManager.GetString("codingDB_NavigationGnssConfigurationExternalGps2_InnerDescription", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationExternalGps2_Name => ResourceManager.GetString("codingDB_NavigationGnssConfigurationExternalGps2_Name", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGalileo_Description => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGalileo_Description", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGalileo_InnerDescription => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGalileo_InnerDescription", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGalileo_Name => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGalileo_Name", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGlonass_Description => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGlonass_Description", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGlonass_InnerDescription => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGlonass_InnerDescription", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGlonass_Name => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGlonass_Name", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGps_Description => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGps_Description", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGps_InnerDescription => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGps_InnerDescription", resourceCulture);

	internal static string codingDB_NavigationGnssConfigurationGps_Name => ResourceManager.GetString("codingDB_NavigationGnssConfigurationGps_Name", resourceCulture);

	internal static string codingDB_NavigationGpsReceiver_Description => ResourceManager.GetString("codingDB_NavigationGpsReceiver_Description", resourceCulture);

	internal static string codingDB_NavigationGpsReceiver_Name => ResourceManager.GetString("codingDB_NavigationGpsReceiver_Name", resourceCulture);

	internal static string codingDB_NavigationNavigationType_Description => ResourceManager.GetString("codingDB_NavigationNavigationType_Description", resourceCulture);

	internal static string codingDB_NavigationNavigationType_Name => ResourceManager.GetString("codingDB_NavigationNavigationType_Name", resourceCulture);

	internal static string codingDB_NissanLeafBatteryPairing_InnerDescription => ResourceManager.GetString("codingDB_NissanLeafBatteryPairing_InnerDescription", resourceCulture);

	internal static string codingDB_NissanLeafBatteryPairing_Name => ResourceManager.GetString("codingDB_NissanLeafBatteryPairing_Name", resourceCulture);

	internal static string codingDB_NonSensitive_Name => ResourceManager.GetString("codingDB_NonSensitive_Name", resourceCulture);

	internal static string codingDB_Normal_Name => ResourceManager.GetString("codingDB_Normal_Name", resourceCulture);

	internal static string codingDB_NotCompatibleWithTiguanIIFL => ResourceManager.GetString("codingDB_NotCompatibleWithTiguanIIFL", resourceCulture);

	internal static string codingDB_OilPumpPerformanceSecondStageActivation_Description => ResourceManager.GetString("codingDB_OilPumpPerformanceSecondStageActivation_Description", resourceCulture);

	internal static string codingDB_OilPumpPerformanceSecondStageActivation_InnerDescription => ResourceManager.GetString("codingDB_OilPumpPerformanceSecondStageActivation_InnerDescription", resourceCulture);

	internal static string codingDB_OilPumpPerformanceSecondStageActivation_Name => ResourceManager.GetString("codingDB_OilPumpPerformanceSecondStageActivation_Name", resourceCulture);

	internal static string codingDB_OilQuality_Good => ResourceManager.GetString("codingDB_OilQuality_Good", resourceCulture);

	internal static string codingDB_OilQuality_InnerDescription => ResourceManager.GetString("codingDB_OilQuality_InnerDescription", resourceCulture);

	internal static string codingDB_OilQuality_NA => ResourceManager.GetString("codingDB_OilQuality_NA", resourceCulture);

	internal static string codingDB_OilQuality_Name => ResourceManager.GetString("codingDB_OilQuality_Name", resourceCulture);

	internal static string codingDB_OilQuality_Poor => ResourceManager.GetString("codingDB_OilQuality_Poor", resourceCulture);

	internal static string codingDB_OpenAirFlowToFootwellWhenAutoButtonPressed_Name => ResourceManager.GetString("codingDB_OpenAirFlowToFootwellWhenAutoButtonPressed_Name", resourceCulture);

	internal static string codingDB_OpenAndCloseSunroofByHoldingKeyfobKeys_Name => ResourceManager.GetString("codingDB_OpenAndCloseSunroofByHoldingKeyfobKeys_Name", resourceCulture);

	internal static string codingDB_OpenAndCloseWindowsHoldingKeyFobButtons_Name => ResourceManager.GetString("codingDB_OpenAndCloseWindowsHoldingKeyFobButtons_Name", resourceCulture);

	internal static string codingDB_OpenCloseRearHatchFromInteriorSwitchAction_Name => ResourceManager.GetString("codingDB_OpenCloseRearHatchFromInteriorSwitchAction_Name", resourceCulture);

	internal static string codingDB_OpenRearDoorGlassUsingKeylessSmartKey_Name => ResourceManager.GetString("codingDB_OpenRearDoorGlassUsingKeylessSmartKey_Name", resourceCulture);

	internal static string codingDB_OpenRearHatchGlassViaRemote_Name => ResourceManager.GetString("codingDB_OpenRearHatchGlassViaRemote_Name", resourceCulture);

	internal static string codingDB_OpenRearHatchUsingRemoteKeyAction_Name => ResourceManager.GetString("codingDB_OpenRearHatchUsingRemoteKeyAction_Name", resourceCulture);

	internal static string codingDB_OpenSideMirrorsWhenUnlockingOrIgnitionStarting_InnerDescription => ResourceManager.GetString("codingDB_OpenSideMirrorsWhenUnlockingOrIgnitionStarting_InnerDescription", resourceCulture);

	internal static string codingDB_OpenSideMirrorsWhenUnlockingOrIgnitionStarting_Name => ResourceManager.GetString("codingDB_OpenSideMirrorsWhenUnlockingOrIgnitionStarting_Name", resourceCulture);

	internal static string codingDB_OpenWindowsAndSunroofByTurningAndHoldingKeyInDoorLock_Name => ResourceManager.GetString("codingDB_OpenWindowsAndSunroofByTurningAndHoldingKeyInDoorLock_Name", resourceCulture);

	internal static string codingDB_OpenWindowsUsingLongPressOnRemoteKey_Name => ResourceManager.GetString("codingDB_OpenWindowsUsingLongPressOnRemoteKey_Name", resourceCulture);

	internal static string codingDB_opt_0116Mpi66Kw90Ps155Nm => ResourceManager.GetString("codingDB_opt_0116Mpi66Kw90Ps155Nm", resourceCulture);

	internal static string codingDB_opt_0216Mpi81Kw110Ps155NmMt => ResourceManager.GetString("codingDB_opt_0216Mpi81Kw110Ps155NmMt", resourceCulture);

	internal static string codingDB_opt_0316Mpi81Kw110Ps155NmAt => ResourceManager.GetString("codingDB_opt_0316Mpi81Kw110Ps155NmAt", resourceCulture);

	internal static string codingDB_opt_0410Tsi70Kw95Ps160Nm12Tsi66Kw90Ps160Nm => ResourceManager.GetString("codingDB_opt_0410Tsi70Kw95Ps160Nm12Tsi66Kw90Ps160Nm", resourceCulture);

	internal static string codingDB_opt_0512Tsi81Kw110Ps175Nm10Tsi81Kw110Ps200Nm => ResourceManager.GetString("codingDB_opt_0512Tsi81Kw110Ps175Nm10Tsi81Kw110Ps200Nm", resourceCulture);

	internal static string codingDB_opt_05Seconds => ResourceManager.GetString("codingDB_opt_05Seconds", resourceCulture);

	internal static string codingDB_opt_0614Tsi92Kw125Ps200NmDsg => ResourceManager.GetString("codingDB_opt_0614Tsi92Kw125Ps200NmDsg", resourceCulture);

	internal static string codingDB_opt_0714Tdi66Kw90Ps230NmMt => ResourceManager.GetString("codingDB_opt_0714Tdi66Kw90Ps230NmMt", resourceCulture);

	internal static string codingDB_opt_0814Tdi66Kw90Ps230NmDsg => ResourceManager.GetString("codingDB_opt_0814Tdi66Kw90Ps230NmDsg", resourceCulture);

	internal static string codingDB_opt_0916Tdi85Kw115Ps250Nm => ResourceManager.GetString("codingDB_opt_0916Tdi85Kw115Ps250Nm", resourceCulture);

	internal static string codingDB_opt_100 => ResourceManager.GetString("codingDB_opt_100", resourceCulture);

	internal static string codingDB_opt_10Minutes => ResourceManager.GetString("codingDB_opt_10Minutes", resourceCulture);

	internal static string codingDB_opt_120Seconds => ResourceManager.GetString("codingDB_opt_120Seconds", resourceCulture);

	internal static string codingDB_opt_12AmPm => ResourceManager.GetString("codingDB_opt_12AmPm", resourceCulture);

	internal static string codingDB_opt_15Seconds => ResourceManager.GetString("codingDB_opt_15Seconds", resourceCulture);

	internal static string codingDB_opt_1Level => ResourceManager.GetString("codingDB_opt_1Level", resourceCulture);

	internal static string codingDB_opt_1Minute => ResourceManager.GetString("codingDB_opt_1Minute", resourceCulture);

	internal static string codingDB_opt_20 => ResourceManager.GetString("codingDB_opt_20", resourceCulture);

	internal static string codingDB_opt_25Seconds => ResourceManager.GetString("codingDB_opt_25Seconds", resourceCulture);

	internal static string codingDB_opt_30Seconds => ResourceManager.GetString("codingDB_opt_30Seconds", resourceCulture);

	internal static string codingDB_opt_3Flashes => ResourceManager.GetString("codingDB_opt_3Flashes", resourceCulture);

	internal static string codingDB_opt_3Level => ResourceManager.GetString("codingDB_opt_3Level", resourceCulture);

	internal static string codingDB_opt_3RdPartyCamera => ResourceManager.GetString("codingDB_opt_3RdPartyCamera", resourceCulture);

	internal static string codingDB_opt_40 => ResourceManager.GetString("codingDB_opt_40", resourceCulture);

	internal static string codingDB_opt_5Flashes => ResourceManager.GetString("codingDB_opt_5Flashes", resourceCulture);

	internal static string codingDB_opt_5Seconds => ResourceManager.GetString("codingDB_opt_5Seconds", resourceCulture);

	internal static string codingDB_opt_60 => ResourceManager.GetString("codingDB_opt_60", resourceCulture);

	internal static string codingDB_opt_60Seconds => ResourceManager.GetString("codingDB_opt_60Seconds", resourceCulture);

	internal static string codingDB_opt_7Flashes => ResourceManager.GetString("codingDB_opt_7Flashes", resourceCulture);

	internal static string codingDB_opt_7Seconds => ResourceManager.GetString("codingDB_opt_7Seconds", resourceCulture);

	internal static string codingDB_opt_80 => ResourceManager.GetString("codingDB_opt_80", resourceCulture);

	internal static string codingDB_opt_90Seconds => ResourceManager.GetString("codingDB_opt_90Seconds", resourceCulture);

	internal static string codingDB_opt_Active => ResourceManager.GetString("codingDB_opt_Active", resourceCulture);

	internal static string codingDB_opt_ActiveFor10Minutes => ResourceManager.GetString("codingDB_opt_ActiveFor10Minutes", resourceCulture);

	internal static string codingDB_opt_AdaptiveHeadlightRangeControl => ResourceManager.GetString("codingDB_opt_AdaptiveHeadlightRangeControl", resourceCulture);

	internal static string codingDB_opt_AfsBcmFernlicht => ResourceManager.GetString("codingDB_opt_AfsBcmFernlicht", resourceCulture);

	internal static string codingDB_opt_AfsFernlichtUeberAfs => ResourceManager.GetString("codingDB_opt_AfsFernlichtUeberAfs", resourceCulture);

	internal static string codingDB_opt_AfsFlaBcmFernlicht => ResourceManager.GetString("codingDB_opt_AfsFlaBcmFernlicht", resourceCulture);

	internal static string codingDB_opt_AfsFlaFernlichtGlwMdf => ResourceManager.GetString("codingDB_opt_AfsFlaFernlichtGlwMdf", resourceCulture);

	internal static string codingDB_opt_AfsFlaFernlichtUeberAfs => ResourceManager.GetString("codingDB_opt_AfsFlaFernlichtUeberAfs", resourceCulture);

	internal static string codingDB_opt_AllDoors => ResourceManager.GetString("codingDB_opt_AllDoors", resourceCulture);

	internal static string codingDB_opt_AllFrontSensors => ResourceManager.GetString("codingDB_opt_AllFrontSensors", resourceCulture);

	internal static string codingDB_opt_AllRearSensors => ResourceManager.GetString("codingDB_opt_AllRearSensors", resourceCulture);

	internal static string codingDB_opt_AnywhereInsideTheCar => ResourceManager.GetString("codingDB_opt_AnywhereInsideTheCar", resourceCulture);

	internal static string codingDB_opt_AsrOnAsrOffEscSport => ResourceManager.GetString("codingDB_opt_AsrOnAsrOffEscSport", resourceCulture);

	internal static string codingDB_opt_Automatic => ResourceManager.GetString("codingDB_opt_Automatic", resourceCulture);

	internal static string codingDB_opt_Bar => ResourceManager.GetString("codingDB_opt_Bar", resourceCulture);

	internal static string codingDB_opt_Basis => ResourceManager.GetString("codingDB_opt_Basis", resourceCulture);

	internal static string codingDB_opt_BasisFla => ResourceManager.GetString("codingDB_opt_BasisFla", resourceCulture);

	internal static string codingDB_opt_Beats => ResourceManager.GetString("codingDB_opt_Beats", resourceCulture);

	internal static string codingDB_opt_BinaryDoubleAgm => ResourceManager.GetString("codingDB_opt_BinaryDoubleAgm", resourceCulture);

	internal static string codingDB_opt_C => ResourceManager.GetString("codingDB_opt_C", resourceCulture);

	internal static string codingDB_opt_Camera => ResourceManager.GetString("codingDB_opt_Camera", resourceCulture);

	internal static string codingDB_opt_CameraNavi => ResourceManager.GetString("codingDB_opt_CameraNavi", resourceCulture);

	internal static string codingDB_opt_Canton => ResourceManager.GetString("codingDB_opt_Canton", resourceCulture);

	internal static string codingDB_opt_Charge => ResourceManager.GetString("codingDB_opt_Charge", resourceCulture);

	internal static string codingDB_opt_ChargeOnly => ResourceManager.GetString("codingDB_opt_ChargeOnly", resourceCulture);

	internal static string codingDB_opt_Comfort => ResourceManager.GetString("codingDB_opt_Comfort", resourceCulture);

	internal static string codingDB_opt_Darker => ResourceManager.GetString("codingDB_opt_Darker", resourceCulture);

	internal static string codingDB_opt_Darkest => ResourceManager.GetString("codingDB_opt_Darkest", resourceCulture);

	internal static string codingDB_opt_DdMmYy => ResourceManager.GetString("codingDB_opt_DdMmYy", resourceCulture);

	internal static string codingDB_opt_De => ResourceManager.GetString("codingDB_opt_De", resourceCulture);

	internal static string codingDB_opt_Default => ResourceManager.GetString("codingDB_opt_Default", resourceCulture);

	internal static string codingDB_opt_DefaultCanton => ResourceManager.GetString("codingDB_opt_DefaultCanton", resourceCulture);

	internal static string codingDB_opt_DependingOnCurrentDriveMode => ResourceManager.GetString("codingDB_opt_DependingOnCurrentDriveMode", resourceCulture);

	internal static string codingDB_opt_DirectControlledOverThresholdValue => ResourceManager.GetString("codingDB_opt_DirectControlledOverThresholdValue", resourceCulture);

	internal static string codingDB_opt_DoubleClick => ResourceManager.GetString("codingDB_opt_DoubleClick", resourceCulture);

	internal static string codingDB_opt_DoubleClickViaUnlockButton => ResourceManager.GetString("codingDB_opt_DoubleClickViaUnlockButton", resourceCulture);

	internal static string codingDB_opt_DoublePress => ResourceManager.GetString("codingDB_opt_DoublePress", resourceCulture);

	internal static string codingDB_opt_DriverDoor => ResourceManager.GetString("codingDB_opt_DriverDoor", resourceCulture);

	internal static string codingDB_opt_Dynamic => ResourceManager.GetString("codingDB_opt_Dynamic", resourceCulture);

	internal static string codingDB_opt_DynamicLightAssist => ResourceManager.GetString("codingDB_opt_DynamicLightAssist", resourceCulture);

	internal static string codingDB_opt_Dynaudio => ResourceManager.GetString("codingDB_opt_Dynaudio", resourceCulture);

	internal static string codingDB_opt_Early => ResourceManager.GetString("codingDB_opt_Early", resourceCulture);

	internal static string codingDB_opt_Efb => ResourceManager.GetString("codingDB_opt_Efb", resourceCulture);

	internal static string codingDB_opt_ElectornicHorizon => ResourceManager.GetString("codingDB_opt_ElectornicHorizon", resourceCulture);

	internal static string codingDB_opt_Es => ResourceManager.GetString("codingDB_opt_Es", resourceCulture);

	internal static string codingDB_opt_EscOffAsrOff => ResourceManager.GetString("codingDB_opt_EscOffAsrOff", resourceCulture);

	internal static string codingDB_opt_EscOffEscSport => ResourceManager.GetString("codingDB_opt_EscOffEscSport", resourceCulture);

	internal static string codingDB_opt_EscOn => ResourceManager.GetString("codingDB_opt_EscOn", resourceCulture);

	internal static string codingDB_opt_EscOnAsrOff => ResourceManager.GetString("codingDB_opt_EscOnAsrOff", resourceCulture);

	internal static string codingDB_opt_EscOnAsrOffEscOff => ResourceManager.GetString("codingDB_opt_EscOnAsrOffEscOff", resourceCulture);

	internal static string codingDB_opt_EscOnAsrOffEscSport => ResourceManager.GetString("codingDB_opt_EscOnAsrOffEscSport", resourceCulture);

	internal static string codingDB_opt_EscOnAsrOffEscSportEscOff => ResourceManager.GetString("codingDB_opt_EscOnAsrOffEscSportEscOff", resourceCulture);

	internal static string codingDB_opt_EscOnEscOff => ResourceManager.GetString("codingDB_opt_EscOnEscOff", resourceCulture);

	internal static string codingDB_opt_EscOnEscSportEscOff => ResourceManager.GetString("codingDB_opt_EscOnEscSportEscOff", resourceCulture);

	internal static string codingDB_opt_ExternalBap => ResourceManager.GetString("codingDB_opt_ExternalBap", resourceCulture);

	internal static string codingDB_opt_ExternalBapWithPresets => ResourceManager.GetString("codingDB_opt_ExternalBapWithPresets", resourceCulture);

	internal static string codingDB_opt_ExternalBooster => ResourceManager.GetString("codingDB_opt_ExternalBooster", resourceCulture);

	internal static string codingDB_opt_ExternalGpsOutputOnCan => ResourceManager.GetString("codingDB_opt_ExternalGpsOutputOnCan", resourceCulture);

	internal static string codingDB_opt_ExternalGpsReceiverViaBus => ResourceManager.GetString("codingDB_opt_ExternalGpsReceiverViaBus", resourceCulture);

	internal static string codingDB_opt_ExternalMost => ResourceManager.GetString("codingDB_opt_ExternalMost", resourceCulture);

	internal static string codingDB_opt_F => ResourceManager.GetString("codingDB_opt_F", resourceCulture);

	internal static string codingDB_opt_Fast => ResourceManager.GetString("codingDB_opt_Fast", resourceCulture);

	internal static string codingDB_opt_Fender => ResourceManager.GetString("codingDB_opt_Fender", resourceCulture);

	internal static string codingDB_opt_FleeceAgm => ResourceManager.GetString("codingDB_opt_FleeceAgm", resourceCulture);

	internal static string codingDB_opt_FoldWhenLockedUnfoldWhenIgnitionTurnedOn => ResourceManager.GetString("codingDB_opt_FoldWhenLockedUnfoldWhenIgnitionTurnedOn", resourceCulture);

	internal static string codingDB_opt_FoldWhenLockedUnfoldWhenUnlocked => ResourceManager.GetString("codingDB_opt_FoldWhenLockedUnfoldWhenUnlocked", resourceCulture);

	internal static string codingDB_opt_FontSeats => ResourceManager.GetString("codingDB_opt_FontSeats", resourceCulture);

	internal static string codingDB_opt_Fr => ResourceManager.GetString("codingDB_opt_Fr", resourceCulture);

	internal static string codingDB_opt_FreshSensitive => ResourceManager.GetString("codingDB_opt_FreshSensitive", resourceCulture);

	internal static string codingDB_opt_FrontCornerSensors => ResourceManager.GetString("codingDB_opt_FrontCornerSensors", resourceCulture);

	internal static string codingDB_opt_FullPower => ResourceManager.GetString("codingDB_opt_FullPower", resourceCulture);

	internal static string codingDB_opt_FullUsb => ResourceManager.GetString("codingDB_opt_FullUsb", resourceCulture);

	internal static string codingDB_opt_FullyLoaded => ResourceManager.GetString("codingDB_opt_FullyLoaded", resourceCulture);

	internal static string codingDB_opt_GallonsUk => ResourceManager.GetString("codingDB_opt_GallonsUk", resourceCulture);

	internal static string codingDB_opt_GallonsUs => ResourceManager.GetString("codingDB_opt_GallonsUs", resourceCulture);

	internal static string codingDB_opt_Gel => ResourceManager.GetString("codingDB_opt_Gel", resourceCulture);

	internal static string codingDB_opt_Greenline => ResourceManager.GetString("codingDB_opt_Greenline", resourceCulture);

	internal static string codingDB_opt_GreenlineGtd => ResourceManager.GetString("codingDB_opt_GreenlineGtd", resourceCulture);

	internal static string codingDB_opt_Hard => ResourceManager.GetString("codingDB_opt_Hard", resourceCulture);

	internal static string codingDB_opt_HarmanKardon => ResourceManager.GetString("codingDB_opt_HarmanKardon", resourceCulture);

	internal static string codingDB_opt_High => ResourceManager.GetString("codingDB_opt_High", resourceCulture);

	internal static string codingDB_opt_HighBeamAssist => ResourceManager.GetString("codingDB_opt_HighBeamAssist", resourceCulture);

	internal static string codingDB_opt_Higher => ResourceManager.GetString("codingDB_opt_Higher", resourceCulture);

	internal static string codingDB_opt_HighPower => ResourceManager.GetString("codingDB_opt_HighPower", resourceCulture);

	internal static string codingDB_opt_IncrementalControlledOverTime => ResourceManager.GetString("codingDB_opt_IncrementalControlledOverTime", resourceCulture);

	internal static string codingDB_opt_Internal => ResourceManager.GetString("codingDB_opt_Internal", resourceCulture);

	internal static string codingDB_opt_InternalGpsOutputOnCan => ResourceManager.GetString("codingDB_opt_InternalGpsOutputOnCan", resourceCulture);

	internal static string codingDB_opt_InternalGpsReceiver => ResourceManager.GetString("codingDB_opt_InternalGpsReceiver", resourceCulture);

	internal static string codingDB_opt_InternalIndividual => ResourceManager.GetString("codingDB_opt_InternalIndividual", resourceCulture);

	internal static string codingDB_opt_It => ResourceManager.GetString("codingDB_opt_It", resourceCulture);

	internal static string codingDB_opt_KeepActiveDependingOnParkingTime => ResourceManager.GetString("codingDB_opt_KeepActiveDependingOnParkingTime", resourceCulture);

	internal static string codingDB_opt_Kilometers => ResourceManager.GetString("codingDB_opt_Kilometers", resourceCulture);

	internal static string codingDB_opt_KmH => ResourceManager.GetString("codingDB_opt_KmH", resourceCulture);

	internal static string codingDB_opt_KmL => ResourceManager.GetString("codingDB_opt_KmL", resourceCulture);

	internal static string codingDB_opt_Kpa => ResourceManager.GetString("codingDB_opt_Kpa", resourceCulture);

	internal static string codingDB_opt_L100Km => ResourceManager.GetString("codingDB_opt_L100Km", resourceCulture);

	internal static string codingDB_opt_Late => ResourceManager.GetString("codingDB_opt_Late", resourceCulture);

	internal static string codingDB_opt_LaurinKlement => ResourceManager.GetString("codingDB_opt_LaurinKlement", resourceCulture);

	internal static string codingDB_opt_LeftSide => ResourceManager.GetString("codingDB_opt_LeftSide", resourceCulture);

	internal static string codingDB_opt_Level1 => ResourceManager.GetString("codingDB_opt_Level1", resourceCulture);

	internal static string codingDB_opt_Lighter => ResourceManager.GetString("codingDB_opt_Lighter", resourceCulture);

	internal static string codingDB_opt_Lightest => ResourceManager.GetString("codingDB_opt_Lightest", resourceCulture);

	internal static string codingDB_opt_LiIon => ResourceManager.GetString("codingDB_opt_LiIon", resourceCulture);

	internal static string codingDB_opt_Liter => ResourceManager.GetString("codingDB_opt_Liter", resourceCulture);

	internal static string codingDB_opt_LKGti => ResourceManager.GetString("codingDB_opt_LKGti", resourceCulture);

	internal static string codingDB_opt_LockWhenShifting => ResourceManager.GetString("codingDB_opt_LockWhenShifting", resourceCulture);

	internal static string codingDB_opt_LockWhenSpeedReaches => ResourceManager.GetString("codingDB_opt_LockWhenSpeedReaches", resourceCulture);

	internal static string codingDB_opt_Long => ResourceManager.GetString("codingDB_opt_Long", resourceCulture);

	internal static string codingDB_opt_LongPress => ResourceManager.GetString("codingDB_opt_LongPress", resourceCulture);

	internal static string codingDB_opt_LongPressUnlockButton => ResourceManager.GetString("codingDB_opt_LongPressUnlockButton", resourceCulture);

	internal static string codingDB_opt_Low => ResourceManager.GetString("codingDB_opt_Low", resourceCulture);

	internal static string codingDB_opt_Lower => ResourceManager.GetString("codingDB_opt_Lower", resourceCulture);

	internal static string codingDB_opt_LowNoise => ResourceManager.GetString("codingDB_opt_LowNoise", resourceCulture);

	internal static string codingDB_opt_MatrixBeam => ResourceManager.GetString("codingDB_opt_MatrixBeam", resourceCulture);

	internal static string codingDB_opt_Maximum => ResourceManager.GetString("codingDB_opt_Maximum", resourceCulture);

	internal static string codingDB_opt_Medium => ResourceManager.GetString("codingDB_opt_Medium", resourceCulture);

	internal static string codingDB_opt_Miles => ResourceManager.GetString("codingDB_opt_Miles", resourceCulture);

	internal static string codingDB_opt_Minimum => ResourceManager.GetString("codingDB_opt_Minimum", resourceCulture);

	internal static string codingDB_opt_MmDdYy => ResourceManager.GetString("codingDB_opt_MmDdYy", resourceCulture);

	internal static string codingDB_opt_MontecarloSwing23 => ResourceManager.GetString("codingDB_opt_MontecarloSwing23", resourceCulture);

	internal static string codingDB_opt_MpgUk => ResourceManager.GetString("codingDB_opt_MpgUk", resourceCulture);

	internal static string codingDB_opt_MpgUs => ResourceManager.GetString("codingDB_opt_MpgUs", resourceCulture);

	internal static string codingDB_opt_Mph => ResourceManager.GetString("codingDB_opt_Mph", resourceCulture);

	internal static string codingDB_opt_Narrow => ResourceManager.GetString("codingDB_opt_Narrow", resourceCulture);

	internal static string codingDB_opt_Ncap => ResourceManager.GetString("codingDB_opt_Ncap", resourceCulture);

	internal static string codingDB_opt_Ncap2 => ResourceManager.GetString("codingDB_opt_Ncap2", resourceCulture);

	internal static string codingDB_opt_Ncap2Enchaced => ResourceManager.GetString("codingDB_opt_Ncap2Enchaced", resourceCulture);

	internal static string codingDB_opt_NoAllocation => ResourceManager.GetString("codingDB_opt_NoAllocation", resourceCulture);

	internal static string codingDB_opt_NoBrandSound => ResourceManager.GetString("codingDB_opt_NoBrandSound", resourceCulture);

	internal static string codingDB_opt_NoLightAssist => ResourceManager.GetString("codingDB_opt_NoLightAssist", resourceCulture);

	internal static string codingDB_opt_Normal => ResourceManager.GetString("codingDB_opt_Normal", resourceCulture);

	internal static string codingDB_opt_NorthAmerica => ResourceManager.GetString("codingDB_opt_NorthAmerica", resourceCulture);

	internal static string codingDB_opt_NotActive => ResourceManager.GetString("codingDB_opt_NotActive", resourceCulture);

	internal static string codingDB_opt_NotAvailable => ResourceManager.GetString("codingDB_opt_NotAvailable", resourceCulture);

	internal static string codingDB_opt_Off => ResourceManager.GetString("codingDB_opt_Off", resourceCulture);

	internal static string codingDB_opt_Ops => ResourceManager.GetString("codingDB_opt_Ops", resourceCulture);

	internal static string codingDB_opt_Ops360 => ResourceManager.GetString("codingDB_opt_Ops360", resourceCulture);

	internal static string codingDB_opt_OriginalCamera => ResourceManager.GetString("codingDB_opt_OriginalCamera", resourceCulture);

	internal static string codingDB_opt_Psi => ResourceManager.GetString("codingDB_opt_Psi", resourceCulture);

	internal static string codingDB_opt_R => ResourceManager.GetString("codingDB_opt_R", resourceCulture);

	internal static string codingDB_opt_Radio => ResourceManager.GetString("codingDB_opt_Radio", resourceCulture);

	internal static string codingDB_opt_RearCornerSensors => ResourceManager.GetString("codingDB_opt_RearCornerSensors", resourceCulture);

	internal static string codingDB_opt_RearHatchOnly => ResourceManager.GetString("codingDB_opt_RearHatchOnly", resourceCulture);

	internal static string codingDB_opt_ResDisabled => ResourceManager.GetString("codingDB_opt_ResDisabled", resourceCulture);

	internal static string codingDB_opt_ResEnabled => ResourceManager.GetString("codingDB_opt_ResEnabled", resourceCulture);

	internal static string codingDB_opt_Reset => ResourceManager.GetString("codingDB_opt_Reset", resourceCulture);

	internal static string codingDB_opt_RightSide => ResourceManager.GetString("codingDB_opt_RightSide", resourceCulture);

	internal static string codingDB_opt_RLine2519 => ResourceManager.GetString("codingDB_opt_RLine2519", resourceCulture);

	internal static string codingDB_opt_RLineLogo => ResourceManager.GetString("codingDB_opt_RLineLogo", resourceCulture);

	internal static string codingDB_opt_RLogo => ResourceManager.GetString("codingDB_opt_RLogo", resourceCulture);

	internal static string codingDB_opt_RLogo2519 => ResourceManager.GetString("codingDB_opt_RLogo2519", resourceCulture);

	internal static string codingDB_opt_Ru => ResourceManager.GetString("codingDB_opt_Ru", resourceCulture);

	internal static string codingDB_opt_Scout => ResourceManager.GetString("codingDB_opt_Scout", resourceCulture);

	internal static string codingDB_opt_SelectionViaMenu => ResourceManager.GetString("codingDB_opt_SelectionViaMenu", resourceCulture);

	internal static string codingDB_opt_SingleClick => ResourceManager.GetString("codingDB_opt_SingleClick", resourceCulture);

	internal static string codingDB_opt_SinglePress => ResourceManager.GetString("codingDB_opt_SinglePress", resourceCulture);

	internal static string codingDB_opt_Slow => ResourceManager.GetString("codingDB_opt_Slow", resourceCulture);

	internal static string codingDB_opt_Sport => ResourceManager.GetString("codingDB_opt_Sport", resourceCulture);

	internal static string codingDB_opt_SportlineSwing3 => ResourceManager.GetString("codingDB_opt_SportlineSwing3", resourceCulture);

	internal static string codingDB_opt_Standard => ResourceManager.GetString("codingDB_opt_Standard", resourceCulture);

	internal static string codingDB_opt_Start => ResourceManager.GetString("codingDB_opt_Start", resourceCulture);

	internal static string codingDB_opt_Strong => ResourceManager.GetString("codingDB_opt_Strong", resourceCulture);

	internal static string codingDB_opt_TimeDependent => ResourceManager.GetString("codingDB_opt_TimeDependent", resourceCulture);

	internal static string codingDB_opt_Type1 => ResourceManager.GetString("codingDB_opt_Type1", resourceCulture);

	internal static string codingDB_opt_Type2 => ResourceManager.GetString("codingDB_opt_Type2", resourceCulture);

	internal static string codingDB_opt_Type3 => ResourceManager.GetString("codingDB_opt_Type3", resourceCulture);

	internal static string codingDB_opt_Ua => ResourceManager.GetString("codingDB_opt_Ua", resourceCulture);

	internal static string codingDB_opt_Uk => ResourceManager.GetString("codingDB_opt_Uk", resourceCulture);

	internal static string codingDB_opt_Ultracap => ResourceManager.GetString("codingDB_opt_Ultracap", resourceCulture);

	internal static string codingDB_opt_UnlockAllDoors => ResourceManager.GetString("codingDB_opt_UnlockAllDoors", resourceCulture);

	internal static string codingDB_opt_UnlockDriverDoorOn1StButtonPressUnlockAllDoorsOnSecondPress => ResourceManager.GetString("codingDB_opt_UnlockDriverDoorOn1StButtonPressUnlockAllDoorsOnSecondPress", resourceCulture);

	internal static string codingDB_opt_UnlockWhenDriverDoorOpened => ResourceManager.GetString("codingDB_opt_UnlockWhenDriverDoorOpened", resourceCulture);

	internal static string codingDB_opt_UnlockWhenShiftedToP => ResourceManager.GetString("codingDB_opt_UnlockWhenShiftedToP", resourceCulture);

	internal static string codingDB_opt_Us => ResourceManager.GetString("codingDB_opt_Us", resourceCulture);

	internal static string codingDB_opt_Usb => ResourceManager.GetString("codingDB_opt_Usb", resourceCulture);

	internal static string codingDB_opt_UsbCharge => ResourceManager.GetString("codingDB_opt_UsbCharge", resourceCulture);

	internal static string codingDB_opt_UsbFull => ResourceManager.GetString("codingDB_opt_UsbFull", resourceCulture);

	internal static string codingDB_opt_UsbFullIpod => ResourceManager.GetString("codingDB_opt_UsbFullIpod", resourceCulture);

	internal static string codingDB_opt_UsbIphone => ResourceManager.GetString("codingDB_opt_UsbIphone", resourceCulture);

	internal static string codingDB_opt_UsbIpod => ResourceManager.GetString("codingDB_opt_UsbIpod", resourceCulture);

	internal static string codingDB_opt_Variant1 => ResourceManager.GetString("codingDB_opt_Variant1", resourceCulture);

	internal static string codingDB_opt_Variant2 => ResourceManager.GetString("codingDB_opt_Variant2", resourceCulture);

	internal static string codingDB_opt_Variant3 => ResourceManager.GetString("codingDB_opt_Variant3", resourceCulture);

	internal static string codingDB_opt_Variant4 => ResourceManager.GetString("codingDB_opt_Variant4", resourceCulture);

	internal static string codingDB_opt_Variant5 => ResourceManager.GetString("codingDB_opt_Variant5", resourceCulture);

	internal static string codingDB_opt_Variant6 => ResourceManager.GetString("codingDB_opt_Variant6", resourceCulture);

	internal static string codingDB_opt_Variant7 => ResourceManager.GetString("codingDB_opt_Variant7", resourceCulture);

	internal static string codingDB_opt_Variant8 => ResourceManager.GetString("codingDB_opt_Variant8", resourceCulture);

	internal static string codingDB_opt_VeryLongPress => ResourceManager.GetString("codingDB_opt_VeryLongPress", resourceCulture);

	internal static string codingDB_opt_Vrs => ResourceManager.GetString("codingDB_opt_Vrs", resourceCulture);

	internal static string codingDB_opt_VrsHybrid => ResourceManager.GetString("codingDB_opt_VrsHybrid", resourceCulture);

	internal static string codingDB_opt_WarningOff => ResourceManager.GetString("codingDB_opt_WarningOff", resourceCulture);

	internal static string codingDB_opt_WarningOn => ResourceManager.GetString("codingDB_opt_WarningOn", resourceCulture);

	internal static string codingDB_opt_Weak => ResourceManager.GetString("codingDB_opt_Weak", resourceCulture);

	internal static string codingDB_opt_Wet => ResourceManager.GetString("codingDB_opt_Wet", resourceCulture);

	internal static string codingDB_opt_Wide => ResourceManager.GetString("codingDB_opt_Wide", resourceCulture);

	internal static string codingDB_opt_Winding12Volt => ResourceManager.GetString("codingDB_opt_Winding12Volt", resourceCulture);

	internal static string codingDB_opt_Winding6Volt => ResourceManager.GetString("codingDB_opt_Winding6Volt", resourceCulture);

	internal static string codingDB_opt_YyMmDd => ResourceManager.GetString("codingDB_opt_YyMmDd", resourceCulture);

	internal static string codingDB_OpticalFeedbackUse3RdBrakeLight_Name => ResourceManager.GetString("codingDB_OpticalFeedbackUse3RdBrakeLight_Name", resourceCulture);

	internal static string codingDB_OpticalFeedbackWhenComfortClosingWindows_Name => ResourceManager.GetString("codingDB_OpticalFeedbackWhenComfortClosingWindows_Name", resourceCulture);

	internal static string codingDB_OpticalFeedbackWhenLocking_Name => ResourceManager.GetString("codingDB_OpticalFeedbackWhenLocking_Name", resourceCulture);

	internal static string codingDB_OvertakingFromTheRightPreventionWhenUsingAcc_Description => ResourceManager.GetString("codingDB_OvertakingFromTheRightPreventionWhenUsingAcc_Description", resourceCulture);

	internal static string codingDB_OvertakingFromTheRightPreventionWhenUsingAcc_Name => ResourceManager.GetString("codingDB_OvertakingFromTheRightPreventionWhenUsingAcc_Name", resourceCulture);

	internal static string codingDB_PairingStatus => ResourceManager.GetString("codingDB_PairingStatus", resourceCulture);

	internal static string codingDB_PairingStatus_NotPaired => ResourceManager.GetString("codingDB_PairingStatus_NotPaired", resourceCulture);

	internal static string codingDB_PanicAlarmFunction_InnerDescription => ResourceManager.GetString("codingDB_PanicAlarmFunction_InnerDescription", resourceCulture);

	internal static string codingDB_PanicAlarmFunction_Name => ResourceManager.GetString("codingDB_PanicAlarmFunction_Name", resourceCulture);

	internal static string codingDB_PanicFunction_InnerDescription => ResourceManager.GetString("codingDB_PanicFunction_InnerDescription", resourceCulture);

	internal static string codingDB_PanicFunction_Name => ResourceManager.GetString("codingDB_PanicFunction_Name", resourceCulture);

	internal static string codingDB_ParkAssistDeactivationSpeed_Name => ResourceManager.GetString("codingDB_ParkAssistDeactivationSpeed_Name", resourceCulture);

	internal static string codingDB_ParkingSensorsActiveInNeutralN_Name => ResourceManager.GetString("codingDB_ParkingSensorsActiveInNeutralN_Name", resourceCulture);

	internal static string codingDB_ParkingSensorsVolume_Name => ResourceManager.GetString("codingDB_ParkingSensorsVolume_Name", resourceCulture);

	internal static string codingDB_ParkWindshieldWipersAfterIgnitionTurnedOff_Name => ResourceManager.GetString("codingDB_ParkWindshieldWipersAfterIgnitionTurnedOff_Name", resourceCulture);

	internal static string codingDB_ParkWipersWhenOpeningHood_Name => ResourceManager.GetString("codingDB_ParkWipersWhenOpeningHood_Name", resourceCulture);

	internal static string codingDB_PassengerDoorComfortClosingAndOpening_Description => ResourceManager.GetString("codingDB_PassengerDoorComfortClosingAndOpening_Description", resourceCulture);

	internal static string codingDB_PassengerDoorComfortClosingAndOpening_Name => ResourceManager.GetString("codingDB_PassengerDoorComfortClosingAndOpening_Name", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel1HighThreshold_Description => ResourceManager.GetString("codingDB_PassengerSeatFanLevel1HighThreshold_Description", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel1HighThreshold_Name => ResourceManager.GetString("codingDB_PassengerSeatFanLevel1HighThreshold_Name", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel1LowThreshold_Description => ResourceManager.GetString("codingDB_PassengerSeatFanLevel1LowThreshold_Description", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel1LowThreshold_Name => ResourceManager.GetString("codingDB_PassengerSeatFanLevel1LowThreshold_Name", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel2HighThreshold_Description => ResourceManager.GetString("codingDB_PassengerSeatFanLevel2HighThreshold_Description", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel2HighThreshold_Name => ResourceManager.GetString("codingDB_PassengerSeatFanLevel2HighThreshold_Name", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel2LowThreshold_Description => ResourceManager.GetString("codingDB_PassengerSeatFanLevel2LowThreshold_Description", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel2LowThreshold_Name => ResourceManager.GetString("codingDB_PassengerSeatFanLevel2LowThreshold_Name", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel3HighThreshold_Description => ResourceManager.GetString("codingDB_PassengerSeatFanLevel3HighThreshold_Description", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel3HighThreshold_Name => ResourceManager.GetString("codingDB_PassengerSeatFanLevel3HighThreshold_Name", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel3LowThreshold_Description => ResourceManager.GetString("codingDB_PassengerSeatFanLevel3LowThreshold_Description", resourceCulture);

	internal static string codingDB_PassengerSeatFanLevel3LowThreshold_Name => ResourceManager.GetString("codingDB_PassengerSeatFanLevel3LowThreshold_Name", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel1HighTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel1HighTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel1HighTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel1HighTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel1LowTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel1LowTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel1LowTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel1LowTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel2HighTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel2HighTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel2HighTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel2HighTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel2LowTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel2LowTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel2LowTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel2LowTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel3HighTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel3HighTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel3HighTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel3HighTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel3LowTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel3LowTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_PassengerSeatHeatLevel3LowTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_PassengerSeatHeatLevel3LowTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_PassengetSeatAdjustmentWithDriversSeatKeysSeatSymmetryStep12_Name => ResourceManager.GetString("codingDB_PassengetSeatAdjustmentWithDriversSeatKeysSeatSymmetryStep12_Name", resourceCulture);

	internal static string codingDB_PassengetSeatAdjustmentWithDriversSeatKeysSeatSymmetryStep22_Name => ResourceManager.GetString("codingDB_PassengetSeatAdjustmentWithDriversSeatKeysSeatSymmetryStep22_Name", resourceCulture);

	internal static string codingDB_PersonalizationActivation_Description => ResourceManager.GetString("codingDB_PersonalizationActivation_Description", resourceCulture);

	internal static string codingDB_PersonalizationActivation_InnerDescription => ResourceManager.GetString("codingDB_PersonalizationActivation_InnerDescription", resourceCulture);

	internal static string codingDB_PersonalizationActivation_Name => ResourceManager.GetString("codingDB_PersonalizationActivation_Name", resourceCulture);

	internal static string codingDB_PersonalizationIncludeIndividualProfileSettings => ResourceManager.GetString("codingDB_PersonalizationIncludeIndividualProfileSettings", resourceCulture);

	internal static string codingDB_PersonalizationPatchForDriverSeatWithMemoryFunction_Name => ResourceManager.GetString("codingDB_PersonalizationPatchForDriverSeatWithMemoryFunction_Name", resourceCulture);

	internal static string codingDB_PointerTestStaging_Name => ResourceManager.GetString("codingDB_PointerTestStaging_Name", resourceCulture);

	internal static string codingDB_PoliteFlashersLaneChangeTurnSignal_Name => ResourceManager.GetString("codingDB_PoliteFlashersLaneChangeTurnSignal_Name", resourceCulture);

	internal static string codingDB_PowerSteeringSupportPower_Name => ResourceManager.GetString("codingDB_PowerSteeringSupportPower_Name", resourceCulture);

	internal static string codingDB_PreventAllDoorOpeningWithKessy_Name => ResourceManager.GetString("codingDB_PreventAllDoorOpeningWithKessy_Name", resourceCulture);

	internal static string codingDB_PreventFrontDoorOpeningWithKessy_Description => ResourceManager.GetString("codingDB_PreventFrontDoorOpeningWithKessy_Description", resourceCulture);

	internal static string codingDB_PreventFrontDoorOpeningWithKessy_Name => ResourceManager.GetString("codingDB_PreventFrontDoorOpeningWithKessy_Name", resourceCulture);

	internal static string codingDB_ProfileFunctionForFoldingMirrors_Name => ResourceManager.GetString("codingDB_ProfileFunctionForFoldingMirrors_Name", resourceCulture);

	internal static string codingDB_PutRightMirrorDownWhenReversingMirrorsWithMemoryFunction_Name => ResourceManager.GetString("codingDB_PutRightMirrorDownWhenReversingMirrorsWithMemoryFunction_Name", resourceCulture);

	internal static string codingDB_PutRightMirrorDownWhenReversingMirrorsWithoutMemoryFunction_Name => ResourceManager.GetString("codingDB_PutRightMirrorDownWhenReversingMirrorsWithoutMemoryFunction_Name", resourceCulture);

	internal static string codingDB_RDKSSensorIdLearning_Description => ResourceManager.GetString("codingDB_RDKSSensorIdLearning_Description", resourceCulture);

	internal static string codingDB_RDKSSensorIdLearning_Name => ResourceManager.GetString("codingDB_RDKSSensorIdLearning_Name", resourceCulture);

	internal static string codingDB_RDKSSensorLearning_Description => ResourceManager.GetString("codingDB_RDKSSensorLearning_Description", resourceCulture);

	internal static string codingDB_RDKSSensorLearning_Name => ResourceManager.GetString("codingDB_RDKSSensorLearning_Name", resourceCulture);

	internal static string codingDB_RearBlinker_Animate_Name => ResourceManager.GetString("codingDB_RearBlinker_Animate_Name", resourceCulture);

	internal static string codingDB_RearBlinker_Description => ResourceManager.GetString("codingDB_RearBlinker_Description", resourceCulture);

	internal static string codingDB_RearCameraInstalled_Description => ResourceManager.GetString("codingDB_RearCameraInstalled_Description", resourceCulture);

	internal static string codingDB_RearCameraInstalled_Name => ResourceManager.GetString("codingDB_RearCameraInstalled_Name", resourceCulture);

	internal static string codingDB_RearCameraWasherButton_Name => ResourceManager.GetString("codingDB_RearCameraWasherButton_Name", resourceCulture);

	internal static string codingDB_RearFogLightsActivateBothRearFogLightOnlySkodaOctaviaA7_Name => ResourceManager.GetString("codingDB_RearFogLightsActivateBothRearFogLightOnlySkodaOctaviaA7_Name", resourceCulture);

	internal static string codingDB_RearFogLightsTurnedOnWarningWhenReachingSpeedLimit_Description => ResourceManager.GetString("codingDB_RearFogLightsTurnedOnWarningWhenReachingSpeedLimit_Description", resourceCulture);

	internal static string codingDB_RearFogLightsTurnedOnWarningWhenReachingSpeedLimit_Name => ResourceManager.GetString("codingDB_RearFogLightsTurnedOnWarningWhenReachingSpeedLimit_Name", resourceCulture);

	internal static string codingDB_RearGlassHeaterTemperatureThresholdC_Description => ResourceManager.GetString("codingDB_RearGlassHeaterTemperatureThresholdC_Description", resourceCulture);

	internal static string codingDB_RearGlassHeaterTemperatureThresholdC_Name => ResourceManager.GetString("codingDB_RearGlassHeaterTemperatureThresholdC_Name", resourceCulture);

	internal static string codingDB_RearGlassHeaterTimeBeforeTurningOffSeconds_Description => ResourceManager.GetString("codingDB_RearGlassHeaterTimeBeforeTurningOffSeconds_Description", resourceCulture);

	internal static string codingDB_RearGlassHeaterTimeBeforeTurningOffSeconds_Name => ResourceManager.GetString("codingDB_RearGlassHeaterTimeBeforeTurningOffSeconds_Name", resourceCulture);

	internal static string codingDB_RearHatchCloseAssistance_Name => ResourceManager.GetString("codingDB_RearHatchCloseAssistance_Name", resourceCulture);

	internal static string codingDB_RearHatchMaxOpenHeight_Name => ResourceManager.GetString("codingDB_RearHatchMaxOpenHeight_Name", resourceCulture);

	internal static string codingDB_RearHatchOpenAssistance_Name => ResourceManager.GetString("codingDB_RearHatchOpenAssistance_Name", resourceCulture);

	internal static string codingDB_RearParkingSensorRange_Name => ResourceManager.GetString("codingDB_RearParkingSensorRange_Name", resourceCulture);

	internal static string codingDB_RearParkingSensorsActiveInNeutralNOrForwardDriveDGearEngaged_Name => ResourceManager.GetString("codingDB_RearParkingSensorsActiveInNeutralNOrForwardDriveDGearEngaged_Name", resourceCulture);

	internal static string codingDB_RearSideLightsAudiStyleCompatibilitySkodaKodiaq_Description => ResourceManager.GetString("codingDB_RearSideLightsAudiStyleCompatibilitySkodaKodiaq_Description", resourceCulture);

	internal static string codingDB_RearSideLightsAudiStyleCompatibilitySkodaKodiaq_Name => ResourceManager.GetString("codingDB_RearSideLightsAudiStyleCompatibilitySkodaKodiaq_Name", resourceCulture);

	internal static string codingDB_RearSideLightsBlinkWithTurnLightsVwTiguanIi3DLed_Name => ResourceManager.GetString("codingDB_RearSideLightsBlinkWithTurnLightsVwTiguanIi3DLed_Name", resourceCulture);

	internal static string codingDB_RearSideLightsDimmWhileTurnLightsAreActiveAudiStyleForVwTiguanIiWith3DLed_Name => ResourceManager.GetString("codingDB_RearSideLightsDimmWhileTurnLightsAreActiveAudiStyleForVwTiguanIiWith3DLed_Name", resourceCulture);

	internal static string codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrls_Name => ResourceManager.GetString("codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrls_Name", resourceCulture);

	internal static string codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrlsForVwTiguanIiWith3DLed_Name => ResourceManager.GetString("codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrlsForVwTiguanIiWith3DLed_Name", resourceCulture);

	internal static string codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrlsForVwTiguanIiWithLed_Name => ResourceManager.GetString("codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrlsForVwTiguanIiWithLed_Name", resourceCulture);

	internal static string codingDB_RearSideLightsWinkWithRearTurnLights_Name => ResourceManager.GetString("codingDB_RearSideLightsWinkWithRearTurnLights_Name", resourceCulture);

	internal static string codingDB_RearSideLightsWinkWithTurnLightsForSeatLeon5F_Name => ResourceManager.GetString("codingDB_RearSideLightsWinkWithTurnLightsForSeatLeon5F_Name", resourceCulture);

	internal static string codingDB_RearViewCamera_Name => ResourceManager.GetString("codingDB_RearViewCamera_Name", resourceCulture);

	internal static string codingDB_RearWiperAutomaticFunction_Name => ResourceManager.GetString("codingDB_RearWiperAutomaticFunction_Name", resourceCulture);

	internal static string codingDB_RearWiperComfortFunction_Name => ResourceManager.GetString("codingDB_RearWiperComfortFunction_Name", resourceCulture);

	internal static string codingDB_ReduceWasherDelay_Name => ResourceManager.GetString("codingDB_ReduceWasherDelay_Name", resourceCulture);

	internal static string codingDB_RegionSettingsPart1Mib3Only_InnerDescription => ResourceManager.GetString("codingDB_RegionSettingsPart1Mib3Only_InnerDescription", resourceCulture);

	internal static string codingDB_RegionSettingsPart1Mib3Only_Name => ResourceManager.GetString("codingDB_RegionSettingsPart1Mib3Only_Name", resourceCulture);

	internal static string codingDB_RegionSettingsPart2Mib3Only_InnerDescription => ResourceManager.GetString("codingDB_RegionSettingsPart2Mib3Only_InnerDescription", resourceCulture);

	internal static string codingDB_RegionSettingsPart2Mib3Only_Name => ResourceManager.GetString("codingDB_RegionSettingsPart2Mib3Only_Name", resourceCulture);

	internal static string codingDB_ReLockDoorsIfCarWasUnlockedButDoorWasntOpenedWithinPeriodOfTime_Name => ResourceManager.GetString("codingDB_ReLockDoorsIfCarWasUnlockedButDoorWasntOpenedWithinPeriodOfTime_Name", resourceCulture);

	internal static string codingDB_RememberEcoMode_InnerDescription => ResourceManager.GetString("codingDB_RememberEcoMode_InnerDescription", resourceCulture);

	internal static string codingDB_RememberEcoMode_Name => ResourceManager.GetString("codingDB_RememberEcoMode_Name", resourceCulture);

	internal static string codingDB_RemoteKeyLowBatteryWarning_Name => ResourceManager.GetString("codingDB_RemoteKeyLowBatteryWarning_Name", resourceCulture);

	internal static string codingDB_RequiresDriverSeatWithMemoryFunction_Name => ResourceManager.GetString("codingDB_RequiresDriverSeatWithMemoryFunction_Name", resourceCulture);

	internal static string codingDB_ResetInspectionServiceReminder_Description => ResourceManager.GetString("codingDB_ResetInspectionServiceReminder_Description", resourceCulture);

	internal static string codingDB_ResetInspectionServiceReminder_Name => ResourceManager.GetString("codingDB_ResetInspectionServiceReminder_Name", resourceCulture);

	internal static string codingDB_ResetOilServiceReminder_Description => ResourceManager.GetString("codingDB_ResetOilServiceReminder_Description", resourceCulture);

	internal static string codingDB_ResetOilServiceReminder_Name => ResourceManager.GetString("codingDB_ResetOilServiceReminder_Name", resourceCulture);

	internal static string codingDB_ResetServiceIntervalReminder_Name => ResourceManager.GetString("codingDB_ResetServiceIntervalReminder_Name", resourceCulture);

	internal static string codingDB_ResetValueForNextMileageDependentInspectionKm_Name => ResourceManager.GetString("codingDB_ResetValueForNextMileageDependentInspectionKm_Name", resourceCulture);

	internal static string codingDB_ResetValueForNextTimeDependentInspectionDays_Name => ResourceManager.GetString("codingDB_ResetValueForNextTimeDependentInspectionDays_Name", resourceCulture);

	internal static string codingDB_RestartMutltimediaSystem_Description => ResourceManager.GetString("codingDB_RestartMutltimediaSystem_Description", resourceCulture);

	internal static string codingDB_RestartMutltimediaSystem_Name => ResourceManager.GetString("codingDB_RestartMutltimediaSystem_Name", resourceCulture);

	internal static string codingDB_RetentionOfDriverSSeatHeaterLevel_Name => ResourceManager.GetString("codingDB_RetentionOfDriverSSeatHeaterLevel_Name", resourceCulture);

	internal static string codingDB_RetentionOfPassengerSSeatHeaterLevel_Name => ResourceManager.GetString("codingDB_RetentionOfPassengerSSeatHeaterLevel_Name", resourceCulture);

	internal static string codingDB_RLogo_Name => ResourceManager.GetString("codingDB_RLogo_Name", resourceCulture);

	internal static string codingDB_RoadSignDetectionNavigationPatch_Description => ResourceManager.GetString("codingDB_RoadSignDetectionNavigationPatch_Description", resourceCulture);

	internal static string codingDB_RoadSignDetectionNavigationPatch_Name => ResourceManager.GetString("codingDB_RoadSignDetectionNavigationPatch_Name", resourceCulture);

	internal static string codingDB_RunningEngineIndicator => ResourceManager.GetString("codingDB_RunningEngineIndicator", resourceCulture);

	internal static string codingDB_SaveAirRecirculationStateAfterTurningOffIgnition_Name => ResourceManager.GetString("codingDB_SaveAirRecirculationStateAfterTurningOffIgnition_Name", resourceCulture);

	internal static string codingDB_SaveStateOfHighBeamAssistAfterTurningOffIgnition_Name => ResourceManager.GetString("codingDB_SaveStateOfHighBeamAssistAfterTurningOffIgnition_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint1BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint1BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint1SensorValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint1SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint2BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint2BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint2SensorValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint2SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint3BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint3BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint3SensorValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint3SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint4BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint4BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint4SensorValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint4SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint5BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint5BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint5SensorValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint5SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint6BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint6BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesDayBrightnessCalibrationPoint6SensorValue_Name => ResourceManager.GetString("codingDB_ScalesDayBrightnessCalibrationPoint6SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint1BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint1BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint1SensorValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint1SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint2BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint2BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint2SensorValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint2SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint3BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint3BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint3SensorValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint3SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint4BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint4BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint4SensorValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint4SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint5BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint5BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint5SensorValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint5SensorValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint6BrightnessValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint6BrightnessValue_Name", resourceCulture);

	internal static string codingDB_ScalesNightBrightnessCalibrationPoint6SensorValue_Name => ResourceManager.GetString("codingDB_ScalesNightBrightnessCalibrationPoint6SensorValue_Name", resourceCulture);

	internal static string codingDB_SeatBeltIndicator_Name => ResourceManager.GetString("codingDB_SeatBeltIndicator_Name", resourceCulture);

	internal static string codingDB_SeatBeltsAlerts_Name => ResourceManager.GetString("codingDB_SeatBeltsAlerts_Name", resourceCulture);

	internal static string codingDB_SeatBeltsAlertsStyle_Name => ResourceManager.GetString("codingDB_SeatBeltsAlertsStyle_Name", resourceCulture);

	internal static string codingDB_SeatBeltWarningSoundDriver_Name => ResourceManager.GetString("codingDB_SeatBeltWarningSoundDriver_Name", resourceCulture);

	internal static string codingDB_SeatBeltWarningSoundPassenger_Name => ResourceManager.GetString("codingDB_SeatBeltWarningSoundPassenger_Name", resourceCulture);

	internal static string codingDB_SeatBeltWarningSoundRearPassengers_Name => ResourceManager.GetString("codingDB_SeatBeltWarningSoundRearPassengers_Name", resourceCulture);

	internal static string codingDB_SeatHeaterPerformanceReduction_Name => ResourceManager.GetString("codingDB_SeatHeaterPerformanceReduction_Name", resourceCulture);

	internal static string codingDB_SeatHeaterPerformanceReductionDriver_Name => ResourceManager.GetString("codingDB_SeatHeaterPerformanceReductionDriver_Name", resourceCulture);

	internal static string codingDB_SeatHeaterPerformanceReductionPassenger_Name => ResourceManager.GetString("codingDB_SeatHeaterPerformanceReductionPassenger_Name", resourceCulture);

	internal static string codingDB_SeatMemoryActivationTrigger => ResourceManager.GetString("codingDB_SeatMemoryActivationTrigger", resourceCulture);

	internal static string codingDB_SecondPhone => ResourceManager.GetString("codingDB_SecondPhone", resourceCulture);

	internal static string codingDB_SecurityAlarmControledByKeyMechanism_InnerDescription => ResourceManager.GetString("codingDB_SecurityAlarmControledByKeyMechanism_InnerDescription", resourceCulture);

	internal static string codingDB_SecurityAlarmControledByKeyMechanism_Name => ResourceManager.GetString("codingDB_SecurityAlarmControledByKeyMechanism_Name", resourceCulture);

	internal static string codingDB_Sensitive_Name => ResourceManager.GetString("codingDB_Sensitive_Name", resourceCulture);

	internal static string codingDB_ServiceIntervalReminderState_Description => ResourceManager.GetString("codingDB_ServiceIntervalReminderState_Description", resourceCulture);

	internal static string codingDB_ServiceIntervalReminderState_Name => ResourceManager.GetString("codingDB_ServiceIntervalReminderState_Name", resourceCulture);

	internal static string codingDB_ServiceRegenerationOfParticulateFilterDpfWhileDriving_Description => ResourceManager.GetString("codingDB_ServiceRegenerationOfParticulateFilterDpfWhileDriving_Description", resourceCulture);

	internal static string codingDB_ServiceRegenerationOfParticulateFilterDpfWhileDriving_Name => ResourceManager.GetString("codingDB_ServiceRegenerationOfParticulateFilterDpfWhileDriving_Name", resourceCulture);

	internal static string codingDB_Short_Name => ResourceManager.GetString("codingDB_Short_Name", resourceCulture);

	internal static string codingDB_ShowAcceleration_Name => ResourceManager.GetString("codingDB_ShowAcceleration_Name", resourceCulture);

	internal static string codingDB_ShowAmbientTemperature_Name => ResourceManager.GetString("codingDB_ShowAmbientTemperature_Name", resourceCulture);

	internal static string codingDB_ShowFreeSpaceInFuelTankInTheDashboard_Name => ResourceManager.GetString("codingDB_ShowFreeSpaceInFuelTankInTheDashboard_Name", resourceCulture);

	internal static string codingDB_ShowLapTimer_Name => ResourceManager.GetString("codingDB_ShowLapTimer_Name", resourceCulture);

	internal static string codingDB_ShowOffroadScreenInMultimediaSystem_InnerDescription => ResourceManager.GetString("codingDB_ShowOffroadScreenInMultimediaSystem_InnerDescription", resourceCulture);

	internal static string codingDB_ShowOffroadScreenInMultimediaSystem_Name => ResourceManager.GetString("codingDB_ShowOffroadScreenInMultimediaSystem_Name", resourceCulture);

	internal static string codingDB_ShowWarningWhenSpeed120KmH75Mph_Name => ResourceManager.GetString("codingDB_ShowWarningWhenSpeed120KmH75Mph_Name", resourceCulture);

	internal static string codingDB_SideMirrorLightsTurnOnWith360CameraAreaview_Description => ResourceManager.GetString("codingDB_SideMirrorLightsTurnOnWith360CameraAreaview_Description", resourceCulture);

	internal static string codingDB_SideMirrorLightsTurnOnWith360CameraAreaview_Name => ResourceManager.GetString("codingDB_SideMirrorLightsTurnOnWith360CameraAreaview_Name", resourceCulture);

	internal static string codingDB_SignalHorn_Name => ResourceManager.GetString("codingDB_SignalHorn_Name", resourceCulture);

	internal static string codingDB_Siren_Name => ResourceManager.GetString("codingDB_Siren_Name", resourceCulture);

	internal static string codingDB_SkodaOnlyIndividualSoundProcessingPreset_Description => ResourceManager.GetString("codingDB_SkodaOnlyIndividualSoundProcessingPreset_Description", resourceCulture);

	internal static string codingDB_SkodaOnlyIndividualSoundProcessingPreset_Name => ResourceManager.GetString("codingDB_SkodaOnlyIndividualSoundProcessingPreset_Name", resourceCulture);

	internal static string codingDB_SmartKeyLocationToAllowEngineStart_Name => ResourceManager.GetString("codingDB_SmartKeyLocationToAllowEngineStart_Name", resourceCulture);

	internal static string codingDB_SmartKeySystem_Name => ResourceManager.GetString("codingDB_SmartKeySystem_Name", resourceCulture);

	internal static string codingDB_SmoothTurnOnButtonsLight_Name => ResourceManager.GetString("codingDB_SmoothTurnOnButtonsLight_Name", resourceCulture);

	internal static string codingDB_SmsMenuInMultimedia_Description => ResourceManager.GetString("codingDB_SmsMenuInMultimedia_Description", resourceCulture);

	internal static string codingDB_SmsMenuInMultimedia_InnerDescription => ResourceManager.GetString("codingDB_SmsMenuInMultimedia_InnerDescription", resourceCulture);

	internal static string codingDB_SmsMenuInMultimedia_Name => ResourceManager.GetString("codingDB_SmsMenuInMultimedia_Name", resourceCulture);

	internal static string codingDB_SootEntry => ResourceManager.GetString("codingDB_SootEntry", resourceCulture);

	internal static string codingDB_SoundBeepWhenClosingOpeningTailgateWithElectricActuator_Name => ResourceManager.GetString("codingDB_SoundBeepWhenClosingOpeningTailgateWithElectricActuator_Name", resourceCulture);

	internal static string codingDB_SoundBeepWhenOpeningClosingRearHatch_Name => ResourceManager.GetString("codingDB_SoundBeepWhenOpeningClosingRearHatch_Name", resourceCulture);

	internal static string codingDB_SoundBeepWhenOpeningClosingWindowsUsingRemoteKey_Name => ResourceManager.GetString("codingDB_SoundBeepWhenOpeningClosingWindowsUsingRemoteKey_Name", resourceCulture);

	internal static string codingDB_SoundFeedbackWhenHvacButtonsPressed_Description => ResourceManager.GetString("codingDB_SoundFeedbackWhenHvacButtonsPressed_Description", resourceCulture);

	internal static string codingDB_SoundFeedbackWhenHvacButtonsPressed_Name => ResourceManager.GetString("codingDB_SoundFeedbackWhenHvacButtonsPressed_Name", resourceCulture);

	internal static string codingDB_SoundProcessingPreset_Description => ResourceManager.GetString("codingDB_SoundProcessingPreset_Description", resourceCulture);

	internal static string codingDB_SoundProcessingPreset_InnerDescription => ResourceManager.GetString("codingDB_SoundProcessingPreset_InnerDescription", resourceCulture);

	internal static string codingDB_SoundProcessingPreset_InnerDescriptionWarningMIB2 => ResourceManager.GetString("codingDB_SoundProcessingPreset_InnerDescriptionWarningMIB2", resourceCulture);

	internal static string codingDB_SoundProcessingPreset_Name => ResourceManager.GetString("codingDB_SoundProcessingPreset_Name", resourceCulture);

	internal static string codingDB_SoundSystemTypeMib2_Description => ResourceManager.GetString("codingDB_SoundSystemTypeMib2_Description", resourceCulture);

	internal static string codingDB_SoundSystemTypeMib2_InnerDescription => ResourceManager.GetString("codingDB_SoundSystemTypeMib2_InnerDescription", resourceCulture);

	internal static string codingDB_SoundSystemTypeMib2_Name => ResourceManager.GetString("codingDB_SoundSystemTypeMib2_Name", resourceCulture);

	internal static string codingDB_SoundWarningWhenHeadlightsAreLeftTurnedOn_Name => ResourceManager.GetString("codingDB_SoundWarningWhenHeadlightsAreLeftTurnedOn_Name", resourceCulture);

	internal static string codingDB_SoundWarningWhenKeyIsOutOfTheCarWhileIgnitionIsOn_Name => ResourceManager.GetString("codingDB_SoundWarningWhenKeyIsOutOfTheCarWhileIgnitionIsOn_Name", resourceCulture);

	internal static string codingDB_SoundWarningWhenKeyLeftInTheCar_Name => ResourceManager.GetString("codingDB_SoundWarningWhenKeyLeftInTheCar_Name", resourceCulture);

	internal static string codingDB_SoundWarningWhenSunroofIsStillOpenWhenLockingDoors_Name => ResourceManager.GetString("codingDB_SoundWarningWhenSunroofIsStillOpenWhenLockingDoors_Name", resourceCulture);

	internal static string codingDB_SpeedWarning => ResourceManager.GetString("codingDB_SpeedWarning", resourceCulture);

	internal static string codingDB_StandardFrontAxlePressureX10Kpa_Description => ResourceManager.GetString("codingDB_StandardFrontAxlePressureX10Kpa_Description", resourceCulture);

	internal static string codingDB_StandardFrontAxlePressureX10Kpa_InnerDescription => ResourceManager.GetString("codingDB_StandardFrontAxlePressureX10Kpa_InnerDescription", resourceCulture);

	internal static string codingDB_StandardFrontAxlePressureX10Kpa_Name => ResourceManager.GetString("codingDB_StandardFrontAxlePressureX10Kpa_Name", resourceCulture);

	internal static string codingDB_StandardRearAxlePressureX10Kpa_Description => ResourceManager.GetString("codingDB_StandardRearAxlePressureX10Kpa_Description", resourceCulture);

	internal static string codingDB_StandardRearAxlePressureX10Kpa_InnerDescription => ResourceManager.GetString("codingDB_StandardRearAxlePressureX10Kpa_InnerDescription", resourceCulture);

	internal static string codingDB_StandardRearAxlePressureX10Kpa_Name => ResourceManager.GetString("codingDB_StandardRearAxlePressureX10Kpa_Name", resourceCulture);

	internal static string codingDB_StartEngineButtonHeartBeatPulsatingLight_Name => ResourceManager.GetString("codingDB_StartEngineButtonHeartBeatPulsatingLight_Name", resourceCulture);

	internal static string codingDB_StartingVibrationReductionAsrAdaptation_Name => ResourceManager.GetString("codingDB_StartingVibrationReductionAsrAdaptation_Name", resourceCulture);

	internal static string codingDB_StartStopFunction_Description => ResourceManager.GetString("codingDB_StartStopFunction_Description", resourceCulture);

	internal static string codingDB_StartStopFunction_Name => ResourceManager.GetString("codingDB_StartStopFunction_Name", resourceCulture);

	internal static string codingDB_StartStopFunctionDeactivationClimateUnitMethod_Description => ResourceManager.GetString("codingDB_StartStopFunctionDeactivationClimateUnitMethod_Description", resourceCulture);

	internal static string codingDB_StartStopFunctionDeactivationClimateUnitMethod_Name => ResourceManager.GetString("codingDB_StartStopFunctionDeactivationClimateUnitMethod_Name", resourceCulture);

	internal static string codingDB_StartStopFunctionDeactivationTemperatureMethod_Description => ResourceManager.GetString("codingDB_StartStopFunctionDeactivationTemperatureMethod_Description", resourceCulture);

	internal static string codingDB_StartStopFunctionDeactivationTemperatureMethod_Name => ResourceManager.GetString("codingDB_StartStopFunctionDeactivationTemperatureMethod_Name", resourceCulture);

	internal static string codingDB_StartStopFunctionDeactivationVoltageMethod_Description => ResourceManager.GetString("codingDB_StartStopFunctionDeactivationVoltageMethod_Description", resourceCulture);

	internal static string codingDB_StartStopFunctionDeactivationVoltageMethod_Name => ResourceManager.GetString("codingDB_StartStopFunctionDeactivationVoltageMethod_Name", resourceCulture);

	internal static string codingDB_StartupScreenBageForMultimediaSystem_Name => ResourceManager.GetString("codingDB_StartupScreenBageForMultimediaSystem_Name", resourceCulture);

	internal static string codingDB_StartupScreenForDashboard_Description => ResourceManager.GetString("codingDB_StartupScreenForDashboard_Description", resourceCulture);

	internal static string codingDB_StartupScreenForDashboard_Name => ResourceManager.GetString("codingDB_StartupScreenForDashboard_Name", resourceCulture);

	internal static string codingDB_StartupScreenForMultimediaSystem_Description => ResourceManager.GetString("codingDB_StartupScreenForMultimediaSystem_Description", resourceCulture);

	internal static string codingDB_StartupScreenForMultimediaSystem_InnerDescription => ResourceManager.GetString("codingDB_StartupScreenForMultimediaSystem_InnerDescription", resourceCulture);

	internal static string codingDB_StartupScreenForMultimediaSystem_Name => ResourceManager.GetString("codingDB_StartupScreenForMultimediaSystem_Name", resourceCulture);

	internal static string codingDB_SteeringMode_Name => ResourceManager.GetString("codingDB_SteeringMode_Name", resourceCulture);

	internal static string codingDB_SteeringModeSelectionActivation_Name => ResourceManager.GetString("codingDB_SteeringModeSelectionActivation_Name", resourceCulture);

	internal static string codingDB_SteeringWheelHeater3Levels1Level_Name => ResourceManager.GetString("codingDB_SteeringWheelHeater3Levels1Level_Name", resourceCulture);

	internal static string codingDB_SteeringWheelHeatLevel1C_Name => ResourceManager.GetString("codingDB_SteeringWheelHeatLevel1C_Name", resourceCulture);

	internal static string codingDB_SteeringWheelHeatLevel2C_Name => ResourceManager.GetString("codingDB_SteeringWheelHeatLevel2C_Name", resourceCulture);

	internal static string codingDB_SteeringWheelHeatLevel3C_Name => ResourceManager.GetString("codingDB_SteeringWheelHeatLevel3C_Name", resourceCulture);

	internal static string codingDB_StopWipersWhenOpeningHood_Name => ResourceManager.GetString("codingDB_StopWipersWhenOpeningHood_Name", resourceCulture);

	internal static string codingDB_StoreAirRecirculationSettingsAfterPowerOff_Name => ResourceManager.GetString("codingDB_StoreAirRecirculationSettingsAfterPowerOff_Name", resourceCulture);

	internal static string codingDB_StraightAheadBrakeStabilization_Name => ResourceManager.GetString("codingDB_StraightAheadBrakeStabilization_Name", resourceCulture);

	internal static string codingDB_StripesEyelashesInHeadlightsBlinkWithTurnSignalsSkodaKodiaqKaroqWithLedHeadlights_Name => ResourceManager.GetString("codingDB_StripesEyelashesInHeadlightsBlinkWithTurnSignalsSkodaKodiaqKaroqWithLedHeadlights_Name", resourceCulture);

	internal static string codingDB_StripesEyelashesInHeadlightsTurnOnWithDrlLightsSkodaKodiaqKaroq_Name => ResourceManager.GetString("codingDB_StripesEyelashesInHeadlightsTurnOnWithDrlLightsSkodaKodiaqKaroq_Name", resourceCulture);

	internal static string codingDB_SwingBoleroStartupScreen_Description => ResourceManager.GetString("codingDB_SwingBoleroStartupScreen_Description", resourceCulture);

	internal static string codingDB_SwingBoleroStartupScreen_Name => ResourceManager.GetString("codingDB_SwingBoleroStartupScreen_Name", resourceCulture);

	internal static string codingDB_SwitchOffSpeedForParkingAssistKmH_Name => ResourceManager.GetString("codingDB_SwitchOffSpeedForParkingAssistKmH_Name", resourceCulture);

	internal static string codingDB_SwitchOnReadingLightsWhenOpeningDoors_Name => ResourceManager.GetString("codingDB_SwitchOnReadingLightsWhenOpeningDoors_Name", resourceCulture);

	internal static string codingDB_SynchronousMirrorsAdjustmentMenuInMmi_Name => ResourceManager.GetString("codingDB_SynchronousMirrorsAdjustmentMenuInMmi_Name", resourceCulture);

	internal static string codingDB_TailgateEasyClosingLockingCarAfterUsingEasyCloseButton_Name => ResourceManager.GetString("codingDB_TailgateEasyClosingLockingCarAfterUsingEasyCloseButton_Name", resourceCulture);

	internal static string codingDB_TailgateOpeningAndClosingFromKeyFob_Name => ResourceManager.GetString("codingDB_TailgateOpeningAndClosingFromKeyFob_Name", resourceCulture);

	internal static string codingDB_TeardropModeAdditionalWipersPassOnTheRearGlass_Name => ResourceManager.GetString("codingDB_TeardropModeAdditionalWipersPassOnTheRearGlass_Name", resourceCulture);

	internal static string codingDB_TeardropModeAdditionalWipersPassOnTheWindshield_Name => ResourceManager.GetString("codingDB_TeardropModeAdditionalWipersPassOnTheWindshield_Name", resourceCulture);

	internal static string codingDB_TemperatureAdjustmentForHotCountries_Name => ResourceManager.GetString("codingDB_TemperatureAdjustmentForHotCountries_Name", resourceCulture);

	internal static string codingDB_TemperatureDialCalibration_Name => ResourceManager.GetString("codingDB_TemperatureDialCalibration_Name", resourceCulture);

	internal static string codingDB_TemperatureThresholdForActivationOfFreshAirBlowerOnlyForCarsWithAdditionalHeaterWebasto_Description => ResourceManager.GetString("codingDB_TemperatureThresholdForActivationOfFreshAirBlowerOnlyForCarsWithAdditionalHeaterWebasto_Description", resourceCulture);

	internal static string codingDB_TemperatureThresholdForActivationOfFreshAirBlowerOnlyForCarsWithAdditionalHeaterWebasto_Name => ResourceManager.GetString("codingDB_TemperatureThresholdForActivationOfFreshAirBlowerOnlyForCarsWithAdditionalHeaterWebasto_Name", resourceCulture);

	internal static string codingDB_TestPointersAtEngineStart_Name => ResourceManager.GetString("codingDB_TestPointersAtEngineStart_Name", resourceCulture);

	internal static string codingDB_ThermalLoad => ResourceManager.GetString("codingDB_ThermalLoad", resourceCulture);

	internal static string codingDB_ThisFeatureIsNotSupportedIn2021ModelYearCarsDontUseItOnSuchCars_InnerDescription => ResourceManager.GetString("codingDB_ThisFeatureIsNotSupportedIn2021ModelYearCarsDontUseItOnSuchCars_InnerDescription", resourceCulture);

	internal static string codingDB_ThrottleAdaptation_Description => ResourceManager.GetString("codingDB_ThrottleAdaptation_Description", resourceCulture);

	internal static string codingDB_ThrottleAdaptation_Name => ResourceManager.GetString("codingDB_ThrottleAdaptation_Name", resourceCulture);

	internal static string codingDB_TimeFormat2412_Name => ResourceManager.GetString("codingDB_TimeFormat2412_Name", resourceCulture);

	internal static string codingDB_TimeSinceLastServiceDays_Description => ResourceManager.GetString("codingDB_TimeSinceLastServiceDays_Description", resourceCulture);

	internal static string codingDB_TimeSinceLastServiceDays_Name => ResourceManager.GetString("codingDB_TimeSinceLastServiceDays_Name", resourceCulture);

	internal static string codingDB_TimeSinceLastTimeDependentInspectionDays_Name => ResourceManager.GetString("codingDB_TimeSinceLastTimeDependentInspectionDays_Name", resourceCulture);

	internal static string codingDB_TimeToDimInteriorLights_Name => ResourceManager.GetString("codingDB_TimeToDimInteriorLights_Name", resourceCulture);

	internal static string codingDB_TorqueSteeringCompensationTsc_Name => ResourceManager.GetString("codingDB_TorqueSteeringCompensationTsc_Name", resourceCulture);

	internal static string codingDB_TpmsMenuInDashboard_InnerDescription => ResourceManager.GetString("codingDB_TpmsMenuInDashboard_InnerDescription", resourceCulture);

	internal static string codingDB_TpmsMenuInDashboard_Name => ResourceManager.GetString("codingDB_TpmsMenuInDashboard_Name", resourceCulture);

	internal static string codingDB_TpmsMenuInMultimediaSystem_InnerDescription => ResourceManager.GetString("codingDB_TpmsMenuInMultimediaSystem_InnerDescription", resourceCulture);

	internal static string codingDB_TpmsMenuInMultimediaSystem_Name => ResourceManager.GetString("codingDB_TpmsMenuInMultimediaSystem_Name", resourceCulture);

	internal static string codingDB_TransferFuelPumpTest_Description => ResourceManager.GetString("codingDB_TransferFuelPumpTest_Description", resourceCulture);

	internal static string codingDB_TransferFuelPumpTest_InnerDescription => ResourceManager.GetString("codingDB_TransferFuelPumpTest_InnerDescription", resourceCulture);

	internal static string codingDB_TransferFuelPumpTest_Name => ResourceManager.GetString("codingDB_TransferFuelPumpTest_Name", resourceCulture);

	internal static string codingDB_TransportModePowerSavingMode_Description => ResourceManager.GetString("codingDB_TransportModePowerSavingMode_Description", resourceCulture);

	internal static string codingDB_TransportModePowerSavingMode_Name => ResourceManager.GetString("codingDB_TransportModePowerSavingMode_Name", resourceCulture);

	internal static string codingDB_TrunkLockLinkedWithDoorLock_Name => ResourceManager.GetString("codingDB_TrunkLockLinkedWithDoorLock_Name", resourceCulture);

	internal static string codingDB_TurnLightsPoliteBlinksCount_Description => ResourceManager.GetString("codingDB_TurnLightsPoliteBlinksCount_Description", resourceCulture);

	internal static string codingDB_TurnLightsPoliteBlinksCount_InnerDescription => ResourceManager.GetString("codingDB_TurnLightsPoliteBlinksCount_InnerDescription", resourceCulture);

	internal static string codingDB_TurnLightsPoliteBlinksCount_Name => ResourceManager.GetString("codingDB_TurnLightsPoliteBlinksCount_Name", resourceCulture);

	internal static string codingDB_TurnOnACWhenAutoButtonPressed_Name => ResourceManager.GetString("codingDB_TurnOnACWhenAutoButtonPressed_Name", resourceCulture);

	internal static string codingDB_TurnOnHeadlightWasherAfterHoldingWasherLeverForXxMs_Name => ResourceManager.GetString("codingDB_TurnOnHeadlightWasherAfterHoldingWasherLeverForXxMs_Name", resourceCulture);

	internal static string codingDB_TurnOnInteriorLightsAfterEngineStop_Name => ResourceManager.GetString("codingDB_TurnOnInteriorLightsAfterEngineStop_Name", resourceCulture);

	internal static string codingDB_TurnOnInteriorLightsWhenApproachingWithTheSmartKeyToTheCar_Name => ResourceManager.GetString("codingDB_TurnOnInteriorLightsWhenApproachingWithTheSmartKeyToTheCar_Name", resourceCulture);

	internal static string codingDB_TurnOnInteriorLightsWhenDoorsUnlocked_Name => ResourceManager.GetString("codingDB_TurnOnInteriorLightsWhenDoorsUnlocked_Name", resourceCulture);

	internal static string codingDB_TurnOnInteriorLightsWhenTailgateOpened_Name => ResourceManager.GetString("codingDB_TurnOnInteriorLightsWhenTailgateOpened_Name", resourceCulture);

	internal static string codingDB_TurnOnInteriorLightWhenTailgateOpened_Name => ResourceManager.GetString("codingDB_TurnOnInteriorLightWhenTailgateOpened_Name", resourceCulture);

	internal static string codingDB_TurnOnScuffPlateLightsWhenApproachingWithTheSmartKeyToTheCar_Name => ResourceManager.GetString("codingDB_TurnOnScuffPlateLightsWhenApproachingWithTheSmartKeyToTheCar_Name", resourceCulture);

	internal static string codingDB_TurnOnScuffPlateLightsWhenDoorsUnlockedViaInteriorSwitch_Name => ResourceManager.GetString("codingDB_TurnOnScuffPlateLightsWhenDoorsUnlockedViaInteriorSwitch_Name", resourceCulture);

	internal static string codingDB_TurnOnScuffPlateLightsWhenDoorsUnlockedViaRemoteKey_Name => ResourceManager.GetString("codingDB_TurnOnScuffPlateLightsWhenDoorsUnlockedViaRemoteKey_Name", resourceCulture);

	internal static string codingDB_TurnOnScuffPlateLightsWhenDriverDoorOpened_Name => ResourceManager.GetString("codingDB_TurnOnScuffPlateLightsWhenDriverDoorOpened_Name", resourceCulture);

	internal static string codingDB_UnfoldMirrorsFunction_Name => ResourceManager.GetString("codingDB_UnfoldMirrorsFunction_Name", resourceCulture);

	internal static string codingDB_UnitsDateFormat_Name => ResourceManager.GetString("codingDB_UnitsDateFormat_Name", resourceCulture);

	internal static string codingDB_UnitsDistance_Name => ResourceManager.GetString("codingDB_UnitsDistance_Name", resourceCulture);

	internal static string codingDB_UnitsFuelConsumptionGasolineDiesel_Name => ResourceManager.GetString("codingDB_UnitsFuelConsumptionGasolineDiesel_Name", resourceCulture);

	internal static string codingDB_UnitsPressure_Name => ResourceManager.GetString("codingDB_UnitsPressure_Name", resourceCulture);

	internal static string codingDB_UnitsSpeed_Name => ResourceManager.GetString("codingDB_UnitsSpeed_Name", resourceCulture);

	internal static string codingDB_UnitsTemperature_Name => ResourceManager.GetString("codingDB_UnitsTemperature_Name", resourceCulture);

	internal static string codingDB_UnitsTimeFormat1224_Name => ResourceManager.GetString("codingDB_UnitsTimeFormat1224_Name", resourceCulture);

	internal static string codingDB_UnitsVolume_Name => ResourceManager.GetString("codingDB_UnitsVolume_Name", resourceCulture);

	internal static string codingDB_Unlock_Name => ResourceManager.GetString("codingDB_Unlock_Name", resourceCulture);

	internal static string codingDB_UnlockAllDoorsWhenDriverDoorOpened_Name => ResourceManager.GetString("codingDB_UnlockAllDoorsWhenDriverDoorOpened_Name", resourceCulture);

	internal static string codingDB_UnlockDoorsOptions_Name => ResourceManager.GetString("codingDB_UnlockDoorsOptions_Name", resourceCulture);

	internal static string codingDB_UnlockDoorsUsingKeylessEntryDoorHandleButton_Name => ResourceManager.GetString("codingDB_UnlockDoorsUsingKeylessEntryDoorHandleButton_Name", resourceCulture);

	internal static string codingDB_UnlockDoorsUsingPhysicalKey_Name => ResourceManager.GetString("codingDB_UnlockDoorsUsingPhysicalKey_Name", resourceCulture);

	internal static string codingDB_UnlockDoorsUsingRemoteKey_Name => ResourceManager.GetString("codingDB_UnlockDoorsUsingRemoteKey_Name", resourceCulture);

	internal static string codingDB_UnlockInOneMotion_Name => ResourceManager.GetString("codingDB_UnlockInOneMotion_Name", resourceCulture);

	internal static string codingDB_UnlockMenuInMmi_Name => ResourceManager.GetString("codingDB_UnlockMenuInMmi_Name", resourceCulture);

	internal static string codingDB_UsbMode_Name => ResourceManager.GetString("codingDB_UsbMode_Name", resourceCulture);

	internal static string codingDB_UsingCabinTemperature_Name => ResourceManager.GetString("codingDB_UsingCabinTemperature_Name", resourceCulture);

	internal static string codingDB_UsingOutdoorTemperature_Name => ResourceManager.GetString("codingDB_UsingOutdoorTemperature_Name", resourceCulture);

	internal static string codingDB_VagRKDS_ComfortLoad => ResourceManager.GetString("codingDB_VagRKDS_ComfortLoad", resourceCulture);

	internal static string codingDB_VagRKDS_Description => ResourceManager.GetString("codingDB_VagRKDS_Description", resourceCulture);

	internal static string codingDB_VagRKDS_Front => ResourceManager.GetString("codingDB_VagRKDS_Front", resourceCulture);

	internal static string codingDB_VagRKDS_FullLoad => ResourceManager.GetString("codingDB_VagRKDS_FullLoad", resourceCulture);

	internal static string codingDB_VagRKDS_HasComfortSet => ResourceManager.GetString("codingDB_VagRKDS_HasComfortSet", resourceCulture);

	internal static string codingDB_VagRKDS_HasIndividualProfile => ResourceManager.GetString("codingDB_VagRKDS_HasIndividualProfile", resourceCulture);

	internal static string codingDB_VagRKDS_InnerDescription => ResourceManager.GetString("codingDB_VagRKDS_InnerDescription", resourceCulture);

	internal static string codingDB_VagRKDS_LoadType => ResourceManager.GetString("codingDB_VagRKDS_LoadType", resourceCulture);

	internal static string codingDB_VagRKDS_Name => ResourceManager.GetString("codingDB_VagRKDS_Name", resourceCulture);

	internal static string codingDB_VagRKDS_PartialLoad => ResourceManager.GetString("codingDB_VagRKDS_PartialLoad", resourceCulture);

	internal static string codingDB_VagRKDS_Rear => ResourceManager.GetString("codingDB_VagRKDS_Rear", resourceCulture);

	internal static string codingDB_VagRKDS_TiresetName => ResourceManager.GetString("codingDB_VagRKDS_TiresetName", resourceCulture);

	internal static string codingDB_VagRKDS_TiresetsCount => ResourceManager.GetString("codingDB_VagRKDS_TiresetsCount", resourceCulture);

	internal static string codingDB_VagRKDS_WriteODISXml => ResourceManager.GetString("codingDB_VagRKDS_WriteODISXml", resourceCulture);

	internal static string codingDB_VentilationFlapsAdaptation_Name => ResourceManager.GetString("codingDB_VentilationFlapsAdaptation_Name", resourceCulture);

	internal static string codingDB_VestaSteeringWheelPosition_InnerDescription => ResourceManager.GetString("codingDB_VestaSteeringWheelPosition_InnerDescription", resourceCulture);

	internal static string codingDB_VestaSteeringWheelPosition_Name => ResourceManager.GetString("codingDB_VestaSteeringWheelPosition_Name", resourceCulture);

	internal static string codingDB_VestaSteeringWheelPosition_ResetCalibration => ResourceManager.GetString("codingDB_VestaSteeringWheelPosition_ResetCalibration", resourceCulture);

	internal static string codingDB_VestaSteeringWheelPosition_SetCalibration => ResourceManager.GetString("codingDB_VestaSteeringWheelPosition_SetCalibration", resourceCulture);

	internal static string codingDB_VideoInMotionSpeedThreshold_Description => ResourceManager.GetString("codingDB_VideoInMotionSpeedThreshold_Description", resourceCulture);

	internal static string codingDB_VideoInMotionSpeedThreshold_InnerDescription => ResourceManager.GetString("codingDB_VideoInMotionSpeedThreshold_InnerDescription", resourceCulture);

	internal static string codingDB_VideoInMotionSpeedThreshold_Name => ResourceManager.GetString("codingDB_VideoInMotionSpeedThreshold_Name", resourceCulture);

	internal static string codingDB_VirtualDisplayForParkAssist_Name => ResourceManager.GetString("codingDB_VirtualDisplayForParkAssist_Name", resourceCulture);

	internal static string codingDB_VisibleOnly_Name => ResourceManager.GetString("codingDB_VisibleOnly_Name", resourceCulture);

	internal static string codingDB_VolumeOfSoundBeepWhenLockingUnlockingWithRemoteKey_Name => ResourceManager.GetString("codingDB_VolumeOfSoundBeepWhenLockingUnlockingWithRemoteKey_Name", resourceCulture);

	internal static string codingDB_WarnUsingSoundBeepAboutOpenedDoorWhenTryingToLockTheCar_Name => ResourceManager.GetString("codingDB_WarnUsingSoundBeepAboutOpenedDoorWhenTryingToLockTheCar_Name", resourceCulture);

	internal static string codingDB_WarnUsingSoundBeepAboutOpenedRoof => ResourceManager.GetString("codingDB_WarnUsingSoundBeepAboutOpenedRoof", resourceCulture);

	internal static string codingDB_WarnUsingSoundBeepAboutOpenedWindow => ResourceManager.GetString("codingDB_WarnUsingSoundBeepAboutOpenedWindow", resourceCulture);

	internal static string codingDB_WebastoWarmInteriorEngine_Name => ResourceManager.GetString("codingDB_WebastoWarmInteriorEngine_Name", resourceCulture);

	internal static string codingDB_WheelCircumference_Description => ResourceManager.GetString("codingDB_WheelCircumference_Description", resourceCulture);

	internal static string codingDB_WheelCircumference_Name => ResourceManager.GetString("codingDB_WheelCircumference_Name", resourceCulture);

	internal static string codingDB_WheelHeaterTemperatureLevel1_Description => ResourceManager.GetString("codingDB_WheelHeaterTemperatureLevel1_Description", resourceCulture);

	internal static string codingDB_WheelHeaterTemperatureLevel1_Name => ResourceManager.GetString("codingDB_WheelHeaterTemperatureLevel1_Name", resourceCulture);

	internal static string codingDB_WheelHeaterTemperatureLevel2_Description => ResourceManager.GetString("codingDB_WheelHeaterTemperatureLevel2_Description", resourceCulture);

	internal static string codingDB_WheelHeaterTemperatureLevel2_Name => ResourceManager.GetString("codingDB_WheelHeaterTemperatureLevel2_Name", resourceCulture);

	internal static string codingDB_WheelHeaterTemperatureLevel3_Description => ResourceManager.GetString("codingDB_WheelHeaterTemperatureLevel3_Description", resourceCulture);

	internal static string codingDB_WheelHeaterTemperatureLevel3_Name => ResourceManager.GetString("codingDB_WheelHeaterTemperatureLevel3_Name", resourceCulture);

	internal static string codingDB_WhipersFinishCycleAfterIgnitionTurnedOff_Name => ResourceManager.GetString("codingDB_WhipersFinishCycleAfterIgnitionTurnedOff_Name", resourceCulture);

	internal static string codingDB_WindscreenHeaterAutoThreshold => ResourceManager.GetString("codingDB_WindscreenHeaterAutoThreshold", resourceCulture);

	internal static string codingDB_WindshieldWiperServicePositionActivationThroughMenuOption_Description => ResourceManager.GetString("codingDB_WindshieldWiperServicePositionActivationThroughMenuOption_Description", resourceCulture);

	internal static string codingDB_WindshieldWiperServicePositionActivationThroughMenuOption_Name => ResourceManager.GetString("codingDB_WindshieldWiperServicePositionActivationThroughMenuOption_Name", resourceCulture);

	internal static string codingDB_WipersMenuInMultimediaSystemMib3Only_Name => ResourceManager.GetString("codingDB_WipersMenuInMultimediaSystemMib3Only_Name", resourceCulture);

	internal static string codingDB_WirelessAppleCarPlay_InnerDescription => ResourceManager.GetString("codingDB_WirelessAppleCarPlay_InnerDescription", resourceCulture);

	internal static string codingDB_WirelessAppleCarplay_Name => ResourceManager.GetString("codingDB_WirelessAppleCarplay_Name", resourceCulture);

	internal static string codingDB_WirelessBuzzerFeedbackWhenLockingUnlocking_Name => ResourceManager.GetString("codingDB_WirelessBuzzerFeedbackWhenLockingUnlocking_Name", resourceCulture);

	internal static string codingDB_WirelessDoorLocking_Name => ResourceManager.GetString("codingDB_WirelessDoorLocking_Name", resourceCulture);

	internal static string codingDB_XdsExpandedElectronicDifferentialSystemActivation_Description => ResourceManager.GetString("codingDB_XdsExpandedElectronicDifferentialSystemActivation_Description", resourceCulture);

	internal static string codingDB_XdsExpandedElectronicDifferentialSystemActivation_Name => ResourceManager.GetString("codingDB_XdsExpandedElectronicDifferentialSystemActivation_Name", resourceCulture);

	internal static string codingDB_XdsExpandedElectronicDifferentialSystemAdaptation_Description => ResourceManager.GetString("codingDB_XdsExpandedElectronicDifferentialSystemAdaptation_Description", resourceCulture);

	internal static string codingDB_XdsExpandedElectronicDifferentialSystemAdaptation_Name => ResourceManager.GetString("codingDB_XdsExpandedElectronicDifferentialSystemAdaptation_Name", resourceCulture);

	internal static string CombinedChart_TapGearToSelect => ResourceManager.GetString("CombinedChart_TapGearToSelect", resourceCulture);

	internal static string common_Agree => ResourceManager.GetString("common_Agree", resourceCulture);

	internal static string common_Apply => ResourceManager.GetString("common_Apply", resourceCulture);

	internal static string common_AppPermissions => ResourceManager.GetString("common_AppPermissions", resourceCulture);

	internal static string common_Auto => ResourceManager.GetString("common_Auto", resourceCulture);

	internal static string common_Back => ResourceManager.GetString("common_Back", resourceCulture);

	internal static string common_Cancel => ResourceManager.GetString("common_Cancel", resourceCulture);

	internal static string common_Copy => ResourceManager.GetString("common_Copy", resourceCulture);

	internal static string common_Delete => ResourceManager.GetString("common_Delete", resourceCulture);

	internal static string common_Disagree => ResourceManager.GetString("common_Disagree", resourceCulture);

	internal static string common_Error => ResourceManager.GetString("common_Error", resourceCulture);

	internal static string common_Export => ResourceManager.GetString("common_Export", resourceCulture);

	internal static string common_ExportFile => ResourceManager.GetString("common_ExportFile", resourceCulture);

	internal static string common_ExportSend => ResourceManager.GetString("common_ExportSend", resourceCulture);

	internal static string common_FeatureLocked => ResourceManager.GetString("common_FeatureLocked", resourceCulture);

	internal static string common_Import => ResourceManager.GetString("common_Import", resourceCulture);

	internal static string common_Important => ResourceManager.GetString("common_Important", resourceCulture);

	internal static string common_Loading => ResourceManager.GetString("common_Loading", resourceCulture);

	internal static string common_Next => ResourceManager.GetString("common_Next", resourceCulture);

	internal static string common_No => ResourceManager.GetString("common_No", resourceCulture);

	internal static string common_OFF => ResourceManager.GetString("common_OFF", resourceCulture);

	internal static string common_PermissionGranted => ResourceManager.GetString("common_PermissionGranted", resourceCulture);

	internal static string common_PermissionNotGranted => ResourceManager.GetString("common_PermissionNotGranted", resourceCulture);

	internal static string common_PleaseDisconnectFirst => ResourceManager.GetString("common_PleaseDisconnectFirst", resourceCulture);

	internal static string common_PleaseWait => ResourceManager.GetString("common_PleaseWait", resourceCulture);

	internal static string common_Refresh => ResourceManager.GetString("common_Refresh", resourceCulture);

	internal static string common_Remove => ResourceManager.GetString("common_Remove", resourceCulture);

	internal static string common_Rename => ResourceManager.GetString("common_Rename", resourceCulture);

	internal static string common_SelectAction => ResourceManager.GetString("common_SelectAction", resourceCulture);

	internal static string common_SelectAutomatically => ResourceManager.GetString("common_SelectAutomatically", resourceCulture);

	internal static string common_Skip => ResourceManager.GetString("common_Skip", resourceCulture);

	internal static string common_WARNING => ResourceManager.GetString("common_WARNING", resourceCulture);

	internal static string common_Yes => ResourceManager.GetString("common_Yes", resourceCulture);

	internal static string Dashboard_AddPage => ResourceManager.GetString("Dashboard_AddPage", resourceCulture);

	internal static string Dashboard_ChangeTemplate => ResourceManager.GetString("Dashboard_ChangeTemplate", resourceCulture);

	internal static string Dashboard_CustomizablePage => ResourceManager.GetString("Dashboard_CustomizablePage", resourceCulture);

	internal static string Dashboard_Delete => ResourceManager.GetString("Dashboard_Delete", resourceCulture);

	internal static string Dashboard_DeletePageQuestion => ResourceManager.GetString("Dashboard_DeletePageQuestion", resourceCulture);

	internal static string Dashboard_DisableUpdatePageInBackground => ResourceManager.GetString("Dashboard_DisableUpdatePageInBackground", resourceCulture);

	internal static string Dashboard_DoubleTapToAddNew => ResourceManager.GetString("Dashboard_DoubleTapToAddNew", resourceCulture);

	internal static string Dashboard_EnterNewName => ResourceManager.GetString("Dashboard_EnterNewName", resourceCulture);

	internal static string Dashboard_MoveLeft => ResourceManager.GetString("Dashboard_MoveLeft", resourceCulture);

	internal static string Dashboard_MoveRight => ResourceManager.GetString("Dashboard_MoveRight", resourceCulture);

	internal static string Dashboard_PageN => ResourceManager.GetString("Dashboard_PageN", resourceCulture);

	internal static string Dashboard_RearrangeItems => ResourceManager.GetString("Dashboard_RearrangeItems", resourceCulture);

	internal static string Dashboard_Rename => ResourceManager.GetString("Dashboard_Rename", resourceCulture);

	internal static string Dashboard_UpdatePageInBackground => ResourceManager.GetString("Dashboard_UpdatePageInBackground", resourceCulture);

	internal static string dashboardColorSelector_SelectColor => ResourceManager.GetString("dashboardColorSelector_SelectColor", resourceCulture);

	internal static string DashboardItem_Act_ChangeType => ResourceManager.GetString("DashboardItem_Act_ChangeType", resourceCulture);

	internal static string DashboardItem_Act_Customize => ResourceManager.GetString("DashboardItem_Act_Customize", resourceCulture);

	internal static string DashboardItem_Act_Down => ResourceManager.GetString("DashboardItem_Act_Down", resourceCulture);

	internal static string DashboardItem_Act_Move => ResourceManager.GetString("DashboardItem_Act_Move", resourceCulture);

	internal static string DashboardItem_Act_MoveAndResize => ResourceManager.GetString("DashboardItem_Act_MoveAndResize", resourceCulture);

	internal static string DashboardItem_Act_PageCustomization => ResourceManager.GetString("DashboardItem_Act_PageCustomization", resourceCulture);

	internal static string DashboardItem_Act_SelectSensor => ResourceManager.GetString("DashboardItem_Act_SelectSensor", resourceCulture);

	internal static string DashboardItem_Act_Up => ResourceManager.GetString("DashboardItem_Act_Up", resourceCulture);

	internal static string DashboardItemEditor => ResourceManager.GetString("DashboardItemEditor", resourceCulture);

	internal static string DashboardItemEditor_ActSelectColor => ResourceManager.GetString("DashboardItemEditor_ActSelectColor", resourceCulture);

	internal static string DashboardItemEditor_AddNew => ResourceManager.GetString("DashboardItemEditor_AddNew", resourceCulture);

	internal static string DashboardItemEditor_Appearance => ResourceManager.GetString("DashboardItemEditor_Appearance", resourceCulture);

	internal static string DashboardItemEditor_ApplyColorToAllPages => ResourceManager.GetString("DashboardItemEditor_ApplyColorToAllPages", resourceCulture);

	internal static string DashboardItemEditor_ApplyColorToAllPagesSameType => ResourceManager.GetString("DashboardItemEditor_ApplyColorToAllPagesSameType", resourceCulture);

	internal static string DashboardItemEditor_ApplyColorToPage => ResourceManager.GetString("DashboardItemEditor_ApplyColorToPage", resourceCulture);

	internal static string DashboardItemEditor_ApplyColorToPageAllTypes => ResourceManager.GetString("DashboardItemEditor_ApplyColorToPageAllTypes", resourceCulture);

	internal static string DashboardItemEditor_ApplyTo => ResourceManager.GetString("DashboardItemEditor_ApplyTo", resourceCulture);

	internal static string DashboardItemEditor_ApplyToAllPages => ResourceManager.GetString("DashboardItemEditor_ApplyToAllPages", resourceCulture);

	internal static string DashboardItemEditor_ApplyToHeader => ResourceManager.GetString("DashboardItemEditor_ApplyToHeader", resourceCulture);

	internal static string DashboardItemEditor_ApplyToPage => ResourceManager.GetString("DashboardItemEditor_ApplyToPage", resourceCulture);

	internal static string DashboardItemEditor_ApplyToPageAllTypes => ResourceManager.GetString("DashboardItemEditor_ApplyToPageAllTypes", resourceCulture);

	internal static string DashboardItemEditor_Automatic => ResourceManager.GetString("DashboardItemEditor_Automatic", resourceCulture);

	internal static string DashboardItemEditor_Background => ResourceManager.GetString("DashboardItemEditor_Background", resourceCulture);

	internal static string DashboardItemEditor_BackgroundAndBorder => ResourceManager.GetString("DashboardItemEditor_BackgroundAndBorder", resourceCulture);

	internal static string DashboardItemEditor_BackgroundBelowThresholdColor => ResourceManager.GetString("DashboardItemEditor_BackgroundBelowThresholdColor", resourceCulture);

	internal static string DashboardItemEditor_BackgroundColor => ResourceManager.GetString("DashboardItemEditor_BackgroundColor", resourceCulture);

	internal static string DashboardItemEditor_BackgroundExceedThresholdColor => ResourceManager.GetString("DashboardItemEditor_BackgroundExceedThresholdColor", resourceCulture);

	internal static string DashboardItemEditor_BarChartSharedColor => ResourceManager.GetString("DashboardItemEditor_BarChartSharedColor", resourceCulture);

	internal static string DashboardItemEditor_BlueLine => ResourceManager.GetString("DashboardItemEditor_BlueLine", resourceCulture);

	internal static string DashboardItemEditor_BorderColor => ResourceManager.GetString("DashboardItemEditor_BorderColor", resourceCulture);

	internal static string DashboardItemEditor_BorderSize => ResourceManager.GetString("DashboardItemEditor_BorderSize", resourceCulture);

	internal static string DashboardItemEditor_ChangeBackgroundColor => ResourceManager.GetString("DashboardItemEditor_ChangeBackgroundColor", resourceCulture);

	internal static string DashboardItemEditor_ChangeBackgroundLowTextColor => ResourceManager.GetString("DashboardItemEditor_ChangeBackgroundLowTextColor", resourceCulture);

	internal static string DashboardItemEditor_ChangeSensorProperties => ResourceManager.GetString("DashboardItemEditor_ChangeSensorProperties", resourceCulture);

	internal static string DashboardItemEditor_ChangeValueLowTextColor => ResourceManager.GetString("DashboardItemEditor_ChangeValueLowTextColor", resourceCulture);

	internal static string DashboardItemEditor_ChangeValueTextColor => ResourceManager.GetString("DashboardItemEditor_ChangeValueTextColor", resourceCulture);

	internal static string DashboardItemEditor_ChartAxisLineColor => ResourceManager.GetString("DashboardItemEditor_ChartAxisLineColor", resourceCulture);

	internal static string DashboardItemEditor_ChartAxisLineThickness => ResourceManager.GetString("DashboardItemEditor_ChartAxisLineThickness", resourceCulture);

	internal static string DashboardItemEditor_ChartGridLinesColor => ResourceManager.GetString("DashboardItemEditor_ChartGridLinesColor", resourceCulture);

	internal static string DashboardItemEditor_ChartGridLinesThickness => ResourceManager.GetString("DashboardItemEditor_ChartGridLinesThickness", resourceCulture);

	internal static string DashboardItemEditor_ChartLabelsColor => ResourceManager.GetString("DashboardItemEditor_ChartLabelsColor", resourceCulture);

	internal static string DashboardItemEditor_ChartLineWidth => ResourceManager.GetString("DashboardItemEditor_ChartLineWidth", resourceCulture);

	internal static string DashboardItemEditor_ChartMinAndMax => ResourceManager.GetString("DashboardItemEditor_ChartMinAndMax", resourceCulture);

	internal static string DashboardItemEditor_ChartOptions => ResourceManager.GetString("DashboardItemEditor_ChartOptions", resourceCulture);

	internal static string DashboardItemEditor_ChartValueLineColor => ResourceManager.GetString("DashboardItemEditor_ChartValueLineColor", resourceCulture);

	internal static string DashboardItemEditor_ChartValuePosition => ResourceManager.GetString("DashboardItemEditor_ChartValuePosition", resourceCulture);

	internal static string DashboardItemEditor_ChartValuePosition_Center => ResourceManager.GetString("DashboardItemEditor_ChartValuePosition_Center", resourceCulture);

	internal static string DashboardItemEditor_ChartValuePosition_TopRightCorner => ResourceManager.GetString("DashboardItemEditor_ChartValuePosition_TopRightCorner", resourceCulture);

	internal static string DashboardItemEditor_Clipboard => ResourceManager.GetString("DashboardItemEditor_Clipboard", resourceCulture);

	internal static string DashboardItemEditor_CopyStyle => ResourceManager.GetString("DashboardItemEditor_CopyStyle", resourceCulture);

	internal static string DashboardItemEditor_CornerRadius => ResourceManager.GetString("DashboardItemEditor_CornerRadius", resourceCulture);

	internal static string DashboardItemEditor_DisplayAvg => ResourceManager.GetString("DashboardItemEditor_DisplayAvg", resourceCulture);

	internal static string DashboardItemEditor_DisplayMinMax => ResourceManager.GetString("DashboardItemEditor_DisplayMinMax", resourceCulture);

	internal static string DashboardItemEditor_DisplayType => ResourceManager.GetString("DashboardItemEditor_DisplayType", resourceCulture);

	internal static string DashboardItemEditor_Fixed => ResourceManager.GetString("DashboardItemEditor_Fixed", resourceCulture);

	internal static string DashboardItemEditor_FixedInterval => ResourceManager.GetString("DashboardItemEditor_FixedInterval", resourceCulture);

	internal static string DashboardItemEditor_Frame => ResourceManager.GetString("DashboardItemEditor_Frame", resourceCulture);

	internal static string DashboardItemEditor_GaugeAndPointerWidth => ResourceManager.GetString("DashboardItemEditor_GaugeAndPointerWidth", resourceCulture);

	internal static string DashboardItemEditor_GaugeBlueLineColor => ResourceManager.GetString("DashboardItemEditor_GaugeBlueLineColor", resourceCulture);

	internal static string DashboardItemEditor_GaugeBlueLineFinish => ResourceManager.GetString("DashboardItemEditor_GaugeBlueLineFinish", resourceCulture);

	internal static string DashboardItemEditor_GaugeBlueLineStart => ResourceManager.GetString("DashboardItemEditor_GaugeBlueLineStart", resourceCulture);

	internal static string DashboardItemEditor_GaugeCustomInterval => ResourceManager.GetString("DashboardItemEditor_GaugeCustomInterval", resourceCulture);

	internal static string DashboardItemEditor_GaugeFillPointerThickness => ResourceManager.GetString("DashboardItemEditor_GaugeFillPointerThickness", resourceCulture);

	internal static string DashboardItemEditor_GaugeGreenLineColor => ResourceManager.GetString("DashboardItemEditor_GaugeGreenLineColor", resourceCulture);

	internal static string DashboardItemEditor_GaugeGreenLineFinish => ResourceManager.GetString("DashboardItemEditor_GaugeGreenLineFinish", resourceCulture);

	internal static string DashboardItemEditor_GaugeGreenLineStart => ResourceManager.GetString("DashboardItemEditor_GaugeGreenLineStart", resourceCulture);

	internal static string DashboardItemEditor_GaugeInnerBackground => ResourceManager.GetString("DashboardItemEditor_GaugeInnerBackground", resourceCulture);

	internal static string DashboardItemEditor_GaugeInnerBackgroundShaderStyle => ResourceManager.GetString("DashboardItemEditor_GaugeInnerBackgroundShaderStyle", resourceCulture);

	internal static string DashboardItemEditor_GaugeKnobColor => ResourceManager.GetString("DashboardItemEditor_GaugeKnobColor", resourceCulture);

	internal static string DashboardItemEditor_GaugeKnobShaderStyle => ResourceManager.GetString("DashboardItemEditor_GaugeKnobShaderStyle", resourceCulture);

	internal static string DashboardItemEditor_GaugeKnobWidth => ResourceManager.GetString("DashboardItemEditor_GaugeKnobWidth", resourceCulture);

	internal static string DashboardItemEditor_GaugeLabelsColor => ResourceManager.GetString("DashboardItemEditor_GaugeLabelsColor", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_DropCounterweight => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_DropCounterweight", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_ProgressFill => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_ProgressFill", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_ProgressFillWithPointer => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_ProgressFillWithPointer", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_RectNoTail => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_RectNoTail", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_RectWithTail => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_RectWithTail", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_SwallowTail => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_SwallowTail", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_Triangle => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_Triangle", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_WithCounterweight => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_WithCounterweight", resourceCulture);

	internal static string DashboardItemEditor_GaugeNeedleStyle_WithCounterweightV2 => ResourceManager.GetString("DashboardItemEditor_GaugeNeedleStyle_WithCounterweightV2", resourceCulture);

	internal static string DashboardItemEditor_GaugeOptions => ResourceManager.GetString("DashboardItemEditor_GaugeOptions", resourceCulture);

	internal static string DashboardItemEditor_GaugePointerColor => ResourceManager.GetString("DashboardItemEditor_GaugePointerColor", resourceCulture);

	internal static string DashboardItemEditor_GaugePointerShaderStyle => ResourceManager.GetString("DashboardItemEditor_GaugePointerShaderStyle", resourceCulture);

	internal static string DashboardItemEditor_GaugePointerShape => ResourceManager.GetString("DashboardItemEditor_GaugePointerShape", resourceCulture);

	internal static string DashboardItemEditor_GaugeRedLineColor => ResourceManager.GetString("DashboardItemEditor_GaugeRedLineColor", resourceCulture);

	internal static string DashboardItemEditor_GaugeRedLineFinish => ResourceManager.GetString("DashboardItemEditor_GaugeRedLineFinish", resourceCulture);

	internal static string DashboardItemEditor_GaugeRedLineStart => ResourceManager.GetString("DashboardItemEditor_GaugeRedLineStart", resourceCulture);

	internal static string DashboardItemEditor_GaugeRimColor => ResourceManager.GetString("DashboardItemEditor_GaugeRimColor", resourceCulture);

	internal static string DashboardItemEditor_GaugeSettings => ResourceManager.GetString("DashboardItemEditor_GaugeSettings", resourceCulture);

	internal static string DashboardItemEditor_GaugeShapeType_DefaultCircle => ResourceManager.GetString("DashboardItemEditor_GaugeShapeType_DefaultCircle", resourceCulture);

	internal static string DashboardItemEditor_GaugeShapeType_DefaultCircleLeft => ResourceManager.GetString("DashboardItemEditor_GaugeShapeType_DefaultCircleLeft", resourceCulture);

	internal static string DashboardItemEditor_GaugeShapeType_DefaultCircleRight => ResourceManager.GetString("DashboardItemEditor_GaugeShapeType_DefaultCircleRight", resourceCulture);

	internal static string DashboardItemEditor_GaugeShapeType_HalfBottom => ResourceManager.GetString("DashboardItemEditor_GaugeShapeType_HalfBottom", resourceCulture);

	internal static string DashboardItemEditor_GaugeShapeType_HalfLeft => ResourceManager.GetString("DashboardItemEditor_GaugeShapeType_HalfLeft", resourceCulture);

	internal static string DashboardItemEditor_GaugeShapeType_HalfRight => ResourceManager.GetString("DashboardItemEditor_GaugeShapeType_HalfRight", resourceCulture);

	internal static string DashboardItemEditor_GaugeShapeType_HalfTop => ResourceManager.GetString("DashboardItemEditor_GaugeShapeType_HalfTop", resourceCulture);

	internal static string DashboardItemEditor_GaugeShapeType_ThreeFourth => ResourceManager.GetString("DashboardItemEditor_GaugeShapeType_ThreeFourth", resourceCulture);

	internal static string DashboardItemEditor_GaugeShowBlueLine => ResourceManager.GetString("DashboardItemEditor_GaugeShowBlueLine", resourceCulture);

	internal static string DashboardItemEditor_GaugeShowGreenLine => ResourceManager.GetString("DashboardItemEditor_GaugeShowGreenLine", resourceCulture);

	internal static string DashboardItemEditor_GaugeShowRedLine => ResourceManager.GetString("DashboardItemEditor_GaugeShowRedLine", resourceCulture);

	internal static string DashboardItemEditor_GaugeTicksColor => ResourceManager.GetString("DashboardItemEditor_GaugeTicksColor", resourceCulture);

	internal static string DashboardItemEditor_Gradient => ResourceManager.GetString("DashboardItemEditor_Gradient", resourceCulture);

	internal static string DashboardItemEditor_GradientColors => ResourceManager.GetString("DashboardItemEditor_GradientColors", resourceCulture);

	internal static string DashboardItemEditor_GradientPoints => ResourceManager.GetString("DashboardItemEditor_GradientPoints", resourceCulture);

	internal static string DashboardItemEditor_GradientRotate => ResourceManager.GetString("DashboardItemEditor_GradientRotate", resourceCulture);

	internal static string DashboardItemEditor_GradientType => ResourceManager.GetString("DashboardItemEditor_GradientType", resourceCulture);

	internal static string DashboardItemEditor_GradientType_Linear => ResourceManager.GetString("DashboardItemEditor_GradientType_Linear", resourceCulture);

	internal static string DashboardItemEditor_GradientType_Radial => ResourceManager.GetString("DashboardItemEditor_GradientType_Radial", resourceCulture);

	internal static string DashboardItemEditor_GreenLine => ResourceManager.GetString("DashboardItemEditor_GreenLine", resourceCulture);

	internal static string DashboardItemEditor_Interval => ResourceManager.GetString("DashboardItemEditor_Interval", resourceCulture);

	internal static string DashboardItemEditor_ItemHeight => ResourceManager.GetString("DashboardItemEditor_ItemHeight", resourceCulture);

	internal static string DashboardItemEditor_ItemPositionX => ResourceManager.GetString("DashboardItemEditor_ItemPositionX", resourceCulture);

	internal static string DashboardItemEditor_ItemPositionY => ResourceManager.GetString("DashboardItemEditor_ItemPositionY", resourceCulture);

	internal static string DashboardItemEditor_ItemSizeAndPosition => ResourceManager.GetString("DashboardItemEditor_ItemSizeAndPosition", resourceCulture);

	internal static string DashboardItemEditor_ItemType_Action => ResourceManager.GetString("DashboardItemEditor_ItemType_Action", resourceCulture);

	internal static string DashboardItemEditor_ItemType_Chart => ResourceManager.GetString("DashboardItemEditor_ItemType_Chart", resourceCulture);

	internal static string DashboardItemEditor_ItemType_ColorIndicator => ResourceManager.GetString("DashboardItemEditor_ItemType_ColorIndicator", resourceCulture);

	internal static string DashboardItemEditor_ItemType_EmptyPlace => ResourceManager.GetString("DashboardItemEditor_ItemType_EmptyPlace", resourceCulture);

	internal static string DashboardItemEditor_ItemType_Gauge => ResourceManager.GetString("DashboardItemEditor_ItemType_Gauge", resourceCulture);

	internal static string DashboardItemEditor_ItemType_LinearGauge => ResourceManager.GetString("DashboardItemEditor_ItemType_LinearGauge", resourceCulture);

	internal static string DashboardItemEditor_ItemType_MultiPidBarChart => ResourceManager.GetString("DashboardItemEditor_ItemType_MultiPidBarChart", resourceCulture);

	internal static string DashboardItemEditor_ItemType_TextHorizontal => ResourceManager.GetString("DashboardItemEditor_ItemType_TextHorizontal", resourceCulture);

	internal static string DashboardItemEditor_ItemType_TextVertical => ResourceManager.GetString("DashboardItemEditor_ItemType_TextVertical", resourceCulture);

	internal static string DashboardItemEditor_ItemWidth => ResourceManager.GetString("DashboardItemEditor_ItemWidth", resourceCulture);

	internal static string DashboardItemEditor_LinearGaugeIndicatorStyle_Fill => ResourceManager.GetString("DashboardItemEditor_LinearGaugeIndicatorStyle_Fill", resourceCulture);

	internal static string DashboardItemEditor_LinearGaugeIndicatorStyle_FillAndLine => ResourceManager.GetString("DashboardItemEditor_LinearGaugeIndicatorStyle_FillAndLine", resourceCulture);

	internal static string DashboardItemEditor_LinearGaugeIndicatorStyle_Line => ResourceManager.GetString("DashboardItemEditor_LinearGaugeIndicatorStyle_Line", resourceCulture);

	internal static string DashboardItemEditor_LinearGaugeLabelsColor => ResourceManager.GetString("DashboardItemEditor_LinearGaugeLabelsColor", resourceCulture);

	internal static string DashboardItemEditor_LinearGaugePointerColor => ResourceManager.GetString("DashboardItemEditor_LinearGaugePointerColor", resourceCulture);

	internal static string DashboardItemEditor_LinearGaugeScaleColor => ResourceManager.GetString("DashboardItemEditor_LinearGaugeScaleColor", resourceCulture);

	internal static string DashboardItemEditor_LinearGaugeScaleSize => ResourceManager.GetString("DashboardItemEditor_LinearGaugeScaleSize", resourceCulture);

	internal static string DashboardItemEditor_LinearLineIndicatorThickness => ResourceManager.GetString("DashboardItemEditor_LinearLineIndicatorThickness", resourceCulture);

	internal static string DashboardItemEditor_LinearOptions => ResourceManager.GetString("DashboardItemEditor_LinearOptions", resourceCulture);

	internal static string DashboardItemEditor_LinearOrientation_Horizontal => ResourceManager.GetString("DashboardItemEditor_LinearOrientation_Horizontal", resourceCulture);

	internal static string DashboardItemEditor_LinearOrientation_Vertical => ResourceManager.GetString("DashboardItemEditor_LinearOrientation_Vertical", resourceCulture);

	internal static string DashboardItemEditor_Maximum => ResourceManager.GetString("DashboardItemEditor_Maximum", resourceCulture);

	internal static string DashboardItemEditor_Minimum => ResourceManager.GetString("DashboardItemEditor_Minimum", resourceCulture);

	internal static string DashboardItemEditor_MinMaxAvg => ResourceManager.GetString("DashboardItemEditor_MinMaxAvg", resourceCulture);

	internal static string DashboardItemEditor_MinMaxAvgColor => ResourceManager.GetString("DashboardItemEditor_MinMaxAvgColor", resourceCulture);

	internal static string DashboardItemEditor_MinMaxAvgFontSize => ResourceManager.GetString("DashboardItemEditor_MinMaxAvgFontSize", resourceCulture);

	internal static string DashboardItemEditor_MinMaxPointers => ResourceManager.GetString("DashboardItemEditor_MinMaxPointers", resourceCulture);

	internal static string DashboardItemEditor_MinMaxPointersColor => ResourceManager.GetString("DashboardItemEditor_MinMaxPointersColor", resourceCulture);

	internal static string DashboardItemEditor_OverrideName => ResourceManager.GetString("DashboardItemEditor_OverrideName", resourceCulture);

	internal static string DashboardItemEditor_PasteStyle => ResourceManager.GetString("DashboardItemEditor_PasteStyle", resourceCulture);

	internal static string DashboardItemEditor_PlaySound => ResourceManager.GetString("DashboardItemEditor_PlaySound", resourceCulture);

	internal static string DashboardItemEditor_PlaySoundLow => ResourceManager.GetString("DashboardItemEditor_PlaySoundLow", resourceCulture);

	internal static string DashboardItemEditor_RadialGradientRadius => ResourceManager.GetString("DashboardItemEditor_RadialGradientRadius", resourceCulture);

	internal static string DashboardItemEditor_RedLine => ResourceManager.GetString("DashboardItemEditor_RedLine", resourceCulture);

	internal static string DashboardItemEditor_Scale => ResourceManager.GetString("DashboardItemEditor_Scale", resourceCulture);

	internal static string DashboardItemEditor_ScaleAndColors => ResourceManager.GetString("DashboardItemEditor_ScaleAndColors", resourceCulture);

	internal static string DashboardItemEditor_ScaleLabelFontSize => ResourceManager.GetString("DashboardItemEditor_ScaleLabelFontSize", resourceCulture);

	internal static string DashboardItemEditor_ScaleOrientation => ResourceManager.GetString("DashboardItemEditor_ScaleOrientation", resourceCulture);

	internal static string DashboardItemEditor_ScaleShaderStyle => ResourceManager.GetString("DashboardItemEditor_ScaleShaderStyle", resourceCulture);

	internal static string DashboardItemEditor_ScaleShape => ResourceManager.GetString("DashboardItemEditor_ScaleShape", resourceCulture);

	internal static string DashboardItemEditor_ScaleThickness => ResourceManager.GetString("DashboardItemEditor_ScaleThickness", resourceCulture);

	internal static string DashboardItemEditor_SelectMultiple => ResourceManager.GetString("DashboardItemEditor_SelectMultiple", resourceCulture);

	internal static string DashboardItemEditor_Sensor => ResourceManager.GetString("DashboardItemEditor_Sensor", resourceCulture);

	internal static string DashboardItemEditor_ShaderNone => ResourceManager.GetString("DashboardItemEditor_ShaderNone", resourceCulture);

	internal static string DashboardItemEditor_Solid => ResourceManager.GetString("DashboardItemEditor_Solid", resourceCulture);

	internal static string DashboardItemEditor_SoundName => ResourceManager.GetString("DashboardItemEditor_SoundName", resourceCulture);

	internal static string DashboardItemEditor_SoundWarnings => ResourceManager.GetString("DashboardItemEditor_SoundWarnings", resourceCulture);

	internal static string DashboardItemEditor_TapToSelectSensor => ResourceManager.GetString("DashboardItemEditor_TapToSelectSensor", resourceCulture);

	internal static string DashboardItemEditor_TextSizeAndColor => ResourceManager.GetString("DashboardItemEditor_TextSizeAndColor", resourceCulture);

	internal static string DashboardItemEditor_Threshold => ResourceManager.GetString("DashboardItemEditor_Threshold", resourceCulture);

	internal static string DashboardItemEditor_Title => ResourceManager.GetString("DashboardItemEditor_Title", resourceCulture);

	internal static string DashboardItemEditor_TitleTextColor => ResourceManager.GetString("DashboardItemEditor_TitleTextColor", resourceCulture);

	internal static string DashboardItemEditor_TitleTextSize => ResourceManager.GetString("DashboardItemEditor_TitleTextSize", resourceCulture);

	internal static string DashboardItemEditor_UnitsTextColor => ResourceManager.GetString("DashboardItemEditor_UnitsTextColor", resourceCulture);

	internal static string DashboardItemEditor_UnitsTextSize => ResourceManager.GetString("DashboardItemEditor_UnitsTextSize", resourceCulture);

	internal static string DashboardItemEditor_UseCustomMinMax => ResourceManager.GetString("DashboardItemEditor_UseCustomMinMax", resourceCulture);

	internal static string DashboardItemEditor_UseDefaultBackground => ResourceManager.GetString("DashboardItemEditor_UseDefaultBackground", resourceCulture);

	internal static string DashboardItemEditor_Value => ResourceManager.GetString("DashboardItemEditor_Value", resourceCulture);

	internal static string DashboardItemEditor_ValueBelowThresholdColor => ResourceManager.GetString("DashboardItemEditor_ValueBelowThresholdColor", resourceCulture);

	internal static string DashboardItemEditor_ValueExceedThresholdColor => ResourceManager.GetString("DashboardItemEditor_ValueExceedThresholdColor", resourceCulture);

	internal static string DashboardItemEditor_ValueFormat => ResourceManager.GetString("DashboardItemEditor_ValueFormat", resourceCulture);

	internal static string DashboardItemEditor_ValueTextColor => ResourceManager.GetString("DashboardItemEditor_ValueTextColor", resourceCulture);

	internal static string DashboardItemEditor_ValueTextSize => ResourceManager.GetString("DashboardItemEditor_ValueTextSize", resourceCulture);

	internal static string DashboardItemEditor_ValueUseLCDFont => ResourceManager.GetString("DashboardItemEditor_ValueUseLCDFont", resourceCulture);

	internal static string DashboardItemEditor_VisualWarnings => ResourceManager.GetString("DashboardItemEditor_VisualWarnings", resourceCulture);

	internal static string DashboardTemplateSelectorPage_ChooseDashboardPageType => ResourceManager.GetString("DashboardTemplateSelectorPage_ChooseDashboardPageType", resourceCulture);

	internal static string DashboardTemplateSelectorPage_TemplateSmaller_Text => ResourceManager.GetString("DashboardTemplateSelectorPage_TemplateSmaller_Text", resourceCulture);

	internal static string DashboardTemplateSelectorPage_TemplateSmaller_Title => ResourceManager.GetString("DashboardTemplateSelectorPage_TemplateSmaller_Title", resourceCulture);

	internal static string DataRecorderFilesListPage_Act_SelectMany => ResourceManager.GetString("DataRecorderFilesListPage_Act_SelectMany", resourceCulture);

	internal static string DataRecorderFilesListPage_DeleteFilesTitle => ResourceManager.GetString("DataRecorderFilesListPage_DeleteFilesTitle", resourceCulture);

	internal static string DataRecorderFilesListPage_DeleteFileText => ResourceManager.GetString("DataRecorderFilesListPage_DeleteFileText", resourceCulture);

	internal static string DataRecorderFilesListPage_DeleteFileTitle => ResourceManager.GetString("DataRecorderFilesListPage_DeleteFileTitle", resourceCulture);

	internal static string DataRecorderFilesListPage_EnterNewName => ResourceManager.GetString("DataRecorderFilesListPage_EnterNewName", resourceCulture);

	internal static string DataRecorderFilesListPage_ExportFile => ResourceManager.GetString("DataRecorderFilesListPage_ExportFile", resourceCulture);

	internal static string DataRecorderFilesListPage_ExportMode => ResourceManager.GetString("DataRecorderFilesListPage_ExportMode", resourceCulture);

	internal static string DataRecorderFilesListPage_ExportSend => ResourceManager.GetString("DataRecorderFilesListPage_ExportSend", resourceCulture);

	internal static string DataRecorderFilesListPage_RecordData => ResourceManager.GetString("DataRecorderFilesListPage_RecordData", resourceCulture);

	internal static string DataRecorderFilesListPage_RecordGPS => ResourceManager.GetString("DataRecorderFilesListPage_RecordGPS", resourceCulture);

	internal static string DataRecorderFilesListPage_SelectAll => ResourceManager.GetString("DataRecorderFilesListPage_SelectAll", resourceCulture);

	internal static string DataRecorderFilesListPage_SelectExportFormat => ResourceManager.GetString("DataRecorderFilesListPage_SelectExportFormat", resourceCulture);

	internal static string DataRecorderMapWithChartPage_Highlight => ResourceManager.GetString("DataRecorderMapWithChartPage_Highlight", resourceCulture);

	internal static string DataRecordItemsSelectorPage_FreeLimit2 => ResourceManager.GetString("DataRecordItemsSelectorPage_FreeLimit2", resourceCulture);

	internal static string DataRecordItemsSelectorPage_MapWithChart => ResourceManager.GetString("DataRecordItemsSelectorPage_MapWithChart", resourceCulture);

	internal static string DataRecordItemsSelectorPage_NoItemsSelectedText => ResourceManager.GetString("DataRecordItemsSelectorPage_NoItemsSelectedText", resourceCulture);

	internal static string DataRecordItemsSelectorPage_NoItemsSelectedTitle => ResourceManager.GetString("DataRecordItemsSelectorPage_NoItemsSelectedTitle", resourceCulture);

	internal static string DataRecordItemsSelectorPage_ShowRecordMultiCharts => ResourceManager.GetString("DataRecordItemsSelectorPage_ShowRecordMultiCharts", resourceCulture);

	internal static string DataRecordItemsSelectorPage_ShowRecordOneChart => ResourceManager.GetString("DataRecordItemsSelectorPage_ShowRecordOneChart", resourceCulture);

	internal static string droid_BackgroundGPS => ResourceManager.GetString("droid_BackgroundGPS", resourceCulture);

	internal static string droid_BackgroundGPSTitle => ResourceManager.GetString("droid_BackgroundGPSTitle", resourceCulture);

	internal static string droid_RequestNotificationPermissionText => ResourceManager.GetString("droid_RequestNotificationPermissionText", resourceCulture);

	internal static string droid_RequestNotificationPermissionTitle => ResourceManager.GetString("droid_RequestNotificationPermissionTitle", resourceCulture);

	internal static string droid_ServiceLabel => ResourceManager.GetString("droid_ServiceLabel", resourceCulture);

	internal static string dtc_AllUnits => ResourceManager.GetString("dtc_AllUnits", resourceCulture);

	internal static string dtc_Archive => ResourceManager.GetString("dtc_Archive", resourceCulture);

	internal static string dtc_BadELMDetected => ResourceManager.GetString("dtc_BadELMDetected", resourceCulture);

	internal static string dtc_btnClear => ResourceManager.GetString("dtc_btnClear", resourceCulture);

	internal static string dtc_btnRead => ResourceManager.GetString("dtc_btnRead", resourceCulture);

	internal static string dtc_CarBrandNotSelectedWarning => ResourceManager.GetString("dtc_CarBrandNotSelectedWarning", resourceCulture);

	internal static string dtc_CheckingConnection => ResourceManager.GetString("dtc_CheckingConnection", resourceCulture);

	internal static string dtc_ChooseECULabel => ResourceManager.GetString("dtc_ChooseECULabel", resourceCulture);

	internal static string dtc_ClearFoundDTC => ResourceManager.GetString("dtc_ClearFoundDTC", resourceCulture);

	internal static string dtc_ClearFoundsQuestion => ResourceManager.GetString("dtc_ClearFoundsQuestion", resourceCulture);

	internal static string dtc_ClearFullMode => ResourceManager.GetString("dtc_ClearFullMode", resourceCulture);

	internal static string dtc_ClearOneECUDTC => ResourceManager.GetString("dtc_ClearOneECUDTC", resourceCulture);

	internal static string dtc_DTCClearFinished_Text => ResourceManager.GetString("dtc_DTCClearFinished_Text", resourceCulture);

	internal static string dtc_DTCClearFinished_Title => ResourceManager.GetString("dtc_DTCClearFinished_Title", resourceCulture);

	internal static string dtc_ECUListHint => ResourceManager.GetString("dtc_ECUListHint", resourceCulture);

	internal static string dtc_FilteringOptions => ResourceManager.GetString("dtc_FilteringOptions", resourceCulture);

	internal static string dtc_FoundUnits => ResourceManager.GetString("dtc_FoundUnits", resourceCulture);

	internal static string dtc_NoDTC => ResourceManager.GetString("dtc_NoDTC", resourceCulture);

	internal static string dtc_NoDTCFilterHint => ResourceManager.GetString("dtc_NoDTCFilterHint", resourceCulture);

	internal static string dtc_NoECUSelected_Text => ResourceManager.GetString("dtc_NoECUSelected_Text", resourceCulture);

	internal static string dtc_NoECUSelected_Title => ResourceManager.GetString("dtc_NoECUSelected_Title", resourceCulture);

	internal static string dtc_OldStyle_Advanced => ResourceManager.GetString("dtc_OldStyle_Advanced", resourceCulture);

	internal static string dtc_OldStyle_Automatic => ResourceManager.GetString("dtc_OldStyle_Automatic", resourceCulture);

	internal static string dtc_OldStyle_btnStart => ResourceManager.GetString("dtc_OldStyle_btnStart", resourceCulture);

	internal static string dtc_OldStyle_CleanCodes_Text => ResourceManager.GetString("dtc_OldStyle_CleanCodes_Text", resourceCulture);

	internal static string dtc_OldStyle_ClearOneECUDTC => ResourceManager.GetString("dtc_OldStyle_ClearOneECUDTC", resourceCulture);

	internal static string dtc_OldStyle_ConfirmSelectedProfile => ResourceManager.GetString("dtc_OldStyle_ConfirmSelectedProfile", resourceCulture);

	internal static string dtc_OldStyle_DTCClearFinished => ResourceManager.GetString("dtc_OldStyle_DTCClearFinished", resourceCulture);

	internal static string dtc_OldStyle_DTCSettingsTitle => ResourceManager.GetString("dtc_OldStyle_DTCSettingsTitle", resourceCulture);

	internal static string dtc_OldStyle_DTCVar0_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar0_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar0_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar0_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCVar1_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar1_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar1_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar1_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCVar2_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar2_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar2_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar2_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCVar3_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar3_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar3_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar3_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCVar4_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar4_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar4_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar4_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCVar5_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar5_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar5_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar5_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCVar6_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar6_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar6_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar6_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCVar7_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar7_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar7_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar7_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCVar8_Description => ResourceManager.GetString("dtc_OldStyle_DTCVar8_Description", resourceCulture);

	internal static string dtc_OldStyle_DTCVar8_Title => ResourceManager.GetString("dtc_OldStyle_DTCVar8_Title", resourceCulture);

	internal static string dtc_OldStyle_DTCWarningText => ResourceManager.GetString("dtc_OldStyle_DTCWarningText", resourceCulture);

	internal static string dtc_OldStyle_DTCWarningTitle => ResourceManager.GetString("dtc_OldStyle_DTCWarningTitle", resourceCulture);

	internal static string dtc_OldStyle_ECU => ResourceManager.GetString("dtc_OldStyle_ECU", resourceCulture);

	internal static string dtc_OldStyle_EcuDisconnected => ResourceManager.GetString("dtc_OldStyle_EcuDisconnected", resourceCulture);

	internal static string dtc_OldStyle_NoDTCDeepRecommendation => ResourceManager.GetString("dtc_OldStyle_NoDTCDeepRecommendation", resourceCulture);

	internal static string dtc_oldStyle_NotRecommended => ResourceManager.GetString("dtc_oldStyle_NotRecommended", resourceCulture);

	internal static string dtc_OldStyle_StopOperation => ResourceManager.GetString("dtc_OldStyle_StopOperation", resourceCulture);

	internal static string dtc_OldStyle_WizardStartPage_InfoText => ResourceManager.GetString("dtc_OldStyle_WizardStartPage_InfoText", resourceCulture);

	internal static string dtc_PendingDTC => ResourceManager.GetString("dtc_PendingDTC", resourceCulture);

	internal static string dtc_PermanentDTC => ResourceManager.GetString("dtc_PermanentDTC", resourceCulture);

	internal static string dtc_SelectCarBrand => ResourceManager.GetString("dtc_SelectCarBrand", resourceCulture);

	internal static string dtc_ShowArchiveDTC => ResourceManager.GetString("dtc_ShowArchiveDTC", resourceCulture);

	internal static string dtc_ShowDTCWithUncomplitedTests => ResourceManager.GetString("dtc_ShowDTCWithUncomplitedTests", resourceCulture);

	internal static string dtc_ShowDTCWithUncomplitedTestsDescription => ResourceManager.GetString("dtc_ShowDTCWithUncomplitedTestsDescription", resourceCulture);

	internal static string dtc_Status => ResourceManager.GetString("dtc_Status", resourceCulture);

	internal static string dtc_StoredDTC => ResourceManager.GetString("dtc_StoredDTC", resourceCulture);

	internal static string dtc_TapToGetDescription => ResourceManager.GetString("dtc_TapToGetDescription", resourceCulture);

	internal static string dtc_uds_bit0_testFailed => ResourceManager.GetString("dtc_uds_bit0_testFailed", resourceCulture);

	internal static string dtc_uds_bit1_testFailedThisOperationCycle => ResourceManager.GetString("dtc_uds_bit1_testFailedThisOperationCycle", resourceCulture);

	internal static string dtc_uds_bit2_pendingDTC => ResourceManager.GetString("dtc_uds_bit2_pendingDTC", resourceCulture);

	internal static string dtc_uds_bit3_confirmedDTC => ResourceManager.GetString("dtc_uds_bit3_confirmedDTC", resourceCulture);

	internal static string dtc_uds_bit4_testNotCompletedSinceLastClear => ResourceManager.GetString("dtc_uds_bit4_testNotCompletedSinceLastClear", resourceCulture);

	internal static string dtc_uds_bit5_testFailedSinceLastClear => ResourceManager.GetString("dtc_uds_bit5_testFailedSinceLastClear", resourceCulture);

	internal static string dtc_uds_bit6_testNotCompletedThisOperationCycle => ResourceManager.GetString("dtc_uds_bit6_testNotCompletedThisOperationCycle", resourceCulture);

	internal static string dtc_uds_bit7_warningIndicatorRequested => ResourceManager.GetString("dtc_uds_bit7_warningIndicatorRequested", resourceCulture);

	internal static string dtc_UseOldStyle => ResourceManager.GetString("dtc_UseOldStyle", resourceCulture);

	internal static string ecu_Abs => ResourceManager.GetString("ecu_Abs", resourceCulture);

	internal static string ecu_Engine => ResourceManager.GetString("ecu_Engine", resourceCulture);

	internal static string ecu_Transmission => ResourceManager.GetString("ecu_Transmission", resourceCulture);

	internal static string EmissionTests_CurrentDriveCycle => ResourceManager.GetString("EmissionTests_CurrentDriveCycle", resourceCulture);

	internal static string EmissionTests_SinceDTCReset => ResourceManager.GetString("EmissionTests_SinceDTCReset", resourceCulture);

	internal static string EmissionTestsPage_CurrentDriveCycle => ResourceManager.GetString("EmissionTestsPage_CurrentDriveCycle", resourceCulture);

	internal static string EmissionTestsPage_InfoText => ResourceManager.GetString("EmissionTestsPage_InfoText", resourceCulture);

	internal static string EmissionTestsPage_SinceDTCReset => ResourceManager.GetString("EmissionTestsPage_SinceDTCReset", resourceCulture);

	internal static string Garage_MY_CAR => ResourceManager.GetString("Garage_MY_CAR", resourceCulture);

	internal static string garagePage_CarName => ResourceManager.GetString("garagePage_CarName", resourceCulture);

	internal static string garagePage_CarWithSameNameExists => ResourceManager.GetString("garagePage_CarWithSameNameExists", resourceCulture);

	internal static string garagePage_CarYear => ResourceManager.GetString("garagePage_CarYear", resourceCulture);

	internal static string garagePage_ChangeYear => ResourceManager.GetString("garagePage_ChangeYear", resourceCulture);

	internal static string garagePage_DeleteCarTitle => ResourceManager.GetString("garagePage_DeleteCarTitle", resourceCulture);

	internal static string garagePage_MY_CAR => ResourceManager.GetString("garagePage_MY_CAR", resourceCulture);

	internal static string garagePage_WrongCarName => ResourceManager.GetString("garagePage_WrongCarName", resourceCulture);

	internal static string garagePage_WrongYearFormat => ResourceManager.GetString("garagePage_WrongYearFormat", resourceCulture);

	internal static string inapp_AboutRatings => ResourceManager.GetString("inapp_AboutRatings", resourceCulture);

	internal static string inapp_AboutRatingsTitle => ResourceManager.GetString("inapp_AboutRatingsTitle", resourceCulture);

	internal static string inapp_Ads => ResourceManager.GetString("inapp_Ads", resourceCulture);

	internal static string inapp_CarScannerProAdvantages => ResourceManager.GetString("inapp_CarScannerProAdvantages", resourceCulture);

	internal static string inapp_ChoosePriceWithSubscriptions => ResourceManager.GetString("inapp_ChoosePriceWithSubscriptions", resourceCulture);

	internal static string inapp_droid_Restore => ResourceManager.GetString("inapp_droid_Restore", resourceCulture);

	internal static string inapp_FAQLabel => ResourceManager.GetString("inapp_FAQLabel", resourceCulture);

	internal static string inapp_Forever => ResourceManager.GetString("inapp_Forever", resourceCulture);

	internal static string inapp_huawei_NotLoggedIn => ResourceManager.GetString("inapp_huawei_NotLoggedIn", resourceCulture);

	internal static string inapp_ios_Restrictions => ResourceManager.GetString("inapp_ios_Restrictions", resourceCulture);

	internal static string inapp_LoadingIDs => ResourceManager.GetString("inapp_LoadingIDs", resourceCulture);

	internal static string inapp_LoadingPrices => ResourceManager.GetString("inapp_LoadingPrices", resourceCulture);

	internal static string inapp_PurchaseCantGetProductsText => ResourceManager.GetString("inapp_PurchaseCantGetProductsText", resourceCulture);

	internal static string inapp_PurchaseCantGetProductsTitle => ResourceManager.GetString("inapp_PurchaseCantGetProductsTitle", resourceCulture);

	internal static string inapp_PurchaseSomethingWrongText => ResourceManager.GetString("inapp_PurchaseSomethingWrongText", resourceCulture);

	internal static string inapp_PurchaseSomethingWrongTitle => ResourceManager.GetString("inapp_PurchaseSomethingWrongTitle", resourceCulture);

	internal static string inapp_RestorePurchases => ResourceManager.GetString("inapp_RestorePurchases", resourceCulture);

	internal static string inapp_RMA_TEXT => ResourceManager.GetString("inapp_RMA_TEXT", resourceCulture);

	internal static string inapp_ru_notRu => ResourceManager.GetString("inapp_ru_notRu", resourceCulture);

	internal static string inapp_ru_WrongVersionRestorePurchases => ResourceManager.GetString("inapp_ru_WrongVersionRestorePurchases", resourceCulture);

	internal static string inapp_rus_ErrorConnectionFail => ResourceManager.GetString("inapp_rus_ErrorConnectionFail", resourceCulture);

	internal static string inapp_RusPaymentButton => ResourceManager.GetString("inapp_RusPaymentButton", resourceCulture);

	internal static string inapp_RusPaymentsHint => ResourceManager.GetString("inapp_RusPaymentsHint", resourceCulture);

	internal static string inapp_StoreUnavailable_Text => ResourceManager.GetString("inapp_StoreUnavailable_Text", resourceCulture);

	internal static string inapp_StoreUnavailable_Title => ResourceManager.GetString("inapp_StoreUnavailable_Title", resourceCulture);

	internal static string inapp_SubscriptionHint => ResourceManager.GetString("inapp_SubscriptionHint", resourceCulture);

	internal static string inapp_SubscriptionHintHuawei => ResourceManager.GetString("inapp_SubscriptionHintHuawei", resourceCulture);

	internal static string inapp_SubscriptionTitle1m => ResourceManager.GetString("inapp_SubscriptionTitle1m", resourceCulture);

	internal static string inapp_SubscriptionTitle1y => ResourceManager.GetString("inapp_SubscriptionTitle1y", resourceCulture);

	internal static string inapp_SubscriptionTitle3m => ResourceManager.GetString("inapp_SubscriptionTitle3m", resourceCulture);

	internal static string inapp_SubscriptionTitle6m => ResourceManager.GetString("inapp_SubscriptionTitle6m", resourceCulture);

	internal static string inapp_ThankYou => ResourceManager.GetString("inapp_ThankYou", resourceCulture);

	internal static string inapp_TrialExpired => ResourceManager.GetString("inapp_TrialExpired", resourceCulture);

	internal static string inapp_UpgradeToPro => ResourceManager.GetString("inapp_UpgradeToPro", resourceCulture);

	internal static string inapp_WouldYouLikeProPrice => ResourceManager.GetString("inapp_WouldYouLikeProPrice", resourceCulture);

	internal static string m6t_1 => ResourceManager.GetString("m6t_1", resourceCulture);

	internal static string m6t_10 => ResourceManager.GetString("m6t_10", resourceCulture);

	internal static string m6t_11 => ResourceManager.GetString("m6t_11", resourceCulture);

	internal static string m6t_12 => ResourceManager.GetString("m6t_12", resourceCulture);

	internal static string m6t_2 => ResourceManager.GetString("m6t_2", resourceCulture);

	internal static string m6t_3 => ResourceManager.GetString("m6t_3", resourceCulture);

	internal static string m6t_4 => ResourceManager.GetString("m6t_4", resourceCulture);

	internal static string m6t_5 => ResourceManager.GetString("m6t_5", resourceCulture);

	internal static string m6t_6 => ResourceManager.GetString("m6t_6", resourceCulture);

	internal static string m6t_7 => ResourceManager.GetString("m6t_7", resourceCulture);

	internal static string m6t_8 => ResourceManager.GetString("m6t_8", resourceCulture);

	internal static string m6t_9 => ResourceManager.GetString("m6t_9", resourceCulture);

	internal static string m6t_ComponentId => ResourceManager.GetString("m6t_ComponentId", resourceCulture);

	internal static string m6t_default => ResourceManager.GetString("m6t_default", resourceCulture);

	internal static string m6t_dict_01 => ResourceManager.GetString("m6t_dict_01", resourceCulture);

	internal static string m6t_dict_02 => ResourceManager.GetString("m6t_dict_02", resourceCulture);

	internal static string m6t_dict_03 => ResourceManager.GetString("m6t_dict_03", resourceCulture);

	internal static string m6t_dict_04 => ResourceManager.GetString("m6t_dict_04", resourceCulture);

	internal static string m6t_dict_05 => ResourceManager.GetString("m6t_dict_05", resourceCulture);

	internal static string m6t_dict_06 => ResourceManager.GetString("m6t_dict_06", resourceCulture);

	internal static string m6t_dict_07 => ResourceManager.GetString("m6t_dict_07", resourceCulture);

	internal static string m6t_dict_08 => ResourceManager.GetString("m6t_dict_08", resourceCulture);

	internal static string m6t_dict_09 => ResourceManager.GetString("m6t_dict_09", resourceCulture);

	internal static string m6t_dict_0A => ResourceManager.GetString("m6t_dict_0A", resourceCulture);

	internal static string m6t_dict_0B => ResourceManager.GetString("m6t_dict_0B", resourceCulture);

	internal static string m6t_dict_0C => ResourceManager.GetString("m6t_dict_0C", resourceCulture);

	internal static string m6t_dict_0D => ResourceManager.GetString("m6t_dict_0D", resourceCulture);

	internal static string m6t_dict_0E => ResourceManager.GetString("m6t_dict_0E", resourceCulture);

	internal static string m6t_dict_0F => ResourceManager.GetString("m6t_dict_0F", resourceCulture);

	internal static string m6t_dict_10 => ResourceManager.GetString("m6t_dict_10", resourceCulture);

	internal static string m6t_dict_21 => ResourceManager.GetString("m6t_dict_21", resourceCulture);

	internal static string m6t_dict_22 => ResourceManager.GetString("m6t_dict_22", resourceCulture);

	internal static string m6t_dict_23 => ResourceManager.GetString("m6t_dict_23", resourceCulture);

	internal static string m6t_dict_24 => ResourceManager.GetString("m6t_dict_24", resourceCulture);

	internal static string m6t_dict_31 => ResourceManager.GetString("m6t_dict_31", resourceCulture);

	internal static string m6t_dict_32 => ResourceManager.GetString("m6t_dict_32", resourceCulture);

	internal static string m6t_dict_33 => ResourceManager.GetString("m6t_dict_33", resourceCulture);

	internal static string m6t_dict_34 => ResourceManager.GetString("m6t_dict_34", resourceCulture);

	internal static string m6t_dict_35 => ResourceManager.GetString("m6t_dict_35", resourceCulture);

	internal static string m6t_dict_36 => ResourceManager.GetString("m6t_dict_36", resourceCulture);

	internal static string m6t_dict_37 => ResourceManager.GetString("m6t_dict_37", resourceCulture);

	internal static string m6t_dict_38 => ResourceManager.GetString("m6t_dict_38", resourceCulture);

	internal static string m6t_dict_39 => ResourceManager.GetString("m6t_dict_39", resourceCulture);

	internal static string m6t_dict_3A => ResourceManager.GetString("m6t_dict_3A", resourceCulture);

	internal static string m6t_dict_3B => ResourceManager.GetString("m6t_dict_3B", resourceCulture);

	internal static string m6t_dict_3C => ResourceManager.GetString("m6t_dict_3C", resourceCulture);

	internal static string m6t_dict_3D => ResourceManager.GetString("m6t_dict_3D", resourceCulture);

	internal static string m6t_dict_41 => ResourceManager.GetString("m6t_dict_41", resourceCulture);

	internal static string m6t_dict_42 => ResourceManager.GetString("m6t_dict_42", resourceCulture);

	internal static string m6t_dict_43 => ResourceManager.GetString("m6t_dict_43", resourceCulture);

	internal static string m6t_dict_44 => ResourceManager.GetString("m6t_dict_44", resourceCulture);

	internal static string m6t_dict_45 => ResourceManager.GetString("m6t_dict_45", resourceCulture);

	internal static string m6t_dict_46 => ResourceManager.GetString("m6t_dict_46", resourceCulture);

	internal static string m6t_dict_47 => ResourceManager.GetString("m6t_dict_47", resourceCulture);

	internal static string m6t_dict_48 => ResourceManager.GetString("m6t_dict_48", resourceCulture);

	internal static string m6t_dict_49 => ResourceManager.GetString("m6t_dict_49", resourceCulture);

	internal static string m6t_dict_4A => ResourceManager.GetString("m6t_dict_4A", resourceCulture);

	internal static string m6t_dict_4B => ResourceManager.GetString("m6t_dict_4B", resourceCulture);

	internal static string m6t_dict_4C => ResourceManager.GetString("m6t_dict_4C", resourceCulture);

	internal static string m6t_dict_4D => ResourceManager.GetString("m6t_dict_4D", resourceCulture);

	internal static string m6t_dict_4E => ResourceManager.GetString("m6t_dict_4E", resourceCulture);

	internal static string m6t_dict_4F => ResourceManager.GetString("m6t_dict_4F", resourceCulture);

	internal static string m6t_dict_50 => ResourceManager.GetString("m6t_dict_50", resourceCulture);

	internal static string m6t_dict_61 => ResourceManager.GetString("m6t_dict_61", resourceCulture);

	internal static string m6t_dict_62 => ResourceManager.GetString("m6t_dict_62", resourceCulture);

	internal static string m6t_dict_63 => ResourceManager.GetString("m6t_dict_63", resourceCulture);

	internal static string m6t_dict_64 => ResourceManager.GetString("m6t_dict_64", resourceCulture);

	internal static string m6t_dict_71 => ResourceManager.GetString("m6t_dict_71", resourceCulture);

	internal static string m6t_dict_72 => ResourceManager.GetString("m6t_dict_72", resourceCulture);

	internal static string m6t_dict_73 => ResourceManager.GetString("m6t_dict_73", resourceCulture);

	internal static string m6t_dict_74 => ResourceManager.GetString("m6t_dict_74", resourceCulture);

	internal static string m6t_dict_81 => ResourceManager.GetString("m6t_dict_81", resourceCulture);

	internal static string m6t_dict_82 => ResourceManager.GetString("m6t_dict_82", resourceCulture);

	internal static string m6t_dict_83 => ResourceManager.GetString("m6t_dict_83", resourceCulture);

	internal static string m6t_dict_84 => ResourceManager.GetString("m6t_dict_84", resourceCulture);

	internal static string m6t_dict_85 => ResourceManager.GetString("m6t_dict_85", resourceCulture);

	internal static string m6t_dict_86 => ResourceManager.GetString("m6t_dict_86", resourceCulture);

	internal static string m6t_dict_90 => ResourceManager.GetString("m6t_dict_90", resourceCulture);

	internal static string m6t_dict_91 => ResourceManager.GetString("m6t_dict_91", resourceCulture);

	internal static string m6t_dict_98 => ResourceManager.GetString("m6t_dict_98", resourceCulture);

	internal static string m6t_dict_99 => ResourceManager.GetString("m6t_dict_99", resourceCulture);

	internal static string m6t_dict_A1 => ResourceManager.GetString("m6t_dict_A1", resourceCulture);

	internal static string m6t_dict_A2 => ResourceManager.GetString("m6t_dict_A2", resourceCulture);

	internal static string m6t_dict_A3 => ResourceManager.GetString("m6t_dict_A3", resourceCulture);

	internal static string m6t_dict_A4 => ResourceManager.GetString("m6t_dict_A4", resourceCulture);

	internal static string m6t_dict_A5 => ResourceManager.GetString("m6t_dict_A5", resourceCulture);

	internal static string m6t_dict_A6 => ResourceManager.GetString("m6t_dict_A6", resourceCulture);

	internal static string m6t_dict_A7 => ResourceManager.GetString("m6t_dict_A7", resourceCulture);

	internal static string m6t_dict_A8 => ResourceManager.GetString("m6t_dict_A8", resourceCulture);

	internal static string m6t_dict_A9 => ResourceManager.GetString("m6t_dict_A9", resourceCulture);

	internal static string m6t_dict_AA => ResourceManager.GetString("m6t_dict_AA", resourceCulture);

	internal static string m6t_dict_AB => ResourceManager.GetString("m6t_dict_AB", resourceCulture);

	internal static string m6t_dict_AC => ResourceManager.GetString("m6t_dict_AC", resourceCulture);

	internal static string m6t_dict_AD => ResourceManager.GetString("m6t_dict_AD", resourceCulture);

	internal static string m6t_dict_B0 => ResourceManager.GetString("m6t_dict_B0", resourceCulture);

	internal static string m6t_dict_B1 => ResourceManager.GetString("m6t_dict_B1", resourceCulture);

	internal static string m6t_MID => ResourceManager.GetString("m6t_MID", resourceCulture);

	internal static string m6t_TID => ResourceManager.GetString("m6t_TID", resourceCulture);

	internal static string main_BadELM => ResourceManager.GetString("main_BadELM", resourceCulture);

	internal static string main_btnAllSensors => ResourceManager.GetString("main_btnAllSensors", resourceCulture);

	internal static string main_btnBuyPro => ResourceManager.GetString("main_btnBuyPro", resourceCulture);

	internal static string main_btnCoding => ResourceManager.GetString("main_btnCoding", resourceCulture);

	internal static string main_BtnConnect => ResourceManager.GetString("main_BtnConnect", resourceCulture);

	internal static string main_btnDashboard => ResourceManager.GetString("main_btnDashboard", resourceCulture);

	internal static string main_btnDemo => ResourceManager.GetString("main_btnDemo", resourceCulture);

	internal static string main_BtnDisconnect => ResourceManager.GetString("main_BtnDisconnect", resourceCulture);

	internal static string main_btnDtcErrors => ResourceManager.GetString("main_btnDtcErrors", resourceCulture);

	internal static string main_btnEcuIdents => ResourceManager.GetString("main_btnEcuIdents", resourceCulture);

	internal static string main_btnEmissionTests => ResourceManager.GetString("main_btnEmissionTests", resourceCulture);

	internal static string main_btnFreezeFrame => ResourceManager.GetString("main_btnFreezeFrame", resourceCulture);

	internal static string main_btnGarage => ResourceManager.GetString("main_btnGarage", resourceCulture);

	internal static string main_btnLiveData => ResourceManager.GetString("main_btnLiveData", resourceCulture);

	internal static string main_btnMode06 => ResourceManager.GetString("main_btnMode06", resourceCulture);

	internal static string main_btnRecords => ResourceManager.GetString("main_btnRecords", resourceCulture);

	internal static string main_btnSettings => ResourceManager.GetString("main_btnSettings", resourceCulture);

	internal static string main_btnSpeedTest => ResourceManager.GetString("main_btnSpeedTest", resourceCulture);

	internal static string main_btnStatistics => ResourceManager.GetString("main_btnStatistics", resourceCulture);

	internal static string main_btnTerminal => ResourceManager.GetString("main_btnTerminal", resourceCulture);

	internal static string main_CalibrationId => ResourceManager.GetString("main_CalibrationId", resourceCulture);

	internal static string main_CANOptimizationText => ResourceManager.GetString("main_CANOptimizationText", resourceCulture);

	internal static string main_CANOptimizationTitle => ResourceManager.GetString("main_CANOptimizationTitle", resourceCulture);

	internal static string main_CanWarningText => ResourceManager.GetString("main_CanWarningText", resourceCulture);

	internal static string main_ChangeWiFiNo => ResourceManager.GetString("main_ChangeWiFiNo", resourceCulture);

	internal static string main_ChangeWiFiQuestion => ResourceManager.GetString("main_ChangeWiFiQuestion", resourceCulture);

	internal static string main_ChangeWiFiYes => ResourceManager.GetString("main_ChangeWiFiYes", resourceCulture);

	internal static string main_CheckingSupportedPids => ResourceManager.GetString("main_CheckingSupportedPids", resourceCulture);

	internal static string main_ConnectedToElmOnlyTitle => ResourceManager.GetString("main_ConnectedToElmOnlyTitle", resourceCulture);

	internal static string main_ConnectingToECU => ResourceManager.GetString("main_ConnectingToECU", resourceCulture);

	internal static string main_ConnectingToELM => ResourceManager.GetString("main_ConnectingToELM", resourceCulture);

	internal static string main_ConnectingToWiFiNetwork => ResourceManager.GetString("main_ConnectingToWiFiNetwork", resourceCulture);

	internal static string main_ConnectionInProgressText => ResourceManager.GetString("main_ConnectionInProgressText", resourceCulture);

	internal static string main_ConnectionTroubleshootingTextNoECU => ResourceManager.GetString("main_ConnectionTroubleshootingTextNoECU", resourceCulture);

	internal static string main_ConnectionTroubleshootingTextNoELM => ResourceManager.GetString("main_ConnectionTroubleshootingTextNoELM", resourceCulture);

	internal static string main_ConnectionTroubleshootingTitle => ResourceManager.GetString("main_ConnectionTroubleshootingTitle", resourceCulture);

	internal static string main_DisconnectedFromELMText => ResourceManager.GetString("main_DisconnectedFromELMText", resourceCulture);

	internal static string main_DisconnectedFromELMTitle => ResourceManager.GetString("main_DisconnectedFromELMTitle", resourceCulture);

	internal static string main_DroidDisableMobileData => ResourceManager.GetString("main_DroidDisableMobileData", resourceCulture);

	internal static string main_ECU_Connection => ResourceManager.GetString("main_ECU_Connection", resourceCulture);

	internal static string main_ECUinitProgressStage1 => ResourceManager.GetString("main_ECUinitProgressStage1", resourceCulture);

	internal static string main_ECUinitProgressStage1_Advanced => ResourceManager.GetString("main_ECUinitProgressStage1_Advanced", resourceCulture);

	internal static string main_ECUinitProgressStage2 => ResourceManager.GetString("main_ECUinitProgressStage2", resourceCulture);

	internal static string main_ECUName => ResourceManager.GetString("main_ECUName", resourceCulture);

	internal static string main_ELM_Connection => ResourceManager.GetString("main_ELM_Connection", resourceCulture);

	internal static string main_Exit => ResourceManager.GetString("main_Exit", resourceCulture);

	internal static string main_ios14Warning => ResourceManager.GetString("main_ios14Warning", resourceCulture);

	internal static string main_ios14WarningBluetooth => ResourceManager.GetString("main_ios14WarningBluetooth", resourceCulture);

	internal static string main_ios14WarningWiFi => ResourceManager.GetString("main_ios14WarningWiFi", resourceCulture);

	internal static string main_NewVersionAvailable => ResourceManager.GetString("main_NewVersionAvailable", resourceCulture);

	internal static string main_NissanDetected => ResourceManager.GetString("main_NissanDetected", resourceCulture);

	internal static string main_No => ResourceManager.GetString("main_No", resourceCulture);

	internal static string main_NoBluetoothPermissionText => ResourceManager.GetString("main_NoBluetoothPermissionText", resourceCulture);

	internal static string main_NoBT_DeviceSelectedText => ResourceManager.GetString("main_NoBT_DeviceSelectedText", resourceCulture);

	internal static string main_NoBT_DeviceSelectedTitle => ResourceManager.GetString("main_NoBT_DeviceSelectedTitle", resourceCulture);

	internal static string main_NoBTLE_DeviceSelectedText => ResourceManager.GetString("main_NoBTLE_DeviceSelectedText", resourceCulture);

	internal static string main_NoBTLE_DeviceSelectedTitle => ResourceManager.GetString("main_NoBTLE_DeviceSelectedTitle", resourceCulture);

	internal static string main_NoWiFi => ResourceManager.GetString("main_NoWiFi", resourceCulture);

	internal static string main_NoWiFiWarning_Text => ResourceManager.GetString("main_NoWiFiWarning_Text", resourceCulture);

	internal static string main_NoWiFiWarning_Title => ResourceManager.GetString("main_NoWiFiWarning_Title", resourceCulture);

	internal static string main_OBDProtocol => ResourceManager.GetString("main_OBDProtocol", resourceCulture);

	internal static string main_PidDetectionInterruptedTitle => ResourceManager.GetString("main_PidDetectionInterruptedTitle", resourceCulture);

	internal static string main_RequestingPIDs => ResourceManager.GetString("main_RequestingPIDs", resourceCulture);

	internal static string main_RPMFixWarning_Text => ResourceManager.GetString("main_RPMFixWarning_Text", resourceCulture);

	internal static string main_RPMFixWarning_Title => ResourceManager.GetString("main_RPMFixWarning_Title", resourceCulture);

	internal static string main_SelectConnectionProfileText => ResourceManager.GetString("main_SelectConnectionProfileText", resourceCulture);

	internal static string main_SelectedConnectionProfile => ResourceManager.GetString("main_SelectedConnectionProfile", resourceCulture);

	internal static string main_StatusConnected => ResourceManager.GetString("main_StatusConnected", resourceCulture);

	internal static string main_StatusConnecting => ResourceManager.GetString("main_StatusConnecting", resourceCulture);

	internal static string main_StatusDisconnected => ResourceManager.GetString("main_StatusDisconnected", resourceCulture);

	internal static string main_VersionOutdatedText => ResourceManager.GetString("main_VersionOutdatedText", resourceCulture);

	internal static string main_VersionOutdatedTitle => ResourceManager.GetString("main_VersionOutdatedTitle", resourceCulture);

	internal static string main_WrongNetwork => ResourceManager.GetString("main_WrongNetwork", resourceCulture);

	internal static string main_Yes => ResourceManager.GetString("main_Yes", resourceCulture);

	internal static string Mode06Alert_Text => ResourceManager.GetString("Mode06Alert_Text", resourceCulture);

	internal static string Mode06Page_btnRefresh_Reading => ResourceManager.GetString("Mode06Page_btnRefresh_Reading", resourceCulture);

	internal static string Mode06Page_CreateSensor => ResourceManager.GetString("Mode06Page_CreateSensor", resourceCulture);

	internal static string Mode06Page_NotSupported => ResourceManager.GetString("Mode06Page_NotSupported", resourceCulture);

	internal static string Mode06Page_NotSupported_OrBadELM => ResourceManager.GetString("Mode06Page_NotSupported_OrBadELM", resourceCulture);

	internal static string Mode06Page_SensorCreated_Text => ResourceManager.GetString("Mode06Page_SensorCreated_Text", resourceCulture);

	internal static string Mode06Page_SensorCreated_Title => ResourceManager.GetString("Mode06Page_SensorCreated_Title", resourceCulture);

	internal static string Mode06Page_tbAttention => ResourceManager.GetString("Mode06Page_tbAttention", resourceCulture);

	internal static string Mode06Page_tbFailed => ResourceManager.GetString("Mode06Page_tbFailed", resourceCulture);

	internal static string Mode06Page_tbInfo => ResourceManager.GetString("Mode06Page_tbInfo", resourceCulture);

	internal static string Mode06Page_tbInPro => ResourceManager.GetString("Mode06Page_tbInPro", resourceCulture);

	internal static string Mode06Page_tbInPro_Text => ResourceManager.GetString("Mode06Page_tbInPro.Text", resourceCulture);

	internal static string Mode06Page_tbMaximum => ResourceManager.GetString("Mode06Page_tbMaximum", resourceCulture);

	internal static string Mode06Page_tbMinimum => ResourceManager.GetString("Mode06Page_tbMinimum", resourceCulture);

	internal static string Mode06Page_tbPassed => ResourceManager.GetString("Mode06Page_tbPassed", resourceCulture);

	internal static string Mode06Page_tbResult => ResourceManager.GetString("Mode06Page_tbResult", resourceCulture);

	internal static string Mode06Page_tbValue => ResourceManager.GetString("Mode06Page_tbValue", resourceCulture);

	internal static string Mode06Page_Title => ResourceManager.GetString("Mode06Page_Title", resourceCulture);

	internal static string obdreader_DisconnectedBecauseMaxAttempts_Text => ResourceManager.GetString("obdreader_DisconnectedBecauseMaxAttempts_Text", resourceCulture);

	internal static string permissions_PermissionsExplanation12 => ResourceManager.GetString("permissions_PermissionsExplanation12", resourceCulture);

	internal static string permissions_TapNextToGrantPermissions => ResourceManager.GetString("permissions_TapNextToGrantPermissions", resourceCulture);

	internal static string PID_0101_Short => ResourceManager.GetString("PID_0101_Short", resourceCulture);

	internal static string PID_0101_Status => ResourceManager.GetString("PID_0101_Status", resourceCulture);

	internal static string PID_0102 => ResourceManager.GetString("PID_0102", resourceCulture);

	internal static string PID_0103 => ResourceManager.GetString("PID_0103", resourceCulture);

	internal static string PID_0103_Short => ResourceManager.GetString("PID_0103_Short", resourceCulture);

	internal static string PID_0104 => ResourceManager.GetString("PID_0104", resourceCulture);

	internal static string PID_0104_Short => ResourceManager.GetString("PID_0104_Short", resourceCulture);

	internal static string PID_0105 => ResourceManager.GetString("PID_0105", resourceCulture);

	internal static string PID_0105_Short => ResourceManager.GetString("PID_0105_Short", resourceCulture);

	internal static string PID_0106 => ResourceManager.GetString("PID_0106", resourceCulture);

	internal static string PID_0106_Short => ResourceManager.GetString("PID_0106_Short", resourceCulture);

	internal static string PID_0107 => ResourceManager.GetString("PID_0107", resourceCulture);

	internal static string PID_0107_Short => ResourceManager.GetString("PID_0107_Short", resourceCulture);

	internal static string PID_0108 => ResourceManager.GetString("PID_0108", resourceCulture);

	internal static string PID_0108_Short => ResourceManager.GetString("PID_0108_Short", resourceCulture);

	internal static string PID_0109 => ResourceManager.GetString("PID_0109", resourceCulture);

	internal static string PID_0109_Short => ResourceManager.GetString("PID_0109_Short", resourceCulture);

	internal static string PID_010A => ResourceManager.GetString("PID_010A", resourceCulture);

	internal static string PID_010B => ResourceManager.GetString("PID_010B", resourceCulture);

	internal static string PID_010B_Short => ResourceManager.GetString("PID_010B_Short", resourceCulture);

	internal static string PID_010C => ResourceManager.GetString("PID_010C", resourceCulture);

	internal static string PID_010D => ResourceManager.GetString("PID_010D", resourceCulture);

	internal static string PID_010D_Short => ResourceManager.GetString("PID_010D_Short", resourceCulture);

	internal static string PID_010E => ResourceManager.GetString("PID_010E", resourceCulture);

	internal static string PID_010E_Short => ResourceManager.GetString("PID_010E_Short", resourceCulture);

	internal static string PID_010F => ResourceManager.GetString("PID_010F", resourceCulture);

	internal static string PID_010F_Short => ResourceManager.GetString("PID_010F_Short", resourceCulture);

	internal static string PID_0110 => ResourceManager.GetString("PID_0110", resourceCulture);

	internal static string PID_0110_Short => ResourceManager.GetString("PID_0110_Short", resourceCulture);

	internal static string PID_0111 => ResourceManager.GetString("PID_0111", resourceCulture);

	internal static string PID_0111_Short => ResourceManager.GetString("PID_0111_Short", resourceCulture);

	internal static string PID_0112 => ResourceManager.GetString("PID_0112", resourceCulture);

	internal static string PID_0112_Short => ResourceManager.GetString("PID_0112_Short", resourceCulture);

	internal static string PID_0114 => ResourceManager.GetString("PID_0114", resourceCulture);

	internal static string PID_0114_Trim_Short => ResourceManager.GetString("PID_0114_Trim_Short", resourceCulture);

	internal static string PID_0114_Volt_Short => ResourceManager.GetString("PID_0114_Volt_Short", resourceCulture);

	internal static string PID_0115 => ResourceManager.GetString("PID_0115", resourceCulture);

	internal static string PID_0115_Trim_Short => ResourceManager.GetString("PID_0115_Trim_Short", resourceCulture);

	internal static string PID_0115_Volt_Short => ResourceManager.GetString("PID_0115_Volt_Short", resourceCulture);

	internal static string PID_0116 => ResourceManager.GetString("PID_0116", resourceCulture);

	internal static string PID_0116_Trim_Short => ResourceManager.GetString("PID_0116_Trim_Short", resourceCulture);

	internal static string PID_0116_Volt_Short => ResourceManager.GetString("PID_0116_Volt_Short", resourceCulture);

	internal static string PID_0117 => ResourceManager.GetString("PID_0117", resourceCulture);

	internal static string PID_0117_Trim_Short => ResourceManager.GetString("PID_0117_Trim_Short", resourceCulture);

	internal static string PID_0117_Volt_Short => ResourceManager.GetString("PID_0117_Volt_Short", resourceCulture);

	internal static string PID_0118 => ResourceManager.GetString("PID_0118", resourceCulture);

	internal static string PID_0118_Trim_Short => ResourceManager.GetString("PID_0118_Trim_Short", resourceCulture);

	internal static string PID_0118_Volt_Short => ResourceManager.GetString("PID_0118_Volt_Short", resourceCulture);

	internal static string PID_0119 => ResourceManager.GetString("PID_0119", resourceCulture);

	internal static string PID_0119_Trim_Short => ResourceManager.GetString("PID_0119_Trim_Short", resourceCulture);

	internal static string PID_0119_Volt_Short => ResourceManager.GetString("PID_0119_Volt_Short", resourceCulture);

	internal static string PID_011A => ResourceManager.GetString("PID_011A", resourceCulture);

	internal static string PID_011A_Trim_Short => ResourceManager.GetString("PID_011A_Trim_Short", resourceCulture);

	internal static string PID_011A_Volt_Short => ResourceManager.GetString("PID_011A_Volt_Short", resourceCulture);

	internal static string PID_011B => ResourceManager.GetString("PID_011B", resourceCulture);

	internal static string PID_011B_Trim_Short => ResourceManager.GetString("PID_011B_Trim_Short", resourceCulture);

	internal static string PID_011B_Volt_Short => ResourceManager.GetString("PID_011B_Volt_Short", resourceCulture);

	internal static string PID_011C => ResourceManager.GetString("PID_011C", resourceCulture);

	internal static string PID_011C_Short => ResourceManager.GetString("PID_011C_Short", resourceCulture);

	internal static string PID_011E => ResourceManager.GetString("PID_011E", resourceCulture);

	internal static string PID_011F => ResourceManager.GetString("PID_011F", resourceCulture);

	internal static string PID_011F_Short => ResourceManager.GetString("PID_011F_Short", resourceCulture);

	internal static string PID_0121 => ResourceManager.GetString("PID_0121", resourceCulture);

	internal static string PID_0122 => ResourceManager.GetString("PID_0122", resourceCulture);

	internal static string PID_0122_Short => ResourceManager.GetString("PID_0122_Short", resourceCulture);

	internal static string PID_0123 => ResourceManager.GetString("PID_0123", resourceCulture);

	internal static string PID_0123_Short => ResourceManager.GetString("PID_0123_Short", resourceCulture);

	internal static string PID_0124 => ResourceManager.GetString("PID_0124", resourceCulture);

	internal static string PID_0124_Eq_Short => ResourceManager.GetString("PID_0124_Eq_Short", resourceCulture);

	internal static string PID_0124_Volt_Short => ResourceManager.GetString("PID_0124_Volt_Short", resourceCulture);

	internal static string PID_0125 => ResourceManager.GetString("PID_0125", resourceCulture);

	internal static string PID_0125_Eq_Short => ResourceManager.GetString("PID_0125_Eq_Short", resourceCulture);

	internal static string PID_0125_Volt_Short => ResourceManager.GetString("PID_0125_Volt_Short", resourceCulture);

	internal static string PID_0126 => ResourceManager.GetString("PID_0126", resourceCulture);

	internal static string PID_0126_Eq_Short => ResourceManager.GetString("PID_0126_Eq_Short", resourceCulture);

	internal static string PID_0126_Volt_Short => ResourceManager.GetString("PID_0126_Volt_Short", resourceCulture);

	internal static string PID_0127 => ResourceManager.GetString("PID_0127", resourceCulture);

	internal static string PID_0127_Eq_Short => ResourceManager.GetString("PID_0127_Eq_Short", resourceCulture);

	internal static string PID_0127_Volt_Short => ResourceManager.GetString("PID_0127_Volt_Short", resourceCulture);

	internal static string PID_0128 => ResourceManager.GetString("PID_0128", resourceCulture);

	internal static string PID_0128_Eq_Short => ResourceManager.GetString("PID_0128_Eq_Short", resourceCulture);

	internal static string PID_0128_Volt_Short => ResourceManager.GetString("PID_0128_Volt_Short", resourceCulture);

	internal static string PID_0129 => ResourceManager.GetString("PID_0129", resourceCulture);

	internal static string PID_0129_Eq_Short => ResourceManager.GetString("PID_0129_Eq_Short", resourceCulture);

	internal static string PID_0129_Volt_Short => ResourceManager.GetString("PID_0129_Volt_Short", resourceCulture);

	internal static string PID_012A => ResourceManager.GetString("PID_012A", resourceCulture);

	internal static string PID_012A_Eq_Short => ResourceManager.GetString("PID_012A_Eq_Short", resourceCulture);

	internal static string PID_012A_Volt_Short => ResourceManager.GetString("PID_012A_Volt_Short", resourceCulture);

	internal static string PID_012B => ResourceManager.GetString("PID_012B", resourceCulture);

	internal static string PID_012B_Eq_Short => ResourceManager.GetString("PID_012B_Eq_Short", resourceCulture);

	internal static string PID_012B_Volt_Short => ResourceManager.GetString("PID_012B_Volt_Short", resourceCulture);

	internal static string PID_012C => ResourceManager.GetString("PID_012C", resourceCulture);

	internal static string PID_012C_Short => ResourceManager.GetString("PID_012C_Short", resourceCulture);

	internal static string PID_012D => ResourceManager.GetString("PID_012D", resourceCulture);

	internal static string PID_012E => ResourceManager.GetString("PID_012E", resourceCulture);

	internal static string PID_012E_Short => ResourceManager.GetString("PID_012E_Short", resourceCulture);

	internal static string PID_012F => ResourceManager.GetString("PID_012F", resourceCulture);

	internal static string PID_0130 => ResourceManager.GetString("PID_0130", resourceCulture);

	internal static string PID_0131 => ResourceManager.GetString("PID_0131", resourceCulture);

	internal static string PID_0132 => ResourceManager.GetString("PID_0132", resourceCulture);

	internal static string PID_0132_Short => ResourceManager.GetString("PID_0132_Short", resourceCulture);

	internal static string PID_0133 => ResourceManager.GetString("PID_0133", resourceCulture);

	internal static string PID_0133_Short => ResourceManager.GetString("PID_0133_Short", resourceCulture);

	internal static string PID_0134 => ResourceManager.GetString("PID_0134", resourceCulture);

	internal static string PID_0134_Current_Short => ResourceManager.GetString("PID_0134_Current_Short", resourceCulture);

	internal static string PID_0134_Eq_Short => ResourceManager.GetString("PID_0134_Eq_Short", resourceCulture);

	internal static string PID_0135 => ResourceManager.GetString("PID_0135", resourceCulture);

	internal static string PID_0135_Current_Short => ResourceManager.GetString("PID_0135_Current_Short", resourceCulture);

	internal static string PID_0135_Eq_Short => ResourceManager.GetString("PID_0135_Eq_Short", resourceCulture);

	internal static string PID_0136 => ResourceManager.GetString("PID_0136", resourceCulture);

	internal static string PID_0136_Current_Short => ResourceManager.GetString("PID_0136_Current_Short", resourceCulture);

	internal static string PID_0136_Eq_Short => ResourceManager.GetString("PID_0136_Eq_Short", resourceCulture);

	internal static string PID_0137 => ResourceManager.GetString("PID_0137", resourceCulture);

	internal static string PID_0137_Current_Short => ResourceManager.GetString("PID_0137_Current_Short", resourceCulture);

	internal static string PID_0137_Eq_Short => ResourceManager.GetString("PID_0137_Eq_Short", resourceCulture);

	internal static string PID_0138 => ResourceManager.GetString("PID_0138", resourceCulture);

	internal static string PID_0138_Current_Short => ResourceManager.GetString("PID_0138_Current_Short", resourceCulture);

	internal static string PID_0138_Eq_Short => ResourceManager.GetString("PID_0138_Eq_Short", resourceCulture);

	internal static string PID_0139 => ResourceManager.GetString("PID_0139", resourceCulture);

	internal static string PID_0139_Current_Short => ResourceManager.GetString("PID_0139_Current_Short", resourceCulture);

	internal static string PID_0139_Eq_Short => ResourceManager.GetString("PID_0139_Eq_Short", resourceCulture);

	internal static string PID_013A => ResourceManager.GetString("PID_013A", resourceCulture);

	internal static string PID_013A_Current_Short => ResourceManager.GetString("PID_013A_Current_Short", resourceCulture);

	internal static string PID_013A_Eq_Short => ResourceManager.GetString("PID_013A_Eq_Short", resourceCulture);

	internal static string PID_013B => ResourceManager.GetString("PID_013B", resourceCulture);

	internal static string PID_013B_Current_Short => ResourceManager.GetString("PID_013B_Current_Short", resourceCulture);

	internal static string PID_013B_Eq_Short => ResourceManager.GetString("PID_013B_Eq_Short", resourceCulture);

	internal static string PID_013C => ResourceManager.GetString("PID_013C", resourceCulture);

	internal static string PID_013C_Short => ResourceManager.GetString("PID_013C_Short", resourceCulture);

	internal static string PID_013D => ResourceManager.GetString("PID_013D", resourceCulture);

	internal static string PID_013D_Short => ResourceManager.GetString("PID_013D_Short", resourceCulture);

	internal static string PID_013E => ResourceManager.GetString("PID_013E", resourceCulture);

	internal static string PID_013E_Short => ResourceManager.GetString("PID_013E_Short", resourceCulture);

	internal static string PID_013F => ResourceManager.GetString("PID_013F", resourceCulture);

	internal static string PID_013F_Short => ResourceManager.GetString("PID_013F_Short", resourceCulture);

	internal static string PID_0141 => ResourceManager.GetString("PID_0141", resourceCulture);

	internal static string PID_0141_Short => ResourceManager.GetString("PID_0141_Short", resourceCulture);

	internal static string PID_0142 => ResourceManager.GetString("PID_0142", resourceCulture);

	internal static string PID_0142_Short => ResourceManager.GetString("PID_0142_Short", resourceCulture);

	internal static string PID_0143 => ResourceManager.GetString("PID_0143", resourceCulture);

	internal static string PID_0143_Short => ResourceManager.GetString("PID_0143_Short", resourceCulture);

	internal static string PID_0144 => ResourceManager.GetString("PID_0144", resourceCulture);

	internal static string PID_0144_Short => ResourceManager.GetString("PID_0144_Short", resourceCulture);

	internal static string PID_0145 => ResourceManager.GetString("PID_0145", resourceCulture);

	internal static string PID_0145_Short => ResourceManager.GetString("PID_0145_Short", resourceCulture);

	internal static string PID_0146 => ResourceManager.GetString("PID_0146", resourceCulture);

	internal static string PID_0147 => ResourceManager.GetString("PID_0147", resourceCulture);

	internal static string PID_0148 => ResourceManager.GetString("PID_0148", resourceCulture);

	internal static string PID_0149 => ResourceManager.GetString("PID_0149", resourceCulture);

	internal static string PID_014A => ResourceManager.GetString("PID_014A", resourceCulture);

	internal static string PID_014B => ResourceManager.GetString("PID_014B", resourceCulture);

	internal static string PID_014C => ResourceManager.GetString("PID_014C", resourceCulture);

	internal static string PID_014C_Short => ResourceManager.GetString("PID_014C_Short", resourceCulture);

	internal static string PID_014D => ResourceManager.GetString("PID_014D", resourceCulture);

	internal static string PID_014E => ResourceManager.GetString("PID_014E", resourceCulture);

	internal static string PID_014F => ResourceManager.GetString("PID_014F", resourceCulture);

	internal static string PID_0150 => ResourceManager.GetString("PID_0150", resourceCulture);

	internal static string PID_0151 => ResourceManager.GetString("PID_0151", resourceCulture);

	internal static string PID_0152 => ResourceManager.GetString("PID_0152", resourceCulture);

	internal static string PID_0153 => ResourceManager.GetString("PID_0153", resourceCulture);

	internal static string PID_0154 => ResourceManager.GetString("PID_0154", resourceCulture);

	internal static string PID_0155 => ResourceManager.GetString("PID_0155", resourceCulture);

	internal static string PID_0156 => ResourceManager.GetString("PID_0156", resourceCulture);

	internal static string PID_0157 => ResourceManager.GetString("PID_0157", resourceCulture);

	internal static string PID_0158 => ResourceManager.GetString("PID_0158", resourceCulture);

	internal static string PID_0159 => ResourceManager.GetString("PID_0159", resourceCulture);

	internal static string PID_015A => ResourceManager.GetString("PID_015A", resourceCulture);

	internal static string PID_015A_Short => ResourceManager.GetString("PID_015A_Short", resourceCulture);

	internal static string PID_015B => ResourceManager.GetString("PID_015B", resourceCulture);

	internal static string PID_015C => ResourceManager.GetString("PID_015C", resourceCulture);

	internal static string PID_015D => ResourceManager.GetString("PID_015D", resourceCulture);

	internal static string PID_015E => ResourceManager.GetString("PID_015E", resourceCulture);

	internal static string PID_0161 => ResourceManager.GetString("PID_0161", resourceCulture);

	internal static string PID_0162 => ResourceManager.GetString("PID_0162", resourceCulture);

	internal static string PID_0163 => ResourceManager.GetString("PID_0163", resourceCulture);

	internal static string PID_0164 => ResourceManager.GetString("PID_0164", resourceCulture);

	internal static string PID_0164_1 => ResourceManager.GetString("PID_0164_1", resourceCulture);

	internal static string PID_0164_1_Short => ResourceManager.GetString("PID_0164_1_Short", resourceCulture);

	internal static string PID_0164_2 => ResourceManager.GetString("PID_0164_2", resourceCulture);

	internal static string PID_0164_2_Short => ResourceManager.GetString("PID_0164_2_Short", resourceCulture);

	internal static string PID_0164_3 => ResourceManager.GetString("PID_0164_3", resourceCulture);

	internal static string PID_0164_3_Short => ResourceManager.GetString("PID_0164_3_Short", resourceCulture);

	internal static string PID_0164_4 => ResourceManager.GetString("PID_0164_4", resourceCulture);

	internal static string PID_0164_4_Short => ResourceManager.GetString("PID_0164_4_Short", resourceCulture);

	internal static string PID_0164_5 => ResourceManager.GetString("PID_0164_5", resourceCulture);

	internal static string PID_0164_5_Short => ResourceManager.GetString("PID_0164_5_Short", resourceCulture);

	internal static string PID_0166 => ResourceManager.GetString("PID_0166", resourceCulture);

	internal static string PID_0166_A => ResourceManager.GetString("PID_0166_A", resourceCulture);

	internal static string PID_0166_A_Short => ResourceManager.GetString("PID_0166_A_Short", resourceCulture);

	internal static string PID_0166_B => ResourceManager.GetString("PID_0166_B", resourceCulture);

	internal static string PID_0166_B_Short => ResourceManager.GetString("PID_0166_B_Short", resourceCulture);

	internal static string PID_0167 => ResourceManager.GetString("PID_0167", resourceCulture);

	internal static string PID_0169_ActualEGR => ResourceManager.GetString("PID_0169_ActualEGR", resourceCulture);

	internal static string PID_016A_1 => ResourceManager.GetString("PID_016A_1", resourceCulture);

	internal static string PID_016A_2 => ResourceManager.GetString("PID_016A_2", resourceCulture);

	internal static string PID_016A_3 => ResourceManager.GetString("PID_016A_3", resourceCulture);

	internal static string PID_016A_4 => ResourceManager.GetString("PID_016A_4", resourceCulture);

	internal static string PID_016B_1 => ResourceManager.GetString("PID_016B_1", resourceCulture);

	internal static string PID_016B_2 => ResourceManager.GetString("PID_016B_2", resourceCulture);

	internal static string PID_016B_3 => ResourceManager.GetString("PID_016B_3", resourceCulture);

	internal static string PID_016B_4 => ResourceManager.GetString("PID_016B_4", resourceCulture);

	internal static string PID_016C_1 => ResourceManager.GetString("PID_016C_1", resourceCulture);

	internal static string PID_016C_2 => ResourceManager.GetString("PID_016C_2", resourceCulture);

	internal static string PID_016C_3 => ResourceManager.GetString("PID_016C_3", resourceCulture);

	internal static string PID_016C_4 => ResourceManager.GetString("PID_016C_4", resourceCulture);

	internal static string PID_016D_1 => ResourceManager.GetString("PID_016D_1", resourceCulture);

	internal static string PID_016D_2 => ResourceManager.GetString("PID_016D_2", resourceCulture);

	internal static string PID_016D_3 => ResourceManager.GetString("PID_016D_3", resourceCulture);

	internal static string PID_016E_1 => ResourceManager.GetString("PID_016E_1", resourceCulture);

	internal static string PID_016E_2 => ResourceManager.GetString("PID_016E_2", resourceCulture);

	internal static string PID_016F_1 => ResourceManager.GetString("PID_016F_1", resourceCulture);

	internal static string PID_016F_2 => ResourceManager.GetString("PID_016F_2", resourceCulture);

	internal static string PID_0170_1 => ResourceManager.GetString("PID_0170_1", resourceCulture);

	internal static string PID_0170_2 => ResourceManager.GetString("PID_0170_2", resourceCulture);

	internal static string PID_0170_3 => ResourceManager.GetString("PID_0170_3", resourceCulture);

	internal static string PID_0170_4 => ResourceManager.GetString("PID_0170_4", resourceCulture);

	internal static string PID_0171_1 => ResourceManager.GetString("PID_0171_1", resourceCulture);

	internal static string PID_0171_2 => ResourceManager.GetString("PID_0171_2", resourceCulture);

	internal static string PID_0171_3 => ResourceManager.GetString("PID_0171_3", resourceCulture);

	internal static string PID_0171_4 => ResourceManager.GetString("PID_0171_4", resourceCulture);

	internal static string PID_0172_1 => ResourceManager.GetString("PID_0172_1", resourceCulture);

	internal static string PID_0172_2 => ResourceManager.GetString("PID_0172_2", resourceCulture);

	internal static string PID_0172_3 => ResourceManager.GetString("PID_0172_3", resourceCulture);

	internal static string PID_0172_4 => ResourceManager.GetString("PID_0172_4", resourceCulture);

	internal static string PID_0173_1 => ResourceManager.GetString("PID_0173_1", resourceCulture);

	internal static string PID_0173_2 => ResourceManager.GetString("PID_0173_2", resourceCulture);

	internal static string PID_0174_1 => ResourceManager.GetString("PID_0174_1", resourceCulture);

	internal static string PID_0174_2 => ResourceManager.GetString("PID_0174_2", resourceCulture);

	internal static string PID_0175_1 => ResourceManager.GetString("PID_0175_1", resourceCulture);

	internal static string PID_0175_2 => ResourceManager.GetString("PID_0175_2", resourceCulture);

	internal static string PID_0175_3 => ResourceManager.GetString("PID_0175_3", resourceCulture);

	internal static string PID_0175_4 => ResourceManager.GetString("PID_0175_4", resourceCulture);

	internal static string PID_0176_1 => ResourceManager.GetString("PID_0176_1", resourceCulture);

	internal static string PID_0176_2 => ResourceManager.GetString("PID_0176_2", resourceCulture);

	internal static string PID_0176_3 => ResourceManager.GetString("PID_0176_3", resourceCulture);

	internal static string PID_0176_4 => ResourceManager.GetString("PID_0176_4", resourceCulture);

	internal static string PID_0177_1 => ResourceManager.GetString("PID_0177_1", resourceCulture);

	internal static string PID_0177_2 => ResourceManager.GetString("PID_0177_2", resourceCulture);

	internal static string PID_0177_3 => ResourceManager.GetString("PID_0177_3", resourceCulture);

	internal static string PID_0177_4 => ResourceManager.GetString("PID_0177_4", resourceCulture);

	internal static string PID_0178_1 => ResourceManager.GetString("PID_0178_1", resourceCulture);

	internal static string PID_0178_2 => ResourceManager.GetString("PID_0178_2", resourceCulture);

	internal static string PID_0178_3 => ResourceManager.GetString("PID_0178_3", resourceCulture);

	internal static string PID_0178_4 => ResourceManager.GetString("PID_0178_4", resourceCulture);

	internal static string PID_0179_1 => ResourceManager.GetString("PID_0179_1", resourceCulture);

	internal static string PID_0179_2 => ResourceManager.GetString("PID_0179_2", resourceCulture);

	internal static string PID_0179_3 => ResourceManager.GetString("PID_0179_3", resourceCulture);

	internal static string PID_0179_4 => ResourceManager.GetString("PID_0179_4", resourceCulture);

	internal static string PID_017A_1 => ResourceManager.GetString("PID_017A_1", resourceCulture);

	internal static string PID_017A_2 => ResourceManager.GetString("PID_017A_2", resourceCulture);

	internal static string PID_017A_3 => ResourceManager.GetString("PID_017A_3", resourceCulture);

	internal static string PID_017B_1 => ResourceManager.GetString("PID_017B_1", resourceCulture);

	internal static string PID_017B_2 => ResourceManager.GetString("PID_017B_2", resourceCulture);

	internal static string PID_017B_3 => ResourceManager.GetString("PID_017B_3", resourceCulture);

	internal static string PID_017C_1 => ResourceManager.GetString("PID_017C_1", resourceCulture);

	internal static string PID_017C_2 => ResourceManager.GetString("PID_017C_2", resourceCulture);

	internal static string PID_017C_3 => ResourceManager.GetString("PID_017C_3", resourceCulture);

	internal static string PID_017C_4 => ResourceManager.GetString("PID_017C_4", resourceCulture);

	internal static string PID_017F_1 => ResourceManager.GetString("PID_017F_1", resourceCulture);

	internal static string PID_017F_2 => ResourceManager.GetString("PID_017F_2", resourceCulture);

	internal static string PID_017F_3 => ResourceManager.GetString("PID_017F_3", resourceCulture);

	internal static string PID_0181_1 => ResourceManager.GetString("PID_0181_1", resourceCulture);

	internal static string PID_0181_10 => ResourceManager.GetString("PID_0181_10", resourceCulture);

	internal static string PID_0181_2 => ResourceManager.GetString("PID_0181_2", resourceCulture);

	internal static string PID_0181_3 => ResourceManager.GetString("PID_0181_3", resourceCulture);

	internal static string PID_0181_4 => ResourceManager.GetString("PID_0181_4", resourceCulture);

	internal static string PID_0181_5 => ResourceManager.GetString("PID_0181_5", resourceCulture);

	internal static string PID_0181_6 => ResourceManager.GetString("PID_0181_6", resourceCulture);

	internal static string PID_0181_7 => ResourceManager.GetString("PID_0181_7", resourceCulture);

	internal static string PID_0181_8 => ResourceManager.GetString("PID_0181_8", resourceCulture);

	internal static string PID_0181_9 => ResourceManager.GetString("PID_0181_9", resourceCulture);

	internal static string PID_0182_1 => ResourceManager.GetString("PID_0182_1", resourceCulture);

	internal static string PID_0182_10 => ResourceManager.GetString("PID_0182_10", resourceCulture);

	internal static string PID_0182_2 => ResourceManager.GetString("PID_0182_2", resourceCulture);

	internal static string PID_0182_3 => ResourceManager.GetString("PID_0182_3", resourceCulture);

	internal static string PID_0182_4 => ResourceManager.GetString("PID_0182_4", resourceCulture);

	internal static string PID_0182_5 => ResourceManager.GetString("PID_0182_5", resourceCulture);

	internal static string PID_0182_6 => ResourceManager.GetString("PID_0182_6", resourceCulture);

	internal static string PID_0182_7 => ResourceManager.GetString("PID_0182_7", resourceCulture);

	internal static string PID_0182_8 => ResourceManager.GetString("PID_0182_8", resourceCulture);

	internal static string PID_0182_9 => ResourceManager.GetString("PID_0182_9", resourceCulture);

	internal static string PID_0183_1 => ResourceManager.GetString("PID_0183_1", resourceCulture);

	internal static string PID_0183_2 => ResourceManager.GetString("PID_0183_2", resourceCulture);

	internal static string PID_0183_3 => ResourceManager.GetString("PID_0183_3", resourceCulture);

	internal static string PID_0183_4 => ResourceManager.GetString("PID_0183_4", resourceCulture);

	internal static string PID_0184 => ResourceManager.GetString("PID_0184", resourceCulture);

	internal static string PID_0185_1 => ResourceManager.GetString("PID_0185_1", resourceCulture);

	internal static string PID_0185_2 => ResourceManager.GetString("PID_0185_2", resourceCulture);

	internal static string PID_0185_3 => ResourceManager.GetString("PID_0185_3", resourceCulture);

	internal static string PID_0185_4 => ResourceManager.GetString("PID_0185_4", resourceCulture);

	internal static string PID_0186_1 => ResourceManager.GetString("PID_0186_1", resourceCulture);

	internal static string PID_0186_2 => ResourceManager.GetString("PID_0186_2", resourceCulture);

	internal static string PID_0187_1 => ResourceManager.GetString("PID_0187_1", resourceCulture);

	internal static string PID_0187_2 => ResourceManager.GetString("PID_0187_2", resourceCulture);

	internal static string PID_0188_1 => ResourceManager.GetString("PID_0188_1", resourceCulture);

	internal static string PID_0188_2 => ResourceManager.GetString("PID_0188_2", resourceCulture);

	internal static string PID_0188_3 => ResourceManager.GetString("PID_0188_3", resourceCulture);

	internal static string PID_0188_4 => ResourceManager.GetString("PID_0188_4", resourceCulture);

	internal static string PID_0188_5 => ResourceManager.GetString("PID_0188_5", resourceCulture);

	internal static string PID_0188_6 => ResourceManager.GetString("PID_0188_6", resourceCulture);

	internal static string PID_0188_A0 => ResourceManager.GetString("PID_0188_A0", resourceCulture);

	internal static string PID_0188_A1 => ResourceManager.GetString("PID_0188_A1", resourceCulture);

	internal static string PID_0188_A2 => ResourceManager.GetString("PID_0188_A2", resourceCulture);

	internal static string PID_0188_A3 => ResourceManager.GetString("PID_0188_A3", resourceCulture);

	internal static string PID_0188_A7 => ResourceManager.GetString("PID_0188_A7", resourceCulture);

	internal static string PID_0189_1 => ResourceManager.GetString("PID_0189_1", resourceCulture);

	internal static string PID_0189_10 => ResourceManager.GetString("PID_0189_10", resourceCulture);

	internal static string PID_0189_2 => ResourceManager.GetString("PID_0189_2", resourceCulture);

	internal static string PID_0189_3 => ResourceManager.GetString("PID_0189_3", resourceCulture);

	internal static string PID_0189_4 => ResourceManager.GetString("PID_0189_4", resourceCulture);

	internal static string PID_0189_5 => ResourceManager.GetString("PID_0189_5", resourceCulture);

	internal static string PID_0189_6 => ResourceManager.GetString("PID_0189_6", resourceCulture);

	internal static string PID_0189_7 => ResourceManager.GetString("PID_0189_7", resourceCulture);

	internal static string PID_0189_8 => ResourceManager.GetString("PID_0189_8", resourceCulture);

	internal static string PID_0189_9 => ResourceManager.GetString("PID_0189_9", resourceCulture);

	internal static string PID_018A_1 => ResourceManager.GetString("PID_018A_1", resourceCulture);

	internal static string PID_018A_10 => ResourceManager.GetString("PID_018A_10", resourceCulture);

	internal static string PID_018A_2 => ResourceManager.GetString("PID_018A_2", resourceCulture);

	internal static string PID_018A_3 => ResourceManager.GetString("PID_018A_3", resourceCulture);

	internal static string PID_018A_4 => ResourceManager.GetString("PID_018A_4", resourceCulture);

	internal static string PID_018A_5 => ResourceManager.GetString("PID_018A_5", resourceCulture);

	internal static string PID_018A_6 => ResourceManager.GetString("PID_018A_6", resourceCulture);

	internal static string PID_018A_7 => ResourceManager.GetString("PID_018A_7", resourceCulture);

	internal static string PID_018A_8 => ResourceManager.GetString("PID_018A_8", resourceCulture);

	internal static string PID_018A_9 => ResourceManager.GetString("PID_018A_9", resourceCulture);

	internal static string PID_018B_1 => ResourceManager.GetString("PID_018B_1", resourceCulture);

	internal static string PID_018B_1_Short => ResourceManager.GetString("PID_018B_1_Short", resourceCulture);

	internal static string PID_018B_2 => ResourceManager.GetString("PID_018B_2", resourceCulture);

	internal static string PID_018B_3 => ResourceManager.GetString("PID_018B_3", resourceCulture);

	internal static string PID_018B_4 => ResourceManager.GetString("PID_018B_4", resourceCulture);

	internal static string PID_018B_5 => ResourceManager.GetString("PID_018B_5", resourceCulture);

	internal static string PID_018B_6 => ResourceManager.GetString("PID_018B_6", resourceCulture);

	internal static string PID_018B_7 => ResourceManager.GetString("PID_018B_7", resourceCulture);

	internal static string PID_018C_1 => ResourceManager.GetString("PID_018C_1", resourceCulture);

	internal static string PID_018C_2 => ResourceManager.GetString("PID_018C_2", resourceCulture);

	internal static string PID_018C_3 => ResourceManager.GetString("PID_018C_3", resourceCulture);

	internal static string PID_018C_4 => ResourceManager.GetString("PID_018C_4", resourceCulture);

	internal static string PID_018C_5 => ResourceManager.GetString("PID_018C_5", resourceCulture);

	internal static string PID_018C_6 => ResourceManager.GetString("PID_018C_6", resourceCulture);

	internal static string PID_018C_7 => ResourceManager.GetString("PID_018C_7", resourceCulture);

	internal static string PID_018C_8 => ResourceManager.GetString("PID_018C_8", resourceCulture);

	internal static string PID_018D => ResourceManager.GetString("PID_018D", resourceCulture);

	internal static string PID_018E => ResourceManager.GetString("PID_018E", resourceCulture);

	internal static string PID_018F_1 => ResourceManager.GetString("PID_018F_1", resourceCulture);

	internal static string PID_018F_2 => ResourceManager.GetString("PID_018F_2", resourceCulture);

	internal static string PID_018F_3 => ResourceManager.GetString("PID_018F_3", resourceCulture);

	internal static string PID_018F_4 => ResourceManager.GetString("PID_018F_4", resourceCulture);

	internal static string PID_018F_5 => ResourceManager.GetString("PID_018F_5", resourceCulture);

	internal static string PID_018F_6 => ResourceManager.GetString("PID_018F_6", resourceCulture);

	internal static string PID_0190_1 => ResourceManager.GetString("PID_0190_1", resourceCulture);

	internal static string PID_0190_2 => ResourceManager.GetString("PID_0190_2", resourceCulture);

	internal static string PID_0190_3 => ResourceManager.GetString("PID_0190_3", resourceCulture);

	internal static string PID_0191_1 => ResourceManager.GetString("PID_0191_1", resourceCulture);

	internal static string PID_0191_2 => ResourceManager.GetString("PID_0191_2", resourceCulture);

	internal static string PID_0191_3 => ResourceManager.GetString("PID_0191_3", resourceCulture);

	internal static string PID_0192_1 => ResourceManager.GetString("PID_0192_1", resourceCulture);

	internal static string PID_0192_2 => ResourceManager.GetString("PID_0192_2", resourceCulture);

	internal static string PID_0192_3 => ResourceManager.GetString("PID_0192_3", resourceCulture);

	internal static string PID_0192_4 => ResourceManager.GetString("PID_0192_4", resourceCulture);

	internal static string PID_0192_5 => ResourceManager.GetString("PID_0192_5", resourceCulture);

	internal static string PID_0192_6 => ResourceManager.GetString("PID_0192_6", resourceCulture);

	internal static string PID_0192_7 => ResourceManager.GetString("PID_0192_7", resourceCulture);

	internal static string PID_0192_8 => ResourceManager.GetString("PID_0192_8", resourceCulture);

	internal static string PID_0193_1 => ResourceManager.GetString("PID_0193_1", resourceCulture);

	internal static string PID_0194_1 => ResourceManager.GetString("PID_0194_1", resourceCulture);

	internal static string PID_0194_2 => ResourceManager.GetString("PID_0194_2", resourceCulture);

	internal static string PID_0194_3 => ResourceManager.GetString("PID_0194_3", resourceCulture);

	internal static string PID_0194_4 => ResourceManager.GetString("PID_0194_4", resourceCulture);

	internal static string PID_0194_5 => ResourceManager.GetString("PID_0194_5", resourceCulture);

	internal static string PID_0194_6 => ResourceManager.GetString("PID_0194_6", resourceCulture);

	internal static string PID_0194_7 => ResourceManager.GetString("PID_0194_7", resourceCulture);

	internal static string PID_0194_8 => ResourceManager.GetString("PID_0194_8", resourceCulture);

	internal static string PID_0194_9 => ResourceManager.GetString("PID_0194_9", resourceCulture);

	internal static string PID_0198_1 => ResourceManager.GetString("PID_0198_1", resourceCulture);

	internal static string PID_0198_2 => ResourceManager.GetString("PID_0198_2", resourceCulture);

	internal static string PID_0198_3 => ResourceManager.GetString("PID_0198_3", resourceCulture);

	internal static string PID_0198_4 => ResourceManager.GetString("PID_0198_4", resourceCulture);

	internal static string PID_0199_1 => ResourceManager.GetString("PID_0199_1", resourceCulture);

	internal static string PID_0199_2 => ResourceManager.GetString("PID_0199_2", resourceCulture);

	internal static string PID_0199_3 => ResourceManager.GetString("PID_0199_3", resourceCulture);

	internal static string PID_0199_4 => ResourceManager.GetString("PID_0199_4", resourceCulture);

	internal static string PID_019A_1 => ResourceManager.GetString("PID_019A_1", resourceCulture);

	internal static string PID_019A_2 => ResourceManager.GetString("PID_019A_2", resourceCulture);

	internal static string PID_019A_3 => ResourceManager.GetString("PID_019A_3", resourceCulture);

	internal static string PID_019B_1 => ResourceManager.GetString("PID_019B_1", resourceCulture);

	internal static string PID_019B_2 => ResourceManager.GetString("PID_019B_2", resourceCulture);

	internal static string PID_019B_3 => ResourceManager.GetString("PID_019B_3", resourceCulture);

	internal static string PID_019B_4 => ResourceManager.GetString("PID_019B_4", resourceCulture);

	internal static string PID_019C_1 => ResourceManager.GetString("PID_019C_1", resourceCulture);

	internal static string PID_019C_2 => ResourceManager.GetString("PID_019C_2", resourceCulture);

	internal static string PID_019C_3 => ResourceManager.GetString("PID_019C_3", resourceCulture);

	internal static string PID_019C_4 => ResourceManager.GetString("PID_019C_4", resourceCulture);

	internal static string PID_019C_5 => ResourceManager.GetString("PID_019C_5", resourceCulture);

	internal static string PID_019C_6 => ResourceManager.GetString("PID_019C_6", resourceCulture);

	internal static string PID_019C_7 => ResourceManager.GetString("PID_019C_7", resourceCulture);

	internal static string PID_019C_8 => ResourceManager.GetString("PID_019C_8", resourceCulture);

	internal static string PID_019D_1 => ResourceManager.GetString("PID_019D_1", resourceCulture);

	internal static string PID_019D_2 => ResourceManager.GetString("PID_019D_2", resourceCulture);

	internal static string PID_019E => ResourceManager.GetString("PID_019E", resourceCulture);

	internal static string PID_019F_1 => ResourceManager.GetString("PID_019F_1", resourceCulture);

	internal static string PID_019F_2 => ResourceManager.GetString("PID_019F_2", resourceCulture);

	internal static string PID_019F_3 => ResourceManager.GetString("PID_019F_3", resourceCulture);

	internal static string PID_019F_4 => ResourceManager.GetString("PID_019F_4", resourceCulture);

	internal static string PID_019F_5 => ResourceManager.GetString("PID_019F_5", resourceCulture);

	internal static string PID_019F_6 => ResourceManager.GetString("PID_019F_6", resourceCulture);

	internal static string PID_019F_7 => ResourceManager.GetString("PID_019F_7", resourceCulture);

	internal static string PID_019F_8 => ResourceManager.GetString("PID_019F_8", resourceCulture);

	internal static string PID_01A1_1 => ResourceManager.GetString("PID_01A1_1", resourceCulture);

	internal static string PID_01A1_2 => ResourceManager.GetString("PID_01A1_2", resourceCulture);

	internal static string PID_01A1_3 => ResourceManager.GetString("PID_01A1_3", resourceCulture);

	internal static string PID_01A1_4 => ResourceManager.GetString("PID_01A1_4", resourceCulture);

	internal static string PID_01A2 => ResourceManager.GetString("PID_01A2", resourceCulture);

	internal static string PID_01A3_1 => ResourceManager.GetString("PID_01A3_1", resourceCulture);

	internal static string PID_01A3_2 => ResourceManager.GetString("PID_01A3_2", resourceCulture);

	internal static string PID_01A3_3 => ResourceManager.GetString("PID_01A3_3", resourceCulture);

	internal static string PID_01A3_4 => ResourceManager.GetString("PID_01A3_4", resourceCulture);

	internal static string PID_01A4_1 => ResourceManager.GetString("PID_01A4_1", resourceCulture);

	internal static string PID_01A4_2 => ResourceManager.GetString("PID_01A4_2", resourceCulture);

	internal static string PID_01A5_1 => ResourceManager.GetString("PID_01A5_1", resourceCulture);

	internal static string PID_01A5_2 => ResourceManager.GetString("PID_01A5_2", resourceCulture);

	internal static string PID_01A6 => ResourceManager.GetString("PID_01A6", resourceCulture);

	internal static string PID_01A7_1 => ResourceManager.GetString("PID_01A7_1", resourceCulture);

	internal static string PID_01A7_2 => ResourceManager.GetString("PID_01A7_2", resourceCulture);

	internal static string PID_01A7_3 => ResourceManager.GetString("PID_01A7_3", resourceCulture);

	internal static string PID_01A7_4 => ResourceManager.GetString("PID_01A7_4", resourceCulture);

	internal static string PID_01A8_1 => ResourceManager.GetString("PID_01A8_1", resourceCulture);

	internal static string PID_01A8_2 => ResourceManager.GetString("PID_01A8_2", resourceCulture);

	internal static string PID_01A8_3 => ResourceManager.GetString("PID_01A8_3", resourceCulture);

	internal static string PID_01A8_4 => ResourceManager.GetString("PID_01A8_4", resourceCulture);

	internal static string PID_01A9_1 => ResourceManager.GetString("PID_01A9_1", resourceCulture);

	internal static string PID_01AA => ResourceManager.GetString("PID_01AA", resourceCulture);

	internal static string PID_01AB_1 => ResourceManager.GetString("PID_01AB_1", resourceCulture);

	internal static string PID_01AB_2 => ResourceManager.GetString("PID_01AB_2", resourceCulture);

	internal static string PID_01AB_3 => ResourceManager.GetString("PID_01AB_3", resourceCulture);

	internal static string PID_01AB_4 => ResourceManager.GetString("PID_01AB_4", resourceCulture);

	internal static string PID_01AB_5 => ResourceManager.GetString("PID_01AB_5", resourceCulture);

	internal static string PID_01AC_1 => ResourceManager.GetString("PID_01AC_1", resourceCulture);

	internal static string PID_01AC_2 => ResourceManager.GetString("PID_01AC_2", resourceCulture);

	internal static string PID_01AD_1 => ResourceManager.GetString("PID_01AD_1", resourceCulture);

	internal static string PID_01AD_2 => ResourceManager.GetString("PID_01AD_2", resourceCulture);

	internal static string PID_01AE_1 => ResourceManager.GetString("PID_01AE_1", resourceCulture);

	internal static string PID_01AE_2 => ResourceManager.GetString("PID_01AE_2", resourceCulture);

	internal static string PID_01AF => ResourceManager.GetString("PID_01AF", resourceCulture);

	internal static string PID_01B0_1 => ResourceManager.GetString("PID_01B0_1", resourceCulture);

	internal static string PID_01B0_2 => ResourceManager.GetString("PID_01B0_2", resourceCulture);

	internal static string PID_01B1_1 => ResourceManager.GetString("PID_01B1_1", resourceCulture);

	internal static string PID_01B1_10 => ResourceManager.GetString("PID_01B1_10", resourceCulture);

	internal static string PID_01B1_2 => ResourceManager.GetString("PID_01B1_2", resourceCulture);

	internal static string PID_01B1_3 => ResourceManager.GetString("PID_01B1_3", resourceCulture);

	internal static string PID_01B1_4 => ResourceManager.GetString("PID_01B1_4", resourceCulture);

	internal static string PID_01B1_5 => ResourceManager.GetString("PID_01B1_5", resourceCulture);

	internal static string PID_01B1_6 => ResourceManager.GetString("PID_01B1_6", resourceCulture);

	internal static string PID_01B1_7 => ResourceManager.GetString("PID_01B1_7", resourceCulture);

	internal static string PID_01B1_8 => ResourceManager.GetString("PID_01B1_8", resourceCulture);

	internal static string PID_01B1_9 => ResourceManager.GetString("PID_01B1_9", resourceCulture);

	internal static string PID_01B2 => ResourceManager.GetString("PID_01B2", resourceCulture);

	internal static string PID_01B3_0 => ResourceManager.GetString("PID_01B3_0", resourceCulture);

	internal static string PID_01B3_1 => ResourceManager.GetString("PID_01B3_1", resourceCulture);

	internal static string PID_01B3_2 => ResourceManager.GetString("PID_01B3_2", resourceCulture);

	internal static string PID_01B3_3 => ResourceManager.GetString("PID_01B3_3", resourceCulture);

	internal static string PID_01B3_4 => ResourceManager.GetString("PID_01B3_4", resourceCulture);

	internal static string PID_01B3_5 => ResourceManager.GetString("PID_01B3_5", resourceCulture);

	internal static string PID_01B3_6 => ResourceManager.GetString("PID_01B3_6", resourceCulture);

	internal static string PID_01B3_7 => ResourceManager.GetString("PID_01B3_7", resourceCulture);

	internal static string PID_01B3_8 => ResourceManager.GetString("PID_01B3_8", resourceCulture);

	internal static string PID_01B4_0 => ResourceManager.GetString("PID_01B4_0", resourceCulture);

	internal static string PID_01B4_1 => ResourceManager.GetString("PID_01B4_1", resourceCulture);

	internal static string PID_01B4_2 => ResourceManager.GetString("PID_01B4_2", resourceCulture);

	internal static string PID_01B4_3 => ResourceManager.GetString("PID_01B4_3", resourceCulture);

	internal static string PID_01B4_4 => ResourceManager.GetString("PID_01B4_4", resourceCulture);

	internal static string PID_01B4_5 => ResourceManager.GetString("PID_01B4_5", resourceCulture);

	internal static string PID_01B4_6 => ResourceManager.GetString("PID_01B4_6", resourceCulture);

	internal static string PID_01B4_7 => ResourceManager.GetString("PID_01B4_7", resourceCulture);

	internal static string PID_01B4_8 => ResourceManager.GetString("PID_01B4_8", resourceCulture);

	internal static string PID_01B5_0 => ResourceManager.GetString("PID_01B5_0", resourceCulture);

	internal static string PID_01B5_1 => ResourceManager.GetString("PID_01B5_1", resourceCulture);

	internal static string PID_01B5_2 => ResourceManager.GetString("PID_01B5_2", resourceCulture);

	internal static string PID_01B5_3 => ResourceManager.GetString("PID_01B5_3", resourceCulture);

	internal static string PID_01B5_4 => ResourceManager.GetString("PID_01B5_4", resourceCulture);

	internal static string PID_01B5_5 => ResourceManager.GetString("PID_01B5_5", resourceCulture);

	internal static string PID_01B5_6 => ResourceManager.GetString("PID_01B5_6", resourceCulture);

	internal static string PID_01B5_7 => ResourceManager.GetString("PID_01B5_7", resourceCulture);

	internal static string PID_01B5_8 => ResourceManager.GetString("PID_01B5_8", resourceCulture);

	internal static string PID_01B6_0 => ResourceManager.GetString("PID_01B6_0", resourceCulture);

	internal static string PID_01B6_1 => ResourceManager.GetString("PID_01B6_1", resourceCulture);

	internal static string PID_01B6_2 => ResourceManager.GetString("PID_01B6_2", resourceCulture);

	internal static string PID_01B6_3 => ResourceManager.GetString("PID_01B6_3", resourceCulture);

	internal static string PID_01B6_4 => ResourceManager.GetString("PID_01B6_4", resourceCulture);

	internal static string PID_01B6_5 => ResourceManager.GetString("PID_01B6_5", resourceCulture);

	internal static string PID_01B6_6 => ResourceManager.GetString("PID_01B6_6", resourceCulture);

	internal static string PID_01B6_7 => ResourceManager.GetString("PID_01B6_7", resourceCulture);

	internal static string PID_01B6_8 => ResourceManager.GetString("PID_01B6_8", resourceCulture);

	internal static string PID_01B7_1 => ResourceManager.GetString("PID_01B7_1", resourceCulture);

	internal static string PID_01B7_2 => ResourceManager.GetString("PID_01B7_2", resourceCulture);

	internal static string PID_01B7_3 => ResourceManager.GetString("PID_01B7_3", resourceCulture);

	internal static string PID_01B7_4 => ResourceManager.GetString("PID_01B7_4", resourceCulture);

	internal static string PID_01B7_5 => ResourceManager.GetString("PID_01B7_5", resourceCulture);

	internal static string PID_01B7_6 => ResourceManager.GetString("PID_01B7_6", resourceCulture);

	internal static string PID_01B8 => ResourceManager.GetString("PID_01B8", resourceCulture);

	internal static string PID_01B9_1 => ResourceManager.GetString("PID_01B9_1", resourceCulture);

	internal static string PID_01B9_2 => ResourceManager.GetString("PID_01B9_2", resourceCulture);

	internal static string PID_01BA_1 => ResourceManager.GetString("PID_01BA_1", resourceCulture);

	internal static string PID_01BA_2 => ResourceManager.GetString("PID_01BA_2", resourceCulture);

	internal static string PID_01BA_3 => ResourceManager.GetString("PID_01BA_3", resourceCulture);

	internal static string PID_01BB_0 => ResourceManager.GetString("PID_01BB_0", resourceCulture);

	internal static string PID_01BB_1 => ResourceManager.GetString("PID_01BB_1", resourceCulture);

	internal static string PID_01BB_2 => ResourceManager.GetString("PID_01BB_2", resourceCulture);

	internal static string PID_01BB_3 => ResourceManager.GetString("PID_01BB_3", resourceCulture);

	internal static string PID_01BB_4 => ResourceManager.GetString("PID_01BB_4", resourceCulture);

	internal static string PID_01BB_5 => ResourceManager.GetString("PID_01BB_5", resourceCulture);

	internal static string PID_01BB_6 => ResourceManager.GetString("PID_01BB_6", resourceCulture);

	internal static string PID_01BB_7 => ResourceManager.GetString("PID_01BB_7", resourceCulture);

	internal static string PID_01BB_8 => ResourceManager.GetString("PID_01BB_8", resourceCulture);

	internal static string PID_01BC_0 => ResourceManager.GetString("PID_01BC_0", resourceCulture);

	internal static string PID_01BC_1 => ResourceManager.GetString("PID_01BC_1", resourceCulture);

	internal static string PID_01BC_2 => ResourceManager.GetString("PID_01BC_2", resourceCulture);

	internal static string PID_01BC_3 => ResourceManager.GetString("PID_01BC_3", resourceCulture);

	internal static string PID_01BC_4 => ResourceManager.GetString("PID_01BC_4", resourceCulture);

	internal static string PID_01BC_5 => ResourceManager.GetString("PID_01BC_5", resourceCulture);

	internal static string PID_01BC_6 => ResourceManager.GetString("PID_01BC_6", resourceCulture);

	internal static string PID_01BC_7 => ResourceManager.GetString("PID_01BC_7", resourceCulture);

	internal static string PID_01BC_8 => ResourceManager.GetString("PID_01BC_8", resourceCulture);

	internal static string PID_01BD_0 => ResourceManager.GetString("PID_01BD_0", resourceCulture);

	internal static string PID_01BD_1 => ResourceManager.GetString("PID_01BD_1", resourceCulture);

	internal static string PID_01BD_2 => ResourceManager.GetString("PID_01BD_2", resourceCulture);

	internal static string PID_01BD_3 => ResourceManager.GetString("PID_01BD_3", resourceCulture);

	internal static string PID_01BD_4 => ResourceManager.GetString("PID_01BD_4", resourceCulture);

	internal static string PID_01BD_5 => ResourceManager.GetString("PID_01BD_5", resourceCulture);

	internal static string PID_01BD_6 => ResourceManager.GetString("PID_01BD_6", resourceCulture);

	internal static string PID_01BD_7 => ResourceManager.GetString("PID_01BD_7", resourceCulture);

	internal static string PID_01BD_8 => ResourceManager.GetString("PID_01BD_8", resourceCulture);

	internal static string PID_01BE_0 => ResourceManager.GetString("PID_01BE_0", resourceCulture);

	internal static string PID_01BE_1 => ResourceManager.GetString("PID_01BE_1", resourceCulture);

	internal static string PID_01BE_2 => ResourceManager.GetString("PID_01BE_2", resourceCulture);

	internal static string PID_01BE_3 => ResourceManager.GetString("PID_01BE_3", resourceCulture);

	internal static string PID_01BE_4 => ResourceManager.GetString("PID_01BE_4", resourceCulture);

	internal static string PID_01BE_5 => ResourceManager.GetString("PID_01BE_5", resourceCulture);

	internal static string PID_01BE_6 => ResourceManager.GetString("PID_01BE_6", resourceCulture);

	internal static string PID_01BE_7 => ResourceManager.GetString("PID_01BE_7", resourceCulture);

	internal static string PID_01BE_8 => ResourceManager.GetString("PID_01BE_8", resourceCulture);

	internal static string PID_01BF_0 => ResourceManager.GetString("PID_01BF_0", resourceCulture);

	internal static string PID_01BF_1 => ResourceManager.GetString("PID_01BF_1", resourceCulture);

	internal static string PID_01BF_2 => ResourceManager.GetString("PID_01BF_2", resourceCulture);

	internal static string PID_01BF_3 => ResourceManager.GetString("PID_01BF_3", resourceCulture);

	internal static string PID_01BF_4 => ResourceManager.GetString("PID_01BF_4", resourceCulture);

	internal static string PID_01BF_5 => ResourceManager.GetString("PID_01BF_5", resourceCulture);

	internal static string PID_01BF_6 => ResourceManager.GetString("PID_01BF_6", resourceCulture);

	internal static string PID_01BF_7 => ResourceManager.GetString("PID_01BF_7", resourceCulture);

	internal static string PID_01BF_8 => ResourceManager.GetString("PID_01BF_8", resourceCulture);

	internal static string PID_01C1_0 => ResourceManager.GetString("PID_01C1_0", resourceCulture);

	internal static string PID_01C1_1 => ResourceManager.GetString("PID_01C1_1", resourceCulture);

	internal static string PID_01C1_2 => ResourceManager.GetString("PID_01C1_2", resourceCulture);

	internal static string PID_01C1_3 => ResourceManager.GetString("PID_01C1_3", resourceCulture);

	internal static string PID_01C1_4 => ResourceManager.GetString("PID_01C1_4", resourceCulture);

	internal static string PID_01C1_5 => ResourceManager.GetString("PID_01C1_5", resourceCulture);

	internal static string PID_01C1_6 => ResourceManager.GetString("PID_01C1_6", resourceCulture);

	internal static string PID_01C1_7 => ResourceManager.GetString("PID_01C1_7", resourceCulture);

	internal static string PID_01C1_8 => ResourceManager.GetString("PID_01C1_8", resourceCulture);

	internal static string PID_01C2_0 => ResourceManager.GetString("PID_01C2_0", resourceCulture);

	internal static string PID_01C2_1 => ResourceManager.GetString("PID_01C2_1", resourceCulture);

	internal static string PID_01C2_2 => ResourceManager.GetString("PID_01C2_2", resourceCulture);

	internal static string PID_01C2_3 => ResourceManager.GetString("PID_01C2_3", resourceCulture);

	internal static string PID_01C2_4 => ResourceManager.GetString("PID_01C2_4", resourceCulture);

	internal static string PID_01C2_5 => ResourceManager.GetString("PID_01C2_5", resourceCulture);

	internal static string PID_01C2_6 => ResourceManager.GetString("PID_01C2_6", resourceCulture);

	internal static string PID_01C2_7 => ResourceManager.GetString("PID_01C2_7", resourceCulture);

	internal static string PID_01C2_8 => ResourceManager.GetString("PID_01C2_8", resourceCulture);

	internal static string PID_01C3_1 => ResourceManager.GetString("PID_01C3_1", resourceCulture);

	internal static string PID_01C3_2 => ResourceManager.GetString("PID_01C3_2", resourceCulture);

	internal static string PID_01C4_1 => ResourceManager.GetString("PID_01C4_1", resourceCulture);

	internal static string PID_01C4_2 => ResourceManager.GetString("PID_01C4_2", resourceCulture);

	internal static string PID_01C5_1 => ResourceManager.GetString("PID_01C5_1", resourceCulture);

	internal static string PID_01C5_2 => ResourceManager.GetString("PID_01C5_2", resourceCulture);

	internal static string PID_01CB_1 => ResourceManager.GetString("PID_01CB_1", resourceCulture);

	internal static string PID_01CB_2 => ResourceManager.GetString("PID_01CB_2", resourceCulture);

	internal static string PID_0902 => ResourceManager.GetString("PID_0902", resourceCulture);

	internal static string PID_0904 => ResourceManager.GetString("PID_0904", resourceCulture);

	internal static string PID_0906 => ResourceManager.GetString("PID_0906", resourceCulture);

	internal static string PID_0908 => ResourceManager.GetString("PID_0908", resourceCulture);

	internal static string PID_0908_0 => ResourceManager.GetString("PID_0908_0", resourceCulture);

	internal static string PID_0908_0_Short => ResourceManager.GetString("PID_0908_0_Short", resourceCulture);

	internal static string PID_0908_10 => ResourceManager.GetString("PID_0908_10", resourceCulture);

	internal static string PID_0908_10_Short => ResourceManager.GetString("PID_0908_10_Short", resourceCulture);

	internal static string PID_0908_12 => ResourceManager.GetString("PID_0908_12", resourceCulture);

	internal static string PID_0908_12_Short => ResourceManager.GetString("PID_0908_12_Short", resourceCulture);

	internal static string PID_0908_14 => ResourceManager.GetString("PID_0908_14", resourceCulture);

	internal static string PID_0908_14_Short => ResourceManager.GetString("PID_0908_14_Short", resourceCulture);

	internal static string PID_0908_16 => ResourceManager.GetString("PID_0908_16", resourceCulture);

	internal static string PID_0908_16_Short => ResourceManager.GetString("PID_0908_16_Short", resourceCulture);

	internal static string PID_0908_18 => ResourceManager.GetString("PID_0908_18", resourceCulture);

	internal static string PID_0908_18_Short => ResourceManager.GetString("PID_0908_18_Short", resourceCulture);

	internal static string PID_0908_2 => ResourceManager.GetString("PID_0908_2", resourceCulture);

	internal static string PID_0908_2_Short => ResourceManager.GetString("PID_0908_2_Short", resourceCulture);

	internal static string PID_0908_20 => ResourceManager.GetString("PID_0908_20", resourceCulture);

	internal static string PID_0908_20_Short => ResourceManager.GetString("PID_0908_20_Short", resourceCulture);

	internal static string PID_0908_22 => ResourceManager.GetString("PID_0908_22", resourceCulture);

	internal static string PID_0908_22_Short => ResourceManager.GetString("PID_0908_22_Short", resourceCulture);

	internal static string PID_0908_24 => ResourceManager.GetString("PID_0908_24", resourceCulture);

	internal static string PID_0908_24_Short => ResourceManager.GetString("PID_0908_24_Short", resourceCulture);

	internal static string PID_0908_26 => ResourceManager.GetString("PID_0908_26", resourceCulture);

	internal static string PID_0908_26_Short => ResourceManager.GetString("PID_0908_26_Short", resourceCulture);

	internal static string PID_0908_28 => ResourceManager.GetString("PID_0908_28", resourceCulture);

	internal static string PID_0908_28_Short => ResourceManager.GetString("PID_0908_28_Short", resourceCulture);

	internal static string PID_0908_30 => ResourceManager.GetString("PID_0908_30", resourceCulture);

	internal static string PID_0908_30_Short => ResourceManager.GetString("PID_0908_30_Short", resourceCulture);

	internal static string PID_0908_32 => ResourceManager.GetString("PID_0908_32", resourceCulture);

	internal static string PID_0908_32_Short => ResourceManager.GetString("PID_0908_32_Short", resourceCulture);

	internal static string PID_0908_34 => ResourceManager.GetString("PID_0908_34", resourceCulture);

	internal static string PID_0908_34_Short => ResourceManager.GetString("PID_0908_34_Short", resourceCulture);

	internal static string PID_0908_36 => ResourceManager.GetString("PID_0908_36", resourceCulture);

	internal static string PID_0908_36_Short => ResourceManager.GetString("PID_0908_36_Short", resourceCulture);

	internal static string PID_0908_38 => ResourceManager.GetString("PID_0908_38", resourceCulture);

	internal static string PID_0908_38_Short => ResourceManager.GetString("PID_0908_38_Short", resourceCulture);

	internal static string PID_0908_4 => ResourceManager.GetString("PID_0908_4", resourceCulture);

	internal static string PID_0908_4_Short => ResourceManager.GetString("PID_0908_4_Short", resourceCulture);

	internal static string PID_0908_40 => ResourceManager.GetString("PID_0908_40", resourceCulture);

	internal static string PID_0908_40_Short => ResourceManager.GetString("PID_0908_40_Short", resourceCulture);

	internal static string PID_0908_42 => ResourceManager.GetString("PID_0908_42", resourceCulture);

	internal static string PID_0908_42_Short => ResourceManager.GetString("PID_0908_42_Short", resourceCulture);

	internal static string PID_0908_44 => ResourceManager.GetString("PID_0908_44", resourceCulture);

	internal static string PID_0908_44_Short => ResourceManager.GetString("PID_0908_44_Short", resourceCulture);

	internal static string PID_0908_46 => ResourceManager.GetString("PID_0908_46", resourceCulture);

	internal static string PID_0908_46_Short => ResourceManager.GetString("PID_0908_46_Short", resourceCulture);

	internal static string PID_0908_48 => ResourceManager.GetString("PID_0908_48", resourceCulture);

	internal static string PID_0908_48_Short => ResourceManager.GetString("PID_0908_48_Short", resourceCulture);

	internal static string PID_0908_50 => ResourceManager.GetString("PID_0908_50", resourceCulture);

	internal static string PID_0908_50_Short => ResourceManager.GetString("PID_0908_50_Short", resourceCulture);

	internal static string PID_0908_52 => ResourceManager.GetString("PID_0908_52", resourceCulture);

	internal static string PID_0908_52_Short => ResourceManager.GetString("PID_0908_52_Short", resourceCulture);

	internal static string PID_0908_54 => ResourceManager.GetString("PID_0908_54", resourceCulture);

	internal static string PID_0908_54_Short => ResourceManager.GetString("PID_0908_54_Short", resourceCulture);

	internal static string PID_0908_6 => ResourceManager.GetString("PID_0908_6", resourceCulture);

	internal static string PID_0908_6_Short => ResourceManager.GetString("PID_0908_6_Short", resourceCulture);

	internal static string PID_0908_8 => ResourceManager.GetString("PID_0908_8", resourceCulture);

	internal static string PID_0908_8_Short => ResourceManager.GetString("PID_0908_8_Short", resourceCulture);

	internal static string PID_090A => ResourceManager.GetString("PID_090A", resourceCulture);

	internal static string PID_090B => ResourceManager.GetString("PID_090B", resourceCulture);

	internal static string PID_090B_0 => ResourceManager.GetString("PID_090B_0", resourceCulture);

	internal static string PID_090B_0_Short => ResourceManager.GetString("PID_090B_0_Short", resourceCulture);

	internal static string PID_090B_10 => ResourceManager.GetString("PID_090B_10", resourceCulture);

	internal static string PID_090B_10_Short => ResourceManager.GetString("PID_090B_10_Short", resourceCulture);

	internal static string PID_090B_12 => ResourceManager.GetString("PID_090B_12", resourceCulture);

	internal static string PID_090B_12_Short => ResourceManager.GetString("PID_090B_12_Short", resourceCulture);

	internal static string PID_090B_14 => ResourceManager.GetString("PID_090B_14", resourceCulture);

	internal static string PID_090B_14_Short => ResourceManager.GetString("PID_090B_14_Short", resourceCulture);

	internal static string PID_090B_16 => ResourceManager.GetString("PID_090B_16", resourceCulture);

	internal static string PID_090B_16_Short => ResourceManager.GetString("PID_090B_16_Short", resourceCulture);

	internal static string PID_090B_18 => ResourceManager.GetString("PID_090B_18", resourceCulture);

	internal static string PID_090B_18_Short => ResourceManager.GetString("PID_090B_18_Short", resourceCulture);

	internal static string PID_090B_2 => ResourceManager.GetString("PID_090B_2", resourceCulture);

	internal static string PID_090B_2_Short => ResourceManager.GetString("PID_090B_2_Short", resourceCulture);

	internal static string PID_090B_20 => ResourceManager.GetString("PID_090B_20", resourceCulture);

	internal static string PID_090B_20_Short => ResourceManager.GetString("PID_090B_20_Short", resourceCulture);

	internal static string PID_090B_22 => ResourceManager.GetString("PID_090B_22", resourceCulture);

	internal static string PID_090B_22_Short => ResourceManager.GetString("PID_090B_22_Short", resourceCulture);

	internal static string PID_090B_24 => ResourceManager.GetString("PID_090B_24", resourceCulture);

	internal static string PID_090B_24_Short => ResourceManager.GetString("PID_090B_24_Short", resourceCulture);

	internal static string PID_090B_26 => ResourceManager.GetString("PID_090B_26", resourceCulture);

	internal static string PID_090B_26_Short => ResourceManager.GetString("PID_090B_26_Short", resourceCulture);

	internal static string PID_090B_28 => ResourceManager.GetString("PID_090B_28", resourceCulture);

	internal static string PID_090B_28_Short => ResourceManager.GetString("PID_090B_28_Short", resourceCulture);

	internal static string PID_090B_30 => ResourceManager.GetString("PID_090B_30", resourceCulture);

	internal static string PID_090B_30_Short => ResourceManager.GetString("PID_090B_30_Short", resourceCulture);

	internal static string PID_090B_32 => ResourceManager.GetString("PID_090B_32", resourceCulture);

	internal static string PID_090B_32_Short => ResourceManager.GetString("PID_090B_32_Short", resourceCulture);

	internal static string PID_090B_34 => ResourceManager.GetString("PID_090B_34", resourceCulture);

	internal static string PID_090B_34_Short => ResourceManager.GetString("PID_090B_34_Short", resourceCulture);

	internal static string PID_090B_4 => ResourceManager.GetString("PID_090B_4", resourceCulture);

	internal static string PID_090B_4_Short => ResourceManager.GetString("PID_090B_4_Short", resourceCulture);

	internal static string PID_090B_6 => ResourceManager.GetString("PID_090B_6", resourceCulture);

	internal static string PID_090B_6_Short => ResourceManager.GetString("PID_090B_6_Short", resourceCulture);

	internal static string PID_090B_8 => ResourceManager.GetString("PID_090B_8", resourceCulture);

	internal static string PID_090B_8_Short => ResourceManager.GetString("PID_090B_8_Short", resourceCulture);

	internal static string PID_090D => ResourceManager.GetString("PID_090D", resourceCulture);

	internal static string PID_090F => ResourceManager.GetString("PID_090F", resourceCulture);

	internal static string PID_0911 => ResourceManager.GetString("PID_0911", resourceCulture);

	internal static string PID_0912 => ResourceManager.GetString("PID_0912", resourceCulture);

	internal static string PID_0913 => ResourceManager.GetString("PID_0913", resourceCulture);

	internal static string PID_0914 => ResourceManager.GetString("PID_0914", resourceCulture);

	internal static string PID_0916 => ResourceManager.GetString("PID_0916", resourceCulture);

	internal static string PID_0916_0 => ResourceManager.GetString("PID_0916_0", resourceCulture);

	internal static string PID_0916_1 => ResourceManager.GetString("PID_0916_1", resourceCulture);

	internal static string PID_0916_2 => ResourceManager.GetString("PID_0916_2", resourceCulture);

	internal static string PID_0916_3 => ResourceManager.GetString("PID_0916_3", resourceCulture);

	internal static string PID_0916_4 => ResourceManager.GetString("PID_0916_4", resourceCulture);

	internal static string PID_0916_5 => ResourceManager.GetString("PID_0916_5", resourceCulture);

	internal static string PID_0916_6 => ResourceManager.GetString("PID_0916_6", resourceCulture);

	internal static string PID_0916_7 => ResourceManager.GetString("PID_0916_7", resourceCulture);

	internal static string PID_0917 => ResourceManager.GetString("PID_0917", resourceCulture);

	internal static string PID_0917_0 => ResourceManager.GetString("PID_0917_0", resourceCulture);

	internal static string PID_0917_1 => ResourceManager.GetString("PID_0917_1", resourceCulture);

	internal static string PID_0917_2 => ResourceManager.GetString("PID_0917_2", resourceCulture);

	internal static string PID_0917_3 => ResourceManager.GetString("PID_0917_3", resourceCulture);

	internal static string PID_0918 => ResourceManager.GetString("PID_0918", resourceCulture);

	internal static string PID_0918_0 => ResourceManager.GetString("PID_0918_0", resourceCulture);

	internal static string PID_0918_1 => ResourceManager.GetString("PID_0918_1", resourceCulture);

	internal static string PID_0918_2 => ResourceManager.GetString("PID_0918_2", resourceCulture);

	internal static string PID_0918_3 => ResourceManager.GetString("PID_0918_3", resourceCulture);

	internal static string PID_0919 => ResourceManager.GetString("PID_0919", resourceCulture);

	internal static string PID_0919_0 => ResourceManager.GetString("PID_0919_0", resourceCulture);

	internal static string PID_0919_1 => ResourceManager.GetString("PID_0919_1", resourceCulture);

	internal static string PID_0919_2 => ResourceManager.GetString("PID_0919_2", resourceCulture);

	internal static string PID_0919_3 => ResourceManager.GetString("PID_0919_3", resourceCulture);

	internal static string PID_0919_4 => ResourceManager.GetString("PID_0919_4", resourceCulture);

	internal static string PID_0919_5 => ResourceManager.GetString("PID_0919_5", resourceCulture);

	internal static string PID_091A => ResourceManager.GetString("PID_091A", resourceCulture);

	internal static string PID_091A_0 => ResourceManager.GetString("PID_091A_0", resourceCulture);

	internal static string PID_091A_1 => ResourceManager.GetString("PID_091A_1", resourceCulture);

	internal static string PID_091A_2 => ResourceManager.GetString("PID_091A_2", resourceCulture);

	internal static string PID_091A_3 => ResourceManager.GetString("PID_091A_3", resourceCulture);

	internal static string PID_091A_4 => ResourceManager.GetString("PID_091A_4", resourceCulture);

	internal static string PID_091A_5 => ResourceManager.GetString("PID_091A_5", resourceCulture);

	internal static string PID_091B => ResourceManager.GetString("PID_091B", resourceCulture);

	internal static string PID_091B_0 => ResourceManager.GetString("PID_091B_0", resourceCulture);

	internal static string PID_091B_1 => ResourceManager.GetString("PID_091B_1", resourceCulture);

	internal static string PID_091B_2 => ResourceManager.GetString("PID_091B_2", resourceCulture);

	internal static string PID_091B_3 => ResourceManager.GetString("PID_091B_3", resourceCulture);

	internal static string PID_091C => ResourceManager.GetString("PID_091C", resourceCulture);

	internal static string PID_091C_0 => ResourceManager.GetString("PID_091C_0", resourceCulture);

	internal static string PID_091C_1 => ResourceManager.GetString("PID_091C_1", resourceCulture);

	internal static string PID_091C_2 => ResourceManager.GetString("PID_091C_2", resourceCulture);

	internal static string PID_091C_3 => ResourceManager.GetString("PID_091C_3", resourceCulture);

	internal static string PID_091C_4 => ResourceManager.GetString("PID_091C_4", resourceCulture);

	internal static string PID_091C_5 => ResourceManager.GetString("PID_091C_5", resourceCulture);

	internal static string PID_091D => ResourceManager.GetString("PID_091D", resourceCulture);

	internal static string PID_091D_0 => ResourceManager.GetString("PID_091D_0", resourceCulture);

	internal static string PID_091D_1 => ResourceManager.GetString("PID_091D_1", resourceCulture);

	internal static string PID_091D_2 => ResourceManager.GetString("PID_091D_2", resourceCulture);

	internal static string PID_091D_3 => ResourceManager.GetString("PID_091D_3", resourceCulture);

	internal static string PID_091D_4 => ResourceManager.GetString("PID_091D_4", resourceCulture);

	internal static string PID_091D_5 => ResourceManager.GetString("PID_091D_5", resourceCulture);

	internal static string PID_091D_6 => ResourceManager.GetString("PID_091D_6", resourceCulture);

	internal static string PID_091D_7 => ResourceManager.GetString("PID_091D_7", resourceCulture);

	internal static string PID_091E => ResourceManager.GetString("PID_091E", resourceCulture);

	internal static string PID_091E_0 => ResourceManager.GetString("PID_091E_0", resourceCulture);

	internal static string PID_091E_1 => ResourceManager.GetString("PID_091E_1", resourceCulture);

	internal static string PID_091E_2 => ResourceManager.GetString("PID_091E_2", resourceCulture);

	internal static string PID_091E_3 => ResourceManager.GetString("PID_091E_3", resourceCulture);

	internal static string PID_091F => ResourceManager.GetString("PID_091F", resourceCulture);

	internal static string PID_091F_0 => ResourceManager.GetString("PID_091F_0", resourceCulture);

	internal static string PID_091F_1 => ResourceManager.GetString("PID_091F_1", resourceCulture);

	internal static string PID_091F_2 => ResourceManager.GetString("PID_091F_2", resourceCulture);

	internal static string PID_091F_3 => ResourceManager.GetString("PID_091F_3", resourceCulture);

	internal static string PID_091F_4 => ResourceManager.GetString("PID_091F_4", resourceCulture);

	internal static string PID_091F_5 => ResourceManager.GetString("PID_091F_5", resourceCulture);

	internal static string PID_091F_6 => ResourceManager.GetString("PID_091F_6", resourceCulture);

	internal static string PID_091F_7 => ResourceManager.GetString("PID_091F_7", resourceCulture);

	internal static string PID_0921 => ResourceManager.GetString("PID_0921", resourceCulture);

	internal static string PID_0921_0 => ResourceManager.GetString("PID_0921_0", resourceCulture);

	internal static string PID_0921_1 => ResourceManager.GetString("PID_0921_1", resourceCulture);

	internal static string PID_0921_2 => ResourceManager.GetString("PID_0921_2", resourceCulture);

	internal static string PID_0921_3 => ResourceManager.GetString("PID_0921_3", resourceCulture);

	internal static string PID_0921_4 => ResourceManager.GetString("PID_0921_4", resourceCulture);

	internal static string PID_0921_5 => ResourceManager.GetString("PID_0921_5", resourceCulture);

	internal static string PID_0921_6 => ResourceManager.GetString("PID_0921_6", resourceCulture);

	internal static string PID_0921_7 => ResourceManager.GetString("PID_0921_7", resourceCulture);

	internal static string PID_0921_8 => ResourceManager.GetString("PID_0921_8", resourceCulture);

	internal static string PID_0921_9 => ResourceManager.GetString("PID_0921_9", resourceCulture);

	internal static string PID_0922 => ResourceManager.GetString("PID_0922", resourceCulture);

	internal static string PID_0922_0 => ResourceManager.GetString("PID_0922_0", resourceCulture);

	internal static string PID_0922_1 => ResourceManager.GetString("PID_0922_1", resourceCulture);

	internal static string PID_0922_2 => ResourceManager.GetString("PID_0922_2", resourceCulture);

	internal static string PID_0922_3 => ResourceManager.GetString("PID_0922_3", resourceCulture);

	internal static string PID_0922_4 => ResourceManager.GetString("PID_0922_4", resourceCulture);

	internal static string PID_0922_5 => ResourceManager.GetString("PID_0922_5", resourceCulture);

	internal static string PID_0923 => ResourceManager.GetString("PID_0923", resourceCulture);

	internal static string PID_0923_0 => ResourceManager.GetString("PID_0923_0", resourceCulture);

	internal static string PID_0923_1 => ResourceManager.GetString("PID_0923_1", resourceCulture);

	internal static string PID_0923_10 => ResourceManager.GetString("PID_0923_10", resourceCulture);

	internal static string PID_0923_11 => ResourceManager.GetString("PID_0923_11", resourceCulture);

	internal static string PID_0923_2 => ResourceManager.GetString("PID_0923_2", resourceCulture);

	internal static string PID_0923_3 => ResourceManager.GetString("PID_0923_3", resourceCulture);

	internal static string PID_0923_4 => ResourceManager.GetString("PID_0923_4", resourceCulture);

	internal static string PID_0923_5 => ResourceManager.GetString("PID_0923_5", resourceCulture);

	internal static string PID_0923_6 => ResourceManager.GetString("PID_0923_6", resourceCulture);

	internal static string PID_0923_7 => ResourceManager.GetString("PID_0923_7", resourceCulture);

	internal static string PID_0923_8 => ResourceManager.GetString("PID_0923_8", resourceCulture);

	internal static string PID_0923_9 => ResourceManager.GetString("PID_0923_9", resourceCulture);

	internal static string PID_0924 => ResourceManager.GetString("PID_0924", resourceCulture);

	internal static string PID_0924_0 => ResourceManager.GetString("PID_0924_0", resourceCulture);

	internal static string PID_0924_1 => ResourceManager.GetString("PID_0924_1", resourceCulture);

	internal static string PID_0924_2 => ResourceManager.GetString("PID_0924_2", resourceCulture);

	internal static string PID_0924_3 => ResourceManager.GetString("PID_0924_3", resourceCulture);

	internal static string PID_0925 => ResourceManager.GetString("PID_0925", resourceCulture);

	internal static string PID_0925_0 => ResourceManager.GetString("PID_0925_0", resourceCulture);

	internal static string PID_0925_1 => ResourceManager.GetString("PID_0925_1", resourceCulture);

	internal static string PID_0925_2 => ResourceManager.GetString("PID_0925_2", resourceCulture);

	internal static string PID_0925_3 => ResourceManager.GetString("PID_0925_3", resourceCulture);

	internal static string PID_0926 => ResourceManager.GetString("PID_0926", resourceCulture);

	internal static string PID_0926_0 => ResourceManager.GetString("PID_0926_0", resourceCulture);

	internal static string PID_0926_1 => ResourceManager.GetString("PID_0926_1", resourceCulture);

	internal static string PID_0926_2 => ResourceManager.GetString("PID_0926_2", resourceCulture);

	internal static string PID_0926_3 => ResourceManager.GetString("PID_0926_3", resourceCulture);

	internal static string PID_0927 => ResourceManager.GetString("PID_0927", resourceCulture);

	internal static string PID_0927_0 => ResourceManager.GetString("PID_0927_0", resourceCulture);

	internal static string PID_0927_1 => ResourceManager.GetString("PID_0927_1", resourceCulture);

	internal static string PID_0927_2 => ResourceManager.GetString("PID_0927_2", resourceCulture);

	internal static string PID_0927_3 => ResourceManager.GetString("PID_0927_3", resourceCulture);

	internal static string PID_0928 => ResourceManager.GetString("PID_0928", resourceCulture);

	internal static string PID_0928_0 => ResourceManager.GetString("PID_0928_0", resourceCulture);

	internal static string PID_0928_1 => ResourceManager.GetString("PID_0928_1", resourceCulture);

	internal static string PID_0928_2 => ResourceManager.GetString("PID_0928_2", resourceCulture);

	internal static string PID_0928_3 => ResourceManager.GetString("PID_0928_3", resourceCulture);

	internal static string PID_0929 => ResourceManager.GetString("PID_0929", resourceCulture);

	internal static string PID_0929_0 => ResourceManager.GetString("PID_0929_0", resourceCulture);

	internal static string PID_0929_1 => ResourceManager.GetString("PID_0929_1", resourceCulture);

	internal static string PID_0929_2 => ResourceManager.GetString("PID_0929_2", resourceCulture);

	internal static string PID_0929_3 => ResourceManager.GetString("PID_0929_3", resourceCulture);

	internal static string PID_092A => ResourceManager.GetString("PID_092A", resourceCulture);

	internal static string PID_092A_0 => ResourceManager.GetString("PID_092A_0", resourceCulture);

	internal static string PID_092A_1 => ResourceManager.GetString("PID_092A_1", resourceCulture);

	internal static string PID_092A_2 => ResourceManager.GetString("PID_092A_2", resourceCulture);

	internal static string PID_092A_3 => ResourceManager.GetString("PID_092A_3", resourceCulture);

	internal static string PID_1A91 => ResourceManager.GetString("PID_1A91", resourceCulture);

	internal static string PID_1A92 => ResourceManager.GetString("PID_1A92", resourceCulture);

	internal static string PID_1A93 => ResourceManager.GetString("PID_1A93", resourceCulture);

	internal static string PID_1A94 => ResourceManager.GetString("PID_1A94", resourceCulture);

	internal static string PID_1A95 => ResourceManager.GetString("PID_1A95", resourceCulture);

	internal static string PID_1A96 => ResourceManager.GetString("PID_1A96", resourceCulture);

	internal static string PID_1A97 => ResourceManager.GetString("PID_1A97", resourceCulture);

	internal static string PID_1A98 => ResourceManager.GetString("PID_1A98", resourceCulture);

	internal static string PID_1A99 => ResourceManager.GetString("PID_1A99", resourceCulture);

	internal static string PID_4WD_BATTERY_VOLTAGE => ResourceManager.GetString("PID_4WD_BATTERY_VOLTAGE", resourceCulture);

	internal static string PID_4WD_BATTERY_VOLTAGE_Short => ResourceManager.GetString("PID_4WD_BATTERY_VOLTAGE_Short", resourceCulture);

	internal static string PID_4WD_CLUTCH => ResourceManager.GetString("PID_4WD_CLUTCH", resourceCulture);

	internal static string PID_4WD_CLUTCH_Short => ResourceManager.GetString("PID_4WD_CLUTCH_Short", resourceCulture);

	internal static string PID_4WD_ERROR => ResourceManager.GetString("PID_4WD_ERROR", resourceCulture);

	internal static string PID_4WD_HEAT => ResourceManager.GetString("PID_4WD_HEAT", resourceCulture);

	internal static string PID_4WD_HEAT_Short => ResourceManager.GetString("PID_4WD_HEAT_Short", resourceCulture);

	internal static string PID_4WD_LOCK => ResourceManager.GetString("PID_4WD_LOCK", resourceCulture);

	internal static string PID_4WD_LOCK_Short => ResourceManager.GetString("PID_4WD_LOCK_Short", resourceCulture);

	internal static string PID_4WD_PRESSURE => ResourceManager.GetString("PID_4WD_PRESSURE", resourceCulture);

	internal static string PID_4WD_PRESSURE_Short => ResourceManager.GetString("PID_4WD_PRESSURE_Short", resourceCulture);

	internal static string PID_4WD_SUPPLY_VOLTAGE => ResourceManager.GetString("PID_4WD_SUPPLY_VOLTAGE", resourceCulture);

	internal static string PID_4WD_SUPPLY_VOLTAGE_Short => ResourceManager.GetString("PID_4WD_SUPPLY_VOLTAGE_Short", resourceCulture);

	internal static string PID_4WD_TORQUE => ResourceManager.GetString("PID_4WD_TORQUE", resourceCulture);

	internal static string PID_4WD_TORQUE_Short => ResourceManager.GetString("PID_4WD_TORQUE_Short", resourceCulture);

	internal static string PID_AC_CLUTCH => ResourceManager.GetString("PID_AC_CLUTCH", resourceCulture);

	internal static string PID_AC_CLUTCH_Short => ResourceManager.GetString("PID_AC_CLUTCH_Short", resourceCulture);

	internal static string PID_ACCELERATION => ResourceManager.GetString("PID_ACCELERATION", resourceCulture);

	internal static string PID_ACCELERATOR_POSITION_VOLTAGE => ResourceManager.GetString("PID_ACCELERATOR_POSITION_VOLTAGE", resourceCulture);

	internal static string PID_AccelerometerForceSumm => ResourceManager.GetString("PID_AccelerometerForceSumm", resourceCulture);

	internal static string PID_Action_ResetTrip => ResourceManager.GetString("PID_Action_ResetTrip", resourceCulture);

	internal static string PID_Action_ResetTripShort => ResourceManager.GetString("PID_Action_ResetTripShort", resourceCulture);

	internal static string pid_ActionExecute => ResourceManager.GetString("pid_ActionExecute", resourceCulture);

	internal static string PID_ADDITION_IDLE_CORRECTION => ResourceManager.GetString("PID_ADDITION_IDLE_CORRECTION", resourceCulture);

	internal static string PID_AIR_NORMAL_LEAK => ResourceManager.GetString("PID_AIR_NORMAL_LEAK", resourceCulture);

	internal static string PID_AIR_USED_PER_STROKE => ResourceManager.GetString("PID_AIR_USED_PER_STROKE", resourceCulture);

	internal static string PID_ALTITUDE_CORRECTION => ResourceManager.GetString("PID_ALTITUDE_CORRECTION", resourceCulture);

	internal static string PID_ALTITUDE_CORRECTION_ADAPTED => ResourceManager.GetString("PID_ALTITUDE_CORRECTION_ADAPTED", resourceCulture);

	internal static string PID_AT_COMMANDED_GEAR => ResourceManager.GetString("PID_AT_COMMANDED_GEAR", resourceCulture);

	internal static string PID_AT_COMMANDED_GEAR_Short => ResourceManager.GetString("PID_AT_COMMANDED_GEAR_Short", resourceCulture);

	internal static string PID_AT_CURRENT_GEAR => ResourceManager.GetString("PID_AT_CURRENT_GEAR", resourceCulture);

	internal static string PID_AT_CURRENT_GEAR_Short => ResourceManager.GetString("PID_AT_CURRENT_GEAR_Short", resourceCulture);

	internal static string PID_AT_OUTPUT_SPEED => ResourceManager.GetString("PID_AT_OUTPUT_SPEED", resourceCulture);

	internal static string PID_AT_OUTPUT_SPEED_Short => ResourceManager.GetString("PID_AT_OUTPUT_SPEED_Short", resourceCulture);

	internal static string PID_AT_SELECTOR => ResourceManager.GetString("PID_AT_SELECTOR", resourceCulture);

	internal static string PID_AT_TC_LOCK => ResourceManager.GetString("PID_AT_TC_LOCK", resourceCulture);

	internal static string PID_AT_TC_LOCK_Short => ResourceManager.GetString("PID_AT_TC_LOCK_Short", resourceCulture);

	internal static string PID_AT_TC_SLIP => ResourceManager.GetString("PID_AT_TC_SLIP", resourceCulture);

	internal static string PID_AT_TC_SLIP_Short => ResourceManager.GetString("PID_AT_TC_SLIP_Short", resourceCulture);

	internal static string PID_AT_TURBINE_SPEED => ResourceManager.GetString("PID_AT_TURBINE_SPEED", resourceCulture);

	internal static string PID_AT_TURBINE_SPEED_Short => ResourceManager.GetString("PID_AT_TURBINE_SPEED_Short", resourceCulture);

	internal static string PID_ATF_TEMPERATURE => ResourceManager.GetString("PID_ATF_TEMPERATURE", resourceCulture);

	internal static string PID_ATF_TEMPERATURE_Short => ResourceManager.GetString("PID_ATF_TEMPERATURE_Short", resourceCulture);

	internal static string PID_ATRV => ResourceManager.GetString("PID_ATRV", resourceCulture);

	internal static string PID_ATRV_Short => ResourceManager.GetString("PID_ATRV_Short", resourceCulture);

	internal static string PID_AvgFuelConsumption => ResourceManager.GetString("PID_AvgFuelConsumption", resourceCulture);

	internal static string PID_AvgFuelConsumption_KM_L => ResourceManager.GetString("PID_AvgFuelConsumption_KM_L", resourceCulture);

	internal static string PID_AvgFuelConsumption_Short => ResourceManager.GetString("PID_AvgFuelConsumption_Short", resourceCulture);

	internal static string PID_BRAKE_PEDAL => ResourceManager.GetString("PID_BRAKE_PEDAL", resourceCulture);

	internal static string PID_BRAKE_PEDAL_Short => ResourceManager.GetString("PID_BRAKE_PEDAL_Short", resourceCulture);

	internal static string PID_CalculatedAvgSpeed => ResourceManager.GetString("PID_CalculatedAvgSpeed", resourceCulture);

	internal static string PID_CalculatedAvgSpeedGPS => ResourceManager.GetString("PID_CalculatedAvgSpeedGPS", resourceCulture);

	internal static string PID_CalculatedAvgSpeedGPS_Short => ResourceManager.GetString("PID_CalculatedAvgSpeedGPS_Short", resourceCulture);

	internal static string PID_CalculatedBoost => ResourceManager.GetString("PID_CalculatedBoost", resourceCulture);

	internal static string PID_CalculatedBoostFromMAF => ResourceManager.GetString("PID_CalculatedBoostFromMAF", resourceCulture);

	internal static string PID_CalculatedInstantFuelConsumption => ResourceManager.GetString("PID_CalculatedInstantFuelConsumption", resourceCulture);

	internal static string PID_CalculatedInstantFuelConsumption_KM_L => ResourceManager.GetString("PID_CalculatedInstantFuelConsumption_KM_L", resourceCulture);

	internal static string PID_CalculatedInstantFuelConsumption_Short => ResourceManager.GetString("PID_CalculatedInstantFuelConsumption_Short", resourceCulture);

	internal static string PID_CalculatedInstantFuelRate => ResourceManager.GetString("PID_CalculatedInstantFuelRate", resourceCulture);

	internal static string PID_CalculatedInstantFuelRate_Short => ResourceManager.GetString("PID_CalculatedInstantFuelRate_Short", resourceCulture);

	internal static string PID_CalculatedInstantFuelRate2 => ResourceManager.GetString("PID_CalculatedInstantFuelRate2", resourceCulture);

	internal static string PID_Catalyst_Old_Factor => ResourceManager.GetString("PID_Catalyst_Old_Factor", resourceCulture);

	internal static string PID_CO_CORRECTION => ResourceManager.GetString("PID_CO_CORRECTION", resourceCulture);

	internal static string PID_COMMANDED_ENGINE_IDLE_RPM => ResourceManager.GetString("PID_COMMANDED_ENGINE_IDLE_RPM", resourceCulture);

	internal static string PID_COMMANDED_ENGINE_RPM => ResourceManager.GetString("PID_COMMANDED_ENGINE_RPM", resourceCulture);

	internal static string PID_CONTROLLED_LAMBDA => ResourceManager.GetString("PID_CONTROLLED_LAMBDA", resourceCulture);

	internal static string PID_COOLANT_TEMP_SENSOR_VOLTAGE => ResourceManager.GetString("PID_COOLANT_TEMP_SENSOR_VOLTAGE", resourceCulture);

	internal static string PID_CurrentmA => ResourceManager.GetString("PID_CurrentmA", resourceCulture);

	internal static string PID_CurrentTime => ResourceManager.GetString("PID_CurrentTime", resourceCulture);

	internal static string PID_CurrentTime_Short => ResourceManager.GetString("PID_CurrentTime_Short", resourceCulture);

	internal static string PID_CVVT_TEMPERATURE => ResourceManager.GetString("PID_CVVT_TEMPERATURE", resourceCulture);

	internal static string PID_CVVT_TEMPERATURE_Short => ResourceManager.GetString("PID_CVVT_TEMPERATURE_Short", resourceCulture);

	internal static string PID_Cycle_Consumption => ResourceManager.GetString("PID_Cycle_Consumption", resourceCulture);

	internal static string PID_CYCLIC_AIR_FILL => ResourceManager.GetString("PID_CYCLIC_AIR_FILL", resourceCulture);

	internal static string PID_CYCLIC_FUEL_FILL => ResourceManager.GetString("PID_CYCLIC_FUEL_FILL", resourceCulture);

	internal static string PID_DistanceToEmpty => ResourceManager.GetString("PID_DistanceToEmpty", resourceCulture);

	internal static string PID_DistanceToEmpty_Short => ResourceManager.GetString("PID_DistanceToEmpty_Short", resourceCulture);

	internal static string PID_EconmizerFSSandThrottlePosition => ResourceManager.GetString("PID_EconmizerFSSandThrottlePosition", resourceCulture);

	internal static string PID_EconomizerFSSandTimingAdvance => ResourceManager.GetString("PID_EconomizerFSSandTimingAdvance", resourceCulture);

	internal static string PID_ECU_REPROG_COUNT => ResourceManager.GetString("PID_ECU_REPROG_COUNT", resourceCulture);

	internal static string PID_EGR_VALVE_DUTY => ResourceManager.GetString("PID_EGR_VALVE_DUTY", resourceCulture);

	internal static string PID_EGR_VALVE_DUTY_Short => ResourceManager.GetString("PID_EGR_VALVE_DUTY_Short", resourceCulture);

	internal static string PID_EGT => ResourceManager.GetString("PID_EGT", resourceCulture);

	internal static string PID_EGT_Short => ResourceManager.GetString("PID_EGT_Short", resourceCulture);

	internal static string pid_Empty => ResourceManager.GetString("pid_Empty", resourceCulture);

	internal static string PID_ENGINE_COOLANT_SENSOR_VOLTAGE => ResourceManager.GetString("PID_ENGINE_COOLANT_SENSOR_VOLTAGE", resourceCulture);

	internal static string PID_ENGINE_COOLANT_TEMP_ON_START => ResourceManager.GetString("PID_ENGINE_COOLANT_TEMP_ON_START", resourceCulture);

	internal static string PID_ENGINE_OIL_LEVEL => ResourceManager.GetString("PID_ENGINE_OIL_LEVEL", resourceCulture);

	internal static string PID_ENGINE_RPM_IDLE => ResourceManager.GetString("PID_ENGINE_RPM_IDLE", resourceCulture);

	internal static string PID_EquivalenceRatio => ResourceManager.GetString("PID_EquivalenceRatio", resourceCulture);

	internal static string PID_EV_AvgEnergyConsumption_DIST_KWH => ResourceManager.GetString("PID_EV_AvgEnergyConsumption_DIST_KWH", resourceCulture);

	internal static string PID_EV_AvgEnergyConsumption_KWH_DIST => ResourceManager.GetString("PID_EV_AvgEnergyConsumption_KWH_DIST", resourceCulture);

	internal static string PID_EV_BatteryPower => ResourceManager.GetString("PID_EV_BatteryPower", resourceCulture);

	internal static string PID_EV_EnergyMoney => ResourceManager.GetString("PID_EV_EnergyMoney", resourceCulture);

	internal static string PID_EV_EnergyUsed => ResourceManager.GetString("PID_EV_EnergyUsed", resourceCulture);

	internal static string PID_EV_InstantConsumptioKMKWH => ResourceManager.GetString("PID_EV_InstantConsumptioKMKWH", resourceCulture);

	internal static string PID_EV_InstantConsumptioKMKWH_Short => ResourceManager.GetString("PID_EV_InstantConsumptioKMKWH_Short", resourceCulture);

	internal static string PID_EV_PID_EV_InstantConsumptioKMKWH => ResourceManager.GetString("PID_EV_PID_EV_InstantConsumptioKMKWH", resourceCulture);

	internal static string PID_EV_PID_EV_InstantConsumptioKMKWH_Short => ResourceManager.GetString("PID_EV_PID_EV_InstantConsumptioKMKWH_Short", resourceCulture);

	internal static string PID_EVAP_FUEL_CONCENTRATION => ResourceManager.GetString("PID_EVAP_FUEL_CONCENTRATION", resourceCulture);

	internal static string PID_FAN_OFF => ResourceManager.GetString("PID_FAN_OFF", resourceCulture);

	internal static string PID_FAN_ON => ResourceManager.GetString("PID_FAN_ON", resourceCulture);

	internal static string PID_FL_WHEEL_SPEED => ResourceManager.GetString("PID_FL_WHEEL_SPEED", resourceCulture);

	internal static string PID_FL_WHEEL_SPEED_Short => ResourceManager.GetString("PID_FL_WHEEL_SPEED_Short", resourceCulture);

	internal static string PID_FLWHEEL => ResourceManager.GetString("PID_FLWHEEL", resourceCulture);

	internal static string PID_FLWHEEL_Short => ResourceManager.GetString("PID_FLWHEEL_Short", resourceCulture);

	internal static string PID_FR_WHEEL_SPEED => ResourceManager.GetString("PID_FR_WHEEL_SPEED", resourceCulture);

	internal static string PID_FR_WHEEL_SPEED_Short => ResourceManager.GetString("PID_FR_WHEEL_SPEED_Short", resourceCulture);

	internal static string PID_FreeSpaceInFuelTank => ResourceManager.GetString("PID_FreeSpaceInFuelTank", resourceCulture);

	internal static string PID_FreezeFrameDTC => ResourceManager.GetString("PID_FreezeFrameDTC", resourceCulture);

	internal static string PID_FRWHEEL => ResourceManager.GetString("PID_FRWHEEL", resourceCulture);

	internal static string PID_FRWHEEL_Short => ResourceManager.GetString("PID_FRWHEEL_Short", resourceCulture);

	internal static string PID_FSS_ClosedButFail => ResourceManager.GetString("PID_FSS_ClosedButFail", resourceCulture);

	internal static string PID_FSS_ClosedOK => ResourceManager.GetString("PID_FSS_ClosedOK", resourceCulture);

	internal static string PID_FSS_OpenLoadOrFuelCut => ResourceManager.GetString("PID_FSS_OpenLoadOrFuelCut", resourceCulture);

	internal static string PID_FSS_OpenLoopFail => ResourceManager.GetString("PID_FSS_OpenLoopFail", resourceCulture);

	internal static string PID_FSS_OpenLoopLowTemp => ResourceManager.GetString("PID_FSS_OpenLoopLowTemp", resourceCulture);

	internal static string PID_FUEL_CONSUMPTION_CYCLIC => ResourceManager.GetString("PID_FUEL_CONSUMPTION_CYCLIC", resourceCulture);

	internal static string PID_FUEL_CUT => ResourceManager.GetString("PID_FUEL_CUT", resourceCulture);

	internal static string PID_FUEL_CUT_Short => ResourceManager.GetString("PID_FUEL_CUT_Short", resourceCulture);

	internal static string PID_FUEL_RAIL_PRESSURE => ResourceManager.GetString("PID_FUEL_RAIL_PRESSURE", resourceCulture);

	internal static string PID_FUEL_RAIL_PRESSURE_Short => ResourceManager.GetString("PID_FUEL_RAIL_PRESSURE_Short", resourceCulture);

	internal static string PID_FUEL_RAIL_VALVE_DUTY => ResourceManager.GetString("PID_FUEL_RAIL_VALVE_DUTY", resourceCulture);

	internal static string PID_FUEL_RAIL_VALVE_DUTY_Short => ResourceManager.GetString("PID_FUEL_RAIL_VALVE_DUTY_Short", resourceCulture);

	internal static string PID_FUEL_TEMPERATURE => ResourceManager.GetString("PID_FUEL_TEMPERATURE", resourceCulture);

	internal static string PID_FUEL_TEMPERATURE_Short => ResourceManager.GetString("PID_FUEL_TEMPERATURE_Short", resourceCulture);

	internal static string PID_FuelMoney => ResourceManager.GetString("PID_FuelMoney", resourceCulture);

	internal static string PID_FuelSystemStatusFuelConsumption => ResourceManager.GetString("PID_FuelSystemStatusFuelConsumption", resourceCulture);

	internal static string PID_FuelVolume => ResourceManager.GetString("PID_FuelVolume", resourceCulture);

	internal static string PID_GENERATOR => ResourceManager.GetString("PID_GENERATOR", resourceCulture);

	internal static string PID_GLOW_PLUG_DUTY => ResourceManager.GetString("PID_GLOW_PLUG_DUTY", resourceCulture);

	internal static string PID_GLOW_PLUG_DUTY_Short => ResourceManager.GetString("PID_GLOW_PLUG_DUTY_Short", resourceCulture);

	internal static string PID_GPSAltitude => ResourceManager.GetString("PID_GPSAltitude", resourceCulture);

	internal static string PID_GPSSpeed => ResourceManager.GetString("PID_GPSSpeed", resourceCulture);

	internal static string PID_GPSSpeed_Short => ResourceManager.GetString("PID_GPSSpeed_Short", resourceCulture);

	internal static string PID_GyrometerForceSumm => ResourceManager.GetString("PID_GyrometerForceSumm", resourceCulture);

	internal static string PID_GyrometerX => ResourceManager.GetString("PID_GyrometerX", resourceCulture);

	internal static string PID_GyrometerY => ResourceManager.GetString("PID_GyrometerY", resourceCulture);

	internal static string PID_GyrometerZ => ResourceManager.GetString("PID_GyrometerZ", resourceCulture);

	internal static string PID_IAT_VOLTAGE => ResourceManager.GetString("PID_IAT_VOLTAGE", resourceCulture);

	internal static string PID_IDLE_CONTROL => ResourceManager.GetString("PID_IDLE_CONTROL", resourceCulture);

	internal static string PID_IDLE_CONTROL_Short => ResourceManager.GetString("PID_IDLE_CONTROL_Short", resourceCulture);

	internal static string PID_IGNITION_COIL_CHARGE_TIME => ResourceManager.GetString("PID_IGNITION_COIL_CHARGE_TIME", resourceCulture);

	internal static string PID_INJECTION_AMOUNT => ResourceManager.GetString("PID_INJECTION_AMOUNT", resourceCulture);

	internal static string PID_INJECTION_TIME_CORRECTION => ResourceManager.GetString("PID_INJECTION_TIME_CORRECTION", resourceCulture);

	internal static string PID_INJECTOR_PULSE_WIDTH_CYLINDER => ResourceManager.GetString("PID_INJECTOR_PULSE_WIDTH_CYLINDER", resourceCulture);

	internal static string PID_INJECTOR_PULSE_WIDTH_CYLINDER_Short => ResourceManager.GetString("PID_INJECTOR_PULSE_WIDTH_CYLINDER_Short", resourceCulture);

	internal static string PID_InstantFuelConsumptionMAF => ResourceManager.GetString("PID_InstantFuelConsumptionMAF", resourceCulture);

	internal static string PID_InstantFuelConsumptionMAP => ResourceManager.GetString("PID_InstantFuelConsumptionMAP", resourceCulture);

	internal static string PID_KNOCK_CONTROL => ResourceManager.GetString("PID_KNOCK_CONTROL", resourceCulture);

	internal static string PID_KNOCK_CONTROL_Short => ResourceManager.GetString("PID_KNOCK_CONTROL_Short", resourceCulture);

	internal static string PID_KNOCK_DETECTED => ResourceManager.GetString("PID_KNOCK_DETECTED", resourceCulture);

	internal static string PID_KNOCK_DETECTED_Short => ResourceManager.GetString("PID_KNOCK_DETECTED_Short", resourceCulture);

	internal static string PID_KNOCK_RETARD => ResourceManager.GetString("PID_KNOCK_RETARD", resourceCulture);

	internal static string PID_KNOCK_RETARD_Short => ResourceManager.GetString("PID_KNOCK_RETARD_Short", resourceCulture);

	internal static string PID_KNOCK_SENSOR_VOLTAGE => ResourceManager.GetString("PID_KNOCK_SENSOR_VOLTAGE", resourceCulture);

	internal static string PID_KNOCK_TIMING_ADVANCE => ResourceManager.GetString("PID_KNOCK_TIMING_ADVANCE", resourceCulture);

	internal static string PID_MAF_CYCLE => ResourceManager.GetString("PID_MAF_CYCLE", resourceCulture);

	internal static string PID_MAF_VOLTAGE => ResourceManager.GetString("PID_MAF_VOLTAGE", resourceCulture);

	internal static string PID_MAP_VOLTAGE => ResourceManager.GetString("PID_MAP_VOLTAGE", resourceCulture);

	internal static string PID_MIN_CYCLIC_AIR_FILL_IDLE => ResourceManager.GetString("PID_MIN_CYCLIC_AIR_FILL_IDLE", resourceCulture);

	internal static string PID_MISFIRE => ResourceManager.GetString("PID_MISFIRE", resourceCulture);

	internal static string PID_MISFIRE_CATALYST_HARM => ResourceManager.GetString("PID_MISFIRE_CATALYST_HARM", resourceCulture);

	internal static string PID_MISFIRE_TOXIC => ResourceManager.GetString("PID_MISFIRE_TOXIC", resourceCulture);

	internal static string PID_Nissan_221104 => ResourceManager.GetString("PID_Nissan_221104", resourceCulture);

	internal static string PID_Nissan_221105 => ResourceManager.GetString("PID_Nissan_221105", resourceCulture);

	internal static string PID_Nissan_22110B_IdleValve => ResourceManager.GetString("PID_Nissan_22110B_IdleValve", resourceCulture);

	internal static string PID_Nissan_22110B_IdleValveSteps => ResourceManager.GetString("PID_Nissan_22110B_IdleValveSteps", resourceCulture);

	internal static string PID_Nissan_22110D_IdleRPMSetpoint => ResourceManager.GetString("PID_Nissan_22110D_IdleRPMSetpoint", resourceCulture);

	internal static string PID_Nissan_22110E_MAPSensorVoltage => ResourceManager.GetString("PID_Nissan_22110E_MAPSensorVoltage", resourceCulture);

	internal static string PID_Nissan_22110F_EVAPSteps => ResourceManager.GetString("PID_Nissan_22110F_EVAPSteps", resourceCulture);

	internal static string PID_Nissan_221110_EVAPPercent => ResourceManager.GetString("PID_Nissan_221110_EVAPPercent", resourceCulture);

	internal static string PID_Nissan_221112_EGRSteps => ResourceManager.GetString("PID_Nissan_221112_EGRSteps", resourceCulture);

	internal static string PID_Nissan_221150_O2SensorHeaterDuty => ResourceManager.GetString("PID_Nissan_221150_O2SensorHeaterDuty", resourceCulture);

	internal static string PID_Nissan_221204_MAFVoltage => ResourceManager.GetString("PID_Nissan_221204_MAFVoltage", resourceCulture);

	internal static string PID_Nissan_221206_InjectionTiming => ResourceManager.GetString("PID_Nissan_221206_InjectionTiming", resourceCulture);

	internal static string PID_Nissan_221208_BaseInjectionTiming => ResourceManager.GetString("PID_Nissan_221208_BaseInjectionTiming", resourceCulture);

	internal static string PID_Nissan_22120D_AcceleratorPedalPositionSensor1Volts => ResourceManager.GetString("PID_Nissan_22120D_AcceleratorPedalPositionSensor1Volts", resourceCulture);

	internal static string PID_Nissan_22120E_AcceleratorPedalPositionSensor2Volts => ResourceManager.GetString("PID_Nissan_22120E_AcceleratorPedalPositionSensor2Volts", resourceCulture);

	internal static string PID_Nissan_22120F_ThrottlePositionSensor1Volts => ResourceManager.GetString("PID_Nissan_22120F_ThrottlePositionSensor1Volts", resourceCulture);

	internal static string PID_Nissan_221210_ThrottlePositionSensor2Volts => ResourceManager.GetString("PID_Nissan_221210_ThrottlePositionSensor2Volts", resourceCulture);

	internal static string PID_Nissan_22121B_BaseInjectionTimingLowThreshold => ResourceManager.GetString("PID_Nissan_22121B_BaseInjectionTimingLowThreshold", resourceCulture);

	internal static string PID_Nissan_22121C_BaseInjectionTimingHighThreshold => ResourceManager.GetString("PID_Nissan_22121C_BaseInjectionTimingHighThreshold", resourceCulture);

	internal static string PID_O2S1_FALL_TIME => ResourceManager.GetString("PID_O2S1_FALL_TIME", resourceCulture);

	internal static string PID_O2S1_HEATER_OFF_TIME => ResourceManager.GetString("PID_O2S1_HEATER_OFF_TIME", resourceCulture);

	internal static string PID_O2S1_RISE_TIME => ResourceManager.GetString("PID_O2S1_RISE_TIME", resourceCulture);

	internal static string PID_O2S2_HEATER_OFF_TIME => ResourceManager.GetString("PID_O2S2_HEATER_OFF_TIME", resourceCulture);

	internal static string PID_ODOMETER => ResourceManager.GetString("PID_ODOMETER", resourceCulture);

	internal static string PID_OIL_PRESSURE => ResourceManager.GetString("PID_OIL_PRESSURE", resourceCulture);

	internal static string pid_override_CustomName => ResourceManager.GetString("pid_override_CustomName", resourceCulture);

	internal static string pid_override_CustomShortName => ResourceManager.GetString("pid_override_CustomShortName", resourceCulture);

	internal static string pid_override_DefaultPriority => ResourceManager.GetString("pid_override_DefaultPriority", resourceCulture);

	internal static string pid_override_DefaultRole => ResourceManager.GetString("pid_override_DefaultRole", resourceCulture);

	internal static string pid_override_DefaultUnits => ResourceManager.GetString("pid_override_DefaultUnits", resourceCulture);

	internal static string pid_override_Priority => ResourceManager.GetString("pid_override_Priority", resourceCulture);

	internal static string pid_override_Role => ResourceManager.GetString("pid_override_Role", resourceCulture);

	internal static string pid_override_Units => ResourceManager.GetString("pid_override_Units", resourceCulture);

	internal static string PID_OxygenSensorsPeriod => ResourceManager.GetString("PID_OxygenSensorsPeriod", resourceCulture);

	internal static string PID_OxygenSensorsPresent => ResourceManager.GetString("PID_OxygenSensorsPresent", resourceCulture);

	internal static string PID_PILOT_INJECTOR_PULSE_WIDTH => ResourceManager.GetString("PID_PILOT_INJECTOR_PULSE_WIDTH", resourceCulture);

	internal static string PID_POWER_FROM_ACCELERATION => ResourceManager.GetString("PID_POWER_FROM_ACCELERATION", resourceCulture);

	internal static string PID_POWER_FROM_ACCELERATION_SHORT => ResourceManager.GetString("PID_POWER_FROM_ACCELERATION_SHORT", resourceCulture);

	internal static string PID_POWER_FROM_FUEL_CONSUMPTION => ResourceManager.GetString("PID_POWER_FROM_FUEL_CONSUMPTION", resourceCulture);

	internal static string PID_POWER_FROM_FUEL_CONSUMPTION_SHORT => ResourceManager.GetString("PID_POWER_FROM_FUEL_CONSUMPTION_SHORT", resourceCulture);

	internal static string PID_PRESSURE => ResourceManager.GetString("PID_PRESSURE", resourceCulture);

	internal static string PID_PRESSURE_Short => ResourceManager.GetString("PID_PRESSURE_Short", resourceCulture);

	internal static string PID_RL_WHEEL_SPEED => ResourceManager.GetString("PID_RL_WHEEL_SPEED", resourceCulture);

	internal static string PID_RL_WHEEL_SPEED_Short => ResourceManager.GetString("PID_RL_WHEEL_SPEED_Short", resourceCulture);

	internal static string PID_RLWHEEL => ResourceManager.GetString("PID_RLWHEEL", resourceCulture);

	internal static string PID_RLWHEEL_Short => ResourceManager.GetString("PID_RLWHEEL_Short", resourceCulture);

	internal static string PID_RPM_IDLE_ERROR => ResourceManager.GetString("PID_RPM_IDLE_ERROR", resourceCulture);

	internal static string PID_RR_WHEEL_SPEED => ResourceManager.GetString("PID_RR_WHEEL_SPEED", resourceCulture);

	internal static string PID_RR_WHEEL_SPEED_Short => ResourceManager.GetString("PID_RR_WHEEL_SPEED_Short", resourceCulture);

	internal static string PID_RRWHEEL => ResourceManager.GetString("PID_RRWHEEL", resourceCulture);

	internal static string PID_RRWHEEL_Short => ResourceManager.GetString("PID_RRWHEEL_Short", resourceCulture);

	internal static string PID_Status_ACRefrigerant => ResourceManager.GetString("PID_Status_ACRefrigerant", resourceCulture);

	internal static string PID_Status_BoostPressure => ResourceManager.GetString("PID_Status_BoostPressure", resourceCulture);

	internal static string PID_Status_Catalyst => ResourceManager.GetString("PID_Status_Catalyst", resourceCulture);

	internal static string PID_Status_Components => ResourceManager.GetString("PID_Status_Components", resourceCulture);

	internal static string PID_Status_DTCnumber => ResourceManager.GetString("PID_Status_DTCnumber", resourceCulture);

	internal static string PID_Status_EGRandorVTTSystem => ResourceManager.GetString("PID_Status_EGRandorVTTSystem", resourceCulture);

	internal static string PID_Status_EGRHeater => ResourceManager.GetString("PID_Status_EGRHeater", resourceCulture);

	internal static string PID_Status_EvapSystem => ResourceManager.GetString("PID_Status_EvapSystem", resourceCulture);

	internal static string PID_Status_ExhaustGasSensor => ResourceManager.GetString("PID_Status_ExhaustGasSensor", resourceCulture);

	internal static string PID_Status_Failed => ResourceManager.GetString("PID_Status_Failed", resourceCulture);

	internal static string PID_Status_FuelSystem => ResourceManager.GetString("PID_Status_FuelSystem", resourceCulture);

	internal static string PID_Status_HeatedCatalyst => ResourceManager.GetString("PID_Status_HeatedCatalyst", resourceCulture);

	internal static string PID_Status_MIL => ResourceManager.GetString("PID_Status_MIL", resourceCulture);

	internal static string PID_Status_MIL_OFF => ResourceManager.GetString("PID_Status_MIL_OFF", resourceCulture);

	internal static string PID_Status_MIL_ON => ResourceManager.GetString("PID_Status_MIL_ON", resourceCulture);

	internal static string PID_Status_Misfire => ResourceManager.GetString("PID_Status_Misfire", resourceCulture);

	internal static string PID_Status_NMHC_Catalyst => ResourceManager.GetString("PID_Status_NMHC_Catalyst", resourceCulture);

	internal static string PID_Status_NOxSCRMonitor => ResourceManager.GetString("PID_Status_NOxSCRMonitor", resourceCulture);

	internal static string PID_Status_OxygenSensor => ResourceManager.GetString("PID_Status_OxygenSensor", resourceCulture);

	internal static string PID_Status_OxygenSensorHeater => ResourceManager.GetString("PID_Status_OxygenSensorHeater", resourceCulture);

	internal static string PID_Status_Passed => ResourceManager.GetString("PID_Status_Passed", resourceCulture);

	internal static string PID_Status_PMFilterMonitoring => ResourceManager.GetString("PID_Status_PMFilterMonitoring", resourceCulture);

	internal static string PID_Status_SecondaryAirSystem => ResourceManager.GetString("PID_Status_SecondaryAirSystem", resourceCulture);

	internal static string PID_Status_VehicleType => ResourceManager.GetString("PID_Status_VehicleType", resourceCulture);

	internal static string PID_Status_VehicleTypeDiesel => ResourceManager.GetString("PID_Status_VehicleTypeDiesel", resourceCulture);

	internal static string PID_Status_VehicleTypeGasoline => ResourceManager.GetString("PID_Status_VehicleTypeGasoline", resourceCulture);

	internal static string PID_STEERING_WHEEL_ANGLE => ResourceManager.GetString("PID_STEERING_WHEEL_ANGLE", resourceCulture);

	internal static string PID_STEERING_WHEEL_ANGLE_Short => ResourceManager.GetString("PID_STEERING_WHEEL_ANGLE_Short", resourceCulture);

	internal static string PID_STFT => ResourceManager.GetString("PID_STFT", resourceCulture);

	internal static string PID_SupportedPids => ResourceManager.GetString("PID_SupportedPids", resourceCulture);

	internal static string PID_SYSTEM_VOLTAGE => ResourceManager.GetString("PID_SYSTEM_VOLTAGE", resourceCulture);

	internal static string PID_TEMPERATURE => ResourceManager.GetString("PID_TEMPERATURE", resourceCulture);

	internal static string PID_TEMPERATURE_Short => ResourceManager.GetString("PID_TEMPERATURE_Short", resourceCulture);

	internal static string PID_THROTTLE_ACTUATOR_ACTUAL => ResourceManager.GetString("PID_THROTTLE_ACTUATOR_ACTUAL", resourceCulture);

	internal static string PID_THROTTLE_ACTUATOR_ACTUAL_Short => ResourceManager.GetString("PID_THROTTLE_ACTUATOR_ACTUAL_Short", resourceCulture);

	internal static string PID_THROTTLE_POSITION_SENSOR_VOLTAGE => ResourceManager.GetString("PID_THROTTLE_POSITION_SENSOR_VOLTAGE", resourceCulture);

	internal static string PID_TORQUE_FUEL => ResourceManager.GetString("PID_TORQUE_FUEL", resourceCulture);

	internal static string PID_TORQUE_FUEL_SHORT => ResourceManager.GetString("PID_TORQUE_FUEL_SHORT", resourceCulture);

	internal static string PID_Total => ResourceManager.GetString("PID_Total", resourceCulture);

	internal static string PID_TOTAL_FUEL_TRIM => ResourceManager.GetString("PID_TOTAL_FUEL_TRIM", resourceCulture);

	internal static string PID_Total_Short => ResourceManager.GetString("PID_Total_Short", resourceCulture);

	internal static string PID_TotalDistance => ResourceManager.GetString("PID_TotalDistance", resourceCulture);

	internal static string PID_TotalDistance_Short => ResourceManager.GetString("PID_TotalDistance_Short", resourceCulture);

	internal static string PID_TotalFuelUsed => ResourceManager.GetString("PID_TotalFuelUsed", resourceCulture);

	internal static string pid_Units_None => ResourceManager.GetString("pid_Units_None", resourceCulture);

	internal static string PID_VGT_VALVE_DUTY => ResourceManager.GetString("PID_VGT_VALVE_DUTY", resourceCulture);

	internal static string PID_VGT_VALVE_DUTY_Short => ResourceManager.GetString("PID_VGT_VALVE_DUTY_Short", resourceCulture);

	internal static string PID_Voltage => ResourceManager.GetString("PID_Voltage", resourceCulture);

	internal static string PID_WIDE_THROTTLE => ResourceManager.GetString("PID_WIDE_THROTTLE", resourceCulture);

	internal static string PID_WIDE_THROTTLE_Short => ResourceManager.GetString("PID_WIDE_THROTTLE_Short", resourceCulture);

	internal static string PidEditor_AfterCommands => ResourceManager.GetString("PidEditor_AfterCommands", resourceCulture);

	internal static string PidEditor_BeforeCommands => ResourceManager.GetString("PidEditor_BeforeCommands", resourceCulture);

	internal static string PidEditor_Bit => ResourceManager.GetString("PidEditor_Bit", resourceCulture);

	internal static string PidEditor_Byte => ResourceManager.GetString("PidEditor_Byte", resourceCulture);

	internal static string PidEditor_ByteSet => ResourceManager.GetString("PidEditor_ByteSet", resourceCulture);

	internal static string PidEditor_Command => ResourceManager.GetString("PidEditor_Command", resourceCulture);

	internal static string PidEditor_CustomPIDEditor_DecodeType => ResourceManager.GetString("PidEditor_CustomPIDEditor_DecodeType", resourceCulture);

	internal static string PidEditor_DataLength => ResourceManager.GetString("PidEditor_DataLength", resourceCulture);

	internal static string PidEditor_DecodeScheme_Bit => ResourceManager.GetString("PidEditor_DecodeScheme_Bit", resourceCulture);

	internal static string PidEditor_DecodeScheme_Formula => ResourceManager.GetString("PidEditor_DecodeScheme_Formula", resourceCulture);

	internal static string PidEditor_Divider => ResourceManager.GetString("PidEditor_Divider", resourceCulture);

	internal static string PidEditor_DontTouchRoles => ResourceManager.GetString("PidEditor_DontTouchRoles", resourceCulture);

	internal static string PidEditor_Error => ResourceManager.GetString("PidEditor_Error", resourceCulture);

	internal static string PidEditor_Formula => ResourceManager.GetString("PidEditor_Formula", resourceCulture);

	internal static string PidEditor_Header => ResourceManager.GetString("PidEditor_Header", resourceCulture);

	internal static string PidEditor_InsertPid => ResourceManager.GetString("PidEditor_InsertPid", resourceCulture);

	internal static string PidEditor_IsAction => ResourceManager.GetString("PidEditor_IsAction", resourceCulture);

	internal static string PidEditor_IsSigned => ResourceManager.GetString("PidEditor_IsSigned", resourceCulture);

	internal static string PidEditor_Maximum => ResourceManager.GetString("PidEditor_Maximum", resourceCulture);

	internal static string PidEditor_Minimum => ResourceManager.GetString("PidEditor_Minimum", resourceCulture);

	internal static string PidEditor_Multiplier => ResourceManager.GetString("PidEditor_Multiplier", resourceCulture);

	internal static string PidEditor_Name => ResourceManager.GetString("PidEditor_Name", resourceCulture);

	internal static string PidEditor_Offset => ResourceManager.GetString("PidEditor_Offset", resourceCulture);

	internal static string PidEditor_OK => ResourceManager.GetString("PidEditor_OK", resourceCulture);

	internal static string PidEditor_OverrideRole => ResourceManager.GetString("PidEditor_OverrideRole", resourceCulture);

	internal static string PidEditor_Priority => ResourceManager.GetString("PidEditor_Priority", resourceCulture);

	internal static string PidEditor_ReversedByteOrder => ResourceManager.GetString("PidEditor_ReversedByteOrder", resourceCulture);

	internal static string PidEditor_Role => ResourceManager.GetString("PidEditor_Role", resourceCulture);

	internal static string PidEditor_ShortName => ResourceManager.GetString("PidEditor_ShortName", resourceCulture);

	internal static string PidEditor_Test => ResourceManager.GetString("PidEditor_Test", resourceCulture);

	internal static string PidEditor_Title => ResourceManager.GetString("PidEditor_Title", resourceCulture);

	internal static string PidEditor_Units => ResourceManager.GetString("PidEditor_Units", resourceCulture);

	internal static string PidEditor_UnitsOverride => ResourceManager.GetString("PidEditor_UnitsOverride", resourceCulture);

	internal static string PidEditor_VagGroup => ResourceManager.GetString("PidEditor_VagGroup", resourceCulture);

	internal static string PidEditor_VagItemInGroup => ResourceManager.GetString("PidEditor_VagItemInGroup", resourceCulture);

	internal static string PidEditor_VagUnit => ResourceManager.GetString("PidEditor_VagUnit", resourceCulture);

	internal static string PidEditor_ValueToTextConversion => ResourceManager.GetString("PidEditor_ValueToTextConversion", resourceCulture);

	internal static string PidEditor_VWTPType => ResourceManager.GetString("PidEditor_VWTPType", resourceCulture);

	internal static string pidSelector_SelectPid => ResourceManager.GetString("pidSelector_SelectPid", resourceCulture);

	internal static string Profile_OBD2_Description => ResourceManager.GetString("Profile_OBD2_Description", resourceCulture);

	internal static string profile_OtherBrand => ResourceManager.GetString("profile_OtherBrand", resourceCulture);

	internal static string profiles_nowadays => ResourceManager.GetString("profiles_nowadays", resourceCulture);

	internal static string ru_ipValidUri => ResourceManager.GetString("ru_ipValidUri", resourceCulture);

	internal static string rus_ActivateKey => ResourceManager.GetString("rus_ActivateKey", resourceCulture);

	internal static string rus_ConfirmEmailTitle => ResourceManager.GetString("rus_ConfirmEmailTitle", resourceCulture);

	internal static string rus_ErrorConnectionFail => ResourceManager.GetString("rus_ErrorConnectionFail", resourceCulture);

	internal static string rus_ErrorKeyNotValid => ResourceManager.GetString("rus_ErrorKeyNotValid", resourceCulture);

	internal static string rus_GP_restoreOldGooglePurchase => ResourceManager.GetString("rus_GP_restoreOldGooglePurchase", resourceCulture);

	internal static string rus_GP_Text => ResourceManager.GetString("rus_GP_Text", resourceCulture);

	internal static string rus_notRu => ResourceManager.GetString("rus_notRu", resourceCulture);

	internal static string rus_PurchaseRequestText => ResourceManager.GetString("rus_PurchaseRequestText", resourceCulture);

	internal static string rus_PurchaseRequestTitle => ResourceManager.GetString("rus_PurchaseRequestTitle", resourceCulture);

	internal static string rus_RestoreKeyText => ResourceManager.GetString("rus_RestoreKeyText", resourceCulture);

	internal static string rus_RestoreKeyTitle => ResourceManager.GetString("rus_RestoreKeyTitle", resourceCulture);

	internal static string rus_signaturekey => ResourceManager.GetString("rus_signaturekey", resourceCulture);

	internal static string rus_WrongEmailFormatText => ResourceManager.GetString("rus_WrongEmailFormatText", resourceCulture);

	internal static string settingElm327Adv_BTLEShowDevicesWithoutName => ResourceManager.GetString("settingElm327Adv_BTLEShowDevicesWithoutName", resourceCulture);

	internal static string settingElm327Adv_CheckBluetoothState => ResourceManager.GetString("settingElm327Adv_CheckBluetoothState", resourceCulture);

	internal static string settingElm327Adv_droid_BT_Method => ResourceManager.GetString("settingElm327Adv_droid_BT_Method", resourceCulture);

	internal static string settingElm327Adv_droid_TryTurnOnBluetooth => ResourceManager.GetString("settingElm327Adv_droid_TryTurnOnBluetooth", resourceCulture);

	internal static string settingElm327Adv_droid_WiFiMode => ResourceManager.GetString("settingElm327Adv_droid_WiFiMode", resourceCulture);

	internal static string settingElm327Adv_DroidAskForBluetoothPermissions => ResourceManager.GetString("settingElm327Adv_DroidAskForBluetoothPermissions", resourceCulture);

	internal static string settingElm327Adv_ELM327ConnectionAttempts => ResourceManager.GetString("settingElm327Adv_ELM327ConnectionAttempts", resourceCulture);

	internal static string settingElm327Adv_ELM327ConnectionAttempts_Hint => ResourceManager.GetString("settingElm327Adv_ELM327ConnectionAttempts_Hint", resourceCulture);

	internal static string settingElm327Adv_IOTimeout => ResourceManager.GetString("settingElm327Adv_IOTimeout", resourceCulture);

	internal static string settingElm327Adv_NoDataLimit => ResourceManager.GetString("settingElm327Adv_NoDataLimit", resourceCulture);

	internal static string settingElm327Adv_NoDelayConnection => ResourceManager.GetString("settingElm327Adv_NoDelayConnection", resourceCulture);

	internal static string settingElm327Adv_ReadPartialErrorAction => ResourceManager.GetString("settingElm327Adv_ReadPartialErrorAction", resourceCulture);

	internal static string settingElm327Adv_ReadPartialErrorAction_FullReset => ResourceManager.GetString("settingElm327Adv_ReadPartialErrorAction_FullReset", resourceCulture);

	internal static string settingElm327Adv_ReadPartialErrorAction_Ignore => ResourceManager.GetString("settingElm327Adv_ReadPartialErrorAction_Ignore", resourceCulture);

	internal static string settingElm327Adv_ReadPartialErrorAction_ResetConnection => ResourceManager.GetString("settingElm327Adv_ReadPartialErrorAction_ResetConnection", resourceCulture);

	internal static string settingElm327Adv_SendAZTATE => ResourceManager.GetString("settingElm327Adv_SendAZTATE", resourceCulture);

	internal static string settingElm327Adv_SendDelay => ResourceManager.GetString("settingElm327Adv_SendDelay", resourceCulture);

	internal static string settingElm327Adv_ShowBadELMWarning => ResourceManager.GetString("settingElm327Adv_ShowBadELMWarning", resourceCulture);

	internal static string settings_DeviceSelector => ResourceManager.GetString("settings_DeviceSelector", resourceCulture);

	internal static string settings_DeviceSelector_Android_NearbyDevicesExplanation => ResourceManager.GetString("settings_DeviceSelector_Android_NearbyDevicesExplanation", resourceCulture);

	internal static string settings_DeviceSelector_Android12BluetoothPermissionMissing_Text => ResourceManager.GetString("settings_DeviceSelector_Android12BluetoothPermissionMissing_Text", resourceCulture);

	internal static string settings_DeviceSelector_Android12BluetoothPermissionMissing_Title => ResourceManager.GetString("settings_DeviceSelector_Android12BluetoothPermissionMissing_Title", resourceCulture);

	internal static string settings_DeviceSelector_BadDeviceSelected_Text => ResourceManager.GetString("settings_DeviceSelector_BadDeviceSelected_Text", resourceCulture);

	internal static string settings_DeviceSelector_BadDeviceSelected_Title => ResourceManager.GetString("settings_DeviceSelector_BadDeviceSelected_Title", resourceCulture);

	internal static string settings_DeviceSelector_BTLE_CheckingDevice => ResourceManager.GetString("settings_DeviceSelector_BTLE_CheckingDevice", resourceCulture);

	internal static string settings_DeviceSelector_BTLE_CheckingDeviceStep2 => ResourceManager.GetString("settings_DeviceSelector_BTLE_CheckingDeviceStep2", resourceCulture);

	internal static string settings_DeviceSelector_BTLE_ConnectionFailed => ResourceManager.GetString("settings_DeviceSelector_BTLE_ConnectionFailed", resourceCulture);

	internal static string settings_DeviceSelector_BTLEDeviceNotSupportedText => ResourceManager.GetString("settings_DeviceSelector_BTLEDeviceNotSupportedText", resourceCulture);

	internal static string settings_DeviceSelector_BTLEDeviceNotSupportedTitle => ResourceManager.GetString("settings_DeviceSelector_BTLEDeviceNotSupportedTitle", resourceCulture);

	internal static string settings_DeviceSelector_ios_NoBluetoothPermissionText => ResourceManager.GetString("settings_DeviceSelector_ios_NoBluetoothPermissionText", resourceCulture);

	internal static string settings_DeviceSelector_ios_NoBluetoothPermissionTitle => ResourceManager.GetString("settings_DeviceSelector_ios_NoBluetoothPermissionTitle", resourceCulture);

	internal static string settings_DeviceSelector_LocationRequiredForBluetooth => ResourceManager.GetString("settings_DeviceSelector_LocationRequiredForBluetooth", resourceCulture);

	internal static string settings_DeviceSelector_TurnOnBluetooth => ResourceManager.GetString("settings_DeviceSelector_TurnOnBluetooth", resourceCulture);

	internal static string settings_DeviceSelector_WhitelistDeviceWrongBluetoothTypeSelected => ResourceManager.GetString("settings_DeviceSelector_WhitelistDeviceWrongBluetoothTypeSelected", resourceCulture);

	internal static string settings_DroidLocationDevicesExplanation => ResourceManager.GetString("settings_DroidLocationDevicesExplanation", resourceCulture);

	internal static string settings_DroidNearbyDevicesExplanation => ResourceManager.GetString("settings_DroidNearbyDevicesExplanation", resourceCulture);

	internal static string settings_DroidPermissionsExplanation12 => ResourceManager.GetString("settings_DroidPermissionsExplanation12", resourceCulture);

	internal static string settings_DroidTapNextToGrantPermissions => ResourceManager.GetString("settings_DroidTapNextToGrantPermissions", resourceCulture);

	internal static string settings_SettingsMainScreenConfiguration_Reset => ResourceManager.GetString("settings_SettingsMainScreenConfiguration_Reset", resourceCulture);

	internal static string settingsAdapter_BT_MFI_Hint => ResourceManager.GetString("settingsAdapter_BT_MFI_Hint", resourceCulture);

	internal static string settingsAdapter_BTLEDeviceName => ResourceManager.GetString("settingsAdapter_BTLEDeviceName", resourceCulture);

	internal static string settingsAdapter_BTLESelectDevice => ResourceManager.GetString("settingsAdapter_BTLESelectDevice", resourceCulture);

	internal static string settingsAdapter_btnAdvancedElm327 => ResourceManager.GetString("settingsAdapter_btnAdvancedElm327", resourceCulture);

	internal static string settingsAdapter_btnCompatibilityPatches => ResourceManager.GetString("settingsAdapter_btnCompatibilityPatches", resourceCulture);

	internal static string settingsAdapter_btnConnectionGuide => ResourceManager.GetString("settingsAdapter_btnConnectionGuide", resourceCulture);

	internal static string settingsAdapter_btnEcuInit => ResourceManager.GetString("settingsAdapter_btnEcuInit", resourceCulture);

	internal static string settingsAdapter_btnOptimizations => ResourceManager.GetString("settingsAdapter_btnOptimizations", resourceCulture);

	internal static string settingsAdapter_ConnectionType => ResourceManager.GetString("settingsAdapter_ConnectionType", resourceCulture);

	internal static string settingsAdapter_ConnectOnLaunch => ResourceManager.GetString("settingsAdapter_ConnectOnLaunch", resourceCulture);

	internal static string settingsAdapter_DefaultWiFi_Servers => ResourceManager.GetString("settingsAdapter_DefaultWiFi_Servers", resourceCulture);

	internal static string settingsAdapter_droid_BackgroundTroubleshooting => ResourceManager.GetString("settingsAdapter_droid_BackgroundTroubleshooting", resourceCulture);

	internal static string settingsAdapter_droid_StartBackgroundService => ResourceManager.GetString("settingsAdapter_droid_StartBackgroundService", resourceCulture);

	internal static string settingsAdapter_droidBleHint => ResourceManager.GetString("settingsAdapter_droidBleHint", resourceCulture);

	internal static string settingsAdapter_DroidDisplayConnectionStatusInStatusBar => ResourceManager.GetString("settingsAdapter_DroidDisplayConnectionStatusInStatusBar", resourceCulture);

	internal static string settingsAdapter_ELM_Errors => ResourceManager.GetString("settingsAdapter_ELM_Errors", resourceCulture);

	internal static string settingsAdapter_ExportLog => ResourceManager.GetString("settingsAdapter_ExportLog", resourceCulture);

	internal static string settingsAdapter_iosBleHint => ResourceManager.GetString("settingsAdapter_iosBleHint", resourceCulture);

	internal static string settingsAdapter_OpenDashboardOnLaunch => ResourceManager.GetString("settingsAdapter_OpenDashboardOnLaunch", resourceCulture);

	internal static string settingsAdapter_Recomendations => ResourceManager.GetString("settingsAdapter_Recomendations", resourceCulture);

	internal static string settingsAdapter_TapToSelect => ResourceManager.GetString("settingsAdapter_TapToSelect", resourceCulture);

	internal static string settingsAdapter_WiFiPort => ResourceManager.GetString("settingsAdapter_WiFiPort", resourceCulture);

	internal static string settingsAdapter_WiFiServer => ResourceManager.GetString("settingsAdapter_WiFiServer", resourceCulture);

	internal static string settingsAdapter_WiFiTroubleshooting => ResourceManager.GetString("settingsAdapter_WiFiTroubleshooting", resourceCulture);

	internal static string settingsBrandSelector_ApplyProfileQuestion => ResourceManager.GetString("settingsBrandSelector_ApplyProfileQuestion", resourceCulture);

	internal static string settingsBrandSelector_ChooseCarBrand => ResourceManager.GetString("settingsBrandSelector_ChooseCarBrand", resourceCulture);

	internal static string settingsCompatibility_AddNissanConsult3Pids => ResourceManager.GetString("settingsCompatibility_AddNissanConsult3Pids", resourceCulture);

	internal static string settingsCompatibility_coding_ignore_fails => ResourceManager.GetString("settingsCompatibility_coding_ignore_fails", resourceCulture);

	internal static string settingsCompatibility_DaihatsuMode => ResourceManager.GetString("settingsCompatibility_DaihatsuMode", resourceCulture);

	internal static string settingsCompatibility_DaihatsuWarning => ResourceManager.GetString("settingsCompatibility_DaihatsuWarning", resourceCulture);

	internal static string settingsCompatibility_DatasetUploadMaxBlockSize => ResourceManager.GetString("settingsCompatibility_DatasetUploadMaxBlockSize", resourceCulture);

	internal static string settingsCompatibility_FlowControlOverrideMode => ResourceManager.GetString("settingsCompatibility_FlowControlOverrideMode", resourceCulture);

	internal static string settingsCompatibility_FlowControlOverrides_ForceOffFor7Ex => ResourceManager.GetString("settingsCompatibility_FlowControlOverrides_ForceOffFor7Ex", resourceCulture);

	internal static string settingsCompatibility_FlowControlOverrides_ForceOffForAll => ResourceManager.GetString("settingsCompatibility_FlowControlOverrides_ForceOffForAll", resourceCulture);

	internal static string settingsCompatibility_FlowControlOverrides_ForceOnFor7Ex => ResourceManager.GetString("settingsCompatibility_FlowControlOverrides_ForceOnFor7Ex", resourceCulture);

	internal static string settingsCompatibility_FlowControlOverrides_ForceOnForAll => ResourceManager.GetString("settingsCompatibility_FlowControlOverrides_ForceOnForAll", resourceCulture);

	internal static string settingsCompatibility_FlowControlOverrides_Off => ResourceManager.GetString("settingsCompatibility_FlowControlOverrides_Off", resourceCulture);

	internal static string settingsCompatibility_ForceFlowControlCoding => ResourceManager.GetString("settingsCompatibility_ForceFlowControlCoding", resourceCulture);

	internal static string settingsCompatibility_ForceFlowControlReading => ResourceManager.GetString("settingsCompatibility_ForceFlowControlReading", resourceCulture);

	internal static string settingsCompatibility_KWPConcatResponseLines => ResourceManager.GetString("settingsCompatibility_KWPConcatResponseLines", resourceCulture);

	internal static string settingsCompatibility_MUT2 => ResourceManager.GetString("settingsCompatibility_MUT2", resourceCulture);

	internal static string settingsCompatibility_NissanConsult3OpenCloseSession => ResourceManager.GetString("settingsCompatibility_NissanConsult3OpenCloseSession", resourceCulture);

	internal static string settingsCompatibility_PingECUWhenIdle => ResourceManager.GetString("settingsCompatibility_PingECUWhenIdle", resourceCulture);

	internal static string settingsCompatibility_ReplaceATTAWithATCER => ResourceManager.GetString("settingsCompatibility_ReplaceATTAWithATCER", resourceCulture);

	internal static string settingsCompatibility_SendTesterPresentWhileLongUploadTimeVag5f => ResourceManager.GetString("settingsCompatibility_SendTesterPresentWhileLongUploadTimeVag5f", resourceCulture);

	internal static string settingsCompatibility_SendTesterPresentWhileUpload => ResourceManager.GetString("settingsCompatibility_SendTesterPresentWhileUpload", resourceCulture);

	internal static string settingsCompatibility_ServiceOnlyPositiveResponse => ResourceManager.GetString("settingsCompatibility_ServiceOnlyPositiveResponse", resourceCulture);

	internal static string settingsCompatibility_VW_TP_ActiveConnectionTimeout => ResourceManager.GetString("settingsCompatibility_VW_TP_ActiveConnectionTimeout", resourceCulture);

	internal static string settingsCompatibility_VW_TP_ChannelSetupATST => ResourceManager.GetString("settingsCompatibility_VW_TP_ChannelSetupATST", resourceCulture);

	internal static string settingsCompatibility_VW_TP_SendA3Period => ResourceManager.GetString("settingsCompatibility_VW_TP_SendA3Period", resourceCulture);

	internal static string settingsCustomCodingEditor_Title => ResourceManager.GetString("settingsCustomCodingEditor_Title", resourceCulture);

	internal static string SettingsCustomCodingsListPage_Empty => ResourceManager.GetString("SettingsCustomCodingsListPage_Empty", resourceCulture);

	internal static string settingsDashboard_AndroidRecolorStatusBarInDarkTheme => ResourceManager.GetString("settingsDashboard_AndroidRecolorStatusBarInDarkTheme", resourceCulture);

	internal static string settingsDashboard_Animation => ResourceManager.GetString("settingsDashboard_Animation", resourceCulture);

	internal static string settingsDashboard_Appearance => ResourceManager.GetString("settingsDashboard_Appearance", resourceCulture);

	internal static string settingsDashboard_ApplyDashboardThemeDescription => ResourceManager.GetString("settingsDashboard_ApplyDashboardThemeDescription", resourceCulture);

	internal static string settingsDashboard_Backup => ResourceManager.GetString("settingsDashboard_Backup", resourceCulture);

	internal static string settingsDashboard_btnDashReset => ResourceManager.GetString("settingsDashboard_btnDashReset", resourceCulture);

	internal static string settingsDashboard_ChangeNavigationBarColor => ResourceManager.GetString("settingsDashboard_ChangeNavigationBarColor", resourceCulture);

	internal static string settingsDashboard_ChooseDashboardBackgroundImage => ResourceManager.GetString("settingsDashboard_ChooseDashboardBackgroundImage", resourceCulture);

	internal static string settingsDashboard_ChooseTheme => ResourceManager.GetString("settingsDashboard_ChooseTheme", resourceCulture);

	internal static string settingsDashboard_CircularGaugeAnimation => ResourceManager.GetString("settingsDashboard_CircularGaugeAnimation", resourceCulture);

	internal static string settingsDashboard_DashSetItemsToTransparentText => ResourceManager.GetString("settingsDashboard_DashSetItemsToTransparentText", resourceCulture);

	internal static string settingsDashboard_DashSetItemsToTransparentTitle => ResourceManager.GetString("settingsDashboard_DashSetItemsToTransparentTitle", resourceCulture);

	internal static string settingsDashboard_Fullscreen => ResourceManager.GetString("settingsDashboard_Fullscreen", resourceCulture);

	internal static string settingsDashboard_HideTopControls => ResourceManager.GetString("settingsDashboard_HideTopControls", resourceCulture);

	internal static string settingsDashboard_HudMode => ResourceManager.GetString("settingsDashboard_HudMode", resourceCulture);

	internal static string settingsDashboard_RearrangeOnRotation => ResourceManager.GetString("settingsDashboard_RearrangeOnRotation", resourceCulture);

	internal static string settingsDashboard_ResetDashboard_Text => ResourceManager.GetString("settingsDashboard_ResetDashboard_Text", resourceCulture);

	internal static string settingsDashboard_ResetDashboard_Title => ResourceManager.GetString("settingsDashboard_ResetDashboard_Title", resourceCulture);

	internal static string settingsDashboard_ResetDashboardBackgroundImage => ResourceManager.GetString("settingsDashboard_ResetDashboardBackgroundImage", resourceCulture);

	internal static string settingsDashboard_ResetDashboardToDefault => ResourceManager.GetString("settingsDashboard_ResetDashboardToDefault", resourceCulture);

	internal static string settingsDashboard_Restore => ResourceManager.GetString("settingsDashboard_Restore", resourceCulture);

	internal static string settingsDashboard_ThemeCarScanner => ResourceManager.GetString("settingsDashboard_ThemeCarScanner", resourceCulture);

	internal static string settingsDashboard_ThemeDark => ResourceManager.GetString("settingsDashboard_ThemeDark", resourceCulture);

	internal static string settingsDashboard_ThemeLight => ResourceManager.GetString("settingsDashboard_ThemeLight", resourceCulture);

	internal static string settingsEcuInit_AdaptiveTimings => ResourceManager.GetString("settingsEcuInit_AdaptiveTimings", resourceCulture);

	internal static string settingsEcuInit_ATST => ResourceManager.GetString("settingsEcuInit_ATST", resourceCulture);

	internal static string settingsEcuInit_ATST_0 => ResourceManager.GetString("settingsEcuInit_ATST_0", resourceCulture);

	internal static string settingsEcuInit_ATST_16 => ResourceManager.GetString("settingsEcuInit_ATST_16", resourceCulture);

	internal static string settingsEcuInit_ATST_32 => ResourceManager.GetString("settingsEcuInit_ATST_32", resourceCulture);

	internal static string settingsEcuInit_ATST_48 => ResourceManager.GetString("settingsEcuInit_ATST_48", resourceCulture);

	internal static string settingsEcuInit_ATST_64 => ResourceManager.GetString("settingsEcuInit_ATST_64", resourceCulture);

	internal static string settingsEcuInit_ATST_8 => ResourceManager.GetString("settingsEcuInit_ATST_8", resourceCulture);

	internal static string settingsEcuInit_ATST_96 => ResourceManager.GetString("settingsEcuInit_ATST_96", resourceCulture);

	internal static string settingsEcuInit_ATST_OFF => ResourceManager.GetString("settingsEcuInit_ATST_OFF", resourceCulture);

	internal static string settingsEcuInit_CustomHeader => ResourceManager.GetString("settingsEcuInit_CustomHeader", resourceCulture);

	internal static string settingsEcuInit_CustomInitString => ResourceManager.GetString("settingsEcuInit_CustomInitString", resourceCulture);

	internal static string settingsEcuInit_CustomPingPID => ResourceManager.GetString("settingsEcuInit_CustomPingPID", resourceCulture);

	internal static string settingsEcuInit_DecodePositiveResponse => ResourceManager.GetString("settingsEcuInit_DecodePositiveResponse", resourceCulture);

	internal static string settingsEcuInit_ECUProtocol => ResourceManager.GetString("settingsEcuInit_ECUProtocol", resourceCulture);

	internal static string settingsEcuInit_ForceOnlyOneProtocol => ResourceManager.GetString("settingsEcuInit_ForceOnlyOneProtocol", resourceCulture);

	internal static string settingsEcuInit_InitMode => ResourceManager.GetString("settingsEcuInit_InitMode", resourceCulture);

	internal static string settingsEcuInit_InitMode_Custom => ResourceManager.GetString("settingsEcuInit_InitMode_Custom", resourceCulture);

	internal static string settingsEcuInit_InitMode_Default => ResourceManager.GetString("settingsEcuInit_InitMode_Default", resourceCulture);

	internal static string settingsEcuInit_Mode01Prefix => ResourceManager.GetString("settingsEcuInit_Mode01Prefix", resourceCulture);

	internal static string settingsEcuInit_PerformSensorsScanByTesting => ResourceManager.GetString("settingsEcuInit_PerformSensorsScanByTesting", resourceCulture);

	internal static string settingsEcuInit_RequestECUInfo => ResourceManager.GetString("settingsEcuInit_RequestECUInfo", resourceCulture);

	internal static string settingsEcuInit_TesterPresentPID => ResourceManager.GetString("settingsEcuInit_TesterPresentPID", resourceCulture);

	internal static string settingsEcuInit_UseOBD2 => ResourceManager.GetString("settingsEcuInit_UseOBD2", resourceCulture);

	internal static string settingsFuel_AlwaysRecordFuel => ResourceManager.GetString("settingsFuel_AlwaysRecordFuel", resourceCulture);

	internal static string settingsFuel_AlwaysRecordFuelWarning => ResourceManager.GetString("settingsFuel_AlwaysRecordFuelWarning", resourceCulture);

	internal static string settingsFuel_ChooseZeroConsumptionPID => ResourceManager.GetString("settingsFuel_ChooseZeroConsumptionPID", resourceCulture);

	internal static string settingsFuel_CompatibilityPatches => ResourceManager.GetString("settingsFuel_CompatibilityPatches", resourceCulture);

	internal static string settingsFuel_Custom => ResourceManager.GetString("settingsFuel_Custom", resourceCulture);

	internal static string settingsFuel_CustomFuelAF => ResourceManager.GetString("settingsFuel_CustomFuelAF", resourceCulture);

	internal static string settingsFuel_CustomFuelDensity => ResourceManager.GetString("settingsFuel_CustomFuelDensity", resourceCulture);

	internal static string settingsFuel_Cycle_Consumption => ResourceManager.GetString("settingsFuel_Cycle_Consumption", resourceCulture);

	internal static string settingsFuel_DefaultSearchOrder => ResourceManager.GetString("settingsFuel_DefaultSearchOrder", resourceCulture);

	internal static string settingsFuel_DetectZeroConsumption => ResourceManager.GetString("settingsFuel_DetectZeroConsumption", resourceCulture);

	internal static string settingsFuel_Diesel => ResourceManager.GetString("settingsFuel_Diesel", resourceCulture);

	internal static string settingsFuel_EnergyPrice => ResourceManager.GetString("settingsFuel_EnergyPrice", resourceCulture);

	internal static string settingsFuel_EngineDisplacement => ResourceManager.GetString("settingsFuel_EngineDisplacement", resourceCulture);

	internal static string settingsFuel_Ethanol => ResourceManager.GetString("settingsFuel_Ethanol", resourceCulture);

	internal static string settingsFuel_EV => ResourceManager.GetString("settingsFuel_EV", resourceCulture);

	internal static string settingsFuel_FilterRPM300 => ResourceManager.GetString("settingsFuel_FilterRPM300", resourceCulture);

	internal static string settingsFuel_FilterWrongAFValues => ResourceManager.GetString("settingsFuel_FilterWrongAFValues", resourceCulture);

	internal static string settingsFuel_FlexFuelOBDII => ResourceManager.GetString("settingsFuel_FlexFuelOBDII", resourceCulture);

	internal static string settingsFuel_FuelCalibration => ResourceManager.GetString("settingsFuel_FuelCalibration", resourceCulture);

	internal static string settingsFuel_FuelConsumptionMode => ResourceManager.GetString("settingsFuel_FuelConsumptionMode", resourceCulture);

	internal static string settingsFuel_FuelFlowPID => ResourceManager.GetString("settingsFuel_FuelFlowPID", resourceCulture);

	internal static string settingsFuel_FuelPriceG => ResourceManager.GetString("settingsFuel_FuelPriceG", resourceCulture);

	internal static string settingsFuel_FuelPriceL => ResourceManager.GetString("settingsFuel_FuelPriceL", resourceCulture);

	internal static string settingsFuel_FuelRateCalculationScheme => ResourceManager.GetString("settingsFuel_FuelRateCalculationScheme", resourceCulture);

	internal static string settingsFuel_Gasoline => ResourceManager.GetString("settingsFuel_Gasoline", resourceCulture);

	internal static string settingsFuel_HybridCar => ResourceManager.GetString("settingsFuel_HybridCar", resourceCulture);

	internal static string settingsFuel_Injector => ResourceManager.GetString("settingsFuel_Injector", resourceCulture);

	internal static string settingsFuel_InjectorPerformance => ResourceManager.GetString("settingsFuel_InjectorPerformance", resourceCulture);

	internal static string settingsFuel_InvertBatteryPowerSign => ResourceManager.GetString("settingsFuel_InvertBatteryPowerSign", resourceCulture);

	internal static string settingsFuel_LoadABS => ResourceManager.GetString("settingsFuel_LoadABS", resourceCulture);

	internal static string settingsFuel_MAF => ResourceManager.GetString("settingsFuel_MAF", resourceCulture);

	internal static string settingsFuel_MAP => ResourceManager.GetString("settingsFuel_MAP", resourceCulture);

	internal static string settingsFuel_MergeDriveCyclesTime => ResourceManager.GetString("settingsFuel_MergeDriveCyclesTime", resourceCulture);

	internal static string settingsFuel_Methan => ResourceManager.GetString("settingsFuel_Methan", resourceCulture);

	internal static string settingsFuel_Methanol => ResourceManager.GetString("settingsFuel_Methanol", resourceCulture);

	internal static string settingsFuel_NumberOfCylinders => ResourceManager.GetString("settingsFuel_NumberOfCylinders", resourceCulture);

	internal static string settingsFuel_PriceCurrency => ResourceManager.GetString("settingsFuel_PriceCurrency", resourceCulture);

	internal static string settingsFuel_Propan => ResourceManager.GetString("settingsFuel_Propan", resourceCulture);

	internal static string settingsFuel_RecordFuelConsumptionWhenSelected => ResourceManager.GetString("settingsFuel_RecordFuelConsumptionWhenSelected", resourceCulture);

	internal static string settingsFuel_ResetStatsBtn => ResourceManager.GetString("settingsFuel_ResetStatsBtn", resourceCulture);

	internal static string settingsFuel_UseCustomPIDForZeroConsumption => ResourceManager.GetString("settingsFuel_UseCustomPIDForZeroConsumption", resourceCulture);

	internal static string settingsFuel_UseFixedAFR => ResourceManager.GetString("settingsFuel_UseFixedAFR", resourceCulture);

	internal static string settingsFuel_VE1000 => ResourceManager.GetString("settingsFuel_VE1000", resourceCulture);

	internal static string settingsFuel_VE2000 => ResourceManager.GetString("settingsFuel_VE2000", resourceCulture);

	internal static string settingsFuel_VE3000 => ResourceManager.GetString("settingsFuel_VE3000", resourceCulture);

	internal static string settingsFuel_VE4000 => ResourceManager.GetString("settingsFuel_VE4000", resourceCulture);

	internal static string settingsFuel_VE5000 => ResourceManager.GetString("settingsFuel_VE5000", resourceCulture);

	internal static string settingsFuel_VE6000 => ResourceManager.GetString("settingsFuel_VE6000", resourceCulture);

	internal static string settingsFuel_VE7000 => ResourceManager.GetString("settingsFuel_VE7000", resourceCulture);

	internal static string settingsFuel_VehicleFuel => ResourceManager.GetString("settingsFuel_VehicleFuel", resourceCulture);

	internal static string settingsFuel_VolumetricEfficiency => ResourceManager.GetString("settingsFuel_VolumetricEfficiency", resourceCulture);

	internal static string settingsFuel_ZeroConsumptionTreatValue => ResourceManager.GetString("settingsFuel_ZeroConsumptionTreatValue", resourceCulture);

	internal static string settingsInfo_AllowBackgroudUpdates => ResourceManager.GetString("settingsInfo_AllowBackgroudUpdates", resourceCulture);

	internal static string settingsInfo_Build => ResourceManager.GetString("settingsInfo_Build", resourceCulture);

	internal static string settingsInfo_dataDeletionBtn => ResourceManager.GetString("settingsInfo_dataDeletionBtn", resourceCulture);

	internal static string settingsInfo_GDPR_ChangeAdsSettings => ResourceManager.GetString("settingsInfo_GDPR_ChangeAdsSettings", resourceCulture);

	internal static string settingsInfo_PrivacyPolicy => ResourceManager.GetString("settingsInfo_PrivacyPolicy", resourceCulture);

	internal static string settingsInfo_ProfilesDBVersion => ResourceManager.GetString("settingsInfo_ProfilesDBVersion", resourceCulture);

	internal static string settingsInfo_ShowExperimentalFeatures => ResourceManager.GetString("settingsInfo_ShowExperimentalFeatures", resourceCulture);

	internal static string settingsInfo_TermsOfUse => ResourceManager.GetString("settingsInfo_TermsOfUse", resourceCulture);

	internal static string settingsInfo_Version => ResourceManager.GetString("settingsInfo_Version", resourceCulture);

	internal static string settingsInterface_AllSensors_UpdateOnlyVisible => ResourceManager.GetString("settingsInterface_AllSensors_UpdateOnlyVisible", resourceCulture);

	internal static string settingsInterface_AllSensorsUpdateAllSensors => ResourceManager.GetString("settingsInterface_AllSensorsUpdateAllSensors", resourceCulture);

	internal static string settingsInterface_CarPlayMaxNumberOfItemsOnScreen => ResourceManager.GetString("settingsInterface_CarPlayMaxNumberOfItemsOnScreen", resourceCulture);

	internal static string settingsInterface_CarPlayMaxNumberOfItemsOnScreen_Description => ResourceManager.GetString("settingsInterface_CarPlayMaxNumberOfItemsOnScreen_Description", resourceCulture);

	internal static string settingsInterface_CarPlayRefreshInterval => ResourceManager.GetString("settingsInterface_CarPlayRefreshInterval", resourceCulture);

	internal static string settingsInterface_ChartMinMax => ResourceManager.GetString("settingsInterface_ChartMinMax", resourceCulture);

	internal static string settingsInterface_ChartMinMax_AllValues => ResourceManager.GetString("settingsInterface_ChartMinMax_AllValues", resourceCulture);

	internal static string settingsInterface_ChartMinMax_VisibleValues => ResourceManager.GetString("settingsInterface_ChartMinMax_VisibleValues", resourceCulture);

	internal static string settingsInterface_ChartRenderingSafeMode => ResourceManager.GetString("settingsInterface_ChartRenderingSafeMode", resourceCulture);

	internal static string settingsInterface_ChartsMode => ResourceManager.GetString("settingsInterface_ChartsMode", resourceCulture);

	internal static string settingsInterface_ChartsMode_Ask => ResourceManager.GetString("settingsInterface_ChartsMode_Ask", resourceCulture);

	internal static string settingsInterface_ChartsMode_Combined => ResourceManager.GetString("settingsInterface_ChartsMode_Combined", resourceCulture);

	internal static string settingsInterface_ChartsMode_Separate => ResourceManager.GetString("settingsInterface_ChartsMode_Separate", resourceCulture);

	internal static string settingsInterface_ChartStyle => ResourceManager.GetString("settingsInterface_ChartStyle", resourceCulture);

	internal static string settingsInterface_ChartStyle_Area => ResourceManager.GetString("settingsInterface_ChartStyle_Area", resourceCulture);

	internal static string settingsInterface_ChartStyle_FastLine => ResourceManager.GetString("settingsInterface_ChartStyle_FastLine", resourceCulture);

	internal static string settingsInterface_ChartStyle_Spline => ResourceManager.GetString("settingsInterface_ChartStyle_Spline", resourceCulture);

	internal static string settingsInterface_ChartStyle_SplineArea => ResourceManager.GetString("settingsInterface_ChartStyle_SplineArea", resourceCulture);

	internal static string settingsInterface_ChartVisibleTime => ResourceManager.GetString("settingsInterface_ChartVisibleTime", resourceCulture);

	internal static string settingsInterface_Common => ResourceManager.GetString("settingsInterface_Common", resourceCulture);

	internal static string settingsInterface_DataRecordLineSplitterTime => ResourceManager.GetString("settingsInterface_DataRecordLineSplitterTime", resourceCulture);

	internal static string settingsInterface_DisplayMinMax => ResourceManager.GetString("settingsInterface_DisplayMinMax", resourceCulture);

	internal static string settingsInterface_FontSize => ResourceManager.GetString("settingsInterface_FontSize", resourceCulture);

	internal static string settingsInterface_Language => ResourceManager.GetString("settingsInterface_Language", resourceCulture);

	internal static string settingsInterface_LiveDataListPageUpdateOnlyVisible => ResourceManager.GetString("settingsInterface_LiveDataListPageUpdateOnlyVisible", resourceCulture);

	internal static string settingsInterface_MainScreenConfig => ResourceManager.GetString("settingsInterface_MainScreenConfig", resourceCulture);

	internal static string settingsInterface_MultiChart_PauseRequests => ResourceManager.GetString("settingsInterface_MultiChart_PauseRequests", resourceCulture);

	internal static string settingsInterface_PIDSelectorType => ResourceManager.GetString("settingsInterface_PIDSelectorType", resourceCulture);

	internal static string settingsInterface_PIDSelectorWithoutValuePreview => ResourceManager.GetString("settingsInterface_PIDSelectorWithoutValuePreview", resourceCulture);

	internal static string settingsInterface_PIDSelectorWithValuePreview => ResourceManager.GetString("settingsInterface_PIDSelectorWithValuePreview", resourceCulture);

	internal static string settingsInterface_ShowAverageOnChart => ResourceManager.GetString("settingsInterface_ShowAverageOnChart", resourceCulture);

	internal static string settingsInterface_ShowConnectionStatusOverlay => ResourceManager.GetString("settingsInterface_ShowConnectionStatusOverlay", resourceCulture);

	internal static string settingsInterface_ShowPing => ResourceManager.GetString("settingsInterface_ShowPing", resourceCulture);

	internal static string settingsInterface_Theme => ResourceManager.GetString("settingsInterface_Theme", resourceCulture);

	internal static string settingsInterface_Theme_Auto => ResourceManager.GetString("settingsInterface_Theme_Auto", resourceCulture);

	internal static string settingsInterface_Theme_Dark => ResourceManager.GetString("settingsInterface_Theme_Dark", resourceCulture);

	internal static string settingsInterface_Theme_Light => ResourceManager.GetString("settingsInterface_Theme_Light", resourceCulture);

	internal static string settingsOptimizations_ATCommandStateOptimization => ResourceManager.GetString("settingsOptimizations_ATCommandStateOptimization", resourceCulture);

	internal static string settingsOptimizations_AutomaticReoptimization => ResourceManager.GetString("settingsOptimizations_AutomaticReoptimization", resourceCulture);

	internal static string settingsOptimizations_btnForceMode22Learning => ResourceManager.GetString("settingsOptimizations_btnForceMode22Learning", resourceCulture);

	internal static string settingsOptimizations_CANOptimization => ResourceManager.GetString("settingsOptimizations_CANOptimization", resourceCulture);

	internal static string settingsOptimizations_CANOptimizeMaxInRequest => ResourceManager.GetString("settingsOptimizations_CANOptimizeMaxInRequest", resourceCulture);

	internal static string settingsOptimizations_CANOptimizeMode22 => ResourceManager.GetString("settingsOptimizations_CANOptimizeMode22", resourceCulture);

	internal static string settingsOptimizations_CANOptimizeMode22SelfLearningMode => ResourceManager.GetString("settingsOptimizations_CANOptimizeMode22SelfLearningMode", resourceCulture);

	internal static string settingsOptimizations_CANRequestSegmentationSTNLevel => ResourceManager.GetString("settingsOptimizations_CANRequestSegmentationSTNLevel", resourceCulture);

	internal static string settingsOptimizations_ConnectFirst_Title => ResourceManager.GetString("settingsOptimizations_ConnectFirst_Title", resourceCulture);

	internal static string settingsOptimizations_ExpectedResponseCountOptimization => ResourceManager.GetString("settingsOptimizations_ExpectedResponseCountOptimization", resourceCulture);

	internal static string settingsOptimizations_ExpectedResponseCountOptimizationAlways1ForKWPMode01 => ResourceManager.GetString("settingsOptimizations_ExpectedResponseCountOptimizationAlways1ForKWPMode01", resourceCulture);

	internal static string settingsRoot_Adapter => ResourceManager.GetString("settingsRoot_Adapter", resourceCulture);

	internal static string settingsRoot_BackupTitle => ResourceManager.GetString("settingsRoot_BackupTitle", resourceCulture);

	internal static string settingsRoot_Buy => ResourceManager.GetString("settingsRoot_Buy", resourceCulture);

	internal static string settingsRoot_ConnectionProfile => ResourceManager.GetString("settingsRoot_ConnectionProfile", resourceCulture);

	internal static string settingsRoot_ContactDeveloper => ResourceManager.GetString("settingsRoot_ContactDeveloper", resourceCulture);

	internal static string settingsRoot_CustomCodings => ResourceManager.GetString("settingsRoot_CustomCodings", resourceCulture);

	internal static string settingsRoot_Dashboard => ResourceManager.GetString("settingsRoot_Dashboard", resourceCulture);

	internal static string settingsRoot_FuelConsumption => ResourceManager.GetString("settingsRoot_FuelConsumption", resourceCulture);

	internal static string settingsRoot_Info => ResourceManager.GetString("settingsRoot_Info", resourceCulture);

	internal static string settingsRoot_Interface => ResourceManager.GetString("settingsRoot_Interface", resourceCulture);

	internal static string settingsRoot_ManageSubscriptions => ResourceManager.GetString("settingsRoot_ManageSubscriptions", resourceCulture);

	internal static string settingsRoot_Rate => ResourceManager.GetString("settingsRoot_Rate", resourceCulture);

	internal static string settingsRoot_Sensors => ResourceManager.GetString("settingsRoot_Sensors", resourceCulture);

	internal static string settingsRoot_Terminal => ResourceManager.GetString("settingsRoot_Terminal", resourceCulture);

	internal static string settingsRoot_Units => ResourceManager.GetString("settingsRoot_Units", resourceCulture);

	internal static string settingsRoot_VehicleOptions => ResourceManager.GetString("settingsRoot_VehicleOptions", resourceCulture);

	internal static string settingsSensors_Custom => ResourceManager.GetString("settingsSensors_Custom", resourceCulture);

	internal static string settingsSensors_Disable => ResourceManager.GetString("settingsSensors_Disable", resourceCulture);

	internal static string settingsSensors_Enable => ResourceManager.GetString("settingsSensors_Enable", resourceCulture);

	internal static string settingsSensors_EnableAllSensors => ResourceManager.GetString("settingsSensors_EnableAllSensors", resourceCulture);

	internal static string settingsSensors_ProfileActive => ResourceManager.GetString("settingsSensors_ProfileActive", resourceCulture);

	internal static string settingsSensors_ProfileAll => ResourceManager.GetString("settingsSensors_ProfileAll", resourceCulture);

	internal static string settingsSensors_ProfileDisabled => ResourceManager.GetString("settingsSensors_ProfileDisabled", resourceCulture);

	internal static string settingsSensors_ResetRoles => ResourceManager.GetString("settingsSensors_ResetRoles", resourceCulture);

	internal static string settingsSensors_ResetRolesQuestion => ResourceManager.GetString("settingsSensors_ResetRolesQuestion", resourceCulture);

	internal static string settingsSensors_Sensors_OBDII => ResourceManager.GetString("settingsSensors_Sensors_OBDII", resourceCulture);

	internal static string settingsSensors_Supported => ResourceManager.GetString("settingsSensors_Supported", resourceCulture);

	internal static string settingsSensors_TestSupported => ResourceManager.GetString("settingsSensors_TestSupported", resourceCulture);

	internal static string settingsSensors_WithPriority => ResourceManager.GetString("settingsSensors_WithPriority", resourceCulture);

	internal static string settingsSensors_WithRole => ResourceManager.GetString("settingsSensors_WithRole", resourceCulture);

	internal static string settingsUnits_AccelerationUnits => ResourceManager.GetString("settingsUnits_AccelerationUnits", resourceCulture);

	internal static string settingsUnits_FlowUnits => ResourceManager.GetString("settingsUnits_FlowUnits", resourceCulture);

	internal static string settingsUnits_FlowUnits_gsec => ResourceManager.GetString("settingsUnits_FlowUnits_gsec", resourceCulture);

	internal static string settingsUnits_FlowUnits_kgh => ResourceManager.GetString("settingsUnits_FlowUnits_kgh", resourceCulture);

	internal static string settingsUnits_Gallons => ResourceManager.GetString("settingsUnits_Gallons", resourceCulture);

	internal static string settingsUnits_KM => ResourceManager.GetString("settingsUnits_KM", resourceCulture);

	internal static string settingsUnits_Liters => ResourceManager.GetString("settingsUnits_Liters", resourceCulture);

	internal static string settingsUnits_MILES => ResourceManager.GetString("settingsUnits_MILES", resourceCulture);

	internal static string settingsUnits_PowerUnits => ResourceManager.GetString("settingsUnits_PowerUnits", resourceCulture);

	internal static string settingsUnits_PressureUnits => ResourceManager.GetString("settingsUnits_PressureUnits", resourceCulture);

	internal static string settingsUnits_PressureUnits_kpa => ResourceManager.GetString("settingsUnits_PressureUnits_kpa", resourceCulture);

	internal static string settingsUnits_PressureUnits_psi => ResourceManager.GetString("settingsUnits_PressureUnits_psi", resourceCulture);

	internal static string settingsUnits_SpeedDistanceTemperatureVolume => ResourceManager.GetString("settingsUnits_SpeedDistanceTemperatureVolume", resourceCulture);

	internal static string settingsUnits_TemperatureUnits => ResourceManager.GetString("settingsUnits_TemperatureUnits", resourceCulture);

	internal static string settingsUnits_TemperatureUnits_C => ResourceManager.GetString("settingsUnits_TemperatureUnits_C", resourceCulture);

	internal static string settingsUnits_TemperatureUnits_F => ResourceManager.GetString("settingsUnits_TemperatureUnits_F", resourceCulture);

	internal static string settingsUnits_TorqueUnits => ResourceManager.GetString("settingsUnits_TorqueUnits", resourceCulture);

	internal static string settingsUnits_UnitsForFuel => ResourceManager.GetString("settingsUnits_UnitsForFuel", resourceCulture);

	internal static string settingsUnits_UnitsForFuel_kmL => ResourceManager.GetString("settingsUnits_UnitsForFuel_kmL", resourceCulture);

	internal static string settingsUnits_UnitsForFuel_L100km => ResourceManager.GetString("settingsUnits_UnitsForFuel_L100km", resourceCulture);

	internal static string settingsUnits_UnitsForFuel_MPG => ResourceManager.GetString("settingsUnits_UnitsForFuel_MPG", resourceCulture);

	internal static string settingsUnits_USGallonSelector => ResourceManager.GetString("settingsUnits_USGallonSelector", resourceCulture);

	internal static string settingsUnits_USGallonSelector_Imperial => ResourceManager.GetString("settingsUnits_USGallonSelector_Imperial", resourceCulture);

	internal static string settingsUnits_USGallonSelector_US => ResourceManager.GetString("settingsUnits_USGallonSelector_US", resourceCulture);

	internal static string settingsUnits_Volume => ResourceManager.GetString("settingsUnits_Volume", resourceCulture);

	internal static string settingsVehicleOptions_AFR_RawValue => ResourceManager.GetString("settingsVehicleOptions_AFR_RawValue", resourceCulture);

	internal static string settingsVehicleOptions_AFR_Stoichiometric => ResourceManager.GetString("settingsVehicleOptions_AFR_Stoichiometric", resourceCulture);

	internal static string settingsVehicleOptions_AutoSpeedCalibration => ResourceManager.GetString("settingsVehicleOptions_AutoSpeedCalibration", resourceCulture);

	internal static string settingsVehicleOptions_CancelAutoSpeedCalibration => ResourceManager.GetString("settingsVehicleOptions_CancelAutoSpeedCalibration", resourceCulture);

	internal static string settingsVehicleOptions_DisplayAFR => ResourceManager.GetString("settingsVehicleOptions_DisplayAFR", resourceCulture);

	internal static string settingsVehicleOptions_FramesToCalculateAcceleration => ResourceManager.GetString("settingsVehicleOptions_FramesToCalculateAcceleration", resourceCulture);

	internal static string settingsVehicleOptions_FuelTankCapacity => ResourceManager.GetString("settingsVehicleOptions_FuelTankCapacity", resourceCulture);

	internal static string settingsVehicleOptions_GPSPermissionStatus => ResourceManager.GetString("settingsVehicleOptions_GPSPermissionStatus", resourceCulture);

	internal static string settingsVehicleOptions_HideDTCWithUncomplitedTests => ResourceManager.GetString("settingsVehicleOptions_HideDTCWithUncomplitedTests", resourceCulture);

	internal static string settingsVehicleOptions_IgnoreSupportedFlagForPIDs0166_0183 => ResourceManager.GetString("settingsVehicleOptions_IgnoreSupportedFlagForPIDs0166_0183", resourceCulture);

	internal static string settingsVehicleOptions_RecordGPS => ResourceManager.GetString("settingsVehicleOptions_RecordGPS", resourceCulture);

	internal static string settingsVehicleOptions_RPMScaling => ResourceManager.GetString("settingsVehicleOptions_RPMScaling", resourceCulture);

	internal static string settingsVehicleOptions_SelectBoostCalculationMethod => ResourceManager.GetString("settingsVehicleOptions_SelectBoostCalculationMethod", resourceCulture);

	internal static string settingsVehicleOptions_SkipArchiveDTC => ResourceManager.GetString("settingsVehicleOptions_SkipArchiveDTC", resourceCulture);

	internal static string settingsVehicleOptions_SkipHeadersDTC => ResourceManager.GetString("settingsVehicleOptions_SkipHeadersDTC", resourceCulture);

	internal static string settingsVehicleOptions_SpeedCorrectionFactor => ResourceManager.GetString("settingsVehicleOptions_SpeedCorrectionFactor", resourceCulture);

	internal static string settingsVehicleOptions_SpeedPidLength => ResourceManager.GetString("settingsVehicleOptions_SpeedPidLength", resourceCulture);

	internal static string settingsVehicleOptions_UseGPS => ResourceManager.GetString("settingsVehicleOptions_UseGPS", resourceCulture);

	internal static string settingsVehicleOptions_VWTPOpenSessionForDTC => ResourceManager.GetString("settingsVehicleOptions_VWTPOpenSessionForDTC", resourceCulture);

	internal static string SpeedTest_AccelerationTime => ResourceManager.GetString("SpeedTest_AccelerationTime", resourceCulture);

	internal static string SpeedTest_AccelerationTimeItem => ResourceManager.GetString("SpeedTest_AccelerationTimeItem", resourceCulture);

	internal static string SpeedTest_BrakeDistance => ResourceManager.GetString("SpeedTest_BrakeDistance", resourceCulture);

	internal static string SpeedTest_BrakeDistanceItem => ResourceManager.GetString("SpeedTest_BrakeDistanceItem", resourceCulture);

	internal static string SpeedTest_BrakeTime => ResourceManager.GetString("SpeedTest_BrakeTime", resourceCulture);

	internal static string SpeedTest_BrakeTimeItem => ResourceManager.GetString("SpeedTest_BrakeTimeItem", resourceCulture);

	internal static string SpeedTest_NewSpeedTest => ResourceManager.GetString("SpeedTest_NewSpeedTest", resourceCulture);

	internal static string SpeedTest_SpeedFrom => ResourceManager.GetString("SpeedTest_SpeedFrom", resourceCulture);

	internal static string SpeedTest_SpeedTo => ResourceManager.GetString("SpeedTest_SpeedTo", resourceCulture);

	internal static string SpeedTest_TestType => ResourceManager.GetString("SpeedTest_TestType", resourceCulture);

	internal static string terminal_ConnectToELMOnlyText => ResourceManager.GetString("terminal_ConnectToELMOnlyText", resourceCulture);

	internal static string terminal_ConnectToELMOnlyTitle => ResourceManager.GetString("terminal_ConnectToELMOnlyTitle", resourceCulture);

	internal static string terminal_Send => ResourceManager.GetString("terminal_Send", resourceCulture);

	internal static string test_Available => ResourceManager.GetString("test_Available", resourceCulture);

	internal static string test_Completed => ResourceManager.GetString("test_Completed", resourceCulture);

	internal static string test_NotAvailable => ResourceManager.GetString("test_NotAvailable", resourceCulture);

	internal static string test_NotCompleted => ResourceManager.GetString("test_NotCompleted", resourceCulture);

	internal static string TripsPage_180Days => ResourceManager.GetString("TripsPage_180Days", resourceCulture);

	internal static string TripsPage_30Days => ResourceManager.GetString("TripsPage_30Days", resourceCulture);

	internal static string TripsPage_365Days => ResourceManager.GetString("TripsPage_365Days", resourceCulture);

	internal static string TripsPage_7Days => ResourceManager.GetString("TripsPage_7Days", resourceCulture);

	internal static string TripsPage_90Days => ResourceManager.GetString("TripsPage_90Days", resourceCulture);

	internal static string TripsPage_AllTime => ResourceManager.GetString("TripsPage_AllTime", resourceCulture);

	internal static string TripsPage_AvgSpeed => ResourceManager.GetString("TripsPage_AvgSpeed", resourceCulture);

	internal static string TripsPage_ChartModes_AvgSpeed_Costs => ResourceManager.GetString("TripsPage_ChartModes_AvgSpeed_Costs", resourceCulture);

	internal static string TripsPage_ChartModes_AvgSpeed_FuelEnergy => ResourceManager.GetString("TripsPage_ChartModes_AvgSpeed_FuelEnergy", resourceCulture);

	internal static string TripsPage_ChartModes_Distance_AvgSpeed => ResourceManager.GetString("TripsPage_ChartModes_Distance_AvgSpeed", resourceCulture);

	internal static string TripsPage_ChartModes_Distance_Costs => ResourceManager.GetString("TripsPage_ChartModes_Distance_Costs", resourceCulture);

	internal static string TripsPage_ChartModes_Distance_FuelEnergy => ResourceManager.GetString("TripsPage_ChartModes_Distance_FuelEnergy", resourceCulture);

	internal static string TripsPage_ChartModes_Distance_ICE_EV_Combined => ResourceManager.GetString("TripsPage_ChartModes_Distance_ICE_EV_Combined", resourceCulture);

	internal static string TripsPage_Consumption => ResourceManager.GetString("TripsPage_Consumption", resourceCulture);

	internal static string TripsPage_Costs_EV => ResourceManager.GetString("TripsPage_Costs_EV", resourceCulture);

	internal static string TripsPage_Costs_Fuel => ResourceManager.GetString("TripsPage_Costs_Fuel", resourceCulture);

	internal static string TripsPage_CostsFE => ResourceManager.GetString("TripsPage_CostsFE", resourceCulture);

	internal static string TripsPage_CustomDays => ResourceManager.GetString("TripsPage_CustomDays", resourceCulture);

	internal static string TripsPage_CustomPeriodFinish => ResourceManager.GetString("TripsPage_CustomPeriodFinish", resourceCulture);

	internal static string TripsPage_CustomPeriodStart => ResourceManager.GetString("TripsPage_CustomPeriodStart", resourceCulture);

	internal static string TripsPage_Distance => ResourceManager.GetString("TripsPage_Distance", resourceCulture);

	internal static string TripsPage_DistanceEV => ResourceManager.GetString("TripsPage_DistanceEV", resourceCulture);

	internal static string TripsPage_DistanceHybrid => ResourceManager.GetString("TripsPage_DistanceHybrid", resourceCulture);

	internal static string TripsPage_DistanceICE => ResourceManager.GetString("TripsPage_DistanceICE", resourceCulture);

	internal static string TripsPage_DistanceUnknown => ResourceManager.GetString("TripsPage_DistanceUnknown", resourceCulture);

	internal static string TripsPage_DrivingTime => ResourceManager.GetString("TripsPage_DrivingTime", resourceCulture);

	internal static string TripsPage_EnergyUsed => ResourceManager.GetString("TripsPage_EnergyUsed", resourceCulture);

	internal static string TripsPage_FuelUsed => ResourceManager.GetString("TripsPage_FuelUsed", resourceCulture);

	internal static string TripsPage_StandingTime => ResourceManager.GetString("TripsPage_StandingTime", resourceCulture);

	internal static string TripsPage_ThisMonth => ResourceManager.GetString("TripsPage_ThisMonth", resourceCulture);

	internal static string TripsPage_ThisWeek => ResourceManager.GetString("TripsPage_ThisWeek", resourceCulture);

	internal static string TripsPage_ThisYear => ResourceManager.GetString("TripsPage_ThisYear", resourceCulture);

	internal static string TripsPage_Today => ResourceManager.GetString("TripsPage_Today", resourceCulture);

	internal static string TripsPage_TotalTime => ResourceManager.GetString("TripsPage_TotalTime", resourceCulture);

	internal static string TripsPage_Yesterday => ResourceManager.GetString("TripsPage_Yesterday", resourceCulture);

	internal static string welcome_AGREE => ResourceManager.GetString("welcome_AGREE", resourceCulture);

	internal static string welcome_CarScanner => ResourceManager.GetString("welcome_CarScanner", resourceCulture);

	internal static string welcome_ChooseConnectionProfileFirst_Text => ResourceManager.GetString("welcome_ChooseConnectionProfileFirst_Text", resourceCulture);

	internal static string welcome_ChooseConnectionProfileFirst_Title => ResourceManager.GetString("welcome_ChooseConnectionProfileFirst_Title", resourceCulture);

	internal static string welcome_ChooseLanguage => ResourceManager.GetString("welcome_ChooseLanguage", resourceCulture);

	internal static string welcome_ConnectionProfileExplanation => ResourceManager.GetString("welcome_ConnectionProfileExplanation", resourceCulture);

	internal static string welcome_DISAGREE => ResourceManager.GetString("welcome_DISAGREE", resourceCulture);

	internal static string welcome_droid_OBDADAPTER => ResourceManager.GetString("welcome_droid_OBDADAPTER", resourceCulture);

	internal static string welcome_EULA => ResourceManager.GetString("welcome_EULA", resourceCulture);

	internal static string welcome_GDPR_ChangeAdsSettings => ResourceManager.GetString("welcome_GDPR_ChangeAdsSettings", resourceCulture);

	internal static string welcome_GDPR_Consent_Text => ResourceManager.GetString("welcome_GDPR_Consent_Text", resourceCulture);

	internal static string welcome_GDPR_NonPersonalizedAds => ResourceManager.GetString("welcome_GDPR_NonPersonalizedAds", resourceCulture);

	internal static string welcome_GDPR_PersonalizedAds => ResourceManager.GetString("welcome_GDPR_PersonalizedAds", resourceCulture);

	internal static string welcome_ios_OBDADAPTER => ResourceManager.GetString("welcome_ios_OBDADAPTER", resourceCulture);

	internal static string welcome_Privacy => ResourceManager.GetString("welcome_Privacy", resourceCulture);

	internal static string welcome_ReadMoreAtCarscannerInfo => ResourceManager.GetString("welcome_ReadMoreAtCarscannerInfo", resourceCulture);

	internal static string welcome_TapToSelectConnectionProfile => ResourceManager.GetString("welcome_TapToSelectConnectionProfile", resourceCulture);

	internal Resources()
	{
	}
}
