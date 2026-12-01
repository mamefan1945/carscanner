using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class HyundaiKiaCyclingProcedurePrimitive : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	protected bool finishWithLast = true;

	protected string openSessionCommands = "";

	protected string closeSessionCommands = "";

	protected string[] cycleCommands = new string[0];

	private int delayBetweenRequestsMs;

	private int totalTimeSec;

	public HyundaiKiaCyclingProcedurePrimitive(string[] cycle_commands, string request_header, string response_header, string open_session_commands, int delay_between_ms, int total_time_sec, bool finishWithLast)
	{
		RequestHeader = request_header;
		ResponseHeader = response_header;
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Start", "", new TranslationItem("ru", "Запуск")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		Group = CodingGroup.ServiceProcedures;
		HasCurrentState = false;
		openSessionCommands = open_session_commands;
		cycleCommands = cycle_commands;
		delayBetweenRequestsMs = delay_between_ms;
		totalTimeSec = total_time_sec;
		this.finishWithLast = finishWithLast;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = $"ATSP6;ATSH{RequestHeader};ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATCRA{ResponseHeader};" + openSessionCommands;
		AfterCommands = closeSessionCommands + ";ATAR;ATSH7DF;ATFCSM1";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		CodingRequestResult requestResult = CodingRequestResult.Success;
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		DateTime timeStarted = DateTimeNowHelper.NowSafe;
		List<OBDRequest> cycle_requests = new List<OBDRequest>(cycleCommands.Length);
		string[] array = cycleCommands;
		for (int num = 0; num < array.Length; num++)
		{
			OBDRequest oBDRequest = new OBDRequest(array[num], RequestHeader, BeforeCommands, AfterCommands, Repeat: true, new List<PID>(0))
			{
				DoNotDecode = true
			};
			oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
			{
				for (int num2 = 0; num2 < 5; num2++)
				{
					Task.Run(async () =>
					{
						await Task.Delay(1000);
						await App.OBDReader.SendString("3E00");
						await App.OBDReader.ReadData();
					}).Wait();
				}
				long ticks = DateTimeNowHelper.NowSafe.Ticks - timeStarted.Ticks;
				TimeSpan timeSpan = new TimeSpan(ticks);
				if (timeSpan.TotalSeconds >= (double)totalTimeSec && ((finishWithLast && request == cycle_requests[cycle_requests.Count - 1]) || (!finishWithLast && request == cycle_requests[0])))
				{
					progress.Report($"{(int)timeSpan.TotalSeconds}/{totalTimeSec} sec.");
					App.OBDReader.ReplaceQueue(new OBDRequest[0]);
					semaphore.Release();
				}
				else
				{
					progress.Report($"{(int)timeSpan.TotalSeconds}/{totalTimeSec} sec.");
				}
			};
			cycle_requests.Add(oBDRequest);
		}
		App.OBDReader.ReplaceQueue(cycle_requests);
		await semaphore.WaitAsync();
		return requestResult;
	}
}
