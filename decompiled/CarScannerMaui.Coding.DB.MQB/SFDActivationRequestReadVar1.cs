using System;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace CarScannerMaui.Coding.DB.MQB;

internal class SFDActivationRequestReadVar1 : CustomizableCodingTemplate
{
	public SFDActivationRequestReadVar1(string title, string requestHeader, string responseHeader, string protocol)
	{
		Group = CodingGroup.SFD;
		Name = title;
		PreReadCommands = "22F199;22F198;22F1A5;2EF199;2EF198";
		Protocol = protocol;
		OpenSessionCommand = "1003";
		RequestHeader = requestHeader;
		ResponseHeader = responseHeader;
		ReadModeAndAddress = "3101C00803";
		WriteModeAndAddress = "";
		ValueType = AdaptationValueTypes.InputTextType;
		InnerDescription = "Tap on \"Apply\" button to copy result to clipboard. No data would be written to the ECU";
		MakeChangesToInitialData = false;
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
		string currentState = BitHelpers.ByteArrayToHexString(item2);
		CurrentState = currentState;
		return item;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		try
		{
			await Clipboard.SetTextAsync(CurrentState);
			return CodingRequestResult.Success;
		}
		catch (Exception)
		{
			return CodingRequestResult.UnknownError;
		}
	}
}
