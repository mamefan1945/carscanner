using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

internal class MQB_LightConfiguration : INotifyPropertyChanged
{
	public enum LightControl
	{
		Always,
		IfBootIsClosed
	}

	public enum DimmingDirection
	{
		Maximize,
		Minimize
	}

	private MQB_LampType _LampType;

	public MQB_LightFunction _FunctionA;

	public MQB_LightFunction _FunctionB;

	private int _DimmwertAB;

	private LightControl _LightControlAB;

	public MQB_LightFunction _FunctionC;

	public MQB_LightFunction _FunctionD;

	private int _DimmwertCD;

	private DimmingDirection _DimmingDirectionCD;

	public MQB_LightFunction _FunctionE;

	public MQB_LightFunction _FunctionF;

	private int _DimmwertEF;

	private DimmingDirection _DimmingDirectionEF;

	public MQB_LightFunction _FunctionG;

	public MQB_LightFunction _FunctionH;

	private int _DimmwertGH;

	private DimmingDirection _DimmingDirectionGH;

	private byte[] OriginalData = new byte[16];

	public static string[] LightControlList => new string[2]
	{
		Translate.GetString("coding_LightAlways"),
		Translate.GetString("coding_IfBootIsClosed")
	};

	public static string[] DimmingDirectionList => new string[2]
	{
		Translate.GetString("coding_Maximize"),
		Translate.GetString("coding_Minimize")
	};

	public string Title { get; set; }

	public string Description { get; set; }

	public MQB_LampType LampType
	{
		get
		{
			return _LampType;
		}
		set
		{
			_LampType = value;
			OnPropertyChanged("LampType");
		}
	}

	public MQB_LightFunction FunctionA
	{
		get
		{
			return _FunctionA;
		}
		set
		{
			_FunctionA = value;
			OnPropertyChanged("FunctionA");
		}
	}

	public MQB_LightFunction FunctionB
	{
		get
		{
			return _FunctionB;
		}
		set
		{
			_FunctionB = value;
			OnPropertyChanged("FunctionB");
		}
	}

	public int DimmwertAB
	{
		get
		{
			return _DimmwertAB;
		}
		set
		{
			if (value > 127)
			{
				value = 127;
			}
			if (value < 0)
			{
				value = 0;
			}
			_DimmwertAB = value;
			OnPropertyChanged("DimmwertAB");
		}
	}

	public LightControl LightControlAB
	{
		get
		{
			return _LightControlAB;
		}
		set
		{
			_LightControlAB = value;
			OnPropertyChanged("LightControlAB");
		}
	}

	public MQB_LightFunction FunctionC
	{
		get
		{
			return _FunctionC;
		}
		set
		{
			_FunctionC = value;
			OnPropertyChanged("FunctionC");
		}
	}

	public MQB_LightFunction FunctionD
	{
		get
		{
			return _FunctionD;
		}
		set
		{
			_FunctionD = value;
			OnPropertyChanged("FunctionD");
		}
	}

	public int DimmwertCD
	{
		get
		{
			return _DimmwertCD;
		}
		set
		{
			if (value > 127)
			{
				value = 127;
			}
			if (value < 0)
			{
				value = 0;
			}
			_DimmwertCD = value;
			OnPropertyChanged("DimmwertCD");
		}
	}

	public DimmingDirection DimmingDirectionCD
	{
		get
		{
			return _DimmingDirectionCD;
		}
		set
		{
			_DimmingDirectionCD = value;
			OnPropertyChanged("DimmingDirectionCD");
		}
	}

	public MQB_LightFunction FunctionE
	{
		get
		{
			return _FunctionE;
		}
		set
		{
			_FunctionE = value;
			OnPropertyChanged("FunctionE");
		}
	}

	public MQB_LightFunction FunctionF
	{
		get
		{
			return _FunctionF;
		}
		set
		{
			_FunctionF = value;
			OnPropertyChanged("FunctionF");
		}
	}

	public int DimmwertEF
	{
		get
		{
			return _DimmwertEF;
		}
		set
		{
			if (value > 127)
			{
				value = 127;
			}
			if (value < 0)
			{
				value = 0;
			}
			_DimmwertEF = value;
			OnPropertyChanged("DimmwertEF");
		}
	}

	public DimmingDirection DimmingDirectionEF
	{
		get
		{
			return _DimmingDirectionEF;
		}
		set
		{
			_DimmingDirectionEF = value;
			OnPropertyChanged("DimmingDirectionCD");
		}
	}

	public MQB_LightFunction FunctionG
	{
		get
		{
			return _FunctionG;
		}
		set
		{
			_FunctionG = value;
			OnPropertyChanged("FunctionG");
		}
	}

	public MQB_LightFunction FunctionH
	{
		get
		{
			return _FunctionH;
		}
		set
		{
			_FunctionH = value;
			OnPropertyChanged("FunctionH");
		}
	}

