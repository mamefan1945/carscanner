using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Navigation;

public static class AppRouteRegistry
{
	private static readonly object SyncRoot = new object();

	private static bool _registered;

	public static void RegisterRoutes()
	{
		lock (SyncRoot)
		{
			if (_registered)
			{
				return;
			}
			ValidateRoutes(AppRoutes.All);
			foreach (PageRoute item in AppRoutes.All)
			{
				Routing.RegisterRoute(item.Value, item.PageType);
			}
			_registered = true;
		}
	}

	private static void ValidateRoutes(IReadOnlyCollection<PageRoute> routes)
	{
		ArgumentNullException.ThrowIfNull(routes, "routes");
		string[] array = (from @group in routes.GroupBy((PageRoute route) => route.Value, StringComparer.Ordinal)
			where @group.Count() > 1
			select @group.Key).OrderBy((string value) => value, StringComparer.Ordinal).ToArray();
		if (array.Length != 0)
		{
			throw new InvalidOperationException("Duplicate Shell routes: " + string.Join(", ", array));
		}
	}
}
