using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

internal class KWP2000Coding : MQBAdaptationTemplate
{
	protected virtual string ReadService => "21";

	public override bool PasswordVisible
	{
		get
		{
			return false;
		}
		set
		{
			base.PasswordVisible = value;
		}
	}

	protected virtual CodingLogItem.CodingTypes CodingType => CodingLogItem.CodingTypes.KWP2000;

	protected virtual string WriteCommand => "3B";

	protected virtual string OpenSessionCommand
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	protected virtual string CloseSessionCommand
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	protected virtual string ExtendedAddress { get; set; } = "";

	[JsonConstructor]
	public KWP2000Coding(int UID, string Name, string Description, string Password, string PasswordHint, IEnumerable<TranslationItem> Translations, AdaptationValueTypes ValueType, string Address, string RequestHeader, string ResponseHeader, int StartByteId, int DataLength, double Multiplier, double Offset, bool IsSigned, bool ReversedByteSet, bool RequiresPro, IEnumerable<MQBAdaptationOption> Options)
	{
		base.Name = Name;
		base.UID = UID;
		base.Description = Description;
		this.Password = Password;
		base.PasswordHint = PasswordHint;
		base.Translations = new ObservableCollection<TranslationItem>(Translations);
		base.ValueType = ValueType;
		base.Address = Address;
		base.RequestHeader = RequestHeader;
		base.ResponseHeader = ResponseHeader;
		base.StartByteId = StartByteId;
		base.DataLength = DataLength;
		base.Multiplier = Multiplier;
		base.Offset = Offset;
		base.IsSigned = IsSigned;
		base.ReversedByteSet = ReversedByteSet;
		this.RequiresPro = RequiresPro;
		base.Options = new ObservableCollection<MQBAdaptationOption>(Options);
		if (base.RequestHeader.Contains('-') || base.RequestHeader.Contains(":"))
		{
			string[] array = base.RequestHeader.Split(new char[2] { '-', ':' }, StringSplitOptions.RemoveEmptyEntries);
			base.RequestHeader = array[0];
			ExtendedAddress = array[1];
		}
	}

	protected virtual OBDRequest[] GetAccessKeysRequests(string password, IProgress<string> progress, Action wrongPasswordCallback)
	{
		return new OBDRequest[0];
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		if (string.IsNullOrEmpty(ExtendedAddress))
		{
			BeforeCommands = "ATFCSH" + RequestHeader + ";ATFCSD300000;ATFCSM1;ATAL;ATCRA" + ResponseHeader;
			AfterCommands = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0";
			return;
		}
		BeforeCommands = $"ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{ResponseHeader};ATCEA{ExtendedAddress};ATTA{ExtendedAddress}";
		AfterCommands = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0";
	}

	public override async Task<Tuple<byte[], CodingRequestResult>> GetCurrentStateRawData(string password)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		string text = SharedSettings.Current.GetATST();
		if (string.IsNullOrEmpty(text))
		{
			text = "32";
		}
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest getStateReqest = new OBDRequest(ReadService + Address, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest getStateReqestforNR78 = new OBDRequest(ReadService + Address, RequestHeader, "ATAT0;ATSTFF;" + BeforeCommands, "ATAT" + SharedSettings.Current.AdaptiveTimings + ";ATST" + text + ";" + AfterCommands, Repeat: false);
		List<OBDRequest> list = new List<OBDRequest>();
		if (!string.IsNullOrEmpty(OpenSessionCommand))
		{
			OBDRequest[] collection = (from command in OpenSessionCommand.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
				{
					DoNotDecode = true
				}).ToArray();
			list.AddRange(collection);
		}
		List<OBDRequest> closeDiagnosticSessionRequests = new List<OBDRequest>();
		if (!string.IsNullOrEmpty(CloseSessionCommand))
		{
			OBDRequest[] array = (from command in CloseSessionCommand.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
				{
					DoNotDecode = true
				}).ToArray();
			if (array.Length != 0)
			{
				array[^1].ResponseReceived += (OBDRequest request, string data) =>
				{
					semaphore.Release();
				};
			}
			closeDiagnosticSessionRequests.AddRange(array);
		}
		getStateReqest.ResponseReceived += (OBDRequest request, string data) =>
		{
			string value2 = "7F" + request.Command.Substring(0, 2) + "78";
			if (data.IndexOf(value2) >= 0)
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
				if (data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length == 1)
				{
					getStateReqest.DoNotDecode = true;
					List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
					queueCopy.Insert(0, getStateReqestforNR78);
					App.OBDReader.ReplaceQueue(queueCopy);
				}
			}
		};
		getStateReqest.ELMFormat = ELMFormat.CAN11bit;
		getStateReqest.ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
		byte[] result = null;
		ResponseDecodedDelegate value = (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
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
			if (closeDiagnosticSessionRequests.Count == 0)
			{
				semaphore.Release();
			}
		};
		getStateReqest.ResponseDecoded += value;
		getStateReqestforNR78.ResponseDecoded += value;
		List<OBDRequest> list2 = new List<OBDRequest>();
		if (list.Count > 0)
		{
			list2.AddRange(list);
		}
		list2.Add(getStateReqest);
		if (closeDiagnosticSessionRequests.Count > 0)
		{
			list2.AddRange(closeDiagnosticSessionRequests);
		}
		foreach (OBDRequest item in list2)
		{
			item.ELMFormat = ELMFormat.CAN11bit;
		}
		App.OBDReader.ReplaceQueue(list2);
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

