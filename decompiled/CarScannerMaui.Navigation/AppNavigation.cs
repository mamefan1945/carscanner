using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Navigation;

public static class AppNavigation
{
	public static Task GoToAsync(PageRoute route, bool animate = true)
	{
		ArgumentNullException.ThrowIfNull(route, "route");
		if (route.RequiresArgument)
		{
			throw new InvalidOperationException($"Route '{route.Value}' requires an argument of type '{route.ArgumentType.FullName}'.");
		}
		return GetShell().GoToAsync(new ShellNavigationState(route.Value), animate);
	}

	public static Task GoToAsync<TPage, TArgument>(PageRoute<TPage, TArgument> route, TArgument argument, bool animate = true) where TPage : Page where TArgument : notnull
	{
		ArgumentNullException.ThrowIfNull(route, "route");
		ArgumentNullException.ThrowIfNull(argument, "argument");
		return GoToWithArgumentAsync(route, argument, animate);
	}

	public static Task GoToAsync(PageRoute route, object argument, bool animate = true)
	{
		ArgumentNullException.ThrowIfNull(route, "route");
		ArgumentNullException.ThrowIfNull(argument, "argument");
		if (route.ArgumentType == null)
		{
			throw new InvalidOperationException("Route '" + route.Value + "' does not accept an argument.");
		}
		if (!route.ArgumentType.IsInstanceOfType(argument))
		{
			throw new ArgumentException($"Route '{route.Value}' expects argument type '{route.ArgumentType.FullName}', but received '{argument.GetType().FullName}'.", "argument");
		}
		return GoToWithArgumentAsync(route, argument, animate);
	}

	private static Task GoToWithArgumentAsync(PageRoute route, object argument, bool animate)
	{
		ArgumentNullException.ThrowIfNull(route, "route");
		ArgumentNullException.ThrowIfNull(argument, "argument");
		if (route.ArgumentType == null)
		{
			throw new InvalidOperationException("Route '" + route.Value + "' does not accept an argument.");
		}
		NavigationArgumentLifetime navigationArgumentLifetime = route.ArgumentLifetime ?? throw new InvalidOperationException("Route '" + route.Value + "' accepts an argument, but its argument lifetime is not configured.");
		Shell shell = GetShell();
		ShellNavigationState state = new ShellNavigationState(route.Value);
		switch (navigationArgumentLifetime)
		{
		case NavigationArgumentLifetime.BackStack:
		{
			Dictionary<string, object> parameters = new Dictionary<string, object> { ["__navigation_argument"] = argument };
			return shell.GoToAsync(state, animate, parameters);
		}
		case NavigationArgumentLifetime.SingleUse:
		{
			ShellNavigationQueryParameters shellNavigationQueryParameters = new ShellNavigationQueryParameters { ["__navigation_argument"] = argument };
			return shell.GoToAsync(state, animate, shellNavigationQueryParameters);
		}
		default:
			throw new ArgumentOutOfRangeException("lifetime", navigationArgumentLifetime, "Unknown navigation argument lifetime.");
		}
	}

	public static Task GoToRootAsync(bool animate = false)
	{
		Shell shell = GetShell();
		if (shell.Navigation.NavigationStack.Count <= 1)
		{
			return Task.CompletedTask;
		}
		return shell.Navigation.PopToRootAsync(animate && !OperatingSystem.IsIOS());
	}

	public static Task GoBackAsync(bool animate = true)
	{
		return GetShell().GoToAsync(new ShellNavigationState(".."), animate && !OperatingSystem.IsIOS());
	}

	private static Shell GetShell()
	{
		return Shell.Current ?? throw new InvalidOperationException("Shell.Current is null. Navigation is unavailable before AppShell has been attached to a Window.");
	}

	public static Task SetRootPageAsync<TPage>() where TPage : Page, new()
	{
		return SetRootPageAsync(new TPage());
	}

	public static Task SetRootPageAsync(Page rootPage)
	{
		ArgumentNullException.ThrowIfNull(rootPage, "rootPage");
		if (MainThread.IsMainThread)
		{
			SetWindowRootPage(rootPage);
			return Task.CompletedTask;
		}
		return MainThread.InvokeOnMainThreadAsync(() =>
		{
			SetWindowRootPage(rootPage);
		});
	}

	private static void SetWindowRootPage(Page rootPage)
	{
		GetCurrentWindow().Page = new AppShell(rootPage);
	}

	private static Window GetCurrentWindow()
	{
		Window window = Shell.Current?.Window;
		if (window != null)
		{
			return window;
		}
		Application application = Application.Current ?? throw new InvalidOperationException("Application.Current is null.");
		if (application.Windows.Count == 1)
		{
			return application.Windows[0];
		}
		return application.Windows.FirstOrDefault((Window window2) => window2.Page is AppShell) ?? throw new InvalidOperationException("The current application window containing AppShell was not found.");
	}
}
