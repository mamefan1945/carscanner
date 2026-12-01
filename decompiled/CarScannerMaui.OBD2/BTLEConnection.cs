using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;
using Plugin.BLE.Abstractions;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions.EventArgs;

namespace CarScannerMaui.OBD2;

public class BTLEConnection : IOBDConnection
{
	private enum State
	{
		Reading,
		Writing,
		None
	}

	private State CurrentState = State.None;

	protected Guid g_device;

	protected Guid g_service;

	protected Guid g_input;

	protected Guid g_output;

	private IDevice device;

	private IAdapter adapter;

	private ICharacteristic char_input;

	private ICharacteristic char_output;

	private ConcurrentQueue<byte[]> buffer = new ConcurrentQueue<byte[]>();

	public bool Connected
	{
		get
		{
			if (device == null)
			{
				return false;
			}
			if (device.State == DeviceState.Connected)
			{
				return true;
			}
			return false;
		}
	}

	public bool KeepAlive { get; set; }

	public bool NoDelay { get; set; }

	public bool NeedFlush => false;

	public BTLEConnection(Guid service, Guid input, Guid output)
	{
		adapter = PlatformHelper.CommonService.Ble.Adapter;
		g_service = service;
		g_input = input;
		g_output = output;
	}

	public async Task<bool> ConnectAsync(string device_guid, PCLDebugStream debugStream)
	{
		CurrentState = State.None;
		buffer.Clear();
		if (Guid.TryParse(device_guid, out g_device))
		{
			try
			{
				return await EstablishConnectionAsync().TimeoutAfter(TimeSpan.FromSeconds(5L));
			}
			catch (Exception)
			{
				return false;
			}
		}
		return false;
	}

	private async Task<bool> EstablishConnectionAsync()
	{
		CurrentState = State.None;
		if (adapter.IsScanning)
		{
			await adapter.StopScanningForDevicesAsync();
		}
		if (OperatingSystem.IsAndroid())
		{
			try
			{
				ConnectParameters connectParameters = new ConnectParameters(autoConnect: false, forceBleTransport: true);
				device = await adapter.ConnectToKnownDeviceAsync(g_device, connectParameters);
			}
			catch (Exception)
			{
			}
		}
		if (OperatingSystem.IsIOS())
		{
			device = await adapter.ConnectToKnownDeviceAsync(g_device);
		}
		if (device != null)
		{
			IService service = await device.GetServiceAsync(g_service);
			if (service != null)
			{
				if (char_input != null)
				{
					char_input.ValueUpdated -= OnDataReceived;
				}
				char_input = await service.GetCharacteristicAsync(g_input);
				char_output = await service.GetCharacteristicAsync(g_output);
				if (char_input != null && char_output != null)
				{
					char_input.ValueUpdated += OnDataReceived;
					try
					{
						await char_input.StartUpdatesAsync();
					}
					catch (Exception)
					{
					}
					return true;
				}
			}
		}
		return false;
	}

	private void OnDataReceived(object sender, CharacteristicUpdatedEventArgs e)
	{
		try
		{
			byte[] array = e?.Characteristic?.Value;
			if (array != null && array.Length != 0)
			{
				buffer.Enqueue(array);
			}
		}
		catch (Exception)
		{
		}
	}

	public async void Disconect()
	{
		_ = 1;
		try
		{
			if (device == null)
			{
				return;
			}
			if (char_input != null)
			{
				try
				{
					await char_input.StopUpdatesAsync();
				}
				catch (Exception)
				{
				}
				char_input.ValueUpdated -= OnDataReceived;
			}
			await adapter.DisconnectDeviceAsync(device);
			device = null;
		}
		catch
		{
		}
		finally
		{
			device = null;
		}
	}

	public async Task FlushAsync()
	{
	}

	public async ValueTask<byte[]> ReadBytesAsync()
	{
		if (device == null)
		{
			throw new GeneralWriteException("BTLE device not connected!");
		}
		if (device.State != DeviceState.Connected)
		{
			throw new GeneralWriteException("BTLE device not connected!");
		}
		if (buffer.TryDequeue(out byte[] result))
		{
			return result;
		}
		return EmptyArrays.EmptyByteArray;
	}

	public async Task WriteBytesAsync(byte[] data)
	{
		if (data.Length > 17)
		{
			for (int num = 0; num < data.Length; num += 17)
			{
				int num2 = data.Length - num;
				if (num2 > 17)
				{
					num2 = 17;
				}
				byte[] array = new byte[num2];
				Array.Copy(data, num, array, 0, num2);
				await WriteBytesAsync(array);
			}
		}
		else if (device != null)
		{
			if (device.State != DeviceState.Connected)
			{
				throw new GeneralWriteException("BTLE device not connected!");
			}
			await char_output.WriteAsync(data);
		}
	}
}
