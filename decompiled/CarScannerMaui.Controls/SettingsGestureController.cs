using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

internal sealed class SettingsGestureController
{
	private enum GestureState
	{
		Detached,
		Idle,
		Pressed,
		ReleasingCanceled,
		CompletingTap,
		CompletingLongPress,
		AwaitingLongPressRelease
	}

	private enum GestureCancelReason
	{
		Unavailable,
		TapMovementExceeded,
		NativeCancel
	}

	private readonly SettingsGestureGrid _owner;

	private GestureState _state;

	private CancellationTokenSource? _longPressCts;

	private Point _downPoint;

	private double _maximumDistance;

	private int _gestureId;

	private bool _longPressEligible;

	private bool _longPressReleaseReceived;

	public SettingsGestureController(SettingsGestureGrid owner)
	{
		_owner = owner;
	}

	public void Attach()
	{
		CancelLongPressTimer();
		_gestureId++;
		_state = GestureState.Idle;
		ResetGestureData();
		_owner.ResetVisualState();
	}

	public void Detach()
	{
		CancelLongPressTimer();
		_gestureId++;
		_state = GestureState.Detached;
		ResetGestureData();
		_owner.ResetVisualState();
	}

	public void Pressed(Point gesturePoint)
	{
		if (_state == GestureState.Idle && _owner.IsGestureAvailable)
		{
			_gestureId++;
			_downPoint = gesturePoint;
			_maximumDistance = 0.0;
			_longPressReleaseReceived = false;
			_longPressEligible = _owner.HasLongPressAction;
			_state = GestureState.Pressed;
			_owner.StartPressAnimation();
			if (_longPressEligible)
			{
				StartLongPressTimer(_gestureId);
			}
		}
	}

	public void Moved(Point gesturePoint)
	{
		if (_state != GestureState.Pressed)
		{
			return;
		}
		double num = UpdateMaximumDistance(gesturePoint);
		if (!_owner.IsGestureAvailable)
		{
			CancelPressedGesture(GestureCancelReason.Unavailable, num);
			return;
		}
		double tapMovementThreshold = GetTapMovementThreshold();
		if (num > tapMovementThreshold)
		{
			CancelPressedGesture(GestureCancelReason.TapMovementExceeded, num);
		}
		else if (_longPressEligible)
		{
			double longPressMovementThreshold = GetLongPressMovementThreshold();
			if (num > longPressMovementThreshold)
			{
				_longPressEligible = false;
				CancelLongPressTimer();
			}
		}
	}

	public void Released(Point gesturePoint)
	{
		switch (_state)
		{
		case GestureState.Pressed:
		{
			CancelLongPressTimer();
			double num = UpdateMaximumDistance(gesturePoint);
			if (!_owner.IsGestureAvailable)
			{
				CancelPressedGesture(GestureCancelReason.Unavailable, num);
				break;
			}
			double tapMovementThreshold = GetTapMovementThreshold();
			if (num > tapMovementThreshold)
			{
				CancelPressedGesture(GestureCancelReason.TapMovementExceeded, num);
				break;
			}
			_longPressEligible = false;
			_state = GestureState.CompletingTap;
			CompleteTapAsync(_gestureId);
			break;
		}
		case GestureState.CompletingLongPress:
			_longPressReleaseReceived = true;
			break;
		case GestureState.AwaitingLongPressRelease:
			_state = GestureState.Idle;
			ResetGestureData();
			break;
		case GestureState.ReleasingCanceled:
		case GestureState.CompletingTap:
			break;
		}
	}

	public void Canceled()
	{
		switch (_state)
		{
		case GestureState.Pressed:
			CancelPressedGesture(GestureCancelReason.NativeCancel, _maximumDistance);
			break;
		case GestureState.CompletingLongPress:
			_longPressReleaseReceived = true;
			break;
		case GestureState.AwaitingLongPressRelease:
			_state = GestureState.Idle;
			ResetGestureData();
			break;
		case GestureState.ReleasingCanceled:
		case GestureState.CompletingTap:
			break;
		}
	}

	private void StartLongPressTimer(int gestureId)
	{
		CancelLongPressTimer();
		_longPressCts = new CancellationTokenSource();
		WaitForLongPressAsync(gestureId, _longPressCts.Token);
	}

