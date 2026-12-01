using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.Settings.SettingsPages;

internal static class PIDSelector
{
	public static async Task<IPID> SelectPIDAsync(IPID preSelectedPid = null, Func<PID, bool> additionalFilter = null)
	{
		IPID result = null;
		try
		{
			await SafeNavigationService.RunAsync(async () =>
			{
				result = await SelectSinglePidCoreAsync(preSelectedPid, additionalFilter);
			});
			return result;
		}
		finally
		{
			PIDSelectorRequestProducer.Delegate = null;
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
		}
	}

	public static async Task<List<IPID>> SelectMultiplePIDsAsync(IEnumerable<IPID> preSelectedPid = null, Func<PID, bool> additionalFilter = null, int maxItems = 25)
	{
		List<IPID> result = null;
		try
		{
			await SafeNavigationService.RunAsync(async () =>
			{
				result = await SelectMultiplePidsCoreAsync(preSelectedPid, additionalFilter, maxItems);
			});
			return result;
		}
		finally
		{
			PIDSelectorRequestProducer.Delegate = null;
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
		}
	}

	private static async Task<IPID> SelectSinglePidCoreAsync(IPID preSelectedPid, Func<PID, bool> additionalFilter)
	{
		IEnumerable<PID> pidsForCurrentConnection = GetPidsForCurrentConnection();
		NavigationResultSource<IPID> resultSource = new NavigationResultSource<IPID>();
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected || !SharedSettings.Current.PIDSelectorWithValuePreview)
		{
			PidSelectorSimpleNavigationArgs argument = new PidSelectorSimpleNavigationArgs(pidsForCurrentConnection, additionalFilter, preSelectedPid, resultSource);
			await AppNavigation.GoToAsync(AppRoutes.Selectors.PidSelectorSimple, argument);
		}
		else
		{
			PidSelectorPageWithLiveDataNavigationArgs argument2 = new PidSelectorPageWithLiveDataNavigationArgs(pidsForCurrentConnection, additionalFilter, preSelectedPid, resultSource);
			await AppNavigation.GoToAsync(AppRoutes.Selectors.PidSelectorPageWithLiveData, argument2);
		}
		return await resultSource.Task;
	}

	private static async Task<List<IPID>> SelectMultiplePidsCoreAsync(IEnumerable<IPID> preSelectedPids, Func<PID, bool> additionalFilter, int maxItems)
	{
		IEnumerable<PID> pidsForCurrentConnection = GetPidsForCurrentConnection();
		NavigationResultSource<List<IPID>> resultSource = new NavigationResultSource<List<IPID>>();
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected || !SharedSettings.Current.PIDSelectorWithValuePreview)
		{
			MultiPidSelectorSimpleNavigationArgs argument = new MultiPidSelectorSimpleNavigationArgs(pidsForCurrentConnection, additionalFilter, preSelectedPids, maxItems, resultSource);
			await AppNavigation.GoToAsync(AppRoutes.Selectors.MultiPidSelectorSimple, argument);
		}
		else
		{
			MultiPidSelectorWithLiveDataNavigationArgs argument2 = new MultiPidSelectorWithLiveDataNavigationArgs(pidsForCurrentConnection, additionalFilter, preSelectedPids, maxItems, resultSource);
			await AppNavigation.GoToAsync(AppRoutes.Selectors.MultiPidSelectorWithLiveData, argument2);
		}
		return await resultSource.Task;
	}

	private static IEnumerable<PID> GetPidsForCurrentConnection()
	{
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
		{
			return null;
		}
		return LiveDataPIDModel.PIDCollection;
	}
}
