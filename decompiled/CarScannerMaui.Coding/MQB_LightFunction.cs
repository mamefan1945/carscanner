using System.Collections.Generic;
using System.Globalization;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding;

internal class MQB_LightFunction : ValueItemWithTranslation
{
	private static List<MQB_LightFunction> _LightFunctionsList;

	public static List<MQB_LightFunction> LightFunctionsList
	{
		get
		{
			if (_LightFunctionsList == null)
			{
				_LightFunctionsList = PackageFileReader.DeserilzeFromEmbeddedFile<List<MQB_LightFunction>>("mqb_light_functions");
			}
			return _LightFunctionsList;
		}
	}

	public static MQB_LightFunction FromValue(string hex)
	{
		return FromValue(byte.Parse(hex, NumberStyles.HexNumber));
	}

	public static MQB_LightFunction FromValue(byte data)
	{
		data = BitHelpers.SetBit(data, 7, value: false);
		string hex_val = data.ToString("X2");
		MQB_LightFunction mQB_LightFunction = LightFunctionsList.Find((MQB_LightFunction mQB_LightFunction2) => mQB_LightFunction2.Value == hex_val);
		if (mQB_LightFunction == null)
		{
			return new MQB_LightFunction
			{
				Title = Translate.GetString("coding_StateUnknown"),
				Value = data.ToString("X2")
			};
		}
		return mQB_LightFunction;
	}

	public byte ApplyValueToByte(byte data)
	{
		return BitHelpers.SetBit(byte.Parse(Value, NumberStyles.HexNumber), 7, BitHelpers.GetBit_0_7(data, 7));
	}
}
