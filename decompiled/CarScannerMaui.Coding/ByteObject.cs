using System;
using System.ComponentModel;
using System.Globalization;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding;

internal class ByteObject : INotifyPropertyChanged
{
	private byte _B;

	private int _ByteIdx;

	public byte B
	{
		get
		{
			return _B;
		}
		set
		{
			_B = value;
			OnPropertyChanged("Hex");
			OnPropertyChanged("Bin");
			OnPropertyChanged("Bit0");
			OnPropertyChanged("Bit1");
			OnPropertyChanged("Bit2");
			OnPropertyChanged("Bit3");
			OnPropertyChanged("Bit4");
			OnPropertyChanged("Bit5");
			OnPropertyChanged("Bit6");
			OnPropertyChanged("Bit7");
		}
	}

	public bool Bit0
	{
		get
		{
			return BitHelpers.GetBit_0_7(B, 0);
		}
		set
		{
			B = BitHelpers.SetBit(B, 0, value);
		}
	}

	public bool Bit1
	{
		get
		{
			return BitHelpers.GetBit_0_7(B, 1);
		}
		set
		{
			B = BitHelpers.SetBit(B, 1, value);
		}
	}

	public bool Bit2
	{
		get
		{
			return BitHelpers.GetBit_0_7(B, 2);
		}
		set
		{
			B = BitHelpers.SetBit(B, 2, value);
		}
	}

	public bool Bit3
	{
		get
		{
			return BitHelpers.GetBit_0_7(B, 3);
		}
		set
		{
			B = BitHelpers.SetBit(B, 3, value);
		}
	}

	public bool Bit4
	{
		get
		{
			return BitHelpers.GetBit_0_7(B, 4);
		}
		set
		{
			B = BitHelpers.SetBit(B, 4, value);
		}
	}

	public bool Bit5
	{
		get
		{
			return BitHelpers.GetBit_0_7(B, 5);
		}
		set
		{
			B = BitHelpers.SetBit(B, 5, value);
		}
	}

	public bool Bit6
	{
		get
		{
			return BitHelpers.GetBit_0_7(B, 6);
		}
		set
		{
			B = BitHelpers.SetBit(B, 6, value);
		}
	}

	public bool Bit7
	{
		get
		{
			return BitHelpers.GetBit_0_7(B, 7);
		}
		set
		{
			B = BitHelpers.SetBit(B, 7, value);
		}
	}

	public string Hex
	{
		get
		{
			return B.ToString("X2");
		}
		set
		{
			if (byte.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat, out var result))
			{
				B = result;
			}
		}
	}

	public string Bin
	{
		get
		{
			return Convert.ToString(B, 2).PadLeft(8, '0');
		}
		set
		{
			try
			{
				B = Convert.ToByte(value, 2);
			}
			catch (Exception)
			{
				B = B;
			}
		}
	}

	public int ByteIdx
	{
		get
		{
			return _ByteIdx;
		}
		set
		{
			_ByteIdx = value;
			OnPropertyChanged("ByteIdx");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public ByteObject(byte b)
	{
		B = b;
	}

	private void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
