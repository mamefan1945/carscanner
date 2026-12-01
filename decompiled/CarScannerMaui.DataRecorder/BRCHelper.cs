using System;
using System.IO;
using System.Text;

namespace CarScannerMaui.DataRecorder;

internal class BRCHelper
{
	internal enum BRCType
	{
		V1,
		V2
	}

	internal static BRCType GetVersion(string filePath)
	{
		using FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
		return GetVersion(stream);
	}

	internal static BRCType GetVersion(Stream stream)
	{
		using BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		try
		{
			if (binaryReader.ReadString() == "CARSCANNERRECORD")
			{
				return BRCType.V2;
			}
			return BRCType.V1;
		}
		catch (Exception)
		{
			return BRCType.V1;
		}
	}
}
