using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26_NewRapid2020;

internal class MIM_MIB3PQ26WriteOnly : VIM_MIB3v2
{
	public MIM_MIB3PQ26WriteOnly()
	{
		Name = "Mirror link in motion speed threshold (MIB3)";
		Description = "Use this to activate MirrorLink in motion";
		InnerDescription = "To activate MirrorLink in motion, set speed to 255 (on some cars - 180)\nPrerequisites:\n1) MIB3\n2) Ignition turned ON\n3) Engine not running\n";
		Translations.Clear();
		Translations.Add(new TranslationItem("ru", "Порог скорости отключения MirrorLink в движении (MIB3)", "Используйте для активации MirrorLink в движении", "ФУНКЦИЯ ЭКСПЕРИМЕНТАЛЬНАЯ! ПОМНИТЕ, ЧТО ВСЕ НА ВАШ СТРАХ И РИСК!\nВНИМАНИЕ! Чтение текущего состояния и возврат к предыдущему значению через историю кодирования не поддерживается!\nЧтобы активировать MirrorLink в движении, задайте скорость для отключения 255 (на некоторых автомобилях - 180)\nУсловия:\n1) MIB3\n2) Зажигание включено\n3) Двигатель не запущен"));
		HasCurrentState = false;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CurrentState = "0";
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		LastReadData = BitHelpers.ConvertHexToBytesX("5630303310052005FF000000000000000000300506020602FF00FF00000C00772089");
		byte speed = 0;
		if (!byte.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out speed))
		{
			return CodingRequestResult.WrongInputValue;
		}
		OBDRequest oBDRequest = new OBDRequest("010C", Repeat: false);
		bool engineIsRunning = false;
		oBDRequest.ResponseDecoded += (OBDRequest rpm_req2, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length >= 2 && (data[0] * 256 + data[1]) / 4 > 0)
			{
				engineIsRunning = true;
			}
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
		await App.OBDReader.WaitForCommandQueue();
		if (engineIsRunning)
		{
			return CodingRequestResult.WrongConditions;
		}
		byte[] array = new byte[LastReadData.Length - 4];
		Array.Copy(LastReadData, 0, array, 0, array.Length);
		array[22] = speed;
		for (int num = 4; num < array.Length - 4; num++)
		{
			if (array[num] == 6)
			{
				array[num] = speed;
			}
		}
		byte[] second = Crc32.Calculate(array);
		string checked_value = BitHelpers.ByteArrayToHexString(array.Concat(second).ToArray());
		return await WriteDataToECU(password, value, progress, LastReadData, checked_value);
	}
}
