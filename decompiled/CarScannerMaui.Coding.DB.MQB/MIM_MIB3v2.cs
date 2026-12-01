using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MIM_MIB3v2 : VIM_MIB3v2
{
	public MIM_MIB3v2()
	{
		Name = Translate.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib2_Name").Replace("MIB2", "MIB3");
		Description = Translate.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib2_Description");
		InnerDescription = Translate.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib2_InnerDescription") + "\n" + Translate.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib3Warning");
		Translations.Clear();
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(password))
		{
			password = Password;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(item);
			return item;
		}
		LastReadData = item2;
		if (item2 != null)
		{
			if (LastReadData.Length != 34)
			{
				LastReadData = null;
				CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			}
			else
			{
				byte b2 = item2[22];
				CurrentState = b2.ToString(CultureInfo.InvariantCulture);
			}
		}
		return item;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (LastReadData == null)
		{
			return CodingRequestResult.NotSupported;
		}
		byte speed = 0;
		if (!byte.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out speed))
		{
			return CodingRequestResult.WrongInputValue;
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
		byte[] array = new byte[LastReadData.Length - 4];
		Array.Copy(LastReadData, 0, array, 0, array.Length);
		array[22] = speed;
		byte[] second = Crc32.Calculate(array);
		string checked_value = BitHelpers.ByteArrayToHexString(array.Concat(second).ToArray());
		return await WriteDataToECU(password, value, progress, LastReadData, checked_value);
	}
}
