using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.DTC;

internal class VagTP20Reader
{
	public async Task<string> GetChannelForDestination(byte destination)
	{
		OBDRequest oBDRequest = new OBDRequest(destination.ToString("X2") + "C00010000301", "200", "", "", Repeat: false);
		oBDRequest.ELMFormat = ELMFormat.CAN11bit;
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		string channel = null;
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("NO DATA"))
			{
				semaphore.Release();
			}
			else
			{
				string text = OBDDataReader.FilterHexAndNewLineOnly(data);
				if (text.Length < 12)
				{
					semaphore.Release();
				}
				else
				{
					string text2 = text.Substring(8, 2);
					string text3 = text.Substring(10, 2);
					channel = text3 + text2;
					semaphore.Release();
				}
			}
		};
		App.OBDReader.AddRequestToQueue(oBDRequest);
		await semaphore.WaitAsync();
		return channel;
	}

	public async Task SetChannelParams(string channel)
	{
		OBDRequest oBDRequest = new OBDRequest("A00F8AFF32FF", channel, "", "", Repeat: false);
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			semaphore.Release();
		};
		await semaphore.WaitAsync();
	}

	public async Task<string> SendRequestToChannel(string message, string channel)
	{
		OBDRequest oBDRequest = new OBDRequest("1000" + message.Length.ToString("X2") + message, channel, "", "", Repeat: false);
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		string response = null;
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			response = data;
			semaphore.Release();
		};
		await semaphore.WaitAsync();
		return response;
	}

	public async Task GetDTCFromChannel(string channel)
	{
		await SendRequestToChannel("1089", channel);
		await SendRequestToChannel("A8", channel);
	}
}
