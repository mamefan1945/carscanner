using System;
using System.Collections.Generic;

namespace CarScannerMaui.Navigation;

public static class NavigationArgumentReader
{
	public static TArgument GetRequired<TArgument>(IDictionary<string, object> query) where TArgument : notnull
	{
		ArgumentNullException.ThrowIfNull(query, "query");
		if (!query.TryGetValue("__navigation_argument", out object value))
		{
			throw new InvalidOperationException("Navigation argument of type '" + typeof(TArgument).FullName + "' was not supplied.");
		}
		if (value is TArgument)
		{
			return (TArgument)value;
		}
		throw new InvalidOperationException($"Invalid navigation argument. Expected '{typeof(TArgument).FullName}', but received '{value?.GetType().FullName ?? "null"}'.");
	}
}
