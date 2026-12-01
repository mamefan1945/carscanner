using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.ECUModels;

internal class OBD2KWPECU : BaseKWPECU
{
	public OBD2KWPECU()
	{
		RequestHeader = "";
		Protocol = 0;
		Name = "OBD-II";
		ReadDTCCommands = new List<string>
		{
			"03", "03", "07", "07", "0A", "1800FF00", "1802FF00", "1802FFFF", "1800FFFF", "18FF00",
			"17FF00", "13FF00", "1902AF", "1902AC", "19028D", "190223", "190278", "190208", "190FAC", "190F8D",
			"190F23", "19D2FF00"
		};
		ClearDTCCommands = new List<string> { "04", "04", "14", "14FF00", "14FFFFFF", "140000" };
		RemoveOtherRequestsIfUDSReadResponded = false;
		TestELMDevice = false;
		ECUExists = true;
	}

	protected override OBDRequest[] GetTestECUExistsRequest()
	{
		return new OBDRequest[0];
	}

	public override async Task<string> GetECUInformationReportAsync(CancellationToken token)
	{
		return await new OBD2InfoModelReportGenerator().GetReport();
	}
}
