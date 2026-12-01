using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.Renault;

internal class VestaRenaultDriveWheelPositionSensor : ICodingContainer, INotifyPropertyChanged, IServiceProcedure
{
	protected string RequestHeader = "740";

	protected string ResponseHeader = "760";

	protected string ATST = "FA";

	protected string ID = "02";

	private MQBAdaptationOption removeShift;

	private MQBAdaptationOption setShift;

	private string _CurrenState = "";

	protected bool StopRequested;

	private IPIDFloatValue pid;

	public CodingGroup Group { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public string InnerDescription { get; set; }

	public string OpenSessionCommand { get; set; } = "10C0";

	public string CurrentState
	{
		get
		{
			return _CurrenState;
		}
		set
		{
			_CurrenState = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentState"));
		}
	}

	public bool PasswordVisible => false;

	public bool HasCurrentState { get; set; } = true;

	public string PasswordHint => "";

	public ObservableCollection<MQBAdaptationOption> Options { get; set; } = new ObservableCollection<MQBAdaptationOption>();

	public bool RequiresPro { get; set; } = true;

	public AdaptationValueTypes ValueType => AdaptationValueTypes.OptionType;

	public string Password { get; set; } = "";

	public event PropertyChangedEventHandler PropertyChanged;

	public VestaRenaultDriveWheelPositionSensor(string openSessionCmd)
	{
		Group = CodingGroup.ServiceProcedures;
		Name = Translate.GetString("codingDB_VestaSteeringWheelPosition_Name");
		Description = Translate.GetString("coding_Renault_Warning");
		InnerDescription = Translate.GetString("codingDB_VestaSteeringWheelPosition_InnerDescription");
		removeShift = new MQBAdaptationOption(Translate.GetString("codingDB_VestaSteeringWheelPosition_ResetCalibration"), "31010000");
		setShift = new MQBAdaptationOption(Translate.GetString("codingDB_VestaSteeringWheelPosition_SetCalibration"), "31020080");
		Options.Add(removeShift);
		Options.Add(setShift);
		OpenSessionCommand = openSessionCmd;
	}

	public async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		CodingRequestResult result = CodingRequestResult.UnknownError;
		string beforeCommand = $"ATSH{RequestHeader};ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATST{ATST};ATCRA{ResponseHeader}";
		string afterCommand = "ATAR;ATFCSM0";
		OBDRequest oBDRequest = new OBDRequest(OpenSessionCommand, RequestHeader, beforeCommand, afterCommand, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		OBDRequest resetReq = new OBDRequest("1102", RequestHeader, beforeCommand, afterCommand, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		if (value == removeShift.Value)
		{
			_ = "037F31" + "78";
			string finishedSuccessPattern = "7101";
			OBDRequest oBDRequest2 = new OBDRequest("31010000", RequestHeader, beforeCommand, afterCommand, Repeat: false);
			oBDRequest2.ResponseReceived += (OBDRequest senderRequest, string data) =>
			{
				if (data == null)
				{
					result = CodingRequestResult.NoData;
				}
				if (data.Contains("NO DATA") || data.Contains("ERROR"))
				{
					result = CodingRequestResult.NoData;
				}
				if (OBDDataReader.FilterHexAndNewLineOnly(data).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Any((string line) => line.Contains(finishedSuccessPattern)))
				{
					progress?.Report("Операция завершена");
					result = CodingRequestResult.Success;
					App.OBDReader.ReplaceQueue(new OBDRequest[1] { resetReq });
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest2 });
			await App.OBDReader.WaitForCommandQueue();
		}
		else if (value == setShift.Value)
		{
			string negativePattern = "037F31";
			_ = negativePattern + "78";
			string continueWithRepeatPattern = "710201";
			string finishedSuccessPattern2 = "710202";
			string negativeCode03Pattern = "710204";
			string finishedWithCode02Pattern = "7102";
			OBDRequest oBDRequest3 = new OBDRequest(value, RequestHeader, beforeCommand, afterCommand, Repeat: false)
			{
				ELMFormat = ELMFormat.CAN11bit
			};
			OBDRequest continueReq = new OBDRequest("310201", RequestHeader, beforeCommand, afterCommand, Repeat: false)
			{
				ELMFormat = ELMFormat.CAN11bit
			};
			ResponseReceivedDelegate value2 = (OBDRequest senderRequest, string data) =>
			{
				if (!StopRequested)
				{
					if (senderRequest.Command.EndsWith("01"))
					{
						Task.Delay(250).Wait();
					}
					if (data == null)
					{
						result = CodingRequestResult.NoData;
					}
					if (data.Contains("NO DATA") || data.Contains("ERROR"))
					{
						result = CodingRequestResult.NoData;
					}
					string[] source = OBDDataReader.FilterHexAndNewLineOnly(data).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
					if (source.Any((string line) => line.Contains(continueWithRepeatPattern)))
					{
						progress?.Report("Операция выполняется");
						App.OBDReader.ReplaceQueue(new OBDRequest[1] { continueReq });
					}
					else if (source.Any((string line) => line.Contains(finishedSuccessPattern2) || line.Contains(finishedWithCode02Pattern)))
					{
						progress?.Report("Операция завершена");
						result = CodingRequestResult.Success;
						App.OBDReader.ReplaceQueue(new OBDRequest[1] { resetReq });
					}
					else if (source.Any((string line) => line.Contains(negativeCode03Pattern)))
					{
						progress?.Report("Выполнение операции невозможно");
						result = CodingRequestResult.UnknownError;
						App.OBDReader.ReplaceQueue(new OBDRequest[0]);
					}
					else if (source.Any((string line) => line.Contains(negativePattern)))
					{
						string? text = source.FirstOrDefault((string line) => line.Contains(negativePattern));
						int startIndex = text.IndexOf(negativePattern);
						string text2 = text.Substring(startIndex, 8);
						string text3 = text2.Substring(text2.Length - 2);
						progress?.Report("Выполнение операции невозможно\nКод ошибки: " + text3);
						result = CodingRequestResult.UnknownError;
						App.OBDReader.ReplaceQueue(new OBDRequest[0]);
					}
				}
			};
			oBDRequest3.ResponseReceived += value2;
			continueReq.ResponseReceived += value2;
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest3 });
			await App.OBDReader.WaitForCommandQueue();
		}
		return result;
	}

	public async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		string beforeCommand = $"ATSH{RequestHeader};ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATST{ATST};ATCRA{ResponseHeader}";
		string afterCommand = "ATAR;ATFCSM0";
		if (pid == null)
		{
			pid = new CustomPID("", "", "220100", "740", "0.1*(A*256+B)-3276.7", UnitsHelper.Units.grads, -100.0, 100.0, beforeCommand, afterCommand, IsAction: false, Roles.None, CustomPIDType.Formula, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false);
			pid.ValueChanged -= Pid_ValueChanged;
			pid.ValueChanged += Pid_ValueChanged;
		}
		OBDRequest oBDRequest = new OBDRequest(pid.Command, RequestHeader, beforeCommand, afterCommand, Repeat: true, pid);
		OBDRequest oBDRequest2 = new OBDRequest(OpenSessionCommand, RequestHeader, beforeCommand, afterCommand, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest2, oBDRequest });
		return CodingRequestResult.Success;
	}

	private void Pid_ValueChanged(object sender, PID e)
	{
		CustomPID customPID = (CustomPID)e;
		CurrentState = "Угол рулевого колеса = " + customPID.Value.ToString("0.00");
	}
}
