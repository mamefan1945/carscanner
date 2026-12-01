using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;
using ECUSIM2000v2.Primitives;

namespace CarScannerMaui.OBD2.VWTP20;

internal class VWTPECU
{
	public enum ECUState
	{
		Disconnected,
		WaitingForIncomingConnection,
		ConnectedWaitingForData,
		ConnectedWaitingForAck,
		ConnectedWaitingForConnectionTest
	}

	private IVWTPManager Manager;

	public int TimeoutForReceiveT1 = 200;

	public int TimeoutBetweenConsecutiveFramesT3 = 10;

	public int PassiveConnectionTestTimeout = 1050;

	private const int TIME_K = 1;

	private long WaitingForConnectionTimestampMs;

	private long LastTimeActiveConnectionTestTimeout;

	private int _BlockSize = 15;

	private CANFrameRaw ConnectionParametersFrame;

	private ECUState _CurrentState;

	private int _PacketCounter;

	private List<byte> dataResult = new List<byte>();

	private static List<CANFrameRaw> emptyFrameList = new List<CANFrameRaw>(0);

	private static List<string> epmtyStringList = new List<string>(0);

	public string RequestHeader { get; set; } = "";

	public string ResponseHeader { get; set; } = "";

	public int BlockSize
	{
		get
		{
			return _BlockSize;
		}
		set
		{
			if (_BlockSize != value)
			{
				_BlockSize = value;
			}
		}
	}

	private Stopwatch sw => App.OBDReader.stopwatch;

	public ECUState CurrentState
	{
		get
		{
			switch (_CurrentState)
			{
			case ECUState.WaitingForIncomingConnection:
				if (sw.ElapsedMilliseconds - WaitingForConnectionTimestampMs < TimeoutForReceiveT1 * 2)
				{
					return ECUState.WaitingForIncomingConnection;
				}
				return ECUState.Disconnected;
			case ECUState.ConnectedWaitingForData:
			case ECUState.ConnectedWaitingForAck:
				if (sw.ElapsedMilliseconds - LastTimeActiveConnectionTestTimeout <= SharedSettings.Current.VWTP_ActiveConnectionTestTimeout)
				{
					return _CurrentState;
				}
				if (sw.ElapsedMilliseconds - LastTimeActiveConnectionTestTimeout <= SharedSettings.Current.VWTP_ActiveConnectionTestTimeout + PassiveConnectionTestTimeout)
				{
					return ECUState.ConnectedWaitingForConnectionTest;
				}
				return ECUState.Disconnected;
			default:
				return ECUState.Disconnected;
			}
		}
		set
		{
			switch (value)
			{
			case ECUState.WaitingForIncomingConnection:
				WaitingForConnectionTimestampMs = sw.ElapsedMilliseconds;
				break;
			case ECUState.ConnectedWaitingForData:
				if (_CurrentState == ECUState.WaitingForIncomingConnection)
				{
					LastTimeActiveConnectionTestTimeout = sw.ElapsedMilliseconds;
					PacketCounter = 0;
				}
				break;
			case ECUState.Disconnected:
				LastTimeActiveConnectionTestTimeout = 0L;
				PacketCounter = 0;
				break;
			}
			_CurrentState = value;
		}
	}

	private int PacketCounter
	{
		get
		{
			return _PacketCounter;
		}
		set
		{
			if (value > 15)
			{
				_PacketCounter = 0;
			}
			else
			{
				_PacketCounter = value;
			}
		}
	}

	public string Unit { get; private set; }

	public VWTPECU(string unit, IVWTPManager manager)
	{
		Unit = unit;
		Manager = manager;
	}

