using System;
using System.Runtime.CompilerServices;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Navigation;

public static class ShellFullscreen
{
	private sealed record FullscreenState(bool NavBarIsVisible, bool TabBarIsVisible, bool NavBarAnimationEnabled, SafeAreaEdges PageSafeAreaEdges, SafeAreaEdges? ContentSafeAreaEdges);

	private static readonly ConditionalWeakTable<ContentPage, FullscreenState> States = new ConditionalWeakTable<ContentPage, FullscreenState>();

	public static void Enable(ContentPage page)
	{
		ArgumentNullException.ThrowIfNull(page, "page");
		if (!States.TryGetValue(page, out FullscreenState _))
		{
			FullscreenState value2 = new FullscreenState(Shell.GetNavBarIsVisible(page), Shell.GetTabBarIsVisible(page), Shell.GetNavBarVisibilityAnimationEnabled(page), page.SafeAreaEdges, GetSafeAreaEdges(page.Content));
			States.Add(page, value2);
		}
		Shell.SetNavBarVisibilityAnimationEnabled(page, value: false);
		Shell.SetNavBarIsVisible(page, value: false);
		Shell.SetTabBarIsVisible(page, value: false);
		page.SafeAreaEdges = SafeAreaEdges.None;
		SetSafeAreaEdges(page.Content, SafeAreaEdges.None);
	}

	public static void Disable(ContentPage page)
	{
		ArgumentNullException.ThrowIfNull(page, "page");
		if (States.TryGetValue(page, out FullscreenState value))
		{
			page.SafeAreaEdges = value.PageSafeAreaEdges;
			SafeAreaEdges? contentSafeAreaEdges = value.ContentSafeAreaEdges;
			if (contentSafeAreaEdges.HasValue)
			{
				SafeAreaEdges valueOrDefault = contentSafeAreaEdges.GetValueOrDefault();
				SetSafeAreaEdges(page.Content, valueOrDefault);
			}
			Shell.SetNavBarIsVisible(page, value.NavBarIsVisible);
			Shell.SetTabBarIsVisible(page, value.TabBarIsVisible);
			Shell.SetNavBarVisibilityAnimationEnabled(page, value.NavBarAnimationEnabled);
			States.Remove(page);
		}
	}

	public static void Set(ContentPage page, bool enabled)
	{
		if (enabled)
		{
			Enable(page);
		}
		else
		{
			Disable(page);
		}
	}

	private static SafeAreaEdges? GetSafeAreaEdges(View? view)
	{
		if (!(view is Border border))
		{
			if (!(view is ScrollView scrollView))
			{
				if (!(view is ContentView contentView))
				{
					if (view is Layout layout)
					{
						return layout.SafeAreaEdges;
					}
					return null;
				}
				return contentView.SafeAreaEdges;
			}
			return scrollView.SafeAreaEdges;
		}
		return border.SafeAreaEdges;
	}

	private static void SetSafeAreaEdges(View? view, SafeAreaEdges safeAreaEdges)
	{
		if (!(view is Border border))
		{
			if (!(view is ScrollView scrollView))
			{
				if (!(view is ContentView contentView))
				{
					if (view is Layout layout)
					{
						layout.SafeAreaEdges = safeAreaEdges;
					}
				}
				else
				{
					contentView.SafeAreaEdges = safeAreaEdges;
				}
			}
			else
			{
				scrollView.SafeAreaEdges = safeAreaEdges;
			}
		}
		else
		{
			border.SafeAreaEdges = safeAreaEdges;
		}
	}
}
