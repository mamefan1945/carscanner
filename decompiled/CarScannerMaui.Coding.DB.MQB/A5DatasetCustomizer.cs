using System;
using System.ComponentModel;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.MQB;

internal class A5DatasetCustomizer : INotifyPropertyChanged
{
	public enum CameraVersions
	{
		Unknown,
		H,
		L,
		F,
		G,
		S,
		M
	}

	public CameraVersions CameraVersion;

	private byte[] originalData;

	private int TJAAddress;

	private int LaneAssistTimerAddress;

	private int LaneAssistXorResultAddress;

	private int LaneAssistXor;

	private int LaneAssistStartSpeedAddress;

	private int LaneAssistStartSpeedXorAddress;

	private int LaneAssistStartSpeedXor;

	private int LightAssistOnAddress1;

	private int LightAssistOnAddress2;

	private int LightAssistOffAddress;

	private bool _LaneAssistTimerConfigurationAvailable;

	private bool _TJAConfigurationAvailable;

	private bool _TJA;

	private int _LaneAssistTimer;

	private bool _LaneAssistStartSpeedConfigurationAvailable;

	private int _LaneAssistStartSpeed;

	private bool _LightAssistSpeedConfigurationAvailable;

	private int _LightAssistOnSpeed;

	private int _LightAssistOffSpeed;

	public bool LaneAssistTimerConfigurationAvailable
	{
		get
		{
			return _LaneAssistTimerConfigurationAvailable;
		}
		private set
		{
			_LaneAssistTimerConfigurationAvailable = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LaneAssistTimerConfigurationAvailable"));
		}
	}

	public bool TJAConfigurationAvailable
	{
		get
		{
			return _TJAConfigurationAvailable;
		}
		private set
		{
			_TJAConfigurationAvailable = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TJAConfigurationAvailable"));
		}
	}

	public bool TJA
	{
		get
		{
			return _TJA;
		}
		set
		{
			_TJA = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TJA"));
		}
	}

	public int LaneAssistTimer
	{
		get
		{
			return _LaneAssistTimer;
		}
		set
		{
			if (value != -2)
			{
				if (value >= 0 || value <= 65535)
				{
					_LaneAssistTimer = value;
				}
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LaneAssistTimer"));
			}
		}
	}

	public bool LaneAssistStartSpeedConfigurationAvailable
	{
		get
		{
			return _LaneAssistStartSpeedConfigurationAvailable;
		}
		private set
		{
			_LaneAssistStartSpeedConfigurationAvailable = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LaneAssistStartSpeedConfigurationAvailable"));
		}
	}

	public int LaneAssistStartSpeed
	{
		get
		{
			return _LaneAssistStartSpeed;
		}
		set
		{
			if (value >= 0 || value <= 65535)
			{
				_LaneAssistStartSpeed = value;
			}
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LaneAssistStartSpeed"));
		}
	}

	public bool LightAssistSpeedConfigurationAvailable
	{
		get
		{
			return _LightAssistSpeedConfigurationAvailable;
		}
		private set
		{
			_LightAssistSpeedConfigurationAvailable = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LightAssistSpeedConfigurationAvailable"));
		}
	}

	public int LightAssistOnSpeed
	{
		get
		{
			return _LightAssistOnSpeed;
		}
		set
		{
			if (value > 255)
			{
				value = 255;
			}
			if (value < 0)
			{
				value = 0;
			}
			if (value >= 0 || value <= 255)
			{
				_LightAssistOnSpeed = value;
			}
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LightAssistOnSpeed"));
		}
	}

