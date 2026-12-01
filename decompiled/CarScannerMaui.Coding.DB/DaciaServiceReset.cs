using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB;

internal class DaciaServiceReset : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public DaciaServiceReset()
	{
		Name = "Reset service reminder";
		Description = "Compatibility: Dacia / Dacia based Renault\nWARNING! This service operation wasn't tested on a real car! Only on emulator! Do this at your own risk!";
		Translations.Add(new TranslationItem("ru", "Сброс межсервисного интервала", "Совместимость: Dacia, Renault (на платформе Dacia).\nВНИМАНИЕ! Эта операция не была проверена на живом автомобиле, только на эмуляторе! Используйте на свой страх и риск! Буду благодарен, если сообщите о результатах!"));
		RequestHeader = "743";
		ResponseHeader = "763";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset", "00", new TranslationItem("ru", "Сбросить")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		HasCurrentState = false;
		Group = CodingGroup.ServiceProcedures;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "ATSP6;ATSH743;ATFCSH743;ATFCSD300000;ATFCSM1;ATCRA763";
		AfterCommands = "ATSH7DF;ATAR;ATFCSM0";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CurrentState = "";
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		OBDRequest oBDRequest = new OBDRequest("10C0", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		OBDRequest oBDRequest2 = new OBDRequest("310200", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("710200") || data.Contains("037F3178"))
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
					if (data.Length >= 12 && data.Contains("7F2F"))
					{
						int num = data.IndexOf("7F2F");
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
			semaphore.Release();
		};
		OBDRequest oBDRequest3 = new OBDRequest("1103", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[3] { oBDRequest, oBDRequest2, oBDRequest3 });
		await semaphore.WaitAsync();
		await Task.Delay(500);
		return codingResult;
	}
}
