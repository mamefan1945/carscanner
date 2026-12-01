using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.UnitConverters;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ABRP;

public sealed class AbrpTelemetryBuffer : IDisposable
{
	private readonly object _sync = new object();

	private const int InitialCapacity = 512;

	private const int MaxPoints = 100;

	private const int TrimToPoints = 75;

	private static readonly TimeSpan UploadDelay = TimeSpan.FromSeconds(55L);

	private readonly AbrpTelemetryClient _client = new AbrpTelemetryClient();

	private List<AbrpTelemetryPoint>? _points = ListPool<AbrpTelemetryPoint>.Rent(512);

	private CancellationTokenSource? _uploadDelayCts;

	private bool _uploadInProgress;

	private bool _disposed;

	public int Count
	{
		get
		{
			lock (_sync)
			{
				if (_disposed || _points == null)
				{
					return 0;
				}
				return _points.Count;
			}
		}
	}

	public void Add(AbrpTelemetryPoint point)
	{
		bool flag = false;
		lock (_sync)
		{
			ThrowIfDisposed();
			List<AbrpTelemetryPoint> points = _points;
			points.Add(point);
			if (points.Count >= 100)
			{
				if (!_uploadInProgress)
				{
					flag = true;
				}
				else if (points.Count > 100)
				{
					int count = points.Count - 75;
					points.RemoveRange(0, count);
				}
			}
			else
			{
				StartUploadTimerIfNeededLocked();
			}
		}
		if (flag)
		{
			UploadNowSafeAsync(CancellationToken.None);
		}
	}

	private async Task UploadNowSafeAsync(CancellationToken cancellationToken)
	{
		try
		{
			await UploadNowAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
		}
	}

	private void StartUploadTimerIfNeededLocked()
	{
		if (!_disposed && _uploadDelayCts == null && !_uploadInProgress)
		{
			_uploadDelayCts = new CancellationTokenSource();
			DelayAndUploadAsync(_uploadDelayCts.Token);
		}
	}

