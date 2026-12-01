using CommunityToolkit.Maui;
using LocalizationResourceManager.Maui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Hosting;
using MR.Gestures;
using SkiaSharp.Views.Maui.Controls.Hosting;
using Syncfusion.Maui.Toolkit.Hosting;

namespace CarScannerMaui;

public static class MauiProgramExtensions
{
	public static MauiAppBuilder UseSharedMauiApp(this MauiAppBuilder builder)
	{
		builder.ConfigureSyncfusionToolkit().UseMauiApp<App>().UseMauiCommunityToolkit()
			.UseSkiaSharp()
			.ConfigureMRGestures()
			.UseMauiMaps()
			.ConfigureFonts((IFontCollection fonts) =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("lcd2b.ttf", "lcd2b.ttf");
				fonts.AddFont("CursedTimerUlil-Aznm.ttf", "CursedTimerUlil-Aznm");
				fonts.AddFont("MauiMaterialAssets.ttf", "MauiMaterialAssets");
			})
			.UseLocalizationResourceManager((ILocalizationSettings settings) =>
			{
				settings.AddResource(Resources.ResourceManager);
				settings.RestoreLatestCulture(restore: false);
				settings.SupportNameWithDots("+");
				settings.SuppressTextNotFoundException(usePlaceholder: true, "TRANSLATION MANAGER KEY NOT FOUND");
			});
		builder.ConfigureMauiHandlers((IMauiHandlersCollection handlers) =>
		{
			PageHandler.Mapper.AppendToMapping("ForceRtlPage", (IPageHandler handler, IContentView view) =>
			{
				if (view != null && view is Page page)
				{
					FlowDirection flowDirection = App.GetFlowDirection();
					if (page.FlowDirection != flowDirection)
					{
						page.FlowDirection = flowDirection;
					}
				}
			});
		});
		builder.Services.AddTransient<App>();
		return builder;
	}
}
