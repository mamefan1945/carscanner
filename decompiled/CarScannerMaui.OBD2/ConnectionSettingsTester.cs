using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace CarScannerMaui.OBD2;

internal class ConnectionSettingsTester
{
	private int debugId;

	public async Task<bool> CheckConnection(ConnectionTypes conType, string address)
	{
		debugId = new Random().Next();
		bool result = false;
		if (App.OBDReader != null && App.OBDReader.CurrentStatus != OBDDataReaderStatus.Disconnected)
		{
			return false;
		}
		IOBDConnection connection = null;
		try
		{
			connection = GetConnectionFromType(conType);
			if (await connection.ConnectAsync(address, PCLDebugStream.CurrentInstance))
			{
				await Task.Delay(300);
				result = await CheckForELMResponse(connection);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			if (connection != null && connection.Connected)
			{
				try
				{
					connection.Disconect();
				}
				catch (Exception)
				{
				}
			}
		}
		return result;
	}

	private async Task<bool> CheckForELMResponse(IOBDConnection connection)
	{
		await SendString(connection, "ATZ\rATE0\r\r\r\r\r\r\r\r\r\r");
		string text = await ReadData(connection);
		if (text != null && text.Contains('>'))
		{
			return true;
		}
		return false;
	}

	private async Task SendString(IOBDConnection connection, string data)
	{
		byte[] array = new byte[data.Length + 1];
		Encoding.ASCII.GetBytes(data, 0, data.Length, array, 0);
		array[^1] = 13;
		TimeSpan timeout = new TimeSpan(0, 0, 2);
		await connection.WriteBytesAsync(array).TimeoutAfter(timeout);
		await connection.FlushAsync().TimeoutAfter(timeout);
	}

	private async Task<string> ReadData(IOBDConnection connection)
	{
		int timeout_ms = 2500;
		StringBuilder sb = new StringBuilder();
		int dataCount = 0;
		bool hasFinishCharacter = false;
		Stopwatch sw = new Stopwatch();
		sw.Start();
		int loopcounter = 0;
		while (sw.ElapsedMilliseconds < timeout_ms)
		{
			loopcounter++;
			byte[] array = await connection.ReadBytesAsync();
			if (array.Length == 0)
			{
				await Task.Delay(10);
				continue;
			}
			bool flag = false;
			char[] array2 = (from result2 in array
				where result2 > 0
				select (char)result2).ToArray();
			if (array2 != null && array2.Length != 0)
			{
				string text = new string(array2);
				dataCount += text.Length;
				sb.Append(text);
				flag = true;
				if (text.EndsWith('>'))
				{
					hasFinishCharacter = true;
					sw.Stop();
					break;
				}
			}
			if (flag)
			{
				sw.Restart();
			}
		}
		string result = sb.ToString();
		sw.Stop();
		if (hasFinishCharacter)
		{
			return result;
		}
		return "";
	}

	private IOBDConnection GetConnectionFromType(ConnectionTypes conType)
	{
		IOBDConnection iOBDConnection = null;
		switch (conType)
		{
		case ConnectionTypes.WiFi:
			if (OperatingSystem.IsAndroid())
			{
				iOBDConnection = App.ServiceProvider.GetService<ITCPConnectionV2Droid>();
				(iOBDConnection as ITCPConnectionV2Droid).Bind = true;
			}
			else
			{
				iOBDConnection = App.ServiceProvider.GetService<ITCPConnection>();
			}
			break;
		case ConnectionTypes.BluetoothLE:
			iOBDConnection = new BTLEConnection(new Guid(SharedSettings.Current.BTLEServiceID), new Guid(SharedSettings.Current.BTLEInputID), new Guid(SharedSettings.Current.BTLEOutputID));
			break;
		case ConnectionTypes.Bluetooth:
			iOBDConnection = App.ServiceProvider.GetService<IBluetoothConnection>();
			break;
		case ConnectionTypes.MFI_OBDLinkMXPlus:
			iOBDConnection = App.ServiceProvider.GetService<IBluetoothConnection>();
			break;
		}
		return iOBDConnection;
	}
}
