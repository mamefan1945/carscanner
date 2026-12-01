using System;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.Common;

public static class MainThreadHelper
{
	public static void InvokeOnMainThread(Action a)
	{
		if (MainThread.IsMainThread)
		{
			a();
		}
		else
		{
			MainThread.InvokeOnMainThreadAsync(a).GetAwaiter().GetResult();
		}
	}
}
