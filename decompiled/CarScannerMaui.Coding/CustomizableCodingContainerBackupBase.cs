using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding;

internal class CustomizableCodingContainerBackupBase : CustomizableCodingTemplate
{
	public override AdaptationValueTypes ValueType
	{
		get
		{
			return AdaptationValueTypes.OptionType;
		}
		set
		{
			base.ValueType = value;
		}
	}

	public CustomizableCodingContainerBackupBase()
	{
		Options.Add(new MQBAdaptationOption("CREATE BACKUP", ""));
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[]? originalData = null, bool skipIfTheSameData = false)
	{
		var (bytes, codingRequestResult2) = await GetCurrentStateRawData(password);
		if (codingRequestResult2 == CodingRequestResult.Success)
		{
			CodingLogItem.RecordToLog(dict: new Dictionary<string, string>
			{
				{ "Protocol", Protocol },
				{ "ExtendedAddress", ExtendedAddress },
				{ "TesterAddress", TesterAddress }
			}, Title: Name, UserFriendlyValue: UserFriendlyValue, Type: CodingLogItem.CodingTypes.CustomizableCodingTemplate, Address: WriteModeAndAddress, OldData: BitHelpers.ByteArrayToHexString(bytes), NewData: BitHelpers.ByteArrayToHexString(bytes), Password: password, RequestHeader: RequestHeader, ResponseHeader: ResponseHeader, openSessionCommand: OpenSessionCommand, preWriteCommands: PreWriteCommands, afterWriteCommands: PostWriteCommands, atst: ATST, preReadCommands: PreReadCommands);
		}
		return codingRequestResult2;
	}
}