	private async Task DelayAndUploadAsync(CancellationToken cancellationToken)
	{
		_ = 1;
		try
		{
			await Task.Delay(UploadDelay, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await UploadNowAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
	}

	public async Task UploadNowAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		List<AbrpTelemetryPoint> snapshot = null;
		lock (_sync)
		{
			if (_disposed || _uploadInProgress)
			{
				return;
			}
			_uploadInProgress = true;
			_uploadDelayCts?.Dispose();
			_uploadDelayCts = null;
			List<AbrpTelemetryPoint> points = _points;
			if (points.Count == 0)
			{
				_uploadInProgress = false;
				return;
			}
			snapshot = points;
			_points = ListPool<AbrpTelemetryPoint>.Rent(512);
		}
		try
		{
			if (SharedSettings.Current.AbrpEnabled)
			{
				string abrpVehicleToken = SharedSettings.Current.AbrpVehicleToken;
				if (!string.IsNullOrWhiteSpace(abrpVehicleToken))
				{
					await _client.SendBatchAsync(abrpVehicleToken, snapshot, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		finally
		{
			if (snapshot != null)
			{
				ListPool<AbrpTelemetryPoint>.Return(snapshot);
			}
			bool flag = false;
			lock (_sync)
			{
				_uploadInProgress = false;
				if (!_disposed && _points != null && _points.Count > 0)
				{
					if (_points.Count >= 100)
					{
						flag = true;
					}
					else
					{
						StartUploadTimerIfNeededLocked();
					}
				}
			}
			if (flag)
			{
				UploadNowSafeAsync(CancellationToken.None);
			}
		}
	}

	public async Task StopAsync(bool flush = true)
	{
		CancellationTokenSource uploadDelayCts;
		lock (_sync)
		{
			if (_disposed)
			{
				return;
			}
			uploadDelayCts = _uploadDelayCts;
			_uploadDelayCts = null;
		}
		if (uploadDelayCts != null)
		{
			uploadDelayCts.Cancel();
			uploadDelayCts.Dispose();
		}
		if (flush)
		{
			await UploadNowAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
		Dispose();
	}

	public void Dispose()
	{
		List<AbrpTelemetryPoint> list = null;
		CancellationTokenSource cancellationTokenSource = null;
		lock (_sync)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			cancellationTokenSource = _uploadDelayCts;
			_uploadDelayCts = null;
			list = _points;
			_points = null;
		}
		cancellationTokenSource?.Cancel();
		cancellationTokenSource?.Dispose();
		if (list != null)
		{
			ListPool<AbrpTelemetryPoint>.Return(list);
		}
	}

	private void ThrowIfDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("AbrpTelemetryBuffer");
		}
	}

	public static UnitsHelper.Units GetTargetUnitsForAbrpRole(ABRPRoles role)
	{
		return role switch
		{
			ABRPRoles.speed => UnitsHelper.Units.m_s, 
			ABRPRoles.batteryTemperature => UnitsHelper.Units.celicium, 
			ABRPRoles.cabinSetPoint => UnitsHelper.Units.celicium, 
			ABRPRoles.cabinTemperature => UnitsHelper.Units.celicium, 
			ABRPRoles.externalTemperature => UnitsHelper.Units.celicium, 
			ABRPRoles.hvacPower => UnitsHelper.Units.W, 
			ABRPRoles.chargingEnergyAdded => UnitsHelper.Units.Wh, 
			ABRPRoles.power => UnitsHelper.Units.W, 
			ABRPRoles.voltage => UnitsHelper.Units.volts, 
			ABRPRoles.current => UnitsHelper.Units.A, 
			ABRPRoles.batteryCapacity => UnitsHelper.Units.Wh, 
			ABRPRoles.elevation => UnitsHelper.Units.meters, 
			ABRPRoles.estimatedBatteryRange => UnitsHelper.Units.meters, 
			ABRPRoles.odometer => UnitsHelper.Units.meters, 
			ABRPRoles.soc => UnitsHelper.Units.percent, 
			ABRPRoles.soe => UnitsHelper.Units.Wh, 
			ABRPRoles.soh => UnitsHelper.Units.percent, 
			ABRPRoles.chargingState => UnitsHelper.Units.None, 
			ABRPRoles.chargingState_AC => UnitsHelper.Units.None, 
			ABRPRoles.chargingState_DC => UnitsHelper.Units.None, 
			ABRPRoles.chargingState_Plugged_IN => UnitsHelper.Units.None, 
			ABRPRoles.heading => UnitsHelper.Units.grads, 
			_ => UnitsHelper.Units.None, 
		};
	}

	public void AddValueWithUnitsConversion(double val, UnitsHelper.Units input_units, ABRPRoles role)
	{
		if (double.IsFinite(val) && !App.OBDSimulator.IsActive)
		{
			switch (role)
			{
			case ABRPRoles.chargingState_AC:
			{
				int num3 = (int)val;
				AbrpTelemetryPoint point3 = AbrpTelemetryPoint.FromInt(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), ABRPRoles.chargingState, (num3 <= 0) ? 3 : 0);
				Add(point3);
				break;
			}
			case ABRPRoles.chargingState_DC:
			{
				int num2 = (int)val;
				AbrpTelemetryPoint point2 = AbrpTelemetryPoint.FromInt(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), ABRPRoles.chargingState, (num2 > 0) ? 1 : 3);
				Add(point2);
				break;
			}
			case ABRPRoles.chargingState_Plugged_IN:
			{
				int num4 = (int)val;
				AbrpTelemetryPoint point4 = AbrpTelemetryPoint.FromInt(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), ABRPRoles.chargingState, (num4 > 0) ? 4 : 3);
				Add(point4);
				break;
			}
			case ABRPRoles.chargingState:
			{
				int num = (int)val;
				AbrpTelemetryPoint point = AbrpTelemetryPoint.FromInt(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), ABRPRoles.chargingState, (num > 0) ? 2 : 3);
				Add(point);
				break;
			}
			default:
			{
				UnitsHelper.Units targetUnitsForAbrpRole = GetTargetUnitsForAbrpRole(role);
				AddValueWithUnitsConversion(val, input_units, targetUnitsForAbrpRole, role);
				break;
			}
			}
		}
	}

	public void AddLocationData(double? lat, double? lon, double? height, double? course)
	{
		if (SharedSettings.Current.AbrpEnabled && !string.IsNullOrEmpty(SharedSettings.Current.AbrpVehicleToken))
		{
			if (lat.HasValue && lon.HasValue && double.IsFinite(lat.Value) && double.IsFinite(lon.Value))
			{
				Add(AbrpTelemetryPoint.FromLocation(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), lat.Value, lon.Value));
			}
			if (height.HasValue)
			{
				Add(AbrpTelemetryPoint.FromDouble(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), ABRPRoles.elevation, height.Value));
			}
			if (course.HasValue)
			{
				Add(AbrpTelemetryPoint.FromDouble(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), ABRPRoles.heading, course.Value));
			}
		}
	}

	private void AddValueWithUnitsConversion(double val, UnitsHelper.Units input_units, UnitsHelper.Units target_units, ABRPRoles role)
	{
		if (role == ABRPRoles.None || !double.IsFinite(val) || !SharedSettings.Current.AbrpEnabled || string.IsNullOrEmpty(SharedSettings.Current.AbrpVehicleToken))
		{
			return;
		}
		if (input_units == UnitsHelper.Units.percent)
		{
			val /= 100.0;
		}
		else if (input_units != target_units)
		{
			IUnitConverter converterForUnit = UnitsHelper.GetConverterForUnit(input_units);
			if (converterForUnit == null)
			{
				return;
			}
			val = converterForUnit.Convert(val, input_units, target_units);
		}
		Add(AbrpTelemetryPoint.FromDouble(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), role, val));
	}
}
