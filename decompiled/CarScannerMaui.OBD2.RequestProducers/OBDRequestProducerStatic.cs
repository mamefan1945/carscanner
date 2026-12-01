using System;
using System.Collections.Generic;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.RequestProducers;

public static class OBDRequestProducerStatic
{
	private static IRequestProducer[] producers = new IRequestProducer[6]
	{
		new MainAppRequestProducer(),
		new CarPlayRequestProducer(),
		new FuelConsumptionRequestProducer(),
		new CarWebsGuruRequestProducer(),
		new PIDSelectorRequestProducer(),
		new AbrpRequestProducer()
	};

	public static WorkingModes CurrentWorkingMode = WorkingModes.Normal;

	public static void UpdateOBDReaderRequests()
	{
		LifecycleLogger.LogFire("UpdateOBDReaderRequests", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\OBD2\\RequestProducers\\OBDRequestProducerStatic.cs", 25);
		if (App.OBDReader.CurrentMode == OBDDataReader.OBDModes.Terminal)
		{
			return;
		}
		List<OBDRequest> list = new List<OBDRequest>();
		for (int i = 0; i < producers.Length; i++)
		{
			try
			{
				int count = list.Count;
				producers[i].AddRequests(list);
				if (SharedSettings.Current.ShowExperimental)
				{
					if (producers[i] is MainAppRequestProducer)
					{
						LifecycleLogger.Log($"MainAppRequestProducer: added {list.Count - count} requests", "UpdateOBDReaderRequests", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\OBD2\\RequestProducers\\OBDRequestProducerStatic.cs", 43);
					}
					else if (producers[i] is CarPlayRequestProducer)
					{
						LifecycleLogger.Log($"CarPlayRequestProducer: added {list.Count - count} requests", "UpdateOBDReaderRequests", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\OBD2\\RequestProducers\\OBDRequestProducerStatic.cs", 49);
					}
				}
			}
			catch (Exception ex)
			{
				App.OBDReader.DebugWrite($"\r\n[requestProducer[{i}]error->{ex.ToString()}]\r\n");
			}
		}
		IEnumerable<OBDRequest> new_queue = OBDRequestQueueOptimizer.Optimize(list);
		App.OBDReader.ReplaceQueue(new_queue);
	}
}