	public int DimmwertGH
	{
		get
		{
			return _DimmwertGH;
		}
		set
		{
			if (value > 127)
			{
				value = 127;
			}
			if (value < 0)
			{
				value = 0;
			}
			_DimmwertGH = value;
			OnPropertyChanged("DimmwertGH");
		}
	}

	public DimmingDirection DimmingDirectionGH
	{
		get
		{
			return _DimmingDirectionGH;
		}
		set
		{
			_DimmingDirectionGH = value;
			OnPropertyChanged("DimmingDirectionGH");
		}
	}

	public byte LampenDefectBitPosition { get; set; }

	public byte FehlerortMittleresByteDTC_DFCC { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	[JsonConstructor]
	public MQB_LightConfiguration()
	{
	}

	public MQB_LightConfiguration(byte[] data)
		: this()
	{
		LoadFromData(data);
	}

	public MQB_LightConfiguration(string hex_data)
		: this()
	{
		LoadFromData(hex_data);
	}

	protected void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public void LoadFromData(string hex_data)
	{
		byte[] data = BitHelpers.ConvertHexToBytesX(hex_data);
		LoadFromData(data);
	}

	public void LoadFromData(byte[] data)
	{
		LampType = MQB_LampType.FromValue(data[0]);
		LampenDefectBitPosition = data[1];
		FehlerortMittleresByteDTC_DFCC = data[3];
		FunctionA = MQB_LightFunction.FromValue(data[4]);
		FunctionB = MQB_LightFunction.FromValue(data[5]);
		if (BitHelpers.GetBit_0_7(data[6], 7))
		{
			LightControlAB = LightControl.IfBootIsClosed;
		}
		else
		{
			LightControlAB = LightControl.Always;
		}
		DimmwertAB = data[6] & 0x7F;
		FunctionC = MQB_LightFunction.FromValue(data[7]);
		FunctionD = MQB_LightFunction.FromValue(data[8]);
		if (BitHelpers.GetBit_0_7(data[9], 7))
		{
			DimmingDirectionCD = DimmingDirection.Minimize;
		}
		else
		{
			DimmingDirectionCD = DimmingDirection.Maximize;
		}
		DimmwertCD = data[9] & 0x7F;
		FunctionE = MQB_LightFunction.FromValue(data[10]);
		FunctionF = MQB_LightFunction.FromValue(data[11]);
		if (BitHelpers.GetBit_0_7(data[12], 7))
		{
			DimmingDirectionEF = DimmingDirection.Minimize;
		}
		else
		{
			DimmingDirectionEF = DimmingDirection.Maximize;
		}
		DimmwertEF = data[12] & 0x7F;
		FunctionG = MQB_LightFunction.FromValue(data[13]);
		FunctionH = MQB_LightFunction.FromValue(data[14]);
		if (BitHelpers.GetBit_0_7(data[15], 7))
		{
			DimmingDirectionGH = DimmingDirection.Minimize;
		}
		else
		{
			DimmingDirectionGH = DimmingDirection.Maximize;
		}
		DimmwertGH = data[15] & 0x7F;
		OriginalData = data;
	}

	public byte[] ApplyToData(byte[] data)
	{
		try
		{
			if (data == null)
			{
				return null;
			}
			byte[] array = new byte[data.Length];
			Array.Copy(data, array, data.Length);
			array[0] = LampType.GetByteValue();
			array[1] = LampenDefectBitPosition;
			array[3] = FehlerortMittleresByteDTC_DFCC;
			array[4] = FunctionA.ApplyValueToByte(array[4]);
			array[5] = FunctionB.ApplyValueToByte(array[5]);
			array[6] = BitHelpers.SetBit((byte)DimmwertAB, 7, LightControlAB != LightControl.Always);
			array[7] = FunctionC.ApplyValueToByte(array[7]);
			array[8] = FunctionD.ApplyValueToByte(array[8]);
			array[9] = BitHelpers.SetBit((byte)DimmwertCD, 7, DimmingDirectionCD != DimmingDirection.Maximize);
			array[10] = FunctionE.ApplyValueToByte(array[10]);
			array[11] = FunctionF.ApplyValueToByte(array[11]);
			array[12] = BitHelpers.SetBit((byte)DimmwertEF, 7, DimmingDirectionEF != DimmingDirection.Maximize);
			array[13] = FunctionG.ApplyValueToByte(array[13]);
			array[14] = FunctionH.ApplyValueToByte(array[14]);
			array[15] = BitHelpers.SetBit((byte)DimmwertGH, 7, DimmingDirectionGH != DimmingDirection.Maximize);
			return array;
		}
		catch (NullReferenceException)
		{
			return data;
		}
	}

	public byte[] ApplyToData()
	{
		return ApplyToData(OriginalData);
	}

	public static string GetTextDifference(string address, string oldData, string newData)
	{
		byte[] oldData2 = BitHelpers.ConvertHexToBytesX(oldData);
		byte[] newData2 = BitHelpers.ConvertHexToBytesX(newData);
		return GetTextDifference(address, oldData2, newData2);
	}

	public static string GetTextDifference(string address, byte[] oldData, byte[] newData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = "";
		switch (SharedSettings.Current.CodingLastPlatformSelected)
		{
		case "PQ26NEWRAPID2020":
		case "PQ26":
		case "FABIANJ":
		{
			MQB_LightConfigurationCoding mQB_LightConfigurationCoding2 = MQB_LightConfigurationCoding.GetLightConfigurationPQ26().FirstOrDefault((MQB_LightConfigurationCoding mQB_LightConfigurationCoding3) => mQB_LightConfigurationCoding3.Address == address);
			if (mQB_LightConfigurationCoding2 != null)
			{
				value = mQB_LightConfigurationCoding2.Name;
			}
			break;
		}
		case "MQB":
		{
			MQB_LightConfigurationCoding mQB_LightConfigurationCoding = MQB_LightConfigurationCoding.GetLightConfigurationMQB().FirstOrDefault((MQB_LightConfigurationCoding mQB_LightConfigurationCoding3) => mQB_LightConfigurationCoding3.Address == address);
			if (mQB_LightConfigurationCoding != null)
			{
				value = mQB_LightConfigurationCoding.Name;
			}
			break;
		}
		}
		stringBuilder.AppendLine(value);
		MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(oldData);
		MQB_LightConfiguration obj = new MQB_LightConfiguration(newData);
		string[] source = new string[16]
		{
			"FunctionA", "FunctionB", "DimmwertAB", "LightControlAB", "FunctionC", "FunctionD", "DimmwertCD", "DimmingDirectionCD", "FunctionE", "FunctionF",
			"DimmwertEF", "DimmingDirectionEF", "FunctionG", "FunctionH", "DimmwertGH", "DimmingDirectionGH"
		};
		Type t2 = mQB_LightConfiguration.GetType();
		PropertyInfo[] array = source.Select((string name) => t2.GetProperty(name)).ToArray();
		foreach (PropertyInfo propertyInfo in array)
		{
			object value2 = propertyInfo.GetValue(mQB_LightConfiguration);
			object value3 = propertyInfo.GetValue(obj);
			switch (propertyInfo.Name)
			{
			case "FunctionA":
			case "FunctionB":
			case "FunctionC":
			case "FunctionD":
			case "FunctionE":
			case "FunctionF":
			case "FunctionG":
			case "FunctionH":
			{
				MQB_LightFunction mQB_LightFunction = (MQB_LightFunction)value2;
				MQB_LightFunction mQB_LightFunction2 = (MQB_LightFunction)value3;
				if (mQB_LightFunction.Value != mQB_LightFunction2.Value)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
					handler.AppendFormatted(propertyInfo.Name);
					handler.AppendLiteral(": ");
					handler.AppendFormatted(mQB_LightFunction.Title);
					handler.AppendLiteral(" -> ");
					handler.AppendFormatted(mQB_LightFunction2.Title);
					stringBuilder6.AppendLine(ref handler);
				}
				break;
			}
			case "DimmwertAB":
			case "DimmwertCD":
			case "DimmwertEF":
			case "DimmwertGH":
			{
				int num2 = (int)value2;
				int num3 = (int)value3;
				if (num2 != num3)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
					handler.AppendFormatted(propertyInfo.Name);
					handler.AppendLiteral(": ");
					handler.AppendFormatted(num2);
					handler.AppendLiteral(" -> ");
					handler.AppendFormatted(num3);
					stringBuilder4.AppendLine(ref handler);
				}
				break;
			}
			case "LightControlAB":
			{
				LightControl lightControl = (LightControl)value2;
				LightControl lightControl2 = (LightControl)value3;
				if (lightControl != lightControl2)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
					handler.AppendFormatted(propertyInfo.Name);
					handler.AppendLiteral(": ");
					handler.AppendFormatted(lightControl);
					handler.AppendLiteral(" -> ");
					handler.AppendFormatted(lightControl2);
					stringBuilder5.AppendLine(ref handler);
				}
				break;
			}
			case "DimmingDirectionCD":
			case "DimmingDirectionEF":
			case "DimmingDirectionGH":
			{
				DimmingDirection dimmingDirection = (DimmingDirection)value2;
				DimmingDirection dimmingDirection2 = (DimmingDirection)value3;
				if (dimmingDirection != dimmingDirection2)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
					handler.AppendFormatted(propertyInfo.Name);
					handler.AppendLiteral(": ");
					handler.AppendFormatted(dimmingDirection);
					handler.AppendLiteral(" -> ");
					handler.AppendFormatted(dimmingDirection2);
					stringBuilder3.AppendLine(ref handler);
				}
				break;
			}
			}
		}
		return stringBuilder.ToString();
	}
}
