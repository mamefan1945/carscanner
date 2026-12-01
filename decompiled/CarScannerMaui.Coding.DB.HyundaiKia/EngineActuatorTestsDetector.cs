using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class EngineActuatorTestsDetector
{
	public static async Task<List<CustomizableCodingTemplate>> GetSupportedActuators()
	{
		List<CustomizableCodingTemplate> result = new List<CustomizableCodingTemplate>();
		List<ValueItemWithTranslation> highList = PackageFileReader.DeserilzeFromEmbeddedFile<List<ValueItemWithTranslation>>("kiaengine2124actuators.db");
		bool has2124response = false;
		OBDRequest oBDRequest = new OBDRequest("1090", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest("2124", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
		oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			foreach (int supportedId in SupportedItemsDetectorBase.GetSupportedIds(data))
			{
				string hexId = supportedId.ToString("X2");
				ValueItemWithTranslation valueItemWithTranslation = highList.FirstOrDefault((ValueItemWithTranslation valueItemWithTranslation2) => valueItemWithTranslation2.Value == hexId);
				if (valueItemWithTranslation != null)
				{
					CustomizableCodingTemplate item = CreateActuatorTestFor2124(supportedId, valueItemWithTranslation.Title);
					result.Add(item);
				}
			}
			has2124response = true;
		};
		OBDRequest oBDRequest3 = new OBDRequest("22E024", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
		oBDRequest3.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			foreach (int supportedId2 in SupportedItemsDetectorBase.GetSupportedIds(data))
			{
				string hexId = supportedId2.ToString("X2");
				ValueItemWithTranslation valueItemWithTranslation = highList.FirstOrDefault((ValueItemWithTranslation valueItemWithTranslation2) => valueItemWithTranslation2.Value == hexId);
				if (valueItemWithTranslation != null)
				{
					CustomizableCodingTemplate item = CreateActuatorTestFor22E024(supportedId2, valueItemWithTranslation.Title);
					result.Add(item);
				}
			}
			has2124response = true;
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[3] { oBDRequest, oBDRequest2, oBDRequest3 });
		await App.OBDReader.WaitForCommandQueue();
		if (!has2124response)
		{
			List<ValueItemWithTranslation> lowList = PackageFileReader.DeserilzeFromEmbeddedFile<List<ValueItemWithTranslation>>("kiaenginelowactuators.db");
			OBDRequest oBDRequest4 = new OBDRequest("1090", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
			int counter = 0;
			OBDRequest oBDRequest5 = new OBDRequest("30000A", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
			OBDRequest oBDRequest6 = new OBDRequest("30200A", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
			OBDRequest oBDRequest7 = new OBDRequest("30400A", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
			OBDRequest oBDRequest8 = new OBDRequest("30600A", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
			OBDRequest oBDRequest9 = new OBDRequest("30800A", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
			OBDRequest oBDRequest10 = new OBDRequest("30A00A", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
			bool hasReqData = false;
			ResponseDecodedDelegate value = (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					foreach (int item2 in from num in SupportedItemsDetectorBase.GetSupportedIds(data.Select((byte inByte) => inByte.ReverseByte()).ToArray())
						select num + counter)
					{
						string hexId = item2.ToString("X2");
						ValueItemWithTranslation valueItemWithTranslation = lowList.FirstOrDefault((ValueItemWithTranslation valueItemWithTranslation2) => valueItemWithTranslation2.Value == hexId);
						if (valueItemWithTranslation != null)
						{
							CustomizableCodingTemplate item = CreateActuatorTestFor2124(item2, valueItemWithTranslation.Title);
							result.Add(item);
						}
					}
					hasReqData = true;
				}
				counter += 32;
			};
			oBDRequest5.ResponseDecoded += value;
			oBDRequest6.ResponseDecoded += value;
			oBDRequest7.ResponseDecoded += value;
			oBDRequest8.ResponseDecoded += value;
			oBDRequest9.ResponseDecoded += value;
			oBDRequest10.ResponseDecoded += value;
			App.OBDReader.ReplaceQueue(new OBDRequest[7] { oBDRequest4, oBDRequest5, oBDRequest6, oBDRequest7, oBDRequest8, oBDRequest9, oBDRequest10 });
			await App.OBDReader.WaitForCommandQueue();
		}
		return result;
	}

	public static CustomizableCodingTemplate CreateActuatorTestFor2124(int id, string title)
	{
		return SupportedItemsDetectorBase.CreateActuatorTest(id, Translate.GetString("coding_ActuatorTest") + " - " + title, "7E0", "{0}07FF", "{0}0700", "30", "1090", CodingGroup.EngineAndPowertrain);
	}

	public static CustomizableCodingTemplate CreateActuatorTestFor22E024(int id, string title)
	{
		return SupportedItemsDetectorBase.CreateActuatorTest(id, Translate.GetString("coding_ActuatorTest") + " - " + title, "7E0", "F0{0}03FF", "F0{0}0300", "2F", "1090", CodingGroup.EngineAndPowertrain);
	}
}
