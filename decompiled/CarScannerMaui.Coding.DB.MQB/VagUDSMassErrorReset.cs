using System;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class VagUDSMassErrorReset : MQBServiceProcedure
{
	public VagUDSMassErrorReset()
	{
		Name = Translate.GetString("codingDB_DtcClearInMostOfUnits_Name");
		Description = Translate.GetString("codingDB_DtcClearInMostOfUnits_Description");
		InnerDescription = Translate.GetString("codingDB_DtcClearInMostOfUnits_InnerDescription");
		Unit = "01";
		MQBAdaptationOption item = new MQBAdaptationOption(Translate.GetString("codingDB_ClearDtcInAllUnits_Name"), "14");
		Group = CodingGroup.ServiceProcedures;
		Options.Add(item);
	}

	protected override async Task<CodingRequestResult> OptionExecute(string optionValue, IProgress<string> progress)
	{
		new OBDRequest("1083", "700", "", "", Repeat: false);
		OBDRequest oBDRequest = new OBDRequest("3E80", "700", "", "", Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest("04", "700", "", "", Repeat: false);
		OBDRequest oBDRequest3 = new OBDRequest("14FFFFFF", "700", "", "", Repeat: false);
		App.OBDReader.ReplaceQueue(new OBDRequest[17]
		{
			oBDRequest2, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest,
			oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest3
		});
		await App.OBDReader.WaitForCommandQueue();
		return CodingRequestResult.Success;
	}
}
