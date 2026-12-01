using System;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class RDKSSensorPositionLearning : CustomizableCodingTemplate
{
	private string sensorid_hex = "";

	public RDKSSensorPositionLearning(int sensorId)
	{
		Group = CodingGroup.TPMS;
		Name = Translate.GetString("codingDB_RDKSSensorLearning_Name");
		Name = string.Format(Name, sensorId);
		Description = Translate.GetString("codingDB_RDKSSensorLearning_Description");
		switch (sensorId)
		{
		case 1:
			ReadModeAndAddress = "2218A0";
			break;
		case 2:
			ReadModeAndAddress = "2218A1";
			break;
		case 3:
			ReadModeAndAddress = "2218A2";
			break;
		case 4:
			ReadModeAndAddress = "2218A3";
			break;
		}
		WriteModeAndAddress = "2E091B";
		PasswordVisible = true;
		MakeChangesToInitialData = false;
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption(Translate.GetString("PID_FLWHEEL"), "00"));
		Options.Add(new MQBAdaptationOption(Translate.GetString("PID_FRWHEEL"), "01"));
		Options.Add(new MQBAdaptationOption(Translate.GetString("PID_RLWHEEL"), "02"));
		Options.Add(new MQBAdaptationOption(Translate.GetString("PID_RRWHEEL"), "03"));
		Options.Add(new MQBAdaptationOption("1", "05"));
		Options.Add(new MQBAdaptationOption("2", "06"));
		Options.Add(new MQBAdaptationOption("3", "07"));
		Options.Add(new MQBAdaptationOption("4", "08"));
		OpenSessionCommand = "1003";
		PreWriteCommands = "22F198;22F199;2703;2704;2EF198;2EF199;";
		PostWriteCommands = "1102";
		RequestHeader = "70B";
		ResponseHeader = "775";
		Protocol = "6";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		sensorid_hex = "";
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = CustomizableCodingTemplate.CodingRequestResultToString(item);
			return item;
		}
		try
		{
			int num = item2[0] * 256 * 256 * 256 + item2[1] * 256 * 256 + item2[2] * 256 + item2[3];
			sensorid_hex = BitHelpers.ByteArrayToHexString(new byte[4]
			{
				item2[0],
				item2[1],
				item2[2],
				item2[3]
			});
			int num2 = item2[4];
			double original_value = (double)(int)item2[6] / 10.0;
			_ = item2[7];
			string value = num2 switch
			{
				0 => Translate.GetString("PID_FLWHEEL"), 
				1 => Translate.GetString("PID_FRWHEEL"), 
				2 => Translate.GetString("PID_RLWHEEL"), 
				3 => Translate.GetString("PID_RRWHEEL"), 
				5 => "1", 
				6 => "2", 
				7 => "3", 
				8 => "4", 
				_ => Translate.GetString("coding_StateUnknown"), 
			};
			CurrentState = $"ID DEC={num.ToString("000 000 000")}\nID HEX={sensorid_hex}\nPosition={value}\nPressure={UnitsHelper.GetValue(original_value, UnitsHelper.Units.bar)} [{UnitsHelper.GetCaption(UnitsHelper.Units.bar)}]";
			return CodingRequestResult.Success;
		}
		catch (Exception)
		{
			return CodingRequestResult.UnknownError;
		}
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		string checked_value = sensorid_hex + value;
		return await WriteDataToECU(password, UserFriendlyValue, progress, null, checked_value);
	}
}
