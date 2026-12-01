using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.Haval;

internal class DelphiInjectorCoding : CustomizableCodingTemplate
{
	private int InjectorNumber;

	public DelphiInjectorCoding(int number, string readAddress, string writeAddress)
	{
		Name = "4D20 Delphi Injector code #" + number;
		Description = "WARNING! Not tested! Use at your own risk!";
		Translations.Add(new TranslationItem("ru", "4D20 Delphi Код форсунки " + number, "ВНИМАНИЕ! Не проверено! Используйте на свой страх и риск!"));
		ReadModeAndAddress = readAddress;
		WriteModeAndAddress = writeAddress;
		MakeChangesToInitialData = true;
		Protocol = "6";
		ATST = "32";
		RequestHeader = "7E0";
		ResponseHeader = "7E8";
		ValueType = AdaptationValueTypes.InputTextType;
		PreWriteCommands = "2701;2702";
		OpenSessionCommand = "1003";
		InjectorNumber = number;
		PasswordVisible = false;
		Group = CodingGroup.EngineAndPowertrain;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		string value = (string.IsNullOrEmpty(Protocol) ? "" : ("ATSP" + Protocol + ";"));
		string value2 = ((RequestHeader.Length == 8) ? ("ATCP" + RequestHeader.Substring(0, 2) + ";") : "");
		if (string.IsNullOrEmpty(ExtendedAddress))
		{
			BeforeCommands = $"{value}{value2}ATFCSH{RequestHeader};ATFCSD300000;ATFCSM0;ATAL;ATCRA{ResponseHeader};ATST{ATST}";
			AfterCommands = $"ATFCSM0;ATD;ATSP{SharedSettings.Current.ProtocolNumber};ATE0;ATH1;ATS0;ATSTDEF";
		}
		else
		{
			BeforeCommands = $"{value}{value2}ATFCSH{RequestHeader};ATFCSD300000;ATFCSM0;ATAL;ATCRA{ResponseHeader};ATCEA{ExtendedAddress};ATTA{ExtendedAddress};ATST{ATST}";
			AfterCommands = $"ATFCSM0;ATD;ATSP{SharedSettings.Current.ProtocolNumber};ATE0;ATH1;ATS0;ATSTDEF";
		}
		if (SharedSettings.Current.ShowExperimental && App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && (Protocol == "" || Protocol == "6"))
		{
			if (string.IsNullOrEmpty(ExtendedAddress))
			{
				AfterCommands = "ATFCSM0;ATCAF1;ATAR;ATSTDEF";
			}
			else
			{
				AfterCommands = "ATFCSM0;ATCAF1;ATAR;ATCEA;ATSTDEF";
			}
		}
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[]? originalData = null, bool skipIfTheSameData = false)
	{
		if (value.Length != 20)
		{
			return CodingRequestResult.WrongInputValue;
		}
		byte[] bytes = DelphiC3iCodeConverter.CodeToBytes(value);
		string checked_value = BitHelpers.ByteArrayToHexString(bytes);
		if (MakeChangesToInitialData && originalData == null)
		{
			progress?.Report(Translate.GetString("coding_progress_RequestingOriginalData"));
			Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData("");
			if (tuple.Item2 != CodingRequestResult.Success)
			{
				return tuple.Item2;
			}
			originalData = tuple.Item1;
		}
		if (skipIfTheSameData && MakeChangesToInitialData && originalData != null && ArrayHelpers.ArrayEquals(BitHelpers.ConvertHexToBytesX(checked_value), originalData))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Protocol", Protocol);
			dictionary.Add("ExtendedAddress", ExtendedAddress);
			dictionary.Add("TesterAddress", TesterAddress);
			CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingLogItem.CodingTypes.CustomizableCodingTemplate, WriteModeAndAddress, BitHelpers.ByteArrayToHexString(originalData), checked_value, password, RequestHeader, ResponseHeader, OpenSessionCommand, PreWriteCommands, PostWriteCommands, ATST, dictionary, PreReadCommands);
			return CodingRequestResult.Success;
		}
		return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, checked_value);
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(ReadModeAndAddress))
		{
			return CodingRequestResult.Success;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = CustomizableCodingTemplate.CodingRequestResultToString(item);
			return item;
		}
		if (item2.Length == 21)
		{
			byte[] array = new byte[item2.Length - 1];
			Array.Copy(item2, 1, array, 0, array.Length);
			CurrentState = DelphiC3iCodeConverter.BytesToCode(array);
			return CodingRequestResult.Success;
		}
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		return CodingRequestResult.InitialDataIncorrect;
	}
}
