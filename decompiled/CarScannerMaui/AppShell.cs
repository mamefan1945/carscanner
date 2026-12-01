using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Navigation;
using CarScannerMaui.Pages;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui;

[XamlFilePath("AppShell.xaml")]
public class AppShell : Shell
{
	private const int MaxRootRecoveries = 5;

	private const int FirstCheckDelayMs = 450;

	private const int SecondCheckDelayMs = 400;

	private const int RecoveryVerifyDelayMs = 600;

	private static int _rootRecoveries;

	private int _rootCheckInProgress;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ShellContent RootShellContent;

	public Page CurrentRootPage => (Page)RootShellContent.Content;

	public AppShell(Page initialRootPage)
	{
		ArgumentNullException.ThrowIfNull(initialRootPage, "initialRootPage");
		InitializeComponent();
		AppRouteRegistry.RegisterRoutes();
		RootShellContent.Content = initialRootPage;
		Navigated += AppShell_Navigated;
	}

	private void AppShell_Navigated(object? sender, ShellNavigatedEventArgs e)
	{
		NavigationBarThemeManager.Apply();
		if (OperatingSystem.IsIOS() && (e.Source == ShellNavigationSource.Pop || e.Source == ShellNavigationSource.PopToRoot))
		{
			CheckAndRecoverRootAsync();
		}
	}

	private static void LogRecovery(string message)
	{
		try
		{
			LifecycleLogger.Log(message, "LogRecovery", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\AppShell.xaml.cs", 52, writeToLog: true);
		}
		catch (Exception)
		{
		}
	}

	private static bool TryRegisterRecovery(out int attempt)
	{
		int num;
		int num2;
		do
		{
			num = Volatile.Read(in _rootRecoveries);
			if (num >= 5)
			{
				attempt = num;
				return false;
			}
			num2 = num + 1;
		}
		while (Interlocked.CompareExchange(ref _rootRecoveries, num2, num) != num);
		attempt = num2;
		return true;
	}

	private async Task CheckAndRecoverRootAsync()
	{
		if (Interlocked.CompareExchange(ref _rootCheckInProgress, 1, 0) != 0)
		{
			return;
		}
		try
		{
			await Task.Delay(450);
			if (!IsRootDisconnected())
			{
				return;
			}
			LogRecovery("[NAV RECOVERY] Root Handler missing; verifying again.");
			await Task.Delay(400);
			if (!IsRootDisconnected())
			{
				return;
			}
			Window window = Window;
			if (window == null || window.Page != this || !IsRootDisconnected())
			{
				return;
			}
			if (!TryRegisterRecovery(out var attempt))
			{
				LogRecovery($"[NAV RECOVERY] {5} consecutive " + "unconfirmed attempts reached; automatic recovery stopped.");
				return;
			}
			LogRecovery($"[NAV RECOVERY] Rebuilding root. Attempt={attempt}/{5}; Route={CurrentState?.Location}");
			SimpleMainPage simpleMainPage = RootShellContent.Content as SimpleMainPage;
			AppShell replacement = (AppShell)(window.Page = new AppShell(new SimpleMainPage()));
			LogRecovery("[NAV RECOVERY] Window Shell replaced.");
			try
			{
				simpleMainPage?.FreeResources();
				LogRecovery("[NAV RECOVERY] Old root FreeResources completed.");
			}
			catch (Exception value)
			{
				LogRecovery($"[NAV RECOVERY] Old root cleanup error: {value}");
			}
			VerifyRecoveryAsync(replacement, window);
		}
		catch (Exception value2)
		{
			LogRecovery($"[NAV RECOVERY ERROR] {value2}");
		}
		finally
		{
			Interlocked.Exchange(ref _rootCheckInProgress, 0);
		}
	}

	private static async Task VerifyRecoveryAsync(AppShell replacement, Window window)
	{
		_ = 1;
		try
		{
			await Task.Delay(600);
			if (!IsRecoveryHealthy(replacement, window))
			{
				LogRecovery("[NAV RECOVERY] New root not confirmed (first check).");
				return;
			}
			await Task.Delay(600);
			if (!IsRecoveryHealthy(replacement, window))
			{
				LogRecovery("[NAV RECOVERY] New root not confirmed (second check).");
				return;
			}
			Interlocked.Exchange(ref _rootRecoveries, 0);
			LogRecovery("[NAV RECOVERY] New root healthy; counter reset to 0.");
		}
		catch (Exception value)
		{
			LogRecovery($"[NAV RECOVERY] New root verification error: {value}");
		}
	}

	private static bool IsRecoveryHealthy(AppShell replacement, Window window)
	{
		if (window.Page != replacement)
		{
			return false;
		}
		if (!(replacement.CurrentPage is SimpleMainPage simpleMainPage))
		{
			return false;
		}
		if (replacement.RootShellContent.Content != simpleMainPage)
		{
			return false;
		}
		if (simpleMainPage.Handler != null && simpleMainPage.Content?.Handler != null && simpleMainPage.Width > 1.0)
		{
			return simpleMainPage.Height > 1.0;
		}
		return false;
	}

	private bool IsRootDisconnected()
	{
		Window window = Window;
		if (window == null || window.Page != this)
		{
			return false;
		}
		if (Navigation.ModalStack.Count != 0)
		{
			return false;
		}
		if (!(CurrentPage is SimpleMainPage simpleMainPage))
		{
			return false;
		}
		if (RootShellContent.Content != simpleMainPage)
		{
			return false;
		}
		if (!double.IsFinite(simpleMainPage.Width) || !double.IsFinite(simpleMainPage.Height) || simpleMainPage.Width <= 1.0 || simpleMainPage.Height <= 1.0)
		{
			return false;
		}
		if (simpleMainPage.Handler == null)
		{
			return simpleMainPage.Content?.Handler == null;
		}
		return false;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("RootShellContent")]
	private void InitializeComponent()
	{
		ShellContent shellContent = new ShellContent();
		AppShell appShell;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(appShell = this) ?? new NameScope());
		NameScope.SetNameScope(appShell, nameScope);
		shellContent.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("RootShellContent", (object)shellContent);
		if (shellContent.StyleId == null)
		{
			shellContent.StyleId = "RootShellContent";
		}
		RootShellContent = shellContent;
		appShell.SetValue(Page.TitleProperty, "Car Scanner");
		appShell.SetValue(Shell.BackgroundColorProperty, new Color(0f, 114f / 255f, 188f / 255f, 1f));
		shellContent.Route = "Root";
		shellContent.SetValue(Shell.FlyoutItemIsVisibleProperty, false);
		shellContent.SetValue(Shell.TabBarIsVisibleProperty, false);
		((ICollection<ShellItem>)appShell.GetValue(Shell.ItemsProperty)).Add((ShellItem)shellContent);
	}
}
