using System;
using System.Threading.Tasks;

namespace CarScannerMaui.Coding.DB.MQB;

internal class SFDActivationWriteToken : CustomizableCodingTemplate
{
	public SFDActivationWriteToken(string title, string requestHeader, string responseHeader, string protocol)
	{
		Group = CodingGroup.SFD;
		Name = title;
		PreWriteCommands = "22F199;22F198;22F1A5;2EF199;2EF198";
		Protocol = protocol;
		OpenSessionCommand = "1003";
		RequestHeader = requestHeader;
		ResponseHeader = responseHeader;
		ReadModeAndAddress = "220174";
		WriteModeAndAddress = "3101C004";
		ValueType = AdaptationValueTypes.InputTextType;
		MakeChangesToInitialData = false;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = CustomizableCodingTemplate.CodingRequestResultToString(item);
			return item;
		}
		if (item2 == null || item2.Length < 4)
		{
			item = CodingRequestResult.UnknownError;
			CurrentState = CustomizableCodingTemplate.CodingRequestResultToString(item);
			return item;
		}
		if (item2[3] == 0)
		{
			CurrentState = "No activation active";
		}
		else
		{
			CurrentState = $"Activation time left: {item2[3]} min";
		}
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, value);
	}
}