	private async Task WaitForLongPressAsync(int gestureId, CancellationToken token)
	{
		TimeSpan timeSpan = _owner.LongPressDuration;
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		try
		{
			await Task.Delay(timeSpan, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		if (!token.IsCancellationRequested)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				TriggerLongPress(gestureId);
			});
		}
	}

	private void TriggerLongPress(int gestureId)
	{
		if (_state != GestureState.Pressed || gestureId != _gestureId)
		{
			return;
		}
		if (!_owner.IsGestureAvailable)
		{
			CancelPressedGesture(GestureCancelReason.Unavailable, _maximumDistance);
			return;
		}
		double longPressMovementThreshold = GetLongPressMovementThreshold();
		if (!_longPressEligible || !_owner.HasLongPressAction || _maximumDistance > longPressMovementThreshold)
		{
			_longPressEligible = false;
			CancelLongPressTimer();
			return;
		}
		CancelLongPressTimer();
		_longPressEligible = false;
		_state = GestureState.CompletingLongPress;
		CompleteLongPressAsync(gestureId);
	}

	private void CancelPressedGesture(GestureCancelReason reason, double distance)
	{
		if (_state == GestureState.Pressed)
		{
			CancelLongPressTimer();
			_longPressEligible = false;
			_state = GestureState.ReleasingCanceled;
			CompleteCanceledAsync(_gestureId);
		}
	}

	private async void CompleteTapAsync(int gestureId)
	{
		_ = 1;
		try
		{
			await _owner.AnimateReleaseAsync();
			if (_state == GestureState.CompletingTap && gestureId == _gestureId)
			{
				await _owner.InvokeTapActionAsync();
			}
		}
		finally
		{
			if (_state == GestureState.CompletingTap && gestureId == _gestureId)
			{
				_state = GestureState.Idle;
				ResetGestureData();
			}
		}
	}

	private async void CompleteLongPressAsync(int gestureId)
	{
		_ = 1;
		try
		{
			await _owner.AnimateReleaseAsync();
			if (_state == GestureState.CompletingLongPress && gestureId == _gestureId)
			{
				await _owner.InvokeLongPressActionAsync();
			}
		}
		finally
		{
			if (_state == GestureState.CompletingLongPress && gestureId == _gestureId)
			{
				_state = (_longPressReleaseReceived ? GestureState.Idle : GestureState.AwaitingLongPressRelease);
				if (_state == GestureState.Idle)
				{
					ResetGestureData();
				}
			}
		}
	}

	private async void CompleteCanceledAsync(int gestureId)
	{
		try
		{
			await _owner.AnimateReleaseAsync();
		}
		finally
		{
			if (_state == GestureState.ReleasingCanceled && gestureId == _gestureId)
			{
				_state = GestureState.Idle;
				ResetGestureData();
			}
		}
	}

	private double UpdateMaximumDistance(Point gesturePoint)
	{
		double num = Distance(_downPoint, gesturePoint);
		if (num > _maximumDistance)
		{
			_maximumDistance = num;
		}
		return _maximumDistance;
	}

	private double GetTapMovementThreshold()
	{
		double tapMovementThreshold = _owner.TapMovementThreshold;
		if (!double.IsFinite(tapMovementThreshold) || tapMovementThreshold < 0.0)
		{
			return 28.0;
		}
		return tapMovementThreshold;
	}

	private double GetLongPressMovementThreshold()
	{
		double longPressMovementThreshold = _owner.LongPressMovementThreshold;
		if (!double.IsFinite(longPressMovementThreshold) || longPressMovementThreshold < 0.0)
		{
			return 12.0;
		}
		return longPressMovementThreshold;
	}

	private void CancelLongPressTimer()
	{
		CancellationTokenSource longPressCts = _longPressCts;
		if (longPressCts == null)
		{
			return;
		}
		_longPressCts = null;
		try
		{
			longPressCts.Cancel();
		}
		catch
		{
		}
		finally
		{
			longPressCts.Dispose();
		}
	}

	private void ResetGestureData()
	{
		_downPoint = default;
		_maximumDistance = 0.0;
		_longPressEligible = false;
		_longPressReleaseReceived = false;
	}

	private static double Distance(Point first, Point second)
	{
		double num = first.X - second.X;
		double num2 = first.Y - second.Y;
		if (!double.IsFinite(num) || !double.IsFinite(num2))
		{
			return double.PositiveInfinity;
		}
		double result = Math.Sqrt(num * num + num2 * num2);
		if (!double.IsFinite(result))
		{
			return double.PositiveInfinity;
		}
		return result;
	}

	[Conditional("DEBUG")]
	private void Log(string message)
	{
	}
}
