using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class YamahaCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public YamahaCANECU(string name, string requestHeader, string responseHeader, string openSessionCommand, string readCommand, string clearCommand)
	{
		Name = name;
		RequestHeader = requestHeader;
		ResponseHeader = responseHeader;
		Protocol = 6;
		OpenSessionCommands = new List<string> { openSessionCommand };
		ReadDTCCommands = new List<string> { readCommand };
		ClearDTCCommands = new List<string> { clearCommand };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		return new List<IECU>
		{
			new YamahaCANECU(BaseECU.ECU_ENGINE_NAME, "7E0", "7E8", "1003", "18A1FFFF", "14FFFFFF"),
			new YamahaCANECU(BaseECU.ECU_ABS_NAME, "7E3", "7EB", "1003", "18A1FFFF", "14FFFFFF")
		};
	}

	protected override void DtcReadRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data == null || data.Length == 0)
		{
			return;
		}
		ECUExists = true;
		List<DTCItemV2> dtcs = DTCDecoder.DecodeData(request, request.Header, data);
		if (RemoveOtherRequestsIfUDSReadResponded && !string.IsNullOrEmpty(request.Header) && dtcs.Count > 0 && request.Command.StartsWith("19"))
		{
			List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
			queueCopy.RemoveAll((OBDRequest oBDRequest) => oBDRequest.Header == request.Header && !request.Command.StartsWith("19") && !CloseSessionCommands.Any((string text) => text == request.Command));
			App.OBDReader.ReplaceQueue(queueCopy);
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			bool flag = false;
			foreach (DTCItemV2 dtc in dtcs)
			{
				if (dtc.Code != null && dtc.Code.Length >= 2)
				{
					dtc.Code = new string(dtc.Code.TakeLast(2).ToArray());
				}
				if (!DTCCollection.ToArray().Any((DTCItemV2 dTCItemV) => dTCItemV.Code == dtc.Code))
				{
					dtc.LoadDescription();
					dtc.ECU = Name;
					DTCCollection.Add(dtc);
					App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
					flag = true;
				}
			}
			if (flag)
			{
				UpdateCollection();
			}
		});
	}
}