	protected override async Task<CodingRequestResult> WriteDataToECU(string password, string UserFriendlyValue, IProgress<string> progress, byte[] originalData, string checked_value)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		List<OBDRequest> list = new List<OBDRequest>();
		if (!string.IsNullOrEmpty(OpenSessionCommand))
		{
			OBDRequest[] collection = (from command in OpenSessionCommand.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
				{
					DoNotDecode = true
				}).ToArray();
			list.AddRange(collection);
		}
		List<OBDRequest> closeDiagnosticSessionRequests = new List<OBDRequest>();
		if (!string.IsNullOrEmpty(CloseSessionCommand))
		{
			OBDRequest[] array = (from command in CloseSessionCommand.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
				{
					DoNotDecode = true
				}).ToArray();
			if (array.Length != 0)
			{
				array[^1].ResponseReceived += (OBDRequest request, string data) =>
				{
					semaphore.Release();
				};
			}
			closeDiagnosticSessionRequests.AddRange(array);
		}
		OBDRequest oBDRequest = new OBDRequest(WriteCommand + Address + checked_value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			string text = (int.Parse(WriteCommand, NumberStyles.HexNumber) + 64).ToString("X2");
			if (data.Contains(text + Address) || data.Contains("7F" + WriteCommand + "78"))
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
				else
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
					if (data.Length >= 11 && data.Contains("7F" + WriteCommand))
					{
						int num = data.IndexOf("7F" + WriteCommand);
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
					}
					else
					{
						codingResult = CodingRequestResult.UnknownError;
					}
				}
			}
			if (closeDiagnosticSessionRequests.Count == 0)
			{
				semaphore.Release();
			}
		};
		List<OBDRequest> list2 = new List<OBDRequest>();
		if (list.Count > 0)
		{
			list2.AddRange(list);
		}
		OBDRequest[] accessKeysRequests = GetAccessKeysRequests(password, progress, () =>
		{
			if (!SharedSettings.Current.IgnoreCodingErrors)
			{
				codingResult = CodingRequestResult.WrongAccessKey;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
		});
		if (accessKeysRequests != null)
		{
			list2.AddRange(accessKeysRequests);
		}
		list2.Add(oBDRequest);
		if (closeDiagnosticSessionRequests.Count > 0)
		{
			list2.AddRange(closeDiagnosticSessionRequests);
		}
		foreach (OBDRequest item in list2)
		{
			item.ELMFormat = ELMFormat.CAN11bit;
		}
		CodingLogItem.RecordToLog(Name, UserFriendlyValue, CodingType, Address, BitHelpers.ByteArrayToHexString(originalData), checked_value, password, string.IsNullOrEmpty(ExtendedAddress) ? RequestHeader : (RequestHeader + "-" + ExtendedAddress), ResponseHeader);
		App.OBDReader.ReplaceQueue(list2);
		await semaphore.WaitAsync();
		return codingResult;
	}
}
