using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding;

internal class MQBAlternativeContainer : INotifyPropertyChanged
{
	private string _Password = "";

	private int _DataLength = 1;

	private double _Multiplier = 1.0;

	private bool _ReversedByteSet;

	private double _Offset;

	private int _StartByteId;

	private bool _IsSigned;

	protected bool InputType { get; set; }

	public string Address { get; set; }

	public string Password
	{
		get
		{
			return _Password;
		}
		set
		{
			_Password = value;
			OnPropertyChanged("Password");
		}
	}

	public Func<byte[], string, MQBAlternativeCoding, byte[]> ChangeDataDelegate { get; set; }

	public Func<byte[], MQBAlternativeCoding, string> GetCurrentStateDelegate { get; set; }

	public int DataLength
	{
		get
		{
			return _DataLength;
		}
		set
		{
			_DataLength = value;
			OnPropertyChanged("DataLength");
		}
	}

	public double Multiplier
	{
		get
		{
			return _Multiplier;
		}
		set
		{
			_Multiplier = value;
			OnPropertyChanged("Multiplier");
		}
	}

	public bool ReversedByteSet
	{
		get
		{
			return _ReversedByteSet;
		}
		set
		{
			_ReversedByteSet = value;
			OnPropertyChanged("ReversedByteSet");
		}
	}

	public double Offset
	{
		get
		{
			return _Offset;
		}
		set
		{
			_Offset = value;
			OnPropertyChanged("Offset");
		}
	}

	public int StartByteId
	{
		get
		{
			return _StartByteId;
		}
		set
		{
			_StartByteId = value;
			OnPropertyChanged("StartByteId");
		}
	}

