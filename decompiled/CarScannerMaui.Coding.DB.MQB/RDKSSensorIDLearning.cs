using System;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal class RDKSSensorIDLearning : CustomizableCodingTemplate
{
	private int targetPosition = -1;

	public RDKSSensorIDLearning(int position)
	{
		Group = CodingGroup.TPMS;
		Name = Translate.GetString("codingDB_RDKSSensorIdLearning_Name");
		switch (position)
		{
		case 0:
			Name = string.Format(Name, Translate.GetString("PID_FLWHEEL"));
			break;
		case 1:
			Name = string.Format(Name, Translate.GetString("PID_FRWHEEL"));
			break;
		case 2:
			Name = string.Format(Name, Translate.GetString("PID_RLWHEEL"));
			break;
		case 3:
			Name = string.Format(Name, Translate.GetString("PID_RRWHEEL"));
			break;
		}
		Description = Translate.GetString("codingDB_RDKSSensorIdLearning_Description");
		ReadModeAndAddress = "2218A0";
		WriteModeAndAddress = "2E091B";
		PasswordVisible = true;
		MakeChangesToInitialData = false;
		ValueType = AdaptationValueTypes.InputValueType;
		OpenSessionCommand = "1003";
		PreWriteCommands = "22F198;22F199;2703;2704;2EF198;2EF199;";
		PostWriteCommands = "1102";
		RequestHeader = "70B";
		ResponseHeader = "775";
		Protocol = "6";
		targetPosition = position;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		for (int i = 2234528; i <= 2234531; i++)
		{
			ReadModeAndAddress = i.ToString("X6");
			Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
			CodingRequestResult item = tuple.Item2;
			byte[] item2 = tuple.Item1;
			if (item != CodingRequestResult.Success)
			{
				CurrentState = CustomizableCodingTemplate.CodingRequestResultToString(item);
				return item;
			}
			if (item2[4] == targetPosition)
			{
				CurrentState = (item2[0] * 256 * 256 * 256 + item2[1] * 256 * 256 + item2[2] * 256 + item2[3]).ToString("000000000");
				return CodingRequestResult.Success;
			}
		}
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (value != null)
		{
			value = value.Replace(" ", "").Trim();
		}
		if (!uint.TryParse(value, out var result))
		{
			return CodingRequestResult.WrongInputValue;
		}
		byte[] bytes = BitConverter.GetBytes(result);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		string checked_value = BitHelpers.ByteArrayToHexString(bytes) + targetPosition.ToString("X2");
		return await WriteDataToECU(password, UserFriendlyValue, progress, null, checked_value);
	}
}
