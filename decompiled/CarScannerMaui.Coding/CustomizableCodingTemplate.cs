using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Coding.DB.Haval;
using CarScannerMaui.Coding.DB.HyundaiKia;
using CarScannerMaui.Coding.DB.Nissan;
using CarScannerMaui.Coding.DB.PSA;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

public class CustomizableCodingTemplate : ICodingContainer, INotifyPropertyChanged
{
	private int _UID;

	private CodingGroup _Group;

	private bool _HasCurrentState = true;

	private string _Name = "";

	private string _Description = "";

	private string _InnerDescription = "";

	private string _CurrentState = "";

	private bool _PasswordVisible = true;

	private string _Password = "";

	private string _PasswordHint = "";

	private bool _RequiresPro;

	private AdaptationValueTypes _ValueType;

	private string _ReadModeAndAddress = "22";

	private string _WriteModeAndAddress = "2E";

	private bool _MakeChangesToInitialData = true;

	private string _ATST = "96";

	private string _OpenSessionCommand = "";

	private string _CloseSessionCommand = "";

	private string _RequestHeader = "";

	private string _ResponseHeader = "";

	private string _ExtendedAddress = "";

	private string _TesterAddress = "";

	private int _StartByteId;

	private int _DataLength = 1;

	private double _Multiplier = 1.0;

	private bool _ReversedByteSet;

	private double _Offset;

	private bool _IsSigned;

	private string _PreReadCommands = "";

	private string _PreWriteCommands = "";

	private string _PostWriteCommands = "";

	private string _Comment = "";

	private string _Protocol = "";

	[JsonProperty("TRNS")]
	public ObservableCollection<TranslationItem> Translations { get; set; } = new ObservableCollection<TranslationItem>();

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