	public int LightAssistOffSpeed
	{
		get
		{
			return _LightAssistOffSpeed;
		}
		set
		{
			if (value > 255)
			{
				value = 255;
			}
			if (value < 0)
			{
				value = 0;
			}
			if (value >= 0 || value <= 255)
			{
				_LightAssistOffSpeed = value;
			}
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LightAssistOffSpeed"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public A5DatasetCustomizer()
	{
	}

	public A5DatasetCustomizer(string hex, CameraVersions hwVersion)
	{
		Load(hex, hwVersion);
	}

	public void Load(byte[] data, CameraVersions cameraVersion)
	{
		originalData = data.ToArray();
		CameraVersion = cameraVersion;
		switch (cameraVersion)
		{
		case CameraVersions.H:
			LaneAssistTimerAddress = 13084;
			LaneAssistXorResultAddress = 13744;
			TJAAddress = 13748;
			LaneAssistTimerConfigurationAvailable = true;
			TJAConfigurationAvailable = true;
			if (SharedSettings.Current.ShowExperimental)
			{
				LaneAssistStartSpeedConfigurationAvailable = true;
				LaneAssistStartSpeedAddress = 13176;
				LaneAssistXorResultAddress = 13882;
				LightAssistSpeedConfigurationAvailable = true;
				LightAssistOnAddress1 = 3834;
				LightAssistOnAddress2 = 3922;
				LightAssistOffAddress = 3836;
			}
			break;
		case CameraVersions.L:
			LaneAssistTimerAddress = 13220;
			LaneAssistXorResultAddress = 13880;
			TJAAddress = 13884;
			LaneAssistTimerConfigurationAvailable = true;
			TJAConfigurationAvailable = true;
			if (SharedSettings.Current.ShowExperimental)
			{
				LaneAssistStartSpeedConfigurationAvailable = true;
				LaneAssistStartSpeedAddress = 13312;
				LaneAssistStartSpeedXorAddress = 13882;
				LightAssistSpeedConfigurationAvailable = true;
				LightAssistOnAddress1 = 3830;
				LightAssistOnAddress2 = 3918;
				LightAssistOffAddress = 3832;
			}
			break;
		case CameraVersions.F:
			LaneAssistTimerAddress = 13204;
			LaneAssistXorResultAddress = 13864;
			TJAAddress = 13868;
			LaneAssistTimerConfigurationAvailable = true;
			TJAConfigurationAvailable = true;
			LaneAssistStartSpeedConfigurationAvailable = false;
			LightAssistSpeedConfigurationAvailable = false;
			break;
		case CameraVersions.G:
			TJAAddress = 13744;
			TJAConfigurationAvailable = true;
			LaneAssistTimerConfigurationAvailable = false;
			LaneAssistStartSpeedConfigurationAvailable = false;
			LightAssistSpeedConfigurationAvailable = false;
			break;
		case CameraVersions.S:
			LaneAssistTimerConfigurationAvailable = true;
			LaneAssistTimerAddress = 13770;
			LaneAssistXorResultAddress = 13090;
			TJAConfigurationAvailable = true;
			TJAAddress = 13886;
			LaneAssistStartSpeedConfigurationAvailable = false;
			LightAssistSpeedConfigurationAvailable = false;
			break;
		case CameraVersions.M:
			TJAAddress = 13884;
			TJAConfigurationAvailable = true;
			LaneAssistTimerConfigurationAvailable = false;
			LaneAssistStartSpeedConfigurationAvailable = false;
			LightAssistSpeedConfigurationAvailable = false;
			if (SharedSettings.Current.ShowExperimental)
			{
				LaneAssistTimerConfigurationAvailable = true;
				LaneAssistTimerAddress = 13770;
				LaneAssistXorResultAddress = 13090;
			}
			break;
		}
		if (LaneAssistTimerConfigurationAvailable)
		{
			if (cameraVersion == CameraVersions.S || cameraVersion == CameraVersions.M)
			{
				byte[] array = new byte[4]
				{
					originalData[LaneAssistTimerAddress],
					originalData[LaneAssistTimerAddress + 1],
					originalData[LaneAssistTimerAddress + 2],
					originalData[LaneAssistTimerAddress + 3]
				};
				if (!BitConverter.IsLittleEndian)
				{
					Array.Reverse(array);
				}
				float num = BitConverter.ToSingle(array, 0);
				LaneAssistTimer = (int)num;
				array = new byte[4]
				{
					originalData[LaneAssistTimerAddress],
					originalData[LaneAssistTimerAddress + 1],
					originalData[LaneAssistTimerAddress + 2],
					originalData[LaneAssistTimerAddress + 3]
				};
				byte[] array2 = new byte[4]
				{
					originalData[LaneAssistXorResultAddress],
					originalData[LaneAssistXorResultAddress + 1],
					originalData[LaneAssistXorResultAddress + 2],
					originalData[LaneAssistXorResultAddress + 3]
				};
				int num2 = array[0] * 256 * 256 * 256 + array[1] * 256 * 256 + array[2] * 256 + array[3];
				int num3 = array2[0] * 256 * 256 * 256 + array2[1] * 256 * 256 + array2[2] * 256 + array2[3];
				LaneAssistXor = num2 ^ num3;
			}
			else
			{
				LaneAssistTimer = originalData[LaneAssistTimerAddress + 1] * 256 + originalData[LaneAssistTimerAddress];
				int num4 = originalData[LaneAssistTimerAddress] * 256 + originalData[LaneAssistTimerAddress + 1];
				int num5 = originalData[LaneAssistXorResultAddress] * 256 + originalData[LaneAssistXorResultAddress + 1];
				LaneAssistXor = num4 ^ num5;
			}
		}
		if (LaneAssistStartSpeedConfigurationAvailable)
		{
			byte[] array3 = new byte[4]
			{
				originalData[LaneAssistStartSpeedAddress],
				originalData[LaneAssistStartSpeedAddress + 1],
				originalData[LaneAssistStartSpeedAddress + 2],
				originalData[LaneAssistStartSpeedAddress + 3]
			};
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array3);
			}
			float num6 = BitConverter.ToSingle(array3, 0);
			LaneAssistStartSpeed = (int)num6;
			array3 = new byte[4]
			{
				originalData[LaneAssistStartSpeedAddress],
				originalData[LaneAssistStartSpeedAddress + 1],
				originalData[LaneAssistStartSpeedAddress + 2],
				originalData[LaneAssistStartSpeedAddress + 3]
			};
			byte[] array4 = new byte[2]
			{
				originalData[LaneAssistStartSpeedXorAddress],
				originalData[LaneAssistStartSpeedXorAddress + 1]
			};
			int num7 = array3[2] * 256 + array3[3];
			int num8 = array4[0] * 256 + array4[1];
			LaneAssistStartSpeedXor = num7 ^ num8;
		}
		if (LightAssistSpeedConfigurationAvailable)
		{
			LightAssistOnSpeed = originalData[LightAssistOnAddress1];
			LightAssistOffSpeed = originalData[LightAssistOffAddress];
		}
		if (TJAConfigurationAvailable)
		{
			if (originalData[TJAAddress] == 1)
			{
				TJA = true;
			}
			else
			{
				TJA = false;
			}
		}
	}

