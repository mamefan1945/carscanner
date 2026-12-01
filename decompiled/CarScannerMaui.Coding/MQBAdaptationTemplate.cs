using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

public class MQBAdaptationTemplate : ICodingContainerWithStringAddress, ICodingContainer, INotifyPropertyChanged
{
	private int _UID;

	private string _Name = "";

	private string _Description = "";

	private string _InnerDescription = "";

	private string _Password = "";

	private string _PasswordHint = "";

	private AdaptationValueTypes _ValueType;

	private string _Address = "";

	private string _RequestHeader = "";

	private string _ResponseHeader = "";

	private string _CurrentState = "";

	private int _StartByteId;

	private int _DataLength = 1;

	private double _Multiplier = 1.0;

	private bool _ReversedByteSet;

	private double _Offset;

	private bool _IsSigned;

	private bool _RequiresPro;

	private CodingGroup _Group;

	private bool _HasCurrentState = true;

	private string _PreWriteCommands = "";

	private string _PostWriteCommands = "";

	public static readonly MQBAdaptationOption EnableOption = new MQBAdaptationOption(Translate.GetString("coding_EnableOption"), "01");

	public static readonly MQBAdaptationOption DisableOption = new MQBAdaptationOption(Translate.GetString("coding_DisableOption"), "00");

	private const string OPTION_ENABLE_VALUE = "01";

	private const string OPTION_DISABLE_VALUE = "00";

	protected virtual string READ_MODE { get; set; } = "22";

	protected virtual string WRITE_MODE { get; set; } = "2E";

	protected virtual string READ_POSTIVE_RESPONSE { get; set; } = "62";

	protected virtual string WRITE_POSTIVE_RESPONSE { get; set; } = "6E";

	[JsonProperty("OPTS")]
	public ObservableCollection<MQBAdaptationOption> Options { get; set; } = new ObservableCollection<MQBAdaptationOption>();

	[JsonProperty("UID")]
	public int UID
	{
		get
		{
			return _UID;
		}
		set
		{
			_UID = value;
			OnPropertyChanged("UID");
		}
	}

