using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding;

internal class MQBServiceProcedure : IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	protected MQBAdaptationOption cancelOption;

	private string _Name = "";

	private string _Description = "";

	private string _InnerDescription = "";

	private string _CurrentState = "";

	private string _Password = "";

	private string _PasswordHint = "";

	public MQBAdaptationOption CancelOption
	{
		get
		{
			return cancelOption;
		}
		set
		{
			cancelOption = value;
		}
	}

	public CodingGroup Group { get; set; } = CodingGroup.ServiceProcedures;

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

	public bool PasswordVisible { get; set; }

	public bool HasCurrentState { get; set; }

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

	public virtual string Unit { get; set; }

	public ObservableCollection<TranslationItem> Translations { get; set; } = new ObservableCollection<TranslationItem>();

	public ObservableCollection<MQBAdaptationOption> Options { get; private set; } = new ObservableCollection<MQBAdaptationOption>();

	public bool RequiresPro { get; set; } = true;

	public AdaptationValueTypes ValueType => AdaptationValueTypes.OptionType;

	public virtual string GetStateMode { get; set; } = "22";

	public virtual string GetStateAddress { get; set; }

	public bool SkipOnWrongDevice { get; set; }

	public string RequiredDeviceOrECUItemCode { get; set; } = "";

	protected virtual string BeforeCommands { get; set; }

	protected virtual string AfterCommands { get; set; }

	public virtual string RequestHeader => VagUnitHelper.GetRequestHeaderForMQBUnit(Unit);

	public string Device { get; set; } = "";

	public string ECU { get; set; } = "";

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected virtual string StateToString(string state)
	{
		throw new NotImplementedException();
	}

	protected virtual async Task<CodingRequestResult> OptionExecute(string optionValue, IProgress<string> progress)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		ResponseReceivedDelegate checkReceivedResponseForNegativeResult = (OBDRequest request, string data) =>
		{
			if (data == null)
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
			else if (data.Contains("NO DATA"))
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
			else
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
				if (data.Length >= 11 && data.Contains("037F" + request.Command.Substring(0, 2)) && !data.Contains("037F" + request.Command.Substring(0, 2) + "78"))
				{
					int num = data.IndexOf("7F2E");
					int num2 = int.Parse(data.Substring(num + 4, 2), NumberStyles.HexNumber);
					if (num2 >= 128 || num2 == 34)
					{
						codingResult = CodingRequestResult.WrongConditions;
					}
					else
					{
						switch (num2)
						{
						case 51:
							codingResult = CodingRequestResult.WrongAccessKey;
							break;
						case 49:
							codingResult = CodingRequestResult.NotSupported;
							break;
						default:
							codingResult = CodingRequestResult.UnknownError;
							break;
						}
					}
					App.OBDReader.ReplaceQueue(new OBDRequest[0]);
					semaphore.Release();
				}
			}
		};
		ResponseReceivedDelegate value = (OBDRequest request, string data) =>
		{
			OBDRequest oBDRequest4 = new OBDRequest(cancelOption.Value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			if (data == null)
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest4 });
				semaphore.Release();
			}
			else if (data.Contains("NO DATA"))
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest4 });
				semaphore.Release();
			}
			else
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
				if (data.Length >= 11 && data.Contains("037F" + request.Command.Substring(0, 2)) && !data.Contains("037F" + request.Command.Substring(0, 2) + "78"))
				{
					int num = data.IndexOf("7F2E");
					int num2 = int.Parse(data.Substring(num + 4, 2), NumberStyles.HexNumber);
					if (num2 >= 128 || num2 == 34)
					{
						codingResult = CodingRequestResult.WrongConditions;
					}
					else
					{
						switch (num2)
						{
						case 51:
							codingResult = CodingRequestResult.WrongAccessKey;
							break;
						case 49:
							codingResult = CodingRequestResult.NotSupported;
							break;
						default:
							codingResult = CodingRequestResult.UnknownError;
							break;
						}
					}
					App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest4 });
					semaphore.Release();
				}
			}
		};
		if (optionValue != cancelOption.Value)
		{
			bool waitingForFinishedState = true;
			OBDRequest oBDRequest = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest2 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			oBDRequest.ResponseReceived += value;
			oBDRequest2.ResponseReceived += checkReceivedResponseForNegativeResult;
			oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else
				{
					progress.Report(Status0102ByteToString(data[0]));
					if (waitingForFinishedState && data[0] == 16)
					{
						progress.Report(Translate.GetString("coding_OperationFinished"));
						codingResult = CodingRequestResult.Success;
						semaphore.Release();
						App.OBDReader.ClearRequestQueue();
					}
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest2 });
			await semaphore.WaitAsync();
		}
		if (optionValue == cancelOption.Value)
		{
			OBDRequest oBDRequest3 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest3.ResponseReceived += checkReceivedResponseForNegativeResult;
			oBDRequest3.ResponseReceived += (OBDRequest request, string data) =>
			{
				progress.Report(Translate.GetString("coding_OperationFinished"));
				codingResult = CodingRequestResult.Success;
				semaphore.Release();
				App.OBDReader.ClearRequestQueue();
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest3 });
			await semaphore.WaitAsync();
		}
		return codingResult;
	}

	public virtual async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		return CodingRequestResult.Success;
	}

	protected virtual void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "ATFCSH" + VagUnitHelper.GetRequestHeaderForMQBUnit(Unit) + ";ATFCSD300000;ATFCSM1;ATAL;ATCRA" + VagUnitHelper.GetResponseHeaderForMQBUnit(Unit);
		AfterCommands = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0";
	}

	public async Task RequestDeviceIdentsAsync()
	{
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest = new OBDRequest("22F187", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		oBDRequest.ResponseDecoded += (OBDRequest device_request2, byte[] data, bool result, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				string text = Encoding.ASCII.GetString(data);
				StringBuilder stringBuilder = new StringBuilder(text.Length);
				string text2 = text;
				foreach (char value in text2)
				{
					if (char.IsLetterOrDigit(value))
					{
						stringBuilder.Append(value);
					}
				}
				Device = stringBuilder.ToString().ToUpperInvariant();
			}
		};
		OBDRequest oBDRequest2 = new OBDRequest("22F189", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest2.ResponseDecoded += (OBDRequest ecu_request2, byte[] data, bool result, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				string text = Encoding.ASCII.GetString(data);
				StringBuilder stringBuilder = new StringBuilder(text.Length);
				string text2 = text;
				foreach (char value in text2)
				{
					if (char.IsLetterOrDigit(value))
					{
						stringBuilder.Append(value);
					}
				}
				ECU = stringBuilder.ToString().ToUpperInvariant();
			}
			semaphore.Release();
		};
		OBDRequest[] array = new OBDRequest[2] { oBDRequest, oBDRequest2 };
		OBDRequest[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].ELMFormat = ELMFormat.CAN11bit;
		}
		App.OBDReader.ReplaceQueue(array);
		await semaphore.WaitAsync();
	}

	private bool MatchPattern(string str, string pattern)
	{
		return new Regex("^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$", RegexOptions.IgnoreCase | RegexOptions.Singleline).IsMatch(str);
	}

	public bool CheckDevice(string device)
	{
		if (string.IsNullOrEmpty(device))
		{
			return true;
		}
		device = "*" + device.ToUpperInvariant() + "*";
		if (MatchPattern(ECU.ToUpperInvariant(), device))
		{
			return true;
		}
		if (MatchPattern(Device.ToUpperInvariant(), device))
		{
			return true;
		}
		return false;
	}

	public async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		BuildDefaultBeforeAndAfterCommands();
		await RequestDeviceIdentsAsync();
		if (!string.IsNullOrEmpty(RequiredDeviceOrECUItemCode) && !CheckDevice(RequiredDeviceOrECUItemCode))
		{
			return CodingRequestResult.WrongDevice;
		}
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest req_setDate = new OBDRequest($"2EF199{DateTimeNowHelper.NowSafe.Year - 2000}{DateTimeNowHelper.NowSafe.Month.ToString("00")}{DateTimeNowHelper.NowSafe.Day.ToString("00")}", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		req_setDate.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data != null)
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
			}
			if (data != null && !data.Contains("6EF199"))
			{
				App.OBDReader.DebugWrite("\n[2EF199_error]\n");
			}
		};
		OBDRequest oBDRequest = new OBDRequest("22F199", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseDecoded += (OBDRequest req_getDate2, byte[] getDateData, bool getDateDecodeResult, string responseHeader) =>
		{
			if (getDateData != null && getDateData.Length >= 3)
			{
				string command = "2EF199" + getDateData[0].ToString("X2") + getDateData[1].ToString("X2") + getDateData[2].ToString("X2");
				req_setDate.Command = command;
			}
		};
		OBDRequest req_setCodingSequence = new OBDRequest("2EF198", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		req_setCodingSequence.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data != null)
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
			}
			if (data != null && data.Contains("6EF198"))
			{
				progress?.Report(Translate.GetString("coding_StartingOperation"));
			}
			else
			{
				App.OBDReader.DebugWrite("\n[2EF198_error]\n");
				progress?.Report(Translate.GetString("coding_StartingOperation"));
			}
		};
		OBDRequest oBDRequest2 = new OBDRequest("22F1A5", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest2.ResponseDecoded += (OBDRequest req_getCoding2, byte[] getCodingData, bool getCodingDataResult, string responseHeader) =>
		{
			if (getCodingData != null && getCodingData.Length != 0)
			{
				string text = BitHelpers.ByteArrayToHexString(getCodingData);
				string command = "2EF198" + text;
				req_setCodingSequence.Command = command;
			}
			else
			{
				string command2 = "2EF1980181C8F63039";
				req_setCodingSequence.Command = command2;
			}
		};
		bool zero_seed = false;
		OBDRequest oBDRequest3 = null;
		OBDRequest req_sendKey = null;
		uint uint_pass = 0u;
		if (!string.IsNullOrEmpty(password) && uint.TryParse(password.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out uint_pass))
		{
			req_sendKey = new OBDRequest("2704", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest3 = new OBDRequest("2703", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest3.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
			{
				try
				{
					if (BitConverter.IsLittleEndian)
					{
						Array.Reverse(getSeedData);
					}
					uint num = BitConverter.ToUInt32(getSeedData, 0);
					if (num == 0)
					{
						zero_seed = true;
					}
					if (!zero_seed)
					{
						string text = (num + uint_pass).ToString("X8");
						req_sendKey.Command = "2704" + text;
						progress?.Report(Translate.GetString("coding_progress_SendingPassword"));
					}
					else
					{
						req_sendKey.Command = "3E";
					}
				}
				catch (Exception)
				{
					App.OBDReader.DebugWrite("\nerror_wrong_seed\n");
					req_sendKey.Command = "3E";
				}
			};
			req_sendKey.ResponseReceived += (OBDRequest request, string data) =>
			{
				if (request.Command != "3E")
				{
					if (data != null)
					{
						data = OBDDataReader.FilterHexAndNewLineOnly(data);
					}
					if ((data != null && data.Contains("6704")) || SharedSettings.Current.IgnoreCodingErrors)
					{
						progress?.Report(Translate.GetString("coding_progress_SuccessPassword"));
					}
					else if (!(SharedSettings.Current.IgnoreCodingErrors | zero_seed))
					{
						codingResult = CodingRequestResult.WrongAccessKey;
						progress?.Report(Translate.GetString("coding_progress_WrongPassword"));
						App.OBDReader.ReplaceQueue(new OBDRequest[0]);
						semaphore.Release();
					}
				}
			};
		}
		OBDRequest item = new OBDRequest("03C00010000301", "200", "ATAL", "", Repeat: false)
		{
			DoNotDecode = true
		};
		OBDRequest item2 = new OBDRequest("1003", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest item3 = new OBDRequest("1003", "710", "ATFCSH710;ATFCSD300000;ATFCSM1;ATAL;ATCRA77A", AfterCommands, Repeat: false)
		{
			DoNotDecode = true
		};
		List<OBDRequest> list = new List<OBDRequest>();
		list.Add(item);
		list.Add(item3);
		list.Add(item2);
		list.Add(oBDRequest);
		list.Add(oBDRequest2);
		if (oBDRequest3 != null && req_sendKey != null)
		{
			list.Add(oBDRequest3);
			list.Add(req_sendKey);
		}
		list.Add(req_setDate);
		list.Add(req_setCodingSequence);
		list[list.Count - 1].ResponseReceived += async (OBDRequest request, string data) =>
		{
			codingResult = await OptionExecute(value, progress);
			semaphore.Release();
		};
		App.OBDReader.ReplaceQueue(list);
		await semaphore.WaitAsync();
		return codingResult;
	}

	protected string StatusFrom0104ToString(byte[] data)
	{
		if (data == null || data.Length < 2)
		{
			return Translate.GetString("coding_UnknownState");
		}
		string text = (data[0] * 256 + data[1]).ToString("X4");
		string text2 = "coding_mqb_0104_" + text;
		string text3 = Translate.GetString(text2);
		if (string.IsNullOrEmpty(text3) || text3 == text2)
		{
			return Translate.GetString("coding_UnknownState") + " (" + text + ")";
		}
		return text3;
	}

	protected static string Status0102ByteToString(byte b)
	{
		return b switch
		{
			64 => Translate.GetString("coding_OperationCancelledDueToSecurityReasons"), 
			128 => Translate.GetString("coding_FinishedTimeout"), 
			192 => Translate.GetString("coding_OperationInProgress"), 
			16 => Translate.GetString("coding_OperationFinished"), 
			96 => Translate.GetString("coding_OperationCancelledDueToMalfunction"), 
			0 => Translate.GetString("coding_OperationNotStarted"), 
			_ => Translate.GetString("coding_UnknownState") + " " + b.ToString("X2"), 
		};
	}
}