	public void Load(string hex, CameraVersions hwVersion)
	{
		originalData = BitHelpers.ConvertHexToBytesX(hex);
		Load(originalData, hwVersion);
	}

	public byte[] Build()
	{
		byte[] array = new byte[originalData.Length - 4];
		Array.Copy(originalData, array, array.Length);
		if (TJAConfigurationAvailable)
		{
			if (TJA)
			{
				array[TJAAddress] = 1;
			}
			else
			{
				array[TJAAddress] = 0;
			}
		}
		if (LaneAssistTimerConfigurationAvailable)
		{
			if (CameraVersion == CameraVersions.S)
			{
				byte[] bytes = BitConverter.GetBytes((float)LaneAssistTimer);
				if (!BitConverter.IsLittleEndian)
				{
					Array.Reverse(bytes);
				}
				Array.Copy(bytes, 0, array, LaneAssistTimerAddress, bytes.Length);
				byte[] bytes2 = BitConverter.GetBytes((bytes[0] * 256 * 256 * 256 + bytes[1] * 256 * 256 + bytes[2] * 256 + bytes[3]) ^ LaneAssistXor);
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(bytes2);
				}
				Array.Copy(bytes2, 0, array, LaneAssistXorResultAddress, bytes2.Length);
			}
			else
			{
				int num = (LaneAssistTimer >> 8) & 0xFF;
				int num2 = LaneAssistTimer & 0xFF;
				array[LaneAssistTimerAddress] = (byte)num2;
				array[LaneAssistTimerAddress + 1] = (byte)num;
				int num3 = (num2 * 256 + num) ^ LaneAssistXor;
				array[LaneAssistXorResultAddress] = (byte)((num3 >> 8) & 0xFF);
				array[LaneAssistXorResultAddress + 1] = (byte)(num3 & 0xFF);
			}
		}
		if (LaneAssistStartSpeedConfigurationAvailable)
		{
			byte[] bytes3 = BitConverter.GetBytes((float)LaneAssistStartSpeed);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes3);
			}
			Array.Copy(bytes3, 0, array, LaneAssistStartSpeedAddress, bytes3.Length);
			int num4 = (bytes3[2] * 256 + bytes3[3]) ^ LaneAssistStartSpeedXor;
			byte b = (byte)((num4 >> 8) & 0xFF);
			byte b2 = (byte)(num4 & 0xFF);
			byte[] array2 = new byte[2] { b, b2 };
			Array.Copy(array2, 0, array, LaneAssistStartSpeedXorAddress, array2.Length);
		}
		if (LightAssistSpeedConfigurationAvailable)
		{
			array[LightAssistOnAddress1] = (byte)(LightAssistOnSpeed & 0xFF);
			array[LightAssistOnAddress2] = (byte)(LightAssistOnSpeed & 0xFF);
			array[LightAssistOffAddress] = (byte)(LightAssistOffSpeed & 0xFF);
		}
		byte[] array3 = Crc32.Calculate(array);
		Array.Reverse(array3);
		return array.Concat(array3).ToArray();
	}

	public bool Test()
	{
		byte[] array = Build();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != originalData[i])
			{
				return false;
			}
		}
		return true;
	}
}
