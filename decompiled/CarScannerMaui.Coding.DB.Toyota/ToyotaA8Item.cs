using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.Toyota;

internal class ToyotaA8Item : IDataPreprocessor
{
	public enum ItemTypes
	{
		ReadA801,
		WriteA803
	}

	public string CanIdHex { get; set; } = "";

	public string ExtendedAddress { get; set; } = "";

	public string IdHex { get; set; }

	public byte Id { get; set; }

	public int Length { get; set; }

	public string MaskHex { get; set; }

	public byte[] Mask { get; set; }

	public ItemTypes Type { get; set; }

	public ToyotaA8Item(string a8command, string canID, string extAddress, byte[] data)
	{
		try
		{
			if (a8command == "A803")
			{
				Type = ItemTypes.WriteA803;
			}
			else
			{
				Type = ItemTypes.ReadA801;
			}
			CanIdHex = canID;
			ExtendedAddress = extAddress;
			Id = data[0];
			Length = data[1];
			Mask = new byte[Length];
			Array.Copy(data, 2, Mask, 0, Mask.Length);
			MaskHex = BitHelpers.ByteArrayToHexString(Mask);
			IdHex = Id.ToString("X2");
		}
		catch (Exception)
		{
			throw new ArgumentException("Wrong data for Toyota A8 item");
		}
	}

	public byte[] ProcessData(byte[] input)
	{
		List<byte> list = new List<byte>(Mask.Length);
		int num = 0;
		for (int num2 = 0; num2 < Mask.Length; num2++)
		{
			if (Mask[num2] == 0)
			{
				list.Add(0);
				continue;
			}
			if (num < input.Length)
			{
				list.Add(input[num]);
			}
			else
			{
				list.Add(Mask[num2]);
			}
			num++;
		}
		return list.ToArray();
	}

	public bool CheckIfCodingIsSupported(CustomizableCodingTemplate coding)
	{
		try
		{
			if (Mask.All((byte b2) => b2 == 0))
			{
				return false;
			}
			byte[] maskBytesWithoutZero = Mask.Where((byte b2) => b2 != 0).ToArray();
			if (coding.ValueType == AdaptationValueTypes.InputHexDataType)
			{
				return true;
			}
			if (coding.ValueType == AdaptationValueTypes.ToyotaTPMSSensor)
			{
				return true;
			}
			if (coding.ValueType == AdaptationValueTypes.TPMS)
			{
				return true;
			}
			if (coding.ValueType == AdaptationValueTypes.InputValueType || coding.ValueType == AdaptationValueTypes.InputTextType)
			{
				if (coding.StartByteId < maskBytesWithoutZero.Length && coding.StartByteId + coding.DataLength <= maskBytesWithoutZero.Length)
				{
					return true;
				}
				return false;
			}
			if (coding.ValueType == AdaptationValueTypes.OptionType)
			{
				return coding.Options.All((MQBAdaptationOption opt) =>
				{
					if (opt.Value.StartsWith("BIT:") || opt.Value.StartsWith("BITS:"))
					{
						if (GetBitsFromOptionBitValue(opt.Value).All((KeyValuePair<int, int> pair) => BitHelpers.GetBit_0_7(maskBytesWithoutZero[pair.Key], pair.Value)))
						{
							return true;
						}
						return false;
					}
					byte[] array = BitHelpers.ConvertHexToBytesX(opt.Value);
					byte[] array2 = new byte[array.Length];
					Array.Copy(maskBytesWithoutZero, coding.StartByteId, array2, 0, array2.Length);
					for (int num = 0; num < array2.Length; num++)
					{
						if (!ByteValidForMask(array[num], array2[num]))
						{
							return false;
						}
					}
					return true;
				});
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private bool ByteValidForMask(int b, int mask)
	{
		if ((b & mask) == b)
		{
			return true;
		}
		return false;
	}

	private IEnumerable<KeyValuePair<int, int>> GetBitsFromOptionBitValue(string value)
	{
		return value.Substring(value.IndexOf(':') + 1).Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries).Select((string text) =>
		{
			string[] array = text.Split(new char[2] { ':', '=' }, StringSplitOptions.RemoveEmptyEntries);
			int key = int.Parse(array[0], CultureInfo.InvariantCulture);
			int value2 = int.Parse(array[1], CultureInfo.InvariantCulture);
			return new KeyValuePair<int, int>(key, value2);
		});
	}
}
