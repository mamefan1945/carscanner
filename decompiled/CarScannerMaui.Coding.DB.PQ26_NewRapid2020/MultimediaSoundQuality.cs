using System;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26_NewRapid2020;

internal static class MultimediaSoundQuality
{
	public static ICodingContainer PQ26AudioDatasets()
	{
		Func<byte[], MQBDataSet2EWriteOnly, string> getCurrentStateDelegate = (byte[] data, MQBDataSet2EWriteOnly coding) =>
		{
			if (data == null || data.Length < 6)
			{
				return MQBAdaptationTemplate.UNKNOWN_TITLE;
			}
			try
			{
				for (int num = 0; num < data.Length; num += 7)
				{
					byte[] array = new byte[7];
					Array.Copy(data, num, array, 0, array.Length);
					string text = BitHelpers.ByteArrayToHexString(array);
					if (text.StartsWith(coding.Address))
					{
						string version = text.Substring(4);
						version = version.Substring(0, version.Length - 2);
						MQBAdaptationOption mQBAdaptationOption = coding.Options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption2) => mQBAdaptationOption2.Value.StartsWith(version));
						if (mQBAdaptationOption == null)
						{
							break;
						}
						return mQBAdaptationOption.Title;
					}
				}
			}
			catch (Exception)
			{
			}
			return MQBAdaptationTemplate.UNKNOWN_TITLE;
		};
		return new MQBDataSet2EWriteOnly("7201", CodingGroup.MultimediaSoundQuality, "Sound processing preset (MIB3/Bolero/7201)", "WARNING! THIS FUNCTION IS EXPERIMENTAL! DON'T USE IT!\nThis feature changes sound configuration to improve sound quality.", "Attention! Some variants doesn't support equlizer. It would dissappear after multimedia unit restart. To bring it back - apply option with equalizer and restart your multimedia system.\nWARNING! THIS FUNCTION IS EXPERIMENTAL! DON'T USE IT! There's no way to revert this operation. You can't use coding history to revert it.\nOnce you have applied sound processing preset, you can only switch between other presets, but you can't clear it.\nThis function requires high quality ELM327 device!", "20103", "1003;1040", "1003;1040;22F1A0;22F1A1;2704;2EF198;2EF199;2EF1A0;2EF1A1;", "", "5F", "vag.mib3soundpq26", "F1B1", getCurrentStateDelegate)
		{
			Translations = 
			{
				new TranslationItem("ru", "Предустановки обработки звука (MIB3/Bolero/7201)", "Этот пункт изменяет предустановки, ответственные за обработку звука (\"параметрию\")\nВНИМАНИЕ! ЭКСПЕРИМЕНТАЛЬНАЯ ФУНКЦИЯ! НЕ ИСПОЛЬЗУЙТЕ ЕЕ!", "\nВНИМАНИЕ! Эту операцию невозможно отменить! ФУНКЦИЯ ЭКСПЕРИМЕНТАЛЬНАЯ! НЕ ИСПОЛЬЗУЙТЕ ЕЕ! ПОМНИТЕ, ЧТО ВСЕ НА ВАШ СТРАХ И РИСК!\nВы сможете изменять варианты предустановок, но не сможете возвращаться к первоначальным через историю кодирования.\nПредупреждение! С некоторыми вариантами после перезагрузки или выключения мультимедийной системы пропадет эквалайзер. Эквалайзер можно вернуть, если применить вариант с поддержкой эквалайзера и перезагрузить мультимедиа.\nДля корректной работы этого пункта необходим качественный адаптер ELM327!")
			}
		};
	}

	public static ICodingContainer Rapid2020SoundAnn7202()
	{
		Func<byte[], MQBDataSet2EWriteOnly, string> getCurrentStateDelegate = (byte[] data, MQBDataSet2EWriteOnly coding) =>
		{
			if (data == null || data.Length < 6)
			{
				return MQBAdaptationTemplate.UNKNOWN_TITLE;
			}
			try
			{
				for (int num = 0; num < data.Length; num += 7)
				{
					byte[] array = new byte[7];
					Array.Copy(data, num, array, 0, array.Length);
					string text = BitHelpers.ByteArrayToHexString(array);
					if (text.StartsWith(coding.Address))
					{
						string version = text.Substring(4);
						version = version.Substring(0, version.Length - 2);
						MQBAdaptationOption mQBAdaptationOption = coding.Options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption2) => mQBAdaptationOption2.Value.StartsWith(version));
						if (mQBAdaptationOption == null)
						{
							break;
						}
						return mQBAdaptationOption.Title;
					}
				}
			}
			catch (Exception)
			{
			}
			return MQBAdaptationTemplate.UNKNOWN_TITLE;
		};
		return new MQBDataSet2EWriteOnly("7202", CodingGroup.MultimediaSoundQuality, "Speakers preset (MIB3/7202)", "WARNING! THIS FUNCTION IS EXPERIMENTAL! DON'T USE IT!\nThis feature is a part of speakers configuration change", "\nWARNING! THIS FUNCTION IS EXPERIMENTAL! DON'T USE IT! There's no way to revert this operation. You can't use coding history to revert it.\nThis function requires high quality ELM327 device!", "20103", "1003;1040", "1003;1040;22F1A0;22F1A1;2704;2EF198;2EF199;2EF1A0;2EF1A1;", "", "5F", "vag.rapid2020_7202_sound_ann", "F1B1", getCurrentStateDelegate)
		{
			Translations = 
			{
				new TranslationItem("ru", "Предустановки колонок (MIB3/7202)", "Изменение части параметрии, ответственной за колонки на стандартную с 6 динамиками (4 впереди + 2 сзади)\nВНИМАНИЕ! ЭКСПЕРИМЕНТАЛЬНАЯ ФУНКЦИЯ! НЕ ИСПОЛЬЗУЙТЕ ЕЕ!", "\nВНИМАНИЕ! Эту операцию невозможно отменить! ФУНКЦИЯ ЭКСПЕРИМЕНТАЛЬНАЯ! НЕ ИСПОЛЬЗУЙТЕ ЕЕ! ПОМНИТЕ, ЧТО ВСЕ НА ВАШ СТРАХ И РИСК!\nДля корректной работы этого пункта необходим качественный адаптер ELM327!")
			}
		};
	}
}
