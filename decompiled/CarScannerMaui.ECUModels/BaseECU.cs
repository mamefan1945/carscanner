using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.ECUModels;

public abstract class BaseECU : ObservableCollection<DTCItemV2>, IECU, IList<DTCItemV2>, ICollection<DTCItemV2>, IEnumerable<DTCItemV2>, IEnumerable, INotifyPropertyChanged
{
	private bool _Highlighted;

	private bool _ECUExists;

	private bool _IsSelected = true;

	protected CancellationToken cancellationToken = CancellationToken.None;

	private string _ECUInfo = "";

	public static string ECU_ENGINE_NAME => Translate.GetString("ecu_Engine");

	public static string ECU_TRANSMISSION_NAME => Translate.GetString("ecu_Transmission");

	public static string ECU_ABS_NAME => Translate.GetString("ecu_Abs");

	public abstract ELMFormat ELMFormat { get; }

	public virtual int Protocol { get; set; }

	public virtual string Name { get; set; } = "";

	public virtual string ShortName => Name;

	public virtual string RequestHeader { get; set; } = "";

	public virtual string ResponseHeader { get; set; } = "";

	public virtual string ExtendedAddress { get; set; } = "";

	public virtual string TesterAddress { get; set; } = "";

	public virtual List<string> ReadDTCCommands { get; set; } = new List<string>();

	public virtual List<string> ClearDTCCommands { get; set; } = new List<string>();

	public virtual List<string> OpenSessionCommands { get; set; } = new List<string>(0);

	public virtual List<string> CloseSessionCommands { get; set; } = new List<string>(0);

	public Dictionary<string, string> IdentsASCII { get; set; } = new Dictionary<string, string>();

	public Dictionary<string, string> IdentsHEX { get; set; } = new Dictionary<string, string>();

	public bool Highlighted
	{
		get
		{
			return _Highlighted;
		}
		set
		{
			if (value != _Highlighted)
			{
				_Highlighted = value;
				OnPropertyChanged(new PropertyChangedEventArgs("Highlighted"));
			}
		}
	}

	public virtual bool ECUExists
	{
		get
		{
			return _ECUExists;
		}
		protected set
		{
			_ECUExists = value;
			OnPropertyChanged(new PropertyChangedEventArgs("ECUExists"));
		}
	}

	public virtual bool IsSelected
	{
		get
		{
			return _IsSelected;
		}
		set
		{
			_IsSelected = value;
			OnPropertyChanged(new PropertyChangedEventArgs("IsSelected"));
		}
	}

	public virtual List<DTCItemV2> DTCCollection { get; } = new List<DTCItemV2>();

	public virtual bool RemoveOtherRequestsIfUDSReadResponded { get; set; } = true;

	public virtual bool TestELMDevice { get; set; }

	public virtual bool CycleThroughOpenSessionCommands { get; set; }

	public string ECUInfo
	{
		get
		{
			return _ECUInfo;
		}
		set
		{
			if (_ECUInfo != value)
			{
				_ECUInfo = value;
				OnPropertyChanged(new PropertyChangedEventArgs("ECUInfo"));
			}
		}
	}

	protected virtual bool BadELMDetected { get; set; }

