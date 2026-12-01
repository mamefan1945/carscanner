using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Toyota;

internal class ToyotaTPMSSensorModel : CustomizableCodingTemplate
{
	private List<ToyotaA8Item> A801Items = new List<ToyotaA8Item>();

	private List<ToyotaA8Item> A803Items = new List<ToyotaA8Item>();

	public ObservableCollection<ToyotaTPMSSensorItem> SensorItems { get; private set; } = new ObservableCollection<ToyotaTPMSSensorItem>();

	public ToyotaTPMSSensorModel()
	{
		Name = "TPMS sensors";
		ValueType = AdaptationValueTypes.ToyotaTPMSSensor;
	}

	private void TPMS_Request_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		_ = request.Command;
		string id = request.Command.Substring(2);
		if (data.Length < 4)
		{
			ToyotaTPMSSensorItem item = new ToyotaTPMSSensorItem(id, null);
			SensorItems.Add(item);
		}
		else
		{
			ToyotaTPMSSensorItem item2 = new ToyotaTPMSSensorItem(id, data);
			SensorItems.Add(item2);
		}
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		A801Items.Clear();
		OBDRequest oBDRequestForUnit = ToyotaUnitsDetector.GetOBDRequestForUnit("A801", "750", "2A");
		oBDRequestForUnit.ResponseReceived += (OBDRequest req, string response) =>
		{
			List<ToyotaA8Item> collection = ToyotaA8Parser.ParseResponse(req, "2A", response);
			A801Items.AddRange(collection);
		};
		A803Items.Clear();
		OBDRequest oBDRequestForUnit2 = ToyotaUnitsDetector.GetOBDRequestForUnit("A803", "750", "2A");
		oBDRequestForUnit2.ResponseReceived += (OBDRequest req, string response) =>
		{
			List<ToyotaA8Item> collection = ToyotaA8Parser.ParseResponse(req, "2A", response);
			A803Items.AddRange(collection);
		};
		SensorItems.Clear();
		OBDRequest oBDRequestForUnit3 = ToyotaUnitsDetector.GetOBDRequestForUnit("210F", "750", "2A");
		oBDRequestForUnit3.ResponseDecoded += TPMS_Request_ResponseDecoded;
		OBDRequest oBDRequestForUnit4 = ToyotaUnitsDetector.GetOBDRequestForUnit("2110", "750", "2A");
		oBDRequestForUnit4.ResponseDecoded += TPMS_Request_ResponseDecoded;
		OBDRequest oBDRequestForUnit5 = ToyotaUnitsDetector.GetOBDRequestForUnit("2111", "750", "2A");
		oBDRequestForUnit5.ResponseDecoded += TPMS_Request_ResponseDecoded;
		OBDRequest oBDRequestForUnit6 = ToyotaUnitsDetector.GetOBDRequestForUnit("2112", "750", "2A");
		oBDRequestForUnit6.ResponseDecoded += TPMS_Request_ResponseDecoded;
		OBDRequest oBDRequestForUnit7 = ToyotaUnitsDetector.GetOBDRequestForUnit("2113", "750", "2A");
		oBDRequestForUnit7.ResponseDecoded += TPMS_Request_ResponseDecoded;
		OBDRequest[] new_queue = new OBDRequest[7] { oBDRequestForUnit, oBDRequestForUnit2, oBDRequestForUnit3, oBDRequestForUnit4, oBDRequestForUnit5, oBDRequestForUnit6, oBDRequestForUnit7 };
		App.OBDReader.ReplaceQueue(new_queue);
		await App.OBDReader.WaitForCommandQueue();
		if (A801Items.Count > 0 && A803Items.Count > 0 && A803Items.FirstOrDefault((ToyotaA8Item toyotaA8Item) => toyotaA8Item.IdHex == "0E") != null && SensorItems.Count > 0)
		{
			return CodingRequestResult.Success;
		}
		return CodingRequestResult.UnknownError;
	}
}
