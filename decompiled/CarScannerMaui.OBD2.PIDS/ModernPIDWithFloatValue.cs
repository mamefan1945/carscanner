using System;
using System.Globalization;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS;

public class ModernPIDWithFloatValue : PIDWithFloatValueFormula
{
	private int bit_supported;

	private int start_byte;

	private int data_length;

	public ModernPIDWithFloatValue(string command, UnitsHelper.Units units, int idx, int id, int bit_supported, int start_byte, int data_length, Func<byte[], double> formula)
		: base(PID.GetResourceString("PID_" + command + "_" + (idx + 1).ToString(CultureInfo.InvariantCulture.NumberFormat)), command, formula, units)
	{
		Id = id;
		this.bit_supported = bit_supported;
		this.start_byte = start_byte;
		this.data_length = data_length;
	}

	public ModernPIDWithFloatValue(string title, string command, UnitsHelper.Units units, int idx, int id, int bit_supported, int start_byte, int data_length, Func<byte[], double> formula)
		: base(title, command, formula, units)
	{
		Id = id;
		this.bit_supported = bit_supported;
		this.start_byte = start_byte;
		this.data_length = data_length;
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		if (data.Length == 0)
		{
			Value = double.NaN;
			return;
		}
		bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
		if ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], bit_supported + 1)) && start_byte + data_length <= data.Length)
		{
			TimeStamp = timeStamp;
			Value = Formula(data);
		}
		else
		{
			Value = double.NaN;
		}
	}

	public override Func<byte[], double> GetFormula()
	{
		if (SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183)
		{
			return base.GetFormula();
		}
		return (byte[] data) =>
		{
			if (data.Length == 0)
			{
				return double.NaN;
			}
			return (BitHelpers.GetBit_1_8(data[0], bit_supported + 1) && start_byte + data_length <= data.Length) ? Formula(data) : double.NaN;
		};
	}

	public static PID[] GetPID0185()
	{
		string command = "0185";
		return new PID[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Lh, 0, 714, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.005),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Lh, 1, 715, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.005),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 2, 716, 2, 5, 1, (byte[] data) => (double)(int)data[5] * 100.0 / 255.0),
			PIDWithStringValue.PID_0185_4()
		};
	}

	public static PID[] GetPID0186()
	{
		string command = "0186";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.mg_m3, 0, 717, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.005),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.mg_m3, 1, 718, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.005)
		};
	}

	public static PID[] GetPID0187()
	{
		string command = "0187";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 0, 719, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * (1.0 / 32.0)),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 1, 720, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * (1.0 / 32.0))
		};
	}

	public static PID[] GetPID0188()
	{
		return new PID[5]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_0188_2"), "0188", (byte[] data) => data[3] * 256 + data[4], UnitsHelper.Units.km)
			{
				Minimum = 0.0,
				Maximum = 65535.0,
				Id = 721
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_0188_3"), "0188", (byte[] data) => data[5] * 256 + data[6], UnitsHelper.Units.km)
			{
				Minimum = 0.0,
				Maximum = 65535.0,
				Id = 722
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_0188_4"), "0188", (byte[] data) => data[7] * 256 + data[8], UnitsHelper.Units.km)
			{
				Minimum = 0.0,
				Maximum = 65535.0,
				Id = 723
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_0188_5"), "0188", (byte[] data) => data[9] * 256 + data[10], UnitsHelper.Units.km)
			{
				Minimum = 0.0,
				Maximum = 65535.0,
				Id = 724
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_0188_6"), "0188", (byte[] data) => data[11] * 256 + data[12], UnitsHelper.Units.km)
			{
				Minimum = 0.0,
				Maximum = 65535.0,
				Id = 725
			}
		};
	}

	public static PID[] GetPID018B()
	{
		string command = "018B";
		return new PID[6]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 726, 0, 1, 1, (byte[] data) =>
			{
				double result = (BitHelpers.GetBit_1_8(data[1], 1) ? (BitHelpers.GetBit_1_8(data[1], 2) ? 2.0 : 1.0) : 0.0);
				return result;
			})
			{
				ShortName = Translate.GetString("PID_018B_1_Short")
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 2, 728, 2, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 3) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 729, 3, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 4) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 4, 730, 4, 2, 1, (byte[] data) => (double)(int)data[2] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.minutes, 5, 731, 5, 3, 2, (byte[] data) => data[3] * 256 + data[4]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.km, 6, 732, 6, 5, 2, (byte[] data) => data[5] * 256 + data[6])
		};
	}

	public static PID[] GetPID018C()
	{
		string command = "018C";
		return new PID[8]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 0, 733, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.001526),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 1, 734, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.001526),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 2, 735, 2, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.001526),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 3, 736, 3, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.001526),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 4, 737, 4, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.000122),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 5, 738, 5, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.000122),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 6, 739, 6, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.000122),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 7, 740, 7, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.000122)
		};
	}

	public static PID[] GetPID018F()
	{
		string command = "018F";
		return new PID[6]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 741, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 1) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 1, 742, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 2) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 2, 743, 1, 2, 2, (byte[] data) => (double)(short)(data[2] * 256 + data[3]) * 0.01),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 744, 2, 4, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[4], 1) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 4, 745, 2, 4, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[4], 2) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 5, 746, 3, 5, 2, (byte[] data) => (double)(short)(data[5] * 256 + data[6]) * 0.01)
		};
	}

	public static PID[] GetPID0192()
	{
		string command = "0192";
		return new PID[8]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 747, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 1) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 1, 748, 1, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 2) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 2, 749, 2, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 3) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 750, 3, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 4) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 4, 751, 4, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 5) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 5, 752, 5, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 6) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 6, 753, 6, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 7) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 7, 754, 7, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 8) ? 1 : 0)
		};
	}

	public static PID GetPID0193()
	{
		return new ModernPIDWithFloatValue("0193", UnitsHelper.Units.Hours, 0, 755, 0, 1, 2, (byte[] data) => (short)(data[1] * 256 + data[2]));
	}

	public static PID[] GetPID0194()
	{
		string command = "0194";
		return new PID[6]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 756, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_1_8(data[1], 1) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Hours, 4, 757, 3, 2, 2, (byte[] data) => data[2] * 256 + data[3]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Hours, 5, 758, 3, 4, 2, (byte[] data) => data[4] * 256 + data[5]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Hours, 6, 759, 3, 6, 2, (byte[] data) => data[6] * 256 + data[7]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Hours, 7, 760, 3, 8, 2, (byte[] data) => data[8] * 256 + data[9]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Hours, 8, 761, 3, 10, 2, (byte[] data) => data[10] * 256 + data[11])
		};
	}

	public static PID[] GetPID0198()
	{
		string command = "0198";
		return new PID[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 0, 762, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.1 - 40.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 1, 763, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.1 - 40.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 2, 764, 2, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.1 - 40.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 3, 765, 3, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.1 - 40.0)
		};
	}

	public static PID[] GetPID0199()
	{
		string command = "0199";
		return new PID[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 0, 766, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.1 - 40.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 1, 767, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.1 - 40.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 2, 768, 2, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.1 - 40.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 3, 769, 3, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.1 - 40.0)
		};
	}

	public static PID[] GetPID019A_2_3()
	{
		string command = "019A";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 1, 790, 1, 2, 2, (byte[] data) => (double)(data[2] * 256 + data[3]) * (1.0 / 64.0))
			{
				Role = Roles.EV_BatteryVoltage
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 2, 791, 2, 4, 2, (byte[] data) => (double)(short)(data[4] * 256 + data[5]) * 0.1)
			{
				Role = Roles.EV_BatteryCurrent
			}
		};
	}

	public static PID[] GetPID019B()
	{
		string command = "019B";
		return new PID[3]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 1, 770, 1, 1, 1, (byte[] data) => (double)(int)data[1] * 0.25),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 2, 771, 2, 2, 1, (byte[] data) => data[2] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 3, 772, 3, 3, 1, (byte[] data) => (double)(int)data[3] * 100.0 / 255.0)
		};
	}

	public static PID[] GetPID019C()
	{
		string command = "019C";
		return new PID[8]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 0, 773, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.001526),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 1, 774, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.001526),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 2, 775, 2, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.001526),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 3, 776, 3, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.001526),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 4, 777, 4, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.000122),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 5, 778, 5, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.000122),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 6, 779, 6, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.000122),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 7, 780, 7, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.000122)
		};
	}

	public static PID[] GetPID019F()
	{
		string command = "019F";
		return new PID[8]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 0, 781, 0, 1, 1, (byte[] data) => (double)(int)data[1] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 1, 782, 1, 2, 1, (byte[] data) => (double)(int)data[2] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 2, 783, 2, 3, 1, (byte[] data) => (double)(int)data[3] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 3, 784, 3, 4, 1, (byte[] data) => (double)(int)data[4] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 4, 785, 4, 5, 1, (byte[] data) => (double)(int)data[5] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 5, 786, 5, 6, 1, (byte[] data) => (double)(int)data[6] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 6, 787, 6, 7, 1, (byte[] data) => (double)(int)data[7] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 7, 788, 7, 8, 1, (byte[] data) => (double)(int)data[8] * 100.0 / 255.0)
		};
	}

	public static PID[] GetPID01A1()
	{
		string command = "01A1";
		return new PID[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 0, 792, 0, 1, 2, (byte[] data) => data[1] * 256 + data[2]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 1, 793, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 2, 794, 2, 5, 2, (byte[] data) => data[5] * 256 + data[6]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 3, 795, 3, 7, 2, (byte[] data) => data[7] * 256 + data[8])
		};
	}

	public static PID[] GetPID01A5()
	{
		string command = "01A5";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 0, 798, 0, 1, 1, (byte[] data) => (double)(int)data[1] * 0.5),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.liters, 1, 799, 1, 2, 2, (byte[] data) => (double)(data[2] * 256 + data[3]) * 0.0005)
		};
	}

	public static PID[] GetPID01A7()
	{
		string command = "01A7";
		return new PID[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 0, 556, 0, 1, 2, (byte[] data) => data[1] * 256 + data[2]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 1, 557, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 2, 558, 2, 5, 2, (byte[] data) => data[5] * 256 + data[6]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 3, 559, 3, 7, 2, (byte[] data) => data[7] * 256 + data[8])
		};
	}

	public static PID[] GetPID01A8()
	{
		string command = "01A8";
		return new PID[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 0, 560, 0, 1, 2, (byte[] data) => data[1] * 256 + data[2]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 1, 561, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 2, 562, 2, 5, 2, (byte[] data) => data[5] * 256 + data[6]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 3, 563, 3, 7, 2, (byte[] data) => data[7] * 256 + data[8])
		};
	}

	public static PID[] GetPID01A9()
	{
		string command = "01A9";
		return new PID[1]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 564, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 0) ? 1 : 0)
		};
	}

	public static PID[] GetPID01AB()
	{
		string command = "01AB";
		return new PID[5]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 0, 566, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * (1.0 / 32.0)),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 1, 567, 1, 3, 1, (byte[] data) => data[3] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 2, 568, 2, 4, 2, (byte[] data) => (double)(data[4] * 256 + data[5]) * 0.125),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 3, 569, 3, 6, 2, (byte[] data) => data[6] * 256 + data[7]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 4, 570, 4, 8, 1, (byte[] data) => (double)(int)data[8] * 2.0 - 256.0)
		};
	}

	public static PID[] GetPID01AC()
	{
		string command = "01AC";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 571, 0, 1, 1, (byte[] data) => (int)data[1]),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.grams_hour, 1, 572, 1, 2, 2, (byte[] data) => (double)(data[2] * 256 + data[3]) * 0.3)
		};
	}

	public static PID[] GetPID01AD()
	{
		string command = "01AD";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Pa, 0, 573, 0, 1, 2, (byte[] data) => PIDWithFloatValueFormula.Signed16Bit(data[1], data[2]) * 0.25),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.rpm, 1, 574, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4])
		};
	}

	public static PID[] GetPID01AE()
	{
		string command = "01AE";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Pa, 0, 575, 0, 1, 2, (byte[] data) => PIDWithFloatValueFormula.Signed16Bit(data[1], data[2]) * 0.25),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.Pa, 1, 576, 1, 3, 2, (byte[] data) => PIDWithFloatValueFormula.Signed16Bit(data[3], data[4]) * 2.0)
		};
	}

	public static PID[] GetPID01B0()
	{
		string command = "01B0";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kg_h, 0, 578, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kg_h, 1, 579, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.05)
		};
	}

	public static PID[] GetPID01B1()
	{
		string command = "01B1";
		return new PID[10]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 580, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 0) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 1, 581, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 1) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 2, 582, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 2) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 583, 1, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 4) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 4, 584, 1, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 5) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 5, 585, 1, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 6) ? 1 : 0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 6, 586, 2, 2, 1, (byte[] data) => (double)(int)data[2] * 100.0 / 128.0 - 100.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 7, 587, 3, 3, 1, (byte[] data) => (double)(int)data[3] * 100.0 / 128.0 - 100.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 8, 588, 4, 4, 1, (byte[] data) => (double)(int)data[4] * 100.0 / 128.0 - 100.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 9, 589, 5, 5, 1, (byte[] data) => (double)(int)data[5] * 100.0 / 128.0 - 100.0)
		};
	}

	public static PID[] GetPID01B3()
	{
		string command = "01B3";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.05, UnitsHelper.Units.kW)
			{
				Minimum = 0.0,
				Maximum = 3000.0,
				Name = PID.GetResourceString("PID_01B3_0"),
				ShortName = PID.GetResourceString("PID_01B3_0"),
				Id = 591
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 0, 592, 0, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 1, 593, 1, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 2, 594, 2, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 3, 595, 3, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 4, 596, 4, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 5, 597, 5, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 6, 598, 6, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 7, 599, 7, 17, 2, (byte[] data) => (double)(data[17] * 256 + data[18]) * 0.05)
		};
	}

	public static PID[] GetPID01B4()
	{
		string command = "01B4";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => data[1] - 40, UnitsHelper.Units.celicium)
			{
				Minimum = -40.0,
				Maximum = 200.0,
				Name = PID.GetResourceString("PID_01B4_0"),
				ShortName = PID.GetResourceString("PID_01B4_0"),
				Id = 600
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 0, 601, 0, 2, 1, (byte[] data) => data[2] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 1, 602, 1, 3, 1, (byte[] data) => data[3] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 2, 603, 3, 4, 1, (byte[] data) => data[4] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 3, 604, 4, 5, 1, (byte[] data) => data[5] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 4, 605, 4, 6, 1, (byte[] data) => data[6] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 5, 606, 5, 7, 1, (byte[] data) => data[7] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 6, 607, 6, 8, 1, (byte[] data) => data[8] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 7, 608, 6, 9, 1, (byte[] data) => data[9] - 40)
		};
	}

	public static PID[] GetPID01B5()
	{
		string command = "01B5";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.05 - 1600.0, UnitsHelper.Units.A)
			{
				Minimum = -1500.0,
				Maximum = 1500.0,
				Name = PID.GetResourceString("PID_01B5_0"),
				ShortName = PID.GetResourceString("PID_01B5_0"),
				Id = 609
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 0, 610, 0, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.05 - 1600.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 1, 611, 1, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.05 - 1600.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 2, 612, 2, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.05 - 1600.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 3, 613, 3, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.05 - 1600.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 4, 614, 4, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.05 - 1600.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 5, 615, 5, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.05 - 1600.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 6, 616, 6, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.05 - 1600.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 7, 617, 7, 17, 2, (byte[] data) => (double)(data[17] * 256 + data[18]) * 0.05 - 1600.0)
		};
	}

	public static PID[] GetPID01B6()
	{
		string command = "01B6";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.05, UnitsHelper.Units.volts)
			{
				Minimum = -1500.0,
				Maximum = 1500.0,
				Name = PID.GetResourceString("PID_01B6_0"),
				ShortName = PID.GetResourceString("PID_01B6_0"),
				Id = 618
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 0, 619, 0, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 1, 620, 1, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 2, 621, 2, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 3, 622, 3, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 4, 623, 4, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 5, 624, 5, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 6, 625, 6, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.05),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 7, 626, 7, 17, 2, (byte[] data) => (double)(data[17] * 256 + data[18]) * 0.05)
		};
	}

	public static PID[] GetPID01B7()
	{
		string command = "01B7";
		return new PID[6]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 0, 817, 0, 1, 1, (byte[] data) => data[1] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 1, 818, 1, 2, 1, (byte[] data) => data[2] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 2, 819, 2, 3, 1, (byte[] data) => data[3] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 3, 820, 3, 4, 1, (byte[] data) => data[4] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 4, 821, 4, 5, 1, (byte[] data) => data[5] - 40),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.celicium, 5, 822, 4, 5, 1, (byte[] data) => (int)data[6])
		};
	}

	public static PID[] GetPID01BB()
	{
		string text = "01BB";
		PID[] array = new PID[9];
		UnitsHelper.Units units = UnitsHelper.Units.kWh;
		array[0] = new PIDWithFloatValueFormula(text, (byte[] data) => data[1] * 16777216 + data[2] * 65536 + data[3] * 256 + data[4], units)
		{
			Minimum = 0.0,
			Maximum = 1000000.0,
			Name = PID.GetResourceString("PID_" + text + "_0"),
			ShortName = PID.GetResourceString("PID_" + text + "_0"),
			Id = 829
		};
		array[1] = new ModernPIDWithFloatValue(text, units, 0, 830, 0, 5, 4, (byte[] data) => data[5] * 16777216 + data[6] * 65536 + data[7] * 256 + data[8]);
		array[2] = new ModernPIDWithFloatValue(text, units, 1, 831, 1, 9, 4, (byte[] data) => data[9] * 16777216 + data[10] * 65536 + data[11] * 256 + data[12]);
		array[3] = new ModernPIDWithFloatValue(text, units, 2, 832, 2, 13, 4, (byte[] data) => data[13] * 16777216 + data[14] * 65536 + data[15] * 256 + data[16]);
		array[4] = new ModernPIDWithFloatValue(text, units, 3, 833, 3, 16, 4, (byte[] data) => data[16] * 16777216 + data[17] * 65536 + data[18] * 256 + data[19]);
		array[5] = new ModernPIDWithFloatValue(text, units, 4, 834, 4, 20, 4, (byte[] data) => data[20] * 16777216 + data[21] * 65536 + data[22] * 256 + data[23]);
		array[6] = new ModernPIDWithFloatValue(text, units, 5, 835, 5, 21, 4, (byte[] data) => data[24] * 16777216 + data[25] * 65536 + data[26] * 256 + data[27]);
		array[7] = new ModernPIDWithFloatValue(text, units, 6, 836, 6, 28, 4, (byte[] data) => data[28] * 16777216 + data[29] * 65536 + data[30] * 256 + data[31]);
		array[8] = new ModernPIDWithFloatValue(text, units, 7, 837, 7, 32, 4, (byte[] data) => data[32] * 16777216 + data[33] * 65536 + data[34] * 256 + data[35]);
		return array;
	}

	public static PID[] GetPID01BC()
	{
		string text = "01BC";
		PID[] array = new PID[9];
		UnitsHelper.Units units = UnitsHelper.Units.kWh;
		array[0] = new PIDWithFloatValueFormula(text, (byte[] data) => data[1] * 16777216 + data[2] * 65536 + data[3] * 256 + data[4], units)
		{
			Minimum = 0.0,
			Maximum = 1000000.0,
			Name = PID.GetResourceString("PID_" + text + "_0"),
			ShortName = PID.GetResourceString("PID_" + text + "_0"),
			Id = 838
		};
		array[1] = new ModernPIDWithFloatValue(text, units, 0, 839, 0, 5, 4, (byte[] data) => data[5] * 16777216 + data[6] * 65536 + data[7] * 256 + data[8]);
		array[2] = new ModernPIDWithFloatValue(text, units, 1, 840, 1, 9, 4, (byte[] data) => data[9] * 16777216 + data[10] * 65536 + data[11] * 256 + data[12]);
		array[3] = new ModernPIDWithFloatValue(text, units, 2, 841, 2, 13, 4, (byte[] data) => data[13] * 16777216 + data[14] * 65536 + data[15] * 256 + data[16]);
		array[4] = new ModernPIDWithFloatValue(text, units, 3, 842, 3, 16, 4, (byte[] data) => data[16] * 16777216 + data[17] * 65536 + data[18] * 256 + data[19]);
		array[5] = new ModernPIDWithFloatValue(text, units, 4, 843, 4, 20, 4, (byte[] data) => data[20] * 16777216 + data[21] * 65536 + data[22] * 256 + data[23]);
		array[6] = new ModernPIDWithFloatValue(text, units, 5, 844, 5, 21, 4, (byte[] data) => data[24] * 16777216 + data[25] * 65536 + data[26] * 256 + data[27]);
		array[7] = new ModernPIDWithFloatValue(text, units, 6, 845, 6, 28, 4, (byte[] data) => data[28] * 16777216 + data[29] * 65536 + data[30] * 256 + data[31]);
		array[8] = new ModernPIDWithFloatValue(text, units, 7, 846, 7, 32, 4, (byte[] data) => data[32] * 16777216 + data[33] * 65536 + data[34] * 256 + data[35]);
		return array;
	}

	public static PID[] GetPID01BD()
	{
		string text = "01BD";
		PID[] array = new PID[9];
		UnitsHelper.Units units = UnitsHelper.Units.Wh;
		array[0] = new PIDWithFloatValueFormula(text, (byte[] data) => (data[1] * 16777216 + data[2] * 65536 + data[3] * 256 + data[4]) * 100, units)
		{
			Minimum = 0.0,
			Maximum = 1000000.0,
			Name = PID.GetResourceString("PID_" + text + "_0"),
			ShortName = PID.GetResourceString("PID_" + text + "_0"),
			Id = 847
		};
		array[1] = new ModernPIDWithFloatValue(text, units, 0, 848, 0, 5, 4, (byte[] data) => (data[5] * 16777216 + data[6] * 65536 + data[7] * 256 + data[8]) * 100);
		array[2] = new ModernPIDWithFloatValue(text, units, 1, 849, 1, 9, 4, (byte[] data) => (data[9] * 16777216 + data[10] * 65536 + data[11] * 256 + data[12]) * 100);
		array[3] = new ModernPIDWithFloatValue(text, units, 2, 850, 2, 13, 4, (byte[] data) => (data[13] * 16777216 + data[14] * 65536 + data[15] * 256 + data[16]) * 100);
		array[4] = new ModernPIDWithFloatValue(text, units, 3, 851, 3, 16, 4, (byte[] data) => (data[16] * 16777216 + data[17] * 65536 + data[18] * 256 + data[19]) * 100);
		array[5] = new ModernPIDWithFloatValue(text, units, 4, 852, 4, 20, 4, (byte[] data) => (data[20] * 16777216 + data[21] * 65536 + data[22] * 256 + data[23]) * 100);
		array[6] = new ModernPIDWithFloatValue(text, units, 5, 853, 5, 21, 4, (byte[] data) => (data[24] * 16777216 + data[25] * 65536 + data[26] * 256 + data[27]) * 100);
		array[7] = new ModernPIDWithFloatValue(text, units, 6, 854, 6, 28, 4, (byte[] data) => (data[28] * 16777216 + data[29] * 65536 + data[30] * 256 + data[31]) * 100);
		array[8] = new ModernPIDWithFloatValue(text, units, 7, 855, 7, 32, 4, (byte[] data) => (data[32] * 16777216 + data[33] * 65536 + data[34] * 256 + data[35]) * 100);
		return array;
	}

	public static PID[] GetPID01BE()
	{
		string text = "01BE";
		PID[] array = new PID[9];
		UnitsHelper.Units units = UnitsHelper.Units.percent;
		array[0] = new PIDWithFloatValueFormula(text, (byte[] data) => (double)(int)data[1] * 0.4, units)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text + "_0"),
			ShortName = PID.GetResourceString("PID_" + text + "_0"),
			Id = 856
		};
		array[1] = new ModernPIDWithFloatValue(text, units, 0, 857, 0, 2, 1, (byte[] data) => (double)(int)data[2] * 0.4);
		array[2] = new ModernPIDWithFloatValue(text, units, 1, 858, 1, 3, 1, (byte[] data) => (double)(int)data[3] * 0.4);
		array[3] = new ModernPIDWithFloatValue(text, units, 2, 859, 2, 4, 1, (byte[] data) => (double)(int)data[4] * 0.4);
		array[4] = new ModernPIDWithFloatValue(text, units, 3, 860, 3, 5, 1, (byte[] data) => (double)(int)data[5] * 0.4);
		array[5] = new ModernPIDWithFloatValue(text, units, 4, 861, 4, 6, 1, (byte[] data) => (double)(int)data[6] * 0.4);
		array[6] = new ModernPIDWithFloatValue(text, units, 5, 862, 5, 7, 1, (byte[] data) => (double)(int)data[7] * 0.4);
		array[7] = new ModernPIDWithFloatValue(text, units, 6, 863, 6, 8, 1, (byte[] data) => (double)(int)data[8] * 0.4);
		array[8] = new ModernPIDWithFloatValue(text, units, 7, 864, 7, 9, 1, (byte[] data) => (double)(int)data[9] * 0.4);
		return array;
	}

	public static PID[] GetPID01BF()
	{
		string text = "01BF";
		PID[] array = new PID[9];
		UnitsHelper.Units units = UnitsHelper.Units.percent;
		int num = 2;
		double multiplier = 1.0 / 640.0;
		double divider = 1.0;
		double offset = 0.0;
		array[0] = new PIDWithFloatValueFormula(text, (byte[] data) => (double)(data[1] * 256 + data[2]) * multiplier / divider + offset, units)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text + "_0"),
			ShortName = PID.GetResourceString("PID_" + text + "_0"),
			Id = 865
		};
		array[1] = new ModernPIDWithFloatValue(text, units, 0, 866, 0, 3, num, (byte[] data) => (double)(data[3] * 256 + data[4]) * multiplier / divider + offset);
		array[2] = new ModernPIDWithFloatValue(text, units, 1, 867, 1, 5, num, (byte[] data) => (double)(data[5] * 256 + data[6]) * multiplier / divider + offset);
		array[3] = new ModernPIDWithFloatValue(text, units, 2, 868, 2, 7, num, (byte[] data) => (double)(data[7] * 256 + data[8]) * multiplier / divider + offset);
		array[4] = new ModernPIDWithFloatValue(text, units, 3, 869, 3, 9, num, (byte[] data) => (double)(data[9] * 256 + data[10]) * multiplier / divider + offset);
		array[5] = new ModernPIDWithFloatValue(text, units, 4, 870, 4, 11, num, (byte[] data) => (double)(data[11] * 256 + data[12]) * multiplier / divider + offset);
		array[6] = new ModernPIDWithFloatValue(text, units, 5, 871, 5, 13, num, (byte[] data) => (double)(data[13] * 256 + data[14]) * multiplier / divider + offset);
		array[7] = new ModernPIDWithFloatValue(text, units, 6, 872, 6, 15, num, (byte[] data) => (double)(data[15] * 256 + data[16]) * multiplier / divider + offset);
		array[8] = new ModernPIDWithFloatValue(text, units, 7, 873, 7, 17, num, (byte[] data) => (double)(data[17] * 256 + data[18]) * multiplier / divider + offset);
		return array;
	}

	public static PID[] GetPID01C1()
	{
		string text = "01C1";
		PID[] array = new PID[9];
		UnitsHelper.Units units = UnitsHelper.Units.percent;
		int num = 2;
		double multiplier = 1.0 / 640.0;
		double divider = 1.0;
		double offset = 0.0;
		array[0] = new PIDWithFloatValueFormula(text, (byte[] data) => (double)(data[1] * 256 + data[2]) * multiplier / divider + offset, units)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text + "_0"),
			ShortName = PID.GetResourceString("PID_" + text + "_0"),
			Id = 874
		};
		array[1] = new ModernPIDWithFloatValue(text, units, 0, 875, 0, 3, num, (byte[] data) => (double)(data[3] * 256 + data[4]) * multiplier / divider + offset);
		array[2] = new ModernPIDWithFloatValue(text, units, 1, 876, 1, 5, num, (byte[] data) => (double)(data[5] * 256 + data[6]) * multiplier / divider + offset);
		array[3] = new ModernPIDWithFloatValue(text, units, 2, 877, 2, 7, num, (byte[] data) => (double)(data[7] * 256 + data[8]) * multiplier / divider + offset);
		array[4] = new ModernPIDWithFloatValue(text, units, 3, 878, 3, 9, num, (byte[] data) => (double)(data[9] * 256 + data[10]) * multiplier / divider + offset);
		array[5] = new ModernPIDWithFloatValue(text, units, 4, 879, 4, 11, num, (byte[] data) => (double)(data[11] * 256 + data[12]) * multiplier / divider + offset);
		array[6] = new ModernPIDWithFloatValue(text, units, 5, 880, 5, 13, num, (byte[] data) => (double)(data[13] * 256 + data[14]) * multiplier / divider + offset);
		array[7] = new ModernPIDWithFloatValue(text, units, 6, 881, 6, 15, num, (byte[] data) => (double)(data[15] * 256 + data[16]) * multiplier / divider + offset);
		array[8] = new ModernPIDWithFloatValue(text, units, 7, 882, 7, 17, num, (byte[] data) => (double)(data[17] * 256 + data[18]) * multiplier / divider + offset);
		return array;
	}

	public static PID[] GetPID01C2()
	{
		string text = "01C2";
		PID[] array = new PID[9];
		UnitsHelper.Units units = UnitsHelper.Units.kWh;
		int num = 3;
		double multiplier = 0.001;
		double divider = 1.0;
		double offset = 0.0;
		array[0] = new PIDWithFloatValueFormula(text, (byte[] data) => (double)(data[1] * 65536 + data[2] * 256 + data[3]) * multiplier / divider + offset, units)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text + "_0"),
			ShortName = PID.GetResourceString("PID_" + text + "_0"),
			Id = 883
		};
		array[1] = new ModernPIDWithFloatValue(text, units, 0, 884, 0, 4, num, (byte[] data) => (double)(data[4] * 65536 + data[5] * 256 + data[6]) * multiplier / divider + offset);
		array[2] = new ModernPIDWithFloatValue(text, units, 1, 885, 1, 7, num, (byte[] data) => (double)(data[7] * 65536 + data[8] * 256 + data[9]) * multiplier / divider + offset);
		array[3] = new ModernPIDWithFloatValue(text, units, 2, 886, 2, 10, num, (byte[] data) => (double)(data[10] * 65536 + data[11] * 256 + data[12]) * multiplier / divider + offset);
		array[4] = new ModernPIDWithFloatValue(text, units, 3, 887, 3, 13, num, (byte[] data) => (double)(data[13] * 65536 + data[14] * 256 + data[15]) * multiplier / divider + offset);
		array[5] = new ModernPIDWithFloatValue(text, units, 4, 888, 4, 16, num, (byte[] data) => (double)(data[16] * 65536 + data[17] * 256 + data[18]) * multiplier / divider + offset);
		array[6] = new ModernPIDWithFloatValue(text, units, 5, 889, 5, 19, num, (byte[] data) => (double)(data[19] * 65536 + data[20] * 256 + data[21]) * multiplier / divider + offset);
		array[7] = new ModernPIDWithFloatValue(text, units, 6, 890, 6, 22, num, (byte[] data) => (double)(data[22] * 65536 + data[23] * 256 + data[24]) * multiplier / divider + offset);
		array[8] = new ModernPIDWithFloatValue(text, units, 7, 899, 7, 25, num, (byte[] data) => (double)(data[25] * 65536 + data[26] * 256 + data[27]) * multiplier / divider + offset);
		return array;
	}

	public static PID[] GetPID01C3()
	{
		string command = "01C3";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 0, 891, 0, 1, 1, (byte[] data) => (double)(int)data[1] * 100.0 / 255.0),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 1, 892, 1, 2, 1, (byte[] data) => (double)(int)data[2] * 100.0 / 255.0)
		};
	}

	public static PID[] GetPID01C5()
	{
		string command = "01C5";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 0, 895, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.079),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 1, 896, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.079)
		};
	}

	public new static PID[] GetPID01CB()
	{
		string command = "01CB";
		return new PID[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 0, 897, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.01),
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 1, 898, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.01)
		};
	}
}
