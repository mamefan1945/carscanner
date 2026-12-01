using System;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MQBAudioDataSetMIB3 : MQBCustomizableMode22Coding
{
	protected byte[] LastReadData;

	public MQBAudioDataSetMIB3()
	{
		Address = "7201";
		Group = CodingGroup.MultimediaSoundQuality;
		Name = Translate.GetString("codingDB_SoundProcessingPreset_Name") + " (MIB3)";
		Description = Translate.GetString("codingDB_SoundProcessingPreset_Description");
		InnerDescription = Translate.GetString("codingDB_SoundProcessingPreset_InnerDescription");
		ValueType = AdaptationValueTypes.OptionType;
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("5F");
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("5F");
		Password = "20103";
		PreReadCommands = "1003;1040";
		PreWriteCommands = "1003;1040;22F1A0;22F1A1;2704;2EF198;2EF199;2EF1A0;2EF1A1;";
		PostWriteCommands = "1102;";
		string text = "vag.mib3sound";
		string[] array = (from result in PackageFileReader.GetFilesInDirectory(text)
			orderby result
			select result).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			MQBAdaptationOption item = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), num + 1), text + "." + array[num]);
			Options.Add(item);
		}
	}

	protected void LoadOptionValue(MQBAdaptationOption opt)
	{
		if (opt.Value.Contains('.'))
		{
			string value = PackageFileReader.ReadFileToString(opt.Value);
			opt.Value = value;
		}
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		foreach (MQBAdaptationOption option in Options)
		{
			LoadOptionValue(option);
		}
		if (SharedSettings.Current.ShowExperimental && SharedSettings.Current.DeveloperMode)
		{
			MQBAdaptationOption mQBAdaptationOption = Options.FirstOrDefault();
			if (!Options.Any((MQBAdaptationOption mQBAdaptationOption3) => mQBAdaptationOption3.Title.Contains("Zero")) && mQBAdaptationOption != null)
			{
				MQBAdaptationOption item = new MQBAdaptationOption("Zero (no CRC)", new string('0', mQBAdaptationOption.Value.Length));
				byte[] array = new byte[mQBAdaptationOption.Value.Length / 2 - 4];
				for (int num = 0; num < array.Length; num++)
				{
					array[num] = 0;
				}
				byte[] second = Crc32.Calculate(array);
				string value = BitHelpers.ByteArrayToHexString(array.Concat(second).ToArray());
				MQBAdaptationOption item2 = new MQBAdaptationOption("Zero (CRC)", value);
				MQBAdaptationOption item3 = new MQBAdaptationOption("FF (no CRC)", new string('F', mQBAdaptationOption.Value.Length));
				array = new byte[mQBAdaptationOption.Value.Length / 2 - 4];
				for (int num2 = 0; num2 < array.Length; num2++)
				{
					array[num2] = byte.MaxValue;
				}
				second = Crc32.Calculate(array);
				value = BitHelpers.ByteArrayToHexString(array.Concat(second).ToArray());
				MQBAdaptationOption item4 = new MQBAdaptationOption("FF (CRC)", value);
				Options.Add(item);
				Options.Add(item2);
				Options.Add(item4);
				Options.Add(item3);
				int length = Options.First().Value.Length;
				foreach (MQBAdaptationOption option2 in Options)
				{
					if (option2.Value.Length != length)
					{
						throw new Exception("Wrong length! Option=" + option2.Title + "\nValue=\n" + option2.Value);
					}
				}
			}
		}
		if (string.IsNullOrEmpty(password))
		{
			password = Password;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		CodingRequestResult item5 = tuple.Item2;
		byte[] item6 = tuple.Item1;
		if (item5 != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(item5);
			return item5;
		}
		LastReadData = item6;
		string hex = BitHelpers.ByteArrayToHexString(item6);
		MQBAdaptationOption mQBAdaptationOption2 = Options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption3) => mQBAdaptationOption3.Value == hex);
		if (mQBAdaptationOption2 != null)
		{
			CurrentState = mQBAdaptationOption2.Title;
		}
		else if (hex.Length >= 8)
		{
			CurrentState = new string(hex.TakeLast(8).ToArray());
		}
		else
		{
			CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		}
		return item5;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (LastReadData == null)
		{
			return CodingRequestResult.NotSupported;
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
		string userFriendlyValue = "";
		MQBAdaptationOption mQBAdaptationOption = Options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption2) => mQBAdaptationOption2.Value == value);
		if (mQBAdaptationOption != null)
		{
			userFriendlyValue = mQBAdaptationOption.Title;
		}
		return await WriteDataToECU(password, userFriendlyValue, progress, LastReadData, value);
	}
}