	public bool IsSigned
	{
		get
		{
			return _IsSigned;
		}
		set
		{
			_IsSigned = value;
			OnPropertyChanged("IsSigned");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public MQBAlternativeContainer(string Address, string Password, Func<byte[], string, MQBAlternativeCoding, byte[]> ChangeDataDelegate, Func<byte[], MQBAlternativeCoding, string> GetCurrentStateDelegate)
	{
		this.Address = Address;
		this.Password = Password;
		this.ChangeDataDelegate = ChangeDataDelegate;
		this.GetCurrentStateDelegate = GetCurrentStateDelegate;
		if (this.GetCurrentStateDelegate == null)
		{
			this.GetCurrentStateDelegate = DefaultGetStateDelegate;
		}
	}

	public MQBAlternativeContainer(string Address, Func<byte[], string, MQBAlternativeCoding, byte[]> ChangeDataDelegate, Func<byte[], MQBAlternativeCoding, string> GetCurrentStateDelegate)
	{
		this.Address = Address;
		this.ChangeDataDelegate = ChangeDataDelegate;
		this.GetCurrentStateDelegate = GetCurrentStateDelegate;
		if (this.GetCurrentStateDelegate == null)
		{
			this.GetCurrentStateDelegate = DefaultGetStateDelegate;
		}
	}

	protected string DefaultGetStateDelegate(byte[] data, MQBAlternativeCoding coding)
	{
		if (coding.IsMIB3() && coding.RequestHeader == "773" && string.IsNullOrEmpty(coding.Password) && string.IsNullOrEmpty(Password))
		{
			Password = "20103";
			coding.Password = "20103";
		}
		foreach (MQBAdaptationOption option in coding.Options)
		{
			if (ArrayHelpers.ArrayEquals(ChangeDataDelegate(data, option.Value, coding), data))
			{
				return option.Title;
			}
		}
		return MQBAdaptationTemplate.DisableOption.Title;
	}

	protected string GetCurrentStateForInputValue(byte[] data, MQBAlternativeCoding coding)
	{
		return ConvertRawDataToInputValue(data);
	}

	protected byte[] ChangeDataForInputValue(byte[] data, string value, MQBAlternativeCoding coding)
	{
		byte[] array = ConvertInputValueToByteArray(value);
		if (array.Length == 0)
		{
			throw new ArgumentException("wrong format", "value");
		}
		byte[] array2 = new byte[data.Length];
		try
		{
			Array.Copy(data, 0, array2, 0, array2.Length);
			Array.Copy(array, 0, array2, StartByteId, DataLength);
			return array2;
		}
		catch (Exception)
		{
			throw new ArgumentException("wrong format", "data");
		}
	}

	public virtual async Task<bool> CheckIsSupported(string requestHeader, string responseHeader, MQBAlternativeCoding coding)
	{
		Tuple<byte[], CodingRequestResult> tuple = await new MQBAdaptationTemplate
		{
			Address = Address,
			RequestHeader = requestHeader,
			ResponseHeader = responseHeader,
			Password = "",
			ValueType = AdaptationValueTypes.InputHexDataType
		}.GetCurrentStateRawData("");
		if (tuple.Item2 == CodingRequestResult.Success && tuple.Item1 != null && tuple.Item1.Length != 0)
		{
			return true;
		}
		return false;
	}

	public MQBAlternativeContainer(string Address, string Password, int StartByteId, int DataLength, double Multiplier, double Offset, bool IsSigned = false, bool ReversedByteSet = false)
	{
		this.Password = Password;
		this.Address = Address;
		this.DataLength = DataLength;
		this.StartByteId = StartByteId;
		this.Multiplier = Multiplier;
		this.Offset = Offset;
		this.IsSigned = IsSigned;
		this.ReversedByteSet = ReversedByteSet;
		InputType = true;
		GetCurrentStateDelegate = GetCurrentStateForInputValue;
		ChangeDataDelegate = ChangeDataForInputValue;
	}

	protected byte[] ConvertInputValueToByteArray(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return new byte[0];
		}
		if (double.TryParse(input.Trim().Replace(" ", "").Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result))
		{
			byte[] bytes = BitConverter.GetBytes((int)((result - Offset) / Multiplier));
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			if (DataLength == 4)
			{
				return bytes;
			}
			byte[] array = new byte[DataLength];
			Array.Copy(bytes, 4 - DataLength, array, 0, array.Length);
			return array;
		}
		return new byte[0];
	}

	protected string ConvertRawDataToInputValue(byte[] data)
	{
		if (data.Length < StartByteId + DataLength)
		{
			return MQBAdaptationTemplate.UNSUPPORTED_TITLE;
		}
		double num = double.NaN;
		int num2 = DataLength;
		if (num2 == 0)
		{
			num2 = data.Length - StartByteId;
		}
		if (num2 > 4)
		{
			num2 = 4;
		}
		if (IsSigned)
		{
			switch (num2)
			{
			case 1:
				num = (sbyte)data[StartByteId];
				break;
			case 2:
				num = (short)(data[StartByteId] * 256 + data[StartByteId + 1]);
				break;
			case 3:
				num = (sbyte)data[StartByteId] * 65536 + data[StartByteId + 1] * 256 + data[StartByteId + 2];
				break;
			case 4:
			{
				int startByteId = StartByteId;
				num = (data[startByteId++] << 24) | (data[startByteId++] << 16) | (data[startByteId++] << 8) | data[startByteId++];
				break;
			}
			}
		}
		else
		{
			switch (num2)
			{
			case 1:
				num = (int)data[StartByteId];
				break;
			case 2:
				num = data[StartByteId] * 256 + data[StartByteId + 1];
				break;
			case 3:
				num = data[StartByteId] * 65536 + data[StartByteId + 1] * 256 + data[StartByteId + 2];
				break;
			case 4:
			{
				byte[] array = new byte[4];
				Array.Copy(data, StartByteId, array, 0, 4);
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(array);
				}
				num = BitConverter.ToUInt32(array, 0);
				break;
			}
			default:
				num = data[StartByteId] * 256 * 256 * 256 + data[StartByteId + 1] * 256 * 256 + data[StartByteId + 2] * 256 + data[StartByteId + 3];
				break;
			}
		}
		num *= Multiplier;
		return (num + Offset).ToString("0.####");
	}
}