	public virtual CodingGroup Group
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
			if (string.IsNullOrEmpty(ReadModeAndAddress))
			{
				return false;
			}
			return _HasCurrentState;
		}
		set
		{
			_HasCurrentState = value;
			OnPropertyChanged("HasCurrentState");
		}
	}

	[JsonProperty("NM")]
	public string NameRaw
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
			OnPropertyChanged("Name");
			OnPropertyChanged("NameRaw");
		}
	}

	[JsonIgnore]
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

	[JsonProperty("Description")]
	public string DescriptionRaw
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
			OnPropertyChanged("Description");
			OnPropertyChanged("DescriptionRaw");
		}
	}

	[JsonIgnore]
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

	[JsonProperty("InnerDescription")]
	public string InnerDescriptionRaw
	{
		get
		{
			return _InnerDescription;
		}
		set
		{
			_InnerDescription = value;
			OnPropertyChanged("InnerDescription");
			OnPropertyChanged("InnerDescriptionRaw");
		}
	}

	[JsonIgnore]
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

	[JsonProperty("PWDVIS")]
	public virtual bool PasswordVisible
	{
		get
		{
			return _PasswordVisible;
		}
		set
		{
			_PasswordVisible = value;
			OnPropertyChanged("PasswordVisible");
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

	[JsonProperty("OPTS")]
	public virtual ObservableCollection<MQBAdaptationOption> Options { get; set; } = new ObservableCollection<MQBAdaptationOption>();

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

	[JsonProperty("VT")]
	public virtual AdaptationValueTypes ValueType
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

	[JsonProperty("RMA")]
	public virtual string ReadModeAndAddress
	{
		get
		{
			return _ReadModeAndAddress;
		}
		set
		{
			_ReadModeAndAddress = value;
			OnPropertyChanged("ReadModeAndAddress");
		}
	}

	[JsonProperty("WMA")]
	public string WriteModeAndAddress
	{
		get
		{
			return _WriteModeAndAddress;
		}
		set
		{
			_WriteModeAndAddress = value;
			OnPropertyChanged("WriteModeAndAddress");
		}
	}

	[JsonProperty("MCTID")]
	public bool MakeChangesToInitialData
	{
		get
		{
			return _MakeChangesToInitialData;
		}
		set
		{
			_MakeChangesToInitialData = value;
			OnPropertyChanged("MakeChangesToInitialData");
		}
	}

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

	[JsonIgnore]
	protected virtual string BeforeCommands { get; set; }

	[JsonIgnore]
	protected virtual string AfterCommands { get; set; }

	public string OpenSessionCommand
	{
		get
		{
			return _OpenSessionCommand;
		}
		set
		{
			_OpenSessionCommand = value;
			OnPropertyChanged("OpenSessionCommand");
		}
	}

	public string CloseSessionCommand
	{
		get
		{
			return _CloseSessionCommand;
		}
		set
		{
			_CloseSessionCommand = value;
			OnPropertyChanged("CloseSessionCommand");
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

	[JsonProperty("EA")]
	public string ExtendedAddress
	{
		get
		{
			return _ExtendedAddress;
		}
		set
		{
			_ExtendedAddress = value;
			OnPropertyChanged("ExtendedAddress");
		}
	}

	[JsonProperty("TA")]
	public string TesterAddress
	{
		get
		{
			return _TesterAddress;
		}
		set
		{
			_TesterAddress = value;
			OnPropertyChanged("TesterAddress");
		}
	}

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

	[JsonProperty("PreRead")]
	public string PreReadCommands
	{
		get
		{
			return _PreReadCommands;
		}
		set
		{
			_PreReadCommands = value;
			OnPropertyChanged("PreReadCommands");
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

	[JsonProperty("Comment")]
	public string Comment
	{
		get
		{
			return _Comment;
		}
		set
		{
			_Comment = value;
			OnPropertyChanged("Comment");
		}
	}

	[JsonProperty("Protocol")]
	public string Protocol
	{
		get
		{
			return _Protocol;
		}
		set
		{
			_Protocol = value;
			OnPropertyChanged("Protocol");
		}
	}

	public virtual ELMFormat ELMFormat
	{
		get
		{
			if (RequestHeader == "000")
			{
				return ELMFormat.VwTp20;
			}
			if (string.IsNullOrEmpty(Protocol))
			{
				return App.OBDReader.CurrentELMFormat;
			}
			switch (Protocol)
			{
			case "6":
			case "8":
			case "B":
				return ELMFormat.CAN11bit;
			case "7":
			case "9":
				return ELMFormat.CAN29bit;
			default:
				return ELMFormat.Unknown;
			}
		}
	}

	[JsonIgnore]
	internal IDataPreprocessor PreWriteDataProcessor { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public string GetRequestHeaderForELM327()
	{
		if (RequestHeader.Length == 8)
		{
			return RequestHeader.Substring(2);
		}
		return RequestHeader;
	}

	protected virtual void BuildDefaultBeforeAndAfterCommands()
	{
		string value = (string.IsNullOrEmpty(Protocol) ? "" : ("ATSP" + Protocol + ";"));
		string value2 = ((RequestHeader.Length == 8) ? ("ATCP" + RequestHeader.Substring(0, 2) + ";") : "");
		if (string.IsNullOrEmpty(ExtendedAddress))
		{
			BeforeCommands = $"{value}{value2}ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{ResponseHeader};ATST{ATST}";
			AfterCommands = $"ATFCSM0;ATD;ATSP{SharedSettings.Current.ProtocolNumber};ATE0;ATH1;ATS0;ATSTDEF";
		}
		else
		{
			BeforeCommands = $"{value}{value2}ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{ResponseHeader};ATCEA{ExtendedAddress};ATTA{ExtendedAddress};ATST{ATST}";
			AfterCommands = $"ATFCSM0;ATD;ATSP{SharedSettings.Current.ProtocolNumber};ATE0;ATH1;ATS0;ATSTDEF";
		}
		if (SharedSettings.Current.ShowExperimental && App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && (Protocol == "" || Protocol == "6"))
		{
			if (string.IsNullOrEmpty(ExtendedAddress))
			{
				AfterCommands = "ATFCSM0;ATCAF1;ATAR;ATSTDEF";
			}
			else
			{
				AfterCommands = "ATFCSM0;ATCAF1;ATAR;ATCEA;ATSTDEF";
			}
		}
		if (RequestHeader == "000")
		{
			BeforeCommands = "ATCAF0;ATV1;ATSP6;ATCM000";
			AfterCommands = "ATSPDEF;ATCAF1;ATV0";
		}
	}

	public virtual async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		string checked_value = "";
		if (MakeChangesToInitialData && originalData == null)
		{
			progress?.Report(Translate.GetString("coding_progress_RequestingOriginalData"));
			Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData("");
			if (tuple.Item2 != CodingRequestResult.Success)
			{
				return tuple.Item2;
			}
			originalData = tuple.Item1;
		}
		if (string.IsNullOrEmpty(value))
		{
			checked_value = "";
		}
		else if (MakeChangesToInitialData)
		{
			switch (ValueType)
			{
			case AdaptationValueTypes.OptionType:
			{
				byte[] array7 = originalData;
				byte[] array8 = new byte[array7.Length];
				Array.Copy(array7, 0, array8, 0, array7.Length);
				if (value.StartsWith("BIT:"))
				{
					try
					{
						string[] array9 = value.Substring(4).Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
						for (int num2 = 0; num2 < array9.Length; num2++)
						{
							string[] array10 = array9[num2].Split(new char[2] { ':', '=' }, StringSplitOptions.RemoveEmptyEntries);
							int byteIdx = int.Parse(array10[0]);
							int bitIdx = int.Parse(array10[1]);
							bool bitValue = int.Parse(array10[2]) == 1;
							BitHelpers.SwitchBitInByte(array8, byteIdx, bitIdx, bitValue);
						}
					}
					catch (Exception)
					{
					}
				}
				else
				{
					try
					{
						byte[] array11 = BitHelpers.ConvertHexToBytesX(value);
						Array.Copy(array7, 0, array8, 0, array7.Length);
						Array.Copy(array11, 0, array8, StartByteId, array11.Length);
					}
					catch (Exception)
					{
						return CodingRequestResult.InitialDataIncorrect;
					}
				}
				string text2 = BitHelpers.ByteArrayToHexString(array8);
				if (text2.Length % 2 != 0)
				{
					text2 = "0" + text2;
				}
				checked_value = text2;
				break;
			}
			case AdaptationValueTypes.InputValueType:
			{
				byte[] array5 = ConvertInputValueToByteArray(value);
				if (array5.Length == 0)
				{
					return CodingRequestResult.WrongInputValue;
				}
				byte[] array6 = new byte[originalData.Length];
				try
				{
					Array.Copy(originalData, 0, array6, 0, array6.Length);
					Array.Copy(array5, 0, array6, StartByteId, DataLength);
				}
				catch (Exception)
				{
					return CodingRequestResult.InitialDataIncorrect;
				}
				checked_value = BitHelpers.ByteArrayToHexString(array6);
				break;
			}
			case AdaptationValueTypes.InputHexDataType:
			case AdaptationValueTypes.MQBLightConfiguration:
			case AdaptationValueTypes.MQBColorList:
			case AdaptationValueTypes.TPMS:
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
				byte[] array2 = Encoding.ASCII.GetBytes(value);
				if (array2.Length == 0)
				{
					return CodingRequestResult.WrongInputValue;
				}
				if (array2.Length > DataLength)
				{
					array2 = array2.Take(DataLength).ToArray();
				}
				else if (array2.Length < DataLength)
				{
					byte[] array3 = new byte[DataLength - array2.Length];
					for (int num = 0; num < array3.Length; num++)
					{
						array3[num] = 0;
					}
					array2 = array2.Concat(array3).ToArray();
				}
				byte[] array4 = new byte[originalData.Length];
				try
				{
					Array.Copy(originalData, 0, array4, 0, array4.Length);
					Array.Copy(array2, 0, array4, StartByteId, DataLength);
				}
				catch (Exception)
				{
					return CodingRequestResult.InitialDataIncorrect;
				}
				checked_value = BitHelpers.ByteArrayToHexString(array4);
				break;
			}
			case AdaptationValueTypes.InputFloatIEEE754:
			{
				byte[] bytes = BitConverter.GetBytes(float.Parse(value.Replace(".", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator).Replace(",", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator), CultureInfo.InvariantCulture));
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(bytes);
				}
				if (bytes.Length == 0)
				{
					return CodingRequestResult.WrongInputValue;
				}
				byte[] array = new byte[originalData.Length];
				try
				{
					Array.Copy(originalData, 0, array, 0, array.Length);
					Array.Copy(bytes, 0, array, StartByteId, DataLength);
				}
				catch (Exception)
				{
					return CodingRequestResult.InitialDataIncorrect;
				}
				checked_value = BitHelpers.ByteArrayToHexString(array);
				break;
			}
			}
			if (PreWriteDataProcessor != null)
			{
				try
				{
					byte[] input = BitHelpers.ConvertHexToBytesX(checked_value);
					byte[] bytes2 = PreWriteDataProcessor.ProcessData(input);
					checked_value = BitHelpers.ByteArrayToHexString(bytes2);
				}
				catch (Exception)
				{
				}
			}
		}
		else
		{
			switch (ValueType)
			{
			case AdaptationValueTypes.OptionType:
			case AdaptationValueTypes.InputHexDataType:
			case AdaptationValueTypes.ToyotaTPMSSensor:
			case AdaptationValueTypes.TPMS:
				checked_value = value;
				break;
			case AdaptationValueTypes.InputTextType:
			{
				byte[] bytes4 = Encoding.ASCII.GetBytes(value);
				checked_value = BitHelpers.ByteArrayToHexString(bytes4);
				break;
			}
			case AdaptationValueTypes.InputValueType:
			{
				byte[] array12 = ConvertInputValueToByteArray(value);
				if (array12.Length == 0)
				{
					return CodingRequestResult.WrongInputValue;
				}
				checked_value = BitHelpers.ByteArrayToHexString(array12);
				break;
			}
			case AdaptationValueTypes.InputFloatIEEE754:
			{
				byte[] bytes3 = BitConverter.GetBytes(float.Parse(value.Replace(".", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator).Replace(",", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator), CultureInfo.InvariantCulture));
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(bytes3);
				}
				if (bytes3.Length == 0)
				{
					return CodingRequestResult.WrongInputValue;
				}
				checked_value = BitHelpers.ByteArrayToHexString(bytes3);
				break;
			}
			}
		}
		if (skipIfTheSameData && MakeChangesToInitialData && originalData != null)
		{
			byte[] arr;
			try
			{
				arr = BitHelpers.ConvertHexToBytesX(checked_value);
			}
			catch (Exception)
			{
				return CodingRequestResult.WrongInputValue;
			}
			if (ArrayHelpers.ArrayEquals(arr, originalData))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("Protocol", Protocol);
				dictionary.Add("ExtendedAddress", ExtendedAddress);
				dictionary.Add("TesterAddress", TesterAddress);
				CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingLogItem.CodingTypes.CustomizableCodingTemplate, WriteModeAndAddress, BitHelpers.ByteArrayToHexString(originalData), checked_value, password, RequestHeader, ResponseHeader, OpenSessionCommand, PreWriteCommands, PostWriteCommands, ATST, dictionary, PreReadCommands);
				return CodingRequestResult.Success;
			}
		}
		return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, checked_value);
	}

	public virtual async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		string state = "";
		if (string.IsNullOrEmpty(ReadModeAndAddress))
		{
			return CodingRequestResult.Success;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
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
				state = ((DataLength != 0) ? Encoding.ASCII.GetString(item2, StartByteId, DataLength) : Encoding.ASCII.GetString(item2, StartByteId, item2.Length - StartByteId));
			}
			catch (Exception)
			{
				state = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			}
			break;
		case AdaptationValueTypes.InputFloatIEEE754:
		{
			if (item2.Length < StartByteId + DataLength)
			{
				state = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
				break;
			}
			byte[] array = new byte[4];
			Array.Copy(item2, StartByteId, array, 0, array.Length);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			state = BitConverter.ToSingle(array, 0).ToString(CultureInfo.InvariantCulture);
			break;
		}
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
			return MQBAdaptationTemplate.UNSUPPORTED_TITLE;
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

	private void SetRenaultOpenSessionFix(OBDRequest openSessionRequest)
	{
		if (openSessionRequest != null && (SharedSettings.Current.SelectedBrand == "Renault" || SharedSettings.Current.SelectedBrand == "Лада" || SharedSettings.Current.SelectedBrand == "Lada" || SharedSettings.Current.SelectedBrand == "Dacia" || SharedSettings.Current.SelectedBrand == "VAZ" || SharedSettings.Current.SelectedBrand == "ВАЗ") && openSessionRequest.Command == "10C0")
		{
			openSessionRequest.ResponseReceived += OpenSessionRequest_RenaulFix_ResponseReceived;
		}
	}

	private void OpenSessionRequest_RenaulFix_ResponseReceived(OBDRequest request, string data)
	{
		if (data != null && OBDDataReader.FilterHexAndNewLineOnly(data).Contains("7F1012"))
		{
			OpenSessionCommand = "1003";
			request.Command = "1003";
			request.ResponseMarker = "50";
			request.ResponseReceived -= OpenSessionRequest_RenaulFix_ResponseReceived;
			App.OBDReader.InsertRequestInQueue(request);
		}
	}

	public virtual async Task<Tuple<byte[], CodingRequestResult>> GetCurrentStateRawData(string password)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest getStateReqest = new OBDRequest(ReadModeAndAddress, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		string text = SharedSettings.Current.GetATST();
		if (string.IsNullOrEmpty(text))
		{
			text = "32";
		}
		OBDRequest getStateReqestforNR78 = new OBDRequest(ReadModeAndAddress, GetRequestHeaderForELM327(), "ATAT0;ATSTFF;" + BeforeCommands, "ATAT" + SharedSettings.Current.AdaptiveTimings + ";ATST" + text + ";" + AfterCommands, Repeat: false);
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest(OpenSessionCommand, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		SetRenaultOpenSessionFix(oBDRequest);
		if (!SharedSettings.Current.ShowExperimental)
		{
			getStateReqest.ResponseReceived += (OBDRequest request, string data) =>
			{
				string value = "7F" + request.Command.Substring(0, 2) + "78";
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
				}
				if (data != null && data.IndexOf(value) >= 0)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
					if (data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length == 1)
					{
						getStateReqest.DoNotDecode = true;
						App.OBDReader.AddRequestToQueue(getStateReqestforNR78);
					}
				}
			};
		}
		else
		{
			getStateReqest.ResponseReceived += Request_ResponseReceivedCheckForNR78;
		}
		byte[] result = null;
		getStateReqest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data == null || data.Length == 0)
			{
				codingResult = CodingRequestResult.NotSupported;
			}
			else
			{
				codingResult = CodingRequestResult.Success;
			}
			result = data;
			semaphore.Release();
		};
		getStateReqestforNR78.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data == null || data.Length == 0)
			{
				codingResult = CodingRequestResult.NotSupported;
			}
			else
			{
				codingResult = CodingRequestResult.Success;
			}
			result = data;
			semaphore.Release();
		};
		getStateReqest.CheckLength = true;
		getStateReqestforNR78.CheckLength = true;
		List<OBDRequest> list = new List<OBDRequest>();
		if (!string.IsNullOrEmpty(oBDRequest.Command))
		{
			list.Add(oBDRequest);
		}
		if (!string.IsNullOrEmpty(PreReadCommands))
		{
			if (VagUnitHelper.IsVag(SharedSettings.Current.SelectedBrand))
			{
				List<OBDRequest> requestsFromStringCommands = MQBParametrizeBase.GetRequestsFromStringCommands(PreReadCommands, password, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands);
				list.AddRange(requestsFromStringCommands);
			}
			else
			{
				OBDRequest[] collection = (from command in PreReadCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
					select new OBDRequest(command, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
					{
						DoNotDecode = true
					}).ToArray();
				list.AddRange(collection);
			}
		}
		list.Add(getStateReqest);
		foreach (OBDRequest item in list)
		{
			item.ELMFormat = ELMFormat;
			item.ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
			string selectedBrand = SharedSettings.Current.SelectedBrand;
			switch (selectedBrand)
			{
			case "Kia":
			case "Hyundai":
			case "Genesis":
				item.ForceManualFlowControl = false;
				break;
			}
			if (VagUnitHelper.IsVag(selectedBrand) && (item.Header == "7E0" || item.Header == "7E1"))
			{
				item.ForceManualFlowControl = false;
			}
		}
		App.OBDReader.ReplaceQueue(list);
		await semaphore.WaitAsync();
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

	public void Request_ResponseReceivedCheckForNR78(OBDRequest request, string data)
	{
		request.DoNotDecode = false;
		if (data == null)
		{
			return;
		}
		string text = OBDDataReader.FilterHexAndNewLineOnly(data);
		string text2 = request.Command;
		if (text2.StartsWith("VWTP:", StringComparison.OrdinalIgnoreCase))
		{
			int num = text2.IndexOf(':', 5);
			if (num > 0)
			{
				text2 = text2.Substring(num + 1);
			}
		}
		string text3 = text2.Substring(0, 2);
		_ = "037F" + text3 + "11";
		string nr78_string = "037F" + text3 + "78";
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
		string text4 = SharedSettings.Current.GetATST();
		if (string.IsNullOrEmpty(text4))
		{
			text4 = "32";
		}
		array2[^1] = "ATST" + text4;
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
					string text5 = OBDDataReader.FilterHexAndNewLineOnly(response);
					string[] array3 = text5.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
					if (text5.Contains(nr78_string) && array3.Length == 1)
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

	protected virtual async Task<CodingRequestResult> WriteDataToECU(string password, string UserFriendlyValue, IProgress<string> progress, byte[] originalData, string checked_value)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest(WriteModeAndAddress + checked_value, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest(OpenSessionCommand, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		SetRenaultOpenSessionFix(oBDRequest2);
		List<OBDRequest> list = new List<OBDRequest>();
		string selectedBrand = SharedSettings.Current.SelectedBrand;
		if (!string.IsNullOrEmpty(oBDRequest2.Command))
		{
			list.Add(oBDRequest2);
		}
		if (!string.IsNullOrEmpty(PreWriteCommands))
		{
			if (VagUnitHelper.IsVag(selectedBrand))
			{
				List<OBDRequest> requestsFromStringCommands = MQBParametrizeBase.GetRequestsFromStringCommands(PreWriteCommands, password, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands);
				list.AddRange(requestsFromStringCommands);
			}
			else
			{
				switch (selectedBrand)
				{
				case "Haval":
				case "Hover":
				case "Great Wall":
				{
					OBDRequest[] array3 = (from command in PreWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
						select new OBDRequest(command, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
						{
							DoNotDecode = true
						}).ToArray();
					OBDRequest[] array2 = array3;
					foreach (OBDRequest obj in array2)
					{
						DashboardPasswordGenerator.SetPasswordDecodeFor2701(obj);
						HutSecurityAccess.SetPasswordDecodeFor2701(obj, password);
					}
					list.AddRange(array3);
					break;
				}
				case "Nissan":
					if (SharedSettings.Current.ProfileUpdateAlias == "7e2905bfa3eb488bad22f6fd955496f5")
					{
						OBDRequest[] array = (from command in PreWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
							select new OBDRequest(command, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
							{
								DoNotDecode = true
							}).ToArray();
						OBDRequest[] array2 = array;
						for (int num = 0; num < array2.Length; num++)
						{
							NissanLeafBatterySoHCountersReset.SetPasswordDecodeFor2701(array2[num]);
						}
						list.AddRange(array);
						break;
					}
					goto default;
				default:
					switch (selectedBrand)
					{
					case "Hyundai":
					case "Genesis":
					case "Kia":
					{
						OBDRequest[] array5 = (from command in PreWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
							select new OBDRequest(command, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
							{
								DoNotDecode = true
							}).ToArray();
						OBDRequest[] array2 = array5;
						foreach (OBDRequest obj2 in array2)
						{
							KiaUMCRDI27Generator.SetPasswordDecodeFor2701(obj2);
							KiaDashboardSeed27Generator.SetPasswordDecodeFor2701(obj2);
							KiaBCM27Generator.SetPasswordDecodeFor2711(obj2);
						}
						list.AddRange(array5);
						break;
					}
					case "Peugeot":
					case "Citroen":
					case "DS":
					{
						OBDRequest[] array4 = (from command in PreWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
							select new OBDRequest(command, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
							{
								DoNotDecode = true
							}).ToArray();
						OBDRequest[] array2 = array4;
						for (int num = 0; num < array2.Length; num++)
						{
							PSA_SeedKeyGenerator.SetPasswordDecodeFor2703(array2[num], password);
						}
						list.AddRange(array4);
						break;
					}
					default:
					{
						OBDRequest[] collection = (from command in PreWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
							select new OBDRequest(command, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
							{
								DoNotDecode = true
							}).ToArray();
						list.AddRange(collection);
						break;
					}
					}
					break;
				}
			}
		}
		list.Add(oBDRequest);
		List<OBDRequest> postWriteRequests = new List<OBDRequest>();
		if (!string.IsNullOrEmpty(PostWriteCommands))
		{
			if (VagUnitHelper.IsVag(selectedBrand))
			{
				List<OBDRequest> requestsFromStringCommands2 = MQBParametrizeBase.GetRequestsFromStringCommands(PostWriteCommands, password, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands);
				postWriteRequests.AddRange(requestsFromStringCommands2);
			}
			else if (selectedBrand == "Renault" || selectedBrand == "Dacia")
			{
				if (PostWriteCommands == "1103")
				{
					OBDRequest oBDRequest3 = new OBDRequest("1103", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
					{
						DoNotDecode = true
					};
					postWriteRequests.Add(oBDRequest3);
					oBDRequest3.ResponseReceived += RenaultResetReq_ResponseReceived;
				}
				else
				{
					postWriteRequests.AddRange((from command in PostWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
						select new OBDRequest(command, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
						{
							DoNotDecode = true
						}).ToArray());
				}
			}
			else
			{
				postWriteRequests.AddRange((from command in PostWriteCommands.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
					select new OBDRequest(command, GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, false, (IPID)null)
					{
						DoNotDecode = true
					}).ToArray());
			}
		}
		foreach (OBDRequest item in list)
		{
			item.ELMFormat = ELMFormat;
		}
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			string text = request.Command;
			if (text != null)
			{
				if (text.StartsWith("VWTP:", StringComparison.OrdinalIgnoreCase))
				{
					int num2 = text.IndexOf(':', 5);
					if (num2 > 0)
					{
						text = text.Substring(num2 + 1);
					}
				}
				string text2 = text.Substring(0, 2);
				string text3 = (int.Parse(text2, NumberStyles.HexNumber) + 64).ToString("X2");
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
				}
				string text4 = text3;
				if (WriteModeAndAddress != null && WriteModeAndAddress.Length >= 2)
				{
					text4 += WriteModeAndAddress.Substring(2);
				}
				if (data != null && (data.Contains(text4) || data.Contains("037F" + text2 + "78") || data.Contains(request.ResponseMarker) || MQBEasyCodingItem.MatchPattern(data, $"*{ResponseHeader}*{text3}*")))
				{
					progress?.Report(Translate.GetString("coding_progress_DataAccepted"));
					codingResult = CodingRequestResult.Success;
					if (postWriteRequests.Count > 0)
					{
						foreach (OBDRequest item2 in postWriteRequests)
						{
							item2.DoNotDecode = true;
						}
						App.OBDReader.ReplaceQueue(postWriteRequests);
					}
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
						if (data.Length >= 11 && data.Contains("7F" + text2))
						{
							int num3 = data.IndexOf("7F" + text2);
							int num4 = int.Parse(data.Substring(num3 + 4, 2), NumberStyles.HexNumber);
							if (num4 >= 128 || num4 == 34)
							{
								codingResult = CodingRequestResult.WrongConditions;
							}
							else
							{
								switch (num4)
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
					App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				}
			}
		};
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		if (codingResult == CodingRequestResult.Success && MakeChangesToInitialData && !string.IsNullOrEmpty(ReadModeAndAddress) && WriteModeAndAddress.Substring(2) == ReadModeAndAddress.Substring(2))
		{
			if (PreWriteDataProcessor != null)
			{
				originalData = PreWriteDataProcessor.ProcessData(originalData);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Protocol", Protocol);
			CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingLogItem.CodingTypes.CustomizableCodingTemplate, WriteModeAndAddress, BitHelpers.ByteArrayToHexString(originalData), checked_value, password, RequestHeader, ResponseHeader, OpenSessionCommand, PreWriteCommands, PostWriteCommands, ATST, dictionary, PreReadCommands);
		}
		if (string.IsNullOrEmpty(ReadModeAndAddress) && postWriteRequests.Count > 0 && postWriteRequests[postWriteRequests.Count - 1] != null && postWriteRequests[postWriteRequests.Count - 1].Command.StartsWith("3E"))
		{
			OBDRequest oBDRequest4 = postWriteRequests[postWriteRequests.Count - 1];
			oBDRequest4.Repeat = true;
			App.OBDReader.ReplaceQueue(oBDRequest4);
		}
		return codingResult;
	}

	private void RenaultResetReq_ResponseReceived(OBDRequest request, string data)
	{
		int result = 1;
		if (request.Keys.TryGetValue("RenaultResetReq_ResponseReceived", out string value))
		{
			int.TryParse(value, CultureInfo.InvariantCulture, out result);
		}
		if (result < 5)
		{
			result++;
			request.Keys["RenaultResetReq_ResponseReceived"] = result.ToString(CultureInfo.InvariantCulture);
			if (data == null || data.Contains("NO DATA") || data.Contains("7F1121"))
			{
				Task.Delay(result * 100).Wait();
				App.OBDReader.InsertRequestInQueue(request);
			}
		}
	}

	protected string ConvertRawDataToInputValue(byte[] data)
	{
		if (data.Length < StartByteId + DataLength)
		{
			return MQBAdaptationTemplate.UNSUPPORTED_TITLE;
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

	private string ConvertRawDataToOptionType(byte[] data)
	{
		foreach (MQBAdaptationOption option in Options)
		{
			string text = option.Value;
			if (MakeChangesToInitialData)
			{
				if (!string.IsNullOrEmpty(option.ReadOnlyValue))
				{
					text = option.ReadOnlyValue;
				}
			}
			else
			{
				text = option.ReadOnlyValue;
			}
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			if (text.StartsWith("BIT:") || text.StartsWith("BITS:"))
			{
				try
				{
					string[] array = text.Substring(text.IndexOf(':') + 1).Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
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
				byte[] array4 = BitHelpers.ConvertHexToBytesX(text);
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
		return MQBAdaptationTemplate.UNKNOWN_TITLE;
	}

	private string GetPositiveResponse(string mode)
	{
		int num = BitHelpers.ConvertHexToInt(mode);
		return (num + 64).ToString("X2");
	}
}
