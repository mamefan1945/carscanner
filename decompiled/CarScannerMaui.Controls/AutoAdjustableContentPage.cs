using System;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Controls;

public class AutoAdjustableContentPage : ContentPagePlus
{
	private volatile bool _isAppeared;

	private volatile int _safeAreaCheckGeneration;

	public static readonly BindableProperty AutoSafeAreaEnabledProperty = BindableProperty.Create("AutoSafeAreaEnabled", typeof(bool), typeof(AutoAdjustableContentPage), true, BindingMode.OneWay, null, OnAutoSafeAreaPropertyChanged);

	public static readonly BindableProperty AutoSafeAreaSidesProperty = BindableProperty.Create("AutoSafeAreaSides", typeof(AutoSafeAreaSides), typeof(AutoAdjustableContentPage), AutoSafeAreaSides.All, BindingMode.OneWay, null, OnAutoSafeAreaPropertyChanged);

	public static readonly BindableProperty BaseContentPaddingProperty = BindableProperty.Create("BaseContentPadding", typeof(Thickness), typeof(AutoAdjustableContentPage), new Thickness(0.0), BindingMode.OneWay, null, OnAutoSafeAreaPropertyChanged);

	private readonly object _safeAreaSync = new object();

	private CancellationTokenSource? _safeAreaCheckCts;

	private SafeAreaOverlap _lastSafeArea;

	private bool _isLoaded;

	private bool _isApplyingPadding;

	public bool AutoSafeAreaEnabled
	{
		get
		{
			return (bool)GetValue(AutoSafeAreaEnabledProperty);
		}
		set
		{
			SetValue(AutoSafeAreaEnabledProperty, value);
		}
	}

	public AutoSafeAreaSides AutoSafeAreaSides
	{
		get
		{
			return (AutoSafeAreaSides)GetValue(AutoSafeAreaSidesProperty);
		}
		set
		{
			SetValue(AutoSafeAreaSidesProperty, value);
		}
	}

	public Thickness BaseContentPadding
	{
		get
		{
			return (Thickness)GetValue(BaseContentPaddingProperty);
		}
		set
		{
			SetValue(BaseContentPaddingProperty, value);
		}
	}

	public AutoAdjustableContentPage()
	{
		if (OperatingSystem.IsAndroid())
		{
			SafeAreaEdges = SafeAreaEdges.None;
			Loaded += AutoAdjustableContentPage_Loaded;
			Unloaded += AutoAdjustableContentPage_Unloaded;
			SizeChanged += AutoAdjustableContentPage_SizeChanged;
			AutoSafeAreaEnabled = SharedSettings.Current.DroidAutoAdjustableContentPageEnabled;
		}
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		if (OperatingSystem.IsAndroid())
		{
			_isAppeared = true;
			PlatformHelper.DroidService?.StartPageTrace(this, "AutoAdjustableContentPage.OnAppearing");
			ScheduleSafeAreaChecks();
		}
	}

	protected override void OnDisappearing()
	{
		if (OperatingSystem.IsAndroid())
		{
			PlatformHelper.DroidService?.DumpInsetsDiagnostic(this, "AutoAdjustableContentPage.OnDisappearing");
			PlatformHelper.DroidService?.StopPageTrace(this, "AutoAdjustableContentPage.OnDisappearing");
			_isAppeared = false;
			CancelSafeAreaChecks();
		}
		base.OnDisappearing();
	}

	private void AutoAdjustableContentPage_Loaded(object? sender, EventArgs e)
	{
		_isLoaded = true;
		SafeAreaEdges = SafeAreaEdges.None;
		PlatformHelper.DroidService?.StartPageTrace(this, "AutoAdjustableContentPage.Loaded");
		if (_isAppeared)
		{
			ScheduleSafeAreaChecks();
		}
	}

	private void AutoAdjustableContentPage_Unloaded(object? sender, EventArgs e)
	{
		_isLoaded = false;
		CancelSafeAreaChecks();
	}

	private void AutoAdjustableContentPage_SizeChanged(object? sender, EventArgs e)
	{
		PlatformHelper.DroidService?.StartPageTrace(this, "AutoAdjustableContentPage.SizeChanged");
		ScheduleSafeAreaChecks();
	}

	private static void OnAutoSafeAreaPropertyChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((AutoAdjustableContentPage)bindable).ScheduleSafeAreaChecks();
	}

	private void ScheduleSafeAreaChecks()
	{
		if (OperatingSystem.IsAndroid() && _isLoaded && _isAppeared && AutoSafeAreaEnabled)
		{
			CancellationTokenSource safeAreaCheckCts;
			int generation;
			lock (_safeAreaSync)
			{
				_safeAreaCheckCts?.Cancel();
				_safeAreaCheckCts?.Dispose();
				_safeAreaCheckCts = new CancellationTokenSource();
				safeAreaCheckCts = _safeAreaCheckCts;
				generation = ++_safeAreaCheckGeneration;
			}
			RunSafeAreaChecksAsync(safeAreaCheckCts.Token, generation);
		}
	}

	private bool CanApplySafeArea(CancellationToken cancellationToken, int generation)
	{
		if (!cancellationToken.IsCancellationRequested && generation == _safeAreaCheckGeneration && AutoSafeAreaEnabled && _isLoaded)
		{
			return _isAppeared;
		}
		return false;
	}

	private async Task RunSafeAreaChecksAsync(CancellationToken cancellationToken, int generation)
	{
		try
		{
			int previousTime = 0;
			int[] array = new int[5] { 0, 100, 300, 1000, 2000 };
			int[] array2 = array;
			foreach (int num2 in array2)
			{
				int num3 = num2 - previousTime;
				previousTime = num2;
				if (num3 > 0)
				{
					await Task.Delay(num3, cancellationToken);
				}
				if (!CanApplySafeArea(cancellationToken, generation))
				{
					break;
				}
				if (Dispatcher.IsDispatchRequired)
				{
					Dispatcher.Dispatch(() =>
					{
						if (CanApplySafeArea(cancellationToken, generation))
						{
							ApplyCurrentSafeArea();
						}
					});
				}
				else
				{
					ApplyCurrentSafeArea();
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
	}

	private void ApplyCurrentSafeArea()
	{
		if (!_isLoaded || !_isAppeared || !AutoSafeAreaEnabled)
		{
			PlatformHelper.DroidService?.DumpInsetsDiagnostic(this, "ApplyCurrentSafeArea SKIPPED: " + $"Loaded={_isLoaded}; " + $"Appeared={_isAppeared}; " + $"Enabled={AutoSafeAreaEnabled}");
		}
		else
		{
			PlatformHelper.DroidService?.DumpInsetsDiagnostic(this, "ApplyCurrentSafeArea BEFORE TryGetSafeAreaOverlap");
			IPlatformSpecificServiceDroid droidService = PlatformHelper.DroidService;
			if (droidService != null && droidService.TryGetSafeAreaOverlap(this, out var overlap))
			{
				overlap = FilterSafeAreaSides(overlap);
				ApplySafeArea(overlap);
				PlatformHelper.DroidService?.DumpInsetsDiagnostic(this, "ApplyCurrentSafeArea AFTER TryGetSafeAreaOverlap");
			}
		}
	}

	private SafeAreaOverlap FilterSafeAreaSides(SafeAreaOverlap safeArea)
	{
		AutoSafeAreaSides autoSafeAreaSides = AutoSafeAreaSides;
		return new SafeAreaOverlap(autoSafeAreaSides.HasFlag(AutoSafeAreaSides.Left) ? safeArea.Left : 0.0, autoSafeAreaSides.HasFlag(AutoSafeAreaSides.Top) ? safeArea.Top : 0.0, autoSafeAreaSides.HasFlag(AutoSafeAreaSides.Right) ? safeArea.Right : 0.0, autoSafeAreaSides.HasFlag(AutoSafeAreaSides.Bottom) ? safeArea.Bottom : 0.0);
	}

	private void ApplySafeArea(SafeAreaOverlap safeArea)
	{
		if (SafeAreaEquals(_lastSafeArea, safeArea) && IsCurrentPaddingCorrect(safeArea))
		{
			return;
		}
		_lastSafeArea = safeArea;
		Thickness thickness = new Thickness(BaseContentPadding.Left + safeArea.Left, BaseContentPadding.Top + safeArea.Top, BaseContentPadding.Right + safeArea.Right, BaseContentPadding.Bottom + safeArea.Bottom);
		if (ThicknessEquals(Padding, thickness))
		{
			return;
		}
		try
		{
			_isApplyingPadding = true;
			Padding = thickness;
		}
		finally
		{
			_isApplyingPadding = false;
		}
	}

	private static string FormatThickness(Thickness value)
	{
		return $"({value.Left:0.###},{value.Top:0.###},{value.Right:0.###},{value.Bottom:0.###})";
	}

	private bool IsCurrentPaddingCorrect(SafeAreaOverlap safeArea)
	{
		Thickness second = new Thickness(BaseContentPadding.Left + safeArea.Left, BaseContentPadding.Top + safeArea.Top, BaseContentPadding.Right + safeArea.Right, BaseContentPadding.Bottom + safeArea.Bottom);
		return ThicknessEquals(Padding, second);
	}

	private void CancelSafeAreaChecks()
	{
		lock (_safeAreaSync)
		{
			_safeAreaCheckGeneration++;
			_safeAreaCheckCts?.Cancel();
			_safeAreaCheckCts?.Dispose();
			_safeAreaCheckCts = null;
		}
	}

	private static bool SafeAreaEquals(SafeAreaOverlap first, SafeAreaOverlap second, double tolerance = 0.01)
	{
		if (Math.Abs(first.Left - second.Left) < tolerance && Math.Abs(first.Top - second.Top) < tolerance && Math.Abs(first.Right - second.Right) < tolerance)
		{
			return Math.Abs(first.Bottom - second.Bottom) < tolerance;
		}
		return false;
	}

	private static bool ThicknessEquals(Thickness first, Thickness second, double tolerance = 0.01)
	{
		if (Math.Abs(first.Left - second.Left) < tolerance && Math.Abs(first.Top - second.Top) < tolerance && Math.Abs(first.Right - second.Right) < tolerance)
		{
			return Math.Abs(first.Bottom - second.Bottom) < tolerance;
		}
		return false;
	}
}
