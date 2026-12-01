using System;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Controls;

public class ContentPagePlus : ContentPage
{
	private Shell? _navigationEventsShell;

	public bool UnsubscribeFromNavigationEventsOnBackButtonPressed { get; set; } = true;

	protected override bool OnBackButtonPressed()
	{
		if (UnsubscribeFromNavigationEventsOnBackButtonPressed)
		{
			UnsubscribeFromShellNavigationEvents();
		}
		return base.OnBackButtonPressed();
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (OperatingSystem.IsIOS())
		{
			Shell current = Shell.Current;
			if (_navigationEventsShell != current)
			{
				UnsubscribeFromShellNavigationEvents();
			}
			if (current != null)
			{
				current.Navigated -= Current_Navigated;
				current.Navigated += Current_Navigated;
				current.Navigating -= Current_Navigating;
				current.Navigating += Current_Navigating;
				_navigationEventsShell = current;
			}
		}
		base.OnNavigatedTo(args);
	}

	private void Current_Navigating(object? sender, ShellNavigatingEventArgs e)
	{
	}

	private void Current_Navigated(object? sender, ShellNavigatedEventArgs e)
	{
		if (OperatingSystem.IsIOS())
		{
			ShellNavigationSource source = e.Source;
			if ((uint)(source - 2) <= 1u)
			{
				OnBackButtonPressed();
			}
		}
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		UnsubscribeFromShellNavigationEvents();
		base.OnNavigatedFrom(args);
	}

	protected void UnsubscribeFromShellNavigationEvents()
	{
		Shell navigationEventsShell = _navigationEventsShell;
		_navigationEventsShell = null;
		if (navigationEventsShell != null)
		{
			navigationEventsShell.Navigated -= Current_Navigated;
			navigationEventsShell.Navigating -= Current_Navigating;
		}
	}
}
