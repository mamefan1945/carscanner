using System;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.Coding;

internal class MQBMode22ParametrizeSilentDump : MQBCustomizableMode22Coding
{
	protected byte[] LastReadData;

	public MQBMode22ParametrizeSilentDump(string unit, string address)
	{
		Address = address;
		Group = CodingGroup.DatasetDump;
		Name = "Dataset " + unit + " 0x" + address;
		ValueType = AdaptationValueTypes.InputValueType;
		Password = "20103";
		PreReadCommands = "1003;1040;2704";
		PreWriteCommands = "1003;1040;22F1A0;22F1A1;2704;2EF198;2EF199;2EF1A0;2EF1A1;";
		PostWriteCommands = "1102;";
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit(unit);
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit(unit);
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(password))
		{
			password = Password;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		CodingRequestResult requestResult = tuple.Item2;
		byte[] item = tuple.Item1;
		if (requestResult != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(requestResult);
			return requestResult;
		}
		LastReadData = item;
		string hex = BitHelpers.ByteArrayToHexString(item);
		await App.OBDReader.DebugWrite("\n" + Name + ": " + hex + "\n");
		CurrentState = hex;
		return requestResult;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (LastReadData == null)
		{
			bool shouldWriteWithoutReading = false;
			await MainThread.InvokeOnMainThreadAsync(async () =>
			{
				shouldWriteWithoutReading = await (App.GetCurrentPage()?.DisplayAlert("WARNING!", "IMPORTANT! Cannot make a backup of the dataset, if you continue, you will overwrite original dataset and will not be able to restore it. Do you understand the consequences and really want to continue?", "OK", "Cancel"));
			});
			if (!shouldWriteWithoutReading)
			{
				return CodingRequestResult.NotSupported;
			}
		}
		OBDRequest oBDRequest = new OBDRequest("010C", Repeat: false);
		bool engineIsRunning = false;
		oBDRequest.ResponseDecoded += (OBDRequest rpm_req2, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length >= 2 && (data[0] * 256 + data[1]) / 4 > 0)
			{
				engineIsRunning = true;
			}
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
		await App.OBDReader.WaitForCommandQueue();
		if (engineIsRunning)
		{
			return CodingRequestResult.WrongConditions;
		}
		return await WriteDataToECU(password, value, progress, LastReadData, value);
	}
}
