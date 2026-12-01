using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MQBCantonDataSetMIB2 : MQBAudioDataSetBase
{
	public MQBCantonDataSetMIB2()
		: base("vag.cantonmib2")
	{
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("47");
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("47");
		RequiresPro = true;
		Name = "Additional amplifier (CANTON, Fender, Dynaudio, etc.) sound processing preset (MIB2)";
		Description = "This feature changes sound configuration in additional amplifier (unit 47) to improve sound quality.\nWARNING! It takes about 3-5 minutes to read current data and 5-15 minutes to write new value!";
		InnerDescription = "This feature requires high quality ELM327! With low quality ELM327 there's a high possibility to break data saving process.";
		Address = 851968;
		DataLength = 65536;
		DataLengthFormatLength = 4;
		AddressFormatLength = 4;
		ATST = "16";
		Translations.Add(new TranslationItem("ru", "Предустановки обработки звука усилителем дополнительной акустической системы Canton, Fender, Dynaudio и т.п. (MIB2)", "Этот пункт изменяет предустановки, ответственные за обработку звука (\"параметрию\") усилителем дополнительной акустической системы (блок 47).\nВНИМАНИЕ! Чтение текущего значения занимает 3-5 минут. Запись нового значения занимает 5-15 минут.", "\nДля корректной работы этого пункта необходим качественный адаптер ELM327! С некачественным адаптером есть высокий шанс того, что запись будет прервана в середине процесса.\nПеред записью нового значения убедитесь, что этот процесс не будет прерван (входящим звонком или другим фактором)."));
		allowWhileEngineRunning = true;
		allowExecuteWithEmptyOriginalData = false;
	}
}