	public async ValueTask<string> SendCommand(string cmd)
	{
		if (CurrentState == ECUState.Disconnected)
		{
			if (!(await ChannelSetup()))
			{
				return "NO DATA";
			}
			CurrentState = ECUState.WaitingForIncomingConnection;
		}
		if (App.OBDReader.ELMStatus.Header != RequestHeader)
		{
			await App.OBDReader.SendString("ATSH" + RequestHeader);
			await App.OBDReader.ReadData();
			App.OBDReader.SetELM327_LastSentHeader(RequestHeader);
		}
		if (App.OBDReader.ELMStatus.ATST != SharedSettings.Current.GetATST())
		{
			await App.OBDReader.SendString("ATST" + SharedSettings.Current.GetATST());
			await App.OBDReader.ReadData();
		}
		if (CurrentState == ECUState.WaitingForIncomingConnection && !(await OpenConnection()))
		{
			CurrentState = ECUState.Disconnected;
			return "NO DATA";
		}
		if (CurrentState == ECUState.ConnectedWaitingForConnectionTest && await SendConnectionTest())
		{
			LastTimeActiveConnectionTestTimeout = App.OBDReader.stopwatch.ElapsedMilliseconds;
			_CurrentState = ECUState.ConnectedWaitingForData;
		}
		byte[] dataBytes = null;
		if (CurrentState == ECUState.ConnectedWaitingForData)
		{
			await SendConnectionConfirmationIfNeeded();
			dataBytes = await SendRequest(cmd);
			await SendConnectionConfirmationIfNeeded();
		}
		if (dataBytes == null || dataBytes.Length == 0)
		{
			return "NO DATA";
		}
		return BitHelpers.ByteArrayToHexString(dataBytes);
	}

	private async Task<bool> ChannelSetup()
	{
		if (App.OBDReader.ELMStatus.Protocol != 6)
		{
			await App.OBDReader.SendString("ATSP6");
			await App.OBDReader.ReadData();
		}
		if (App.OBDReader.ELMStatus.Header != "200")
		{
			await App.OBDReader.SendString("ATSH200");
			await App.OBDReader.ReadData();
			App.OBDReader.SetELM327_LastSentHeader("200");
		}
		if (App.OBDReader.ELMStatus.ATST != SharedSettings.Current.VWTP_ChannelSetupATST)
		{
			await App.OBDReader.SendString("ATST0A");
			await App.OBDReader.ReadData();
		}
		ResponseHeader = Manager.GetFreeCRAChannel().ToString("X3");
		string data = Unit + "C00010" + ResponseHeader.Substring(1) + "0" + ResponseHeader.Substring(0, 1) + "011";
		await App.OBDReader.SendString(data);
		List<CANFrameRaw> list = ELMResponseToCANFrames(await App.OBDReader.ReadData());
		if (list.Count == 0)
		{
			return false;
		}
		CANFrameRaw cANFrameRaw = list.FirstOrDefault((CANFrameRaw cANFrameRaw2) => cANFrameRaw2.Data != null && cANFrameRaw2.Data.Length == 7 && cANFrameRaw2.Data[1] == 208);
		if (cANFrameRaw == null)
		{
			if (ConnectionParametersFrame != null && list.FirstOrDefault((CANFrameRaw cANFrameRaw2) => cANFrameRaw2.Data != null && cANFrameRaw2.Data[1] == 216) != null)
			{
				await App.OBDReader.SendString(ConnectionParametersFrame.DataHex);
				LastTimeActiveConnectionTestTimeout = App.OBDReader.stopwatch.ElapsedMilliseconds;
				await App.OBDReader.ReadData();
				_CurrentState = ECUState.ConnectedWaitingForData;
				return true;
			}
			return false;
		}
		ResponseHeader = (cANFrameRaw.Data[3] * 256 + cANFrameRaw.Data[2]).ToString("X3");
		RequestHeader = (cANFrameRaw.Data[5] * 256 + cANFrameRaw.Data[4]).ToString("X3");
		return true;
	}

