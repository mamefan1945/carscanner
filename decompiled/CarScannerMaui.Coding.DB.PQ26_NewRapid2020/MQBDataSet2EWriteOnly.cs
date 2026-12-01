using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.PQ26_NewRapid2020;

internal class MQBDataSet2EWriteOnly : MQBCustomizableMode22Coding
{
	protected virtual string GetCurrentStateAddress { get; set; }

	protected virtual Func<byte[], MQBDataSet2EWriteOnly, string> GetCurrentStateDelegate { get; set; }

	public MQBDataSet2EWriteOnly(string address, CodingGroup group, string name, string description, string innerDescription, string password, string preReadCommands, string preWriteCommands, string postWriteCommands, string unit, string path, string identsAddress, Func<byte[], MQBDataSet2EWriteOnly, string> getCurrentStateDelegate)
	{
		Address = address;
		Group = group;
		Name = name;
		Description = description;
		InnerDescription = innerDescription;
		ValueType = AdaptationValueTypes.OptionType;
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit(unit);
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit(unit);
		Password = password;
		PreReadCommands = preReadCommands;
		PreWriteCommands = preWriteCommands;
		PostWriteCommands = postWriteCommands;
		GetCurrentStateDelegate = getCurrentStateDelegate;
		GetCurrentStateAddress = identsAddress;
		HasCurrentState = false;
		string[] array = (from result in PackageFileReader.GetFilesInDirectory(path)
			orderby result
			select result).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			MQBAdaptationOption item = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), num + 1), path + "." + array[num]);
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
		if (GetCurrentStateDelegate == null)
		{
			CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
			return CodingRequestResult.Success;
		}
		foreach (MQBAdaptationOption option in Options)
		{
			LoadOptionValue(option);
		}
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
		CurrentState = GetCurrentStateDelegate(item2, this);
		return item;
	}

	public override async Task<Tuple<byte[], CodingRequestResult>> GetCurrentStateRawData(string password)
	{
		BuildDefaultBeforeAndAfterCommands();
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		List<OBDRequest> list = new List<OBDRequest>();
		list.AddRange(MQBParametrizeBase.GetRequestsFromStringCommands(PreReadCommands, password, RequestHeader, BeforeCommands, AfterCommands));
		_ = ReadMode + Address;
		string readServicePositiveResponse = (int.Parse(ReadMode, NumberStyles.HexNumber) + 64).ToString("X2");
		byte[] resultBytes = new byte[0];
		OBDRequest oBDRequest = new OBDRequest("22" + GetCurrentStateAddress, RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			CheckLength = true,
			ELMFormat = ELMFormat.CAN11bit,
			ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations
		};
		oBDRequest.ResponseReceived += (OBDRequest readRequest2, string lastRequestData) =>
		{
			if (lastRequestData != null)
			{
				string text = OBDDataReader.FilterHexAndNewLineOnly(lastRequestData);
				if (!text.Contains("7F" + ReadMode + "78") && !text.Contains(readServicePositiveResponse))
				{
					if (text.Length >= 11 && text.Contains("7F" + ReadMode))
					{
						int num = text.IndexOf("7F" + ReadMode);
						int num2 = int.Parse(text.Substring(num + 4, 2), NumberStyles.HexNumber);
						if (num2 >= 128 || num2 == 34)
						{
							requestResult = CodingRequestResult.WrongConditions;
						}
						else
						{
							switch (num2)
							{
							case 51:
								requestResult = CodingRequestResult.WrongAccessKey;
								break;
							case 49:
								requestResult = CodingRequestResult.NotSupported;
								break;
							default:
								requestResult = CodingRequestResult.UnknownError;
								break;
							}
						}
					}
					else
					{
						requestResult = CodingRequestResult.UnknownError;
					}
					App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				}
			}
			else
			{
				requestResult = CodingRequestResult.NoData;
			}
		};
		oBDRequest.ResponseDecoded += (OBDRequest getDataRequest2, byte[] getDataRequestData, bool decodeResult, string responseHeader) =>
		{
			if (getDataRequestData != null && getDataRequestData.Length != 0)
			{
				resultBytes = getDataRequestData;
				requestResult = CodingRequestResult.Success;
			}
		};
		list.Add(oBDRequest);
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		return new Tuple<byte[], CodingRequestResult>(resultBytes, requestResult);
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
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
		string userFriendlyValue = "";
		MQBAdaptationOption mQBAdaptationOption = Options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption2) => mQBAdaptationOption2.Value == value);
		if (mQBAdaptationOption != null)
		{
			userFriendlyValue = mQBAdaptationOption.Title;
		}
		return await WriteDataToECU(password, userFriendlyValue, progress, null, value);
	}
}
