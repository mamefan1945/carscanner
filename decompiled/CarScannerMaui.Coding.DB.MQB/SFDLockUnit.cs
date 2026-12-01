using System;
using System.Threading.Tasks;

namespace CarScannerMaui.Coding.DB.MQB;

internal class SFDLockUnit : SFDActivationWriteToken
{
	public SFDLockUnit(string title, string requestHeader, string responseHeader, string protocol)
		: base(title, requestHeader, responseHeader, protocol)
	{
		ValueType = AdaptationValueTypes.OptionType;
		MQBAdaptationOption item = new MQBAdaptationOption("Lock", "3101C005");
		Options.Add(item);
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
