using System.ComponentModel;
using System.IO;
using System.Text;

namespace CarScannerMaui.Coding.DB.MQB;

public class RKDSTireset : INotifyPropertyChanged
{
	private string _Name = "";

	private double _FrontPartial = 25.5;

	private double _FrontFull = 25.5;

	private double _FrontComfort = 25.5;

	private double _RearPartial = 25.5;

	private double _RearFull = 25.5;

	private double _RearComfort = 25.5;

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			if (_Name != value)
			{
				_Name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public double FrontPartial
	{
		get
		{
			return _FrontPartial;
		}
		set
		{
			if (_FrontPartial != value)
			{
				_FrontPartial = value;
				OnPropertyChanged("FrontPartial");
			}
		}
	}

	public double FrontFull
	{
		get
		{
			return _FrontFull;
		}
		set
		{
			if (_FrontFull != value)
			{
				_FrontFull = value;
				OnPropertyChanged("FrontFull");
			}
		}
	}

	public double FrontComfort
	{
		get
		{
			return _FrontComfort;
		}
		set
		{
			if (_FrontComfort != value)
			{
				_FrontComfort = value;
				OnPropertyChanged("FrontComfort");
			}
		}
	}

	public double RearPartial
	{
		get
		{
			return _RearPartial;
		}
		set
		{
			if (_RearPartial != value)
			{
				_RearPartial = value;
				OnPropertyChanged("RearPartial");
			}
		}
	}

	public double RearFull
	{
		get
		{
			return _RearFull;
		}
		set
		{
			if (_RearFull != value)
			{
				_RearFull = value;
				OnPropertyChanged("RearFull");
			}
		}
	}

	public double RearComfort
	{
		get
		{
			return _RearComfort;
		}
		set
		{
			if (_RearComfort != value)
			{
				_RearComfort = value;
				OnPropertyChanged("RearComfort");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	private byte PressureToByte(double pressure)
	{
		return (byte)(int)(pressure * 10.0);
	}

	public byte[] GetBytes(string ECUName)
	{
		MemoryStream memoryStream = new MemoryStream();
		for (int i = 0; i < 61; i++)
		{
			memoryStream.WriteByte(0);
		}
		if (Name.Length > 60)
		{
			Name = Name.Substring(0, 60);
		}
		byte[] bytes = Encoding.ASCII.GetBytes(Name);
		memoryStream.WriteByte((byte)bytes.Length);
		memoryStream.Write(bytes, 0, bytes.Length);
		int num = 61 - bytes.Length;
		for (int j = 0; j < num; j++)
		{
			memoryStream.WriteByte(0);
		}
		if (ECUName == "3AA907273H")
		{
			memoryStream.WriteByte(PressureToByte(FrontPartial));
			memoryStream.WriteByte(PressureToByte(FrontFull));
			memoryStream.WriteByte(PressureToByte(FrontComfort));
			memoryStream.WriteByte(PressureToByte(RearPartial));
			memoryStream.WriteByte(PressureToByte(RearFull));
			memoryStream.WriteByte(PressureToByte(RearComfort));
		}
		else
		{
			memoryStream.WriteByte(PressureToByte(FrontFull));
			memoryStream.WriteByte(PressureToByte(FrontPartial));
			memoryStream.WriteByte(PressureToByte(FrontComfort));
			memoryStream.WriteByte(PressureToByte(RearFull));
			memoryStream.WriteByte(PressureToByte(RearPartial));
			memoryStream.WriteByte(PressureToByte(RearComfort));
		}
		for (int k = 0; k < 6; k++)
		{
			if (k == 0 && ECUName == "5Q0907273B")
			{
				memoryStream.WriteByte(byte.MaxValue);
			}
			else
			{
				memoryStream.WriteByte(0);
			}
		}
		return memoryStream.ToArray();
	}
}
