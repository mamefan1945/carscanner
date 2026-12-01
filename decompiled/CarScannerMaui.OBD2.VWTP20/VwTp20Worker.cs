using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.VWTP20;

internal class VwTp20Worker
{
	private readonly string channelSetupAddress = "";

	private readonly int i_channelSetupAddress;

	private string elmprotocolParams = "ATPBC001";

	private string elmProtocol = "ATSPB";

	private string openChannelATST = "ATST06";

	private string channelDataListenToCANId = "";

	private string channelDataSendToCANId = "";

	private int channelParametersMaxBlockSize = 15;

	private int channelParametersT1 = 255;

	private int channelParametersT2 = 255;

	private int channelParametersT3 = 255;

	private int channelParametersT4 = 255;

	private TimeSpan lastChannelKeepAliveTime = TimeSpan.Zero;

	private int sendCounter;

	private const string REQUEST_REPEATED_STRING = "VWTPREPEAT";

	public const string ELM_FAIL_ON_TP20 = "ELMFAILTP20";

	public VwTp20Worker(string channelAddress)
	{
		if (int.TryParse(channelAddress, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out i_channelSetupAddress))
		{
			channelSetupAddress = channelAddress;
			return;
		}
		throw new ArgumentException("Wrong channel address");
	}

	private async Task<(bool, string)> OpenChannelUsingLoopAsync(string dataToSendAfterOpening, bool replaceQueue, bool removeResponseMarker)
	{
		int delay_for_D7 = 5000;
		string command = channelSetupAddress + "C000100003011";
		string recieve_address = (i_channelSetupAddress + 512).ToString("X3");
		string text = "ATCRA" + recieve_address;
		string[] beforeCommands = new string[4] { elmprotocolParams, elmProtocol, openChannelATST, text };
		string text2 = "ATSP" + App.OBDReader.CurrentProtocolNumber.ToString("X1");
		string[] afterCommands = new string[3] { text2, "ATSTDEF", "ATAR" };
		OBDRequest open_channel_request = new OBDRequest(command, "200", beforeCommands, afterCommands, Repeat: false, null)
		{
			DoNotDecode = true,
			ELMFormat = ELMFormat.VwTp20
		};
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		bool open_result = false;
		DataContainer<string> resultContainer = new DataContainer<string>("");
		string command2 = "A00F8AFF32FF";
		SemaphoreSlim dataSemaphore = null;
		OBDRequest get_channel_parameters_request = new OBDRequest(command2, "", new string[1] { "ATST18" }, afterCommands, Repeat: false, null)
		{
			DoNotDecode = true,
			ELMFormat = ELMFormat.VwTp20
		};
		get_channel_parameters_request.ResponseReceived += (OBDRequest oBDRequest, string channel_parameters_data) =>
		{
			try
			{
				if (channel_parameters_data == null || channel_parameters_data.Contains("NO DATA") || channel_parameters_data.Contains("ERROR") || channel_parameters_data.Contains("RESET") || channel_parameters_data == "ELMFAILTP20")
				{
					semaphore.Release();
				}
				else
				{
					string[] array = OBDDataReader.FilterHexAndNewLineOnly(channel_parameters_data).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length == 0)
					{
						semaphore.Release();
					}
					else
					{
						string text3 = array.FirstOrDefault((string text5) => text5.IndexOf("A1") == 3);
						if (text3 == null)
						{
							semaphore.Release();
						}
						else
						{
							byte[] array2 = BitHelpers.ConvertHexToBytesX(text3.Substring(3));
							channelParametersMaxBlockSize = array2[1];
							channelParametersT1 = array2[2];
							channelParametersT2 = array2[3];
							channelParametersT3 = array2[4];
							channelParametersT4 = array2[5];
							sendCounter = 0;
							lastChannelKeepAliveTime = App.OBDReader.stopwatch.Elapsed;
							App.OBDReader.ClearPendingAfterCommands();
							open_result = true;
							if (!string.IsNullOrEmpty(dataToSendAfterOpening))
							{
								(OBDRequest, SemaphoreSlim, DataContainer<string>) tuple = BuildRequestForData(dataToSendAfterOpening, removeResponseMarker);
								OBDRequest item2 = tuple.Item1;
								dataSemaphore = tuple.Item2;
								resultContainer = tuple.Item3;
								int num = VWTPECU.ConvertCanTimingToMsec((byte)channelParametersT3) / 4 + 6;
								if (SharedSettings.Current.ShowExperimental)
								{
									num += num / 2;
								}
								string text4 = "ATST" + num.ToString("X2");
								item2.BeforeCommands = new string[1] { text4 };
								if (replaceQueue)
								{
									App.OBDReader.ClearPendingAfterCommands();
									App.OBDReader.ReplaceQueue(new OBDRequest[1] { item2 });
								}
								else
								{
									App.OBDReader.AddRequestToQueue(item2);
								}
							}
							semaphore.Release();
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (semaphore.CurrentCount == 0)
				{
					semaphore.Release();
				}
			}
		};
		open_channel_request.ResponseReceived += (OBDRequest oBDRequest, string data) =>
		{
			try
			{
				if (data == null || data.Contains("NO DATA") || data.Contains("ERROR") || data.Contains("RESET") || data == "ELMFAILTP20")
				{
					App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2 == get_channel_parameters_request);
					semaphore.Release();
				}
				else
				{
					string[] array = OBDDataReader.FilterHexAndNewLineOnly(data).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length == 0)
					{
						App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2 == get_channel_parameters_request);
						semaphore.Release();
					}
					else
					{
						string text3 = array.Where((string text8) => text8.Length == 17 && text8.StartsWith(recieve_address)).LastOrDefault();
						if (text3 == null)
						{
							App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2 == get_channel_parameters_request);
							semaphore.Release();
						}
						else
						{
							string text4 = text3.Substring(3);
							string text5 = text4.Substring(2, 2);
							if (text5 == "D7" && delay_for_D7 < 30000)
							{
								App.OBDReader.DebugWriteSync($"\r\n[{App.OBDReader.stopwatch.Elapsed.TotalSeconds}]\r\n");
								Task.Run(async () =>
								{
									await App.OBDReader.SendString("ATPC");
									await App.OBDReader.ReadData();
									await App.OBDReader.DebugWrite($"\r\n[{App.OBDReader.stopwatch.Elapsed.TotalSeconds}]\r\n");
									await Task.Delay(delay_for_D7);
									delay_for_D7 += 5000;
									await App.OBDReader.DebugWrite($"\r\n[{App.OBDReader.stopwatch.Elapsed.TotalSeconds}]\r\n");
									App.OBDReader.InsertRequestInQueue(open_channel_request);
								}).Wait();
							}
							else if (text5 == "D0")
							{
								string text6 = string.Concat(new ReadOnlySpan<char>(text4[7]), new ReadOnlySpan<char>(text4[5]), new ReadOnlySpan<char>(text4[6]));
								string header = string.Concat(new ReadOnlySpan<char>(text4[11]), new ReadOnlySpan<char>(text4[8]), new ReadOnlySpan<char>(text4[9]));
								channelDataListenToCANId = text6;
								channelDataSendToCANId = header;
								string text7 = "ATCRA" + channelDataListenToCANId;
								string[] beforeCommands2 = new string[2] { "ATST32", text7 };
								get_channel_parameters_request.BeforeCommands = beforeCommands2;
								get_channel_parameters_request.Header = header;
								App.OBDReader.ClearPendingAfterCommands();
							}
							else
							{
								App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2 == get_channel_parameters_request);
								semaphore.Release();
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		};
		semaphore = new SemaphoreSlim(0, 1);
		App.OBDReader.ReplaceQueue(new OBDRequest[2] { open_channel_request, get_channel_parameters_request });
		await semaphore.WaitAsync();
		string item = "";
		if (dataSemaphore != null)
		{
			await dataSemaphore.WaitAsync();
			item = resultContainer.Value;
		}
		return (open_result, item);
	}

	private bool IsChannelAlive()
	{
		if (lastChannelKeepAliveTime == TimeSpan.Zero)
		{
			return false;
		}
		if ((App.OBDReader.stopwatch.Elapsed - lastChannelKeepAliveTime).TotalSeconds < 1.0)
		{
			return true;
		}
		return false;
	}

	public async Task CloseChannel(bool replaceQueue)
	{
		if (IsChannelAlive())
		{
			_ = "ATCRA" + channelDataListenToCANId;
			string[] beforeCommands = new string[1] { elmProtocol };
			string text = "ATSP" + App.OBDReader.CurrentProtocolNumber.ToString("X1");
			string[] afterCommands = new string[3] { text, "ATSTDEF", "ATAR" };
			sendCounter.ToString("X1");
			OBDRequest oBDRequest = new OBDRequest("A80", channelDataSendToCANId, beforeCommands, afterCommands, Repeat: false, null)
			{
				ELMFormat = ELMFormat.VwTp20,
				DoNotDecode = true
			};
			SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
			oBDRequest.ResponseReceived += (OBDRequest request2, string data) =>
			{
				semaphore.Release();
			};
			if (replaceQueue)
			{
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
			}
			else
			{
				App.OBDReader.AddRequestToQueue(oBDRequest);
			}
			await semaphore.WaitAsync();
		}
	}

	public async Task<(bool, string)> SendAndReadDataUsingRequestLoop(string data, bool replaceQueue, bool removeResponseMarker)
	{
		if (!IsChannelAlive())
		{
			var (flag, item) = await OpenChannelUsingLoopAsync(data, replaceQueue, removeResponseMarker);
			if (flag)
			{
				return (true, item);
			}
			return (flag, "");
		}
		(OBDRequest, SemaphoreSlim, DataContainer<string>) tuple2 = BuildRequestForData(data, removeResponseMarker);
		OBDRequest item2 = tuple2.Item1;
		SemaphoreSlim item3 = tuple2.Item2;
		DataContainer<string> resultContainer = tuple2.Item3;
		item2.BeforeCommands = new string[0];
		if (replaceQueue)
		{
			App.OBDReader.ReplaceQueue(new OBDRequest[1] { item2 });
		}
		else
		{
			App.OBDReader.AddRequestToQueue(item2);
		}
		await item3.WaitAsync();
		return (true, resultContainer.Value);
	}

	private (OBDRequest, SemaphoreSlim, DataContainer<string>) BuildRequestForData(string data, bool removeResponseMarker)
	{
		string text = "ATST" + (channelParametersT3 / 4 + 2).ToString("X2");
		string text2 = "ATCRA" + channelDataListenToCANId;
		string[] beforeCommands = new string[4] { elmprotocolParams, elmProtocol, text, text2 };
		string text3 = "ATSP" + App.OBDReader.CurrentProtocolNumber.ToString("X1");
		string[] afterCommands = new string[3] { text3, "ATSTDEF", "ATAR" };
		string text4 = sendCounter.ToString("X1");
		string text5 = (data.Length / 2).ToString("X4");
		string command = "1" + text4 + text5 + data;
		string result_hex = "";
		DataContainer<string> resultContainer = new DataContainer<string>("");
		sendCounter++;
		OBDRequest request = new OBDRequest(command, channelDataSendToCANId, beforeCommands, afterCommands, Repeat: false, null)
		{
			DoNotDecode = true,
			ELMFormat = ELMFormat.VwTp20
		};
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		StringBuilder result_data = new StringBuilder();
		int data_length = 0;
		string response_marker = OBDRequest.GetResponseMarkerFromCommand(data);
		request.ResponseReceived += async (OBDRequest oBDRequest, string response_data) =>
		{
			bool skip_finally = false;
			try
			{
				if (response_data != null && !response_data.Contains("NO DATA") && !response_data.Contains("ERROR") && !response_data.Contains("RESET") && !(response_data == "ELMFAILTP20"))
				{
					_ = oBDRequest.Command;
					string[] source = OBDDataReader.FilterHexAndNewLineOnly(response_data).Split(new char[2] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
					List<string> response_lines_data = (from text9 in source
						where text9.StartsWith(channelDataListenToCANId)
						select text9.Substring(3)).ToList();
					int first_line_idx = response_lines_data.FindIndex((string text9) => text9.IndexOf(response_marker) == 6);
					for (int i2 = 0; i2 < response_lines_data.Count; i2++)
					{
						string text6 = response_lines_data[i2];
						switch (text6[0])
						{
						case '9':
							if (i2 == response_lines_data.Count - 1)
							{
								Task.Run(async () =>
								{
									await App.OBDReader.SendString("A3");
									string text9 = await App.OBDReader.ReadData();
									if (text9 != null && text9.Contains("A1"))
									{
										lastChannelKeepAliveTime = App.OBDReader.stopwatch.Elapsed;
									}
									if (request.Payload != "VWTPREPEAT")
									{
										request.Payload = "VWTPREPEAT";
										App.OBDReader.InsertRequestInQueue(request);
										skip_finally = true;
									}
								}).Wait();
								return;
							}
							break;
						case '0':
						case '1':
						case '2':
						case '3':
							if (i2 == first_line_idx)
							{
								result_data.Append(text6.Substring(6));
								string text7 = text6.Substring(2, 2);
								string text8 = text6.Substring(4, 2);
								data_length = int.Parse(text7, NumberStyles.HexNumber) * 256 + int.Parse(text8, NumberStyles.HexNumber);
							}
							else
							{
								result_data.Append(text6.Substring(2));
							}
							if (text6.StartsWith('1'))
							{
								int num = int.Parse(text6[1].ToString(), NumberStyles.HexNumber);
								string ack = "B" + ((num + 1) & 0xF).ToString("X1") + "0";
								Task.Run(async () =>
								{
									await App.OBDReader.SendString(ack);
									await App.OBDReader.ReadData();
								}).Wait();
							}
							else if (text6.StartsWith('0'))
							{
								int num2 = int.Parse(text6[1].ToString(), NumberStyles.HexNumber);
								string ack2 = "B" + ((num2 + 1) & 0xF).ToString("X1");
								string new_data_portion = "";
								Task.Run(async () =>
								{
									await App.OBDReader.SendString(ack2);
									new_data_portion = await App.OBDReader.ReadData();
								}).Wait();
								List<string> list = (from text9 in OBDDataReader.FilterHexAndNewLineOnly(response_data).Split(new char[2] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
									where text9.StartsWith(channelDataListenToCANId)
									select text9).ToList();
								if (list != null)
								{
									response_lines_data.AddRange(list);
								}
							}
							if ((text6.StartsWith('1') || text6.StartsWith('3')) && (App.OBDReader.stopwatch.Elapsed - lastChannelKeepAliveTime).TotalSeconds > 0.7)
							{
								Task.Run(async () =>
								{
									await App.OBDReader.SendString("A3");
									await App.OBDReader.ReadData();
								}).Wait();
								lastChannelKeepAliveTime = App.OBDReader.stopwatch.Elapsed;
							}
							break;
						case 'A':
						{
							string data2 = "A1" + channelParametersMaxBlockSize.ToString("X2") + channelParametersT1.ToString("X2") + channelParametersT2.ToString("X2") + channelParametersT3.ToString("X2") + channelParametersT4.ToString("X2") + "0";
							await App.OBDReader.SendString(data2);
							await App.OBDReader.ReadData();
							break;
						}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (!skip_finally)
				{
					result_hex = result_data.ToString();
					if (data_length < result_hex.Length / 2)
					{
						result_hex = result_hex.Substring(0, data_length * 2);
					}
					if (removeResponseMarker && result_hex.StartsWith(response_marker))
					{
						result_hex = result_hex.Substring(response_marker.Length);
					}
					resultContainer.Value = result_hex;
					if (semaphore.CurrentCount == 0)
					{
						semaphore.Release();
					}
				}
			}
		};
		return (request, semaphore, resultContainer);
	}
}
