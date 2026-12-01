using System.Threading.Tasks;
using CarScannerMaui.CarPlay;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2;

public static class OBDHelper
{
	public static void RefreshPIDs()
	{
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
		{
			if (App.OBDSimulator.IsActive)
			{
				LiveDataPIDModel.UpdatePIDCollectionDemo(App.OBDReader);
			}
			else
			{
				LiveDataPIDModel.UpdatePIDCollection(App.OBDReader);
			}
		}
	}

	public static async ValueTask Disconnect()
	{
		if (!App.OBDSimulator.IsActive)
		{
			await App.OBDReader.Disconnect("OBDHelper->Disconnect");
		}
		else
		{
			App.OBDSimulator.Stop();
		}
		PlatformHelper.DroidService?.AndroidHelper_StopService();
		CarPlayManager.Instance?.HideNonDismissableAlert();
		PCLDebugStream.CurrentInstance?.Flush();
	}

	public static void ReturnOBDToNormalMode()
	{
		App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Universal;
		OBDRequestProducerStatic.CurrentWorkingMode = WorkingModes.Normal;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
		CarPlayManager.Instance?.HideNonDismissableAlert();
	}
}
