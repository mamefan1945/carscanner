using System;
using System.Threading.Tasks;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.Renault;

internal class EPSBackup : CustomizableCodingTemplate
{
	private string[] addresses = new string[15]
	{
		"01C7", "01E7", "01C6", "01C3", "017D", "01D0", "01CE", "01CF", "012A", "01CB",
		"0168", "C000", "C200", "01CD", "01CA"
	};

	public EPSBackup()
	{
		Name = "EPS Configuration Backup";
		InnerDescription = "This creates 15 items in Coding History, that you can use to restore your EPS module configuration";
		RequestHeader = "742";
		ResponseHeader = "762";
		Group = CodingGroup.Other;
		HasCurrentState = false;
		PasswordVisible = false;
		Options.Add(new MQBAdaptationOption("CREATE BACKUP", "00", new TranslationItem("ru", "СОЗДАТЬ РЕЗЕРВНУЮ КОПИЮ")));
		TranslationItem item = new TranslationItem("ru", "Резервное копирование конфигурации EPS (ЭУР)")
		{
			AdditionalText = "Этот пункт создает в Истории кодирования 15 пунктов с настройками блока ЭУР. Для восстановления воспользуйтесь историей кодирование и восстановите все 15 пунктов."
		};
		Translations.Add(item);
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		for (int i = 0; i < addresses.Length; i++)
		{
			string addr = addresses[i];
			CustomizableCodingContainerBackupBase customizableCodingContainerBackupBase = new CustomizableCodingContainerBackupBase
			{
				RequestHeader = RequestHeader,
				ResponseHeader = ResponseHeader,
				Name = Name + " [" + addr + "]",
				MakeChangesToInitialData = true,
				PasswordVisible = false,
				Protocol = "6",
				OpenSessionCommand = "1003",
				PostWriteCommands = "1101",
				ReadModeAndAddress = "22" + addr,
				WriteModeAndAddress = "2E" + addr
			};
			progress?.Report("Reading " + addr + "...");
			CodingRequestResult codingRequestResult = await customizableCodingContainerBackupBase.Execute("", "", "", null);
			progress?.Report("Reading " + addr + ": " + MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult));
			if (codingRequestResult != CodingRequestResult.Success)
			{
				return codingRequestResult;
			}
		}
		return CodingRequestResult.Success;
	}
}
