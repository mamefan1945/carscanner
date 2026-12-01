using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class VIM_MIB2 : MQBParametrizeBase
{
	protected byte[] LastReadData;

	public VIM_MIB2()
	{
		Address = 576;
		DataLength = 30;
		DataLengthFormatLength = 3;
		AddressFormatLength = 3;
		Group = CodingGroup.Multimedia;
		Name = Translate.GetString("codingDB_VideoInMotionSpeedThreshold_Name") + " (MIB2)";
		Description = Translate.GetString("codingDB_VideoInMotionSpeedThreshold_Description");
		InnerDescription = Translate.GetString("codingDB_MirrorLinkInMotionSpeedThresholdMib2_InnerDescription");
		ValueType = AdaptationValueTypes.InputValueType;
		Password = "20103";
		PreReadCommands = "1003;1040;2704;";
		PreWriteCommands = "700:1083;1003;1040;22F1A0;700:3E80;22F1A1;700:3E80;22F1A4;700:3E80;2704;2EF198;700:3E80;2EF199;700:3E80;31010300030100;700:3E80;31030300;700:3E80;";
		PostWriteCommands = "700:3E80;310102EF030100;700:3E80;310302EF;700:3E80;2EF1A0;700:3E80;2EF1A1;700:3E80;2EF1A4;700:3E80;1102;1003;14FFFFFF";
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("5F");
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("5F");
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(password))
		{
			password = Password;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password, progress);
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
			byte b2 = item2[0];
			CurrentState = b2.ToString(CultureInfo.InvariantCulture);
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
		byte[] array = new byte[LastReadData.Length - 2];
		Array.Copy(LastReadData, 0, array, 0, array.Length);
		array[0] = speed;
		byte[] second = new Crc16Ccitt(InitialCrcValue.NonZero1).ComputeChecksumBytes(array);
		string checked_value = BitHelpers.ByteArrayToHexString(array.Concat(second).ToArray());
		return await WriteDataToECU(password, value, progress, LastReadData, checked_value);
	}
}
