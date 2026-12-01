using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding;

internal class MQBCustomizableMode22Coding : MQBAdaptationTemplate
{
	private string _PreReadCommands = "1003";

	private string _ATST = "64";

	public string PreReadCommands
	{
		get
		{
			return _PreReadCommands;
		}
		set
		{
			_PreReadCommands = value;
			OnPropertyChanged("_PreReadCommands");
		}
	}

	public string ReadMode { get; set; } = "22";

	public string WriteMode { get; set; } = "2E";

	public string ATST
	{
		get
		{
			return _ATST;
		}
		set
		{
			_ATST = value;
			OnPropertyChanged("ATST");
		}
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = $"ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{ResponseHeader};ATST{ATST}";
		AfterCommands = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0;ATSTDEF";
	}

	public override async Task<Tuple<byte[], CodingRequestResult>> GetCurrentStateRawData(string password)
	{
		BuildDefaultBeforeAndAfterCommands();
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		List<OBDRequest> list = new List<OBDRequest>();
		list.AddRange(MQBParametrizeBase.GetRequestsFromStringCommands(PreReadCommands, password, RequestHeader, BeforeCommands, AfterCommands));
		string command = ReadMode + Address;
		string readServicePositiveResponse = (int.Parse(ReadMode, NumberStyles.HexNumber) + 64).ToString("X2");
		byte[] resultBytes = new byte[0];
		OBDRequest oBDRequest = new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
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

	protected override async Task<CodingRequestResult> WriteDataToECU(string password, string UserFriendlyValue, IProgress<string> progress, byte[] originalData, string checked_value)
	{
		BuildDefaultBeforeAndAfterCommands();
		string writeServicePositiveResponse = (int.Parse(WriteMode, NumberStyles.HexNumber) + 64).ToString("X2");
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		List<OBDRequest> list = new List<OBDRequest>();
		list.AddRange(MQBParametrizeBase.GetRequestsFromStringCommands(PreWriteCommands, password, RequestHeader, BeforeCommands, AfterCommands));
		OBDRequest oBDRequest = new OBDRequest(WriteMode + Address + checked_value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseReceived += (OBDRequest writeRequest2, string writeRequestData) =>
		{
			if (writeRequestData != null)
			{
				string text = OBDDataReader.FilterHexAndNewLineOnly(writeRequestData);
				if (text.Contains("7F" + WriteMode + "78") || text.Contains(writeServicePositiveResponse))
				{
					progress?.Report(Translate.GetString("coding_progress_DataAccepted"));
					requestResult = CodingRequestResult.Success;
				}
				else
				{
					if (text.Length >= 11 && text.Contains("7F" + WriteMode))
					{
						int num = text.IndexOf("7F" + WriteMode);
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
		};
		oBDRequest.ELMFormat = ELMFormat.CAN11bit;
		oBDRequest.Keys.Add("TesterPresent", "ATSH700;023E80;ATSH" + RequestHeader);
		list.Add(oBDRequest);
		list.AddRange(MQBParametrizeBase.GetRequestsFromStringCommands(PostWriteCommands, password, RequestHeader, BeforeCommands, AfterCommands));
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		if (requestResult == CodingRequestResult.Success && originalData != null)
		{
			Dictionary<string, string> dict = new Dictionary<string, string>();
			CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingLogItem.CodingTypes.MQBCustomizableMode22Coding, Address, BitHelpers.ByteArrayToHexString(originalData), checked_value, password, RequestHeader, ResponseHeader, PreReadCommands, PreWriteCommands, PostWriteCommands, ATST, dict);
		}
		return requestResult;
	}
}
