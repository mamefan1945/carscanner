using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class HyundaiDPFRegen : CustomizableCodingTemplate
{
	private List<IPIDFloatValue> pids = new List<IPIDFloatValue>();

	public override bool HasCurrentState
	{
		get
		{
			return true;
		}
		set
		{
			base.HasCurrentState = value;
		}
	}

	public HyundaiDPFRegen()
	{
		Name = "DPF Forced regeneration";
		Description = "Experimental function! Compatibility not guaranteed!";
		InnerDescription = "WARNING! Function not tested!\r\nPrerequisites:\r\n1) Coolant: >70 C\r\n2) Gearbox: P\r\n3) Engine running idle\r\n4) Turn on consumption related parts (A/C, headlights, etc)\r\n\r\nWARNING! Service regeneration may occur excessive temperature in the engine room. Please open vehicle hood and take off the engine cover to protect engine part.";
		RequestHeader = "7E0";
		ResponseHeader = "7E8";
		ATST = "96";
		OpenSessionCommand = "1003";
		PreWriteCommands = "22ED04;22ED1F;22ED94;2701;2702;31010272;22ED04;22ED1F;22ED94;22ED1E;22E0F1";
		PostWriteCommands = "3101023503;22ED04;22ED1F;22ED94;22ED1E";
		ReadModeAndAddress = "";
		WriteModeAndAddress = "";
		MakeChangesToInitialData = false;
		MQBAdaptationOption item = new MQBAdaptationOption("Start", "3101023501");
		MQBAdaptationOption item2 = new MQBAdaptationOption("Stop", "3101023502");
		Options.Add(item);
		Options.Add(item2);
		ValueType = AdaptationValueTypes.OptionType;
		Group = CodingGroup.EngineAndPowertrain;
		HasCurrentState = true;
		PasswordVisible = false;
		Translations.Add(new TranslationItem("ru", "Сервисная регенерация (прожиг) сажевого фильтра", "ВНИМАНИЕ! Экспериментальная функция! Совместимость не гарантируется!", "Условия для запуска:\nТемпература ОЖ >70\nПоложение селектора АКПП: P\nДвигатель работает на холостом ходу\nВключите потребители (кондиционер, свет и т.п.)\nВНИМАНИЕ! Сервисная регенерация может вызвать очень большое тепловыделение в подкапотном пространстве! Пожалуйста, откройте капот и снимите крышку двигателя."));
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		List<CustomPID> list = CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.Header == "7E0" && customPID.Name != null && customPID.Name.Contains("DPF") && customPID.Units != UnitsHelper.Units.km).ToList();
		OBDRequest[] array = (from command in list.Select((CustomPID customPID) => customPID.Command).Distinct().ToList()
			select new OBDRequest(command, GetRequestHeaderForELM327(), "", "", Repeat: true)
			{
				DoNotDecode = false
			}).ToArray();
		foreach (IPIDFloatValue pid in pids)
		{
			pid.ValueChanged -= Pid_ValueChanged;
		}
		pids.Clear();
		pids.AddRange(list);
		foreach (CustomPID item2 in list)
		{
			item2.ValueChanged -= Pid_ValueChanged;
			item2.ValueChanged += Pid_ValueChanged;
		}
		App.OBDReader.ReplaceQueue(array);
		List<OBDRequest> cycleRequests = new List<OBDRequest>();
		OBDRequest item = new OBDRequest("3101023503", GetRequestHeaderForELM327(), "", "", Repeat: true)
		{
			DoNotDecode = true
		};
		cycleRequests.Add(item);
		if (array.Length == 0)
		{
			cycleRequests.AddRange((from command in "22ED1E;22E0F1;22ED04;22ED1F;22ED94".Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select new OBDRequest(command, GetRequestHeaderForELM327(), "", "", Repeat: true)
				{
					DoNotDecode = true
				}).ToArray());
		}
		else
		{
			cycleRequests.AddRange(array);
		}
		CodingRequestResult codingRequestResult = await base.Execute(password, value, UserFriendlyValue, progress, originalData, skipIfTheSameData);
		if (codingRequestResult == CodingRequestResult.Success)
		{
			if (value == "3101023501")
			{
				App.OBDReader.ReplaceQueue(cycleRequests);
			}
			else
			{
				App.OBDReader.ClearRequestQueue();
			}
			return CodingRequestResult.Success;
		}
		return codingRequestResult;
	}

	private void Pid_ValueChanged(object sender, PID e)
	{
		StringBuilder stringBuilder = new StringBuilder(pids.Count * 6);
		foreach (IPIDFloatValue pid in pids)
		{
			stringBuilder.Append(pid.Name);
			stringBuilder.Append(": ");
			stringBuilder.Append(UnitsHelper.GetValue(pid.Value, pid.Units));
			stringBuilder.Append(' ');
			stringBuilder.Append(UnitsHelper.GetCaption(pid.Units));
			stringBuilder.Append("\r\n");
		}
		string currentState = stringBuilder.ToString();
		CurrentState = currentState;
	}
}
