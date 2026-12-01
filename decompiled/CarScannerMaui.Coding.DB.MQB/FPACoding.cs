using System;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal class FPACoding : MQBParametrizeBase
{
	protected string DatasetVersion = "";

	protected string EcuPartAndSW = "";

	protected byte[] originalBytes;

	private FPAModel _Model;

	public FPAModel Model
	{
		get
		{
			return _Model;
		}
		set
		{
			_Model = value;
			OnPropertyChanged("Model");
		}
	}

	public bool IsLoaded { get; protected set; }

	public FPACoding()
	{
		Group = CodingGroup.EngineAndPowertrain;
		ValueType = AdaptationValueTypes.MQBFPAEditor;
		Password = "20103";
		PreReadCommands = "1003;1040;2704;";
		PreWriteCommands = "700:1083;1003;22F1A0;22F1A1;22F1A4;22F198;1040;2704;2EF198;2EF199;31010300030100;31030300;";
		AddressFormatLength = 4;
		DataLengthFormatLength = 4;
		PostWriteCommands = "700:3E80;310102EF030100;310302EF;2EF1A0;2EF1A1;2EF1A4;1102;1102;1003;14FFFFFF;1902AF";
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("19");
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("19");
		RequiresPro = true;
		Name = Translate.GetString("codingDB_FPAEditor_Name");
		InnerDescription = Translate.GetString("codingDB_FPAEasyCoding_InnerDescription");
		Description = Translate.GetString("codingDB_FPAEditor_Description");
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		DatasetVersion = "";
		EcuPartAndSW = "";
		CodingRequestResult codingRequestResult = await new MQBEasyCodingItem("F182", "19", "", "", (byte[] data, string value, MQBEasyCodingItem coding) => data, (byte[] data, MQBEasyCodingItem coding) =>
		{
			EcuPartAndSW = coding.Device;
			string text = Encoding.ASCII.GetString(data);
			DatasetVersion = text.Substring(3, 2);
			return DatasetVersion;
		}).UpdateCurrentState("", progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			HasCurrentState = true;
			return codingRequestResult;
		}
		if (!EcuPartAndSW.Contains("3Q0907530"))
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			HasCurrentState = true;
			return codingRequestResult;
		}
		if (EcuPartAndSW.Trim().Replace("3Q0907530", "").Length >= 2)
		{
			Address = 2944;
		}
		else
		{
			Address = 9096;
		}
		DataLengthFormatLength = 4;
		DataLength = 4352;
		LoadModel(DatasetVersion);
		return CodingRequestResult.Success;
	}

	public void LoadModel(string version)
	{
		originalBytes = null;
		try
		{
			string input = PackageFileReader.ReadFileToString("vag.fpa3Q0907530." + version);
			originalBytes = BitHelpers.ConvertHexToBytesX(input);
			Model = new FPAModel(originalBytes, DatasetVersion);
			CurrentState = DatasetVersion;
			HasCurrentState = true;
			IsLoaded = true;
		}
		catch (Exception)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE + " (" + DatasetVersion + ")";
			HasCurrentState = true;
			IsLoaded = false;
		}
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		try
		{
			string checked_value = BitHelpers.ByteArrayToHexString(Model.GetBytes());
			originalData = originalBytes;
			return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, checked_value);
		}
		catch (Exception)
		{
			return CodingRequestResult.UnknownError;
		}
	}
}
