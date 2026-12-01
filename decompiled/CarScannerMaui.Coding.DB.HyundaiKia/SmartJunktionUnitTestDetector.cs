using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class SmartJunktionUnitTestDetector
{
	public static async Task<List<CustomizableCodingTemplate>> GetSupportedActuators()
	{
		List<CustomizableCodingTemplate> result = new List<CustomizableCodingTemplate>();
		List<ValueItemWithTranslation> highList = PackageFileReader.DeserilzeFromEmbeddedFile<List<ValueItemWithTranslation>>("kiasmartjunction.db");
		OBDRequest oBDRequest = new OBDRequest("1003", "771", "ATFCSH771;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest("2FBC0002", "771", "ATFCSH771;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
		OBDRequest oBDRequest3 = new OBDRequest("2FBC2002", "771", "ATFCSH771;ATFCSD300000;ATFCSM1", "ATFCSM0", Repeat: false);
		bool req1_decoded = false;
		bool req2_decoded = false;
		oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				req1_decoded = true;
				foreach (int supportedId in SupportedItemsDetectorBase.GetSupportedIds(data.Select((byte inByte) => inByte.ReverseByte()).ToArray()))
				{
					string hexId = supportedId.ToString("X2");
					ValueItemWithTranslation valueItemWithTranslation = highList.FirstOrDefault((ValueItemWithTranslation valueItemWithTranslation2) => valueItemWithTranslation2.Value == hexId);
					if (valueItemWithTranslation != null)
					{
						CustomizableCodingTemplate item = CreateActuatorTestUDS(supportedId, valueItemWithTranslation.Title);
						result.Add(item);
					}
				}
			}
		};
		oBDRequest3.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				req2_decoded = true;
				int[] array = (from num2 in SupportedItemsDetectorBase.GetSupportedIds(data.Select((byte inByte) => inByte.ReverseByte()).ToArray())
					select num2 += 32).ToArray();
				for (int num = 0; num < array.Length; num++)
				{
					int id = array[num];
					string hexId = id.ToString("X2");
					ValueItemWithTranslation valueItemWithTranslation = highList.FirstOrDefault((ValueItemWithTranslation valueItemWithTranslation2) => valueItemWithTranslation2.Value == hexId);
					if (valueItemWithTranslation != null)
					{
						CustomizableCodingTemplate item = CreateActuatorTestUDS(id, valueItemWithTranslation.Title);
						result.Add(item);
					}
				}
			}
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[3] { oBDRequest, oBDRequest2, oBDRequest3 });
		await App.OBDReader.WaitForCommandQueue();
		return result;
	}

	public static CustomizableCodingTemplate CreateActuatorTestUDS(int id, string title)
	{
		return SupportedItemsDetectorBase.CreateActuatorTest(id, Translate.GetString("coding_ActuatorTest") + " - " + title, "771", "BC{0}03", "BC{0}00", "2F", "1003", CodingGroup.Other);
	}
}
