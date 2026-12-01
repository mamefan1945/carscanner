using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.ECUModels;

internal class OBD2Can11bitECU : BaseCAN11bitECU
{
	public override bool ECUExists
	{
		get
		{
			return true;
		}
		protected set
		{
			base.ECUExists = value;
		}
	}

	public override bool TestELMDevice
	{
		get
		{
			return false;
		}
		set
		{
			base.TestELMDevice = value;
		}
	}

	public OBD2Can11bitECU()
	{
		Protocol = 0;
		Name = "OBD-II";
		ReadDTCCommands = new List<string> { "03", "07", "0A" };
		ClearDTCCommands = new List<string> { "04" };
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
