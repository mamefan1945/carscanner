using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Common;

public class TerminalElement
{
	public bool LineFinished;

	public TerminalElementTypes ElementType { get; set; }

	public string Text { get; set; }

	public Color Color
	{
		get
		{
			if (ElementType == TerminalElementTypes.Command)
			{
				if (Application.Current.RequestedTheme == AppTheme.Dark)
				{
					return (Color)Application.Current.Resources["DarkAccentPrimary"];
				}
				return (Color)Application.Current.Resources["LightAccentPrimary"];
			}
			if (Application.Current.RequestedTheme == AppTheme.Dark)
			{
				return (Color)Application.Current.Resources["DarkTextPrimary"];
			}
			return (Color)Application.Current.Resources["LightTextPrimary"];
		}
	}
}
