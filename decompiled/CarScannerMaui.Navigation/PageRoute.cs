using System;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Navigation;

public abstract class PageRoute
{
	public string Value { get; }

	public Type PageType { get; }

	public Type? ArgumentType { get; }

	public NavigationArgumentLifetime? ArgumentLifetime { get; }

	public bool RequiresArgument => ArgumentType != null;

	protected PageRoute(string value, Type pageType, Type? argumentType, NavigationArgumentLifetime? argumentLifetime)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(value, "value");
		ArgumentNullException.ThrowIfNull(pageType, "pageType");
		if (!typeof(Page).IsAssignableFrom(pageType))
		{
			throw new ArgumentException("Type '" + pageType.FullName + "' must inherit from Page.", "pageType");
		}
		if (value.StartsWith("/", StringComparison.Ordinal))
		{
			throw new ArgumentException("A detail route must be relative and must not start with '/'.", "value");
		}
		if (value.Contains('?', StringComparison.Ordinal))
		{
			throw new ArgumentException("A route definition must not contain query parameters.", "value");
		}
		if (argumentType == null && argumentLifetime.HasValue)
		{
			throw new ArgumentException("A route without an argument must not specify an argument lifetime.", "argumentLifetime");
		}
		if (argumentType != null && !argumentLifetime.HasValue)
		{
			throw new ArgumentException("A route with an argument must specify an argument lifetime.", "argumentLifetime");
		}
		Value = value;
		PageType = pageType;
		ArgumentType = argumentType;
		ArgumentLifetime = argumentLifetime;
	}

	public override string ToString()
	{
		return Value;
	}
}
public sealed class PageRoute<TPage> : PageRoute where TPage : Page
{
	public PageRoute(string value)
		: base(value, typeof(TPage), null, null)
	{
	}
}
public sealed class PageRoute<TPage, TArgument> : PageRoute where TPage : Page where TArgument : notnull
{
	public PageRoute(string value, NavigationArgumentLifetime argumentLifetime = NavigationArgumentLifetime.BackStack)
		: base(value, typeof(TPage), typeof(TArgument), argumentLifetime)
	{
	}
}
