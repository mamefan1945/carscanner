using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.ViewModels;

internal class CollectDataModel : INotifyPropertyChanged
{
	private const string RENAULT_ABS_BCM_DASH_ENGINE = "Renault: ABS, BCM, Dashboard, Engine, EMM, HVAC";

	private const string VAG_FULL = "VAG: UDS FULL";

	private const string VAG_FULL_UDS_CODING = "VAG: UDS 01, 02, 03, 08, 09, 17,36, 42, 44, 47, 52, 5F, 65, 6C, 76, A5";

	private const string HYUNDAI_KIA_FULL = "Hyundai/Kia full";

	private const string TOYOTA_FULL = "Toyota CAN Full";

	private bool _IsResultsAvailable;

	private string _ProgressString = "";

	private bool _IsWorkInProgress;

	private string _SelectedTask;

	public ObservableCollection<string> Tasks { get; private set; }

	public bool IsResultsAvailable
	{
		get
		{
			return _IsResultsAvailable;
		}
		set
		{
			_IsResultsAvailable = value;
			OnPropertyChanged("IsResultsAvailable");
		}
	}

	public string ProgressString
	{
		get
		{
			return _ProgressString;
		}
		set
		{
			_ProgressString = value;
			OnPropertyChanged("ProgressString");
		}
	}

	public bool IsWorkInProgress
	{
		get
		{
			return _IsWorkInProgress;
		}
		set
		{
			_IsWorkInProgress = value;
			OnPropertyChanged("IsWorkInProgress");
		}
	}

	public ICommand StartCommand => new Command(() =>
	{
		Start();
	});

	public ICommand StopCommand => new Command(() =>
	{
		App.OBDReader.ClearRequestQueue();
	});

	public ICommand ShareCommand => new Command(async () =>
	{
		string localpath = FileSystemHelper.GetLocalFilePath("scan_" + DateTimeNowHelper.NowSafe.Ticks + ".txt");
		using (StreamWriter streamWriter = new StreamWriter(localpath, append: false, Encoding.UTF8))
		{
			streamWriter.Write(ScanResults.GetJson());
			streamWriter.Flush();
		}
		await (App.GetCurrentPage()?.DisplayAlert(Translate.GetString("dataCollectionPage_SendToNotes"), "E -mail: admin@carscanner.info", "OK"));
		await Share.RequestAsync(new ShareFileRequest("Send to: admin@carscanner.info", new ShareFile(localpath)));
	});

	public ICommand SaveFileCommand => new Command(async () =>
	{
		string localpath = FileSystemHelper.GetLocalFilePath("scan_" + DateTimeNowHelper.NowSafe.Ticks + ".txt");
		using (StreamWriter streamWriter = new StreamWriter(localpath, append: false, Encoding.UTF8))
		{
			streamWriter.Write(ScanResults.GetJson());
			streamWriter.Flush();
		}
		if (OperatingSystem.IsAndroid())
		{
			await (App.GetCurrentPage()?.DisplayAlert(Translate.GetString("dataCollectionPage_SendToNotes"), "E-mail: admin@carscanner.info", "OK"));
			await Share.RequestAsync(new ShareFileRequest(new ShareFile(localpath))
			{
				PresentationSourceBounds = ((DeviceInfo.Platform == DevicePlatform.iOS && DeviceInfo.Idiom == DeviceIdiom.Tablet) ? new Rect(0.0, 20.0, 0.0, 0.0) : Rect.Zero)
			});
		}
		else
		{
			Share.RequestAsync(new ShareFileRequest("Send this report to admin@carscanner.info", new ShareFile(localpath)));
		}
	});

	public string SelectedTask
	{
		get
		{
			return _SelectedTask;
		}
		set
		{
			_SelectedTask = value;
			OnPropertyChanged("SelectedTask");
		}
	}

	public ICommand RestartCommand => new Command(() =>
	{
		ScanResults.Clear();
		IsResultsAvailable = false;
		IsWorkInProgress = false;
	});

	public ScanContainer ScanResults { get; private set; } = new ScanContainer();

	public event PropertyChangedEventHandler PropertyChanged;

	public CollectDataModel()
	{
		Tasks = new ObservableCollection<string>(new string[3] { "Renault: ABS, BCM, Dashboard, Engine, EMM, HVAC", "VAG: UDS FULL", "VAG: UDS 01, 02, 03, 08, 09, 17,36, 42, 44, 47, 52, 5F, 65, 6C, 76, A5" });
		foreach (string item in from path in Directory.GetFiles(FileSystemHelper.LocalStoragePath)
			where Path.GetFileName(path).StartsWith("scan_")
			select path)
		{
			try
			{
				File.Delete(item);
			}
			catch (Exception)
			{
			}
		}
	}

