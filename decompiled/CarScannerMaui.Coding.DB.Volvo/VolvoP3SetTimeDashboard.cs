using System;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.Volvo;

internal class VolvoP3SetTimeDashboard : CustomizableCodingTemplate
{
	private bool beforePing;

	public override bool HasCurrentState
	{
		get
		{
			return false;
		}
		set
		{
			base.HasCurrentState = value;
		}
	}

	public VolvoP3SetTimeDashboard()
	{
		MakeChangesToInitialData = false;
		Name = "Set current time (Volvo P3)";
		Description = "WARNING! This procedure requires ELM327 device with ability to access MS-CAN bus and ST commands support (e.g. OBDLink MX+)";
		InnerDescription = "There would be no response from the car, so Car Scanner doesn't actually know, if time was set or not";
		Translations.Add(new TranslationItem("ru", "Установка времени (Volvo P3)", "Внимание! Для этой процедуры требуется адаптер ELM327 с возможностью доступа к шине MS-CAN и поддержкой ST команд (например OBDLink MX+)", "Автомобиль никак не отвечает на команду установки времени, поэтому Car Scanner не знает, установлено оно или нет."));
		RequestHeader = "201";
		ResponseHeader = "209";
		ValueType = AdaptationValueTypes.OptionType;
		Group = CodingGroup.ServiceProcedures;
		Options.Add(new MQBAdaptationOption("Set current time (MS-CAN 11 bit)", "MS11", new TranslationItem("ru", "Установить текущее время (MS-CAN 11 bit)")));
		Options.Add(new MQBAdaptationOption("Set current time (HS-CAN 11 bit)", "HS11", new TranslationItem("ru", "Установить текущее время (HS-CAN 11 bit)")));
		Options.Add(new MQBAdaptationOption("Set current time (MS-CAN 29 bit)", "MS29", new TranslationItem("ru", "Установить текущее время (MS-CAN 29 bit)")));
		Options.Add(new MQBAdaptationOption("Set current time (HS-CAN 29 bit)", "HS29", new TranslationItem("ru", "Установить текущее время (HS-CAN 29 bit)")));
		beforePing = SharedSettings.Current.AlwaysPingECU;
		ReadModeAndAddress = "";
		HasCurrentState = false;
		PasswordVisible = false;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		DateTime nowSafe = DateTimeNowHelper.NowSafe;
		int hour = nowSafe.Hour;
		int minute = nowSafe.Minute;
		string text = "201";
		string value2 = "STP53";
		string value3 = "209";
		string value4 = "";
		string text2 = "";
		switch (value)
		{
		case "MS29":
			text = "000201";
			value2 = "STP54";
			value3 = "00000209";
			value4 = "ATCP00";
			text2 = "ATCP18";
			break;
		case "MS11":
			text = "201";
			value2 = "STP53";
			value3 = "209";
			break;
		case "HS29":
			text = "000201";
			value2 = "ATSP7";
			value3 = "00000209";
			value4 = "ATCP00";
			text2 = "ATCP18";
			break;
		case "HS11":
			text = "201";
			value2 = "ATSP6";
			value3 = "209";
			break;
		}
		if (beforePing)
		{
			SharedSettings.Current.AlwaysPingECU = false;
		}
		try
		{
			OBDRequest req = new OBDRequest("000134" + minute.ToString("X2") + hour.ToString("X2") + "000000", text, $"{value2};ATCAF0;ATCFC0;ATCRA{value3};ATSH{text};{value4}", "ATCAF1;ATCFC1;ATAR;ATSPDEF;ATSH" + App.OBDReader.GetDefaultHeader() + ";" + text2, Repeat: false);
			await App.OBDReader.ClearRequestQueue();
			string[] beforeCommands = req.BeforeCommands;
			foreach (string data in beforeCommands)
			{
				await App.OBDReader.SendString(data);
				await App.OBDReader.ReadData();
			}
			await App.OBDReader.SendString(req.Command);
			await App.OBDReader.ReadData();
			await App.OBDReader.SendString(req.Command);
			await App.OBDReader.ReadData();
			await App.OBDReader.SendString(req.Command);
			await App.OBDReader.ReadData();
			beforeCommands = req.AfterCommands;
			foreach (string data2 in beforeCommands)
			{
				await App.OBDReader.SendString(data2);
				await App.OBDReader.ReadData();
			}
		}
		catch (Exception)
		{
		}
		SharedSettings.Current.AlwaysPingECU = beforePing;
		return CodingRequestResult.Success;
	}
}
