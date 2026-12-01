using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.OBD2;

internal class CANFrame
{
	public enum CANFrameTypes
	{
		SingleFrame,
		MultiFrameFirstFrame,
		MultiFrameContinuation,
		FlowControl,
		Other,
		Error
	}

	private string RawHexData;

	public string Header { get; set; }

	public byte[] Data { get; set; }

	public int ExpectedLength { get; set; }

	public string ExtendedAddress { get; set; } = "";

	public bool HasExtendedAddress { get; set; }

	public CANFrameTypes Type { get; set; }

	public ELMFormat CANFormat { get; set; }

	public CANFrame(string data_line, ELMFormat CANFormat, bool has_extended_address = false)
	{
		data_line = OBDDataReader.FilterHexAndNewLineOnly(data_line);
		RawHexData = data_line;
		if (data_line.Length < 7)
		{
			Type = CANFrameTypes.Error;
			return;
		}
		if (CANFormat == ELMFormat.CAN11bit)
		{
			Header = data_line.Substring(0, 3);
		}
		else
		{
			Header = data_line.Substring(0, 8);
		}
		string text = data_line.Substring(Header.Length);
		HasExtendedAddress = has_extended_address;
		if (has_extended_address)
		{
			ExtendedAddress = text.Substring(0, 2);
			text = text.Substring(2);
		}
		switch (text[0])
		{
		case '0':
		{
			Type = CANFrameTypes.SingleFrame;
			byte[] array2 = BitHelpers.ConvertHexToBytesX(text);
			ExpectedLength = array2[0];
			if (array2.Length > ExpectedLength + 1)
			{
				Data = new byte[ExpectedLength];
				Array.Copy(array2, 1, Data, 0, ExpectedLength);
			}
			else
			{
				Data = new byte[array2.Length - 1];
				Array.Copy(array2, 1, Data, 0, array2.Length - 1);
			}
			break;
		}
		case '1':
		{
			Type = CANFrameTypes.MultiFrameFirstFrame;
			byte[] array = BitHelpers.ConvertHexToBytesX(text);
			ExpectedLength = (array[0] & 0xF) * 256 + array[1];
			Data = new byte[array.Length - 2];
			Array.Copy(array, 2, Data, 0, array.Length - 2);
			break;
		}
		case '2':
			Type = CANFrameTypes.MultiFrameContinuation;
			Type = CANFrameTypes.MultiFrameContinuation;
			Data = BitHelpers.ConvertHexToBytesX(text.Substring(2));
			ExpectedLength = Data.Length;
			break;
		case '3':
			Type = CANFrameTypes.FlowControl;
			Data = BitHelpers.ConvertHexToBytesX(text);
			ExpectedLength = 3;
			break;
		default:
			Type = CANFrameTypes.Other;
			Data = BitHelpers.ConvertHexToBytesX(text);
			ExpectedLength = Data.Length;
			break;
		}
	}

	public override string ToString()
	{
		return RawHexData;
	}
}