	[JsonProperty("NM")]
	public string Name
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.Name;
			}
			if (_Name != null && _Name.StartsWith("RES:"))
			{
				return Translate.GetString(_Name.Substring(4));
			}
			return _Name;
		}
		set
		{
			_Name = value;
			OnPropertyChanged("Name");
		}
	}

	[JsonProperty("DSC")]
	public string Description
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.ShortName;
			}
			if (_Description != null && _Description.StartsWith("RES:"))
			{
				return Translate.GetString(_Description.Substring(4));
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
			if (_InnerDescription != null && _InnerDescription.StartsWith("RES:"))
			{
				return Translate.GetString(_InnerDescription.Substring(4));
			}
			return _InnerDescription;
		}
		set
		{
			_InnerDescription = value;
			OnPropertyChanged("InnerDescription");
		}
	}

	[JsonProperty("PWD")]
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

	[JsonProperty("PWH")]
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

	[JsonProperty("TRNS")]
	public ObservableCollection<TranslationItem> Translations { get; set; } = new ObservableCollection<TranslationItem>();

	[JsonProperty("VT")]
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

	[JsonProperty("AD")]
	public string Address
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

	[JsonProperty("RQH")]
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

	[JsonProperty("RSH")]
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

	[JsonIgnore]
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

	[JsonIgnore]
	protected virtual string BeforeCommands { get; set; }

	[JsonIgnore]
	protected virtual string AfterCommands { get; set; }

	public virtual string Protocol { get; set; } = "6";

	[JsonProperty("SBI")]
	public int StartByteId
	{
		get
		{
			return _StartByteId;
		}
		set
		{
			_StartByteId = value;
			OnPropertyChanged("StartByteId");
		}
	}

	[JsonProperty("DL")]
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

	[JsonProperty("MUL")]
	public double Multiplier
	{
		get
		{
			return _Multiplier;
		}
		set
		{
			_Multiplier = value;
			OnPropertyChanged("Multiplier");
		}
	}

	[JsonProperty("RBS")]
	public bool ReversedByteSet
	{
		get
		{
			return _ReversedByteSet;
		}
		set
		{
			_ReversedByteSet = value;
			OnPropertyChanged("ReversedByteSet");
		}
	}

	[JsonProperty("OFS")]
	public double Offset
	{
		get
		{
			return _Offset;
		}
		set
		{
			_Offset = value;
			OnPropertyChanged("Offset");
		}
	}

	[JsonProperty("SIG")]
	public bool IsSigned
	{
		get
		{
			return _IsSigned;
		}
		set
		{
			_IsSigned = value;
			OnPropertyChanged("IsSigned");
		}
	}

	[JsonIgnore]
	public virtual bool PasswordVisible { get; set; } = true;

	[JsonProperty("RP")]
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

	[JsonProperty("PreWrite")]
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

	[JsonProperty("PostWrite")]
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

	public static string UNKNOWN_TITLE => Translate.GetString("coding_StateUnknown");

	public static string UNSUPPORTED_TITLE => Translate.GetString("coding_NotSupported");

	public static string WRONG_PASSWORD => Translate.GetString("coding_WrongPassword");

	public static string CODITIONS_NOT_CORRECT => Translate.GetString("coding_ConditionsNotCorrect");

	public string OpenDiagnosticSessionCommand { get; set; } = "1003";

	public event PropertyChangedEventHandler PropertyChanged;

	public MQBAdaptationTemplate()
	{
	}

	[JsonConstructor]
	public MQBAdaptationTemplate(int UID, string Name, string Description, string Password, string PasswordHint, IEnumerable<TranslationItem> Translations, AdaptationValueTypes ValueType, string Address, string RequestHeader, string ResponseHeader, int StartByteId, int DataLength, double Multiplier, double Offset, bool IsSigned, bool ReversedByteSet, bool RequiresPro, IEnumerable<MQBAdaptationOption> Options)
	{
		this.Name = Name;
		this.UID = UID;
		this.Description = Description;
		this.Password = Password;
		this.PasswordHint = PasswordHint;
		this.Translations = new ObservableCollection<TranslationItem>(Translations);
		this.ValueType = ValueType;
		this.Address = Address;
		this.RequestHeader = RequestHeader;
		this.ResponseHeader = ResponseHeader;
		this.StartByteId = StartByteId;
		this.DataLength = DataLength;
		this.Multiplier = Multiplier;
		this.Offset = Offset;
		this.IsSigned = IsSigned;
		this.ReversedByteSet = ReversedByteSet;
		this.RequiresPro = RequiresPro;
		this.Options = new ObservableCollection<MQBAdaptationOption>(Options);
	}

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected virtual void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = $"ATSP{Protocol};ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{ResponseHeader}";
		string text = "";
		if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
		{
			text = "ATSP6";
		}
		else if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit)
		{
			text = "ATSP7";
		}
		AfterCommands = "ATFCSM0;ATD;" + text + ";ATE0;ATH1;ATS0";
		if (RequestHeader == "70A")
		{
			BeforeCommands += ";ATSTFF";
			AfterCommands += ";ATSTDEF";
		}
	}

	public virtual async Task<Tuple<byte[], CodingRequestResult>> GetCurrentStateRawData(string password)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		byte[] result = null;
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest = new OBDRequest(READ_MODE + Address, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		string.IsNullOrEmpty(SharedSettings.Current.GetATST());
		OBDRequest item = new OBDRequest(OpenDiagnosticSessionCommand, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest2 = null;
		OBDRequest req_sendKey = null;
		uint uint_pass = 0u;
		if (!string.IsNullOrEmpty(password) && uint.TryParse(password.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out uint_pass))
		{
			req_sendKey = new OBDRequest("2704", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest2 = new OBDRequest("2703", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest2.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
			{
				try
				{
					if (BitConverter.IsLittleEndian)
					{
						Array.Reverse(getSeedData);
					}
					string text = (BitConverter.ToUInt32(getSeedData, 0) + uint_pass).ToString("X8");
					req_sendKey.Command = "2704" + text;
				}
				catch (Exception)
				{
				}
			};
			req_sendKey.ResponseReceived += (OBDRequest request, string data) =>
			{
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
				}
				if (data == null || !data.Contains("6704"))
				{
					codingResult = CodingRequestResult.WrongAccessKey;
					App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				}
			};
		}
		oBDRequest.CheckLength = true;
		oBDRequest.ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
		if (oBDRequest.Header == "7E0" || oBDRequest.Header == "7E1")
		{
			oBDRequest.ForceManualFlowControl = false;
		}
		oBDRequest.ELMFormat = ELMFormat.CAN11bit;
		oBDRequest.ResponseReceived += (OBDRequest getStateReqest2, string response) =>
		{
			switch (GetNegativeCodeFromResponse(getStateReqest2, response))
			{
			case 51:
				codingResult = CodingRequestResult.WrongAccessKey;
				break;
			case 17:
			case 18:
			case 49:
			case 126:
			case 127:
				codingResult = CodingRequestResult.NotSupported;
				break;
			case 34:
			case 129:
			case 130:
			case 131:
			case 132:
			case 133:
			case 134:
			case 135:
			case 136:
			case 137:
			case 138:
			case 139:
			case 140:
			case 141:
			case 143:
			case 145:
			case 146:
			case 147:
			case 148:
			case 240:
			case 241:
			case 242:
			case 243:
			case 244:
			case 245:
			case 246:
			case 247:
			case 248:
			case 249:
			case 250:
			case 251:
			case 252:
			case 253:
			case 254:
				codingResult = CodingRequestResult.WrongConditions;
				break;
			}
		};
		oBDRequest.ResponseReceived += Request_ResponseReceivedCheckForNR78;
		oBDRequest.ResponseDecoded += (OBDRequest getStateReqest3, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data == null || data.Length == 0)
			{
				if (codingResult == CodingRequestResult.UnknownError)
				{
					codingResult = CodingRequestResult.NotSupported;
				}
			}
			else
			{
				codingResult = CodingRequestResult.Success;
			}
			result = data;
		};
		List<OBDRequest> list = new List<OBDRequest>();
		list.Add(item);
		if (oBDRequest2 != null && req_sendKey != null)
		{
			list.Add(oBDRequest2);
			list.Add(req_sendKey);
		}
		list.Add(oBDRequest);
		foreach (OBDRequest item2 in list)
		{
			item2.ELMFormat = ELMFormat.CAN11bit;
		}
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		if (result == null)
		{
			result = new byte[0];
		}
		if (result.Length != 0 && DataLength == 0)
		{
			DataLength = result.Length;
		}
		return new Tuple<byte[], CodingRequestResult>(result, codingResult);
	}

	public int GetNegativeCodeFromResponse(OBDRequest request, string data)
	{
		if (data == null)
		{
			return -1;
		}
		string[] array = OBDDataReader.FilterHexAndNewLineOnly(data).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		string text = request.Command.Substring(0, 2);
		string text2 = "037F" + text;
		ELMFormat eLMFormat = App.OBDReader.CurrentELMFormat;
		int startIndex = 3;
		if (request.ELMFormat != ELMFormat.Unknown && request.ELMFormat != eLMFormat)
		{
			eLMFormat = request.ELMFormat;
		}
		switch (eLMFormat)
		{
		case ELMFormat.CAN11bit:
			startIndex = 3;
			break;
		case ELMFormat.CAN29bit:
			startIndex = 8;
			break;
		}
		for (int num = array.Length - 1; num >= 0; num--)
		{
			string text3 = array[num];
			int num2 = text3.IndexOf(text2, startIndex);
			if (num2 >= 0 && text3.Length >= num2 + text2.Length + 2)
			{
				try
				{
					return BitHelpers.ConvertHexToBytesX(text3.Substring(num2 + text2.Length, 2))[0];
				}
				catch (Exception)
				{
					return -2;
				}
			}
		}
		return 0;
	}

	public void Request_ResponseReceivedCheckForNR78(OBDRequest request, string data)
	{
		request.DoNotDecode = false;
		if (data == null)
		{
			return;
		}
		string text = OBDDataReader.FilterHexAndNewLineOnly(data);
		string text2 = request.Command.Substring(0, 2);
		_ = "037F" + text2 + "11";
		string nr78_string = "037F" + text2 + "78";
		if (text.IndexOf(nr78_string) < 0)
		{
			return;
		}
		data = OBDDataReader.FilterHexAndNewLineOnly(data);
		if (data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length != 1)
		{
			return;
		}
		App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
		request.DoNotDecode = true;
		string[] array = new string[request.BeforeCommands.Length + 2];
		Array.Copy(request.BeforeCommands, array, request.BeforeCommands.Length);
		array[^2] = "ATAT0";
		array[^1] = "ATSTFF";
		string[] array2 = new string[request.AfterCommands.Length + 2];
		Array.Copy(request.AfterCommands, array2, request.AfterCommands.Length);
		array2[^2] = "ATAT" + SharedSettings.Current.AdaptiveTimings;
		string text3 = SharedSettings.Current.GetATST();
		if (string.IsNullOrEmpty(text3))
		{
			text3 = "32";
		}
		array2[^1] = "ATST" + text3;
		request.BeforeCommands = array;
		request.AfterCommands = array2;
		request.ResponseReceived -= Request_ResponseReceivedCheckForNR78;
		request.ResponseReceived += (OBDRequest oBDRequest, string response) =>
		{
			App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
			request.DoNotDecode = false;
			if (response != null && oBDRequest.NR78RepeatCounter <= 3)
			{
				bool flag = false;
				bool flag2 = false;
				if (response != null && response.Contains("NO DATA"))
				{
					flag = true;
				}
				if (!flag)
				{
					string text4 = OBDDataReader.FilterHexAndNewLineOnly(response);
					string[] array3 = text4.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
					if (text4.Contains(nr78_string) && array3.Length == 1)
					{
						flag2 = true;
					}
				}
				if (flag | flag2)
				{
					request.DoNotDecode = true;
					oBDRequest.NR78RepeatCounter++;
					App.OBDReader.InsertRequestInQueue(oBDRequest);
				}
			}
		};
		List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
		queueCopy.Insert(0, request);
		App.OBDReader.ReplaceQueue(queueCopy);
	}

	public virtual async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		string state = "";
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		if (tuple.Item2 != CodingRequestResult.Success && string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(Password) && tuple.Item2 == CodingRequestResult.WrongAccessKey)
		{
			tuple = await GetCurrentStateRawData(Password);
		}
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = CodingRequestResultToString(item);
			return item;
		}
		switch (ValueType)
		{
		case AdaptationValueTypes.OptionType:
			state = ConvertRawDataToOptionType(item2);
			break;
		case AdaptationValueTypes.InputValueType:
			state = ConvertRawDataToInputValue(item2);
			break;
		case AdaptationValueTypes.InputHexDataType:
		case AdaptationValueTypes.MQBLightConfiguration:
		case AdaptationValueTypes.MQBColorList:
			state = BitHelpers.ByteArrayToHexString(item2);
			break;
		case AdaptationValueTypes.InputTextType:
			try
			{
				state = Encoding.ASCII.GetString(item2, StartByteId, DataLength);
			}
			catch (Exception)
			{
				state = UNSUPPORTED_TITLE;
			}
			break;
		}
		CurrentState = state;
		return CodingRequestResult.Success;
	}

	public static string CodingRequestResultToString(CodingRequestResult codingResult)
	{
		switch (codingResult)
		{
		case CodingRequestResult.WrongAccessKey:
			return Translate.GetString("coding_WrongPassword");
		case CodingRequestResult.NotSupported:
			return UNSUPPORTED_TITLE;
		case CodingRequestResult.WrongConditions:
			return Translate.GetString("coding_ConditionsNotCorrect");
		case CodingRequestResult.WrongInputValue:
			return Translate.GetString("coding_WrongInputData");
		case CodingRequestResult.WrongDate:
			return Translate.GetString("coding_WrongDate");
		case CodingRequestResult.WrongDevice:
			return Translate.GetString("coding_WrongDevice");
		case CodingRequestResult.InitialDataIncorrect:
		case CodingRequestResult.InitialDataEmpty:
			return Translate.GetString("coding_InitialDataIncorrect");
		case CodingRequestResult.NoData:
			return "No response from ECU";
		default:
			return codingResult.ToString();
		}
	}

	internal string ConvertRawDataToOptionType(byte[] data)
	{
		foreach (MQBAdaptationOption option in Options)
		{
			if (string.IsNullOrEmpty(option.Value))
			{
				continue;
			}
			if (option.Value.StartsWith("BIT:") || option.Value.StartsWith("BITS:"))
			{
				try
				{
					string[] array = option.Value.Substring(option.Value.IndexOf(':') + 1).Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
					bool flag = true;
					string[] array2 = array;
					for (int num = 0; num < array2.Length; num++)
					{
						string[] array3 = array2[num].Split(new char[2] { ':', '=' }, StringSplitOptions.RemoveEmptyEntries);
						int num2 = int.Parse(array3[0]);
						int bitNumber = int.Parse(array3[1]);
						bool flag2 = int.Parse(array3[2]) == 1;
						if (BitHelpers.GetBit_0_7(data[num2], bitNumber) != flag2)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return option.Title;
					}
				}
				catch (Exception)
				{
				}
				continue;
			}
			try
			{
				byte[] array4 = BitHelpers.ConvertHexToBytesX(option.Value);
				byte[] array5 = new byte[data.Length];
				Array.Copy(data, array5, data.Length);
				Array.Copy(array4, 0, array5, StartByteId, array4.Length);
				if (ArrayHelpers.ArrayEquals(array5, data))
				{
					return option.Title;
				}
			}
			catch (Exception)
			{
			}
		}
		return UNKNOWN_TITLE;
	}

	protected string ConvertRawDataToInputValue(byte[] data)
	{
		if (data.Length < StartByteId + DataLength)
		{
			return UNSUPPORTED_TITLE;
		}
		double num = double.NaN;
		int num2 = DataLength;
		if (num2 == 0)
		{
			num2 = data.Length - StartByteId;
		}
		if (num2 > 4)
		{
			num2 = 4;
		}
		if (IsSigned)
		{
			switch (num2)
			{
			case 1:
				num = (sbyte)data[StartByteId];
				break;
			case 2:
				num = (short)(data[StartByteId] * 256 + data[StartByteId + 1]);
				break;
			case 3:
				num = (sbyte)data[StartByteId] * 65536 + data[StartByteId + 1] * 256 + data[StartByteId + 2];
				break;
			case 4:
			{
				int startByteId = StartByteId;
				num = (data[startByteId++] << 24) | (data[startByteId++] << 16) | (data[startByteId++] << 8) | data[startByteId++];
				break;
			}
			}
		}
		else
		{
			switch (num2)
			{
			case 1:
				num = (int)data[StartByteId];
				break;
			case 2:
				num = data[StartByteId] * 256 + data[StartByteId + 1];
				break;
			case 3:
				num = data[StartByteId] * 65536 + data[StartByteId + 1] * 256 + data[StartByteId + 2];
				break;
			case 4:
			{
				byte[] array = new byte[4];
				Array.Copy(data, StartByteId, array, 0, 4);
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(array);
				}
				num = BitConverter.ToUInt32(array, 0);
				break;
			}
			default:
				num = data[StartByteId] * 256 * 256 * 256 + data[StartByteId + 1] * 256 * 256 + data[StartByteId + 2] * 256 + data[StartByteId + 3];
				break;
			}
		}
		num *= Multiplier;
		return (num + Offset).ToString("0.####");
	}

	protected byte[] ConvertInputValueToByteArray(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return new byte[0];
		}
		if (double.TryParse(input.Trim().Replace(" ", "").Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result))
		{
			byte[] bytes = BitConverter.GetBytes((int)((result - Offset) / Multiplier));
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			if (DataLength == 4)
			{
				return bytes;
			}
			byte[] array = new byte[DataLength];
			Array.Copy(bytes, 4 - DataLength, array, 0, array.Length);
			return array;
		}
		return new byte[0];
	}

	private byte[] ConvertInputHexStringToByteArray(string hex)
	{
		return BitHelpers.ConvertHexToBytesX(OBDDataReader.FilterHexAndNewLineOnly(hex).Replace("\r", "").Replace("\n", "")
			.Trim());
	}

	public static void RequestRetryRequestResponseDelegate(OBDRequest request, string data)
	{
		int num = 0;
		if (request.Keys.TryGetValue("RepeatCounter", out string value))
		{
			num = int.Parse(value, CultureInfo.InvariantCulture);
		}
		if (num <= 3 && data.Contains("NO DATA"))
		{
			request.Keys["RepeatCounter"] = (num + 1).ToString();
			List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
			queueCopy.Insert(0, request);
			App.OBDReader.ReplaceQueue(queueCopy);
		}
	}

	public virtual async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		string checked_value = "";
		if (originalData == null)
		{
			progress?.Report(Translate.GetString("coding_progress_RequestingOriginalData"));
			Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData("");
			if (tuple.Item2 != CodingRequestResult.Success)
			{
				if (string.IsNullOrEmpty(password) || tuple.Item2 != CodingRequestResult.WrongAccessKey)
				{
					return tuple.Item2;
				}
				tuple = await GetCurrentStateRawData(password);
			}
			originalData = tuple.Item1;
		}
		if (string.IsNullOrEmpty(value))
		{
			checked_value = "";
		}
		else
		{
			switch (ValueType)
			{
			case AdaptationValueTypes.OptionType:
			{
				byte[] array4 = originalData;
				byte[] array5 = new byte[array4.Length];
				Array.Copy(array4, 0, array5, 0, array4.Length);
				if (value.StartsWith("BIT:"))
				{
					try
					{
						string[] array6 = value.Substring(4).Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
						for (int num2 = 0; num2 < array6.Length; num2++)
						{
							string[] array7 = array6[num2].Split(new char[2] { ':', '=' }, StringSplitOptions.RemoveEmptyEntries);
							int byteIdx = int.Parse(array7[0]);
							int bitIdx = int.Parse(array7[1]);
							bool bitValue = int.Parse(array7[2]) == 1;
							BitHelpers.SwitchBitInByte(array5, byteIdx, bitIdx, bitValue);
						}
					}
					catch (Exception)
					{
					}
				}
				else
				{
					byte[] array8 = BitHelpers.ConvertHexToBytesX(value);
					try
					{
						Array.Copy(array4, 0, array5, 0, array4.Length);
						Array.Copy(array8, 0, array5, StartByteId, array8.Length);
					}
					catch (Exception)
					{
						return CodingRequestResult.InitialDataIncorrect;
					}
				}
				string text2 = BitHelpers.ByteArrayToHexString(array5);
				if (text2.Length % 2 != 0)
				{
					text2 = "0" + text2;
				}
				checked_value = text2;
				break;
			}
			case AdaptationValueTypes.InputValueType:
			{
				byte[] array9 = ConvertInputValueToByteArray(value);
				if (array9.Length == 0)
				{
					return CodingRequestResult.WrongInputValue;
				}
				byte[] array10 = new byte[originalData.Length];
				try
				{
					Array.Copy(originalData, 0, array10, 0, array10.Length);
					Array.Copy(array9, 0, array10, StartByteId, DataLength);
				}
				catch (Exception)
				{
					return CodingRequestResult.InitialDataIncorrect;
				}
				checked_value = BitHelpers.ByteArrayToHexString(array10);
				break;
			}
			case AdaptationValueTypes.InputHexDataType:
			case AdaptationValueTypes.MQBLightConfiguration:
			case AdaptationValueTypes.MQBColorList:
			{
				string text = OBDDataReader.FilterHexAndNewLineOnly(value).Replace("\r", "").Replace("\n", "")
					.Trim();
				if (text.Length % 2 != 0)
				{
					return CodingRequestResult.WrongInputValue;
				}
				checked_value = text;
				break;
			}
			case AdaptationValueTypes.InputTextType:
			{
				byte[] array = Encoding.ASCII.GetBytes(value);
				if (array.Length == 0)
				{
					return CodingRequestResult.WrongInputValue;
				}
				if (array.Length > DataLength)
				{
					array = array.Take(DataLength).ToArray();
				}
				else if (array.Length < DataLength)
				{
					byte[] array2 = new byte[DataLength - array.Length];
					for (int num = 0; num < array2.Length; num++)
					{
						array2[num] = 0;
					}
					array = array.Concat(array2).ToArray();
				}
				byte[] array3 = new byte[originalData.Length];
				try
				{
					Array.Copy(originalData, 0, array3, 0, array3.Length);
					Array.Copy(array, 0, array3, StartByteId, DataLength);
				}
				catch (Exception)
				{
					return CodingRequestResult.InitialDataIncorrect;
				}
				checked_value = BitHelpers.ByteArrayToHexString(array3);
				break;
			}
			}
		}
		if (skipIfTheSameData && originalData != null && ArrayHelpers.ArrayEquals(BitHelpers.ConvertHexToBytesX(checked_value), originalData))
		{
			CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingLogItem.CodingTypes.MQB, Address, BitHelpers.ByteArrayToHexString(originalData), checked_value, password, RequestHeader, ResponseHeader);
			return CodingRequestResult.Success;
		}
		return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, checked_value);
	}

	protected virtual async Task<CodingRequestResult> WriteDataToECU(string password, string UserFriendlyValue, IProgress<string> progress, byte[] originalData, string checked_value)
	{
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
			data?.Contains("6EF199");
		};
		OBDRequest oBDRequest = new OBDRequest("22F199", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations
		};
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
				progress?.Report(Translate.GetString("coding_progress_ApplyingNewData"));
			}
			else
			{
				App.OBDReader.DebugWrite("\n2EF198_error\n");
				progress?.Report(Translate.GetString("coding_progress_ApplyingNewData"));
			}
		};
		OBDRequest oBDRequest2 = new OBDRequest("22F1A5", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations,
			CheckLength = true
		};
		oBDRequest2.ResponseDecoded += (OBDRequest req_getCoding2, byte[] getCodingData, bool getCodingDataResult, string responseHeader) =>
		{
			if (getCodingData != null && getCodingData.Length != 0)
			{
				string text = BitHelpers.ByteArrayToHexString(getCodingData);
				if (getCodingData.All((byte b2) => b2 == 0))
				{
					text = "0181C8F63039";
				}
				if (text.Length == 6 && req_getCoding2.ForceManualFlowControl)
				{
					req_getCoding2.ForceManualFlowControl = false;
					App.OBDReader.InsertRequestInQueue(req_getCoding2);
					text = "0181C8F63039";
				}
				if (text.Length == 6)
				{
					text = "0181C8F63039";
				}
				string command = "2EF198" + text;
				req_setCodingSequence.Command = command;
			}
			else
			{
				string command2 = "2EF1980181C8F63039";
				req_setCodingSequence.Command = command2;
				if (req_getCoding2.ForceManualFlowControl == SharedSettings.Current.ForceUseManualFlowControlForCodingOperations)
				{
					req_getCoding2.ForceManualFlowControl = !SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
					App.OBDReader.InsertRequestInQueue(req_getCoding2);
				}
			}
		};
		OBDRequest req_set22F1A0 = new OBDRequest("3E", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest3 = new OBDRequest("22F1A0", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			CheckLength = true,
			ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations
		};
		oBDRequest3.ResponseDecoded += (OBDRequest req_get22F1A0_2, byte[] req_get22F1A0Data, bool req_get22F1A0DecodeResult, string req_get22F1A0ResponseHeader) =>
		{
			if (req_get22F1A0Data != null && req_get22F1A0Data.Length != 0)
			{
				string text = BitHelpers.ByteArrayToHexString(req_get22F1A0Data);
				req_set22F1A0.Command = "2EF1A0" + text;
			}
		};
		OBDRequest req_set22F1A1 = new OBDRequest("3E", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest4 = new OBDRequest("22F1A1", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			CheckLength = true,
			ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations
		};
		oBDRequest4.ResponseDecoded += (OBDRequest req_get22F1A1_2, byte[] req_get22F1A1Data, bool req_get22F1A1DecodeResult, string req_get22F1A1ResponseHeader) =>
		{
			if (req_get22F1A1Data != null && req_get22F1A1Data.Length != 0)
			{
				string text = BitHelpers.ByteArrayToHexString(req_get22F1A1Data);
				req_set22F1A1.Command = "2EF1A1" + text;
			}
		};
		bool zero_seed = false;
		OBDRequest oBDRequest5 = null;
		OBDRequest req_sendKey = null;
		uint uint_pass = 0u;
		if (!string.IsNullOrEmpty(password) && uint.TryParse(password.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out uint_pass))
		{
			req_sendKey = new OBDRequest("2704", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest5 = new OBDRequest("2703", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest5.ResponseReceived += (OBDRequest req_getSeed2, string msg) =>
			{
				if (msg != null && msg.Contains("NO DATA") && !req_getSeed2.Keys.ContainsKey("SECOND_TRY"))
				{
					req_getSeed2.Keys.Add("SECOND_TRY", "1");
					App.OBDReader.InsertRequestInQueue(req_getSeed2);
				}
			};
			oBDRequest5.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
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
						string text = (num2 + uint_pass).ToString("X8");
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
		OBDRequest oBDRequest6 = new OBDRequest(WRITE_MODE + Address + checked_value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest6.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data != null)
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
			}
			if (data != null && (data.Contains(WRITE_POSTIVE_RESPONSE + Address) || data.Contains("037F2E78")))
			{
				progress?.Report(Translate.GetString("coding_progress_DataAccepted"));
				codingResult = CodingRequestResult.Success;
			}
			else
			{
				progress?.Report(Translate.GetString("coding_progress_DataRejected"));
				if (data == null)
				{
					codingResult = CodingRequestResult.UnknownError;
				}
				else if (data.Contains("NO DATA"))
				{
					codingResult = CodingRequestResult.NoData;
				}
				else
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
					if (data.Length >= 11 && data.Contains("7F2E"))
					{
						int num2 = data.IndexOf("7F2E");
						int num3 = int.Parse(data.Substring(num2 + 4, 2), NumberStyles.HexNumber);
						if (num3 >= 128 || num3 == 34)
						{
							codingResult = CodingRequestResult.WrongConditions;
						}
						else
						{
							switch (num3)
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
					}
					else
					{
						codingResult = CodingRequestResult.UnknownError;
					}
				}
			}
			semaphore.Release();
		};
		OBDRequest item = new OBDRequest(OpenDiagnosticSessionCommand, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest item2 = new OBDRequest("1040", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest item3 = new OBDRequest("1003", "710", "ATFCSH710;ATFCSD300000;ATFCSM1;ATAL;ATCRA77A", AfterCommands, Repeat: false)
		{
			DoNotDecode = true
		};
		OBDRequest item4 = new OBDRequest("3E80", "700", BeforeCommands, AfterCommands, Repeat: false)
		{
			DoNotDecode = true
		};
		List<OBDRequest> list = new List<OBDRequest>();
		list.Add(item3);
		list.Add(item);
		if (RequestHeader == "773")
		{
			list.Add(item2);
			if (SharedSettings.Current.SendTesterPresentWhileLongUploadTimeVag5f)
			{
				oBDRequest6.Keys.Add("TesterPresent", "ATSH700;023E80;ATSH" + RequestHeader);
			}
		}
		if (!string.IsNullOrEmpty(PreWriteCommands))
		{
			OBDRequest[] collection = (from command in PreWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, false, (IPID)null)
				{
					DoNotDecode = true
				}).ToArray();
			list.AddRange(collection);
		}
		list.Add(oBDRequest);
		oBDRequest.ResponseReceived -= RequestRetryRequestResponseDelegate;
		oBDRequest.ResponseReceived += RequestRetryRequestResponseDelegate;
		list.Add(item4);
		list.Add(oBDRequest2);
		oBDRequest2.ResponseReceived -= RequestRetryRequestResponseDelegate;
		oBDRequest2.ResponseReceived += RequestRetryRequestResponseDelegate;
		list.Add(item4);
		if (oBDRequest5 != null && req_sendKey != null)
		{
			list.Add(oBDRequest5);
			list.Add(req_sendKey);
		}
		list.Add(req_setDate);
		list.Add(req_setCodingSequence);
		if (RequestHeader == "773")
		{
			list.Add(oBDRequest3);
			oBDRequest3.ResponseReceived -= RequestRetryRequestResponseDelegate;
			oBDRequest3.ResponseReceived += RequestRetryRequestResponseDelegate;
			list.Add(item4);
			list.Add(oBDRequest4);
			oBDRequest4.ResponseReceived -= RequestRetryRequestResponseDelegate;
			oBDRequest4.ResponseReceived += RequestRetryRequestResponseDelegate;
			list.Add(item4);
			list.Add(req_set22F1A0);
			req_set22F1A0.ResponseReceived -= RequestRetryRequestResponseDelegate;
			req_set22F1A0.ResponseReceived += RequestRetryRequestResponseDelegate;
			list.Add(item4);
			list.Add(req_set22F1A1);
			req_set22F1A1.ResponseReceived -= RequestRetryRequestResponseDelegate;
			req_set22F1A1.ResponseReceived += RequestRetryRequestResponseDelegate;
			list.Add(item4);
		}
		list.Add(oBDRequest6);
		if (RequestHeader == "7E0" || RequestHeader == "7E1")
		{
			oBDRequest3.ForceManualFlowControl = false;
			oBDRequest4.ForceManualFlowControl = false;
			oBDRequest.ForceManualFlowControl = false;
			oBDRequest2.ForceManualFlowControl = false;
			oBDRequest6.ForceManualFlowControl = false;
		}
		SemaphoreSlim postWriteSemaphore = null;
		if (!string.IsNullOrEmpty(PostWriteCommands))
		{
			OBDRequest[] array = (from command in PostWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, false, (IPID)null)
				{
					DoNotDecode = true
				}).ToArray();
			if (array.Length != 0)
			{
				postWriteSemaphore = new SemaphoreSlim(0, 1);
				array[^1].ResponseReceived += (OBDRequest postreq, string postdata) =>
				{
					postWriteSemaphore.Release();
				};
			}
			OBDRequest[] array2 = array;
			foreach (OBDRequest oBDRequest7 in array2)
			{
				list.Add(item4);
				list.Add(oBDRequest7);
				if (oBDRequest7.Command.StartsWith("22") || oBDRequest7.Command.StartsWith("2E"))
				{
					oBDRequest7.ResponseReceived -= RequestRetryRequestResponseDelegate;
					oBDRequest7.ResponseReceived += RequestRetryRequestResponseDelegate;
				}
			}
		}
		foreach (OBDRequest item5 in list)
		{
			item5.ELMFormat = ELMFormat.CAN11bit;
		}
		CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingLogItem.CodingTypes.MQB, Address, BitHelpers.ByteArrayToHexString(originalData), checked_value, password, RequestHeader, ResponseHeader);
		App.OBDReader.ReplaceQueue(list);
		if (postWriteSemaphore == null)
		{
			await semaphore.WaitAsync();
		}
		else
		{
			InlineArray2<Task> buffer = default;
			buffer[0] = semaphore.WaitAsync();
			buffer[1] = postWriteSemaphore.WaitAsync();
			await Task.WhenAll(buffer);
		}
		return codingResult;
	}

	protected virtual bool CheckForSuccessfullResponse(OBDRequest req, string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return false;
		}
		if (data.Contains("NO DATA"))
		{
			return false;
		}
		string[] source = OBDDataReader.FilterHexAndNewLineOnly(data).Split(new char[2] { '\r', '\n' });
		string nr78pattern = "037F" + req.Command.Substring(0, 2);
		string responseHeader = CAN11bitHelper.GetPossibleResponseHeader(req.Header, SharedSettings.Current.SelectedBrand, req);
		if (source.Any((string line) => line.StartsWith(responseHeader) && line.IndexOf(req.ResponseMarker, 3) >= 0))
		{
			return true;
		}
		if (source.Any((string text) => text.Contains(nr78pattern)))
		{
			return true;
		}
		return false;
	}
}
