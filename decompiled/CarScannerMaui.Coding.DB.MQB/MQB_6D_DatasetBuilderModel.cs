using System;
using System.ComponentModel;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MQB_6D_DatasetBuilderModel : INotifyPropertyChanged
{
	private byte[] originalData = new byte[116];

	private byte[] longCoding = new byte[2];

	private string unitId = "";

	private bool _ShouldSetByte62FromLongCoding;

	private Byte64Values _Byte64;

	private bool _IsClosingForbiddenWhenKeyIsNear;

	private bool _IsRemoteClosingForbidden;

	private bool _IsOpeningForbiddenWhileIgnitionTurnedOn;

	private Byte66LowNibblePartValues _Byte66InteriorButton;

	private bool _InteriorButtonOnlyUnlocksTrunk;

	private bool _InteriorButtonCloseByHolding4;

	private bool _InteriorButtonRestricted;

	private bool _KickCloseEnabled;

	private EasyCloseModes _EasyCloseEnabled;

	private bool _UseUserDefinedBytes;

	private string _Bytes64_67 = "";

	private string _Bytes6B_6C = "";

	public string Version { get; private set; }

	public bool IsByte62EqualsToLongCodingFirstByte
	{
		get
		{
			if (originalData[98] == longCoding[0])
			{
				return true;
			}
			return false;
		}
	}

	public bool ShouldSetByte62FromLongCoding
	{
		get
		{
			return _ShouldSetByte62FromLongCoding;
		}
		set
		{
			if (value != _ShouldSetByte62FromLongCoding)
			{
				_ShouldSetByte62FromLongCoding = value;
				OnPropertyChanged("ShouldSetByte62FromLongCoding");
			}
		}
	}

	public Byte64Values Byte64
	{
		get
		{
			return _Byte64;
		}
		set
		{
			if (_Byte64 != value)
			{
				_Byte64 = value;
				OnPropertyChanged("Byte64");
			}
		}
	}

	public bool IsClosingForbiddenWhenKeyIsNear
	{
		get
		{
			return _IsClosingForbiddenWhenKeyIsNear;
		}
		set
		{
			if (_IsClosingForbiddenWhenKeyIsNear != value)
			{
				_IsClosingForbiddenWhenKeyIsNear = value;
				OnPropertyChanged("IsClosingForbiddenWhenKeyIsNear");
			}
		}
	}

	public bool IsRemoteClosingForbidden
	{
		get
		{
			return _IsRemoteClosingForbidden;
		}
		set
		{
			if (_IsRemoteClosingForbidden != value)
			{
				_IsRemoteClosingForbidden = value;
				OnPropertyChanged("IsRemoteClosingForbidden");
			}
		}
	}

	public bool IsOpeningForbiddenWhileIgnitionTurnedOn
	{
		get
		{
			return _IsOpeningForbiddenWhileIgnitionTurnedOn;
		}
		set
		{
			if (_IsOpeningForbiddenWhileIgnitionTurnedOn != value)
			{
				_IsOpeningForbiddenWhileIgnitionTurnedOn = value;
				OnPropertyChanged("IsOpeningForbiddenWhileIgnitionTurnedOn");
			}
		}
	}

	public Byte66LowNibblePartValues Byte66InteriorButton
	{
		get
		{
			return _Byte66InteriorButton;
		}
		set
		{
			if (value != _Byte66InteriorButton)
			{
				_Byte66InteriorButton = value;
				OnPropertyChanged("Byte66InteriorButton");
			}
		}
	}

	public bool InteriorButtonOnlyUnlocksTrunk
	{
		get
		{
			return _InteriorButtonOnlyUnlocksTrunk;
		}
		set
		{
			if (value != _InteriorButtonOnlyUnlocksTrunk)
			{
				_InteriorButtonOnlyUnlocksTrunk = value;
				OnPropertyChanged("InteriorButtonOnlyUnlocksTrunk");
			}
		}
	}

	public bool InteriorButtonCloseByHolding
	{
		get
		{
			return _InteriorButtonCloseByHolding4;
		}
		set
		{
			if (value != _InteriorButtonCloseByHolding4)
			{
				_InteriorButtonCloseByHolding4 = value;
				OnPropertyChanged("InteriorButtonCloseByHolding");
			}
		}
	}

	public bool InteriorButtonRestricted
	{
		get
		{
			return _InteriorButtonRestricted;
		}
		set
		{
			if (value != _InteriorButtonRestricted)
			{
				_InteriorButtonRestricted = value;
				OnPropertyChanged("InteriorButtonRestricted");
			}
		}
	}

	public bool KickCloseEnabled
	{
		get
		{
			return _KickCloseEnabled;
		}
		set
		{
			if (_KickCloseEnabled != value)
			{
				_KickCloseEnabled = value;
				OnPropertyChanged("KickCloseEnabled");
			}
		}
	}

	public EasyCloseModes EasyCloseEnabled
	{
		get
		{
			return _EasyCloseEnabled;
		}
		set
		{
			if (value != _EasyCloseEnabled)
			{
				_EasyCloseEnabled = value;
				OnPropertyChanged("EasyCloseEnabled");
			}
		}
	}

	public bool UseUserDefinedBytes
	{
		get
		{
			return _UseUserDefinedBytes;
		}
		set
		{
			if (_UseUserDefinedBytes != value)
			{
				_UseUserDefinedBytes = value;
				OnPropertyChanged("UseUserDefinedBytes");
			}
		}
	}

	public string Bytes64_67
	{
		get
		{
			return _Bytes64_67;
		}
		set
		{
			if (value != _Bytes64_67)
			{
				_Bytes64_67 = value;
				OnPropertyChanged("Bytes64_67");
			}
		}
	}

	public string Bytes6B_6C
	{
		get
		{
			return _Bytes6B_6C;
		}
		set
		{
			if (value != _Bytes6B_6C)
			{
				_Bytes6B_6C = value;
				OnPropertyChanged("Bytes6B_6C");
			}
		}
	}

	public bool IsLoaded { get; private set; }

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void LoadFromBytes(byte[] data, string unitId, byte[] longCoding)
	{
		originalData = data;
		Version = Encoding.ASCII.GetString(data, 0, 4);
		this.unitId = unitId;
		this.longCoding = longCoding;
		switch (data[100])
		{
		case 17:
			Byte64 = Byte64Values.NoEasyClose;
			break;
		case 27:
			Byte64 = Byte64Values.OpenCloseFromRemote;
			break;
		case 26:
			Byte64 = Byte64Values.OnlyOpenFromRemote;
			break;
		default:
			Byte64 = Byte64Values.Unknown;
			break;
		}
		byte b = data[101];
		IsClosingForbiddenWhenKeyIsNear = BitHelpers.GetBit_0_7(b, 3);
		IsRemoteClosingForbidden = BitHelpers.GetBit_0_7(b, 6);
		IsOpeningForbiddenWhileIgnitionTurnedOn = BitHelpers.GetBit_0_7(b, 7);
		switch (data[102] & 0xF)
		{
		case 11:
			Byte66InteriorButton = Byte66LowNibblePartValues.AllowOpenAndCloseWhileIgnitionOnAndOff;
			break;
		case 13:
			Byte66InteriorButton = Byte66LowNibblePartValues.AllowClosingWhileEngineRunning;
			break;
		case 7:
			Byte66InteriorButton = Byte66LowNibblePartValues.AllowOnlyOpeningWhileIgnitionTurnedOn;
			break;
		case 4:
			Byte66InteriorButton = Byte66LowNibblePartValues.AllowOnlyOpeningWhileIgnitionTurnedOnOrOff;
			break;
		case 3:
			Byte66InteriorButton = Byte66LowNibblePartValues.AllowOnlyOpeningWhileIgnitionTurnedOff;
			break;
		default:
			Byte66InteriorButton = Byte66LowNibblePartValues.Unknown;
			break;
		}
		InteriorButtonOnlyUnlocksTrunk = BitHelpers.GetBit_0_7(data[103], 0);
		InteriorButtonCloseByHolding = BitHelpers.GetBit_0_7(data[103], 6);
		InteriorButtonRestricted = BitHelpers.GetBit_0_7(data[103], 7);
		KickCloseEnabled = BitHelpers.GetBit_0_7(data[107], 7);
		switch (data[108])
		{
		case 223:
			EasyCloseEnabled = EasyCloseModes.Disabled;
			break;
		case 175:
			EasyCloseEnabled = EasyCloseModes.Enabled;
			break;
		default:
			EasyCloseEnabled = EasyCloseModes.Unknown;
			break;
		}
		OnPropertyChanged("IsByte62EqualsToLongCodingFirstByte");
		UseUserDefinedBytes = false;
		Bytes64_67 = data[100].ToString("X2") + data[101].ToString("X2") + data[102].ToString("X2") + data[103].ToString("X2");
		Bytes6B_6C = data[107].ToString("X2") + data[108].ToString("X2");
		IsLoaded = true;
	}

	public byte[] GetOriginalData()
	{
		byte[] array = new byte[originalData.Length];
		Array.Copy(originalData, array, array.Length);
		return array;
	}

	public byte[] BuildNewData()
	{
		byte[] array = new byte[originalData.Length - 4];
		Array.Copy(originalData, 0, array, 0, array.Length);
		if (ShouldSetByte62FromLongCoding)
		{
			array[98] = longCoding[0];
		}
		if (UseUserDefinedBytes)
		{
			byte[] array2 = BitHelpers.ConvertHexToBytesX(Bytes64_67.Replace(" ", ""));
			byte[] array3 = BitHelpers.ConvertHexToBytesX(Bytes6B_6C.Replace(" ", ""));
			if (array2.Length != 4 || array3.Length != 2)
			{
				throw new ArgumentException();
			}
			Array.Copy(array2, 0, array, 100, array2.Length);
			Array.Copy(array3, 0, array, 107, array3.Length);
		}
		else
		{
			if (Byte64 != Byte64Values.Unknown)
			{
				array[100] = (byte)Byte64;
			}
			_ = array[101];
			BitHelpers.SwitchBitInByte(array, 101, 3, IsClosingForbiddenWhenKeyIsNear);
			BitHelpers.SwitchBitInByte(array, 101, 6, IsRemoteClosingForbidden);
			BitHelpers.SwitchBitInByte(array, 101, 7, IsOpeningForbiddenWhileIgnitionTurnedOn);
			if (Byte66InteriorButton != Byte66LowNibblePartValues.Unknown)
			{
				int num = array[102];
				num &= 0xF0;
				num ^= (byte)Byte66InteriorButton;
				array[102] = (byte)num;
			}
			BitHelpers.SwitchBitInByte(array, 103, 0, InteriorButtonOnlyUnlocksTrunk);
			BitHelpers.SwitchBitInByte(array, 103, 6, InteriorButtonCloseByHolding);
			BitHelpers.SwitchBitInByte(array, 103, 7, InteriorButtonRestricted);
			BitHelpers.SwitchBitInByte(array, 107, 7, KickCloseEnabled);
			if (EasyCloseEnabled != EasyCloseModes.Unknown)
			{
				array[108] = (byte)EasyCloseEnabled;
			}
		}
		byte[] array4 = Crc32.Calculate(array);
		Array.Reverse(array4);
		return array.Concat(array4).ToArray();
	}

	public void LoadFromUserBytes()
	{
		byte[] array = originalData.ToArray();
		try
		{
			byte[] array2 = BitHelpers.ConvertHexToBytesX(Bytes64_67.Replace(" ", ""));
			byte[] array3 = BitHelpers.ConvertHexToBytesX(Bytes6B_6C.Replace(" ", ""));
			if (array2.Length == 4 && array3.Length == 2)
			{
				Array.Copy(array2, 0, array, 100, array2.Length);
				Array.Copy(array3, 0, array, 107, array3.Length);
				LoadFromBytes(array, unitId, longCoding);
				return;
			}
			throw new ArgumentException();
		}
		catch (Exception)
		{
		}
	}

	public override string ToString()
	{
		return $"{Version};{originalData[98].ToString("X2")};{originalData[100].ToString("X2")};{originalData[101].ToString("X2")};{originalData[102].ToString("X2")};{originalData[103].ToString("X2")};{originalData[107].ToString("X2")};IsByte62EqualsToLongCodingFirstByte={IsByte62EqualsToLongCodingFirstByte};Byte64={Byte64};IsClosingForbiddenWhenKeyIsNear={IsClosingForbiddenWhenKeyIsNear};IsRemoteClosingForbidden={IsRemoteClosingForbidden};IsOpeningForbiddenWhileIgnitionTurnedOn={IsOpeningForbiddenWhileIgnitionTurnedOn};Byte66InteriorButton={Byte66InteriorButton};InteriorButtonOnlyUnlocksTrunk={InteriorButtonOnlyUnlocksTrunk};InteriorButtonCloseByHolding={InteriorButtonCloseByHolding};InteriorButtonRestricted={InteriorButtonRestricted};KickCloseEnabled={KickCloseEnabled};EasyCloseEnabled={EasyCloseEnabled}";
	}
}
