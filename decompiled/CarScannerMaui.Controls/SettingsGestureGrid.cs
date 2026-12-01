using System;
using System.Threading.Tasks;
using CarScannerMaui.Settings;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsGestureGrid : Grid, ISettingsGestureSink
{
	public const double DefaultTapMovementThreshold = 28.0;

	public const double DefaultLongPressMovementThreshold = 12.0;

	private readonly SettingsGestureController _gestureController;

	private Func<Task>? _tapAction;

	private Func<bool>? _hasLongPressAction;

	private Func<Task>? _longPressAction;

	public static readonly BindableProperty IsAnimationEnabledProperty = BindableProperty.Create("IsAnimationEnabled", typeof(bool), typeof(SettingsGestureGrid), true);

	public bool IsAnimationEnabled
	{
		get
		{
			return (bool)GetValue(IsAnimationEnabledProperty);
		}
		set
		{
			SetValue(IsAnimationEnabledProperty, value);
		}
	}

	public bool IgnoreInteractiveChildren { get; set; }

	public double PressedScale { get; set; } = 0.97;

	public uint PressAnimationDuration { get; set; } = 70u;

	public uint ReleaseAnimationDuration { get; set; } = 70u;

	public double TapMovementThreshold { get; set; } = 28.0;

	public double LongPressMovementThreshold { get; set; } = 12.0;

	public TimeSpan LongPressDuration { get; set; } = TimeSpan.FromMilliseconds(1000L);

	public double GestureMovementThreshold
	{
		get
		{
			return TapMovementThreshold;
		}
		set
		{
			TapMovementThreshold = value;
		}
	}

	internal bool IsGestureAvailable
	{
		get
		{
			if (IsEnabled && !InputTransparent)
			{
				return _tapAction != null;
			}
			return false;
		}
	}

	internal bool HasLongPressAction
	{
		get
		{
			if (_longPressAction != null)
			{
				return _hasLongPressAction?.Invoke() ?? false;
			}
			return false;
		}
	}

	private bool HasConnectedPlatformView => Handler?.PlatformView != null;

	private bool ShouldAnimate
	{
		get
		{
			if (IsAnimationEnabled)
			{
				return SharedSettings.Current.UIAnimations;
			}
			return false;
		}
	}

	bool ISettingsGestureSink.IgnoreInteractiveChildren => IgnoreInteractiveChildren;

	public SettingsGestureGrid()
	{
		_gestureController = new SettingsGestureController(this);
	}

	internal void ConfigureGesture(Func<Task> tapAction, Func<bool>? hasLongPressAction = null, Func<Task>? longPressAction = null)
	{
		_tapAction = tapAction;
		_hasLongPressAction = hasLongPressAction;
		_longPressAction = longPressAction;
	}

	internal Task InvokeTapActionAsync()
	{
		return _tapAction?.Invoke() ?? Task.CompletedTask;
	}

	internal Task InvokeLongPressActionAsync()
	{
		return _longPressAction?.Invoke() ?? Task.CompletedTask;
	}

	internal void StartPressAnimation()
	{
		AnimatePressAsync();
	}

	internal async Task AnimateReleaseAsync()
	{
		try
		{
			this.CancelAnimations();
			if (ShouldAnimate && HasConnectedPlatformView && Math.Abs(Scale - 1.0) > 0.0001)
			{
				await this.ScaleToAsync(1.0, ReleaseAnimationDuration, Easing.CubicOut);
			}
		}
		catch
		{
		}
		finally
		{
			TryResetScale();
		}
	}

	internal void ResetVisualState()
	{
		try
		{
			this.CancelAnimations();
		}
		catch
		{
		}
		TryResetScale();
	}

	private void TryResetScale()
	{
		if (!HasConnectedPlatformView)
		{
			return;
		}
		try
		{
			Scale = 1.0;
		}
		catch
		{
		}
	}

	private async Task AnimatePressAsync()
	{
		if (!ShouldAnimate)
		{
			return;
		}
		try
		{
			this.CancelAnimations();
			await this.ScaleToAsync(PressedScale, PressAnimationDuration, Easing.CubicOut);
		}
		catch
		{
		}
	}

	void ISettingsGestureSink.OnNativeGestureAttached()
	{
		_gestureController.Attach();
	}

	void ISettingsGestureSink.OnNativeGestureDetached()
	{
		_gestureController.Detach();
	}

	void ISettingsGestureSink.OnNativePointerPressed(Point gesturePoint)
	{
		_gestureController.Pressed(gesturePoint);
	}

	void ISettingsGestureSink.OnNativePointerMoved(Point gesturePoint)
	{
		_gestureController.Moved(gesturePoint);
	}

	void ISettingsGestureSink.OnNativePointerReleased(Point gesturePoint)
	{
		_gestureController.Released(gesturePoint);
	}

	void ISettingsGestureSink.OnNativePointerCanceled()
	{
		_gestureController.Canceled();
	}
}
