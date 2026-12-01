using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.ECUModels;

internal class OBD2Can29bitECU : BaseCAN29bitECU
{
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

	public OBD2Can29bitECU()
		: base("OBD-II", "", "")
	{
		Protocol = 7;
		ReadDTCCommands = new List<string> { "03", "07", "0A" };
		ClearDTCCommands = new List<string> { "04" };
		RemoveOtherRequestsIfUDSReadResponded = false;
		TestELMDevice = false;
		IdentsASCII.TryAdd("090A", "ECU name");
		IdentsASCII.TryAdd("0902", "VIN");
		IdentsASCII.TryAdd("0904", "Calibration ID");
		IdentsASCII.TryAdd("0906", "Calibration Verification Numbers (CVN)");
		if (SharedSettings.Current.Mode01Prefix == "22F4")
		{
			foreach (string key in IdentsASCII.Keys)
			{
				if (key != null && key.StartsWith("09"))
				{
					IdentsASCII[key] = "22F8" + IdentsASCII[key].Substring(2);
				}
			}
			foreach (string key2 in IdentsHEX.Keys)
			{
				if (key2 != null && key2.StartsWith("09"))
				{
					IdentsASCII[key2] = "22F8" + IdentsASCII[key2].Substring(2);
				}
			}
		}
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
