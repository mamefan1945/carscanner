using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace CarScannerMaui.Coding.DB.MQB;

public class FPAProfile : INotifyPropertyChanged
{
	private static Lazy<string[]> returnToValues = new Lazy<string[]>(() =>
	{
		string[] array = new string[256];
		for (int num = 0; num < array.Length; num++)
		{
			string text = "";
			array[num] = string.Concat(str3: num switch
			{
				0 => "not set", 
				1 => "Comfort", 
				2 => "Auto / Normal", 
				3 => "Dynamic / Sport", 
				4 => "Offroad", 
				5 => "Eco / Economy", 
				6 => "Race / Cupra", 
				7 => "Individual", 
				8 => "Range / PHEV 1", 
				9 => "Lift / PHEV 2", 
				10 => "Offroad Snow/ PHEV 3 / EV On", 
				11 => "Offroad individual/ PHEV 4 / Hybrid auto", 
				12 => "Offroad 4 / Hybrid hold", 
				13 => "Offroad 5 / Hybrid charge", 
				14 => "Offroad 6 / Hybrid area", 
				15 => "EV Off", 
				16 => "Second hold/ Torque Vectoring", 
				17 => "Racetrack / Hybrid Charge Off", 
				18 => "Offroad level 2 / Adaptive", 
				19 => "Offroad level 3 / Traction", 
				20 => "Offroad level 4", 
				21 => "Hybrid sport", 
				22 => "Second auto", 
				23 => "Unknown profile", 
				40 => "GTE off", 
				41 => "GTE off 2", 
				42 => "Unknown profile 2", 
				255 => "none", 
				_ => "Unknown", 
			}, str0: "[", str1: num.ToString("X2"), str2: "] ");
		}
		return array;
	});

	private byte _ReturnAfterRestart;

	public int Index { get; private set; }

	public byte Value { get; private set; }

	public string Title
	{
		get
		{
			string text = Value.ToString("X2");
			string text2 = "";
			return Value switch
			{
				0 => "not set", 
				1 => "Comfort", 
				2 => "Auto / Normal", 
				3 => "Dynamic / Sport", 
				4 => "Offroad", 
				5 => "Eco / Economy", 
				6 => "Race / Cupra", 
				7 => "Individual", 
				8 => "Range / PHEV 1", 
				9 => "Lift / PHEV 2", 
				10 => "Offroad Snow/ PHEV 3 / EV On", 
				11 => "Offroad individual/ PHEV 4 / Hybrid auto", 
				12 => "Offroad 4 / Hybrid hold", 
				13 => "Offroad 5 / Hybrid charge", 
				14 => "Offroad 6 / Hybrid area", 
				15 => "EV Off", 
				16 => "Second hold/ Torque Vectoring", 
				17 => "Racetrack / Hybrid Charge Off", 
				18 => "Offroad level 2 / Adaptive", 
				19 => "Offroad level 3 / Traction", 
				20 => "Offroad level 4", 
				21 => "Hybrid sport", 
				22 => "Second auto", 
				23 => "Unknown profile", 
				40 => "GTE off", 
				41 => "GTE off 2", 
				42 => "Unknown profile 2", 
				byte.MaxValue => "none", 
				_ => "Unknown", 
			} + " [0x" + text + "]";
		}
	}

	public string[] ReturnToValues => returnToValues.Value;

	public string IndexAndTitle => $"{Index + 1}) {Title}";

	public byte ReturnAfterRestart
	{
		get
		{
			return _ReturnAfterRestart;
		}
		set
		{
			_ReturnAfterRestart = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ReturnAfterRestart"));
		}
	}

	public List<FPAControl> Controls { get; private set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public override string ToString()
	{
		return $"[{Index}] {Title}";
	}

	public void ApplyToBytes(byte[] data)
	{
		data[825 + Index] = ReturnAfterRestart;
		int num = 869 + Index * 30;
		for (int num2 = 0; num2 < Controls.Count; num2++)
		{
			data[num + num2] = (byte)Controls[num2].Value;
		}
	}

	public FPAProfile(int idx, byte[] data)
	{
		Index = idx;
		Value = data[813 + idx];
		ReturnAfterRestart = data[825 + idx];
		Controls = FPAControl.GetControlsForProfile(data);
		int count = 869 + idx * 30;
		byte[] array = data.Skip(count).Take(30).ToArray();
		for (int num = 0; num < 30; num++)
		{
			Controls[num].Value = array[num];
		}
	}
}