	public virtual async Task ClearDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		cancellationToken = token;
		OBDRequest[] array = GetDTCClearRequests();
		bool succcess = false;
		OBDRequest[] array2 = array;
		foreach (OBDRequest request in array2)
		{
			request.ResponseReceived += (OBDRequest req, string response) =>
			{
				string negativeResponseCode = CAN11bitHelper.GetNegativeResponseCode(req, response);
				if ((negativeResponseCode == "0" && response != null && response.Contains(request.ResponseMarker)) || negativeResponseCode == "78")
				{
					succcess = true;
				}
			};
		}
		if (TestELMDevice && !string.IsNullOrEmpty(RequestHeader))
		{
			OBDRequest aTSHTestRequest = GetATSHTestRequest(otherECUs, badELMDetectedCallback);
			OBDRequest aTFCTestRequest = GetATFCTestRequest(otherECUs, badELMDetectedCallback);
			array = new OBDRequest[2] { aTSHTestRequest, aTFCTestRequest }.Concat(array).ToArray();
		}
		App.OBDReader.ReplaceQueue(array);
		await App.OBDReader.WaitForCommandQueue();
		if (!SharedSettings.Current.UseDefaultInit)
		{
			OBDRequest pingRequest = App.OBDReader.GetPingRequest();
			App.OBDReader.ReplaceQueue(pingRequest);
			await App.OBDReader.WaitForCommandQueue();
		}
		cancellationToken = CancellationToken.None;
	}

	protected virtual OBDRequest GetATSHTestRequest(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback)
	{
		OBDRequest oBDRequest = new OBDRequest("ATSH" + RequestHeader, "", new string[1] { "ATSP" + Protocol.ToString("X1") }, new string[0], Repeat: false);
		oBDRequest.DoNotDecode = true;
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("?"))
			{
				App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2.Header == RequestHeader);
				foreach (IECU otherECU in otherECUs)
				{
					if (!string.IsNullOrEmpty(otherECU.RequestHeader) || !string.IsNullOrEmpty(otherECU.ExtendedAddress))
					{
						otherECU.IsSelected = false;
						otherECU.Reset();
						BadELMDetected = true;
					}
				}
				MainThreadHelper.InvokeOnMainThread(() =>
				{
					badELMDetectedCallback?.Invoke();
				});
			}
		};
		return oBDRequest;
	}

	protected virtual OBDRequest GetATFCTestRequest(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback)
	{
		OBDRequest oBDRequest = new OBDRequest("ATFCSH" + RequestHeader, "", new string[1] { "ATSP" + Protocol.ToString("X1") }, new string[0], Repeat: false);
		oBDRequest.DoNotDecode = true;
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("?"))
			{
				App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2.Header == RequestHeader);
				foreach (IECU otherECU in otherECUs)
				{
					if (((!string.IsNullOrEmpty(otherECU.RequestHeader) && otherECU.GetRequestForCommand("03").BeforeCommands.Contains("ATFCSH" + otherECU.RequestHeader)) || !string.IsNullOrEmpty(otherECU.ExtendedAddress)) && !(otherECU is OBD2Can11bitECU))
					{
						otherECU.IsSelected = false;
						otherECU.Reset();
						BadELMDetected = true;
					}
				}
				MainThreadHelper.InvokeOnMainThread(() =>
				{
					badELMDetectedCallback?.Invoke();
				});
			}
		};
		return oBDRequest;
	}

	protected virtual OBDRequest[] GetDTCClearRequests()
	{
		List<OBDRequest> list = ClearDTCCommands.Select((string cmd) =>
		{
			OBDRequest requestForCommand = GetRequestForCommand(cmd);
			requestForCommand.OBDMode = OBDDataReader.OBDModes.ClearDTC;
			return requestForCommand;
		}).ToList();
		OBDRequest[] testECUExistsRequest = GetTestECUExistsRequest();
		List<OBDRequest> list2 = new List<OBDRequest>(list.Count + testECUExistsRequest.Length);
		list2.AddRange(testECUExistsRequest);
		list2.AddRange(list);
		return list2.ToArray();
	}

	protected abstract OBDRequest[] GetTestECUExistsRequest();

	public virtual async Task<string> GetECUInformationReportAsync(CancellationToken token)
	{
		cancellationToken = token;
		StringBuilder sb = new StringBuilder(8);
		List<OBDRequest> list = new List<OBDRequest>();
		list.AddRange(GetTestECUExistsRequest());
		foreach (KeyValuePair<string, string> item in IdentsASCII)
		{
			string key = item.Key;
			string requestTitle = item.Value;
			OBDRequest requestForCommand = GetRequestForCommand(key);
			requestForCommand.ResponseDecoded += (OBDRequest decodedRequest, byte[] data, bool decodeResult, string decodedHeader) =>
			{
				string text = DecodeAsASCII(decodedRequest.Command, data, filterPrintable: true);
				if (!string.IsNullOrEmpty(text))
				{
					sb.AppendLine(requestTitle + ": " + text);
				}
				ECUExists = true;
			};
			list.Add(requestForCommand);
		}
		foreach (KeyValuePair<string, string> item2 in IdentsHEX)
		{
			string key2 = item2.Key;
			string requestTitle2 = item2.Value;
			OBDRequest requestForCommand2 = GetRequestForCommand(key2);
			requestForCommand2.ResponseDecoded += (OBDRequest decodedRequest, byte[] data, bool decodeResult, string decodedHeader) =>
			{
				string text = DecodeAsHEX(decodedRequest.Command, data);
				if (!string.IsNullOrEmpty(text))
				{
					sb.AppendLine(requestTitle2 + ": " + text);
				}
				ECUExists = true;
			};
			list.Add(requestForCommand2);
		}
		foreach (OBDRequest item3 in list)
		{
			item3.CheckLength = true;
			item3.ELMFormat = ELMFormat;
		}
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		sb.ToString();
		return sb.ToString();
	}

	protected virtual string DecodeAsASCII(string command, byte[] data, bool filterPrintable)
	{
		if (data == null)
		{
			return "";
		}
		if (filterPrintable)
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
			if (string.IsNullOrEmpty(text))
			{
				text = BitHelpers.ByteArrayToHexString(data);
			}
			return text;
		}
		return Encoding.ASCII.GetString(data).Trim();
	}

	protected virtual string DecodeAsHEX(string command, byte[] data)
	{
		if (data == null)
		{
			return "";
		}
		try
		{
			return BitHelpers.ByteArrayToHexString(data);
		}
		catch (Exception)
		{
			return "";
		}
	}

	protected abstract void AddKWP2000Idents();

	protected abstract void AddUDSIdents();

	public abstract OBDRequest GetRequestForCommand(string cmd);

	protected abstract OBDRequest[] GetDTCReadRequests();

	public abstract Task ReadDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token);

	public virtual void Reset()
	{
		Clear();
		DTCCollection.Clear();
		ECUExists = false;
		Highlighted = false;
	}

	public virtual void UpdateCollection()
	{
		List<DTCItemV2> temp_list = new List<DTCItemV2>();
		MainThread.InvokeOnMainThreadAsync(() =>
		{
			temp_list.AddRange(DTCCollection);
		}).Wait();
		if (SharedSettings.Current.HideArchiveDTC)
		{
			temp_list = temp_list.Where((DTCItemV2 dTCItemV) => !dTCItemV.IsArchive).ToList();
		}
		if (SharedSettings.Current.HideDTCWithUncomplitedTests)
		{
			temp_list = temp_list.Where((DTCItemV2 dTCItemV) => !dTCItemV.OnlyTestNotComplitedDTC).ToList();
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			Clear();
			foreach (DTCItemV2 item in temp_list)
			{
				try
				{
					Add(item);
				}
				catch (Exception)
				{
				}
			}
		});
	}

	public override int GetHashCode()
	{
		return DeterministicHashCode.GetDeterministicHashCode(RequestHeader) + DeterministicHashCode.GetDeterministicHashCode(Name) + DeterministicHashCode.GetDeterministicHashCode(ExtendedAddress);
	}
}
