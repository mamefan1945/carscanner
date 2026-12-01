using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows.Input;
using CarScannerMaui.Bluetooth2;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace CarScannerMaui;

internal class BTDeviceSelectorViewModel : INotifyPropertyChanged
{
	private volatile bool _acceptDiscoveryEvents;

	private volatile bool _eventsAttached;

	private readonly object _discoveryStateLock = new object();

	private int _discoveryGeneration;

	private ObservableCollection<IBluetooth2Device> _DeviceList = new ObservableCollection<IBluetooth2Device>();

	private bool _IsScanning;

	private bool _IsPairing;

	private IBluetooth2Manager adapter;

	public ObservableCollection<IBluetooth2Device> DeviceList => _DeviceList;

	public bool IsAvailable => true;

	public bool IsBluetoothOn => adapter.IsOn;

	public bool IsScanning
	{
		get
		{
			return _IsScanning;
		}
		set
		{
			if (value != _IsScanning)
			{
				_IsScanning = value;
				OnPropertyChanged("IsScanning");
			}
		}
	}

	public bool IsPairing
	{
		get
		{
			return _IsPairing;
		}
		set
		{
			if (value != _IsPairing)
			{
				_IsPairing = value;
				OnPropertyChanged("IsPairing");
			}
		}
	}

	public ICommand DiscoverDevices => new Command(async () =>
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
		try
		{
			await MainThread.InvokeOnMainThreadAsync(() =>
			{
				if (IsDiscoveryCurrent(generation))
				{
					DeviceList.Clear();
				}
			});
			if (IsDiscoveryCurrent(generation))
			{
				if (!IsBluetoothOn)
				{
					await adapter.PowerOn();
				}
				if (IsDiscoveryCurrent(generation))
				{
					IsScanning = true;
					await adapter.StartDiscoveringDevices();
				}
			}
		}
		catch (Exception)
		{
			if (IsDiscoveryCurrent(generation))
			{
				IsScanning = false;
			}
		}
	});

	public ICommand StopDiscoveringDevices => new Command(StopDiscovery);

	public event PropertyChangedEventHandler PropertyChanged;

	public BTDeviceSelectorViewModel()
	{
		adapter = PlatformHelper.CommonService.GetNewBluetooth2Manager();
		AttachEvents();
	}

	public void AttachEvents()
	{
		if (!_eventsAttached && adapter != null)
		{
			adapter.OnStateChanged += Adapter_OnStateChanged;
			adapter.OnScanFinished += Adapter_OnScanFinished;
			adapter.OnDeviceDiscovered += Adapter_OnDeviceDiscovered;
			_eventsAttached = true;
		}
	}

	public void DetachEvents()
	{
		if (_eventsAttached && adapter != null)
		{
			adapter.OnStateChanged -= Adapter_OnStateChanged;
			adapter.OnScanFinished -= Adapter_OnScanFinished;
			adapter.OnDeviceDiscovered -= Adapter_OnDeviceDiscovered;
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

	public void StopDiscovery()
	{
		int stoppedGeneration;
		lock (_discoveryStateLock)
		{
			_acceptDiscoveryEvents = false;
			stoppedGeneration = Interlocked.Increment(ref _discoveryGeneration);
		}
		try
		{
			adapter?.StopDiscoveringDevices();
		}
		catch (Exception)
		{
		}
		if (MainThread.IsMainThread)
		{
			IsScanning = false;
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			if (stoppedGeneration == Volatile.Read(in _discoveryGeneration))
			{
				IsScanning = false;
			}
		});
	}

	private void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	private void Adapter_OnDeviceDiscovered(IBluetooth2Manager manager, IBluetooth2Device device)
	{
		if (device == null || !_acceptDiscoveryEvents)
		{
			return;
		}
		int generation = Volatile.Read(in _discoveryGeneration);
		MainThread.BeginInvokeOnMainThread(() =>
		{
			if (IsDiscoveryCurrent(generation) && !DeviceList.Any((IBluetooth2Device bluetooth2Device) => bluetooth2Device.Id == device.Id && bluetooth2Device.Name == device.Name))
			{
				if (device.IsValid)
				{
					DeviceList.Insert(0, device);
				}
				else
				{
					DeviceList.Add(device);
				}
				App.OBDReader?.DebugWrite($"\r\n[BTDeviceDiscovered: {device.Name} | {device.Id}]\r\n");
			}
		});
	}

	private void Adapter_OnScanFinished(IBluetooth2Manager manager)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (_eventsAttached && _acceptDiscoveryEvents)
			{
				IsScanning = false;
			}
		});
	}

	private void Adapter_OnStateChanged(IBluetooth2Manager manager)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (_eventsAttached)
			{
				OnPropertyChanged("IsAvailable");
				OnPropertyChanged("IsBluetoothOn");
			}
		});
	}
}
