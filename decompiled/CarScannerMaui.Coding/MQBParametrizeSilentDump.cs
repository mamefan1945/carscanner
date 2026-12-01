using System;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding;

internal class MQBParametrizeSilentDump : MQBParametrizeBase
{
	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(password))
		{
			password = Password;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password, progress);
		CodingRequestResult item = tuple.Item2;
		byte[] data = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(item);
			return item;
		}
		if (data != null && data.Length != 0)
		{
			await App.OBDReader.DebugWrite($"\n{Name}: {BitHelpers.ByteArrayToHexString(data)}\n");
		}
		if (data != null && data.Length != 0)
		{
			CurrentState = BitHelpers.ByteArrayToHexString(data);
		}
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		_ = 2;
		try
		{
			if (originalData == null && await UpdateCurrentState(password) == CodingRequestResult.Success)
			{
				originalData = BitHelpers.ConvertHexToBytesX(CurrentState);
			}
			if (RequestHeader == "773")
			{
				byte[] array = BitHelpers.ConvertHexToBytesX(value);
				byte[] array2 = new byte[array.Length - 2];
				Array.Copy(array, 0, array2, 0, array2.Length);
				byte[] second = new Crc16Ccitt(InitialCrcValue.NonZero1).ComputeChecksumBytes(array2);
				string checked_value = BitHelpers.ByteArrayToHexString(array2.Concat(second).ToArray());
				return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, checked_value);
			}
			return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, value);
		}
		catch (Exception)
		{
			return CodingRequestResult.UnknownError;
		}
	}
}
