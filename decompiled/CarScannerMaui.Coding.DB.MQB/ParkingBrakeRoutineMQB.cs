using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class ParkingBrakeRoutineMQB : MQBServiceProcedure
{
	protected MQBAdaptationOption CheckOption;

	protected MQBAdaptationOption OpenOption;

	protected MQBAdaptationOption CloseOption;

	protected MQBAdaptationOption ClearDTCCodesOption;

	public ParkingBrakeRoutineMQB()
	{
		Name = Translate.GetString("codingDB_ElectricParkingBrakeServiceRoutines_Name");
		InnerDescription = Translate.GetString("codingDB_ElectricParkingBrakeServiceRoutines_InnerDescription");
		Unit = "03";
		OpenOption = new MQBAdaptationOption(Translate.GetString("codingDB_1OpenForBrakePadsReplacement_Name"), "310103A1");
		CloseOption = new MQBAdaptationOption(Translate.GetString("codingDB_2CloseAfterPadsReplacement_Name"), "310103A0");
		CheckOption = new MQBAdaptationOption(Translate.GetString("codingDB_3TestParkingBrake_Name"), "31010410");
		ClearDTCCodesOption = new MQBAdaptationOption(Translate.GetString("codingDB_4ClearDtcCodes_Name"), "14FFFFFF");
		Options.Add(OpenOption);
		Options.Add(CloseOption);
		Options.Add(CheckOption);
		Options.Add(ClearDTCCodesOption);
	}

	protected override async Task<CodingRequestResult> OptionExecute(string optionValue, IProgress<string> progress)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		ResponseReceivedDelegate value = (OBDRequest request, string data) =>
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
		if (optionValue == ClearDTCCodesOption.Value)
		{
			OBDRequest oBDRequest = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
			{
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
					if (data.Contains("7F1478") || data.Contains("54"))
					{
						progress.Report(MQBAdaptationTemplate.CodingRequestResultToString(CodingRequestResult.Success));
						codingResult = CodingRequestResult.Success;
					}
				}
				semaphore.Release();
			};
			App.OBDReader.AddRequestToQueue(oBDRequest);
			await semaphore.WaitAsync();
		}
		else if (optionValue == CheckOption.Value)
		{
			bool waitingForNonZeroState = true;
			OBDRequest oBDRequest2 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest3 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			oBDRequest2.ResponseReceived += value;
			oBDRequest3.ResponseReceived += value;
			oBDRequest3.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else
				{
					ReportCurrentState(progress, data);
					if (waitingForNonZeroState)
					{
						if (data[0] != 0)
						{
							waitingForNonZeroState = false;
						}
					}
					else if (data[0] == 0)
					{
						progress.Report(Translate.GetString("coding_OperationFinished"));
						codingResult = CodingRequestResult.Success;
						semaphore.Release();
						App.OBDReader.ClearRequestQueue();
					}
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest2, oBDRequest3 });
			await semaphore.WaitAsync();
		}
		else if (optionValue == OpenOption.Value)
		{
			bool waitingForNonZeroState2 = true;
			OBDRequest oBDRequest4 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest5 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			OBDRequest finish_open_request = new OBDRequest("310203A1", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			finish_open_request.ResponseReceived += (OBDRequest request, string data) =>
			{
				codingResult = CodingRequestResult.Success;
				semaphore.Release();
				progress.Report(Translate.GetString("coding_OperationFinished"));
			};
			DateTime firstResult = DateTimeNowHelper.NowSafe;
			oBDRequest4.ResponseReceived += value;
			oBDRequest5.ResponseReceived += value;
			oBDRequest5.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else if ((DateTimeNowHelper.NowSafe - firstResult).TotalSeconds > 120.0)
				{
					progress.Report(Translate.GetString("coding_OperationFinished"));
					App.OBDReader.ReplaceQueue(new OBDRequest[1] { finish_open_request });
				}
				else
				{
					ReportCurrentState(progress, data);
					if (waitingForNonZeroState2)
					{
						if (data[0] != 0)
						{
							waitingForNonZeroState2 = false;
						}
					}
					else if (data[0] == 0)
					{
						progress.Report(Translate.GetString("coding_OperationFinished"));
						App.OBDReader.ReplaceQueue(new OBDRequest[1] { finish_open_request });
					}
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest4, oBDRequest5 });
			await semaphore.WaitAsync();
		}
		else if (optionValue == CloseOption.Value)
		{
			bool waitingForClosedState = true;
			OBDRequest oBDRequest6 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest7 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			OBDRequest finish_close_request = new OBDRequest("310203A0", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			finish_close_request.ResponseReceived += (OBDRequest request, string data) =>
			{
				codingResult = CodingRequestResult.Success;
				semaphore.Release();
				progress.Report(Translate.GetString("coding_OperationFinished"));
			};
			DateTime firstResult2 = DateTimeNowHelper.NowSafe;
			oBDRequest6.ResponseReceived += value;
			oBDRequest7.ResponseReceived += value;
			oBDRequest7.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else if ((DateTimeNowHelper.NowSafe - firstResult2).TotalSeconds > 120.0)
				{
					progress.Report("Finishing!");
					App.OBDReader.ReplaceQueue(new OBDRequest[1] { finish_close_request });
				}
				else
				{
					ReportCurrentState(progress, data);
					if (waitingForClosedState)
					{
						if (data[0] == 16)
						{
							waitingForClosedState = false;
						}
					}
					else
					{
						progress.Report(Translate.GetString("coding_OperationFinished"));
						App.OBDReader.ReplaceQueue(new OBDRequest[1] { finish_close_request });
					}
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest6, oBDRequest7 });
			await semaphore.WaitAsync();
		}
		return codingResult;
	}

	private static void ReportCurrentState(IProgress<string> progress, byte[] data)
	{
		if (data[0] == 192)
		{
			progress.Report(Translate.GetString("coding_OperationInProgress") + "\nParking brake released");
		}
		else if (data[0] == 16)
		{
			progress.Report(Translate.GetString("coding_OperationInProgress") + " \nParking brake applied");
		}
		else
		{
			progress.Report(Translate.GetString("coding_OperationInProgress") + "\n" + data[0].ToString("X2"));
		}
	}
}
