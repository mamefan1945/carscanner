using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.Renault;

internal class VestaAMTProcedure : ICodingContainer, INotifyPropertyChanged, IServiceProcedure
{
	protected string RequestHeader = "7E1";

	protected string ResponseHeader = "7E9";

	protected string ATST = "FA";

	protected string ID = "";

	private MQBAdaptationOption startOption;

	private MQBAdaptationOption stopOption;

	private string _CurrenState = "";

	protected bool StopRequested;

	public CodingGroup Group { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public string InnerDescription { get; set; }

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

	public bool HasCurrentState { get; set; }

	public string Password { get; set; }

	public string PasswordHint => "";

	public ObservableCollection<MQBAdaptationOption> Options { get; set; } = new ObservableCollection<MQBAdaptationOption>();

	public bool RequiresPro { get; set; } = true;

	public AdaptationValueTypes ValueType => AdaptationValueTypes.OptionType;

	public event PropertyChangedEventHandler PropertyChanged;

	public VestaAMTProcedure(string id, string name, string description, string innerDescription)
	{
		Group = CodingGroup.ServiceProcedures;
		ID = id;
		Name = name;
		Description = description;
		InnerDescription = innerDescription;
		startOption = new MQBAdaptationOption("1. Start", "31" + ID + "00", new TranslationItem("ru", "1. Запуск"));
		stopOption = new MQBAdaptationOption("1. Start", "32" + ID, new TranslationItem("ru", "2. Прервать"));
		Options.Add(startOption);
		Options.Add(stopOption);
	}

	public async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		CodingRequestResult result = CodingRequestResult.UnknownError;
		string beforeCommand = $"ATSH{RequestHeader};ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATST{ATST};ATCRA{ResponseHeader}";
		string afterCommand = "ATAR;ATFCSM0";
		OBDRequest openSessionReq = new OBDRequest("10C0", RequestHeader, beforeCommand, afterCommand, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		OBDRequest resetReq = new OBDRequest("1102", RequestHeader, beforeCommand, afterCommand, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		resetReq.ResponseReceived += ResetReq_ResponseReceived;
		OBDRequest stopReq = new OBDRequest("32" + ID, RequestHeader, beforeCommand, afterCommand, Repeat: false);
		if (value == startOption.Value)
		{
			StopRequested = false;
			OBDRequest oBDRequest = new OBDRequest(value, RequestHeader, beforeCommand, afterCommand, Repeat: false)
			{
				ELMFormat = ELMFormat.CAN11bit
			};
			OBDRequest continueReq = new OBDRequest("31" + ID + "01", RequestHeader, beforeCommand, afterCommand, Repeat: false)
			{
				ELMFormat = ELMFormat.CAN11bit
			};
			string negativePattern = "037F" + oBDRequest.Command.Substring(0, 2);
			_ = negativePattern + "78";
			string continueWithRepeatPattern = "0371" + ID + "01";
			string finishedSuccessPattern = "0271" + ID;
			string negativeCode03Pattern = "0371" + ID + "03";
			string finishedWithCode02Pattern = "0371" + ID + "02";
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
					if (source.Any((string line) => line.Contains(finishedSuccessPattern) || line.Contains(finishedWithCode02Pattern)))
					{
						progress?.Report("Операция завершена");
						result = CodingRequestResult.Success;
						App.OBDReader.ReplaceQueue(new OBDRequest[3] { stopReq, resetReq, resetReq });
					}
					else if (source.Any((string line) => line.Contains(continueWithRepeatPattern)))
					{
						progress?.Report("Операция выполняется");
						App.OBDReader.ReplaceQueue(new OBDRequest[1] { continueReq });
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
			oBDRequest.ResponseReceived += value2;
			continueReq.ResponseReceived += value2;
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { openSessionReq, oBDRequest });
			await App.OBDReader.WaitForCommandQueue();
		}
		if (value == stopOption.Value)
		{
			StopRequested = true;
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { openSessionReq, stopReq });
			await App.OBDReader.WaitForCommandQueue();
			result = CodingRequestResult.Success;
		}
		return result;
	}

	private void ResetReq_ResponseReceived(OBDRequest request, string data)
	{
		Task.Delay(1000).Wait();
	}

	public virtual async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		return CodingRequestResult.Success;
	}

	public static ICodingContainer[] VestaAMTProcedures()
	{
		string text = "\nВНИМАНИЕ! Помните, что все процедуры вы выполняете на свой страх и риск и помните, что ответственность за все негативные последствия несете только Вы!";
		VestaAMTProcedure vestaAMTProcedure = new VestaAMTProcedure("22", "1. Процедура обучения коробки передач (для коробки передач АМТ)", "", "Функция обучения коробки передач измеряет и сохраняет значения конечных положений актуатора переключения передачи для каждой передачи и положений актуатора выбора передачи для каждой нейтрали линии выбора передачи.\nВ процессе обучения также осуществляется проверка достоверности конечных положений актуатора.\nСтарт процедуры обучения проводится независимо от фактического положения актуатора.\nДлительность процедуры: около 1 минуты.\nПосле завершения процедуры необходимо выключить зажигание и подождать не менее 60 секунд (до отключения главного реле) для корректного сохранения результатов в памяти блока управления!\nУсловия для выполнения процедуры:\n-напряжение АКБ > 10 В;\n-температура электроприводов актуатора< 130 oC;\n-зажигание включено;\n-автомобиль находится в неподвижном состоянии;\n-коробка передач в нейтральном положении;\n-двигатель не работает." + text);
		VestaClutchKissPointAdaptation vestaClutchKissPointAdaptation = new VestaClutchKissPointAdaptation();
		vestaClutchKissPointAdaptation.InnerDescription += text;
		VestaAMTProcedure vestaAMTProcedure2 = new VestaAMTProcedure("18", "2. Процедура обучения конечных положений сцепления (для коробки передач АМТ)", "", "Функция обучения конечных положений сцепления измеряет и сохраняет значения положений актуатора выключения сцепления, соответствующие выключенному и полностью включенному сцеплению.\nДлительность процедуры: около 5 секунд.\nПосле завершения процедуры необходимо выключить зажигание и подождать не менее 60 секунд (до отключения главного реле) для корректного сохранения результатов в памяти блока управления!\nУсловия для выполнения процедуры:\n-напряжение АКБ > 10 В;\n-зажигание включено;\n-автомобиль находится в неподвижном состоянии;\n-коробка передач в нейтральном положении;\n-двигатель не работает." + text);
		VestaAMTProcedure vestaAMTProcedure3 = new VestaAMTProcedure("25", "Сброс счетчиков защиты сцепления", "", text);
		CustomizableCodingTemplate customizableCodingTemplate = new CustomizableCodingTemplate
		{
			Name = "Перезагрузка блока управления роботизированной коробки передач",
			Description = "",
			InnerDescription = text,
			Options = 
			{
				new MQBAdaptationOption("Сброс", "02")
			},
			ReadModeAndAddress = "",
			WriteModeAndAddress = "11",
			HasCurrentState = false,
			PreWriteCommands = "10C0",
			RequestHeader = "7E1",
			ResponseHeader = "7E9",
			PasswordVisible = false,
			ValueType = AdaptationValueTypes.OptionType
		};
		return new ICodingContainer[5] { vestaAMTProcedure, vestaClutchKissPointAdaptation, vestaAMTProcedure2, vestaAMTProcedure3, customizableCodingTemplate };
	}
}