	private async Task<bool> OpenConnection()
	{
		string data = "A00F8AFF32FF";
		await App.OBDReader.SendString(data);
		CANFrameRaw cANFrameRaw = ELMResponseToCANFrames(await App.OBDReader.ReadData()).FirstOrDefault((CANFrameRaw cANFrameRaw2) => cANFrameRaw2.Data != null && cANFrameRaw2.Data.Length != 0 && cANFrameRaw2.Data[0] == 161);
		if (cANFrameRaw == null)
		{
			return false;
		}
		ConnectionParametersFrame = cANFrameRaw;
		BlockSize = cANFrameRaw.Data[1];
		TimeoutForReceiveT1 = ConvertCanTimingToMsec(cANFrameRaw.Data[2]);
		TimeoutBetweenConsecutiveFramesT3 = ConvertCanTimingToMsec(cANFrameRaw.Data[4]);
		CurrentState = ECUState.ConnectedWaitingForData;
		return true;
	}

	private async Task<byte[]> SendRequest(string cmd)
	{
		byte[] array = BitHelpers.ConvertHexToBytesX(cmd);
		if (array.Length <= 5)
		{
			string data = "1" + PacketCounter.ToString("X1") + array.Length.ToString("X4") + cmd;
			PacketCounter++;
			await App.OBDReader.SendString(data);
		}
		else
		{
			MemoryStream memoryStream = new MemoryStream(array);
			List<string> result = new List<string>(array.Length / 7 + 1);
			int num = 5;
			int num2 = 7;
			string item = "2" + PacketCounter.ToString("X1") + array.Length.ToString("X4") + cmd.Substring(0, num * 2);
			PacketCounter++;
			result.Add(item);
			memoryStream.Seek(num, SeekOrigin.Begin);
			while (memoryStream.Position < memoryStream.Length)
			{
				byte[] array2 = new byte[num2];
				long num3 = memoryStream.Read(array2, 0, array2.Length);
				string text = BitHelpers.ByteArrayToHexString(array2);
				text = text.Substring(0, (int)num3 * 2);
				string text2 = "2";
				if (memoryStream.Position >= memoryStream.Length)
				{
					text2 = "1";
				}
				text = text2 + PacketCounter.ToString("X1") + text;
				PacketCounter++;
				result.Add(text);
			}
			for (int num4 = 0; num4 < result.Count; num4++)
			{
				if (num4 == result.Count - 2)
				{
					await App.OBDReader.SendString(result[num4]);
					await App.OBDReader.ReadData();
				}
				else if (num4 == result.Count - 1)
				{
					await App.OBDReader.SendString(result[num4]);
				}
				else
				{
					await App.OBDReader.SendString(result[num4]);
					await App.OBDReader.ReadData();
				}
			}
		}
		List<CANFrameRaw> resultFrames = new List<CANFrameRaw>();
		while (true)
		{
			List<CANFrameRaw> frames = (from cANFrameRaw in ELMResponseToCANFrames(await App.OBDReader.ReadData())
				where cANFrameRaw.CanIdHex == ResponseHeader
				select cANFrameRaw).ToList();
			using (List<CANFrameRaw>.Enumerator enumerator = frames.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					CANFrameRaw current = enumerator.Current;
					await SendConnectionTestIfNeeded(current);
				}
			}
			if (frames.Count <= 0)
			{
				break;
			}
			resultFrames.AddRange(frames);
			CANFrameRaw lastFrame = resultFrames[frames.Count - 1];
			if (!IsAckRequiredForDataFrame(lastFrame))
			{
				break;
			}
			int num5 = (lastFrame.Data[0] & 0xF) + 1;
			if (num5 > 15)
			{
				num5 = 0;
			}
			await App.OBDReader.SendString((176 + num5).ToString("X2"));
			if (!IsEndOfMessage(lastFrame))
			{
				continue;
			}
			List<CANFrameRaw> list = ELMResponseToCANFrames(await App.OBDReader.ReadData());
			using (List<CANFrameRaw>.Enumerator enumerator = list.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					CANFrameRaw current2 = enumerator.Current;
					await SendConnectionTestIfNeeded(current2);
				}
			}
			break;
		}
		dataResult.Clear();
		foreach (CANFrameRaw item2 in resultFrames)
		{
			if (item2.Data.Length > 1 && IsDataFrameVWTP(item2))
			{
				dataResult.AddRange(item2.Data.Skip(1));
			}
		}
		return dataResult.ToArray();
	}

	private async ValueTask<bool> SendConnectionTestIfNeeded(CANFrameRaw frame)
	{
		if (ConnectionParametersFrame == null)
		{
			return false;
		}
		if (frame.DataHex == "A3")
		{
			await SendConnectionTest();
			return true;
		}
		return false;
	}

	private async Task<bool> SendConnectionTest()
	{
		if (ConnectionParametersFrame == null)
		{
			return false;
		}
		await App.OBDReader.SendString(ConnectionParametersFrame.DataHex);
		LastTimeActiveConnectionTestTimeout = App.OBDReader.stopwatch.ElapsedMilliseconds;
		await App.OBDReader.ReadData();
		return true;
	}

	private async ValueTask<bool> SendConnectionConfirmationIfNeeded()
	{
		if (CurrentState != ECUState.ConnectedWaitingForData)
		{
			return false;
		}
		if (App.OBDReader.stopwatch.ElapsedMilliseconds - LastTimeActiveConnectionTestTimeout > 600)
		{
			return await SendConnectionConfirmation();
		}
		return true;
	}

	private async ValueTask<bool> SendConnectionConfirmation()
	{
		await App.OBDReader.SendString("A3");
		List<CANFrameRaw> list = ELMResponseToCANFrames(await App.OBDReader.ReadData());
		if (list.Count > 0 && list.Any((CANFrameRaw cANFrameRaw) => cANFrameRaw.Data[0] == 161))
		{
			LastTimeActiveConnectionTestTimeout = App.OBDReader.stopwatch.ElapsedMilliseconds;
			return true;
		}
		CurrentState = ECUState.Disconnected;
		return false;
	}

	private bool IsDataFrameVWTP(CANFrameRaw frame)
	{
		if (frame == null)
		{
			return false;
		}
		if (frame.Data == null)
		{
			return false;
		}
		if (frame.Data.Length == 0)
		{
			return false;
		}
		int num = frame.Data[0] & 0xF0;
		if (num == 0 || num == 16 || num == 32 || num == 48)
		{
			return true;
		}
		return false;
	}

	private bool IsEndOfMessage(CANFrameRaw frame)
	{
		if (frame == null)
		{
			return false;
		}
		if (frame.Data == null)
		{
			return false;
		}
		if (frame.Data.Length == 0)
		{
			return false;
		}
		if ((frame.Data[0] & 0x10) == 16)
		{
			return true;
		}
		return false;
	}

	private bool IsAckRequiredForDataFrame(CANFrameRaw frame)
	{
		if (frame == null)
		{
			return false;
		}
		if (frame.Data == null)
		{
			return false;
		}
		if (frame.Data.Length == 0)
		{
			return false;
		}
		if ((frame.Data[0] & 0x20) == 32)
		{
			return false;
		}
		return true;
	}

	internal static int ConvertCanTimingToMsec(byte b)
	{
		int num = (b >> 6) & 3;
		int num2 = b & 0x3F;
		return num switch
		{
			0 => num2 / 1000, 
			1 => num2, 
			2 => num2 * 10, 
			3 => num2 * 100, 
			_ => num2, 
		};
	}

	private List<CANFrameRaw> ELMResponseToCANFrames(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return emptyFrameList;
		}
		if (data.Contains("NO DATA"))
		{
			return emptyFrameList;
		}
		string[] array = OBDDataReader.FilterHexAndNewLineOnly(data).Split(OBDDataReader.line_splitter, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return emptyFrameList;
		}
		List<CANFrameRaw> list = new List<CANFrameRaw>(array.Length);
		string[] array2 = array;
		foreach (string obj in array2)
		{
			string header = obj.Substring(0, 3);
			string text = obj.Substring(3);
			if (text.Length % 2 == 0)
			{
				CANFrameRaw item = new CANFrameRaw(header, text.Length / 2, text);
				list.Add(item);
			}
		}
		return list;
	}
}
