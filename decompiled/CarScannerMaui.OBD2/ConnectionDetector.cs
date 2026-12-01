using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Bluetooth2;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Plugin.BLE.Abstractions.Contracts;

namespace CarScannerMaui.OBD2;

public class ConnectionDetector
{
	private volatile bool Found;

	public event EventHandler NothingFound;

	public event EventHandler FinishedWithSuccess;

	public ConnectionDetector()
	{
		FinishedWithSuccess += ConnectionDetector_FinishedWithSuccess;
	}

	private void ConnectionDetector_FinishedWithSuccess(object sender, EventArgs e)
	{
		Found = true;
	}

	public async Task DetectAndSetSettings()
	{
		Found = false;
		List<Task> list = new List<Task>();
		list.Add(CheckAndSetWiFi());
		if (OperatingSystem.IsIOS())
		{
			list.Add(CheckAndSetBluetoothLE());
		}
		if (OperatingSystem.IsAndroid())
		{
			list.Add(CheckAndSetBluetooth());
		}
		await Task.WhenAll(list);
		if (OperatingSystem.IsAndroid() && !Found)
		{
			await CheckAndSetBluetoothLE();
		}
		if (OperatingSystem.IsIOS() && !Found)
		{
			await CheckAndSetBluetooth();
		}
		if (!Found)
		{
			NothingFound?.Invoke(this, EventArgs.Empty);
		}
	}

	private async Task CheckAndSetWiFi()
	{
		string[] array = new string[2] { "192.168.0.10:35000", "192.168.1.10:35000" };
		foreach (string server in array)
		{
			Task.Run(() => CheckWifiAddress(server));
		}
	}

	private async Task CheckWifiAddress(string host_port)
	{
		if (await new ConnectionSettingsTester().CheckConnection(ConnectionTypes.WiFi, host_port) && !Found)
		{
			string[] items = host_port.Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				SharedSettings.Current.WiFiServer = items[0];
				SharedSettings.Current.WiFiPort = items[1];
				SharedSettings.Current.ConnectionType = ConnectionTypes.WiFi;
				FinishedWithSuccess?.Invoke(this, EventArgs.Empty);
			});
		}
	}

	private async Task CheckAndSetBluetoothLE()
	{
		if (OperatingSystem.IsAndroid())
		{
			if (PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0))
			{
				if (await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted)
				{
					return;
				}
			}
			else if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
			{
				return;
			}
		}
		BTLEDeviceSelectorViewModel btle = new BTLEDeviceSelectorViewModel();
		try
		{
			btle.DiscoverDevices.Execute(null);
			await Task.Delay(2000);
			List<IDevice> temp_devices = FilterBTLEDevices(btle.DeviceList);
			btle.DiscoverDevices.Execute(null);
			await Task.Delay(4000);
			temp_devices.AddRange(FilterBTLEDevices(btle.DeviceList));
			(from device in temp_devices
				group device by device.Id into source
				select source.First()).ToList();
		}
		catch (Exception)
		{
		}
		finally
		{
			btle?.Dispose();
		}
	}

	private List<IDevice> FilterBTLEDevices(IEnumerable<IDevice> devices)
	{
		return devices.Where((IDevice device) => !string.IsNullOrEmpty(device.Name)).ToList();
	}

	private async Task CheckAndSetBluetooth()
	{
		_ = 3;
		try
		{
			if (OperatingSystem.IsAndroid() && PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0) && await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted)
			{
				return;
			}
			BTDeviceSelectorViewModel bt = new BTDeviceSelectorViewModel();
			bt.DiscoverDevices.Execute(null);
			await Task.Delay(100);
			if (bt.DeviceList.Count == 0)
			{
				await Task.Delay(2000);
				bt.DiscoverDevices.Execute(null);
				await Task.Delay(500);
			}
			List<IBluetooth2Device> list = FilterBTDevices(bt.DeviceList);
			if (list != null && list.Count == 1)
			{
				IBluetooth2Device onlyDevice = list[0];
				if (onlyDevice != null)
				{
					MainThreadHelper.InvokeOnMainThread(() =>
					{
						SharedSettings.Current.BTDeviceID = onlyDevice.Id;
						SharedSettings.Current.BTDeviceName = onlyDevice.Name;
					});
				}
			}
			bt.StopDiscoveringDevices.Execute(null);
		}
		catch (Exception)
		{
		}
	}

	private async Task CheckBluetoothDevice(IBluetooth2Device device)
	{
		ConnectionSettingsTester tester = new ConnectionSettingsTester();
		bool flag = false;
		if (OperatingSystem.IsAndroid())
		{
			flag = await tester.CheckConnection(ConnectionTypes.Bluetooth, device.Id);
		}
		if (OperatingSystem.IsIOS())
		{
			flag = await tester.CheckConnection(ConnectionTypes.MFI_OBDLinkMXPlus, device.Id);
		}
		if (!flag || Found)
		{
			return;
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			SharedSettings.Current.BTDeviceID = device.Id;
			SharedSettings.Current.BTDeviceName = device.Name;
			if (OperatingSystem.IsAndroid())
			{
				SharedSettings.Current.ConnectionType = ConnectionTypes.Bluetooth;
			}
			else if (OperatingSystem.IsIOS())
			{
				SharedSettings.Current.ConnectionType = ConnectionTypes.MFI_OBDLinkMXPlus;
			}
			FinishedWithSuccess?.Invoke(this, EventArgs.Empty);
		});
	}

	private List<IBluetooth2Device> FilterBTDevices(IEnumerable<IBluetooth2Device> deviceList)
	{
		if (OperatingSystem.IsIOS())
		{
			return deviceList.ToList();
		}
		if (OperatingSystem.IsAndroid())
		{
			return deviceList.Where((IBluetooth2Device bluetooth2Device) => bluetooth2Device.IsValid).ToList();
		}
		throw new NotImplementedException("ConnectionDetector.FilterBTDevices->Platform=" + Device.RuntimePlatform);
	}
}
