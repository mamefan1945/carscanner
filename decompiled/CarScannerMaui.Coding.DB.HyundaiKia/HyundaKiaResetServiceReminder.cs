using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class HyundaKiaResetServiceReminder : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public HyundaKiaResetServiceReminder()
	{
		Name = "Reset service reminder";
		Description = "";
		InnerDescription = SupportedItemsDetectorBase.GetAccessKeyWarning;
		Translations.Add(new TranslationItem("ru", "Сброс уведомления о сервисе", SupportedItemsDetectorBase.GetAccessKeyWarningRu));
		RequestHeader = "7C6";
		ResponseHeader = "7CE";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset", "2E0071", new TranslationItem("ru", "Сброс")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		Group = CodingGroup.ServiceProcedures;
		HasCurrentState = false;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "ATSP6;ATSH7C6;ATCRA7CE;20;1003;";
		AfterCommands = "ATAR;ATSH7DF";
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
		OBDRequest item = new OBDRequest("2E0071", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest[] accessKeysRequests = GetAccessKeysRequests(password, progress, () =>
		{
			if (!SharedSettings.Current.IgnoreCodingErrors)
			{
				requestResult = CodingRequestResult.WrongAccessKey;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
		});
		List<OBDRequest> list = new List<OBDRequest>();
		list.AddRange(accessKeysRequests);
		list.Add(item);
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		return requestResult;
	}

	protected OBDRequest[] GetAccessKeysRequests(string password, IProgress<string> progress, Action wrongPasswordCallback)
	{
		bool zero_seed = false;
		OBDRequest req_sendKey = new OBDRequest("2702", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest = new OBDRequest("2701", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
		{
			try
			{
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(getSeedData);
				}
				int num = BitConverter.ToInt32(getSeedData, 0);
				if (num == 0)
				{
					zero_seed = true;
				}
				if (!zero_seed)
				{
					string text = (12 - num).ToString("X8");
					req_sendKey.Command = "2702" + text;
					progress?.Report(Translate.GetString("coding_progress_SendingPassword"));
				}
				else
				{
					req_sendKey.Command = "3E";
				}
			}
			catch (Exception)
			{
				App.OBDReader.DebugWrite("\nerror_wrong_seed\n");
				req_sendKey.Command = "3E";
			}
		};
		req_sendKey.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (request.Command != "3E")
			{
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
				}
				if ((data != null && data.Contains("6702")) || SharedSettings.Current.IgnoreCodingErrors)
				{
					progress?.Report(Translate.GetString("coding_progress_SuccessPassword"));
				}
				else
				{
					wrongPasswordCallback?.Invoke();
				}
			}
		};
		return new OBDRequest[2] { oBDRequest, req_sendKey };
	}
}
