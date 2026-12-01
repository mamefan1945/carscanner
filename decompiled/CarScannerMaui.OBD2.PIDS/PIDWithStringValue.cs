using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS;

public class PIDWithStringValue : PID, IPIDWithStringValue, IPID, INotifyPropertyChanged
{
	private int _IntValue;

	private string _Value = "";

	private Func<byte[], string> Formula;

	private static Func<byte[], double> ABFormula = (byte[] data) => data[0] * 256 + data[1];

	private static Func<byte[], int, int, string> Time4BytesWithSupportedBit = (byte[] data, int supported_bit, int start_byte) =>
	{
		if (supported_bit < 0 && supported_bit > 7)
		{
			return "";
		}
		bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
		return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], supported_bit + 1)) && start_byte + 4 <= data.Length) ? TimeSpan.FromSeconds((uint)((data[start_byte] << 24) | (data[start_byte + 1] << 16) | (data[start_byte + 2] << 8) | data[start_byte + 3])).ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture) : "n/a";
	};

	private bool UseOnlySelectedHeader;

	private static Func<byte[], string> ASCIITextFormula = (byte[] data) => Encoding.ASCII.GetString(data);

	private static Func<byte[], string> Mode09HexString = (byte[] data) =>
	{
		StringBuilder stringBuilder = new StringBuilder(data.Length);
		foreach (byte b2 in data)
		{
			stringBuilder.Append(b2.ToString("X2"));
		}
		return stringBuilder.ToString();
	};

	internal static Func<byte[], string> Mode09TextFormula = (byte[] data) =>
	{
		MemoryStream memoryStream = new MemoryStream(data);
		StringBuilder stringBuilder = new StringBuilder();
		if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
		{
			while (memoryStream.Position < memoryStream.Length)
			{
				memoryStream.ReadByte();
				byte[] array = new byte[4];
				memoryStream.Read(array, 0, array.Length);
				byte[] array2 = array;
				foreach (byte value in array2)
				{
					stringBuilder.Append((char)value);
				}
			}
		}
		else
		{
			int num2 = memoryStream.ReadByte();
			for (int num3 = 0; num3 < num2; num3++)
			{
				while (memoryStream.Position < memoryStream.Length)
				{
					int num4 = memoryStream.ReadByte();
					if (num4 < 0)
					{
						break;
					}
					stringBuilder.Append((char)num4);
				}
				stringBuilder.AppendLine();
			}
		}
		return stringBuilder.ToString().Trim().Replace('ÿ', ' ')
			.Trim();
	};

	private const string vin_symbols = "0123456789ABCDEFGHJKLMNPRSTUVWXYZ";

	private const string eng_symbols = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ :,./;'~-=+_";

	public string Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
			OnValueChanged();
		}
	}

	public int IntValue
	{
		get
		{
			return _IntValue;
		}
		protected set
		{
			_IntValue = value;
			NotifyPropertyChanged("IntValue");
		}
	}

	public PIDWithStringValue(string Command, Func<byte[], string> Formula, bool useOnlySelectedHeader = false)
		: base(PID.GetResourceString("PID_" + Command), Command)
	{
		this.Formula = Formula;
		UseOnlySelectedHeader = useOnlySelectedHeader;
	}

	public PIDWithStringValue(string Name, string Command, Func<byte[], string> Formula, bool useOnlySelectedHeader = false)
		: base(Name, Command)
	{
		this.Formula = Formula;
		UseOnlySelectedHeader = useOnlySelectedHeader;
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		if (UseOnlySelectedHeader && !App.OBDSimulator.IsActive)
		{
			try
			{
				if (response_header != App.OBDReader.ECUHeaders[App.OBDReader.SelectedECU].Id)
				{
					return;
				}
			}
			catch
			{
			}
		}
		TimeStamp = timeStamp;
		if (data.Length != 0)
		{
			IntValue = data[0];
		}
		Value = Formula(data);
	}

	public static PIDWithStringValue PID011F_RunTimeSinceEngineStart()
	{
		return new PIDWithStringValue("011F", (byte[] data) => TimeSpan.FromSeconds(ABFormula(data)).ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture))
		{
			Id = 39
		};
	}

	public static PIDWithStringValue PID014D_TimeRunWithMILon()
	{
		return new PIDWithStringValue("014D", (byte[] data) => TimeSpan.FromMinutes(ABFormula(data)).ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture))
		{
			Id = 101
		};
	}

	public static PIDWithStringValue PID014E_TimeSinceTroubleCodesCleared()
	{
		return new PIDWithStringValue("014E", (byte[] data) => TimeSpan.FromMinutes(ABFormula(data)).ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture))
		{
			Id = 102
		};
	}

	public static PIDWithStringValue PID011C_ObdStandard()
	{
		return new PIDWithStringValue("011C", (byte[] data) =>
		{
			string[] array = new string[34]
			{
				"Unknown", "OBD-II as defined by the CARB", "OBD as defined by the EPA", "OBD and OBD-II", "OBD-I", "Not OBD compliant", "EOBD (Europe)", "EOBD and OBD-II", "EOBD and OBD", "EOBD, OBD and OBD II",
				"JOBD (Japan)", "JOBD and OBD II", "JOBD and EOBD", "JOBD, EOBD, and OBD II", "Reserved", "Reserved", "Reserved", "Engine Manufacturer Diagnostics (EMD)", "Engine Manufacturer Diagnostics Enhanced (EMD+)", "Heavy Duty On-Board Diagnostics (Child/Partial) (HD OBD-C)",
				"Heavy Duty On-Board Diagnostics (HD OBD)", "World Wide Harmonized OBD (WWH OBD)", "Reserved", "Heavy Duty Euro OBD Stage I without NOx control (HD EOBD-I)", "Heavy Duty Euro OBD Stage I with NOx control (HD EOBD-I N)", "Heavy Duty Euro OBD Stage II without NOx control (HD EOBD-II)", "Heavy Duty Euro OBD Stage II with NOx control (HD EOBD-II N)", "Reserved", "Brazil OBD Phase 1 (OBDBr-1)", "Brazil OBD Phase 2 (OBDBr-2)",
				"Korean OBD (KOBD)", "India OBD I (IOBD I)", "India OBD II (IOBD II)", "Heavy Duty Euro OBD Stage VI (HD EOBD-IV)"
			};
			return (data[0] < array.Length) ? array[data[0]] : array[0];
		})
		{
			Id = 36
		};
	}

	public static PIDWithStringValue PID0112_CommandedSecondaryAirStatus()
	{
		return new PIDWithStringValue("0112", (byte[] data) => data[0] switch
		{
			1 => "Upstream", 
			2 => "Downstream of catalytic converter", 
			4 => "From the outside atmosphere or off", 
			8 => "Pump commanded on for diagnostics", 
			_ => "None", 
		})
		{
			Id = 18
		};
	}

	public static PIDWithStringValue PID011E_AuxillaryInputStatus()
	{
		return new PIDWithStringValue("011E", (byte[] data) => (data[0] == 1) ? "Power take off: active" : "Power take off: not active")
		{
			Id = 38
		};
	}

	public static PIDWithStringValue PID0151_FuelType()
	{
		return new PIDWithStringValue("0151", (byte[] data) => data[0] switch
		{
			1 => "Gasoline", 
			2 => "Methanol", 
			3 => "Ethanol", 
			4 => "Diesel", 
			5 => "LPG", 
			6 => "CNG", 
			7 => "Propane", 
			8 => "Electric", 
			9 => "Bifuel\u00a0running Gasoline", 
			10 => "Bifuel running Methanol", 
			11 => "Bifuel running Ethanol", 
			12 => "Bifuel running LPG", 
			13 => "Bifuel running CNG", 
			14 => "Bifuel running Propane", 
			15 => "Bifuel running Electricity", 
			16 => "Bifuel running electric and combustion engine", 
			17 => "Hybrid gasoline", 
			18 => "Hybrid Ethanol", 
			19 => "Hybrid Diesel", 
			20 => "Hybrid Electric", 
			21 => "Hybrid running electric and combustion engine", 
			22 => "Hybrid Regenerative", 
			23 => "Bifuel running diesel", 
			_ => "Not available", 
		})
		{
			Id = 106
		};
	}

	public static PIDWithStringValue PID0102_FreezFrameDTC()
	{
		return new PIDWithStringValue("0102", (byte[] data) =>
		{
			if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP && data != null && data.Length > 2)
			{
				data = new byte[2]
				{
					data[0],
					data[1]
				};
			}
			return new DTCItemV2(data, "", "", "03", DTCStatusHelper.DTCStatus.uds_bit3_confirmedDTC, "").Code;
		});
	}

	internal static string FilterVin(string vin)
	{
		return new string((from value in vin.ToCharArray()
			where "0123456789ABCDEFGHJKLMNPRSTUVWXYZ".Contains(value)
			select value).ToArray());
	}

	private static string FilterECUName(string name)
	{
		return new string((from value in name.ToCharArray()
			where "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ :,./;'~-=+_".Contains(value)
			select value).ToArray());
	}

	public static PIDWithStringValue PID0902_VIN()
	{
		return new PIDWithStringValue("0902", (byte[] bytes) => (bytes.Length == 17) ? FilterVin(Encoding.ASCII.GetString(bytes)) : FilterVin(Mode09TextFormula(bytes)))
		{
			Id = 242
		};
	}

	public static PIDWithStringValue PID0904_CalibrationID()
	{
		return new PIDWithStringValue("0904", (byte[] arg) => FilterECUName(Mode09TextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 243
		};
	}

	public static PIDWithStringValue PID0906_CalibrationVerificationNumber()
	{
		return new PIDWithStringValue("0906", (byte[] arg) => Mode09HexString(arg), useOnlySelectedHeader: true)
		{
			Id = 813
		};
	}

	public static PIDWithStringValue PID090A_EcuName()
	{
		return new PIDWithStringValue("090A", (byte[] arg) => FilterECUName(Mode09TextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 244
		};
	}

	public static PIDWithStringValue PID017F_TotalEngineRunTime()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_017F_1"), "017F", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			if ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length >= 5)
			{
				byte[] array = new byte[4]
				{
					data[1],
					data[2],
					data[3],
					data[4]
				};
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(array);
				}
				return TimeSpan.FromSeconds(BitConverter.ToUInt32(array, 0)).ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture);
			}
			return "n/a";
		})
		{
			Id = 213
		};
	}

	public static PIDWithStringValue PID017F_TotalIdleRunTime()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_017F_2"), "017F", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			if (ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2))
			{
				byte[] array = new byte[4]
				{
					data[5],
					data[6],
					data[7],
					data[8]
				};
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(array);
				}
				return TimeSpan.FromSeconds(BitConverter.ToUInt32(array, 0)).ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture);
			}
			return "";
		})
		{
			Id = 214
		};
	}

	public static PIDWithStringValue PID017F_TotalRunTimeWithPTOActive()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_017F_3"), "017F", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			if (ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3))
			{
				byte[] array = new byte[4]
				{
					data[9],
					data[10],
					data[11],
					data[12]
				};
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(array);
				}
				return TimeSpan.FromSeconds(BitConverter.ToUInt32(array, 0)).ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture);
			}
			return "";
		})
		{
			Id = 215
		};
	}

	public static PIDWithStringValue PID1A90_KWP_VIN()
	{
		string text = Translate.GetString("PID_0902");
		return new PIDWithStringValue("1A90", (byte[] arg) => FilterVin(ASCIITextFormula(arg)))
		{
			Id = 546,
			Name = text,
			ShortName = text
		};
	}

	public static PIDWithStringValue PID1A91_KWP_VehicleManufacturerECUHardwareNumber()
	{
		return new PIDWithStringValue("1A91", (byte[] arg) => FilterECUName(ASCIITextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 547
		};
	}

	public static PIDWithStringValue PID1A92_KWP_SystemSupplierECUHardwareNumber()
	{
		return new PIDWithStringValue("1A92", (byte[] arg) => FilterECUName(ASCIITextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 548
		};
	}

	public static PIDWithStringValue PID1A93_KWP_SystemSupplierECUHardwareVersion()
	{
		return new PIDWithStringValue("1A93", (byte[] arg) => FilterECUName(ASCIITextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 549
		};
	}

	public static PIDWithStringValue PID1A94_KWP_SystemSupplierECUSoftwareNumber()
	{
		return new PIDWithStringValue("1A94", (byte[] arg) => FilterECUName(ASCIITextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 550
		};
	}

	public static PIDWithStringValue PID1A95_KWP_SystemSupplierECUSoftwareVersion()
	{
		return new PIDWithStringValue("1A95", (byte[] arg) => FilterECUName(ASCIITextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 551
		};
	}

	public static PIDWithStringValue PID1A96_KWP_ExhaustRegulationOrTypeApprovalNumber()
	{
		return new PIDWithStringValue("1A96", (byte[] arg) => FilterECUName(ASCIITextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 552
		};
	}

	public static PIDWithStringValue PID1A97_KWP_SystemNameOrEngineType()
	{
		return new PIDWithStringValue("1A97", (byte[] arg) => FilterECUName(ASCIITextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 553
		};
	}

	public static PIDWithStringValue PID1A98_KWP_RepairShopCodeOrTesterSerialNumber()
	{
		return new PIDWithStringValue("1A98", (byte[] arg) => FilterECUName(ASCIITextFormula(arg)), useOnlySelectedHeader: true)
		{
			Id = 554
		};
	}

	public static PIDWithStringValue PID1A99_KWP_ProgrammingDate()
	{
		return new PIDWithStringValue("1A99", (byte[] arg) =>
		{
			if (arg.Length < 4)
			{
				return "";
			}
			string text = arg[0].ToString("X2") + arg[1].ToString("X2");
			string text2 = arg[2].ToString("X2");
			string text3 = arg[3].ToString("X2");
			return text + "." + text2 + "." + text3;
		}, useOnlySelectedHeader: true)
		{
			Id = 555
		};
	}

	public static PIDWithStringValue[] GetPIDs_0181()
	{
		PIDWithStringValue[] array = new PIDWithStringValue[10];
		int num = 665;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			int sup_bit = num2 / 2;
			int start_byte = 1 + num2 * 4;
			array[num2] = new PIDWithStringValue(PID.GetResourceString("PID_0181_" + (num2 + 1).ToString(CultureInfo.InvariantCulture.NumberFormat)), "0181", (byte[] data) => Time4BytesWithSupportedBit(data, sup_bit, start_byte))
			{
				Id = num + num2
			};
		}
		return array;
	}

	public static PIDWithStringValue[] GetPIDs_0182()
	{
		PIDWithStringValue[] array = new PIDWithStringValue[10];
		int num = 676;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			int sup_bit = num2 / 2;
			int start_byte = 1 + num2 * 4;
			array[num2] = new PIDWithStringValue(PID.GetResourceString("PID_0182_" + (num2 + 1).ToString(CultureInfo.InvariantCulture.NumberFormat)), "0182", (byte[] data) => Time4BytesWithSupportedBit(data, sup_bit, start_byte))
			{
				Id = num + num2
			};
		}
		return array;
	}

	public static PIDWithStringValue PID_0185_4()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_0185_4"), "0185", (byte[] data) => Time4BytesWithSupportedBit(data, 3, 6))
		{
			Id = 687
		};
	}

	public static PIDWithStringValue PID_0188_1()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_0188_1"), "0188", (byte[] data) =>
		{
			if (data.Length <= 6)
			{
				return "";
			}
			byte b2 = data[0];
			StringBuilder stringBuilder = new StringBuilder();
			if (BitHelpers.GetBit_1_8(b2, 8))
			{
				stringBuilder.Append("Active");
				if (BitHelpers.GetBit_1_8(b2, 1))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- reagent level too low");
				}
				if (BitHelpers.GetBit_1_8(b2, 2))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- incorrect reagent");
				}
				if (BitHelpers.GetBit_1_8(b2, 3))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- deviation of reagent consumption");
				}
				if (BitHelpers.GetBit_1_8(b2, 4))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- NOx emissions too high");
				}
			}
			else
			{
				stringBuilder.Append("Disabled");
			}
			b2 = data[1];
			if ((b2 & 0xF) != 0)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append("SCR inducement system state 10K history (0 - 10,000 km): ");
				if (BitHelpers.GetBit_1_8(b2, 1))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- reagent level too low");
				}
				if (BitHelpers.GetBit_1_8(b2, 2))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- incorrect reagent");
				}
				if (BitHelpers.GetBit_1_8(b2, 3))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- deviation of reagent consumption");
				}
				if (BitHelpers.GetBit_1_8(b2, 4))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- NOx emissions too high");
				}
			}
			b2 = data[3];
			if ((b2 & 0xF) != 0)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append("SCR inducement system state 20K history (10,000 - 20,000 km): ");
				if (BitHelpers.GetBit_1_8(b2, 1))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- reagent level too low");
				}
				if (BitHelpers.GetBit_1_8(b2, 2))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- incorrect reagent");
				}
				if (BitHelpers.GetBit_1_8(b2, 3))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- deviation of reagent consumption");
				}
				if (BitHelpers.GetBit_1_8(b2, 4))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- NOx emissions too high");
				}
			}
			b2 = data[4];
			if ((b2 & 0xF) != 0)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append("SCR inducement system state 30K history (20,000  - 30,000 km): ");
				if (BitHelpers.GetBit_1_8(b2, 1))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- reagent level too low");
				}
				if (BitHelpers.GetBit_1_8(b2, 2))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- incorrect reagent");
				}
				if (BitHelpers.GetBit_1_8(b2, 3))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- deviation of reagent consumption");
				}
				if (BitHelpers.GetBit_1_8(b2, 4))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- NOx emissions too high");
				}
			}
			b2 = data[5];
			if ((b2 & 0xF) != 0)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append("SCR inducement system state 40K history (30,000 - 40,000 km): ");
				if (BitHelpers.GetBit_1_8(b2, 1))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- reagent level too low");
				}
				if (BitHelpers.GetBit_1_8(b2, 2))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- incorrect reagent");
				}
				if (BitHelpers.GetBit_1_8(b2, 3))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- deviation of reagent consumption");
				}
				if (BitHelpers.GetBit_1_8(b2, 4))
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("- NOx emissions too high");
				}
			}
			return stringBuilder.ToString();
		})
		{
			Id = 688
		};
	}

	public static PIDWithStringValue[] GetPIDs_0189()
	{
		PIDWithStringValue[] array = new PIDWithStringValue[10];
		int num = 689;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			int sup_bit = num2 / 2;
			int start_byte = 1 + num2 * 4;
			array[num2] = new PIDWithStringValue(PID.GetResourceString("PID_0189_" + (num2 + 1).ToString(CultureInfo.InvariantCulture.NumberFormat)), "0189", (byte[] data) => Time4BytesWithSupportedBit(data, sup_bit, start_byte))
			{
				Id = num + num2
			};
		}
		return array;
	}

	public static PIDWithStringValue[] GetPIDs_018A()
	{
		PIDWithStringValue[] array = new PIDWithStringValue[10];
		int num = 700;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			int sup_bit = num2 / 2;
			int start_byte = 1 + num2 * 4;
			array[num2] = new PIDWithStringValue(PID.GetResourceString("PID_018A_" + (num2 + 1).ToString(CultureInfo.InvariantCulture.NumberFormat)), "018A", (byte[] data) => Time4BytesWithSupportedBit(data, sup_bit, start_byte))
			{
				Id = num + num2
			};
		}
		return array;
	}

	public static PIDWithStringValue PID_0190_1()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_0190_1"), "0190", (byte[] data) => ((data[0] >> 2) & 0xF) switch
		{
			0 => "MI Off", 
			1 => "On Demand MI", 
			2 => "Short MI", 
			3 => "Continuous MI", 
			14 => "Error", 
			15 => "Not available/Not required of this vehicle", 
			_ => "Unknown", 
		})
		{
			Id = 711
		};
	}

	public static PIDWithStringValue PID_0191_1()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_0191_1"), "0191", (byte[] data) => (data[0] & 0xF) switch
		{
			0 => "MI Off", 
			1 => "On Demand MI", 
			2 => "Short MI", 
			3 => "Continuous MI", 
			14 => "Error", 
			15 => "Not available/Not required of this vehicle", 
			_ => "Unknown", 
		})
		{
			Id = 712
		};
	}

	public static PIDWithStringValue PID_019A_1()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_019A_1"), "019A", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			bool num;
			if (!ignoreSupportedFlagForPIDs0166_)
			{
				if (BitHelpers.GetBit_1_8(data[0], 1))
				{
					goto IL_002a;
				}
				num = BitHelpers.GetBit_1_8(data[0], 4);
			}
			else
			{
				num = ignoreSupportedFlagForPIDs0166_;
			}
			if (!num)
			{
				return "";
			}
			goto IL_002a;
			IL_002a:
			if (BitHelpers.GetBit_1_8(data[0], 4))
			{
				bool bit_1_ = BitHelpers.GetBit_1_8(data[1], 2);
				bool bit_1_2 = BitHelpers.GetBit_1_8(data[1], 3);
				if (!bit_1_ && !bit_1_2)
				{
					return "Charge Sustaining Mode (PSA) / Not a PHEV";
				}
				if (!bit_1_ && bit_1_2)
				{
					return "Charge Depleting Mode (PSA)";
				}
				if (bit_1_ && !bit_1_2)
				{
					return "Charge Increasing Mode (PSA)";
				}
				return "Not PSA";
			}
			if (BitHelpers.GetBit_1_8(data[1], 1))
			{
				return "Charge Depleting Mode";
			}
			return "Charge Sustaining Mode / Not a PHEV";
		})
		{
			Id = 789
		};
	}

	public static PIDWithStringValue PID_019B_1()
	{
		return new PIDWithStringValue(PID.GetResourceString("PID_019B_1"), "019B", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return (ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) ? (((data[0] >> 4) & 0xF) switch
			{
				0 => "Urea Concentration Too High", 
				1 => "Urea Concentration Too Low", 
				2 => "Fluid is Diesel/Other", 
				3 => "DEF is proper mixture", 
				13 => "No Concentration Sensor fault, no results available/Not able to determine diesel exhaust fluid property (fluid type unknown)", 
				14 => "Concentration Sensor fault, no results available/Error with diesel exhaust fluid", 
				_ => "Unknown", 
			}) : "";
		})
		{
			Id = 713
		};
	}
}
