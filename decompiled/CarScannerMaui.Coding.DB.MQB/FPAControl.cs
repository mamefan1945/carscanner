using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;

namespace CarScannerMaui.Coding.DB.MQB;

public class FPAControl : INotifyPropertyChanged
{
	private static Lazy<string[]> controlValues = new Lazy<string[]>(() =>
	{
		string[] array = new string[256];
		for (int num = 0; num < array.Length; num++)
		{
			string text = "";
			text = num switch
			{
				0 => "not set", 
				1 => "Comfort", 
				2 => "Normal", 
				3 => "Sport", 
				4 => "Off - road", 
				5 => "Eco", 
				6 => "Race", 
				7 => "Individual", 
				8 => "Config 8", 
				9 => "Config 9", 
				10 => "Config 10", 
				11 => "Config 11", 
				12 => "Config 12", 
				_ => "Config " + num, 
			};
			array[num] = text;
		}
		return array;
	});

	private bool _SaveOnRestart;

	private int _Value;

	public string[] ControlValues => controlValues.Value;

	public bool SaveOnRestart
	{
		get
		{
			return _SaveOnRestart;
		}
		set
		{
			_SaveOnRestart = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SaveOnRestart"));
		}
	}

	public byte ControlType { get; private set; }

	public string Title => ControlType switch
	{
		0 => "not set", 
		1 => "Engine", 
		2 => "Start - stop system", 
		3 => "Gearbox", 
		4 => "Rear differential Lock", 
		5 => "Steering", 
		6 => "Progressive Steering", 
		7 => "DCC", 
		8 => "Airco", 
		9 => "ACC", 
		10 => "Interior Engine Sound", 
		11 => "Motorway Light", 
		12 => "Background Lighting", 
		13 => "Air suspension", 
		14 => "Automatic Belt pre - tensioning", 
		15 => "Seat Bolster Setting", 
		16 => "Route Option", 
		17 => "Navigation", 
		18 => "DSG Coasting", 
		19 => "Eco tips", 
		20 => "Exterior engine sound", 
		21 => "Front differential lock", 
		22 => "Center differential lock", 
		23 => "Four - wheel drive", 
		24 => "Electronic torque vectoring(Audi - Text)", 
		25 => "Anti - slip regulation", 
		26 => "Headlight control", 
		27 => "Rear spoiler", 
		28 => "ESC System", 
		29 => "Rear Axle Steering", 
		30 => "Adaptive body roll compens", 
		31 => "Road recognitiion", 
		32 => "Hybrid drive", 
		33 => "Drive", 
		34 => "Chassis", 
		35 => "Exhaust valves", 
		36 => "Engine Sound", 
		37 => "Passenger Compartment", 
		38 => "Driver's seat", 
		39 => "Tyre pressure monitoring syst.", 
		40 => "Lane Assist", 
		41 => "Aggregatelagerung(Audi - Text)", 
		42 => "Magnetic ride(Audi-Text)", 
		43 => "Sport Select chassis", 
		44 => "Hill Descent Assist", 
		45 => "Hill Hold Assist", 
		46 => "Parking assist", 
		47 => "Instrument cluster", 
		48 => "Infotainment system", 
		49 => "Eco driving tips", 
		50 => "Speed adjustment", 
		51 => "Electronic engine sound", 
		52 => "Nothing displays, just Engine", 
		53 => "Nothing displays, just Engine", 
		54 => "ESC System", 
		55 => "Nothing displays", 
		76 => "Freilauf_DefaultON", 
		_ => "Unknown [" + Value.ToString("X2") + "]", 
	};

	public int Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public static List<FPAControl> GetControlsForProfile(byte[] data)
	{
		List<FPAControl> list = new List<FPAControl>(30);
		MemoryStream memoryStream = new MemoryStream(data);
		memoryStream.Seek(1229L, SeekOrigin.Begin);
		for (int num = 0; num < 30; num++)
		{
			list.Add(new FPAControl((byte)memoryStream.ReadByte()));
		}
		return list;
	}

	public static List<FPAControl> GetControlsForSavingAfterRestart(byte[] data)
	{
		List<FPAControl> list = new List<FPAControl>(30);
		MemoryStream memoryStream = new MemoryStream(data);
		memoryStream.Seek(2539L, SeekOrigin.Begin);
		for (int num = 0; num < 30; num++)
		{
			list.Add(new FPAControl((byte)memoryStream.ReadByte()));
		}
		memoryStream.Seek(722L, SeekOrigin.Begin);
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			int num3 = memoryStream.ReadByte();
			int num4 = memoryStream.ReadByte();
			list[num2].Value = num4 * 256 + num3;
			if (list[num2].Value == 65279)
			{
				list[num2].SaveOnRestart = true;
			}
			else
			{
				list[num2].SaveOnRestart = false;
			}
		}
		return list;
	}

	public byte[] GetSaveOnRestartBytes()
	{
		if (!SaveOnRestart)
		{
			byte b2 = (byte)(Value / 256);
			byte b3 = (byte)(Value % 256);
			return new byte[2] { b3, b2 };
		}
		return new byte[2] { 255, 254 };
	}

	public override string ToString()
	{
		return Title + " = " + Value.ToString("X2");
	}

	private FPAControl(byte b)
	{
		ControlType = b;
	}
}