	private void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	private async Task Start()
	{
		List<OBDRequest> requests = new List<OBDRequest>(0);
		switch (SelectedTask)
		{
		case "Renault: ABS, BCM, Dashboard, Engine, EMM, HVAC":
			requests = BuildRequestsForRenault_RENAULT_ABS_BCM_DASH_ENGINE().ToList();
			break;
		case "VAG: UDS FULL":
			requests = BuildRequestsForVAG_UDS_FULL().ToList();
			break;
		case "VAG: UDS 01, 02, 03, 08, 09, 17,36, 42, 44, 47, 52, 5F, 65, 6C, 76, A5":
			requests = BuildRequestsForVAG_UDS_UNITS_FOR_CODING().ToList();
			break;
		}
		for (int num = 0; num < requests.Count; num++)
		{
			string s2 = $"{num + 1} / {requests.Count}";
			requests[num].ResponseReceived += (OBDRequest request, string data) =>
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					ProgressString = s2;
				});
			};
		}
		IsResultsAvailable = false;
		ScanResults.Clear();
		ScanResults.Task = SelectedTask;
		IsWorkInProgress = true;
		await App.OBDReader.DebugWrite("\r\n[SCAN TASK=" + SelectedTask + "]\r\n");
		App.OBDReader.ReplaceQueue(requests);
		await App.OBDReader.WaitForCommandQueue();
		IsWorkInProgress = false;
		IsResultsAvailable = true;
	}

	private IEnumerable<OBDRequest> BuildRequestsForRenault_RENAULT_ABS_BCM_DASH_ENGINE()
	{
		return BuildRequestsForRenault(new string[6] { "7E0", "740", "743", "745", "74D", "744" });
	}

	private IEnumerable<OBDRequest> BuildRequestsForRenault(string[] headers)
	{
		List<OBDRequest> list = new List<OBDRequest>();
		foreach (string text in headers)
		{
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(text, "Renault", null);
			string beforeCommand = $"ATSP6;ATFCSH{text};ATFCSD300000;ATFCSM1;ATCRA{possibleResponseHeader};10C0";
			string afterCommand = "ATFCSM0;ATAR";
			string[] array = new string[5] { "2180", "22F1A0", "22F18A", "22F194", "22F195" };
			foreach (string command in array)
			{
				OBDRequest oBDRequest = new OBDRequest(command, text, beforeCommand, afterCommand, Repeat: false);
				oBDRequest.CheckLength = true;
				oBDRequest.ELMFormat = ELMFormat.CAN11bit;
				ResultContainer container = new ResultContainer
				{
					RequestHeader = text,
					ResponseHeader = possibleResponseHeader,
					Command = command
				};
				oBDRequest.ResponseReceived += CAN11bitHelper.Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
				oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
				{
					container.ResponseRaw = data;
					if (!ScanResults.Contains(container))
					{
						ScanResults.Add(container);
					}
				};
				oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
				{
					if (data != null && data.Length != 0)
					{
						if (request.Command == "2180")
						{
							App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2.Header == request.Header);
						}
						container.ResponseDecoded = BitHelpers.ByteArrayToHexString(data);
					}
				};
				list.Add(oBDRequest);
			}
		}
		return list;
	}

	private IEnumerable<OBDRequest> BuildRequestsForVAG_UDS_FULL()
	{
		string[] units = new string[60]
		{
			"01", "02", "03", "04", "05", "06", "08", "09", "0E", "10",
			"11", "13", "14", "15", "16", "17", "18", "1B", "20", "21",
			"22", "23", "25", "26", "28", "32", "34", "36", "37", "38",
			"3C", "3D", "42", "44", "47", "51", "52", "53", "55", "57",
			"5F", "65", "69", "6C", "6D", "6F", "71", "75", "76", "77",
			"7F", "8C", "94", "95", "A5", "AD", "BB", "BC", "BD", "C6"
		};
		return BuildRequestsForVAG_UDS(units);
	}

	private IEnumerable<OBDRequest> BuildRequestsForVAG_UDS_UNITS_FOR_CODING()
	{
		string[] units = new string[16]
		{
			"01", "02", "03", "08", "09", "17", "36", "42", "44", "47",
			"52", "5F", "65", "6C", "76", "A5"
		};
		return BuildRequestsForVAG_UDS(units);
	}

	private IEnumerable<OBDRequest> BuildRequestsForVAG_UDS(string[] units)
	{
		List<OBDRequest> list = new List<OBDRequest>();
		string[] commands = "1003;0902;222A2A;222A2E;22F19E;22F1A2;22F187;22F189;22F191;22F1A3;22F1A5;22F1DF;22F197;220601;220600;220606;220607;220608".Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string unit in units)
		{
			string requestHeaderForMQBUnit = VagUnitHelper.GetRequestHeaderForMQBUnit(unit);
			string responseHeaderForMQBUnit = VagUnitHelper.GetResponseHeaderForMQBUnit(unit);
			string beforeCommand = "ATST96;ATSP6;ATFCSH" + requestHeaderForMQBUnit + ";ATFCSD300000;ATFCSM1;ATCRA" + responseHeaderForMQBUnit;
			string afterCommand = "ATFCSM0;ATAR";
			string[] array = commands;
			foreach (string command in array)
			{
				OBDRequest oBDRequest = new OBDRequest(command, requestHeaderForMQBUnit, beforeCommand, afterCommand, Repeat: false);
				oBDRequest.CheckLength = true;
				oBDRequest.ELMFormat = ELMFormat.CAN11bit;
				ResultContainer container = new ResultContainer
				{
					RequestHeader = requestHeaderForMQBUnit,
					ResponseHeader = responseHeaderForMQBUnit,
					Command = command
				};
				oBDRequest.ResponseReceived += CAN11bitHelper.Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
				oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
				{
					if ((request.Command == commands[0] && data == null) || data.Contains("NO DATA"))
					{
						App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2.Header == request.Header);
					}
					container.ResponseRaw = data;
					if (!ScanResults.Contains(container))
					{
						ScanResults.Add(container);
					}
				};
				oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
				{
					if (data != null && data.Length != 0)
					{
						container.ResponseDecoded = BitHelpers.ByteArrayToHexString(data);
					}
				};
				list.Add(oBDRequest);
			}
		}
		return list;
	}
}
