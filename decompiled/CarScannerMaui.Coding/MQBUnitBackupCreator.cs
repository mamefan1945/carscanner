using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding;

internal class MQBUnitBackupCreator : ICodingContainer, INotifyPropertyChanged
{
	private string[] commands;

	private string unit;

	private string requestHeader;

	private string responseHeader;

	private string _Password = "";

	public CodingGroup Group
	{
		get
		{
			return CodingGroup.BackupCreator;
		}
		set
		{
		}
	}

	public string Name { get; set; }

	public string Description { get; set; }

	public string InnerDescription { get; set; }

	public string CurrentState => "";

	public bool PasswordVisible => true;

	public bool HasCurrentState
	{
		get
		{
			return false;
		}
		set
		{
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

	public string PasswordHint { get; set; }

	public ObservableCollection<MQBAdaptationOption> Options => new ObservableCollection<MQBAdaptationOption>
	{
		new MQBAdaptationOption(Translate.GetString("coding_Start"), "00")
	};

	public bool RequiresPro
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public AdaptationValueTypes ValueType => AdaptationValueTypes.OptionType;

	public event PropertyChangedEventHandler PropertyChanged;

	public static List<ICodingContainer> BuildBackupCreators(string platform)
	{
		MQBUnitBackupCreator[] array = (from unit in (from result in PackageFileReader.GetFilesInDirectory("vag." + platform + ".backup")
				orderby result
				select result).ToArray()
			select new MQBUnitBackupCreator(unit, platform)).ToArray();
		MQBUnitBackupCreator[] array2 = array;
		foreach (MQBUnitBackupCreator mQBUnitBackupCreator in array2)
		{
			switch (mQBUnitBackupCreator.unit)
			{
			case "01":
				mQBUnitBackupCreator.Password = "27971";
				break;
			case "03":
				mQBUnitBackupCreator.Password = "11966";
				mQBUnitBackupCreator.PasswordHint = "20103, 40168, 11966, 25004";
				break;
			case "09":
				mQBUnitBackupCreator.Password = "31347";
				break;
			case "10":
				mQBUnitBackupCreator.Password = "71679";
				break;
			case "16":
			case "17":
			case "5F":
			case "A5":
				mQBUnitBackupCreator.Password = "20103";
				break;
			case "18":
				mQBUnitBackupCreator.Password = "80782";
				break;
			}
		}
		ICodingContainer item = BuildMultiBackupCreator(array);
		List<ICodingContainer> list = new List<ICodingContainer>(array.Length + 1);
		list.Add(item);
		list.AddRange(array);
		return list;
	}

	public static ICodingContainer BuildMultiBackupCreator(IEnumerable<ICodingContainer> unitBackupCreators)
	{
		MQBMultipleCoding mQBMultipleCoding = new MQBMultipleCoding(CodingGroup.BackupCreator, "All units backup", "Creates full backup of all long coding and all adaptation values. Takes a very long time!", OnlyOnOption: true, unitBackupCreators.ToArray());
		mQBMultipleCoding.ShouldUpdateInternalNames = false;
		mQBMultipleCoding.HasCurrentState = false;
		mQBMultipleCoding.Options.Clear();
		mQBMultipleCoding.Options.Add(new MQBAdaptationOption(Translate.GetString("coding_Start"), "00"));
		mQBMultipleCoding.Translations.Add(new TranslationItem("ru", "Резервная копия всех блоков", "Создается резервная копия длинного кодирования и всех адаптаций всех блоков. Занимает очень много времени!"));
		return mQBMultipleCoding;
	}

	public MQBUnitBackupCreator(string unit, string platform)
	{
		this.unit = unit;
		requestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit(unit);
		responseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit(unit);
		Name = string.Format(Translate.GetString("coding_BackupUnit"), unit);
		InnerDescription = Translate.GetString("coding_BackupUnit_InnerDescription");
		string text = PackageFileReader.ReadFileToString("vag." + platform + ".backup." + unit);
		commands = text.Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
		commands = commands.Distinct().ToArray();
	}

	public MQBUnitBackupCreator(string unit, string[] commands)
	{
		this.commands = commands;
		this.unit = unit;
		requestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit(unit);
		responseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit(unit);
		Name = string.Format(Translate.GetString("coding_BackupUnit"), unit);
		InnerDescription = Translate.GetString("coding_BackupUnit_InnerDescription");
	}

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		List<CodingLogItem> logItems = new List<CodingLogItem>(commands.Length);
		List<OBDRequest> new_queue = BuildRequests(progress, logItems);
		App.OBDReader.ReplaceQueue(new_queue);
		await App.OBDReader.WaitForCommandQueue();
		CodingLogItem.RecordToLog(logItems);
		return CodingRequestResult.Success;
	}

	private List<OBDRequest> BuildRequests(IProgress<string> progress, List<CodingLogItem> logItems)
	{
		List<OBDRequest> list = new List<OBDRequest>(commands.Length);
		string text = $"ATFCSH{requestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{responseHeader};1003";
		string text2 = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0";
		string header = requestHeader;
		if (requestHeader.Length == 8)
		{
			header = requestHeader.Substring(2);
			text = $"ATSP7;ATCP{requestHeader.Substring(0, 2)};ATFCSH{requestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{responseHeader};1003";
			text2 = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0";
		}
		if (string.IsNullOrEmpty(Password))
		{
			List<OBDRequest> requestsFromStringCommands = MQBParametrizeBase.GetRequestsFromStringCommands("2703;2704", Password, header, text, text2);
			list.AddRange(requestsFromStringCommands);
		}
		for (int num = 0; num < commands.Length; num++)
		{
			try
			{
				int count = num;
				OBDRequest oBDRequest = new OBDRequest(commands[num], header, text, text2, Repeat: false);
				string id = oBDRequest.Command.Substring(2);
				string vin = "";
				if (App.OBDReader.CarInfoModel != null && App.OBDReader.CarInfoModel.IsVINAvailable && !string.IsNullOrEmpty(App.OBDReader.CarInfoModel.VIN))
				{
					vin = App.OBDReader.CarInfoModel.VIN;
				}
				oBDRequest.ResponseReceived += (OBDRequest req2, string response) =>
				{
					progress?.Report($"{count + 1} / {commands.Length}");
				};
				oBDRequest.CheckLength = true;
				oBDRequest.ELMFormat = ELMFormat.CAN11bit;
				oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string respHeader) =>
				{
					if (data != null && data.Length != 0)
					{
						string oldData = BitHelpers.ByteArrayToHexString(data);
						CodingLogItem codingLogItem = new CodingLogItem(CodingLogItem.CodingTypes.MQB, DateTimeNowHelper.NowSafe.Ticks, Name + " $" + id, "BACKUP", id, oldData, "", Password, requestHeader, responseHeader, vin);
						if (requestHeader.Length == 8)
						{
							codingLogItem = new CodingLogItem(CodingLogItem.CodingTypes.CustomizableCodingTemplate, DateTimeNowHelper.NowSafe.Ticks, Name + " $" + id, "BACKUP", "22" + id, oldData, "", Password, requestHeader, responseHeader, vin, "1003", string.IsNullOrEmpty(Password) ? "22F199;22F1A5;22F1A0;22F1A1;2EF199;2EF198;2EF1A0;2EF1A1" : "22F199;22F1A5;22F1A0;22F1A1;2EF199;2EF198;2EF1A0;2EF1A1;2703;2704", "", "32", string.IsNullOrEmpty(Password) ? "22F199;22F1A5;22F1A0;22F1A1;2EF199;2EF198;2EF1A0;2EF1A1" : "22F199;22F1A5;22F1A0;22F1A1;2EF199;2EF198;2EF1A0;2EF1A1;2703;2704");
							codingLogItem.Values["Protocol"] = "7";
						}
						logItems.Add(codingLogItem);
					}
				};
				list.Add(oBDRequest);
			}
			catch (Exception)
			{
			}
		}
		return list;
	}

	public async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		string beforeCommand = "ATFCSH" + requestHeader + ";ATFCSD300000;ATFCSM1;ATAL;ATCRA" + responseHeader;
		string afterCommand = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0";
		OBDRequest oBDRequest = new OBDRequest("1003", requestHeader, beforeCommand, afterCommand, Repeat: false);
		oBDRequest.ResponseMarker = "50";
		bool unitExists = false;
		oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				unitExists = true;
			}
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
		await App.OBDReader.WaitForCommandQueue();
		if (unitExists)
		{
			return CodingRequestResult.Success;
		}
		return CodingRequestResult.NotSupported;
	}
}
