using System;
using System.Diagnostics;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common;

internal class LongPressGestureRecognizer : PanGestureRecognizer
{
	private Stopwatch sw = new Stopwatch();

	private int gestureId = -1;

	public long LongPressDuration { get; set; } = 1000L;

	public event EventHandler LongPressed;

	public LongPressGestureRecognizer()
	{
		PanUpdated += LongPressGestureRecognizer_PanUpdated;
	}

	private void LongPressGestureRecognizer_PanUpdated(object sender, PanUpdatedEventArgs e)
	{
		if (e.StatusType == GestureStatus.Started)
		{
			sw.Restart();
			gestureId = e.GestureId;
		}
		else if (e.GestureId == gestureId && sw.IsRunning && e.StatusType == GestureStatus.Running)
		{
			if (sw.ElapsedMilliseconds > LongPressDuration)
			{
				sw.Stop();
				gestureId = -1;
				LongPressed?.Invoke(sender, EventArgs.Empty);
			}
		}
		else
		{
			sw.Stop();
			gestureId = -1;
		}
	}
}
