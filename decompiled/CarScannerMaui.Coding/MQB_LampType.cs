using System.Collections.Generic;
using System.Globalization;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding;

internal class MQB_LampType : ValueItemWithTranslation
{
	private static List<MQB_LampType> _LampTypesList;

	public static List<MQB_LampType> LampTypesList
	{
		get
		{
			if (_LampTypesList == null)
			{
				_LampTypesList = PackageFileReader.DeserilzeFromEmbeddedFile<List<MQB_LampType>>("mqb_light_types");
			}
			return _LampTypesList;
		}
	}

	public static MQB_LampType FromValue(string hex)
	{
		return FromValue(byte.Parse(hex, NumberStyles.HexNumber));
	}

	public static MQB_LampType FromValue(byte data)
	{
		string hex_val = data.ToString("X2");
		MQB_LampType mQB_LampType = LampTypesList.Find((MQB_LampType mQB_LampType2) => mQB_LampType2.Value == hex_val);
		if (mQB_LampType == null)
		{
			return new MQB_LampType
			{
				Title = Translate.GetString("coding_StateUnknown"),
				Value = data.ToString("X2")
			};
		}
		return mQB_LampType;
	}

	public byte GetByteValue()
	{
		return byte.Parse(Value, NumberStyles.HexNumber);
	}
}
