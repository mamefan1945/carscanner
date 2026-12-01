using System;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MQBAudioDataSetBase : MQBParametrizeBase
{
	protected byte[] LastReadData;

	protected bool allowWhileEngineRunning;

	protected bool allowExecuteWithEmptyOriginalData = true;

	public override uint DatasetUploadMaxBlockSize
	{
		get
		{
			if (SharedSettings.Current.DatasetUploadMaxBlockSize > 255)
			{
				if (SharedSettings.Current.CodingLastPlatformSelected == "MLB-EVO-A4B9")
				{
					return 255u;
				}
				return (uint)SharedSettings.Current.DatasetUploadMaxBlockSize;
			}
			return (uint)SharedSettings.Current.DatasetUploadMaxBlockSize;
		}
	}

	public override string ATST
	{
		get
		{
			return SharedSettings.Current.GetATST();
		}
		set
		{
			base.ATST = value;
		}
	}

	public MQBAudioDataSetBase(string path)
	{
		Group = CodingGroup.MultimediaSoundQuality;
		ValueType = AdaptationValueTypes.OptionType;
		Password = "20103";
		PreReadCommands = "1003;1040;2704;";
		PreWriteCommands = "700:1083;1003;1040;22F1A0;700:3E80;22F1A1;700:3E80;22F1A4;700:3E80;2704;2EF198;700:3E80;2EF199;700:3E80;31010300030100;700:3E80;31030300;700:3E80;";
		PostWriteCommands = "700:3E80;37;310102EF030100;700:3E80;310302EF;700:3E80;2EF1A0;700:3E80;2EF1A1;700:3E80;2EF1A4;700:3E80;1102;1003;14FFFFFF;1902AF";
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("5F");
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("5F");
		RequiresPro = true;
		string[] array = (from result in PackageFileReader.GetFilesInDirectory(path)
			orderby result
			select result).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			MQBAdaptationOption item = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), num + 1), path + "." + array[num]);
			Options.Add(item);
		}
		allowWhileEngineRunning = true;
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
		if (!SharedSettings.Current.DatasetAllowed)
		{
			return CodingRequestResult.NotSupported;
		}
		foreach (MQBAdaptationOption option in Options)
		{
			LoadOptionValue(option);
		}
		LastReadData = null;
		if (string.IsNullOrEmpty(password))
		{
			password = Password;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password, progress);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = Translate.GetString("coding_DatasetEmptyOrNotSupported");
			return item;
		}
		LastReadData = item2;
		if (item2 != null && item2.Length >= 4)
		{
			string hex = BitHelpers.ByteArrayToHexString(item2);
			MQBAdaptationOption mQBAdaptationOption = Options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption2) => mQBAdaptationOption2.Value == hex);
			if (mQBAdaptationOption != null)
			{
				CurrentState = mQBAdaptationOption.Title;
			}
			else
			{
				string text = item2[^2].ToString("X2") + item2[^1].ToString("X2");
				string text2 = string.Concat(new ReadOnlySpan<char>((char)item2[^4]), new ReadOnlySpan<char>((char)item2[^3]));
				CurrentState = text2 + " / " + text;
			}
		}
		return item;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (!SharedSettings.Current.DatasetAllowed)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			return CodingRequestResult.NotSupported;
		}
		if (!allowWhileEngineRunning)
		{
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
		}
		if (!allowExecuteWithEmptyOriginalData && LastReadData == null)
		{
			return CodingRequestResult.NotSupported;
		}
		if (skipIfTheSameData && LastReadData != null && BitHelpers.ByteArrayToHexString(LastReadData) == value)
		{
			return CodingRequestResult.Success;
		}
		return await WriteDataToECU(password, UserFriendlyValue, progress, LastReadData, value);
	}
}
