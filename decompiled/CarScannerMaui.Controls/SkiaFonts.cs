using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using SkiaSharp;

namespace CarScannerMaui.Controls;

internal static class SkiaFonts
{
	public static string LCDFontName = "lcd2b.ttf";

	private static SKTypeface _LCDFont = null;

	public static SKTypeface LCDFont
	{
		get
		{
			if (_LCDFont == null)
			{
				LoadLCDFont().Wait();
			}
			return _LCDFont;
		}
	}

	public static SKTypeface MonospaceFont
	{
		get
		{
			if (OperatingSystem.IsAndroid())
			{
				return SKFontManager.Default.MatchFamily("monospace", SKFontStyle.Normal);
			}
			if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst())
			{
				return SKFontManager.Default.MatchFamily("Menlo", SKFontStyle.Normal);
			}
			return SKTypeface.Default;
		}
	}

	public static SKTypeface Default => SKTypeface.Default;

	public static async Task LoadLCDFont()
	{
		try
		{
			using Stream stream = await FileSystem.OpenAppPackageFileAsync("lcd2b.ttf");
			_LCDFont = SKTypeface.FromStream(stream);
		}
		catch (Exception)
		{
		}
	}
}
