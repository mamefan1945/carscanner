using System;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Pages;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.UserControls;

public static class ToastHelper
{
	public static void DisplayToast(string message, ToastDuration toastDuration = ToastDuration.Short)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			try
			{
				Toast.Make(message, toastDuration).Show();
			}
			catch (Exception)
			{
			}
		});
	}

	public static async void DisplayOBDStatusToast(OBDDataReaderStatus status)
	{
		await Task.Delay(1000);
		if (App.OBDReader.CurrentStatus != status)
		{
			return;
		}
		try
		{
			if (Application.Current == null || Application.Current.Resources == null)
			{
				return;
			}
			Page currentPage = App.GetCurrentPage();
			if (currentPage == null || currentPage is SimpleMainPage)
			{
				return;
			}
			string msg = null;
			_ = Colors.White;
			switch (status)
			{
			case OBDDataReaderStatus.ConnectingToELM:
				msg = Translate.GetString("main_ELM_Connection") + " " + Translate.GetString("main_StatusConnecting");
				_ = (Color)Application.Current.Resources["LightWarning"];
				break;
			case OBDDataReaderStatus.ConnectingToECU:
				msg = Translate.GetString("main_ECU_Connection") + " " + Translate.GetString("main_StatusConnecting");
				_ = (Color)Application.Current.Resources["LightWarning"];
				break;
			case OBDDataReaderStatus.ConnectedToELM:
				msg = Translate.GetString("main_ELM_Connection") + " " + Translate.GetString("main_StatusConnected");
				_ = (Color)Application.Current.Resources["LightWarning"];
				break;
			case OBDDataReaderStatus.ConnectedToECU:
				msg = Translate.GetString("main_ECU_Connection") + " " + Translate.GetString("main_StatusConnected");
				_ = (Color)Application.Current.Resources["LightSuccess"];
				break;
			case OBDDataReaderStatus.Disconnected:
			case OBDDataReaderStatus.Disconnecting:
				msg = Translate.GetString("main_ELM_Connection") + " " + Translate.GetString("main_StatusDisconnected");
				_ = (Color)Application.Current.Resources["LightError"];
				break;
			}
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				try
				{
					Toast.Make(msg).Show();
				}
				catch (Exception)
				{
				}
			});
		}
		catch (Exception)
		{
		}
	}
}
