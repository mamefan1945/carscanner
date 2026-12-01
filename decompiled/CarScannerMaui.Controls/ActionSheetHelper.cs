using System;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.PlatformAdapters;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public static class ActionSheetHelper
{
	private static int _popupInProgress;

	public static async Task<string> DisplayActionSheetCustom(this Page page, string title, string cancel, string destruction, params string[] buttons)
	{
		if (page == null)
		{
			return cancel;
		}
		if (Interlocked.CompareExchange(ref _popupInProgress, 1, 0) != 0)
		{
			return cancel;
		}
		try
		{
			if (OperatingSystem.IsAndroid() || (OperatingSystem.IsIOS() && PlatformHelper.IsPlatformVersionNewerOrEqual(14, 0) && PlatformHelper.IOSService.IsiOSApplicationOnMac))
			{
				ActionSheetPopup actionSheetPopup = new ActionSheetPopup(title, cancel, destruction, buttons);
				PopupOptions popupOptions = new PopupOptions
				{
					CanBeDismissedByTappingOutsideOfPopup = false,
					Shape = null,
					PageOverlayColor = Colors.Black.WithAlpha(0.8f)
				};
				IPopupResult<string> popupResult = await page.ShowPopupAsync<string>(actionSheetPopup, popupOptions, CancellationToken.None);
				if (popupResult == null)
				{
					return cancel;
				}
				if (popupResult.WasDismissedByTappingOutsideOfPopup)
				{
					return cancel;
				}
				return popupResult.Result;
			}
			return await page.DisplayActionSheet(title, cancel, destruction, buttons);
		}
		catch (Exception)
		{
			return cancel;
		}
		finally
		{
			Interlocked.Exchange(ref _popupInProgress, 0);
		}
	}

	public static Task<string> DisplayActionSheetCustom(this Page page, params string[] buttons)
	{
		return page.DisplayActionSheetCustom(Translate.GetString("common_SelectAction"), Translate.GetString("common_Cancel"), null, buttons);
	}
}
