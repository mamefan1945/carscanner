using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding;

internal class MQBParametrizeBase : ICodingContainer, INotifyPropertyChanged
{
	private CodingGroup _Group;

	private string _Name = "";

	private string _Description = "";

	private string _InnerDescription = "";

	private string _CurrentState = "";

	private bool _HasCurrentState = true;

	private string _Password = "";

	private string _PasswordHint = "";

	private bool _RequiresPro = true;

	private AdaptationValueTypes _ValueType;

	private string _RequestHeader = "";

	private string _ResponseHeader = "";

	private string _PreReadCommands = "1003;2703";

	private string _PreWriteCommands = "";

	private string _PostWriteCommands = "";

	private int _AddressFormatLength = 3;

	private int _DataLengthFormatLength = 3;

	private string _ATST = "64";

	private int _Address;

	private int _DataLength = 1;

	public CodingGroup Group
	{
		get
		{
			return _Group;
		}
		set
		{
			_Group = value;
			OnPropertyChanged("Group");
		}
	}

	public string Name
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.Name;
			}
			return _Name;
		}
		set
		{
			_Name = value;
			OnPropertyChanged("Name");
		}
	}

	public string Description
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.ShortName;
			}
			return _Description;
		}
		set
		{
			_Description = value;
			OnPropertyChanged("Description");
		}
	}

	public string InnerDescription
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.AdditionalText;
			}
			return _InnerDescription;
		}
		set
		{
			_InnerDescription = value;
			OnPropertyChanged("InnerDescription");
		}
	}

	public string CurrentState
	{
		get
		{
			return _CurrentState;
		}
		set
		{
			_CurrentState = value;
			OnPropertyChanged("CurrentState");
		}
	}

	public virtual bool PasswordVisible { get; set; } = true;

	public virtual bool HasCurrentState
	{
		get
		{
			return _HasCurrentState;
		}
		set
		{
			_HasCurrentState = value;
			OnPropertyChanged("HasCurrentState");
		}
	}

	public virtual string Password
	{
		get
		{
			return _Password;
		}
		set
		{
			_Password = value;
			OnPropertyChanged("Password");
		}
	}

	public string PasswordHint
	{
		get
		{
			return _PasswordHint;
		}
		set
		{
			_PasswordHint = value;
			OnPropertyChanged("PasswordHint");
		}
	}

	public ObservableCollection<MQBAdaptationOption> Options { get; set; } = new ObservableCollection<MQBAdaptationOption>();

	public ObservableCollection<TranslationItem> Translations { get; set; } = new ObservableCollection<TranslationItem>();

	public virtual bool RequiresPro
	{
		get
		{
			return _RequiresPro;
		}
		set
		{
			_RequiresPro = value;
			OnPropertyChanged("RequiresPro");
		}
	}

	public AdaptationValueTypes ValueType
	{
		get
		{
			return _ValueType;
		}
		set
		{
			_ValueType = value;
			OnPropertyChanged("ValueType");
		}
	}

	public string RequestHeader
	{
		get
		{
			return _RequestHeader;
		}
		set
		{
			_RequestHeader = value;
			OnPropertyChanged("RequestHeader");
		}
	}

	public string ResponseHeader
	{
		get
		{
			return _ResponseHeader;
		}
		set
		{
			_ResponseHeader = value;
			OnPropertyChanged("ResponseHeader");
		}
	}

	protected virtual string BeforeCommands { get; set; }

	protected virtual string AfterCommands { get; set; }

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

	public string PreWriteCommands
	{
		get
		{
			return _PreWriteCommands;
		}
		set
		{
			_PreWriteCommands = value;
			OnPropertyChanged("PreWriteCommands");
		}
	}

	public string PostWriteCommands
	{
		get
		{
			return _PostWriteCommands;
		}
		set
		{
			_PostWriteCommands = value;
			OnPropertyChanged("PostWriteCommands");
		}
	}

	public int AddressFormatLength
	{
		get
		{
			return _AddressFormatLength;
		}
		set
		{
			_AddressFormatLength = value;
			OnPropertyChanged("AddressFormatLength");
		}
	}

	public int DataLengthFormatLength
	{
		get
		{
			return _DataLengthFormatLength;
		}
		set
		{
			_DataLengthFormatLength = value;
			OnPropertyChanged("DataLengthFormatLength");
		}
	}

	public virtual string ATST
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

	public int Address
	{
		get
		{
			return _Address;
		}
		set
		{
			_Address = value;
			OnPropertyChanged("Address");
		}
	}

	public int DataLength
	{
		get
		{
			return _DataLength;
		}
		set
		{
			_DataLength = value;
			OnPropertyChanged("DataLength");
		}
	}

	public bool DeveloperMode => SharedSettings.Current.DeveloperMode;

	public string LogComment { get; set; } = "";

	public virtual uint DefaultMaxBlockSize { get; set; } = 4095u;

	public virtual uint DatasetUploadMaxBlockSize => (uint)SharedSettings.Current.DatasetUploadMaxBlockSize;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected virtual void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = $"ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{ResponseHeader};ATST{ATST}";
		AfterCommands = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0;ATSTDEF";
	}

	public virtual async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (originalData == null && !(RequestHeader == VagUnitHelper.GetRequestHeaderForMQBUnit("19")) && !(RequestHeader == VagUnitHelper.GetRequestHeaderForMQBUnit("65")))
		{
			CodingRequestResult codingRequestResult = await UpdateCurrentState(password, progress);
			if (codingRequestResult != CodingRequestResult.Success)
			{
				return codingRequestResult;
			}
			originalData = BitHelpers.ConvertHexToBytesX(CurrentState);
		}
		if (skipIfTheSameData && originalData != null && ArrayHelpers.ArrayEquals(BitHelpers.ConvertHexToBytesX(value), originalData))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("AddressFormatLength", AddressFormatLength.ToString("X2"));
			dictionary.Add("DataLengthFormatLength", DataLengthFormatLength.ToString("X2"));
			dictionary.Add("DataLength", DataLength.ToString("X2"));
			CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingLogItem.CodingTypes.MQBParametrizeBase, Address.ToString("X2"), BitHelpers.ByteArrayToHexString(originalData), value, password, RequestHeader, ResponseHeader, PreReadCommands, PreWriteCommands, PostWriteCommands, ATST, dictionary);
			return CodingRequestResult.Success;
		}
		return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, value);
	}

	public virtual async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(password))
		{
			password = Password;
		}
		if (LogComment != null)
		{
			await App.OBDReader.DebugWrite("\nLogComment\n");
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password, progress);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(item);
			return item;
		}
		CurrentState = BitHelpers.ByteArrayToHexString(item2);
		return CodingRequestResult.Success;
	}

	protected virtual bool CheckResponseForNullOrNoData(string response)
	{
		if (response == null || response.Contains("NO DATA"))
		{
			return true;
		}
		return false;
	}

	public virtual async Task<Tuple<byte[], CodingRequestResult>> GetCurrentStateRawData(string password, IProgress<string> progress)
	{
		BuildDefaultBeforeAndAfterCommands();
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		List<OBDRequest> list = new List<OBDRequest>();
		list.AddRange(GetRequestsFromStringCommands(PreReadCommands, password, RequestHeader, BeforeCommands, AfterCommands));
		string value = Address.ToString("X" + AddressFormatLength * 2);
		string value2 = DataLength.ToString("X" + DataLengthFormatLength * 2);
		string command = $"3500{(DataLengthFormatLength & 0xF).ToString("X1")}{(AddressFormatLength & 0xF).ToString("X1")}{value}{value2}";
		List<byte> resultBytes = new List<byte>(DataLength);
		int bytesReceived = 0;
		int counter = 1;
		OBDRequest oBDRequest = new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseMarker = "75";
		oBDRequest.ResponseReceived += (OBDRequest req, string initiateReadRequestData) =>
		{
			if (initiateReadRequestData != null && (initiateReadRequestData.Contains("75") || initiateReadRequestData.Contains("037F3578")))
			{
				OBDRequest getDataRequest = new OBDRequest("36" + counter.ToString("X2"), RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
				getDataRequest.ResponseMarker = "76" + counter.ToString("X2");
				getDataRequest.CheckLength = true;
				getDataRequest.ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
				getDataRequest.ResponseReceived += (OBDRequest oBDRequest2, string getDataRequestResponse) =>
				{
				};
				getDataRequest.ResponseDecoded += (OBDRequest oBDRequest2, byte[] getDataRequestData, bool decodeResult, string responseHeader) =>
				{
					if (getDataRequestData != null)
					{
						resultBytes.AddRange(getDataRequestData);
						bytesReceived += getDataRequestData.Length;
						int num = counter;
						counter = num + 1;
						string value3 = $"{bytesReceived}/{DataLength}";
						progress?.Report(value3);
						if (bytesReceived < DataLength)
						{
							getDataRequest.FailCounter = 0;
							getDataRequest.Payload = "";
							getDataRequest.SkippedCycles = 0;
							getDataRequest.Command = "36" + counter.ToString("X2");
							getDataRequest.CheckLength = true;
							getDataRequest.ResponseMarker = "76" + counter.ToString("X2");
							if (App.OBDReader.GetQueueCount() != 0)
							{
								App.OBDReader.InsertRequestInQueue(getDataRequest);
							}
						}
						else
						{
							requestResult = CodingRequestResult.Success;
						}
					}
				};
				getDataRequest.Progress = new Progress<string>((string value4) =>
				{
					string value3 = $"{bytesReceived}/{DataLength}\n{value4}";
					progress?.Report(value3);
				});
				App.OBDReader.InsertRequestInQueue(getDataRequest);
				App.OBDReader.GetQueueCount();
			}
		};
		OBDRequest item = new OBDRequest("37", RequestHeader, BeforeCommands + ";ATAT0;ATSTFF", AfterCommands + $";ATAT{SharedSettings.Current.AdaptiveTimings};ATST{ATST}", Repeat: false);
		list.Add(oBDRequest);
		list.Add(item);
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		return new Tuple<byte[], CodingRequestResult>(resultBytes.ToArray(), requestResult);
	}

	protected virtual async Task<CodingRequestResult> WriteDataToECU(string password, string UserFriendlyValue, IProgress<string> progress, byte[] originalData, string checked_value)
	{
		BuildDefaultBeforeAndAfterCommands();
		byte[] dataToWrite = null;
		try
		{
			dataToWrite = BitHelpers.ConvertHexToBytesX(checked_value);
		}
		catch (Exception)
		{
			return CodingRequestResult.WrongInputValue;
		}
		bool writeWasStarted = false;
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		List<OBDRequest> list = new List<OBDRequest>();
		list.AddRange(GetRequestsFromStringCommands(PreWriteCommands, password, RequestHeader, BeforeCommands, AfterCommands));
		string value = Address.ToString("X" + AddressFormatLength * 2);
		string value2 = DataLength.ToString("X" + DataLengthFormatLength * 2);
		OBDRequest oBDRequest = new OBDRequest($"3400{(DataLengthFormatLength & 0xF).ToString("X1")}{(AddressFormatLength & 0xF).ToString("X1")}{value}{value2}", RequestHeader, BeforeCommands + ";ATAT0;ATSTFF", AfterCommands + ";ATAT1;ATST" + ATST, Repeat: false);
		oBDRequest.ResponseMarker = "74";
		uint maxBlockSize = 0u;
		bool hasNR78initiate = false;
		oBDRequest.ResponseReceived += (OBDRequest initiateWriteRequest3, string response) =>
		{
			if (response != null && OBDDataReader.FilterHexAndNewLineOnly(response).Contains("037F3478"))
			{
				hasNR78initiate = true;
			}
		};
		oBDRequest.ResponseDecoded += (OBDRequest initiateWriteRequest2, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data == null && !hasNR78initiate)
			{
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
			}
			else
			{
				try
				{
					_ = data[0];
					byte[] array = new byte[data.Length - 1];
					Array.Copy(data, 1, array, 0, data.Length - 1);
					if (BitConverter.IsLittleEndian)
					{
						Array.Reverse(array);
					}
					for (int num = 0; num < array.Length; num++)
					{
						maxBlockSize += array[num] * (uint)Math.Pow(256.0, num);
					}
				}
				catch (Exception)
				{
					maxBlockSize = DefaultMaxBlockSize;
				}
				maxBlockSize -= 2u;
				if (maxBlockSize > DatasetUploadMaxBlockSize)
				{
					maxBlockSize = DatasetUploadMaxBlockSize;
				}
				List<OBDRequest> list2 = new List<OBDRequest>();
				MemoryStream memoryStream = new MemoryStream(dataToWrite);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				int num2 = 1;
				OBDRequest tpReq = new OBDRequest("3E80", "700", "", "", Repeat: false)
				{
					DoNotDecode = true
				};
				tpReq.ResponseDecoded += TpReq_ResponseDecoded;
				while (memoryStream.Position < memoryStream.Length)
				{
					long position = memoryStream.Position;
					uint num3 = maxBlockSize;
					if (num3 > memoryStream.Length - memoryStream.Position)
					{
						num3 = (uint)((int)memoryStream.Length - (int)memoryStream.Position);
					}
					byte[] array2 = new byte[num3];
					memoryStream.Read(array2, 0, array2.Length);
					long positionFinish = memoryStream.Position;
					long totalLength = memoryStream.Length;
					OBDRequest oBDRequest3 = new OBDRequest("36" + num2.ToString("X2") + BitHelpers.ByteArrayToHexString(array2), RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
					oBDRequest3.ResponseReceived += (OBDRequest stepreq2, string stepdata) =>
					{
						App.OBDReader.NO_DATA_Counter = 0;
						writeWasStarted = true;
						if (stepdata != null)
						{
							string text = OBDDataReader.FilterHexAndNewLineOnly(stepdata);
							if (text.Contains("7F3678") && !text.Contains("76"))
							{
								Task.Delay(500).Wait();
							}
							if ((!text.Contains("7F3678") && text.Contains("037F36")) || stepdata.Contains("NO DATA"))
							{
								requestResult = CodingRequestResult.UnknownError;
								List<OBDRequest> queueCopy2 = App.OBDReader.GetQueueCopy();
								queueCopy2.RemoveAll((OBDRequest oBDRequest4) => oBDRequest4.Command.StartsWith("36"));
								App.OBDReader.ReplaceQueue(queueCopy2);
							}
						}
						progress?.Report(Translate.GetString("coding_progress_ApplyingNewData") + $"\n{positionFinish} / {totalLength}");
					};
					string progressString = Translate.GetString("coding_progress_ApplyingNewData") + $"\n{position} / {totalLength}\n";
					oBDRequest3.Progress = new Progress<string>((string writeProgress) =>
					{
						progress?.Report(progressString + writeProgress);
					});
					oBDRequest3.Keys.Add("TesterPresent", "ATSH700;023E80;ATSH" + oBDRequest3.Header);
					list2.Add(oBDRequest3);
					list2.Add(tpReq);
					num2++;
				}
				list2.LastOrDefault((OBDRequest oBDRequest4) => oBDRequest4 != tpReq).ResponseReceived += (OBDRequest lastRequest2, string lastRequestData) =>
				{
					App.OBDReader.NO_DATA_Counter = 0;
					if (lastRequestData != null)
					{
						string text = OBDDataReader.FilterHexAndNewLineOnly(lastRequestData);
						if (text.Contains("7F3678") || text.Contains("76"))
						{
							progress?.Report(Translate.GetString("coding_progress_DataAccepted"));
							requestResult = CodingRequestResult.Success;
						}
						else if (!text.Contains("76") && !text.Contains("037F3478"))
						{
							if (text.Length >= 11 && text.Contains("7F36"))
							{
								int num4 = text.IndexOf("7F36");
								int num5 = int.Parse(text.Substring(num4 + 4, 2), NumberStyles.HexNumber);
								if (num5 < 128)
								{
									switch (num5)
									{
									case 34:
										break;
									case 51:
										requestResult = CodingRequestResult.WrongAccessKey;
										return;
									case 49:
										requestResult = CodingRequestResult.NotSupported;
										return;
									default:
										requestResult = CodingRequestResult.UnknownError;
										return;
									}
								}
								requestResult = CodingRequestResult.WrongConditions;
							}
							else
							{
								requestResult = CodingRequestResult.UnknownError;
							}
						}
					}
				};
				List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
				list2.AddRange(queueCopy);
				progress?.Report(Translate.GetString("coding_progress_ApplyingNewData"));
				App.OBDReader.ReplaceQueue(list2);
			}
		};
		oBDRequest.ResponseReceived += (OBDRequest initiateWriteRequest2, string response) =>
		{
			if (response == null || response.Contains("NO DATA") || response.Contains("ERROR"))
			{
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				requestResult = CodingRequestResult.NoData;
			}
			else
			{
				string text = OBDDataReader.FilterHexAndNewLineOnly(response);
				if (!text.Contains("74") && !text.Contains("037F3478"))
				{
					if (text.Length >= 11 && text.Contains("7F34"))
					{
						int num = text.IndexOf("7F34");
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
		list.Add(oBDRequest);
		OBDRequest oBDRequest2 = new OBDRequest("37", RequestHeader, BeforeCommands + ";ATAT0;ATSTFF", AfterCommands + $";ATAT{SharedSettings.Current.AdaptiveTimings};ATST{ATST}", Repeat: false);
		oBDRequest2.ResponseReceived += (OBDRequest finishTransferRequest2, string response) =>
		{
			if (response != null)
			{
				string[] array = OBDDataReader.FilterHexAndNewLineOnly(response).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 1 && array[0].Contains("037F3778"))
				{
					Task.Delay(1000).Wait();
				}
			}
		};
		list.Add(oBDRequest2);
		oBDRequest2.ResponseReceived -= MQBAdaptationTemplate.RequestRetryRequestResponseDelegate;
		oBDRequest2.ResponseReceived += MQBAdaptationTemplate.RequestRetryRequestResponseDelegate;
		List<OBDRequest> requestsFromStringCommands = GetRequestsFromStringCommands(PostWriteCommands, password, RequestHeader, BeforeCommands, AfterCommands);
		foreach (OBDRequest item in requestsFromStringCommands)
		{
			if (item.Command.StartsWith("2E"))
			{
				item.ResponseReceived -= MQBAdaptationTemplate.RequestRetryRequestResponseDelegate;
				item.ResponseReceived += MQBAdaptationTemplate.RequestRetryRequestResponseDelegate;
			}
		}
		list.AddRange(requestsFromStringCommands);
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		if ((requestResult == CodingRequestResult.Success) | writeWasStarted)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("AddressFormatLength", AddressFormatLength.ToString("X2"));
			dictionary.Add("DataLengthFormatLength", DataLengthFormatLength.ToString("X2"));
			dictionary.Add("DataLength", DataLength.ToString("X2"));
			if (originalData != null)
			{
				CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingLogItem.CodingTypes.MQBParametrizeBase, Address.ToString("X2"), BitHelpers.ByteArrayToHexString(originalData), checked_value, password, RequestHeader, ResponseHeader, PreReadCommands, PreWriteCommands, PostWriteCommands, ATST, dictionary);
			}
		}
		return requestResult;
	}

	private void TpReq_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		App.OBDReader.NO_DATA_Counter = 0;
	}

	public static List<OBDRequest> GetRequestsFromStringCommands(string commandsString, string password, string RequestHeader, string BeforeCommands, string AfterCommands)
	{
		bool zero_seed = false;
		uint uint_pass = 0u;
		if (!string.IsNullOrEmpty(password))
		{
			uint.TryParse(password.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out uint_pass);
		}
		if (commandsString == null)
		{
			return new List<OBDRequest>(0);
		}
		commandsString = commandsString.ToUpperInvariant();
		string[] array = CustomPID.StringToCommands(commandsString);
		List<OBDRequest> list = new List<OBDRequest>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Contains(':'))
			{
				string[] array3 = text.Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length == 1)
				{
					OBDRequest item = new OBDRequest(array3[0], RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
					list.Add(item);
				}
				else if (array3.Length > 1)
				{
					OBDRequest item2 = new OBDRequest(array3[1], array3[0], BeforeCommands, AfterCommands, Repeat: false);
					list.Add(item2);
				}
				continue;
			}
			OBDRequest req = new OBDRequest(text, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			if (text == "2EF198")
			{
				OBDRequest oBDRequest = new OBDRequest("22F1A5", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
				oBDRequest.ResponseDecoded += (OBDRequest req_getCoding2, byte[] getCodingData, bool getCodingDataResult, string responseHeader) =>
				{
					if (getCodingData != null && getCodingData.Length != 0)
					{
						string text2 = BitHelpers.ByteArrayToHexString(getCodingData);
						if (getCodingData.All((byte b2) => b2 == 0))
						{
							text2 = "0181C8F63039";
						}
						string command = "2EF198" + text2;
						req.Command = command;
					}
					else
					{
						string command2 = "2EF1980181C8F63039";
						req.Command = command2;
					}
				};
				list.Add(oBDRequest);
			}
			else if (text == "2EF199")
			{
				req.Command = $"2EF199{DateTimeNowHelper.NowSafe.Year - 2000}{DateTimeNowHelper.NowSafe.Month.ToString("00")}{DateTimeNowHelper.NowSafe.Day.ToString("00")}";
				req.ResponseReceived += (OBDRequest request, string data) =>
				{
					if (data != null)
					{
						data = OBDDataReader.FilterHexAndNewLineOnly(data);
					}
					if (data != null && !data.Contains("6EF199"))
					{
						App.OBDReader.DebugWrite("\n2EF199_error\n");
					}
				};
				OBDRequest oBDRequest2 = new OBDRequest("22F199", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
				oBDRequest2.ResponseDecoded += (OBDRequest req_getDate2, byte[] getDateData, bool getDateDecodeResult, string responseHeader) =>
				{
					if (getDateData != null && getDateData.Length >= 3)
					{
						string command = "2EF199" + getDateData[0].ToString("X2") + getDateData[1].ToString("X2") + getDateData[2].ToString("X2");
						req.Command = command;
					}
				};
				list.Add(oBDRequest2);
			}
			else if (text.Length == 6 && text.StartsWith("22"))
			{
				req.CheckLength = true;
				req.ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
				req.ResponseDecoded += (OBDRequest oBDRequest5, byte[] mode22Data, bool getDateDecodeResult, string responseHeader) =>
				{
					if (mode22Data != null && mode22Data.Length >= 0)
					{
						string text2 = BitHelpers.ByteArrayToHexString(mode22Data);
						string writeCommand = "2E" + req.Command.Substring(2, 4);
						OBDRequest oBDRequest4 = App.OBDReader.GetQueueCopy().FirstOrDefault((OBDRequest oBDRequest6) => oBDRequest6.Command == writeCommand);
						if (oBDRequest4 != null)
						{
							oBDRequest4.Command += text2;
						}
					}
				};
			}
			else
			{
				switch (text)
				{
				case "2704":
				{
					OBDRequest oBDRequest3 = new OBDRequest("2703", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
					oBDRequest3.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
					{
						try
						{
							if (BitConverter.IsLittleEndian)
							{
								Array.Reverse(getSeedData);
							}
							uint num2 = BitConverter.ToUInt32(getSeedData, 0);
							if (num2 == 0)
							{
								zero_seed = true;
							}
							if (!zero_seed)
							{
								string text2 = (num2 + uint_pass).ToString("X8");
								req.Command = "2704" + text2;
							}
							else
							{
								req.Command = "3E";
							}
						}
						catch (Exception)
						{
							App.OBDReader.DebugWrite("\nerror_wrong_seed\n");
							req.Command = "3E";
						}
					};
					req.ResponseReceived += (OBDRequest request, string data) =>
					{
						if (request.Command != "3E")
						{
							if (data != null)
							{
								data = OBDDataReader.FilterHexAndNewLineOnly(data);
							}
							if (data == null || !data.Contains("6704"))
							{
								_ = SharedSettings.Current.IgnoreCodingErrors;
							}
						}
					};
					list.Add(oBDRequest3);
					break;
				}
				case "1102":
					req.ResponseReceived += (OBDRequest oBDRequest4, string data) =>
					{
						int millisecondsDelay = 20000;
						if (req.Header == VagUnitHelper.GetRequestHeaderForMQBUnit("A5"))
						{
							millisecondsDelay = 5000;
						}
						Task.Delay(millisecondsDelay).Wait();
					};
					break;
				case "31030300":
					if (RequestHeader == VagUnitHelper.GetRequestHeaderForMQBUnit("A5"))
					{
						req.ResponseReceived += (OBDRequest oBDRequest5, string data) =>
						{
							OBDRequest oBDRequest4 = new OBDRequest("3E80", "700", "", "", Repeat: false)
							{
								DoNotDecode = true
							};
							DateTime dateTime = DateTimeNowHelper.NowSafe.AddSeconds(10.0);
							oBDRequest4.Keys.Add("DELAYUNTIL", dateTime.Ticks.ToString());
							oBDRequest4.ResponseReceived += (OBDRequest tpreq2, string emptyData) =>
							{
								long num2 = long.Parse(tpreq2.Keys["DELAYUNTIL"]);
								if (DateTimeNowHelper.NowSafe.Ticks < num2)
								{
									App.OBDReader.InsertRequestInQueue(tpreq2);
								}
							};
							App.OBDReader.InsertRequestInQueue(oBDRequest4);
						};
						break;
					}
					goto default;
				default:
					if (text == "ATSTDEF" || text == "atstdef")
					{
						req.Command = "ATST" + SharedSettings.Current.GetATST();
					}
					else
					{
						if (!text.StartsWith("31"))
						{
							break;
						}
						req.ResponseReceived += (OBDRequest oBDRequest4, string data) =>
						{
							if (data != null)
							{
								string text2 = OBDDataReader.FilterHexAndNewLineOnly(data);
								string value = "71" + oBDRequest4.Command.Substring(2, 4);
								if (text2.Contains("7F3178") && !text2.Contains(value))
								{
									OBDRequest oBDRequest5 = new OBDRequest("3E80", "700", "", "", Repeat: false)
									{
										DoNotDecode = true
									};
									DateTime dateTime = DateTimeNowHelper.NowSafe.AddSeconds(5.0);
									oBDRequest5.Keys.Add("DELAYUNTIL", dateTime.Ticks.ToString());
									oBDRequest5.ResponseReceived += (OBDRequest tpreq2, string emptyData) =>
									{
										long num2 = long.Parse(tpreq2.Keys["DELAYUNTIL"]);
										if (DateTimeNowHelper.NowSafe.Ticks < num2)
										{
											App.OBDReader.InsertRequestInQueue(tpreq2);
										}
									};
									App.OBDReader.InsertRequestInQueue(oBDRequest5);
								}
							}
						};
					}
					break;
				}
			}
			list.Add(req);
		}
		return list;
	}
}
