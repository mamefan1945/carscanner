using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Plugin.BLE.Abstractions;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions.EventArgs;

namespace CarScannerMaui.ViewModels;

public class BTLEDeviceSelectorViewModel : IBTLEDeviceSelectorViewModel, INotifyPropertyChanged, IDisposable
{
	private volatile bool _acceptDiscoveryEvents;

	private volatile bool _eventsAttached;

	private readonly object _discoveryStateLock = new object();

	private readonly SemaphoreSlim _scanTransitionGate = new SemaphoreSlim(1, 1);

	private CancellationTokenSource _activeScanCts;

	private int _discoveryGeneration;

	private ObservableCollection<IDevice> _DeviceList = new ObservableCollection<IDevice>();

	private bool _IsTestingDevice;

	private string _TestingDeviceString = "";

	private object _bufferLock = new object();

	private List<byte> buffer = new List<byte>();

	private BTLEDeviceDescription deviceForTest;

	private IAdapter adapter => PlatformHelper.CommonService.Ble.Adapter;

	private IBluetoothLE ble => PlatformHelper.CommonService.Ble;

	public ObservableCollection<IDevice> DeviceList => _DeviceList;

	public BluetoothState CurrentState => ble.State;

	public bool IsBluetoothOn
	{
		get
		{
			if (ble.State == BluetoothState.On)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsScanning
	{
		get
		{
			if (!IsBluetoothOn)
			{
				return false;
			}
			return adapter.IsScanning;
		}
	}

	public ICommand DiscoverDevices => new Command(async () =>
	{
		await DiscoverDevicesAsync();
	});

	public bool IsTestingDevice
	{
		get
		{
			return _IsTestingDevice;
		}
		set
		{
			if (value != _IsTestingDevice)
			{
				_IsTestingDevice = value;
				OnPropertyChanged("IsTestingDevice");
			}
		}
	}

	public string TestingDeviceString
	{
		get
		{
			return _TestingDeviceString;
		}
		set
		{
			if (value != _TestingDeviceString)
			{
				_TestingDeviceString = value;
				OnPropertyChanged("TestingDeviceString");
			}
		}
	}

	public string ErrorMessage { get; private set; }

	public bool EnableTestDeviceDiagnosticLogging { get; set; }

	public BTLEDeviceDescription DeviceForTest => deviceForTest;

	public event PropertyChangedEventHandler PropertyChanged;

	public BTLEDeviceSelectorViewModel()
	{
		AttachEvents();
		ErrorMessage = "";
	}

	public void AttachEvents()
	{
		if (!_eventsAttached)
		{
			ble.StateChanged += OnStateChanged;
			adapter.DeviceDiscovered += OnDeviceDiscovered;
			adapter.ScanTimeoutElapsed += Adapter_ScanTimeoutElapsed;
			_eventsAttached = true;
		}
	}

	public void DetachEvents()
	{
		if (_eventsAttached)
		{
			ble.StateChanged -= OnStateChanged;
			adapter.DeviceDiscovered -= OnDeviceDiscovered;
			adapter.ScanTimeoutElapsed -= Adapter_ScanTimeoutElapsed;
			_eventsAttached = false;
		}
	}

	private bool IsDiscoveryCurrent(int generation)
	{
		if (_acceptDiscoveryEvents)
		{
			return generation == Volatile.Read(in _discoveryGeneration);
		}
		return false;
	}

	public void SuspendDiscovery()
	{
		lock (_discoveryStateLock)
		{
			_acceptDiscoveryEvents = false;
			Interlocked.Increment(ref _discoveryGeneration);
		}
		try
		{
			Volatile.Read(in _activeScanCts)?.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void Adapter_ScanTimeoutElapsed(object sender, EventArgs e)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (_eventsAttached)
			{
				OnPropertyChanged("IsScanning");
			}
		});
	}

	private void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public async Task StopDiscovering()
	{
		SuspendDiscovery();
		await _scanTransitionGate.WaitAsync();
		try
		{
			LogTestDeviceDiagnostic($"StopDiscovering: begin; IsScanning={adapter.IsScanning}");
			if (adapter.IsScanning)
			{
				await adapter.StopScanningForDevicesAsync();
			}
		}
		catch (Exception ex)
		{
			LogTestDeviceDiagnostic($"StopDiscovering: exception {ex.GetType().FullName}: {ex.Message}\n{ex.StackTrace}");
		}
		finally
		{
			_scanTransitionGate.Release();
			MainThread.BeginInvokeOnMainThread(() =>
			{
				if (_eventsAttached)
				{
					OnPropertyChanged("IsScanning");
				}
			});
			LogTestDeviceDiagnostic("StopDiscovering: end");
		}
	}

	private void OnStateChanged(object sender, BluetoothStateChangedArgs e)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (_eventsAttached)
			{
				if (_acceptDiscoveryEvents && e.OldState != BluetoothState.On && e.OldState != BluetoothState.Unknown && e.NewState == BluetoothState.On && DeviceList.Count == 0)
				{
					DiscoverDevices.Execute(null);
				}
				OnPropertyChanged("CurrentState");
				OnPropertyChanged("IsBluetoothOn");
			}
		});
	}

	public static bool IsDeviceKnownBTLEAdapter(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		string[] array = new string[33]
		{
			"obd", "OBDII", "Micro Mechanic", "IOS-Vlink", "VEEPEAK", "Viecar", "Carista", "OBDBLE", "SCANEX", "OBDII iOS",
			"TECAR", "UniCarScan iOS", "FIXD", "JDY-08", "Autophix 3210", "CACAGOO OBD-II", "BAST", "JDY", "Kiwi", "Ycle Ast",
			"CarScanX", "IOS-MAOZUA", "JUTA OBD II IOS", "L4-Automati", "MicroTech", "PP2145", "SPD SCAN", "SwiSys", "WSIIROON OBDII", "NexzScan",
			"CAR2LS ScanX", "ScanWill X2", "ScanWill"
		};
		foreach (string value in array)
		{
			if (name.IndexOf(value, 0, StringComparison.InvariantCultureIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private void OnDeviceDiscovered(object sender, DeviceEventArgs e)
	{
		if (e.Device == null || !_acceptDiscoveryEvents)
		{
			return;
		}
		int generation = Volatile.Read(in _discoveryGeneration);
		IDevice device = e.Device;
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			try
			{
				if (IsDiscoveryCurrent(generation) && !DeviceList.Any((IDevice device2) => device2.Name == device.Name && device2.Id == device.Id))
				{
					if (IsDeviceKnownBTLEAdapter(device.Name))
					{
						DeviceList.Insert(0, device);
					}
					else if (SharedSettings.Current.BTLEShowDevicesWithoutName || !string.IsNullOrEmpty(device.Name))
					{
						DeviceList.Add(device);
					}
				}
			}
			catch (Exception)
			{
			}
		});
	}

	public async Task DiscoverDevicesAsync()
	{
		if (!_eventsAttached)
		{
			return;
		}
		int generation;
		lock (_discoveryStateLock)
		{
			generation = Interlocked.Increment(ref _discoveryGeneration);
			_acceptDiscoveryEvents = true;
		}
		CancellationTokenSource scanCts = null;
		Task task = null;
		try
		{
			_ = 6;
			try
			{
				await MainThread.InvokeOnMainThreadAsync(() =>
				{
					if (IsDiscoveryCurrent(generation))
					{
						DeviceList.Clear();
					}
				});
				if (!IsDiscoveryCurrent(generation) || (OperatingSystem.IsAndroid() && PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0) && (await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted || !IsDiscoveryCurrent(generation))))
				{
					return;
				}
				await _scanTransitionGate.WaitAsync();
				try
				{
					if (!IsDiscoveryCurrent(generation))
					{
						return;
					}
					if (!adapter.IsScanning)
					{
						goto IL_042d;
					}
					try
					{
						Volatile.Read(in _activeScanCts)?.Cancel();
						await adapter.StopScanningForDevicesAsync();
					}
					catch (Exception value)
					{
						LogTestDeviceDiagnostic($"DiscoverDevices: stop previous scan failed: {value}");
					}
					if (IsDiscoveryCurrent(generation))
					{
						await MainThread.InvokeOnMainThreadAsync(() =>
						{
							OnPropertyChanged("IsScanning");
						});
						await Task.Delay(1000);
						if (IsDiscoveryCurrent(generation))
						{
							goto IL_042d;
						}
					}
					goto end_IL_025a;
					IL_042d:
					scanCts = new CancellationTokenSource(TimeSpan.FromSeconds(30L));
					Volatile.Write(ref _activeScanCts, scanCts);
					task = adapter.StartScanningForDevicesAsync((ScanFilterOptions)null, (Func<IDevice, bool>)null, false, scanCts.Token);
					MainThread.BeginInvokeOnMainThread(() =>
					{
						if (IsDiscoveryCurrent(generation))
						{
							OnPropertyChanged("IsScanning");
						}
					});
					goto IL_0494;
					end_IL_025a:;
				}
				finally
				{
					_scanTransitionGate.Release();
				}
				goto end_IL_00c3;
				IL_0494:
				if (task != null)
				{
					await task;
				}
				goto end_IL_009c;
				end_IL_00c3:;
			}
			catch (OperationCanceledException)
			{
				goto end_IL_009c;
			}
			catch (Exception value2)
			{
				LogTestDeviceDiagnostic($"DiscoverDevices: {value2}");
				goto end_IL_009c;
			}
			end_IL_009c:;
		}
		finally
		{
			if (scanCts != null)
			{
				await _scanTransitionGate.WaitAsync();
				try
				{
					if (_activeScanCts == scanCts)
					{
						Volatile.Write(ref _activeScanCts, null);
					}
					scanCts.Dispose();
				}
				finally
				{
					_scanTransitionGate.Release();
				}
			}
			MainThread.BeginInvokeOnMainThread(() =>
			{
				if (IsDiscoveryCurrent(generation))
				{
					OnPropertyChanged("IsScanning");
				}
			});
		}
	}

	private void LogTestDeviceDiagnostic(string message)
	{
		if (!EnableTestDeviceDiagnosticLogging)
		{
			return;
		}
		try
		{
			LifecycleLogger.Log($"[BTLE_TEST][Thread={Environment.CurrentManagedThreadId}] {message}", "LogTestDeviceDiagnostic", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\ViewModels\\BTLEDeviceSelectorViewModel.cs", 384, writeToLog: true);
		}
		catch
		{
		}
	}

	private static string GetDeviceDiagnosticInfo(IDevice device)
	{
		if (device == null)
		{
			return "<null>";
		}
		try
		{
			return $"Name='{device.Name ?? "<null>"}'; Id={device.Id}; State={device.State}";
		}
		catch (Exception ex)
		{
			return $"<failed to read device info: {ex.GetType().Name}: {ex.Message}>";
		}
	}

	private static string GetServiceDiagnosticInfo(IService service)
	{
		if (service == null)
		{
			return "<null>";
		}
		try
		{
			return $"Id={service.Id}";
		}
		catch (Exception ex)
		{
			return $"<failed to read service info: {ex.GetType().Name}: {ex.Message}>";
		}
	}

	private static string GetCharacteristicDiagnosticInfo(ICharacteristic characteristic)
	{
		if (characteristic == null)
		{
			return "<null>";
		}
		try
		{
			return $"Id={characteristic.Id}; CanRead={characteristic.CanRead}; CanWrite={characteristic.CanWrite}; CanUpdate={characteristic.CanUpdate}";
		}
		catch (Exception ex)
		{
			return $"<failed to read characteristic info: {ex.GetType().Name}: {ex.Message}>";
		}
	}

	private static string GetBytesDiagnosticInfo(byte[] bytes)
	{
		if (bytes == null)
		{
			return "<null>";
		}
		try
		{
			string value = BitConverter.ToString(bytes);
			string value2 = Encoding.ASCII.GetString(bytes).Replace("\r", "\\r").Replace("\n", "\\n");
			return $"Length={bytes.Length}; Hex={value}; ASCII='{value2}'";
		}
		catch (Exception ex)
		{
			return $"Length={bytes.Length}; <failed to format bytes: {ex.GetType().Name}: {ex.Message}>";
		}
	}

	public async Task<bool> TestDevice(IDevice device)
	{
		Stopwatch testStopwatch = Stopwatch.StartNew();
		LogTestDeviceDiagnostic("TestDevice: START; Device=" + GetDeviceDiagnosticInfo(device));
		await StopDiscovering();
		LogTestDeviceDiagnostic($"TestDevice: after StopDiscovering; elapsed={testStopwatch.ElapsedMilliseconds} ms; Device={GetDeviceDiagnosticInfo(device)}");
		IsTestingDevice = true;
		deviceForTest = new BTLEDeviceDescription();
		TestingDeviceString = Translate.GetString("settings_DeviceSelector_BTLE_CheckingDevice");
		LogTestDeviceDiagnostic("TestDevice: IsTestingDevice=true; DeviceForTest created");
		try
		{
			using CancellationTokenSource ctsConnect = new CancellationTokenSource(TimeSpan.FromSeconds(10L));
			LogTestDeviceDiagnostic($"TestDevice: connection timeout=10s; Platform Android={OperatingSystem.IsAndroid()}, iOS={OperatingSystem.IsIOS()}");
			if (OperatingSystem.IsAndroid())
			{
				if (device != null && device.Name != null && (device.Name?.Contains("OBDLink CX", StringComparison.OrdinalIgnoreCase) ?? false) && device.NativeDevice != null && !PlatformHelper.DroidService.CheckBluetoothDeviceBonded(device.NativeDevice))
				{
					PlatformHelper.DroidService.StartBluetoothDeviceBonding(device.NativeDevice);
				}
				ConnectParameters connectParameters = new ConnectParameters(autoConnect: false, forceBleTransport: true);
				LogTestDeviceDiagnostic("TestDevice: Android ConnectToDeviceAsync begin; Device=" + GetDeviceDiagnosticInfo(device) + "; ConnectParameters(autoConnect=false, forceBleTransport=true)");
				await this.adapter.ConnectToDeviceAsync(device, connectParameters, ctsConnect.Token);
				LogTestDeviceDiagnostic($"TestDevice: Android ConnectToDeviceAsync completed; elapsed={testStopwatch.ElapsedMilliseconds} ms; Device={GetDeviceDiagnosticInfo(device)}");
				LogTestDeviceDiagnostic("TestDevice: Android post-connect delay 1000 ms begin");
				await Task.Delay(TimeSpan.FromSeconds(1L));
				LogTestDeviceDiagnostic("TestDevice: Android post-connect delay completed; Device=" + GetDeviceDiagnosticInfo(device));
			}
			else if (OperatingSystem.IsIOS())
			{
				LogTestDeviceDiagnostic("TestDevice: iOS ConnectToDeviceAsync begin; Device=" + GetDeviceDiagnosticInfo(device));
				IAdapter adapter = this.adapter;
				CancellationToken token = ctsConnect.Token;
				await adapter.ConnectToDeviceAsync(device, default, token);
				LogTestDeviceDiagnostic($"TestDevice: iOS ConnectToDeviceAsync completed; elapsed={testStopwatch.ElapsedMilliseconds} ms; Device={GetDeviceDiagnosticInfo(device)}");
			}
		}
		catch (Exception ex)
		{
			LogTestDeviceDiagnostic($"TestDevice: CONNECT FAILED; elapsed={testStopwatch.ElapsedMilliseconds} ms; Device={GetDeviceDiagnosticInfo(device)}; Exception={ex.GetType().FullName}: {ex.Message}\n{ex.StackTrace}");
			ErrorMessage = Translate.GetString("settings_DeviceSelector_BTLE_ConnectionFailed");
			IsTestingDevice = false;
			try
			{
				LogTestDeviceDiagnostic("TestDevice: DisconnectDeviceAsync after connection failure begin; Device=" + GetDeviceDiagnosticInfo(device));
				await this.adapter.DisconnectDeviceAsync(device);
				LogTestDeviceDiagnostic("TestDevice: DisconnectDeviceAsync after connection failure completed; Device=" + GetDeviceDiagnosticInfo(device));
			}
			catch (Exception ex2)
			{
				LogTestDeviceDiagnostic($"TestDevice: DisconnectDeviceAsync after connection failure FAILED; Exception={ex2.GetType().FullName}: {ex2.Message}\n{ex2.StackTrace}");
			}
			LogTestDeviceDiagnostic($"TestDevice: END result=false (connection failure); elapsed={testStopwatch.ElapsedMilliseconds} ms");
			return false;
		}
		LogTestDeviceDiagnostic("TestDevice: connection phase finished; Device=" + GetDeviceDiagnosticInfo(device));
		if (device.State == DeviceState.Connected)
		{
			string text = device.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = "<empty>";
			}
			LifecycleLogger.Log("\r\n[BTLE_TESTING_DEVICE Name: " + text + "]\r\n", "TestDevice", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\ViewModels\\BTLEDeviceSelectorViewModel.cs", 532, writeToLog: true);
			using CancellationTokenSource ctsConnect = new CancellationTokenSource(TimeSpan.FromSeconds(10L));
			deviceForTest.NamePart = device.Name;
			LogTestDeviceDiagnostic("TestDevice: GetServicesAsync begin; timeout=10s; Device=" + GetDeviceDiagnosticInfo(device));
			try
			{
				IReadOnlyList<IService> services = await device.GetServicesAsync(ctsConnect.Token);
				LogTestDeviceDiagnostic($"TestDevice: GetServicesAsync completed; elapsed={testStopwatch.ElapsedMilliseconds} ms; ServicesCount={services?.Count ?? (-1)}");
				if (services != null)
				{
					for (int num = 0; num < services.Count; num++)
					{
						LogTestDeviceDiagnostic($"TestDevice: discovered service [{num + 1}/{services.Count}] {GetServiceDiagnosticInfo(services[num])}");
					}
				}
				for (int num2 = 0; num2 < services.Count; num2++)
				{
					TestingDeviceString = string.Format(Translate.GetString("settings_DeviceSelector_BTLE_CheckingDeviceStep2"), (num2 + 1).ToString(), services.Count.ToString());
					LogTestDeviceDiagnostic($"TestDevice: CheckService START [{num2 + 1}/{services.Count}]; {GetServiceDiagnosticInfo(services[num2])}");
					bool flag = await CheckService(services[num2]);
					LogTestDeviceDiagnostic($"TestDevice: CheckService END [{num2 + 1}/{services.Count}]; {GetServiceDiagnosticInfo(services[num2])}; Supported={flag}; ErrorMessage='{ErrorMessage}'");
					if (flag)
					{
						deviceForTest.ServiceID = services[num2].Id.ToString();
						IsTestingDevice = false;
						LogTestDeviceDiagnostic($"TestDevice: SUPPORTED combination found; ServiceID={deviceForTest.ServiceID}; InputID={deviceForTest.InputID}; OutputID={deviceForTest.OutputID}; elapsed={testStopwatch.ElapsedMilliseconds} ms");
						LogTestDeviceDiagnostic("TestDevice: END result=true");
						return true;
					}
				}
			}
			catch (Exception ex3)
			{
				LogTestDeviceDiagnostic($"TestDevice: GET SERVICES / SERVICE TEST FAILED; elapsed={testStopwatch.ElapsedMilliseconds} ms; Exception={ex3.GetType().FullName}: {ex3.Message}\n{ex3.StackTrace}");
				ErrorMessage = Translate.GetString("settings_DeviceSelector_BTLE_ConnectionFailed") + "\nError getting services";
				IsTestingDevice = false;
				try
				{
					LogTestDeviceDiagnostic("TestDevice: DisconnectDeviceAsync after services failure begin; Device=" + GetDeviceDiagnosticInfo(device));
					await this.adapter.DisconnectDeviceAsync(device);
					LogTestDeviceDiagnostic("TestDevice: DisconnectDeviceAsync after services failure completed; Device=" + GetDeviceDiagnosticInfo(device));
				}
				catch (Exception ex4)
				{
					LogTestDeviceDiagnostic($"TestDevice: DisconnectDeviceAsync after services failure FAILED; Exception={ex4.GetType().FullName}: {ex4.Message}\n{ex4.StackTrace}");
				}
				LogTestDeviceDiagnostic($"TestDevice: END result=false (service retrieval/test exception); elapsed={testStopwatch.ElapsedMilliseconds} ms");
				return false;
			}
		}
		else
		{
			LogTestDeviceDiagnostic("TestDevice: device is not in Connected state after connection phase; Device=" + GetDeviceDiagnosticInfo(device));
		}
		IsTestingDevice = false;
		LogTestDeviceDiagnostic($"TestDevice: END result=false; no supported service/characteristic combination found; elapsed={testStopwatch.ElapsedMilliseconds} ms; DeviceForTest ServiceID={deviceForTest?.ServiceID}, InputID={deviceForTest?.InputID}, OutputID={deviceForTest?.OutputID}");
		return false;
	}

	public async Task<bool> CheckService(IService service)
	{
		Stopwatch serviceStopwatch = Stopwatch.StartNew();
		LogTestDeviceDiagnostic("CheckService: START; Service=" + GetServiceDiagnosticInfo(service));
		await StopDiscovering();
		LogTestDeviceDiagnostic($"CheckService: after StopDiscovering; elapsed={serviceStopwatch.ElapsedMilliseconds} ms");
		using (new CancellationTokenSource(TimeSpan.FromSeconds(5L)))
		{
			int num;
			_ = num - 1;
			_ = 1;
			try
			{
				LogTestDeviceDiagnostic("CheckService: GetCharacteristicsAsync begin; local CTS timeout=5s (current GetCharacteristicsAsync call is made without passing this token)");
				IReadOnlyList<ICharacteristic> readOnlyList = await service.GetCharacteristicsAsync();
				LogTestDeviceDiagnostic($"CheckService: GetCharacteristicsAsync completed; elapsed={serviceStopwatch.ElapsedMilliseconds} ms; CharacteristicsCount={readOnlyList?.Count ?? (-1)}");
				if (readOnlyList != null)
				{
					for (int num2 = 0; num2 < readOnlyList.Count; num2++)
					{
						LogTestDeviceDiagnostic($"CheckService: characteristic [{num2 + 1}/{readOnlyList.Count}] {GetCharacteristicDiagnosticInfo(readOnlyList[num2])}");
					}
				}
				if (readOnlyList.Count >= 1)
				{
					ICharacteristic[] array = readOnlyList.Where((ICharacteristic characteristic) => characteristic.CanUpdate).ToArray();
					ICharacteristic[] array2 = readOnlyList.Where((ICharacteristic characteristic) => characteristic.CanWrite).ToArray();
					LogTestDeviceDiagnostic($"CheckService: candidates; Input(CanUpdate)={array.Length}; Output(CanWrite)={array2.Length}");
					if (array.Length == 0 || array2.Length == 0)
					{
						LogTestDeviceDiagnostic("CheckService: END result=false; no suitable input/output characteristics");
						return false;
					}
					List<KeyValuePair<ICharacteristic, ICharacteristic>> combinations = new List<KeyValuePair<ICharacteristic, ICharacteristic>>();
					ICharacteristic[] array3 = array;
					foreach (ICharacteristic key in array3)
					{
						ICharacteristic[] array4 = array2;
						foreach (ICharacteristic value in array4)
						{
							KeyValuePair<ICharacteristic, ICharacteristic> item = new KeyValuePair<ICharacteristic, ICharacteristic>(key, value);
							combinations.Add(item);
						}
					}
					LogTestDeviceDiagnostic($"CheckService: combinations created; Count={combinations.Count}");
					int combinationIndex = 0;
					foreach (KeyValuePair<ICharacteristic, ICharacteristic> item2 in combinations)
					{
						combinationIndex++;
						ICharacteristic inputchar = item2.Key;
						ICharacteristic outputchar = item2.Value;
						LogTestDeviceDiagnostic($"CheckService: combination [{combinationIndex}/{combinations.Count}] START; Input=({GetCharacteristicDiagnosticInfo(inputchar)}); Output=({GetCharacteristicDiagnosticInfo(outputchar)})");
						try
						{
							bool flag = await CheckCharacteristics(inputchar, outputchar);
							LogTestDeviceDiagnostic($"CheckService: combination [{combinationIndex}/{combinations.Count}] result={flag}; ErrorMessage='{ErrorMessage}'");
							if (flag)
							{
								deviceForTest.InputID = inputchar.Id.ToString();
								deviceForTest.OutputID = outputchar.Id.ToString();
								LogTestDeviceDiagnostic("CheckService: selected InputID=" + deviceForTest.InputID + "; OutputID=" + deviceForTest.OutputID);
								return flag;
							}
						}
						catch (Exception ex)
						{
							LogTestDeviceDiagnostic($"CheckService: combination [{combinationIndex}/{combinations.Count}] EXCEPTION; {ex.GetType().FullName}: {ex.Message}\n{ex.StackTrace}");
							ErrorMessage = ex.Message;
							LogTestDeviceDiagnostic("CheckService: END result=false due to CheckCharacteristics exception");
						}
					}
				}
			}
			catch (Exception ex2)
			{
				LogTestDeviceDiagnostic($"CheckService: GetCharacteristicsAsync FAILED; elapsed={serviceStopwatch.ElapsedMilliseconds} ms; Service={GetServiceDiagnosticInfo(service)}; Exception={ex2.GetType().FullName}: {ex2.Message}\n{ex2.StackTrace}");
				return false;
			}
			LogTestDeviceDiagnostic("CheckService: END result=false");
			return false;
		}
	}

	private async Task<bool> CheckCharacteristics(ICharacteristic input, ICharacteristic output)
	{
		Stopwatch characteristicsStopwatch = Stopwatch.StartNew();
		LogTestDeviceDiagnostic($"CheckCharacteristics: START; Input=({GetCharacteristicDiagnosticInfo(input)}); Output=({GetCharacteristicDiagnosticInfo(output)})");
		if (input == null)
		{
			return false;
		}
		if (input.CanUpdate && output.CanWrite)
		{
			buffer = new List<byte>();
			LogTestDeviceDiagnostic("CheckCharacteristics: receive buffer reset");
			input.ValueUpdated += OnDataReceived;
			LogTestDeviceDiagnostic($"CheckCharacteristics: ValueUpdated handler subscribed; Input={input.Id}");
			if (input.CanUpdate)
			{
				try
				{
					LogTestDeviceDiagnostic($"CheckCharacteristics: StartUpdatesAsync begin; Input={input.Id}");
					await input.StartUpdatesAsync();
					LogTestDeviceDiagnostic($"CheckCharacteristics: StartUpdatesAsync completed; elapsed={characteristicsStopwatch.ElapsedMilliseconds} ms; Input={input.Id}");
				}
				catch (Exception ex)
				{
					LogTestDeviceDiagnostic($"CheckCharacteristics: StartUpdatesAsync FAILED; Input={input.Id}; Exception={ex.GetType().FullName}: {ex.Message}\n{ex.StackTrace}");
					ErrorMessage = ex.Message;
					input.ValueUpdated -= OnDataReceived;
					return false;
				}
			}
			try
			{
				bool result;
				try
				{
					using (CancellationTokenSource cts = new CancellationTokenSource())
					{
						cts.CancelAfter(TimeSpan.FromSeconds(4L));
						byte[] bytes = Encoding.ASCII.GetBytes("ATZ\r");
						LogTestDeviceDiagnostic($"CheckCharacteristics: WriteAsync begin; timeout=4s; Output={output.Id}; {GetBytesDiagnosticInfo(bytes)}");
						await output.WriteAsync(bytes, cts.Token);
						LogTestDeviceDiagnostic($"CheckCharacteristics: WriteAsync completed; elapsed={characteristicsStopwatch.ElapsedMilliseconds} ms; Output={output.Id}");
						LogTestDeviceDiagnostic("CheckCharacteristics: waiting 1000 ms for response");
						await Task.Delay(1000);
						byte[] bytes2 = new byte[0];
						lock (_bufferLock)
						{
							bytes2 = buffer.ToArray();
						}
						string response = Encoding.ASCII.GetString(bytes2);
						LogTestDeviceDiagnostic($"CheckCharacteristics: response collected; elapsed={characteristicsStopwatch.ElapsedMilliseconds} ms; Buffer={GetBytesDiagnosticInfo(bytes2)}");
						if (string.IsNullOrEmpty(response))
						{
							LogTestDeviceDiagnostic("CheckCharacteristics: response is empty");
							LifecycleLogger.Log($"\r\n[BTLE_EMPTY_RESPONSE Input={input?.Id} Output={output?.Id}]\r\n", "CheckCharacteristics", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\ViewModels\\BTLEDeviceSelectorViewModel.cs", 758, writeToLog: true);
						}
						if (string.IsNullOrEmpty(response) || (!response.ToLowerInvariant().Contains("elm") && !response.Contains(">")))
						{
							LogTestDeviceDiagnostic($"CheckCharacteristics: response rejected; Empty={string.IsNullOrEmpty(response)}; ContainsElm={!string.IsNullOrEmpty(response) && response.ToLowerInvariant().Contains("elm")}; ContainsPrompt={!string.IsNullOrEmpty(response) && response.Contains(">")}");
							goto end_IL_0333;
						}
						LogTestDeviceDiagnostic("CheckCharacteristics: response accepted (contains 'elm' case-insensitive or '>')");
						try
						{
							LogTestDeviceDiagnostic($"CheckCharacteristics: StopUpdatesAsync begin; Input={input.Id}");
							await input.StopUpdatesAsync();
							LogTestDeviceDiagnostic($"CheckCharacteristics: StopUpdatesAsync completed; Input={input.Id}");
						}
						catch (Exception ex2)
						{
							LogTestDeviceDiagnostic($"CheckCharacteristics: StopUpdatesAsync FAILED on success path; Input={input.Id}; Exception={ex2.GetType().FullName}: {ex2.Message}\n{ex2.StackTrace}");
						}
						input.ValueUpdated -= OnDataReceived;
						LogTestDeviceDiagnostic($"CheckCharacteristics: ValueUpdated handler unsubscribed on success path; Input={input.Id}");
						LifecycleLogger.Log("\nBTLE_RESPONSE=" + response + "\n", "CheckCharacteristics", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\ViewModels\\BTLEDeviceSelectorViewModel.cs", 780, writeToLog: true);
						LogTestDeviceDiagnostic($"CheckCharacteristics: END result=true; elapsed={characteristicsStopwatch.ElapsedMilliseconds} ms");
						result = true;
						goto end_IL_0313;
						end_IL_0333:;
					}
					goto end_IL_0305;
					end_IL_0313:;
				}
				catch (Exception ex3)
				{
					LogTestDeviceDiagnostic($"CheckCharacteristics: write/wait/read EXCEPTION; elapsed={characteristicsStopwatch.ElapsedMilliseconds} ms; Exception={ex3.GetType().FullName}: {ex3.Message}\n{ex3.StackTrace}");
					if (input != null)
					{
						try
						{
							LogTestDeviceDiagnostic($"CheckCharacteristics: StopUpdatesAsync begin on exception path; Input={input.Id}");
							await input.StopUpdatesAsync();
							LogTestDeviceDiagnostic($"CheckCharacteristics: StopUpdatesAsync completed on exception path; Input={input.Id}");
						}
						catch (Exception ex4)
						{
							LogTestDeviceDiagnostic($"CheckCharacteristics: StopUpdatesAsync FAILED on exception path; Input={input.Id}; Exception={ex4.GetType().FullName}: {ex4.Message}\n{ex4.StackTrace}");
						}
						input.ValueUpdated -= OnDataReceived;
						LogTestDeviceDiagnostic($"CheckCharacteristics: ValueUpdated handler unsubscribed on exception path; Input={input.Id}");
					}
					ErrorMessage = ex3.Message;
					LogTestDeviceDiagnostic("CheckCharacteristics: END result=false due to exception");
					result = false;
				}
				return result;
				end_IL_0305:;
			}
			finally
			{
				if (input != null)
				{
					input.ValueUpdated -= OnDataReceived;
					try
					{
						await input.StopUpdatesAsync();
					}
					catch (Exception)
					{
					}
					LogTestDeviceDiagnostic($"CheckCharacteristics: ValueUpdated handler unsubscribed in finally; Input={input.Id}");
				}
			}
		}
		else
		{
			LogTestDeviceDiagnostic($"CheckCharacteristics: unsuitable capabilities; Input.CanUpdate={input?.CanUpdate}; Output.CanWrite={output?.CanWrite}");
		}
		LogTestDeviceDiagnostic($"CheckCharacteristics: END result=false; elapsed={characteristicsStopwatch.ElapsedMilliseconds} ms");
		return false;
	}

	private void OnDataReceived(object sender, CharacteristicUpdatedEventArgs e)
	{
		byte[] value = e.Characteristic.Value;
		if (value != null)
		{
			LogTestDeviceDiagnostic($"OnDataReceived: Characteristic={GetCharacteristicDiagnosticInfo(e.Characteristic)}; {GetBytesDiagnosticInfo(value)}; BufferCountBefore={buffer.Count}");
			lock (_bufferLock)
			{
				buffer.AddRange(value);
			}
			LogTestDeviceDiagnostic($"OnDataReceived: bytes appended; BufferCountAfter={buffer.Count}");
		}
		else
		{
			LogTestDeviceDiagnostic("OnDataReceived: Characteristic=" + GetCharacteristicDiagnosticInfo(e.Characteristic) + "; Value=<null>");
		}
	}

	public async Task<string> GetDeviceInfo(IDevice device)
	{
		await StopDiscovering();
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("Device name: " + device.Name);
		sb.AppendLine("Device name: " + device.Id);
		IsTestingDevice = true;
		deviceForTest = new BTLEDeviceDescription();
		TestingDeviceString = Translate.GetString("settings_DeviceSelector_BTLE_CheckingDevice");
		try
		{
			Task task = Task.Delay(TimeSpan.FromSeconds(4L));
			Task connect_task = null;
			if (OperatingSystem.IsAndroid())
			{
				ConnectParameters connectParameters = new ConnectParameters(autoConnect: false, forceBleTransport: true);
				connect_task = adapter.ConnectToDeviceAsync(device, connectParameters);
			}
			if (OperatingSystem.IsIOS())
			{
				connect_task = adapter.ConnectToDeviceAsync(device);
			}
			Task task2 = await Task.WhenAny(new Task[2] { task, connect_task });
			if (task2 != connect_task || task2.IsFaulted)
			{
				ErrorMessage = Translate.GetString("settings_DeviceSelector_BTLE_ConnectionFailed");
				IsTestingDevice = false;
				return Translate.GetString("settings_DeviceSelector_BTLE_ConnectionFailed");
			}
			if (OperatingSystem.IsAndroid())
			{
				await Task.Delay(TimeSpan.FromSeconds(1L));
			}
		}
		catch (Exception)
		{
			ErrorMessage = Translate.GetString("settings_DeviceSelector_BTLE_ConnectionFailed");
		}
		if (device.State == DeviceState.Connected)
		{
			deviceForTest.NamePart = device.Name;
			new CancellationTokenSource();
			Task connect_task = device.GetServicesAsync();
			Task task3 = Task.Delay(TimeSpan.FromSeconds(4L));
			Task task4 = await Task.WhenAny(new Task[2] { task3, connect_task });
			if (task4 == connect_task && !task4.IsFaulted)
			{
				IReadOnlyList<IService> result = ((Task<IReadOnlyList<IService>>)connect_task).Result;
				foreach (IService item in result)
				{
					sb.AppendLine("Service UUID: " + item.Id);
					try
					{
						IReadOnlyList<ICharacteristic> readOnlyList = await item.GetCharacteristicsAsync();
						sb.AppendLine("Characteristics:");
						foreach (ICharacteristic item2 in readOnlyList)
						{
							InlineArray4<object> inlineArray = default;
							inlineArray[0] = item2.Id;
							inlineArray[1] = item2.CanRead.ToString();
							inlineArray[2] = item2.CanWrite.ToString();
							inlineArray[3] = item2.CanUpdate.ToString();
							sb.AppendLine(string.Format("Id: {0}, R={1}, W={2}, U={3}", (ReadOnlySpan<object?>)inlineArray));
						}
					}
					catch (Exception ex2)
					{
						sb.AppendLine(ex2.Message ?? "");
					}
				}
			}
		}
		IsTestingDevice = false;
		return sb.ToString();
	}

	public static async Task<bool> FindDeviceWithRandomizedUUID()
	{
		if (string.IsNullOrEmpty(SharedSettings.Current.BTLEDeviceName))
		{
			return false;
		}
		BTLEDeviceSelectorViewModel model = new BTLEDeviceSelectorViewModel();
		try
		{
			_ = 1;
			try
			{
				for (int num = 0; num < 2; num++)
				{
					model.DiscoverDevicesAsync();
					Stopwatch sw = new Stopwatch();
					sw.Start();
					TimeSpan discoverTimeLimit = TimeSpan.FromSeconds(3L);
					while (sw.Elapsed < discoverTimeLimit)
					{
						IDevice device = await MainThread.InvokeOnMainThreadAsync(() => model.DeviceList.FirstOrDefault((IDevice device2) => device2.Name == SharedSettings.Current.BTLEDeviceName));
						if (device != null)
						{
							sw.Stop();
							SharedSettings.Current.BTLEDeviceID = device.Id.ToString();
							return true;
						}
						await Task.Delay(50);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			if (model != null)
			{
				await model.StopDiscovering();
				model.Dispose();
			}
		}
		return false;
	}

	public void Dispose()
	{
		SuspendDiscovery();
		DetachEvents();
	}
}
