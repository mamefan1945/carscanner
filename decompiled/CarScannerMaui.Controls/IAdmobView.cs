using System;
using Microsoft.Maui;

namespace CarScannerMaui.Controls;

public interface IAdmobView : IView, IElement, ITransform
{
	event EventHandler<string> OnBannerAdFailedToLoad;

	event EventHandler OnBannerAdLoaded;
}
