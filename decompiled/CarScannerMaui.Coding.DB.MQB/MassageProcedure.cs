using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MassageProcedure : IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	private enum MovementDirections
	{
		Forward,
		Backward,
		Up,
		Down
	}

	private string _CurrentState = "";

	private bool IsRunning;

	private static MassageProcedure runningInstance;

	public CodingGroup Group
	{
		get
		{
			return CodingGroup.Seats;
		}
		set
		{
		}
	}

	public virtual string Name { get; set; }

	public string Description { get; set; }

	public string InnerDescription { get; set; }

	public string CurrentState
	{
		get
		{
			return _CurrentState;
		}
		private set
		{
			_CurrentState = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentState"));
		}
	}

	public bool PasswordVisible => false;

	public bool HasCurrentState
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public string Password
	{
		get
		{
			return "";
		}
		set
		{
		}
	}

	public string PasswordHint => "";

	public ObservableCollection<MQBAdaptationOption> Options { get; private set; } = new ObservableCollection<MQBAdaptationOption>();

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

	protected string RequestHeader { get; set; } = "";

	protected string ResponseHeader { get; set; } = "";

	public event PropertyChangedEventHandler PropertyChanged;

	public static MassageProcedure MassageRoutineDriverSeat()
	{
		return new MassageProcedure(Translate.GetString("mqb_MassageDriver"), Translate.GetString("mqb_MassageDescription"), "", "74C", "7B6");
	}

	public static MassageProcedure MassageRoutinePassengerSeat()
	{
		return new MassageProcedure(Translate.GetString("mqb_MassagePassenger"), Translate.GetString("mqb_MassageDescription"), "", "74D", "7B7");
	}

	protected MassageProcedure(string name, string description, string innerDescription, string requestHeader, string responseHeader)
	{
		Name = name;
		Description = description;
		InnerDescription = innerDescription;
		RequestHeader = requestHeader;
		ResponseHeader = responseHeader;
		MQBAdaptationOption item = new MQBAdaptationOption(Translate.GetString("coding_Start"), "03");
		MQBAdaptationOption item2 = new MQBAdaptationOption(Translate.GetString("coding_Stop"), "00");
		Options.Add(item);
		Options.Add(item2);
	}

	public async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (value == "03")
		{
			if (await StartLoop(progress))
			{
				return CodingRequestResult.Success;
			}
			return CodingRequestResult.NotSupported;
		}
		IsRunning = false;
		return CodingRequestResult.Success;
	}

	public async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (runningInstance != null)
		{
			runningInstance.IsRunning = false;
			runningInstance = null;
		}
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = BuildCheckStatusRequest();
		bool supported = false;
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (string.IsNullOrEmpty(data) || !data.Contains(request.ResponseMarker))
			{
				supported = false;
			}
			else
			{
				supported = true;
			}
			request.DoNotDecode = true;
			App.OBDReader.ReplaceQueue(new OBDRequest[0]);
			semaphore.Release();
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
		await semaphore.WaitAsync();
		if (!supported)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			return CodingRequestResult.NotSupported;
		}
		CurrentState = "";
		return CodingRequestResult.Success;
	}

	protected async Task<bool> SendCommandAndWaitForStatus(OBDRequest commandRequest, OBDRequest checkStatusRequest, Func<byte[], bool> waitForNextStatusUpdateDelegate)
	{
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		commandRequest.Repeat = false;
		checkStatusRequest.Repeat = false;
		bool result = false;
		ResponseReceivedDelegate value = (OBDRequest request, string data) =>
		{
			if (string.IsNullOrEmpty(data))
			{
				result = false;
				request.DoNotDecode = true;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
			if (!data.Contains(request.ResponseMarker))
			{
				result = false;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
		};
		checkStatusRequest.ResponseReceived -= value;
		checkStatusRequest.ResponseReceived += value;
		checkStatusRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				if (waitForNextStatusUpdateDelegate(data))
				{
					result = true;
					semaphore.Release();
				}
				else
				{
					App.OBDReader.AddRequestToQueue(checkStatusRequest);
				}
			}
		};
		commandRequest.ResponseReceived -= value;
		commandRequest.ResponseReceived += value;
		App.OBDReader.ReplaceQueue(new OBDRequest[2] { commandRequest, checkStatusRequest });
		await semaphore.WaitAsync();
		return result;
	}

	private bool checkForStatusCompleted(byte[] data)
	{
		if (data == null || data.Length == 0)
		{
			return false;
		}
		if (data[0] == 192)
		{
			return false;
		}
		return true;
	}

	private OBDRequest BuildRequest(string command)
	{
		return new OBDRequest(command, RequestHeader, "1003;ATCRA" + ResponseHeader, "ATAR", Repeat: false);
	}

	private OBDRequest BuildCheckStatusRequest()
	{
		return BuildRequest("220100");
	}

	private OBDRequest BuildRequestForMovement(MovementDirections direction, int durationSeconds)
	{
		string text = "2F";
		switch (direction)
		{
		case MovementDirections.Up:
		case MovementDirections.Down:
			text += "09A8";
			break;
		case MovementDirections.Forward:
		case MovementDirections.Backward:
			text += "09A7";
			break;
		}
		text += "03";
		text += (durationSeconds & 0xFF).ToString("X2");
		switch (direction)
		{
		case MovementDirections.Forward:
		case MovementDirections.Up:
			text += "00";
			break;
		case MovementDirections.Backward:
		case MovementDirections.Down:
			text += "01";
			break;
		}
		return BuildRequest(text);
	}

	private async Task<bool> MoveToDirection(MovementDirections direction, int durationSeconds, IProgress<string> progress)
	{
		OBDRequest commandRequest = BuildRequestForMovement(direction, durationSeconds);
		OBDRequest checkStatusRequest = BuildCheckStatusRequest();
		progress?.Report($"Moving to: {direction} ({durationSeconds})");
		return await SendCommandAndWaitForStatus(commandRequest, checkStatusRequest, checkForStatusCompleted);
	}

	private async Task<bool> StartLoop(IProgress<string> progress)
	{
		bool result = true;
		TimeSpan pauseBetween = TimeSpan.FromSeconds(0.7);
		List<(MovementDirections, int)> collection = new List<(MovementDirections, int)>
		{
			(MovementDirections.Up, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Down, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Up, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Down, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Up, 5),
			(MovementDirections.Down, 5),
			(MovementDirections.Up, 1),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Up, 1),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Up, 1),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Up, 1),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Up, 1),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Up, 1),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Down, 1),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Down, 1),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Down, 1),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Down, 1),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Down, 1),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Down, 1),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5),
			(MovementDirections.Forward, 5),
			(MovementDirections.Backward, 5)
		};
		Queue<(MovementDirections, int)> queue = new Queue<(MovementDirections, int)>(collection);
		IsRunning = true;
		runningInstance = this;
		CurrentState = "Starting";
		while (IsRunning)
		{
			(MovementDirections, int) tuple = queue.Dequeue();
			queue.Enqueue(tuple);
			(MovementDirections, int) tuple2 = tuple;
			MovementDirections item = tuple2.Item1;
			int item2 = tuple2.Item2;
			bool movementResult = await MoveToDirection(item, item2, progress);
			await Task.Delay(pauseBetween);
			if (!movementResult)
			{
				CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
				result = false;
				break;
			}
		}
		runningInstance = null;
		return result;
	}
}
