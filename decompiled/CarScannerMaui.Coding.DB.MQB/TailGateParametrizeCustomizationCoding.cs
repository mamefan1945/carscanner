using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.MQB;

internal class TailGateParametrizeCustomizationCoding : CustomizableCodingTemplate
{
	private bool _DisplayControls;

	private string _PartNumber = "";

	private string _DSVersion = "";

	public byte[] LongCoding;

	private MQB_6D_DatasetBuilderModel _Model = new MQB_6D_DatasetBuilderModel();

	public bool DisplayControls
	{
		get
		{
			return _DisplayControls;
		}
		set
		{
			if (_DisplayControls != value)
			{
				_DisplayControls = value;
				OnPropertyChanged("DisplayControls");
			}
		}
	}

	public override bool HasCurrentState
	{
		get
		{
			return true;
		}
		set
		{
			base.HasCurrentState = value;
		}
	}

	public string PartNumber
	{
		get
		{
			return _PartNumber;
		}
		set
		{
			if (value != _PartNumber)
			{
				_PartNumber = value;
				OnPropertyChanged("PartNumber");
			}
		}
	}

	public string DSVersion
	{
		get
		{
			return _DSVersion;
		}
		set
		{
			if (value != _DSVersion)
			{
				_DSVersion = value;
				OnPropertyChanged("DSVersion");
			}
		}
	}

	public ObservableCollection<ProxyFile> AvailableDatasets { get; protected set; } = new ObservableCollection<ProxyFile>();

	public MQB_6D_DatasetBuilderModel Model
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

	public TailGateParametrizeCustomizationCoding()
	{
		Group = CodingGroup.Boot;
		Name = "Tailgate dataset customization";
		Description = "Compatibility: 5Q0959107 with supported datasets";
		ValueType = AdaptationValueTypes.TailgateCustomization;
		RequestHeader = "723";
		ResponseHeader = "78D";
		Password = "20103";
		PasswordHint = "20103";
		ReadModeAndAddress = "";
		WriteModeAndAddress = "2E720D";
		OpenSessionCommand = "1040";
		MakeChangesToInitialData = true;
		PreReadCommands = "";
		PreWriteCommands = "1040;22F198;22F199;22F1A0;22F1A1;2703;2704;2EF198;2EF199;2EF1A0;2EF1A1";
		PostWriteCommands = "14FFFFFF;1102;1003;14FFFFFF;";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		PartNumber = "";
		DSVersion = "";
		LongCoding = null;
		DisplayControls = false;
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest = new OBDRequest("22F187", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseDecoded += DeviceRequest_ResponseDecoded;
		oBDRequest.ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
		OBDRequest oBDRequest2 = new OBDRequest("22F1B1", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest2.ResponseDecoded += DatasetVersionsRequest_ResponseDecoded;
		oBDRequest2.ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
		OBDRequest oBDRequest3 = new OBDRequest("220600", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest3.ResponseDecoded += LongCodingRequest_ResponseDecoded;
		oBDRequest3.ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
		App.OBDReader.ReplaceQueue(new OBDRequest[3] { oBDRequest, oBDRequest2, oBDRequest3 });
		await App.OBDReader.WaitForCommandQueue();
		await Task.Delay(1000);
		if (string.IsNullOrEmpty(DSVersion) || string.IsNullOrEmpty(PartNumber) || LongCoding == null)
		{
			CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
			DisplayControls = false;
			return CodingRequestResult.NoData;
		}
		string text = "vag.tailgate6d";
		string[] filesInDirectory = PackageFileReader.GetFilesInDirectory(text + ".");
		string filenamepattern = PartNumber + "_" + DSVersion;
		string text2 = filesInDirectory.FirstOrDefault((string text3) => text3.Contains(filenamepattern, StringComparison.OrdinalIgnoreCase));
		if (text2 == null)
		{
			filenamepattern = "_" + DSVersion + "_";
			text2 = filesInDirectory.FirstOrDefault((string text3) => text3.Contains(filenamepattern, StringComparison.OrdinalIgnoreCase));
		}
		if (text2 == null)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			return CodingRequestResult.NotSupported;
		}
		using Stream stream = PackageFileReader.OpenFileStream(text + "." + text2);
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, array.Length);
		MQB_6D_DatasetBuilderModel mQB_6D_DatasetBuilderModel = new MQB_6D_DatasetBuilderModel();
		mQB_6D_DatasetBuilderModel.LoadFromBytes(array, PartNumber, LongCoding);
		Model = mQB_6D_DatasetBuilderModel;
		CurrentState = PartNumber + " / " + DSVersion;
		DisplayControls = true;
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (string.IsNullOrEmpty(DSVersion) || string.IsNullOrEmpty(PartNumber) || LongCoding == null)
		{
			return CodingRequestResult.NoData;
		}
		byte[] bytes = Model.BuildNewData();
		string checked_value = BitHelpers.ByteArrayToHexString(bytes);
		originalData = Model.GetOriginalData();
		CodingRequestResult codingRequestResult = await WriteDataToECU(password, UserFriendlyValue + $" (PN:{PartNumber}; Ver.:{DSVersion})", progress, originalData, checked_value);
		if (codingRequestResult == CodingRequestResult.Success)
		{
			CodingLogItem.RecordToLog(dict: new Dictionary<string, string> { { "Protocol", Protocol } }, Title: Name, UserFriendlyValue: UserFriendlyValue, Type: CodingLogItem.CodingTypes.CustomizableCodingTemplate, Address: WriteModeAndAddress, OldData: BitHelpers.ByteArrayToHexString(originalData), NewData: checked_value, Password: password, RequestHeader: RequestHeader, ResponseHeader: ResponseHeader, openSessionCommand: OpenSessionCommand, preWriteCommands: PreWriteCommands, afterWriteCommands: PostWriteCommands, atst: ATST, preReadCommands: PreReadCommands);
		}
		return codingRequestResult;
	}

	private void LongCodingRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length != 0)
		{
			LongCoding = data;
		}
	}

	private void DatasetVersionsRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data == null || data.Length <= 6)
		{
			return;
		}
		for (int num = 0; num < data.Length; num += 7)
		{
			string text = data[num].ToString("X2") + data[num + 1].ToString("X2");
			string dSVersion = Encoding.ASCII.GetString(data, num + 2, 4);
			_ = data[num + 6];
			if (text == "720D")
			{
				DSVersion = dSVersion;
				break;
			}
		}
	}

	private void DeviceRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length != 0)
		{
			string text = new string((from result in data
				select (char)result into ch
				where (byte)ch >= 32 && (byte)ch <= 126
				select ch).ToArray());
			if (text == null)
			{
				text = "";
			}
			text = text.Trim();
			PartNumber = text;
		}
	}
}
