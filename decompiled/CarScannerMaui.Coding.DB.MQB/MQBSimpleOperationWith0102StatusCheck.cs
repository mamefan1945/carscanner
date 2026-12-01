using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MQBSimpleOperationWith0102StatusCheck : MQBServiceProcedure
{
	protected MQBAdaptationOption startOption;

	protected new MQBAdaptationOption cancelOption;

	private string status_string_0102 = "";

	private string password = "";

	public MQBSimpleOperationWith0102StatusCheck(string Name, string Description, string InnerDectription, string Unit, string startCommand, string stopCommand, string Password, bool PasswordVisible)
	{
		base.Name = Name;
		base.Description = Description;
		InnerDescription = InnerDescription;
		this.Unit = Unit;
		startOption = new MQBAdaptationOption("Start", startCommand, new TranslationItem("ru", "Запуск"));
		cancelOption = new MQBAdaptationOption("Cancel", stopCommand, new TranslationItem("ru", "Прервать"));
		Options.Add(startOption);
		Options.Add(cancelOption);
		password = Password;
	}

	protected override async Task<CodingRequestResult> OptionExecute(string optionValue, IProgress<string> progress)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		ResponseReceivedDelegate checkReceivedResponseForNegativeResult = (OBDRequest request, string data) =>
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
		ResponseReceivedDelegate value = (OBDRequest request, string data) =>
		{
			OBDRequest oBDRequest5 = new OBDRequest(cancelOption.Value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			if (data == null)
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest5 });
				semaphore.Release();
			}
			else if (data.Contains("NO DATA"))
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest5 });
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
					App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest5 });
					semaphore.Release();
				}
			}
		};
		OBDRequest oBDRequest = null;
		OBDRequest req_sendKey = null;
		if (optionValue == startOption.Value)
		{
			uint uint_pass = 0u;
			if (!string.IsNullOrEmpty(password) && uint.TryParse(password.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out uint_pass))
			{
				req_sendKey = new OBDRequest("2704", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
				oBDRequest = new OBDRequest("2703", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
				oBDRequest.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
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
			OBDRequest oBDRequest2 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest3 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			oBDRequest2.ResponseReceived += value;
			oBDRequest3.ResponseReceived += checkReceivedResponseForNegativeResult;
			bool status0102_finished = false;
			oBDRequest3.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else
				{
					status_string_0102 = MQBServiceProcedure.Status0102ByteToString(data[0]);
					progress.Report(status_string_0102);
					if (data[0] == 16)
					{
						status0102_finished = true;
						progress.Report(Translate.GetString("coding_OperationFinished"));
						codingResult = CodingRequestResult.Success;
						semaphore.Release();
						App.OBDReader.ClearRequestQueue();
					}
				}
			};
			OBDRequest[] new_queue = ((oBDRequest == null || req_sendKey == null) ? new OBDRequest[2] { oBDRequest2, oBDRequest3 } : new OBDRequest[4] { oBDRequest, req_sendKey, oBDRequest2, oBDRequest3 });
			App.OBDReader.ReplaceQueue(new_queue);
			await semaphore.WaitAsync();
		}
		if (optionValue == cancelOption.Value)
		{
			OBDRequest oBDRequest4 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest4.ResponseReceived += checkReceivedResponseForNegativeResult;
			oBDRequest4.ResponseReceived += (OBDRequest request, string data) =>
			{
				progress.Report(Translate.GetString("coding_OperationFinished"));
				codingResult = CodingRequestResult.Success;
				semaphore.Release();
				App.OBDReader.ClearRequestQueue();
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest4 });
			await semaphore.WaitAsync();
		}
		return codingResult;
	}
}
