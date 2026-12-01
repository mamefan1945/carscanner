using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using CarScannerMaui.ABRP;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS;

public class PIDWithFloatValueFormula : PID, IPIDFloatValue, IPID, INotifyPropertyChanged
{
	protected Func<byte[], double> Formula;

	private double _Value;

	private string _TextValueVariants;

	protected Dictionary<int, string> _TextValuesDict = new Dictionary<int, string>(0);

	protected static Func<byte[], double> TemperatureFormula = (byte[] data) => data[0] - 40;

	protected static Func<byte[], double> TrimFormula = (byte[] data) => (double)(data[0] - 128) * 100.0 / 128.0;

	internal static Func<byte[], double> ABFormula = (byte[] data) => data[0] * 256 + data[1];

	protected static Func<byte[], double> PercentFormula = (byte[] data) => (double)(int)data[0] * 100.0 / 255.0;

	private static Func<byte[], double> O2EasyFormulaVoltage = (byte[] data) => (double)(float)(int)data[0] * 0.005;

	private static Func<byte[], double> O2EasyFormulaTrim = (byte[] data) => (data[1] == byte.MaxValue) ? double.NaN : ((double)(data[1] - 128) * 100.0 / 128.0);

	private static Func<byte[], double> O2_WR_ABCD_Formula_EqRatio = (byte[] data) =>
	{
		double num = (int)data[0];
		num *= 256.0;
		num += (double)(int)data[1];
		num *= EquivalenceRatioScalingPerBit;
		if (SharedSettings.Current.ShowAirFuelBasedOnStoichiometric && SharedSettings.Current.FuelType == FuelTypes.Gasoline)
		{
			num *= 14.7;
		}
		return num;
	};

	private static Func<byte[], double> O2_WR_ABCD_Formula_Voltage = (byte[] data) => ((double)(int)data[2] * 256.0 + (double)(int)data[3]) * OxygenSensorVoltageScalingPerBit;

	private static Func<byte[], double> O2_WR_ABCD_Formula2_EqRatio = (byte[] data) =>
	{
		int num = (data[0] << 8) | data[1];
		if (num == 65535)
		{
			return double.NaN;
		}
		double num2 = (double)num * EquivalenceRatioScalingPerBit;
		if (SharedSettings.Current.ShowAirFuelBasedOnStoichiometric && SharedSettings.Current.FuelType == FuelTypes.Gasoline)
		{
			num2 *= 14.7;
		}
		return num2;
	};

	private static Func<byte[], double> O2_WR_ABCD_Formula2_Current = (byte[] data) => ((double)(int)data[2] * 256.0 + (double)(int)data[3] - 32768.0) * OxygenSensorCurrentScalingPerBit;

	private static Func<byte[], double> SecondaryOxygenSensorTrimBank1And2 = (byte[] data) => ((double)(int)data[0] - 128.0) * 100.0 / 128.0;

	private static Func<byte[], double> SecondaryOxygenSensorTrimBank3And4 = (byte[] data) => (data.Length >= 2) ? (((double)(int)data[1] - 128.0) * 100.0 / 128.0) : double.NaN;

	private const int IDS_OFFSET = 500000;

	protected const double NissanRPMMultiplier = 12.5;

	public UnitsHelper.Units Units { get; set; }

	public double Value
	{
		get
		{
			return _Value;
		}
		protected set
		{
			_Value = value;
			OnValueChanged();
		}
	}

	public static double EquivalenceRatioScalingPerBit { get; set; }

	public static double OxygenSensorVoltageScalingPerBit { get; set; }

	public static double OxygenSensorCurrentScalingPerBit { get; set; }

	public static double IntakeManifoldAbsolutPressureScalingPerBit { get; set; }

	public static double MAFScalingPerBit { get; set; }

	public string TextValueVariants
	{
		get
		{
			return _TextValueVariants;
		}
		set
		{
			if (_TextValueVariants != value)
			{
				_TextValueVariants = value;
				NotifyPropertyChanged("TextValueVariants");
			}
		}
	}

	public PIDWithFloatValueFormula(string Name, string Command, Func<byte[], double> Formula, UnitsHelper.Units unit)
		: base(Name, Command)
	{
		this.Formula = Formula;
		Units = unit;
	}

	public PIDWithFloatValueFormula(string Command, Func<byte[], double> Formula, UnitsHelper.Units unit)
		: base(PID.GetResourceString("PID_" + Command), Command)
	{
		this.Formula = Formula;
		Units = unit;
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		Value = Formula(data);
		if (ABRPRole != ABRPRoles.None && SharedSettings.Current.AbrpEnabled)
		{
			App.OBDReader?.CurrentCarData?.AbrpBuffer?.AddValueWithUnitsConversion(Value, Units, ABRPRole);
		}
	}

	public virtual Func<byte[], double> GetFormula()
	{
		return Formula;
	}

	public void SetValue(double d)
	{
		if (App.OBDReader != null)
		{
			TimeStamp = App.OBDReader.stopwatch.Elapsed;
		}
		else
		{
			TimeStamp = TimeSpan.Zero;
		}
		Value = d;
	}

	public void SendNaN()
	{
		TimeStamp = App.OBDReader.stopwatch.Elapsed;
		Value = double.NaN;
	}

	public static void ResetScalingToDefaults()
	{
		EquivalenceRatioScalingPerBit = 3.05E-05;
		OxygenSensorVoltageScalingPerBit = 0.000122;
		OxygenSensorCurrentScalingPerBit = 1.0 / 256.0;
		IntakeManifoldAbsolutPressureScalingPerBit = 1.0;
		MAFScalingPerBit = 0.01;
	}

	public string GetTextValueVariantOrNull(double value)
	{
		if (_TextValuesDict == null || _TextValuesDict.Count == 0)
		{
			return null;
		}
		int key = (int)value;
		if (_TextValuesDict.TryGetValue(key, out string value2))
		{
			return value2;
		}
		return null;
	}

	public static PIDWithFloatValueFormula PID0104_CalculatedEngineLoadValue()
	{
		return new PIDWithFloatValueFormula("0104", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 4,
			Role = Roles.LOAD_PCT
		};
	}

	public static PIDWithFloatValueFormula PID0105_EngineCoolantTemperature()
	{
		return new PIDWithFloatValueFormula("0105", TemperatureFormula, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 5,
			Role = Roles.Coolant,
			SkipCycles = 1
		};
	}

	public static PIDWithFloatValueFormula PID0106_STFTB1()
	{
		return new PIDWithFloatValueFormula("0106", TrimFormula, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Id = 6
		};
	}

	public static PIDWithFloatValueFormula PID0107_LTFTB1()
	{
		return new PIDWithFloatValueFormula("0107", TrimFormula, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Id = 7
		};
	}

	public static PIDWithFloatValueFormula PID0108_STFTB2()
	{
		return new PIDWithFloatValueFormula("0108", TrimFormula, UnitsHelper.Units.percent)
		{
			Minimum = 50.0,
			Maximum = 50.0,
			Id = 8
		};
	}

	public static PIDWithFloatValueFormula PID0109_LTFTB2()
	{
		return new PIDWithFloatValueFormula("0109", TrimFormula, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Id = 9
		};
	}

	public static PIDWithFloatValueFormula PID010A_FuelPressure()
	{
		return new PIDWithFloatValueFormula("010A", (byte[] data) => (double)(int)data[0] * 3.0, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 765.0,
			Id = 10
		};
	}

	public static PIDWithFloatValueFormula PID010B_IntakeManifoldAbsolutePressure()
	{
		return new PIDWithFloatValueFormula("010B", (byte[] data) => (double)(int)data[0] * IntakeManifoldAbsolutPressureScalingPerBit, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 255.0,
			Id = 11,
			Role = Roles.MAP
		};
	}

	public static PIDWithFloatValueFormula PID010C_EngineRPM()
	{
		return new PIDWithFloatValueFormula("010C", (byte[] data) =>
		{
			int num = data[0] * 256;
			num += data[1];
			if (!SharedSettings.Current.UseRPMFix)
			{
				num /= 4;
			}
			return num;
		}, UnitsHelper.Units.rpm)
		{
			Minimum = 0.0,
			Maximum = 7000.0,
			Id = 12,
			Role = Roles.RPM
		};
	}

	public static PIDWithFloatValueFormula PID010D_VehicleSpeed()
	{
		return new PIDWithFloatValueFormula("010D", (byte[] data) => (SharedSettings.Current.SpeedPID2Bytes && data.Length >= 2) ? ((double)(data[0] * 256 + data[1]) * SharedSettings.Current.SpeedCorrectionFactor) : ((double)(int)data[0] * SharedSettings.Current.SpeedCorrectionFactor), UnitsHelper.Units.kmh)
		{
			Minimum = 0.0,
			Maximum = 220.0,
			Id = 13,
			Role = Roles.Speed,
			ABRPRole = ABRPRoles.speed
		};
	}

	public static PIDWithFloatValueFormula PID010E_TimingAdvance()
	{
		return new PIDWithFloatValueFormula("010E", (byte[] data) => (double)(data[0] - 128) / 2.0, UnitsHelper.Units.grads)
		{
			Minimum = -64.0,
			Maximum = 64.0,
			ShortName = PID.GetResourceString("PID_010E_Short"),
			Id = 14
		};
	}

	public static PIDWithFloatValueFormula PID010F_IntakeAirTemperature()
	{
		return new PIDWithFloatValueFormula("010F", TemperatureFormula, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 15,
			Role = Roles.IAT
		};
	}

	public static PIDWithFloatValueFormula PID0110_MAFAirFlowRate()
	{
		return new PIDWithFloatValueFormula("0110", (byte[] data) => ((double)(data[0] * 256) + (double)(int)data[1]) * MAFScalingPerBit, UnitsHelper.Units.grams_sec)
		{
			Minimum = 0.0,
			Maximum = 655.35,
			Id = 16,
			Role = Roles.MAF
		};
	}

	public static PIDWithFloatValueFormula PID0111_ThrottlePosition()
	{
		return new PIDWithFloatValueFormula("0111", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 17,
			Role = Roles.Throttle
		};
	}

	public static PIDWithFloatValueFormula PID0121_DistanceTraveledWithMILLampOn()
	{
		return new PIDWithFloatValueFormula("0121", ABFormula, UnitsHelper.Units.km)
		{
			Minimum = 0.0,
			Maximum = 65535.0,
			Id = 41
		};
	}

	public static PIDWithFloatValueFormula PID0122_FuelRailPressure_RelativeToManifoldVacuum()
	{
		return new PIDWithFloatValueFormula("0122", (byte[] data) => ABFormula(data) * 0.079, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 5177.265,
			Id = 42
		};
	}

	public static PIDWithFloatValueFormula PID0123_FuelRailPressure_DieselOrGasolineDirectInject()
	{
		return new PIDWithFloatValueFormula("0123", (byte[] data) => ABFormula(data) * 10.0, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 655.35,
			Id = 43
		};
	}

	public static PIDWithFloatValueFormula PID012C_CommandedEGR()
	{
		return new PIDWithFloatValueFormula("012C", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 60
		};
	}

	public static PIDWithFloatValueFormula PID012D_EGRError()
	{
		return new PIDWithFloatValueFormula("012D", (byte[] data) => (double)(data[0] - 128) * 100.0 / 128.0, UnitsHelper.Units.percent)
		{
			Id = 61
		};
	}

	public static PIDWithFloatValueFormula PID012E_CommandedEvaporativePurge()
	{
		return new PIDWithFloatValueFormula("012E", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 62
		};
	}

	public static PIDWithFloatValueFormula PID012F_FuelLevelInput()
	{
		return new PIDWithFloatValueFormula("012F", (byte[] data) =>
		{
			if (SharedSettings.Current.UseLitersForVolume)
			{
				_ = SharedSettings.Current.FuelTankCapacity;
			}
			else if (SharedSettings.Current.UseUSGallon)
			{
				_ = SharedSettings.Current.FuelTankCapacity;
			}
			else
			{
				_ = SharedSettings.Current.FuelTankCapacity;
			}
			return (double)(int)data[0] * 100.0 / 255.0;
		}, UnitsHelper.Units.percent)
		{
			Id = 806,
			Role = Roles.FuelLevelInputPercent,
			Name = Translate.GetString("PID_012F") + " (%)",
			ShortName = Translate.GetString("PID_012F") + " (%)"
		};
	}

	public static PIDWithFloatValueFormula PID0130_WarmupsSinceCodesCleared()
	{
		return new PIDWithFloatValueFormula("0130", (byte[] data) => (int)data[0], UnitsHelper.Units.None)
		{
			Id = 64
		};
	}

	public static PIDWithFloatValueFormula PID0131_DistanceTraveledSinceCodesCleared()
	{
		return new PIDWithFloatValueFormula("0131", ABFormula, UnitsHelper.Units.km)
		{
			Id = 65
		};
	}

	public static PIDWithFloatValueFormula PID0132_EvapSystemVaporPressure()
	{
		return new PIDWithFloatValueFormula("0132", (byte[] data) =>
		{
			byte[] array = new byte[2]
			{
				data[0],
				data[1]
			};
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			return (double)BitConverter.ToInt16(array, 0) * 0.25;
		}, UnitsHelper.Units.Pa)
		{
			Id = 66
		};
	}

	public static PIDWithFloatValueFormula PID0133_BarometricPressure()
	{
		return new PIDWithFloatValueFormula("0133", (byte[] data) => (int)data[0], UnitsHelper.Units.kPa)
		{
			Id = 67,
			Role = Roles.BARO
		};
	}

	public static PIDWithFloatValueFormula PID013C_CatalystTemperatureB1S1()
	{
		return new PIDWithFloatValueFormula("013C", (byte[] data) => ABFormula(data) / 10.0 - 40.0, UnitsHelper.Units.celicium)
		{
			Id = 84
		};
	}

	public static PIDWithFloatValueFormula PID013D_CatalystTemperatureB2S1()
	{
		return new PIDWithFloatValueFormula("013D", (byte[] data) => ABFormula(data) / 10.0 - 40.0, UnitsHelper.Units.celicium)
		{
			Id = 85
		};
	}

	public static PIDWithFloatValueFormula PID013E_CatalystTemperatureB1S2()
	{
		return new PIDWithFloatValueFormula("013E", (byte[] data) => ABFormula(data) / 10.0 - 40.0, UnitsHelper.Units.celicium)
		{
			Id = 86
		};
	}

	public static PIDWithFloatValueFormula PID013F_CatalystTemperatureB2S2()
	{
		return new PIDWithFloatValueFormula("013F", (byte[] data) => ABFormula(data) / 10.0 - 40.0, UnitsHelper.Units.celicium)
		{
			Id = 87
		};
	}

	public static PIDWithFloatValueFormula PID0142_ControlModuleVoltage()
	{
		return new PIDWithFloatValueFormula("0142", (byte[] data) => ABFormula(data) / 1000.0, UnitsHelper.Units.volts)
		{
			Id = 90
		};
	}

	public static PIDWithFloatValueFormula PID0143_AbsoluteLoadValue()
	{
		return new PIDWithFloatValueFormula("0143", (byte[] data) => ABFormula(data) * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 91,
			Role = Roles.LOAD_ABS
		};
	}

	public static PIDWithFloatValueFormula PID0144_FuelAirCommandedEquivalenceRatio()
	{
		return new PIDWithFloatValueFormula("0144", (byte[] data) =>
		{
			double num = ABFormula(data) * EquivalenceRatioScalingPerBit;
			if (SharedSettings.Current.ShowAirFuelBasedOnStoichiometric && SharedSettings.Current.FuelType == FuelTypes.Gasoline)
			{
				num *= 14.64;
			}
			return num;
		}, UnitsHelper.Units.None)
		{
			Id = 92,
			Role = Roles.LAMBDA
		};
	}

	public static PIDWithFloatValueFormula PID0145_RelativeThrottlePosition()
	{
		return new PIDWithFloatValueFormula("0145", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 93,
			Role = Roles.Throttle
		};
	}

	public static PIDWithFloatValueFormula PID0146_AmbientAirTemperature()
	{
		return new PIDWithFloatValueFormula("0146", TemperatureFormula, UnitsHelper.Units.celicium)
		{
			Id = 94,
			Role = Roles.AMBIENT_TEMP,
			ABRPRole = ABRPRoles.externalTemperature
		};
	}

	public static PIDWithFloatValueFormula PID0147_AbsoluteThrottlePositionB()
	{
		return new PIDWithFloatValueFormula("0147", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 95,
			Role = Roles.Throttle
		};
	}

	public static PIDWithFloatValueFormula PID0148_AbsoluteThrottlePositionC()
	{
		return new PIDWithFloatValueFormula("0148", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 96,
			Role = Roles.Throttle
		};
	}

	public static PIDWithFloatValueFormula PID0149_AbsolutePedalPositionD()
	{
		return new PIDWithFloatValueFormula("0149", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 97,
			Role = Roles.AcceleratorPedalPosition
		};
	}

	public static PIDWithFloatValueFormula PID014A_AbsolutePedalPositionE()
	{
		return new PIDWithFloatValueFormula("014A", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 98,
			Role = Roles.AcceleratorPedalPosition
		};
	}

	public static PIDWithFloatValueFormula PID014B_AbsolutePedalPositionF()
	{
		return new PIDWithFloatValueFormula("014B", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 99,
			Role = Roles.AcceleratorPedalPosition
		};
	}

	public static PIDWithFloatValueFormula PID014C_CommandedThrottleActuator()
	{
		return new PIDWithFloatValueFormula("014C", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 100
		};
	}

	public static PIDWithFloatValueFormula PID0150_MaximumValueForAirFlowRateFromMassAirFlowSensor()
	{
		return new PIDWithFloatValueFormula("0150", (byte[] data) => (double)(int)data[0] * 10.0 / 65535.0, UnitsHelper.Units.grams_sec)
		{
			Id = 105
		};
	}

	public static PIDWithFloatValueFormula PID0152_EthanolFuelPercent()
	{
		return new PIDWithFloatValueFormula("0152", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 107
		};
	}

	public static PIDWithFloatValueFormula PID0153_AbsoluteEvapSystemVaporPressure()
	{
		return new PIDWithFloatValueFormula("0153", (byte[] data) => ABFormula(data) / 200.0, UnitsHelper.Units.kPa)
		{
			Id = 108
		};
	}

	public static PIDWithFloatValueFormula PID0154_EvapSystemVaporPressure()
	{
		return new PIDWithFloatValueFormula("0154", (byte[] data) =>
		{
			byte[] array = new byte[2]
			{
				data[0],
				data[1]
			};
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			return BitConverter.ToInt16(data, 0);
		}, UnitsHelper.Units.Pa)
		{
			Id = 109
		};
	}

	public static PIDWithFloatValueFormula PID0159_FuelRailPressureAbsolute()
	{
		return new PIDWithFloatValueFormula("0159", (byte[] data) => ABFormula(data) * 10.0, UnitsHelper.Units.kPa)
		{
			Id = 118
		};
	}

	public static PIDWithFloatValueFormula PID015A_RelativeAcceleratorPedalPosition()
	{
		return new PIDWithFloatValueFormula("015A", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 119
		};
	}

	public static PIDWithFloatValueFormula PID015B_HybridBatteryPackRemainingLife()
	{
		return new PIDWithFloatValueFormula("015B", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Id = 120,
			ABRPRole = ABRPRoles.soc
		};
	}

	public static PIDWithFloatValueFormula PID015C_EngineOilTemperature()
	{
		return new PIDWithFloatValueFormula("015C", TemperatureFormula, UnitsHelper.Units.celicium)
		{
			Id = 121
		};
	}

	public static PIDWithFloatValueFormula PID015D_FuelInjectionTiming()
	{
		return new PIDWithFloatValueFormula("015D", (byte[] data) => (ABFormula(data) - 26880.0) / 128.0, UnitsHelper.Units.grads)
		{
			Id = 122,
			Role = Roles.None
		};
	}

	public static PIDWithFloatValueFormula PID015E_EngineFuelRate()
	{
		return new PIDWithFloatValueFormula("015E", (byte[] data) => ABFormula(data) * 0.05000000074505806, UnitsHelper.Units.Lh)
		{
			Id = 123,
			Role = Roles.InstantFuelRate
		};
	}

	public static PIDWithFloatValueFormula PID0161_DriversDemandEnginePercentTorque()
	{
		return new PIDWithFloatValueFormula("0161", (byte[] data) => data[0] - 125, UnitsHelper.Units.percent)
		{
			Id = 125
		};
	}

	public static PIDWithFloatValueFormula PID0162_ActualEnginePercentTorque()
	{
		return new PIDWithFloatValueFormula("0162", (byte[] data) => data[0] - 125, UnitsHelper.Units.percent)
		{
			Id = 126
		};
	}

	public static PIDWithFloatValueFormula PID0163_EngineReferenceTorque()
	{
		return new PIDWithFloatValueFormula("0163", ABFormula, UnitsHelper.Units.Nm)
		{
			Id = 127,
			Role = Roles.EngineTorque
		};
	}

	public static PIDWithFloatValueFormula PIDATRV_OBDVoltage()
	{
		return new PID_ATRV();
	}

	public static PIDWithFloatValueFormula PID0114_O2S1B1_Voltage()
	{
		string text = "0114";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaVoltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 20,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0114_O2S1B1_Trim()
	{
		string text = "0114";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaTrim, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_STFT"),
			Id = 21,
			ShortName = PID.GetResourceString("PID_" + text + "_Trim_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0115_O2S2B1_Voltage()
	{
		string text = "0115";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaVoltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 22,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0115_O2S2B1_Trim()
	{
		string text = "0115";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaTrim, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_STFT"),
			Id = 23,
			ShortName = PID.GetResourceString("PID_" + text + "_Trim_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0116_O2S3B1_Voltage()
	{
		string text = "0116";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaVoltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 24,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0116_O2S3B1_Trim()
	{
		string text = "0116";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaTrim, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_STFT"),
			Id = 25,
			ShortName = PID.GetResourceString("PID_" + text + "_Trim_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0117_O2S4B1_Voltage()
	{
		string text = "0117";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaVoltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 26,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0117_O2S4B1_Trim()
	{
		string text = "0117";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaTrim, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_STFT"),
			Id = 27,
			ShortName = PID.GetResourceString("PID_" + text + "_Trim_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0118_O2S1B2_Voltage()
	{
		string text = "0118";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaVoltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 28,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0118_O2S1B2_Trim()
	{
		string text = "0118";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaTrim, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_STFT"),
			Id = 29,
			ShortName = PID.GetResourceString("PID_" + text + "_Trim_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0119_O2S2B2_Voltage()
	{
		string text = "0119";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaVoltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 30,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0119_O2S2B2_Trim()
	{
		string text = "0119";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaTrim, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_STFT"),
			Id = 31,
			ShortName = PID.GetResourceString("PID_" + text + "_Trim_Short")
		};
	}

	public static PIDWithFloatValueFormula PID011A_O2S3B2_Voltage()
	{
		string text = "011A";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaVoltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 32,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID011A_O2S3B2_Trim()
	{
		string text = "011A";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaTrim, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_STFT"),
			Id = 33,
			ShortName = PID.GetResourceString("PID_" + text + "_Trim_Short")
		};
	}

	public static PIDWithFloatValueFormula PID011B_O2S4B2_Voltage()
	{
		string text = "011B";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaVoltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 34,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID011B_O2S4B2_Trim()
	{
		string text = "011B";
		return new PIDWithFloatValueFormula(text, O2EasyFormulaTrim, UnitsHelper.Units.percent)
		{
			Minimum = -50.0,
			Maximum = 50.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_STFT"),
			Id = 35,
			ShortName = PID.GetResourceString("PID_" + text + "_Trim_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0124_O2S1WR_EqRatio()
	{
		string text = "0124";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 44,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0124_O2S1WR_Voltage()
	{
		string text = "0124";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_Voltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 8.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 45,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0125_O2S2WR_EqRatio()
	{
		string text = "0125";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 46,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0125_O2S2WR_Voltage()
	{
		string text = "0125";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_Voltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 8.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 47,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0126_O2S3WR_EqRatio()
	{
		string text = "0126";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 48,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0126_O2S3WR_Voltage()
	{
		string text = "0126";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_Voltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 8.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 49,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0127_O2S4WR_EqRatio()
	{
		string text = "0127";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 50,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0127_O2S4WR_Voltage()
	{
		string text = "0127";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_Voltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 8.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 51,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0128_O2S5WR_EqRatio()
	{
		string text = "0128";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 52,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0128_O2S5WR_Voltage()
	{
		string text = "0128";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_Voltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 8.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 53,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0129_O2S4WR_EqRatio()
	{
		string text = "0129";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 54,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0129_O2S4WR_Voltage()
	{
		string text = "0129";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_Voltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 8.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 55,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID012A_O2S7WR_EqRatio()
	{
		string text = "012A";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 56,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID012A_O2S7WR_Voltage()
	{
		string text = "012A";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_Voltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 8.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 57,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID012B_O2S8WR_EqRatio()
	{
		string text = "012B";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 58,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID012B_O2S8WR_Voltage()
	{
		string text = "012B";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula_Voltage, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 8.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_Voltage"),
			Id = 59,
			ShortName = PID.GetResourceString("PID_" + text + "_Volt_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0134_O2S1WR_CurrentmA()
	{
		string text = "0134";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_Current, UnitsHelper.Units.mA)
		{
			Minimum = -128.0,
			Maximum = 128.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_CurrentmA"),
			Id = 68,
			ShortName = PID.GetResourceString("PID_" + text + "_Current_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0134_O2S1WR_EqRatio()
	{
		string text = "0134";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 69,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0135_O2S2WR_CurrentmA()
	{
		string text = "0135";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_Current, UnitsHelper.Units.mA)
		{
			Minimum = -128.0,
			Maximum = 128.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_CurrentmA"),
			Id = 70,
			ShortName = PID.GetResourceString("PID_" + text + "_Current_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0135_O2S2WR_EqRatio()
	{
		string text = "0135";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 71,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0136_O2S3WR_CurrentmA()
	{
		string text = "0136";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_Current, UnitsHelper.Units.mA)
		{
			Minimum = -128.0,
			Maximum = 128.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_CurrentmA"),
			Id = 72,
			ShortName = PID.GetResourceString("PID_" + text + "_Current_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0136_O2S3WR_EqRatio()
	{
		string text = "0136";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 73,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0137_O2S4WR_CurrentmA()
	{
		string text = "0137";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_Current, UnitsHelper.Units.mA)
		{
			Minimum = -128.0,
			Maximum = 128.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_CurrentmA"),
			Id = 74,
			ShortName = PID.GetResourceString("PID_" + text + "_Current_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0137_O2S4WR_EqRatio()
	{
		string text = "0137";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 75,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0138_O2S5WR_CurrentmA()
	{
		string text = "0138";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_Current, UnitsHelper.Units.mA)
		{
			Minimum = -128.0,
			Maximum = 128.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_CurrentmA"),
			Id = 76,
			ShortName = PID.GetResourceString("PID_" + text + "_Current_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0138_O2S5WR_EqRatio()
	{
		string text = "0138";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 77,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0139_O2S6WR_CurrentmA()
	{
		string text = "0139";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_Current, UnitsHelper.Units.mA)
		{
			Minimum = -128.0,
			Maximum = 128.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_CurrentmA"),
			Id = 78,
			ShortName = PID.GetResourceString("PID_" + text + "_Current_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0139_O2S6WR_EqRatio()
	{
		string text = "0139";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 79,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID013A_O2S7WR_CurrentmA()
	{
		string text = "013A";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_Current, UnitsHelper.Units.mA)
		{
			Minimum = -128.0,
			Maximum = 128.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_CurrentmA"),
			Id = 80,
			ShortName = PID.GetResourceString("PID_" + text + "_Current_Short")
		};
	}

	public static PIDWithFloatValueFormula PID013A_O2S7WR_EqRatio()
	{
		string text = "013A";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 81,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID013B_O2S8WR_CurrentmA()
	{
		string text = "013B";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_Current, UnitsHelper.Units.mA)
		{
			Minimum = -128.0,
			Maximum = 128.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_CurrentmA"),
			Id = 82,
			ShortName = PID.GetResourceString("PID_" + text + "_Current_Short")
		};
	}

	public static PIDWithFloatValueFormula PID013B_O2S8WR_EqRatio()
	{
		string text = "013B";
		return new PIDWithFloatValueFormula(text, O2_WR_ABCD_Formula2_EqRatio, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 2.0,
			Name = PID.GetResourceString("PID_" + text) + " " + PID.GetResourceString("PID_EquivalenceRatio"),
			Id = 83,
			Role = Roles.LAMBDA,
			ShortName = PID.GetResourceString("PID_" + text + "_Eq_Short")
		};
	}

	public static PIDWithFloatValueFormula PID0155_ShortTermSecondaryOxygenSensorTrimB1()
	{
		string text = "0155";
		PIDWithFloatValueFormula pIDWithFloatValueFormula = new PIDWithFloatValueFormula(text, SecondaryOxygenSensorTrimBank1And2, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text) + " Bank 1",
			Id = 110
		};
		pIDWithFloatValueFormula.ShortName = pIDWithFloatValueFormula.Name;
		return pIDWithFloatValueFormula;
	}

	public static PIDWithFloatValueFormula PID0155_ShortTermSecondaryOxygenSensorTrimB3()
	{
		string text = "0155";
		PIDWithFloatValueFormula pIDWithFloatValueFormula = new PIDWithFloatValueFormula(text, SecondaryOxygenSensorTrimBank3And4, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text) + " Bank 3",
			Id = 111
		};
		pIDWithFloatValueFormula.ShortName = pIDWithFloatValueFormula.Name;
		return pIDWithFloatValueFormula;
	}

	public static PIDWithFloatValueFormula PID0156_LongTermSecondaryOxygenSensorTrimB1()
	{
		string text = "0156";
		PIDWithFloatValueFormula pIDWithFloatValueFormula = new PIDWithFloatValueFormula(text, SecondaryOxygenSensorTrimBank1And2, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text) + " Bank 1",
			Id = 112
		};
		pIDWithFloatValueFormula.ShortName = pIDWithFloatValueFormula.Name;
		return pIDWithFloatValueFormula;
	}

	public static PIDWithFloatValueFormula PID0156_LongTermSecondaryOxygenSensorTrimB3()
	{
		string text = "0156";
		PIDWithFloatValueFormula pIDWithFloatValueFormula = new PIDWithFloatValueFormula(text, SecondaryOxygenSensorTrimBank3And4, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text) + " Bank 3",
			Id = 113
		};
		pIDWithFloatValueFormula.ShortName = pIDWithFloatValueFormula.Name;
		return pIDWithFloatValueFormula;
	}

	public static PIDWithFloatValueFormula PID0157_ShortTermSecondaryOxygenSensorTrimB2()
	{
		string text = "0157";
		PIDWithFloatValueFormula pIDWithFloatValueFormula = new PIDWithFloatValueFormula(text, SecondaryOxygenSensorTrimBank1And2, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text) + " Bank 2",
			Id = 114
		};
		pIDWithFloatValueFormula.ShortName = pIDWithFloatValueFormula.Name;
		return pIDWithFloatValueFormula;
	}

	public static PIDWithFloatValueFormula PID0157_ShortTermSecondaryOxygenSensorTrimB4()
	{
		string text = "0157";
		PIDWithFloatValueFormula pIDWithFloatValueFormula = new PIDWithFloatValueFormula(text, SecondaryOxygenSensorTrimBank3And4, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text) + " Bank 4",
			Id = 115
		};
		pIDWithFloatValueFormula.ShortName = pIDWithFloatValueFormula.Name;
		return pIDWithFloatValueFormula;
	}

	public static PIDWithFloatValueFormula PID0158_LongTermSecondaryOxygenSensorTrimB2()
	{
		string text = "0158";
		PIDWithFloatValueFormula pIDWithFloatValueFormula = new PIDWithFloatValueFormula(text, SecondaryOxygenSensorTrimBank1And2, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text) + " Bank 2",
			Id = 116
		};
		pIDWithFloatValueFormula.ShortName = pIDWithFloatValueFormula.Name;
		return pIDWithFloatValueFormula;
	}

	public static PIDWithFloatValueFormula PID0158_LongTermSecondaryOxygenSensorTrimB4()
	{
		string text = "0158";
		PIDWithFloatValueFormula pIDWithFloatValueFormula = new PIDWithFloatValueFormula(text, SecondaryOxygenSensorTrimBank3And4, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_" + text) + " Bank 4",
			Id = 117
		};
		pIDWithFloatValueFormula.ShortName = pIDWithFloatValueFormula.Name;
		return pIDWithFloatValueFormula;
	}

	public static PIDWithFloatValueFormula PID0164_EnginePercentTorqueDataAtIdle()
	{
		return new PIDWithFloatValueFormula("0164", (byte[] data) => data[0] - 125, UnitsHelper.Units.percent)
		{
			Minimum = -125.0,
			Maximum = 125.0,
			Name = PID.GetResourceString("PID_0164_1"),
			ShortName = PID.GetResourceString("PID_0164_1_Short"),
			Id = 128
		};
	}

	public static PIDWithFloatValueFormula PID0164_EnginePercentTorqueDataAtPoint2()
	{
		return new PIDWithFloatValueFormula("0164", (byte[] data) => data[1] - 125, UnitsHelper.Units.percent)
		{
			Minimum = -125.0,
			Maximum = 125.0,
			Name = PID.GetResourceString("PID_0164_2"),
			ShortName = PID.GetResourceString("PID_0164_2_Short"),
			Id = 129
		};
	}

	public static PIDWithFloatValueFormula PID0164_EnginePercentTorqueDataAtPoint3()
	{
		return new PIDWithFloatValueFormula("0164", (byte[] data) => data[2] - 125, UnitsHelper.Units.percent)
		{
			Minimum = -125.0,
			Maximum = 125.0,
			Name = PID.GetResourceString("PID_0164_3"),
			ShortName = PID.GetResourceString("PID_0164_3_Short"),
			Id = 130
		};
	}

	public static PIDWithFloatValueFormula PID0164_EnginePercentTorqueDataAtPoint4()
	{
		return new PIDWithFloatValueFormula("0164", (byte[] data) => data[3] - 125, UnitsHelper.Units.percent)
		{
			Minimum = -125.0,
			Maximum = 125.0,
			Name = PID.GetResourceString("PID_0164_4"),
			ShortName = PID.GetResourceString("PID_0164_4_Short"),
			Id = 131
		};
	}

	public static PIDWithFloatValueFormula PID0164_EnginePercentTorqueDataAtPoint5()
	{
		return new PIDWithFloatValueFormula("0164", (byte[] data) => data[4] - 125, UnitsHelper.Units.percent)
		{
			Minimum = -125.0,
			Maximum = 125.0,
			Name = PID.GetResourceString("PID_0164_5"),
			ShortName = PID.GetResourceString("PID_0164_5_Short"),
			Id = 132
		};
	}

	public static PIDWithFloatValueFormula PID0166_MAFSensorA()
	{
		return new PIDWithFloatValueFormula("0166", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(data[1] * 256 + data[2]) * (1.0 / 32.0)) : double.NaN;
		}, UnitsHelper.Units.grams_sec)
		{
			Minimum = 0.0,
			Maximum = 2050.0,
			Name = PID.GetResourceString("PID_0166_A"),
			ShortName = PID.GetResourceString("PID_0166_A_Short"),
			Id = 133,
			Role = Roles.MAF
		};
	}

	public static PIDWithFloatValueFormula PID0166_MAFSensorB()
	{
		return new PIDWithFloatValueFormula("0166", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4]) * (1.0 / 32.0)) : double.NaN;
		}, UnitsHelper.Units.grams_sec)
		{
			Minimum = 0.0,
			Maximum = 2050.0,
			Name = PID.GetResourceString("PID_0166_B"),
			ShortName = PID.GetResourceString("PID_0166_B_Short"),
			Id = 134,
			Role = Roles.MAF
		};
	}

	public static PIDWithFloatValueFormula PID0167_ECTSensorA()
	{
		return new PIDWithFloatValueFormula("0167", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(data[1] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Name = PID.GetResourceString("PID_0105") + " (A)",
			ShortName = PID.GetResourceString("PID_0105") + " (A)",
			Id = 135,
			Role = Roles.Coolant
		};
	}

	public static PIDWithFloatValueFormula PID0167_ECTSensorB()
	{
		return new PIDWithFloatValueFormula("0167", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(data[2] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Name = PID.GetResourceString("PID_0105") + " (B)",
			ShortName = PID.GetResourceString("PID_0105") + " (B)",
			Id = 136,
			Role = Roles.Coolant
		};
	}

	public static PIDWithFloatValueFormula PID0168_IATSensorB1S1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_010F") + " B1S1", "0168", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(data[1] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 137,
			Role = Roles.IAT
		};
	}

	public static PIDWithFloatValueFormula PID0168_IATSensorB1S2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_010F") + " B1S2", "0168", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(data[2] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 138,
			Role = Roles.IAT
		};
	}

	public static PIDWithFloatValueFormula PID0168_IATSensorB1S3()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_010F") + " B1S3", "0168", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 3) ? ((double)(data[3] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 139,
			Role = Roles.IAT
		};
	}

	public static PIDWithFloatValueFormula PID0168_IATSensorB2S1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_010F") + " B2S1", "0168", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(data[4] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 140,
			Role = Roles.IAT
		};
	}

	public static PIDWithFloatValueFormula PID0168_IATSensorB2S2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_010F") + " B2S2", "0168", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 5)) && data.Length > 5) ? ((double)(data[5] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 141,
			Role = Roles.IAT
		};
	}

	public static PIDWithFloatValueFormula PID0168_IATSensorB2S3()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_010F") + " B2S3", "0168", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 6)) && data.Length > 6) ? ((double)(data[6] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 142,
			Role = Roles.IAT
		};
	}

	public static PIDWithFloatValueFormula PID0169_CommandedEGRDutyCycleA()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_012C") + " (A)", "0169", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(int)data[1] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 143
		};
	}

	public static PIDWithFloatValueFormula PID0169_ActualEGRDutyCycleA()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0169_ActualEGR") + " (A)", "0169", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_0_7(data[0], 1)) && data.Length > 2) ? ((double)(int)data[2] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 144
		};
	}

	public static PIDWithFloatValueFormula PID0169_EGRErrorA()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_012D") + " (A)", "0169", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 3) ? ((double)(data[3] - 128) * 100.0 / 128.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Id = 145
		};
	}

	public static PIDWithFloatValueFormula PID0169_CommandedEGRDutyCycleB()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_012C") + " (B)", "0169", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(int)data[4] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 146
		};
	}

	public static PIDWithFloatValueFormula PID0169_ActualEGRDutyCycleB()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0169_ActualEGR") + " (B)", "0169", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 5)) && data.Length > 5) ? ((double)(int)data[5] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 147
		};
	}

	public static PIDWithFloatValueFormula PID0169_EGRErrorB()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_012D") + " (B)", "0169", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 6)) && data.Length > 6) ? ((double)(data[6] - 128) * 100.0 / 128.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Id = 148
		};
	}

	public static PIDWithFloatValueFormula PID016A_CommandedIntakeAirFlowAControl()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016A_1"), "016A", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(int)data[1] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 149
		};
	}

	public static PIDWithFloatValueFormula PID016A_RelativeIntakeAirFlowAPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016A_2"), "016A", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(int)data[2] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 150
		};
	}

	public static PIDWithFloatValueFormula PID016A_CommandedIntakeAirFlowBControl()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016A_3"), "016A", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 3) ? ((double)(int)data[3] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 151
		};
	}

	public static PIDWithFloatValueFormula PID016A_RelativeIntakeAirFlowBPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016A_4"), "016A", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(int)data[4] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 152
		};
	}

	public static PIDWithFloatValueFormula PID016B_ExhaustGasRecirculationTempBank1Sensor1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016B_1"), "016B", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(data[1] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 153
		};
	}

	public static PIDWithFloatValueFormula PID016B_ExhaustGasRecirculationTempBank1Sensor2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016B_2"), "016B", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(data[2] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 154
		};
	}

	public static PIDWithFloatValueFormula PID016B_ExhaustGasRecirculationTempBank2Sensor1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016B_3"), "016B", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 3) ? ((double)(data[3] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 155
		};
	}

	public static PIDWithFloatValueFormula PID016B_ExhaustGasRecirculationTempBank2Sensor2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016B_4"), "016B", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(data[4] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 156
		};
	}

	public static PIDWithFloatValueFormula PID016C_CommandedThrottleActuatorAControl()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016C_1"), "016C", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(int)data[1] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 157
		};
	}

	public static PIDWithFloatValueFormula PID016C_RelativeThrottleAPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016C_2"), "016C", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(int)data[2] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 158,
			Role = Roles.Throttle
		};
	}

	public static PIDWithFloatValueFormula PID016C_CommandedThrottleActuatorBControl()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016C_3"), "016C", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 3) ? ((double)(int)data[3] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 159
		};
	}

	public static PIDWithFloatValueFormula PID016C_RelativeThrottleBPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016C_4"), "016C", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(int)data[4] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 160,
			Role = Roles.Throttle
		};
	}

	public static PIDWithFloatValueFormula PID016D_CommandedFuelRailPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016D_1"), "016D", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)((data[1] * 256 + data[2]) * 10)) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 655350.0,
			Id = 161
		};
	}

	public static PIDWithFloatValueFormula PID016D_FuelRailPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016D_2"), "016D", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)((data[3] * 256 + data[4]) * 10)) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 655350.0,
			Id = 162
		};
	}

	public static PIDWithFloatValueFormula PID016D_FuelRailTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016D_3"), "016D", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 5) ? ((double)(data[5] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 163
		};
	}

	public static PIDWithFloatValueFormula PID016E_CommandedInjectionControlPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016E_1"), "016E", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)((data[1] * 256 + data[2]) * 10)) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 655350.0,
			Id = 164
		};
	}

	public static PIDWithFloatValueFormula PID016E_InjectionControlPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016E_2"), "016E", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)((data[3] * 256 + data[4]) * 10)) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 655350.0,
			Id = 165
		};
	}

	public static PIDWithFloatValueFormula PID016F_TurbochargerCompressorInletPressureSensorA()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016F_1"), "016F", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(int)data[1]) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 255.0,
			Id = 166
		};
	}

	public static PIDWithFloatValueFormula PID016F_TurbochargerCompressorInletPressureSensorB()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_016F_2"), "016F", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(int)data[2]) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 255.0,
			Id = 167
		};
	}

	public static PIDWithFloatValueFormula PID0170_CommandedBoostPressureA()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0170_1"), "0170", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(data[1] * 256 + data[2]) * (1.0 / 32.0)) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 2050.0,
			Id = 168
		};
	}

	public static PIDWithFloatValueFormula PID0170_BoostPressureSensorA()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0170_2"), "0170", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4]) * (1.0 / 32.0)) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 2050.0,
			Id = 169
		};
	}

	public static PIDWithFloatValueFormula PID0170_CommandedBoostPressureB()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0170_3"), "0170", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 6) ? ((double)(data[5] * 256 + data[6]) * (1.0 / 32.0)) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 2050.0,
			Id = 170
		};
	}

	public static PIDWithFloatValueFormula PID0170_BoostPressureSensorB()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0170_4"), "0170", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 8) ? ((double)(data[7] * 256 + data[8]) * (1.0 / 32.0)) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 2050.0,
			Id = 171
		};
	}

	public static PIDWithFloatValueFormula PID0171_CommandedVariableGeometryTurboAPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0171_1"), "0171", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(int)data[1] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 172
		};
	}

	public static PIDWithFloatValueFormula PID0171_VariableGeometryTurboAPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0171_2"), "0171", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(int)data[2] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 173
		};
	}

	public static PIDWithFloatValueFormula PID0171_CommandedVariableGeometryTurboBPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0171_3"), "0171", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 1) ? ((double)(int)data[1] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 174
		};
	}

	public static PIDWithFloatValueFormula PID0171_VariableGeometryTurboBPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0171_4"), "0171", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(int)data[4] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 175
		};
	}

	public static PIDWithFloatValueFormula PID0172_CommandedWastegateAPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0172_1"), "0172", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(int)data[1] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 176
		};
	}

	public static PIDWithFloatValueFormula PID0172_WastegateAPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0172_2"), "0172", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(int)data[2] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 177
		};
	}

	public static PIDWithFloatValueFormula PID0172_CommandedWastegateBPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0172_3"), "0172", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 3) ? ((double)(int)data[3] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 178
		};
	}

	public static PIDWithFloatValueFormula PID0172_WastegateBPosition()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0172_4"), "0172", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(int)data[4] * 100.0 / 255.0) : double.NaN;
		}, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 179
		};
	}

	public static PIDWithFloatValueFormula PID0173_ExhaustPressureSensorBank1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0173_1"), "0173", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length >= 3) ? ((double)(data[1] * 256 + data[2]) * 0.01) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 660.0,
			Id = 180
		};
	}

	public static PIDWithFloatValueFormula PID0173_ExhaustPressureSensorBank2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0173_2"), "0173", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length >= 5) ? ((double)(data[3] * 256 + data[4]) * 0.01) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 660.0,
			Id = 181
		};
	}

	public static PIDWithFloatValueFormula PID0174_TurbochargerARPM()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0174_1"), "0174", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(data[1] * 256 + data[2])) : double.NaN;
		}, UnitsHelper.Units.rpm)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			Id = 182
		};
	}

	public static PIDWithFloatValueFormula PID0174_TurbochargerBRPM()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0174_2"), "0174", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4])) : double.NaN;
		}, UnitsHelper.Units.rpm)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			Id = 183
		};
	}

	public static PIDWithFloatValueFormula PID0175_TurbochargerACompressorInletTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0175_1"), "0175", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(data[1] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 184
		};
	}

	public static PIDWithFloatValueFormula PID0175_TurbochargerACompressorOutletTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0175_2"), "0175", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(data[2] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 185
		};
	}

	public static PIDWithFloatValueFormula PID0175_TurbochargerATurbineInletTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0175_3"), "0175", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 186
		};
	}

	public static PIDWithFloatValueFormula PID0175_TurbochargerATurbineOutletTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0175_4"), "0175", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 6) ? ((double)(data[5] * 256 + data[6]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 187
		};
	}

	public static PIDWithFloatValueFormula PID0176_TurbochargerBCompressorInletTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0176_1"), "0176", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(data[1] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 188
		};
	}

	public static PIDWithFloatValueFormula PID0176_TurbochargerBCompressorOutletTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0176_2"), "0176", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(data[2] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 215.0,
			Id = 189
		};
	}

	public static PIDWithFloatValueFormula PID0176_TurbochargerBTurbineInletTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0176_3"), "0176", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 190
		};
	}

	public static PIDWithFloatValueFormula PID0176_TurbochargerBTurbineOutletTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0176_4"), "0176", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 6) ? ((double)(data[5] * 256 + data[6]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 191
		};
	}

	public static PIDWithFloatValueFormula PID0177_ChargeAirCoolerTemperatureBank1Sensor1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0177_1"), "0177", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(data[1] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 192
		};
	}

	public static PIDWithFloatValueFormula PID0177_ChargeAirCoolerTemperatureBank1Sensor2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0177_2"), "0177", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 2) ? ((double)(data[2] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 193
		};
	}

	public static PIDWithFloatValueFormula PID0177_ChargeAirCoolerTemperatureBank2Sensor1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0177_3"), "0177", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 3) ? ((double)(data[3] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 194
		};
	}

	public static PIDWithFloatValueFormula PID0177_ChargeAirCoolerTemperatureBank2Sensor2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0177_4"), "0177", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(data[4] - 40)) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 195
		};
	}

	public static PIDWithFloatValueFormula PID0178_ExhaustGasTemperatureBank1Sensor1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0178_1"), "0178", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(data[1] * 256 + data[2]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 196
		};
	}

	public static PIDWithFloatValueFormula PID0178_ExhaustGasTemperatureBank1Sensor2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0178_2"), "0178", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 197
		};
	}

	public static PIDWithFloatValueFormula PID0178_ExhaustGasTemperatureBank1Sensor3()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0178_3"), "0178", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 6) ? ((double)(data[5] * 256 + data[6]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 198
		};
	}

	public static PIDWithFloatValueFormula PID0178_ExhaustGasTemperatureBank1Sensor4()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0178_4"), "0178", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 8) ? ((double)(data[7] * 256 + data[8]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 199
		};
	}

	public static PIDWithFloatValueFormula PID0179_ExhaustGasTemperatureBank2Sensor1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0179_1"), "0179", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 3) ? ((double)(data[1] * 256 + data[2]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 200
		};
	}

	public static PIDWithFloatValueFormula PID0179_ExhaustGasTemperatureBank2Sensor2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0179_2"), "0179", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 5) ? ((double)(data[3] * 256 + data[4]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 201
		};
	}

	public static PIDWithFloatValueFormula PID0179_ExhaustGasTemperatureBank2Sensor3()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0179_3"), "0179", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 7) ? ((double)(data[5] * 256 + data[6]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 202
		};
	}

	public static PIDWithFloatValueFormula PID0179_ExhaustGasTemperatureBank2Sensor4()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0179_4"), "0179", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 9) ? ((double)(data[7] * 256 + data[8]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 203
		};
	}

	public static PIDWithFloatValueFormula PID017A_DieselParticulateFilterBank1DeltaPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017A_1"), "017A", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(short)(data[1] * 256 + data[2]) * 0.01) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = -330.0,
			Maximum = 330.0,
			Id = 204
		};
	}

	public static PIDWithFloatValueFormula PID017A_DieselParticulateFilterBank1InletPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017A_2"), "017A", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4]) * 0.01) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 660.0,
			Id = 205
		};
	}

	public static PIDWithFloatValueFormula PID017A_DieselParticulateFilterBank1OutletPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017A_3"), "017A", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 6) ? ((double)(data[5] * 256 + data[6]) * 0.01) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 660.0,
			Id = 206
		};
	}

	public static PIDWithFloatValueFormula PID017B_DieselParticulateFilterBank2DeltaPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017B_1"), "017B", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(short)(data[1] * 256 + data[2]) * 0.01) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = -330.0,
			Maximum = 330.0,
			Id = 207
		};
	}

	public static PIDWithFloatValueFormula PID017B_DieselParticulateFilterBank2InletPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017B_2"), "017B", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4]) * 0.01) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 660.0,
			Id = 208
		};
	}

	public static PIDWithFloatValueFormula PID017B_DieselParticulateFilterBank2OutletPressure()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017B_3"), "017B", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 6) ? ((double)(data[5] * 256 + data[6]) * 0.01) : double.NaN;
		}, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 660.0,
			Id = 209
		};
	}

	public static PIDWithFloatValueFormula PID017C_DPFBank1InletTemperatureSensor()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017C_1"), "017C", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(data[1] * 256 + data[2]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 210
		};
	}

	public static PIDWithFloatValueFormula PID017C_DPFBank1OutletTemperatureSensor()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017C_2"), "017C", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 211
		};
	}

	public static PIDWithFloatValueFormula PID017C_DPFBank2InletTemperatureSensor()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017C_3"), "017C", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 6) ? ((double)(data[5] * 256 + data[6]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0,
			Id = 212
		};
	}

	public static PIDWithFloatValueFormula PID017C_DPFBank2OutletTemperatureSensor()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_017C_4"), "017C", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 8) ? ((double)(data[7] * 256 + data[8]) * 0.1 - 40.0) : double.NaN;
		}, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 6500.0
		};
	}

	public static PIDWithFloatValueFormula GetPID0908(int id)
	{
		string text = "PID_0908_" + id;
		return new PIDWithFloatValueFormula(PID.GetResourceString(text), "0908", (byte[] data) => (data.Length >= id + 2) ? ((double)(data[id] * 256 + data[id + 1])) : double.NaN, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			ShortName = PID.GetResourceString(text + "_Short"),
			HasAnnotation = true,
			Id = -10 - id
		};
	}

	public static PIDWithFloatValueFormula GetPID090B(int id)
	{
		string text = "PID_090B_" + id;
		return new PIDWithFloatValueFormula(PID.GetResourceString(text), "090B", (byte[] data) => (data.Length >= id + 2) ? ((double)(data[id] * 256 + data[id + 1])) : double.NaN, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			ShortName = PID.GetResourceString(text + "_Short"),
			HasAnnotation = true,
			Id = -65 - id
		};
	}

	public static PIDWithFloatValueFormula PID0183_1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0183_1"), "0183", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(data[1] * 256 + data[2])) : double.NaN;
		}, UnitsHelper.Units.ppm)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			Id = 217
		};
	}

	public static PIDWithFloatValueFormula PID0183_2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0183_2"), "0183", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 4) ? ((double)(data[3] * 256 + data[4])) : double.NaN;
		}, UnitsHelper.Units.ppm)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			Id = 218
		};
	}

	public static PIDWithFloatValueFormula PID0183_3()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0183_3"), "0183", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 3)) && data.Length > 4) ? ((double)(data[5] * 256 + data[6])) : double.NaN;
		}, UnitsHelper.Units.ppm)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			Id = 650
		};
	}

	public static PIDWithFloatValueFormula PID0183_4()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0183_4"), "0183", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 4)) && data.Length > 4) ? ((double)(data[7] * 256 + data[8])) : double.NaN;
		}, UnitsHelper.Units.ppm)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			Id = 651
		};
	}

	public static PIDWithFloatValueFormula PID0184_ManifoldSurfaceTemperature()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0184"), "0184", (byte[] data) => data[0] - 40, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 652
		};
	}

	public static PIDWithFloatValueFormula PID0185_1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0185_1"), "0185", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 2) ? ((double)(data[1] * 256 + data[2]) * 0.005) : double.NaN;
		}, UnitsHelper.Units.Lh)
		{
			Minimum = 0.0,
			Maximum = 300.0,
			Id = 653
		};
	}

	public static PIDWithFloatValueFormula PID018D()
	{
		return new PIDWithFloatValueFormula("018D", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 654
		};
	}

	public static PIDWithFloatValueFormula PID018E()
	{
		return new PIDWithFloatValueFormula("018E", (byte[] data) => data[0] - 125, UnitsHelper.Units.percent)
		{
			Minimum = -100.0,
			Maximum = 100.0,
			Id = 655
		};
	}

	public static PIDWithFloatValueFormula PID0190_2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0190_2"), "0190", (byte[] data) => BitHelpers.GetBit_1_8(data[0], 7) ? 1.0 : 0.0, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 1.0,
			Id = 656
		};
	}

	public static PIDWithFloatValueFormula PID0190_3()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0190_3"), "0190", (byte[] data) => data[1] * 256 + data[2], UnitsHelper.Units.Hours)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 657
		};
	}

	public static PIDWithFloatValueFormula PID0191_2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0191_2"), "0191", (byte[] data) => data[1] * 256 + data[2], UnitsHelper.Units.Hours)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 658
		};
	}

	public static PIDWithFloatValueFormula PID0191_3()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_0191_3"), "0191", (byte[] data) => data[1] * 256 + data[2], UnitsHelper.Units.Hours)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 659
		};
	}

	public static PIDWithFloatValueFormula PID019D_1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_019D_1"), "019D", (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.02, UnitsHelper.Units.grams_sec)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 660,
			Role = Roles.InstantFuelRate
		};
	}

	public static PIDWithFloatValueFormula PID019D_2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_019D_2"), "019D", (byte[] data) => (double)(data[2] * 256 + data[3]) * 0.02, UnitsHelper.Units.grams_sec)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 661,
			Role = Roles.InstantFuelRate
		};
	}

	public static PIDWithFloatValueFormula PID019E()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_019E"), "019E", (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.02, UnitsHelper.Units.kg_h)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 662
		};
	}

	public static PIDWithFloatValueFormula PID01A2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_01A2"), "01A2", (byte[] data) => (double)(data[0] * 256) + (double)(int)data[1] * (1.0 / 32.0), UnitsHelper.Units.mg_stroke)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Id = 663
		};
	}

	public static PIDWithFloatValueFormula PID01A6()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_01A6"), "01A6", (byte[] data) => (double)(data[0] * 256 * 256 * 256 + data[1] * 256 * 256 + data[2] * 256 + data[3]) * 0.1, UnitsHelper.Units.km)
		{
			Minimum = 0.0,
			Maximum = 200000.0,
			Id = 664
		};
	}

	public static PIDWithFloatValueFormula PID_01A4_1()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_01A4_1"), "01A4", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 1)) && data.Length > 1) ? ((double)(data[0] >> 4)) : double.NaN;
		}, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 300.0,
			Id = 796
		};
	}

	public static PIDWithFloatValueFormula PID_01A4_2()
	{
		return new PIDWithFloatValueFormula(PID.GetResourceString("PID_01A4_2"), "01A4", (byte[] data) =>
		{
			bool ignoreSupportedFlagForPIDs0166_ = SharedSettings.Current.IgnoreSupportedFlagForPIDs0166_0183;
			return ((ignoreSupportedFlagForPIDs0166_ ? ignoreSupportedFlagForPIDs0166_ : BitHelpers.GetBit_1_8(data[0], 2)) && data.Length > 3) ? ((double)(data[2] * 256 + data[3]) * 0.001) : double.NaN;
		}, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 300.0,
			Id = 797
		};
	}

	public static PIDWithFloatValueFormula PID01AA_VehicleSpeedLimit()
	{
		return new PIDWithFloatValueFormula("01AA", (byte[] data) => (int)data[0], UnitsHelper.Units.kmh)
		{
			Minimum = 0.0,
			Maximum = 255.0,
			Name = PID.GetResourceString("PID_0164_2"),
			ShortName = PID.GetResourceString("PID_0164_2"),
			Id = 565
		};
	}

	public static double Signed16Bit(byte A, byte B)
	{
		return (short)(A * 256 + B);
	}

	public static PIDWithFloatValueFormula PID01AF_CommandedFreshAirFlow()
	{
		return new PIDWithFloatValueFormula("01AF", (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.05, UnitsHelper.Units.kg_h)
		{
			Minimum = 0.0,
			Maximum = 3000.0,
			Name = PID.GetResourceString("PID_01AF"),
			ShortName = PID.GetResourceString("PID_01AF"),
			Id = 577
		};
	}

	public static PIDWithFloatValueFormula PID01B2_TractionBatteryPackPerformanceRetentionRate()
	{
		return new PIDWithFloatValueFormula("01B2", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 3000.0,
			Name = PID.GetResourceString("PID_01B2"),
			ShortName = PID.GetResourceString("PID_01B2"),
			Id = 590
		};
	}

	public static PIDWithFloatValueFormula PID01B8_TimeSinceLastCellBalancing()
	{
		return new PIDWithFloatValueFormula("01B8", (byte[] data) => data[0] * 256 + data[1], UnitsHelper.Units.minutes)
		{
			Minimum = 0.0,
			Maximum = 65000.0,
			Name = PID.GetResourceString("PID_01B8"),
			ShortName = PID.GetResourceString("PID_01B8"),
			Id = 823
		};
	}

	public static PIDWithFloatValueFormula PID01B9_BatteryMinCellVoltage()
	{
		return new PIDWithFloatValueFormula("01B9", (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.001, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 5.0,
			Name = PID.GetResourceString("PID_01B9_1"),
			ShortName = PID.GetResourceString("PID_01B9_1"),
			Id = 824
		};
	}

	public static PIDWithFloatValueFormula PID01B9_BatteryMaxCellVoltage()
	{
		return new PIDWithFloatValueFormula("01B9", (byte[] data) => (double)(data[2] * 256 + data[3]) * 0.001, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 5.0,
			Name = PID.GetResourceString("PID_01B9_2"),
			ShortName = PID.GetResourceString("PID_01B9_2"),
			Id = 825
		};
	}

	public static PIDWithFloatValueFormula PID01BA_1()
	{
		return new PIDWithFloatValueFormula("01BA", (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Name = PID.GetResourceString("PID_01BA_1"),
			ShortName = PID.GetResourceString("PID_01BA_1"),
			Id = 826
		};
	}

	public static PIDWithFloatValueFormula PID01BA_2()
	{
		return new PIDWithFloatValueFormula("01BA", (byte[] data) => Signed16Bit(data[1], data[2]) * 0.1, UnitsHelper.Units.A)
		{
			Minimum = -3000.0,
			Maximum = 3000.0,
			Name = PID.GetResourceString("PID_01BA_2"),
			ShortName = PID.GetResourceString("PID_01BA_2"),
			Id = 827
		};
	}

	public static PIDWithFloatValueFormula PID01BA_3()
	{
		return new PIDWithFloatValueFormula("01BA", (byte[] data) => Signed16Bit(data[3], data[4]) * 0.1, UnitsHelper.Units.A)
		{
			Minimum = -3000.0,
			Maximum = 3000.0,
			Name = PID.GetResourceString("PID_01BA_3"),
			ShortName = PID.GetResourceString("PID_01BA_3"),
			Id = 828
		};
	}

	public static PIDWithFloatValueFormula PID01C4_1()
	{
		return new PIDWithFloatValueFormula("01C4", (byte[] data) => data[0] * 256 * 256 * 256 + data[1] * 256 * 256 + data[2] * 256 + data[3], UnitsHelper.Units.seconds)
		{
			Minimum = 0.0,
			Maximum = 10000.0,
			Name = PID.GetResourceString("PID_01C4_1"),
			ShortName = PID.GetResourceString("PID_01C4_1"),
			Id = 893
		};
	}

	public static PIDWithFloatValueFormula PID01C4_2()
	{
		return new PIDWithFloatValueFormula("01C4", (byte[] data) => data[4] * 256 * 256 * 256 + data[5] * 256 * 256 + data[6] * 256 + data[7], UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 10000.0,
			Name = PID.GetResourceString("PID_01C4_2"),
			ShortName = PID.GetResourceString("PID_01C4_2"),
			Id = 894
		};
	}

	public static PIDWithFloatValueFormula PID0188_A0()
	{
		return new PIDWithFloatValueFormula("0188", (byte[] data) => BitHelpers.GetBit_0_7(data[0], 0) ? 1 : 0, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 10000.0,
			Name = PID.GetResourceString("PID_0188_A0"),
			ShortName = PID.GetResourceString("PID_0188_A0"),
			Id = 905
		};
	}

	public static PIDWithFloatValueFormula PID0188_A1()
	{
		return new PIDWithFloatValueFormula("0188", (byte[] data) => BitHelpers.GetBit_0_7(data[0], 0) ? 1 : 0, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 10000.0,
			Name = PID.GetResourceString("PID_0188_A1"),
			ShortName = PID.GetResourceString("PID_0188_A1"),
			Id = 906
		};
	}

	public static PIDWithFloatValueFormula PID0188_A2()
	{
		return new PIDWithFloatValueFormula("0188", (byte[] data) => BitHelpers.GetBit_0_7(data[0], 0) ? 1 : 0, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 10000.0,
			Name = PID.GetResourceString("PID_0188_A2"),
			ShortName = PID.GetResourceString("PID_0188_A2"),
			Id = 907
		};
	}

	public static PIDWithFloatValueFormula PID0188_A3()
	{
		return new PIDWithFloatValueFormula("0188", (byte[] data) => BitHelpers.GetBit_0_7(data[0], 0) ? 1 : 0, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 10000.0,
			Name = PID.GetResourceString("PID_0188_A3"),
			ShortName = PID.GetResourceString("PID_0188_A3"),
			Id = 908
		};
	}

	public static PIDWithFloatValueFormula PID0188_A7()
	{
		return new PIDWithFloatValueFormula("0188", (byte[] data) => BitHelpers.GetBit_0_7(data[0], 0) ? 1 : 0, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 10000.0,
			Name = PID.GetResourceString("PID_0188_A7"),
			ShortName = PID.GetResourceString("PID_0188_A7"),
			Id = 909
		};
	}

	public static List<PID> GetPIDs01C6_01E1_F501_F529()
	{
		List<PID> list = new List<PID>(328);
		list.AddRange(GetPID01C6());
		list.AddRange(GetPID01C7());
		list.AddRange(GetPID01C8());
		list.AddRange(GetPID01C9());
		list.AddRange(GetPID01CB());
		list.AddRange(GetPID01CC());
		list.AddRange(GetPID01CD());
		list.AddRange(GetPID01CE());
		list.AddRange(GetPID01CF());
		list.AddRange(GetPID01D0());
		list.AddRange(GetPID01D1());
		list.AddRange(GetPID01D2());
		list.AddRange(GetPID01D3());
		list.AddRange(GetPID01D4());
		list.AddRange(GetPID01D5());
		list.AddRange(GetPID01D6());
		list.AddRange(GetPID01D7());
		list.AddRange(GetPID01D8());
		list.AddRange(GetPID01D9());
		list.AddRange(GetPID01DA());
		list.AddRange(GetPID01DB());
		list.AddRange(GetPID01DC());
		list.AddRange(GetPID01DD());
		list.AddRange(GetPID01DE());
		list.AddRange(GetPID01DF());
		list.AddRange(GetPID01E1());
		list.AddRange(GetPID22F501());
		list.AddRange(GetPID22F502());
		list.AddRange(GetPID22F503());
		list.AddRange(GetPID22F504());
		list.AddRange(GetPID22F505());
		list.AddRange(GetPID22F506());
		list.AddRange(GetPID22F507());
		list.AddRange(GetPID22F508());
		list.AddRange(GetPID22F509());
		list.AddRange(GetPID22F50A());
		list.AddRange(GetPID22F50B());
		list.AddRange(GetPID22F50C());
		list.AddRange(GetPID22F50D());
		list.AddRange(GetPID22F50E());
		list.AddRange(GetPID22F50F());
		list.AddRange(GetPID22F510());
		list.AddRange(GetPID22F511());
		list.AddRange(GetPID22F512());
		list.AddRange(GetPID22F513());
		list.AddRange(GetPID22F514());
		list.AddRange(GetPID22F515());
		list.AddRange(GetPID22F517());
		list.AddRange(GetPID22F518());
		list.AddRange(GetPID22F519());
		list.AddRange(GetPID22F51A());
		list.AddRange(GetPID22F51B());
		list.AddRange(GetPID22F51C());
		list.AddRange(GetPID22F51D());
		list.AddRange(GetPID22F51E());
		list.AddRange(GetPID22F51F());
		list.AddRange(GetPID22F521());
		list.AddRange(GetPID22F522());
		list.AddRange(GetPID22F523());
		list.AddRange(GetPID22F524());
		list.AddRange(GetPID22F525());
		list.AddRange(GetPID22F526());
		list.AddRange(GetPID22F527());
		list.AddRange(GetPID22F528());
		list.AddRange(GetPID22F529());
		foreach (PID item in list)
		{
			item.Id += 500000;
		}
		return list;
	}

	private static string GetFormattedResourceString(string key, params object[] args)
	{
		string resourceString = PID.GetResourceString(key);
		if (args != null && args.Length != 0)
		{
			return string.Format(CultureInfo.InvariantCulture, resourceString, args);
		}
		return resourceString;
	}

	public static PID[] GetPID01C6()
	{
		string command = "01C6";
		ModernPIDWithFloatValue[] array = new ModernPIDWithFloatValue[7]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 1000, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 0) ? 1 : 0)
			{
				Minimum = 0.0,
				Maximum = 1.0
			},
			null,
			null,
			null,
			null,
			null,
			null
		};
		array[0]._TextValuesDict[0] = Translate.GetString("PID_Val_Inactive");
		array[0]._TextValuesDict[1] = Translate.GetString("PID_Val_Active");
		array[1] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 1, 1001, 0, 1, 1, (byte[] data) => (data[1] >> 1) & 3)
		{
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[1]._TextValuesDict[0] = Translate.GetString("PID_Val_Inactive");
		array[1]._TextValuesDict[1] = Translate.GetString("PID_Val_Enabled");
		array[1]._TextValuesDict[2] = Translate.GetString("PID_Val_Active");
		array[1]._TextValuesDict[3] = Translate.GetString("PID_Val_NotSupported");
		array[2] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 2, 1002, 0, 1, 1, (byte[] data) => (data[1] >> 3) & 3)
		{
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[2]._TextValuesDict[0] = Translate.GetString("PID_Val_Inactive");
		array[2]._TextValuesDict[1] = Translate.GetString("PID_Val_Enabled");
		array[2]._TextValuesDict[2] = Translate.GetString("PID_Val_Active");
		array[2]._TextValuesDict[3] = Translate.GetString("PID_Val_NotSupported");
		array[3] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 1003, 0, 1, 1, (byte[] data) => (data[1] >> 5) & 3)
		{
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[3]._TextValuesDict[0] = Translate.GetString("PID_Val_Inactive");
		array[3]._TextValuesDict[1] = Translate.GetString("PID_Val_Enabled");
		array[3]._TextValuesDict[2] = Translate.GetString("PID_Val_Active");
		array[3]._TextValuesDict[3] = Translate.GetString("PID_Val_NotSupported");
		array[4] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.Hours, 4, 1004, 1, 2, 2, (byte[] data) =>
		{
			int num = data[2] * 256 + data[3];
			return (num != 65535) ? ((double)num) : double.NaN;
		})
		{
			Minimum = 0.0,
			Maximum = 65534.0
		};
		array[5] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.Hours, 5, 1005, 2, 4, 2, (byte[] data) =>
		{
			int num = data[4] * 256 + data[5];
			return (num != 65535) ? ((double)num) : double.NaN;
		})
		{
			Minimum = 0.0,
			Maximum = 65534.0
		};
		array[6] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.Hours, 6, 1006, 3, 6, 2, (byte[] data) =>
		{
			int num = data[6] * 256 + data[7];
			return (num != 65535) ? ((double)num) : double.NaN;
		})
		{
			Minimum = 0.0,
			Maximum = 65534.0
		};
		return array;
	}

	public static PID[] GetPID01C7()
	{
		string command = "01C7";
		return new PID[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => data[0] * 256 + data[1], UnitsHelper.Units.km)
			{
				Id = 1007,
				Minimum = 0.0,
				Maximum = 65535.0
			}
		};
	}

	public static PID[] GetPID01C8()
	{
		string command = "01C8";
		PIDWithFloatValueFormula[] array = new PIDWithFloatValueFormula[3]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_01C8_1"), command, (byte[] data) => data[0] & 3, UnitsHelper.Units.None)
			{
				Id = 1008,
				Minimum = 0.0,
				Maximum = 3.0
			},
			null,
			null
		};
		array[0]._TextValuesDict[0] = Translate.GetString("PID_Val_Off");
		array[0]._TextValuesDict[1] = "continuous ON";
		array[0]._TextValuesDict[2] = "blink";
		array[0]._TextValuesDict[3] = "not utilized";
		array[1] = new PIDWithFloatValueFormula(PID.GetResourceString("PID_01C8_2"), command, (byte[] data) => (data[0] >> 2) & 3, UnitsHelper.Units.None)
		{
			Id = 1009,
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[1]._TextValuesDict[0] = Translate.GetString("PID_Val_Off");
		array[1]._TextValuesDict[1] = "continuous ON";
		array[1]._TextValuesDict[2] = "blink";
		array[1]._TextValuesDict[3] = "not utilized";
		array[2] = new PIDWithFloatValueFormula(PID.GetResourceString("PID_01C8_3"), command, (byte[] data) => (data[0] >> 4) & 3, UnitsHelper.Units.None)
		{
			Id = 1010,
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[2]._TextValuesDict[0] = Translate.GetString("PID_Val_Off");
		array[2]._TextValuesDict[1] = "continuous ON";
		array[2]._TextValuesDict[2] = "blink";
		array[2]._TextValuesDict[3] = "not utilized";
		return array;
	}

	public static PID[] GetPID01C9()
	{
		string command = "01C9";
		return new ModernPIDWithFloatValue[8]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01C9_O2SensorConcentration", 1, 5), command, UnitsHelper.Units.percent, 0, 1011, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.001526)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01C9_O2SensorConcentration", 1, 6), command, UnitsHelper.Units.percent, 1, 1012, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.001526)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01C9_O2SensorConcentration", 2, 5), command, UnitsHelper.Units.percent, 2, 1013, 2, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.001526)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01C9_O2SensorConcentration", 2, 6), command, UnitsHelper.Units.percent, 3, 1014, 3, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.001526)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01C9_O2SensorLambda", 1, 5), command, UnitsHelper.Units.None, 4, 1015, 4, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.000122)
			{
				Minimum = 0.0,
				Maximum = 7.99
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01C9_O2SensorLambda", 1, 6), command, UnitsHelper.Units.None, 5, 1016, 5, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.000122)
			{
				Minimum = 0.0,
				Maximum = 7.99
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01C9_O2SensorLambda", 2, 5), command, UnitsHelper.Units.None, 6, 1017, 6, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.000122)
			{
				Minimum = 0.0,
				Maximum = 7.99
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01C9_O2SensorLambda", 2, 6), command, UnitsHelper.Units.None, 7, 1018, 7, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.000122)
			{
				Minimum = 0.0,
				Maximum = 7.99
			}
		};
	}

	public static PID[] GetPID01CB()
	{
		string command = "01CB";
		return new ModernPIDWithFloatValue[2]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CB_ExhaustPressureSensor", 1, 2), command, UnitsHelper.Units.kPa, 0, 1019, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.01)
			{
				Minimum = 0.0,
				Maximum = 655.35
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CB_ExhaustPressureSensor", 2, 2), command, UnitsHelper.Units.kPa, 1, 1020, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.01)
			{
				Minimum = 0.0,
				Maximum = 655.35
			}
		};
	}

	public static PID[] GetPID01CC()
	{
		string command = "01CC";
		return new ModernPIDWithFloatValue[8]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CC_ElectricMotorRpm", 'A'), command, UnitsHelper.Units.rpm, 0, 1021, 0, 1, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[1], data[2]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CC_ElectricMotorRpm", 'B'), command, UnitsHelper.Units.rpm, 1, 1022, 1, 3, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[3], data[4]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CC_ElectricMotorRpm", 'C'), command, UnitsHelper.Units.rpm, 2, 1023, 2, 5, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[5], data[6]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CC_ElectricMotorRpm", 'D'), command, UnitsHelper.Units.rpm, 3, 1024, 3, 7, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[7], data[8]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CC_ElectricMotorRpm", 'E'), command, UnitsHelper.Units.rpm, 4, 1025, 4, 9, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[9], data[10]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CC_ElectricMotorRpm", 'F'), command, UnitsHelper.Units.rpm, 5, 1026, 5, 11, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[11], data[12]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CC_ElectricMotorRpm", 'G'), command, UnitsHelper.Units.rpm, 6, 1027, 6, 13, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[13], data[14]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CC_ElectricMotorRpm", 'H'), command, UnitsHelper.Units.rpm, 7, 1028, 7, 15, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[15], data[16]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			}
		};
	}

	public static PID[] GetPID01CD()
	{
		string command = "01CD";
		return new ModernPIDWithFloatValue[8]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CD_ElectricMotorTorque", 'A'), command, UnitsHelper.Units.Nm, 0, 1029, 0, 1, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[1], data[2]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CD_ElectricMotorTorque", 'B'), command, UnitsHelper.Units.Nm, 1, 1030, 1, 3, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[3], data[4]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CD_ElectricMotorTorque", 'C'), command, UnitsHelper.Units.Nm, 2, 1031, 2, 5, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[5], data[6]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CD_ElectricMotorTorque", 'D'), command, UnitsHelper.Units.Nm, 3, 1032, 3, 7, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[7], data[8]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CD_ElectricMotorTorque", 'E'), command, UnitsHelper.Units.Nm, 4, 1033, 4, 9, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[9], data[10]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CD_ElectricMotorTorque", 'F'), command, UnitsHelper.Units.Nm, 5, 1034, 5, 11, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[11], data[12]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CD_ElectricMotorTorque", 'G'), command, UnitsHelper.Units.Nm, 6, 1035, 6, 13, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[13], data[14]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CD_ElectricMotorTorque", 'H'), command, UnitsHelper.Units.Nm, 7, 1036, 7, 15, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[15], data[16]))
			{
				Minimum = -32768.0,
				Maximum = 32767.0
			}
		};
	}

	public static PID[] GetPID01CE()
	{
		string command = "01CE";
		return new ModernPIDWithFloatValue[4]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CE_EvapSystemVaporPressure", 'C'), command, UnitsHelper.Units.Pa, 0, 1037, 0, 1, 2, (byte[] data) => (double)BitHelpers.GetInt16BigEndian(data[1], data[2]) * 0.25)
			{
				Minimum = -8192.0,
				Maximum = 8191.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CE_EvapSystemVaporPressureWideRange", 'C'), command, UnitsHelper.Units.Pa, 1, 1038, 1, 3, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[3], data[4]) * 2)
			{
				Minimum = -65536.0,
				Maximum = 65534.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CE_EvapSystemVaporPressure", 'D'), command, UnitsHelper.Units.Pa, 2, 1039, 2, 5, 2, (byte[] data) => (double)BitHelpers.GetInt16BigEndian(data[5], data[6]) * 0.25)
			{
				Minimum = -8192.0,
				Maximum = 8191.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CE_EvapSystemVaporPressureWideRange", 'D'), command, UnitsHelper.Units.Pa, 3, 1040, 3, 7, 2, (byte[] data) => BitHelpers.GetInt16BigEndian(data[7], data[8]) * 2)
			{
				Minimum = -65536.0,
				Maximum = 65534.0
			}
		};
	}

	public static PID[] GetPID01CF()
	{
		string command = "01CF";
		return new ModernPIDWithFloatValue[4]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CF_CatTemperature", 'A'), command, UnitsHelper.Units.celicium, 0, 1041, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.1 - 40.0)
			{
				Minimum = -40.0,
				Maximum = 6513.5
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CF_CatTemperature", 'B'), command, UnitsHelper.Units.celicium, 1, 1042, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.1 - 40.0)
			{
				Minimum = -40.0,
				Maximum = 6513.5
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CF_CatTemperature", 'C'), command, UnitsHelper.Units.celicium, 2, 1043, 2, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.1 - 40.0)
			{
				Minimum = -40.0,
				Maximum = 6513.5
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01CF_CatTemperature", 'D'), command, UnitsHelper.Units.celicium, 3, 1044, 3, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.1 - 40.0)
			{
				Minimum = -40.0,
				Maximum = 6513.5
			}
		};
	}

	public static PID[] GetPID01D0()
	{
		string command = "01D0";
		return new ModernPIDWithFloatValue[3]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.km, 0, 1045, 0, 1, 2, (byte[] data) => data[1] * 256 + data[2])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kWh, 1, 1046, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.1)
			{
				Minimum = 0.0,
				Maximum = 6553.5
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kWh, 2, 1047, 2, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.1)
			{
				Minimum = 0.0,
				Maximum = 6553.5
			}
		};
	}

	public static PID[] GetPID01D1()
	{
		string command = "01D1";
		return new PIDWithFloatValueFormula[2]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_01D1_1"), command, (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.05, UnitsHelper.Units.kW)
			{
				Id = 1048,
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_01D1_2"), command, (byte[] data) => (double)(data[2] * 256 + data[3]) * 0.05, UnitsHelper.Units.kW)
			{
				Id = 1049,
				Minimum = 0.0,
				Maximum = 3276.75
			}
		};
	}

	public static PID[] GetPID01D2()
	{
		string command = "01D2";
		return new ModernPIDWithFloatValue[2]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 0, 1050, 0, 1, 1, (byte[] data) => (double)(int)data[1] * 100.0 / 255.0)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 1, 1051, 1, 2, 1, (byte[] data) => (double)(int)data[2] * 100.0 / 255.0)
			{
				Minimum = 0.0,
				Maximum = 100.0
			}
		};
	}

	public static PID[] GetPID01D3()
	{
		string command = "01D3";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(uint)((data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3]) * 0.1, UnitsHelper.Units.km)
			{
				Id = 1052,
				Minimum = 0.0,
				Maximum = 429496729.5
			}
		};
	}

	public static PID[] GetPID01D4()
	{
		string command = "01D4";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)BitHelpers.GetInt32BigEndian(data[0], data[1], data[2], data[3]) * 3.6E-06, UnitsHelper.Units.kW)
			{
				Id = 1053,
				Minimum = -7730.9411328,
				Maximum = 7730.9411292
			}
		};
	}

	public static PID[] GetPID01D5()
	{
		string command = "01D5";
		return new ModernPIDWithFloatValue[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.volts, 0, 1054, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.grams_sec, 1, 1055, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.0005)
			{
				Minimum = 0.0,
				Maximum = 32.7675
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.A, 2, 1056, 2, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.072)
			{
				Minimum = 0.0,
				Maximum = 4718.52
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kW, 3, 1057, 3, 7, 4, (byte[] data) => (double)(uint)((data[7] << 24) | (data[8] << 16) | (data[9] << 8) | data[10]) * 0.00036)
			{
				Minimum = 0.0,
				Maximum = 1546188.2262
			}
		};
	}

	public static PID[] GetPID01D6()
	{
		string command = "01D6";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => data[0] * 256 + data[1], UnitsHelper.Units.None)
			{
				Id = 1058,
				Minimum = 0.0,
				Maximum = 65535.0
			}
		};
	}

	public static PID[] GetPID01D7()
	{
		string command = "01D7";
		ModernPIDWithFloatValue[] array = new ModernPIDWithFloatValue[3]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 0, 1059, 0, 1, 1, (byte[] data) => (double)(int)data[1] * 0.5)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 1, 1060, 1, 2, 1, (byte[] data) => (int)data[2])
			{
				Minimum = 0.0,
				Maximum = 255.0
			},
			null
		};
		array[1]._TextValuesDict[0] = Translate.GetString("PID_Val_Off");
		array[1]._TextValuesDict[254] = Translate.GetString("PID_Val_Error");
		array[1]._TextValuesDict[255] = Translate.GetString("PID_Val_NotAvailable");
		array[2] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.grams_hour, 2, 1061, 2, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.3)
		{
			Minimum = 0.0,
			Maximum = 19276.5
		};
		return array;
	}

	public static PID[] GetPID01D8()
	{
		string command = "01D8";
		PIDWithFloatValueFormula[] array = new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (int)data[0], UnitsHelper.Units.None)
			{
				Id = 1062,
				Minimum = 0.0,
				Maximum = 1.0
			}
		};
		array[0]._TextValuesDict[0] = "not ready";
		array[0]._TextValuesDict[1] = "ready";
		return array;
	}

	public static PID[] GetPID01D9()
	{
		string command = "01D9";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(uint)((data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3]) * 0.001, UnitsHelper.Units.kWh)
			{
				Id = 1063,
				Minimum = 0.0,
				Maximum = 4294967.295
			}
		};
	}

	public static PID[] GetPID01DA()
	{
		string command = "01DA";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)BitHelpers.GetInt32BigEndian(data[0], data[1], data[2], data[3]) * 0.0036, UnitsHelper.Units.A)
			{
				Id = 1064,
				Minimum = -7730941.1328,
				Maximum = 7730941.1292
			}
		};
	}

	public static PID[] GetPID01DB()
	{
		string command = "01DB";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(uint)((data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3]) * 0.1, UnitsHelper.Units.km)
			{
				Id = 1065,
				Minimum = 0.0,
				Maximum = 429496729.5
			}
		};
	}

	public static PID[] GetPID01DC()
	{
		string command = "01DC";
		return new ModernPIDWithFloatValue[10]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 21, 1), command, UnitsHelper.Units.seconds, 0, 1066, 0, 1, 4, (byte[] data) => (uint)((data[1] << 24) | (data[2] << 16) | (data[3] << 8) | data[4]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 21, 2), command, UnitsHelper.Units.seconds, 1, 1067, 0, 5, 4, (byte[] data) => (uint)((data[5] << 24) | (data[6] << 16) | (data[7] << 8) | data[8]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 22, 1), command, UnitsHelper.Units.seconds, 2, 1068, 1, 9, 4, (byte[] data) => (uint)((data[9] << 24) | (data[10] << 16) | (data[11] << 8) | data[12]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 22, 2), command, UnitsHelper.Units.seconds, 3, 1069, 1, 13, 4, (byte[] data) => (uint)((data[13] << 24) | (data[14] << 16) | (data[15] << 8) | data[16]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 23, 1), command, UnitsHelper.Units.seconds, 4, 1070, 2, 17, 4, (byte[] data) => (uint)((data[17] << 24) | (data[18] << 16) | (data[19] << 8) | data[20]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 23, 2), command, UnitsHelper.Units.seconds, 5, 1071, 2, 21, 4, (byte[] data) => (uint)((data[21] << 24) | (data[22] << 16) | (data[23] << 8) | data[24]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 24, 1), command, UnitsHelper.Units.seconds, 6, 1072, 3, 25, 4, (byte[] data) => (uint)((data[25] << 24) | (data[26] << 16) | (data[27] << 8) | data[28]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 24, 2), command, UnitsHelper.Units.seconds, 7, 1073, 3, 29, 4, (byte[] data) => (uint)((data[29] << 24) | (data[30] << 16) | (data[31] << 8) | data[32]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 25, 1), command, UnitsHelper.Units.seconds, 8, 1074, 4, 33, 4, (byte[] data) => (uint)((data[33] << 24) | (data[34] << 16) | (data[35] << 8) | data[36]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_01DC_EIAecdTimerRunTime", 25, 2), command, UnitsHelper.Units.seconds, 9, 1075, 4, 37, 4, (byte[] data) => (uint)((data[37] << 24) | (data[38] << 16) | (data[39] << 8) | data[40]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			}
		};
	}

	public static PID[] GetPID01DD()
	{
		string command = "01DD";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.2, UnitsHelper.Units.kg_h)
			{
				Id = 1076,
				Minimum = 0.0,
				Maximum = 13107.0
			}
		};
	}

	public static PID[] GetPID01DE()
	{
		string command = "01DE";
		ModernPIDWithFloatValue[] array = new ModernPIDWithFloatValue[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 1077, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 0) ? 1 : 0)
			{
				Minimum = 0.0,
				Maximum = 1.0
			},
			null,
			null,
			null
		};
		array[0]._TextValuesDict[0] = "sensor input";
		array[0]._TextValuesDict[1] = "modelled value";
		array[1] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.ppm, 1, 1078, 1, 2, 2, (byte[] data) => data[2] * 256 + data[3])
		{
			Minimum = 0.0,
			Maximum = 65535.0
		};
		array[2] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.grams_sec, 2, 1079, 2, 4, 2, (byte[] data) => (double)(data[4] * 256 + data[5]) * 0.0001)
		{
			Minimum = 0.0,
			Maximum = 6.5535
		};
		array[3] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 1080, 3, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 1) ? 1 : 0)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
		array[3]._TextValuesDict[0] = "sensor input";
		array[3]._TextValuesDict[1] = "modelled value";
		return array;
	}

	public static PID[] GetPID01DF()
	{
		string command = "01DF";
		PIDWithFloatValueFormula[] array = new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => BitHelpers.GetBit_0_7(data[0], 0) ? 1 : 0, UnitsHelper.Units.None)
			{
				Id = 1081,
				Minimum = 0.0,
				Maximum = 1.0
			}
		};
		array[0]._TextValuesDict[0] = "not ready";
		array[0]._TextValuesDict[1] = "ready";
		return array;
	}

	public static PID[] GetPID01E1()
	{
		string command = "01E1";
		ModernPIDWithFloatValue[] array = new ModernPIDWithFloatValue[10]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 1082, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 0) ? 1 : 0)
			{
				Minimum = 0.0,
				Maximum = 1.0
			},
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		array[0]._TextValuesDict[0] = Translate.GetString("PID_Val_Inactive");
		array[0]._TextValuesDict[1] = Translate.GetString("PID_Val_Active");
		array[1] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 1, 1083, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 1) ? 1 : 0)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
		array[1]._TextValuesDict[0] = Translate.GetString("PID_Val_NotCausingInducement");
		array[1]._TextValuesDict[1] = Translate.GetString("PID_Val_CausingInducement");
		array[2] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 2, 1084, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 2) ? 1 : 0)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
		array[2]._TextValuesDict[0] = Translate.GetString("PID_Val_NotCausingInducement");
		array[2]._TextValuesDict[1] = Translate.GetString("PID_Val_CausingInducement");
		array[3] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 1085, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 3) ? 1 : 0)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
		array[3]._TextValuesDict[0] = Translate.GetString("PID_Val_NotCausingInducement");
		array[3]._TextValuesDict[1] = Translate.GetString("PID_Val_CausingInducement");
		array[4] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 4, 1086, 0, 1, 1, (byte[] data) => BitHelpers.GetBit_0_7(data[1], 4) ? 1 : 0)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
		array[4]._TextValuesDict[0] = Translate.GetString("PID_Val_NotCausingInducement");
		array[4]._TextValuesDict[1] = Translate.GetString("PID_Val_CausingInducement");
		array[5] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 5, 1087, 5, 1, 1, (byte[] data) => (data[1] >> 5) & 3)
		{
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[5]._TextValuesDict[0] = "level 0";
		array[5]._TextValuesDict[1] = "possible level 1";
		array[5]._TextValuesDict[2] = "possible level 2";
		array[6] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 6, 1088, 1, 2, 1, (byte[] data) => data[2] & 7)
		{
			Minimum = 0.0,
			Maximum = 7.0
		};
		array[6]._TextValuesDict[1] = Translate.GetString("PID_Val_Normal");
		array[6]._TextValuesDict[2] = "intermediate";
		array[6]._TextValuesDict[4] = Translate.GetString("PID_Val_Error");
		array[7] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 7, 1089, 2, 3, 1, (byte[] data) => data[3] & 7)
		{
			Minimum = 0.0,
			Maximum = 7.0
		};
		array[7]._TextValuesDict[1] = Translate.GetString("PID_Val_Normal");
		array[7]._TextValuesDict[2] = "intermediate";
		array[7]._TextValuesDict[4] = Translate.GetString("PID_Val_Error");
		array[8] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 8, 1090, 3, 4, 1, (byte[] data) => data[4] & 7)
		{
			Minimum = 0.0,
			Maximum = 7.0
		};
		array[8]._TextValuesDict[1] = Translate.GetString("PID_Val_Normal");
		array[8]._TextValuesDict[2] = "intermediate";
		array[8]._TextValuesDict[4] = Translate.GetString("PID_Val_Error");
		array[9] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 9, 1091, 4, 5, 1, (byte[] data) => data[5] & 7)
		{
			Minimum = 0.0,
			Maximum = 7.0
		};
		array[9]._TextValuesDict[1] = Translate.GetString("PID_Val_Normal");
		array[9]._TextValuesDict[2] = "intermediate";
		array[9]._TextValuesDict[4] = Translate.GetString("PID_Val_Error");
		return array;
	}

	public static PID[] GetPID22F501()
	{
		string cmd = "22F501";
		PIDWithFloatValueFormula[] array = new PIDWithFloatValueFormula[42];
		array[0] = new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F501_1"), cmd, (byte[] data) => data[0] & 0x7F, UnitsHelper.Units.None)
		{
			Id = 1092,
			Minimum = 0.0,
			Maximum = 127.0
		};
		array[1] = new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F501_2"), cmd, (byte[] data) => BitHelpers.GetBit_0_7(data[0], 7) ? 1 : 0, UnitsHelper.Units.None)
		{
			Id = 1093,
			Minimum = 0.0,
			Maximum = 1.0
		};
		array[1]._TextValuesDict[0] = Translate.GetString("PID_Val_Off");
		array[1]._TextValuesDict[1] = "on";
		array[2] = CreateBitPid(2, 1094, 1, 0);
		AddSupportedText(array[2]);
		array[3] = CreateBitPid(3, 1095, 1, 1);
		AddSupportedText(array[3]);
		array[4] = CreateBitPid(4, 1096, 1, 2);
		AddSupportedText(array[4]);
		array[5] = CreateBitPid(5, 1097, 1, 3);
		AddSupportedText(array[5]);
		array[6] = CreateBitPid(6, 1098, 1, 4);
		AddReadyText(array[6]);
		array[7] = CreateBitPid(7, 1099, 1, 5);
		AddReadyText(array[7]);
		array[8] = CreateBitPid(8, 1100, 1, 6);
		AddReadyText(array[8]);
		array[9] = CreateBitPid(9, 1101, 1, 7);
		AddReadyText(array[9]);
		array[10] = CreateBitPid(10, 1102, 2, 0);
		AddSupportedText(array[10]);
		array[11] = CreateBitPid(11, 1103, 2, 1);
		AddSupportedText(array[11]);
		array[12] = CreateBitPid(12, 1104, 2, 2);
		AddSupportedText(array[12]);
		array[13] = CreateBitPid(13, 1105, 2, 3);
		AddSupportedText(array[13]);
		array[14] = CreateBitPid(14, 1106, 2, 4);
		AddReadyText(array[14]);
		array[15] = CreateBitPid(15, 1107, 2, 5);
		AddReadyText(array[15]);
		array[16] = CreateBitPid(16, 1108, 2, 6);
		AddReadyText(array[16]);
		array[17] = CreateBitPid(17, 1109, 2, 7);
		AddReadyText(array[17]);
		array[18] = CreateBitPid(18, 1110, 3, 0);
		AddSupportedText(array[18]);
		array[19] = CreateBitPid(19, 1111, 3, 1);
		AddSupportedText(array[19]);
		array[20] = CreateBitPid(20, 1112, 3, 2);
		AddSupportedText(array[20]);
		array[21] = CreateBitPid(21, 1113, 3, 3);
		AddSupportedText(array[21]);
		array[22] = CreateBitPid(22, 1114, 3, 4);
		AddReadyText(array[22]);
		array[23] = CreateBitPid(23, 1115, 3, 5);
		AddReadyText(array[23]);
		array[24] = CreateBitPid(24, 1116, 3, 6);
		AddReadyText(array[24]);
		array[25] = CreateBitPid(25, 1117, 3, 7);
		AddReadyText(array[25]);
		array[26] = CreateBitPid(26, 1118, 4, 0);
		AddSupportedText(array[26]);
		array[27] = CreateBitPid(27, 1119, 4, 1);
		AddSupportedText(array[27]);
		array[28] = CreateBitPid(28, 1120, 4, 2);
		AddSupportedText(array[28]);
		array[29] = CreateBitPid(29, 1121, 4, 3);
		AddSupportedText(array[29]);
		array[30] = CreateBitPid(30, 1122, 4, 4);
		AddReadyText(array[30]);
		array[31] = CreateBitPid(31, 1123, 4, 5);
		AddReadyText(array[31]);
		array[32] = CreateBitPid(32, 1124, 4, 6);
		AddReadyText(array[32]);
		array[33] = CreateBitPid(33, 1125, 4, 7);
		AddReadyText(array[33]);
		array[34] = CreateBitPid(34, 1126, 5, 0);
		AddSupportedText(array[34]);
		array[35] = CreateBitPid(35, 1127, 5, 1);
		AddSupportedText(array[35]);
		array[36] = CreateBitPid(36, 1128, 5, 2);
		AddSupportedText(array[36]);
		array[37] = CreateBitPid(37, 1129, 5, 3);
		AddSupportedText(array[37]);
		array[38] = CreateBitPid(38, 1130, 5, 4);
		AddReadyText(array[38]);
		array[39] = CreateBitPid(39, 1131, 5, 5);
		AddReadyText(array[39]);
		array[40] = CreateBitPid(40, 1132, 5, 6);
		AddReadyText(array[40]);
		array[41] = CreateBitPid(41, 1133, 5, 7);
		AddReadyText(array[41]);
		return array;
		static void AddReadyText(PIDWithFloatValueFormula pid)
		{
			pid._TextValuesDict[0] = Translate.GetString("PID_Val_Complete");
			pid._TextValuesDict[1] = Translate.GetString("PID_Val_NotComplete");
		}
		static void AddSupportedText(PIDWithFloatValueFormula pid)
		{
			pid._TextValuesDict[0] = Translate.GetString("PID_Val_NotSupported");
			pid._TextValuesDict[1] = Translate.GetString("PID_Val_Supported");
		}
		PIDWithFloatValueFormula CreateBitPid(int idx, int id, int byteIndex, int bitIndex)
		{
			return new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F501_" + (idx + 1)), cmd, (byte[] data) => BitHelpers.GetBit_0_7(data[byteIndex], bitIndex) ? 1 : 0, UnitsHelper.Units.None)
			{
				Id = id,
				Minimum = 0.0,
				Maximum = 1.0
			};
		}
	}

	public static PID[] GetPID22F502()
	{
		string command = "22F502";
		return new ModernPIDWithFloatValue[8]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 1), command, UnitsHelper.Units.None, 0, 1134, 0, 1, 2, (byte[] data) => data[1] * 256 + data[2])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 2), command, UnitsHelper.Units.None, 1, 1135, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 3), command, UnitsHelper.Units.None, 2, 1136, 2, 5, 2, (byte[] data) => data[5] * 256 + data[6])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 4), command, UnitsHelper.Units.None, 3, 1137, 3, 7, 2, (byte[] data) => data[7] * 256 + data[8])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 5), command, UnitsHelper.Units.None, 4, 1138, 4, 9, 2, (byte[] data) => data[9] * 256 + data[10])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 6), command, UnitsHelper.Units.None, 5, 1139, 5, 11, 2, (byte[] data) => data[11] * 256 + data[12])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 7), command, UnitsHelper.Units.None, 6, 1140, 6, 13, 2, (byte[] data) => data[13] * 256 + data[14])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 8), command, UnitsHelper.Units.None, 7, 1141, 7, 15, 2, (byte[] data) => data[15] * 256 + data[16])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			}
		};
	}

	public static PID[] GetPID22F503()
	{
		string command = "22F503";
		return new ModernPIDWithFloatValue[8]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 9), command, UnitsHelper.Units.None, 0, 1142, 0, 1, 2, (byte[] data) => data[1] * 256 + data[2])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 10), command, UnitsHelper.Units.None, 1, 1143, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 11), command, UnitsHelper.Units.None, 2, 1144, 2, 5, 2, (byte[] data) => data[5] * 256 + data[6])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 12), command, UnitsHelper.Units.None, 3, 1145, 3, 7, 2, (byte[] data) => data[7] * 256 + data[8])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 13), command, UnitsHelper.Units.None, 4, 1146, 4, 9, 2, (byte[] data) => data[9] * 256 + data[10])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 14), command, UnitsHelper.Units.None, 5, 1147, 5, 11, 2, (byte[] data) => data[11] * 256 + data[12])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 15), command, UnitsHelper.Units.None, 6, 1148, 6, 13, 2, (byte[] data) => data[13] * 256 + data[14])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F502_503_MisfireCylinderCounts", 16), command, UnitsHelper.Units.None, 7, 1149, 7, 15, 2, (byte[] data) => data[15] * 256 + data[16])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			}
		};
	}

	public static PID[] GetPID22F504()
	{
		string command = "22F504";
		return new ModernPIDWithFloatValue[8]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 1), command, UnitsHelper.Units.None, 0, 1150, 0, 1, 2, (byte[] data) => data[1] * 256 + data[2])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 2), command, UnitsHelper.Units.None, 1, 1151, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 3), command, UnitsHelper.Units.None, 2, 1152, 2, 5, 2, (byte[] data) => data[5] * 256 + data[6])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 4), command, UnitsHelper.Units.None, 3, 1153, 3, 7, 2, (byte[] data) => data[7] * 256 + data[8])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 5), command, UnitsHelper.Units.None, 4, 1154, 4, 9, 2, (byte[] data) => data[9] * 256 + data[10])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 6), command, UnitsHelper.Units.None, 5, 1155, 5, 11, 2, (byte[] data) => data[11] * 256 + data[12])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 7), command, UnitsHelper.Units.None, 6, 1156, 6, 13, 2, (byte[] data) => data[13] * 256 + data[14])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 8), command, UnitsHelper.Units.None, 7, 1157, 7, 15, 2, (byte[] data) => data[15] * 256 + data[16])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			}
		};
	}

	public static PID[] GetPID22F505()
	{
		string command = "22F505";
		return new ModernPIDWithFloatValue[8]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 9), command, UnitsHelper.Units.None, 0, 1158, 0, 1, 2, (byte[] data) => data[1] * 256 + data[2])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 10), command, UnitsHelper.Units.None, 1, 1159, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 11), command, UnitsHelper.Units.None, 2, 1160, 2, 5, 2, (byte[] data) => data[5] * 256 + data[6])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 12), command, UnitsHelper.Units.None, 3, 1161, 3, 7, 2, (byte[] data) => data[7] * 256 + data[8])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 13), command, UnitsHelper.Units.None, 4, 1162, 4, 9, 2, (byte[] data) => data[9] * 256 + data[10])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 14), command, UnitsHelper.Units.None, 5, 1163, 5, 11, 2, (byte[] data) => data[11] * 256 + data[12])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 15), command, UnitsHelper.Units.None, 6, 1164, 6, 13, 2, (byte[] data) => data[13] * 256 + data[14])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_MisfireCylinder10TripEwma", 16), command, UnitsHelper.Units.None, 7, 1165, 7, 15, 2, (byte[] data) => data[15] * 256 + data[16])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			}
		};
	}

	public static PID[] GetPID22F506()
	{
		string command = "22F506";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F506_ActualChargeRate", "S"), command, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.05, UnitsHelper.Units.kW)
			{
				Id = 1166,
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F506_ActualChargeRate", "PI"), command, UnitsHelper.Units.kW, 1, 1167, 0, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F506_ActualChargeRate", "PJ"), command, UnitsHelper.Units.kW, 2, 1168, 1, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F506_ActualChargeRate", "PK"), command, UnitsHelper.Units.kW, 3, 1169, 2, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F506_ActualChargeRate", "PL"), command, UnitsHelper.Units.kW, 4, 1170, 3, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F506_ActualChargeRate", "PM"), command, UnitsHelper.Units.kW, 5, 1171, 4, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F506_ActualChargeRate", "PN"), command, UnitsHelper.Units.kW, 6, 1172, 5, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F506_ActualChargeRate", "PO"), command, UnitsHelper.Units.kW, 7, 1173, 6, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F506_ActualChargeRate", "PP"), command, UnitsHelper.Units.kW, 8, 1174, 7, 17, 2, (byte[] data) => (double)(data[17] * 256 + data[18]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			}
		};
	}

	public static PID[] GetPID22F507()
	{
		string command = "22F507";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F507_Temperature", "S"), command, (byte[] data) => data[1] - 40, UnitsHelper.Units.celicium)
			{
				Id = 1175,
				Minimum = -40.0,
				Maximum = 215.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F507_Temperature", "PI"), command, UnitsHelper.Units.celicium, 1, 1176, 0, 2, 1, (byte[] data) => data[2] - 40)
			{
				Minimum = -40.0,
				Maximum = 215.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F507_Temperature", "PJ"), command, UnitsHelper.Units.celicium, 2, 1177, 1, 3, 1, (byte[] data) => data[3] - 40)
			{
				Minimum = -40.0,
				Maximum = 215.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F507_Temperature", "PK"), command, UnitsHelper.Units.celicium, 3, 1178, 2, 4, 1, (byte[] data) => data[4] - 40)
			{
				Minimum = -40.0,
				Maximum = 215.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F507_Temperature", "PL"), command, UnitsHelper.Units.celicium, 4, 1179, 3, 5, 1, (byte[] data) => data[5] - 40)
			{
				Minimum = -40.0,
				Maximum = 215.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F507_Temperature", "PM"), command, UnitsHelper.Units.celicium, 5, 1180, 4, 6, 1, (byte[] data) => data[6] - 40)
			{
				Minimum = -40.0,
				Maximum = 215.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F507_Temperature", "PN"), command, UnitsHelper.Units.celicium, 6, 1181, 5, 7, 1, (byte[] data) => data[7] - 40)
			{
				Minimum = -40.0,
				Maximum = 215.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F507_Temperature", "PO"), command, UnitsHelper.Units.celicium, 7, 1182, 6, 8, 1, (byte[] data) => data[8] - 40)
			{
				Minimum = -40.0,
				Maximum = 215.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F507_Temperature", "PP"), command, UnitsHelper.Units.celicium, 8, 1183, 7, 9, 1, (byte[] data) => data[9] - 40)
			{
				Minimum = -40.0,
				Maximum = 215.0
			}
		};
	}

	public static PID[] GetPID22F508()
	{
		string command = "22F508";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F508_Current", "S"), command, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.05 - 1600.0, UnitsHelper.Units.A)
			{
				Id = 1184,
				Minimum = -1600.0,
				Maximum = 1676.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F508_Current", "PI"), command, UnitsHelper.Units.A, 1, 1185, 0, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.05 - 1600.0)
			{
				Minimum = -1600.0,
				Maximum = 1676.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F508_Current", "PJ"), command, UnitsHelper.Units.A, 2, 1186, 1, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.05 - 1600.0)
			{
				Minimum = -1600.0,
				Maximum = 1676.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F508_Current", "PK"), command, UnitsHelper.Units.A, 3, 1187, 2, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.05 - 1600.0)
			{
				Minimum = -1600.0,
				Maximum = 1676.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F508_Current", "PL"), command, UnitsHelper.Units.A, 4, 1188, 3, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.05 - 1600.0)
			{
				Minimum = -1600.0,
				Maximum = 1676.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F508_Current", "PM"), command, UnitsHelper.Units.A, 5, 1189, 4, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.05 - 1600.0)
			{
				Minimum = -1600.0,
				Maximum = 1676.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F508_Current", "PN"), command, UnitsHelper.Units.A, 6, 1190, 5, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.05 - 1600.0)
			{
				Minimum = -1600.0,
				Maximum = 1676.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F508_Current", "PO"), command, UnitsHelper.Units.A, 7, 1191, 6, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.05 - 1600.0)
			{
				Minimum = -1600.0,
				Maximum = 1676.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F508_Current", "PP"), command, UnitsHelper.Units.A, 8, 1192, 7, 17, 2, (byte[] data) => (double)(data[17] * 256 + data[18]) * 0.05 - 1600.0)
			{
				Minimum = -1600.0,
				Maximum = 1676.75
			}
		};
	}

	public static PID[] GetPID22F509()
	{
		string command = "22F509";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F509_VoltageLevel", "S"), command, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.05, UnitsHelper.Units.volts)
			{
				Id = 1193,
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F509_VoltageLevel", "PI"), command, UnitsHelper.Units.volts, 1, 1194, 0, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F509_VoltageLevel", "PJ"), command, UnitsHelper.Units.volts, 2, 1195, 1, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F509_VoltageLevel", "PK"), command, UnitsHelper.Units.volts, 3, 1196, 2, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F509_VoltageLevel", "PL"), command, UnitsHelper.Units.volts, 4, 1197, 3, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F509_VoltageLevel", "PM"), command, UnitsHelper.Units.volts, 5, 1198, 4, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F509_VoltageLevel", "PN"), command, UnitsHelper.Units.volts, 6, 1199, 5, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F509_VoltageLevel", "PO"), command, UnitsHelper.Units.volts, 7, 1200, 6, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F509_VoltageLevel", "PP"), command, UnitsHelper.Units.volts, 8, 1201, 7, 17, 2, (byte[] data) => (double)(data[17] * 256 + data[18]) * 0.05)
			{
				Minimum = 0.0,
				Maximum = 3276.75
			}
		};
	}

	public static PID[] GetPID22F50A()
	{
		string command = "22F50A";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F50A_1"), command, (byte[] data) => (uint)((data[1] << 24) | (data[2] << 16) | (data[3] << 8) | data[4]), UnitsHelper.Units.kWh)
			{
				Id = 1202,
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50A_Pack", "I"), command, UnitsHelper.Units.kWh, 1, 1203, 0, 5, 4, (byte[] data) => (uint)((data[5] << 24) | (data[6] << 16) | (data[7] << 8) | data[8]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50A_Pack", "J"), command, UnitsHelper.Units.kWh, 2, 1204, 1, 9, 4, (byte[] data) => (uint)((data[9] << 24) | (data[10] << 16) | (data[11] << 8) | data[12]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50A_Pack", "K"), command, UnitsHelper.Units.kWh, 3, 1205, 2, 13, 4, (byte[] data) => (uint)((data[13] << 24) | (data[14] << 16) | (data[15] << 8) | data[16]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50A_Pack", "L"), command, UnitsHelper.Units.kWh, 4, 1206, 3, 17, 4, (byte[] data) => (uint)((data[17] << 24) | (data[18] << 16) | (data[19] << 8) | data[20]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50A_Pack", "M"), command, UnitsHelper.Units.kWh, 5, 1207, 4, 21, 4, (byte[] data) => (uint)((data[21] << 24) | (data[22] << 16) | (data[23] << 8) | data[24]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50A_Pack", "N"), command, UnitsHelper.Units.kWh, 6, 1208, 5, 25, 4, (byte[] data) => (uint)((data[25] << 24) | (data[26] << 16) | (data[27] << 8) | data[28]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50A_Pack", "O"), command, UnitsHelper.Units.kWh, 7, 1209, 6, 29, 4, (byte[] data) => (uint)((data[29] << 24) | (data[30] << 16) | (data[31] << 8) | data[32]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50A_Pack", "P"), command, UnitsHelper.Units.kWh, 8, 1210, 7, 33, 4, (byte[] data) => (uint)((data[33] << 24) | (data[34] << 16) | (data[35] << 8) | data[36]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			}
		};
	}

	public static PID[] GetPID22F50B()
	{
		string command = "22F50B";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F50B_1"), command, (byte[] data) => (uint)((data[1] << 24) | (data[2] << 16) | (data[3] << 8) | data[4]), UnitsHelper.Units.kWh)
			{
				Id = 1211,
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50B_Pack", "I"), command, UnitsHelper.Units.kWh, 1, 1212, 0, 5, 4, (byte[] data) => (uint)((data[5] << 24) | (data[6] << 16) | (data[7] << 8) | data[8]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50B_Pack", "J"), command, UnitsHelper.Units.kWh, 2, 1213, 1, 9, 4, (byte[] data) => (uint)((data[9] << 24) | (data[10] << 16) | (data[11] << 8) | data[12]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50B_Pack", "K"), command, UnitsHelper.Units.kWh, 3, 1214, 2, 13, 4, (byte[] data) => (uint)((data[13] << 24) | (data[14] << 16) | (data[15] << 8) | data[16]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50B_Pack", "L"), command, UnitsHelper.Units.kWh, 4, 1215, 3, 17, 4, (byte[] data) => (uint)((data[17] << 24) | (data[18] << 16) | (data[19] << 8) | data[20]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50B_Pack", "M"), command, UnitsHelper.Units.kWh, 5, 1216, 4, 21, 4, (byte[] data) => (uint)((data[21] << 24) | (data[22] << 16) | (data[23] << 8) | data[24]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50B_Pack", "N"), command, UnitsHelper.Units.kWh, 6, 1217, 5, 25, 4, (byte[] data) => (uint)((data[25] << 24) | (data[26] << 16) | (data[27] << 8) | data[28]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50B_Pack", "O"), command, UnitsHelper.Units.kWh, 7, 1218, 6, 29, 4, (byte[] data) => (uint)((data[29] << 24) | (data[30] << 16) | (data[31] << 8) | data[32]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50B_Pack", "P"), command, UnitsHelper.Units.kWh, 8, 1219, 7, 33, 4, (byte[] data) => (uint)((data[33] << 24) | (data[34] << 16) | (data[35] << 8) | data[36]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			}
		};
	}

	public static PID[] GetPID22F50C()
	{
		string command = "22F50C";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F50C_Energy", "S"), command, (byte[] data) => (double)(uint)((data[1] << 24) | (data[2] << 16) | (data[3] << 8) | data[4]) * 100.0, UnitsHelper.Units.Wh)
			{
				Id = 1220,
				Minimum = 0.0,
				Maximum = 429496729500.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50C_Energy", "PI"), command, UnitsHelper.Units.Wh, 1, 1221, 0, 5, 4, (byte[] data) => (double)(uint)((data[5] << 24) | (data[6] << 16) | (data[7] << 8) | data[8]) * 100.0)
			{
				Minimum = 0.0,
				Maximum = 429496729500.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50C_Energy", "PJ"), command, UnitsHelper.Units.Wh, 2, 1222, 1, 9, 4, (byte[] data) => (double)(uint)((data[9] << 24) | (data[10] << 16) | (data[11] << 8) | data[12]) * 100.0)
			{
				Minimum = 0.0,
				Maximum = 429496729500.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50C_Energy", "PK"), command, UnitsHelper.Units.Wh, 3, 1223, 2, 13, 4, (byte[] data) => (double)(uint)((data[13] << 24) | (data[14] << 16) | (data[15] << 8) | data[16]) * 100.0)
			{
				Minimum = 0.0,
				Maximum = 429496729500.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50C_Energy", "PL"), command, UnitsHelper.Units.Wh, 4, 1224, 3, 17, 4, (byte[] data) => (double)(uint)((data[17] << 24) | (data[18] << 16) | (data[19] << 8) | data[20]) * 100.0)
			{
				Minimum = 0.0,
				Maximum = 429496729500.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50C_Energy", "PM"), command, UnitsHelper.Units.Wh, 5, 1225, 4, 21, 4, (byte[] data) => (double)(uint)((data[21] << 24) | (data[22] << 16) | (data[23] << 8) | data[24]) * 100.0)
			{
				Minimum = 0.0,
				Maximum = 429496729500.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50C_Energy", "PN"), command, UnitsHelper.Units.Wh, 6, 1226, 5, 25, 4, (byte[] data) => (double)(uint)((data[25] << 24) | (data[26] << 16) | (data[27] << 8) | data[28]) * 100.0)
			{
				Minimum = 0.0,
				Maximum = 429496729500.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50C_Energy", "PO"), command, UnitsHelper.Units.Wh, 7, 1227, 6, 29, 4, (byte[] data) => (double)(uint)((data[29] << 24) | (data[30] << 16) | (data[31] << 8) | data[32]) * 100.0)
			{
				Minimum = 0.0,
				Maximum = 429496729500.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50C_Energy", "PP"), command, UnitsHelper.Units.Wh, 8, 1228, 7, 33, 4, (byte[] data) => (double)(uint)((data[33] << 24) | (data[34] << 16) | (data[35] << 8) | data[36]) * 100.0)
			{
				Minimum = 0.0,
				Maximum = 429496729500.0
			}
		};
	}

	public static PID[] GetPID22F50D()
	{
		string command = "22F50D";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F50D_SOH", "S"), command, (byte[] data) => (double)(int)data[1] * 0.4, UnitsHelper.Units.percent)
			{
				Id = 1229,
				Minimum = 0.0,
				Maximum = 102.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50D_SOH", "PI"), command, UnitsHelper.Units.percent, 1, 1230, 0, 2, 1, (byte[] data) => (double)(int)data[2] * 0.4)
			{
				Minimum = 0.0,
				Maximum = 102.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50D_SOH", "PJ"), command, UnitsHelper.Units.percent, 2, 1231, 1, 3, 1, (byte[] data) => (double)(int)data[3] * 0.4)
			{
				Minimum = 0.0,
				Maximum = 102.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50D_SOH", "PK"), command, UnitsHelper.Units.percent, 3, 1232, 2, 4, 1, (byte[] data) => (double)(int)data[4] * 0.4)
			{
				Minimum = 0.0,
				Maximum = 102.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50D_SOH", "PL"), command, UnitsHelper.Units.percent, 4, 1233, 3, 5, 1, (byte[] data) => (double)(int)data[5] * 0.4)
			{
				Minimum = 0.0,
				Maximum = 102.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50D_SOH", "PM"), command, UnitsHelper.Units.percent, 5, 1234, 4, 6, 1, (byte[] data) => (double)(int)data[6] * 0.4)
			{
				Minimum = 0.0,
				Maximum = 102.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50D_SOH", "PN"), command, UnitsHelper.Units.percent, 6, 1235, 5, 7, 1, (byte[] data) => (double)(int)data[7] * 0.4)
			{
				Minimum = 0.0,
				Maximum = 102.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50D_SOH", "PO"), command, UnitsHelper.Units.percent, 7, 1236, 6, 8, 1, (byte[] data) => (double)(int)data[8] * 0.4)
			{
				Minimum = 0.0,
				Maximum = 102.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50D_SOH", "PP"), command, UnitsHelper.Units.percent, 8, 1237, 7, 9, 1, (byte[] data) => (double)(int)data[9] * 0.4)
			{
				Minimum = 0.0,
				Maximum = 102.0
			}
		};
	}

	public static PID[] GetPID22F50E()
	{
		string command = "22F50E";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F50E_MinSoC", "S"), command, (byte[] data) => (double)(data[1] * 256 + data[2]) * (1.0 / 640.0), UnitsHelper.Units.percent)
			{
				Id = 1238,
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50E_MinSoC", "PI"), command, UnitsHelper.Units.percent, 1, 1239, 0, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50E_MinSoC", "PJ"), command, UnitsHelper.Units.percent, 2, 1240, 1, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50E_MinSoC", "PK"), command, UnitsHelper.Units.percent, 3, 1241, 2, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50E_MinSoC", "PL"), command, UnitsHelper.Units.percent, 4, 1242, 3, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50E_MinSoC", "PM"), command, UnitsHelper.Units.percent, 5, 1243, 4, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50E_MinSoC", "PN"), command, UnitsHelper.Units.percent, 6, 1244, 5, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50E_MinSoC", "PO"), command, UnitsHelper.Units.percent, 7, 1245, 6, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50E_MinSoC", "PP"), command, UnitsHelper.Units.percent, 8, 1246, 7, 17, 2, (byte[] data) => (double)(data[17] * 256 + data[18]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			}
		};
	}

	public static PID[] GetPID22F50F()
	{
		string command = "22F50F";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F50F_MaxSoc", "S"), command, (byte[] data) => (double)(data[1] * 256 + data[2]) * (1.0 / 640.0), UnitsHelper.Units.percent)
			{
				Id = 1247,
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50F_MaxSoc", "PI"), command, UnitsHelper.Units.percent, 1, 1248, 0, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50F_MaxSoc", "PJ"), command, UnitsHelper.Units.percent, 2, 1249, 1, 5, 2, (byte[] data) => (double)(data[5] * 256 + data[6]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50F_MaxSoc", "PK"), command, UnitsHelper.Units.percent, 3, 1250, 2, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50F_MaxSoc", "PL"), command, UnitsHelper.Units.percent, 4, 1251, 3, 9, 2, (byte[] data) => (double)(data[9] * 256 + data[10]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50F_MaxSoc", "PM"), command, UnitsHelper.Units.percent, 5, 1252, 4, 11, 2, (byte[] data) => (double)(data[11] * 256 + data[12]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50F_MaxSoc", "PN"), command, UnitsHelper.Units.percent, 6, 1253, 5, 13, 2, (byte[] data) => (double)(data[13] * 256 + data[14]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50F_MaxSoc", "PO"), command, UnitsHelper.Units.percent, 7, 1254, 6, 15, 2, (byte[] data) => (double)(data[15] * 256 + data[16]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F50F_MaxSoc", "PP"), command, UnitsHelper.Units.percent, 8, 1255, 7, 17, 2, (byte[] data) => (double)(data[17] * 256 + data[18]) * (1.0 / 640.0))
			{
				Minimum = 0.0,
				Maximum = 102.3984375
			}
		};
	}

	public static PID[] GetPID22F510()
	{
		string command = "22F510";
		return new PID[9]
		{
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F510_DischargeEnergy", "S"), command, (byte[] data) => (double)(data[1] * 65536 + data[2] * 256 + data[3]) * 0.001, UnitsHelper.Units.kWh)
			{
				Id = 1256,
				Minimum = 0.0,
				Maximum = 16777.215
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F510_DischargeEnergy", "PI"), command, UnitsHelper.Units.kWh, 1, 1257, 0, 4, 3, (byte[] data) => (double)(data[4] * 65536 + data[5] * 256 + data[6]) * 0.001)
			{
				Minimum = 0.0,
				Maximum = 16777.215
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F510_DischargeEnergy", "PJ"), command, UnitsHelper.Units.kWh, 2, 1258, 1, 7, 3, (byte[] data) => (double)(data[7] * 65536 + data[8] * 256 + data[9]) * 0.001)
			{
				Minimum = 0.0,
				Maximum = 16777.215
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F510_DischargeEnergy", "PK"), command, UnitsHelper.Units.kWh, 3, 1259, 2, 10, 3, (byte[] data) => (double)(data[10] * 65536 + data[11] * 256 + data[12]) * 0.001)
			{
				Minimum = 0.0,
				Maximum = 16777.215
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F510_DischargeEnergy", "PL"), command, UnitsHelper.Units.kWh, 4, 1260, 3, 13, 3, (byte[] data) => (double)(data[13] * 65536 + data[14] * 256 + data[15]) * 0.001)
			{
				Minimum = 0.0,
				Maximum = 16777.215
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F510_DischargeEnergy", "PM"), command, UnitsHelper.Units.kWh, 5, 1261, 4, 16, 3, (byte[] data) => (double)(data[16] * 65536 + data[17] * 256 + data[18]) * 0.001)
			{
				Minimum = 0.0,
				Maximum = 16777.215
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F510_DischargeEnergy", "PN"), command, UnitsHelper.Units.kWh, 6, 1262, 5, 19, 3, (byte[] data) => (double)(data[19] * 65536 + data[20] * 256 + data[21]) * 0.001)
			{
				Minimum = 0.0,
				Maximum = 16777.215
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F510_DischargeEnergy", "PO"), command, UnitsHelper.Units.kWh, 7, 1263, 6, 22, 3, (byte[] data) => (double)(data[22] * 65536 + data[23] * 256 + data[24]) * 0.001)
			{
				Minimum = 0.0,
				Maximum = 16777.215
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F510_DischargeEnergy", "PP"), command, UnitsHelper.Units.kWh, 8, 1264, 7, 25, 3, (byte[] data) => (double)(data[25] * 65536 + data[26] * 256 + data[27]) * 0.001)
			{
				Minimum = 0.0,
				Maximum = 16777.215
			}
		};
	}

	public static PID[] GetPID22F511()
	{
		string command = "22F511";
		return new PIDWithFloatValueFormula[4]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F511_1"), command, (byte[] data) => (sbyte)data[0], UnitsHelper.Units.None)
			{
				Id = 1265,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F511_2"), command, (byte[] data) => data[1] * 256 + data[2] - 32768, UnitsHelper.Units.W)
			{
				Id = 1266,
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F511_3"), command, (byte[] data) => (sbyte)data[3], UnitsHelper.Units.None)
			{
				Id = 1267,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F511_4"), command, (byte[] data) => data[4] * 256 + data[5] - 32768, UnitsHelper.Units.W)
			{
				Id = 1268,
				Minimum = -32768.0,
				Maximum = 32767.0
			}
		};
	}

	public static PID[] GetPID22F512()
	{
		string command = "22F512";
		return new PIDWithFloatValueFormula[4]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F512_1"), command, (byte[] data) => (sbyte)data[0], UnitsHelper.Units.None)
			{
				Id = 1269,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F512_2"), command, (byte[] data) => data[1] * 256 + data[2] - 32768, UnitsHelper.Units.W)
			{
				Id = 1270,
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F512_3"), command, (byte[] data) => (sbyte)data[3], UnitsHelper.Units.None)
			{
				Id = 1271,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F512_4"), command, (byte[] data) => data[4] * 256 + data[5] - 32768, UnitsHelper.Units.W)
			{
				Id = 1272,
				Minimum = -32768.0,
				Maximum = 32767.0
			}
		};
	}

	public static PID[] GetPID22F513()
	{
		string command = "22F513";
		return new PIDWithFloatValueFormula[4]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F513_1"), command, (byte[] data) => (sbyte)data[0], UnitsHelper.Units.None)
			{
				Id = 1273,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F513_2"), command, (byte[] data) => BitHelpers.GetInt16BigEndian(data[1], data[2]), UnitsHelper.Units.A)
			{
				Id = 1274,
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F513_3"), command, (byte[] data) => (sbyte)data[3], UnitsHelper.Units.None)
			{
				Id = 1275,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F513_4"), command, (byte[] data) => BitHelpers.GetInt16BigEndian(data[4], data[5]), UnitsHelper.Units.A)
			{
				Id = 1276,
				Minimum = -32768.0,
				Maximum = 32767.0
			}
		};
	}

	public static PID[] GetPID22F514()
	{
		string command = "22F514";
		return new PIDWithFloatValueFormula[4]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F514_1"), command, (byte[] data) => (sbyte)data[0], UnitsHelper.Units.None)
			{
				Id = 1277,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F514_2"), command, (byte[] data) => BitHelpers.GetInt16BigEndian(data[1], data[2]), UnitsHelper.Units.A)
			{
				Id = 1278,
				Minimum = -32768.0,
				Maximum = 32767.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F514_3"), command, (byte[] data) => (sbyte)data[3], UnitsHelper.Units.None)
			{
				Id = 1279,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F514_4"), command, (byte[] data) => BitHelpers.GetInt16BigEndian(data[4], data[5]), UnitsHelper.Units.A)
			{
				Id = 1280,
				Minimum = -32768.0,
				Maximum = 32767.0
			}
		};
	}

	public static PID[] GetPID22F515()
	{
		string command = "22F515";
		return new PIDWithFloatValueFormula[2]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F515_1"), command, (byte[] data) => (sbyte)data[0], UnitsHelper.Units.None)
			{
				Id = 1281,
				Minimum = -128.0,
				Maximum = 127.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F515_2"), command, (byte[] data) => data[1] * 256 + data[2], UnitsHelper.Units.Wh)
			{
				Id = 1282,
				Minimum = 0.0,
				Maximum = 32767.0
			}
		};
	}

	public static PID[] GetPID22F517()
	{
		string command = "22F517";
		return new PIDWithFloatValueFormula[2]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F517_1"), command, (byte[] data) => (int)data[0], UnitsHelper.Units.percent)
			{
				Id = 1284,
				Minimum = 0.0,
				Maximum = 100.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F517_2"), command, (byte[] data) => (int)data[1], UnitsHelper.Units.percent)
			{
				Id = 1285,
				Minimum = 0.0,
				Maximum = 100.0
			}
		};
	}

	public static PID[] GetPID22F518()
	{
		string command = "22F518";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (uint)((data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3]), UnitsHelper.Units.seconds)
			{
				Id = 1283,
				Minimum = 1.0,
				Maximum = 4294967295.0
			}
		};
	}

	public static PID[] GetPID22F519()
	{
		string command = "22F519";
		return new PIDWithFloatValueFormula[6]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F519_1"), command, (byte[] data) => (int)data[0], UnitsHelper.Units.None)
			{
				Id = 1286,
				Minimum = 0.0,
				Maximum = 255.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F519_2"), command, (byte[] data) => (int)data[1], UnitsHelper.Units.None)
			{
				Id = 1287,
				Minimum = 0.0,
				Maximum = 255.0
			},
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F519_NegativeEventCounter", 'C'), command, (byte[] data) => (int)data[2], UnitsHelper.Units.None)
			{
				Id = 1288,
				Minimum = 0.0,
				Maximum = 255.0
			},
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F519_NegativeEventCounter", 'D'), command, (byte[] data) => (int)data[3], UnitsHelper.Units.None)
			{
				Id = 1289,
				Minimum = 0.0,
				Maximum = 255.0
			},
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F519_NegativeEventCounter", 'E'), command, (byte[] data) => (int)data[4], UnitsHelper.Units.None)
			{
				Id = 1290,
				Minimum = 0.0,
				Maximum = 255.0
			},
			new PIDWithFloatValueFormula(GetFormattedResourceString("PID_22F519_NegativeEventCounter", 'F'), command, (byte[] data) => (int)data[5], UnitsHelper.Units.None)
			{
				Id = 1291,
				Minimum = 0.0,
				Maximum = 255.0
			}
		};
	}

	public static PID[] GetPID22F51A()
	{
		string command = "22F51A";
		return new PIDWithFloatValueFormula[6]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F51A_1"), command, (byte[] data) => (double)(int)data[0] * 100.0 / 255.0, UnitsHelper.Units.percent)
			{
				Id = 1292,
				Minimum = 0.0,
				Maximum = 100.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F51A_2"), command, (byte[] data) => (double)(int)data[1] * 100.0 / 255.0, UnitsHelper.Units.percent)
			{
				Id = 1293,
				Minimum = 0.0,
				Maximum = 100.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F51A_3"), command, (byte[] data) => (double)(int)data[2] * 100.0 / 255.0, UnitsHelper.Units.percent)
			{
				Id = 1294,
				Minimum = 0.0,
				Maximum = 100.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F51A_4"), command, (byte[] data) => (double)(int)data[3] * 100.0 / 255.0, UnitsHelper.Units.percent)
			{
				Id = 1295,
				Minimum = 0.0,
				Maximum = 100.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F51A_5"), command, (byte[] data) => (double)(int)data[4] * 100.0 / 255.0, UnitsHelper.Units.percent)
			{
				Id = 1296,
				Minimum = 0.0,
				Maximum = 100.0
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F51A_6"), command, (byte[] data) => (double)(int)data[5] * 100.0 / 255.0, UnitsHelper.Units.percent)
			{
				Id = 1297,
				Minimum = 0.0,
				Maximum = 100.0
			}
		};
	}

	public static PID[] GetPID22F51B()
	{
		string command = "22F51B";
		ModernPIDWithFloatValue[] array = new ModernPIDWithFloatValue[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 0, 1298, 0, 1, 1, (byte[] data) => data[1] & 3)
			{
				Minimum = 0.0,
				Maximum = 3.0
			},
			null,
			null,
			null
		};
		array[0]._TextValuesDict[0] = "not set";
		array[0]._TextValuesDict[1] = "set";
		array[0]._TextValuesDict[2] = Translate.GetString("PID_Val_Error");
		array[0]._TextValuesDict[3] = Translate.GetString("PID_Val_NotAvailable");
		array[1] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 1, 1299, 1, 1, 1, (byte[] data) => (data[1] >> 2) & 3)
		{
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[1]._TextValuesDict[0] = Translate.GetString("PID_Val_Off");
		array[1]._TextValuesDict[1] = "on";
		array[1]._TextValuesDict[2] = Translate.GetString("PID_Val_Error");
		array[1]._TextValuesDict[3] = Translate.GetString("PID_Val_NotAvailable");
		array[2] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 2, 1300, 2, 1, 1, (byte[] data) => (data[1] >> 4) & 3)
		{
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[2]._TextValuesDict[0] = "released";
		array[2]._TextValuesDict[1] = "depressed";
		array[2]._TextValuesDict[2] = Translate.GetString("PID_Val_Error");
		array[2]._TextValuesDict[3] = Translate.GetString("PID_Val_NotAvailable");
		array[3] = new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 1301, 3, 1, 1, (byte[] data) => (data[1] >> 6) & 3)
		{
			Minimum = 0.0,
			Maximum = 3.0
		};
		array[3]._TextValuesDict[0] = "released";
		array[3]._TextValuesDict[1] = "depressed";
		array[3]._TextValuesDict[2] = Translate.GetString("PID_Val_Error");
		array[3]._TextValuesDict[3] = Translate.GetString("PID_Val_NotAvailable");
		return array;
	}

	public static PID[] GetPID22F51C()
	{
		string command = "22F51C";
		return new ModernPIDWithFloatValue[2]
		{
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F51C_DPF_Ash_Load", 1), command, UnitsHelper.Units.percent, 0, 1302, 0, 1, 1, (byte[] data) => (double)(int)data[1] * 100.0 / 255.0)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(GetFormattedResourceString("PID_22F51C_DPF_Ash_Load", 2), command, UnitsHelper.Units.percent, 1, 1303, 1, 2, 1, (byte[] data) => (double)(int)data[2] * 100.0 / 255.0)
			{
				Minimum = 0.0,
				Maximum = 100.0
			}
		};
	}

	public static PID[] GetPID22F51D()
	{
		string command = "22F51D";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)BitHelpers.GetInt16BigEndian(data[0], data[1]) * 0.01, UnitsHelper.Units.kPa)
			{
				Id = 1304,
				Minimum = -327.68,
				Maximum = 327.67
			}
		};
	}

	public static PID[] GetPID22F51E()
	{
		string command = "22F51E";
		ModernPIDWithFloatValue[] array = new ModernPIDWithFloatValue[5]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 0, 1305, 0, 1, 1, (byte[] data) => (double)(int)data[1] * 100.0 / 255.0)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 1, 1306, 1, 2, 1, (byte[] data) => (double)(int)data[2] * 100.0 / 255.0)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kPa, 2, 1307, 2, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.1 - 100.0)
			{
				Minimum = -100.0,
				Maximum = 6235.5
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.percent, 3, 1308, 3, 5, 1, (byte[] data) => (double)(int)data[5] * 100.0 / 255.0)
			{
				Minimum = 0.0,
				Maximum = 100.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 4, 1309, 4, 6, 1, (byte[] data) => data[6] & 3)
			{
				Minimum = 0.0,
				Maximum = 3.0
			}
		};
		array[4]._TextValuesDict[0] = "commanded off";
		array[4]._TextValuesDict[1] = "commanded on";
		array[4]._TextValuesDict[2] = Translate.GetString("PID_Val_Error");
		array[4]._TextValuesDict[3] = Translate.GetString("PID_Val_NotAvailable");
		return array;
	}

	public static PID[] GetPID22F51F()
	{
		string command = "22F51F";
		return new PIDWithFloatValueFormula[2]
		{
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F51F_1"), command, (byte[] data) => (double)BitHelpers.GetInt32BigEndian(data[0], data[1], data[2], data[3]) / 3600000.0, UnitsHelper.Units.grads)
			{
				Id = 1310,
				Minimum = -149.13080888888888,
				Maximum = 149.13080861111112
			},
			new PIDWithFloatValueFormula(PID.GetResourceString("PID_22F51F_2"), command, (byte[] data) => (double)BitHelpers.GetInt32BigEndian(data[4], data[5], data[6], data[7]) / 3600000.0, UnitsHelper.Units.grads)
			{
				Id = 1311,
				Minimum = -298.26161777777776,
				Maximum = 298.2616175
			}
		};
	}

	public static PID[] GetPID22F521()
	{
		string command = "22F521";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(uint)((data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3]) * 0.001, UnitsHelper.Units.kWh)
			{
				Id = 1312,
				Minimum = 0.0,
				Maximum = 4294967.295
			}
		};
	}

	public static PID[] GetPID22F522()
	{
		string command = "22F522";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (uint)((data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3]), UnitsHelper.Units.gramms)
			{
				Id = 1313,
				Minimum = 0.0,
				Maximum = 4294967295.0
			}
		};
	}

	public static PID[] GetPID22F523()
	{
		string command = "22F523";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.1, UnitsHelper.Units.kW)
			{
				Id = 1314,
				Minimum = 0.0,
				Maximum = 6553.5
			}
		};
	}

	public static PID[] GetPID22F524()
	{
		string command = "22F524";
		return new ModernPIDWithFloatValue[4]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.km, 0, 1315, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 0.01)
			{
				Minimum = 0.0,
				Maximum = 655.35
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.gramms, 1, 1316, 1, 3, 2, (byte[] data) => data[3] * 256 + data[4])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.gramms, 2, 1317, 2, 5, 2, (byte[] data) => data[5] * 256 + data[6])
			{
				Minimum = 0.0,
				Maximum = 65535.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kWh, 3, 1318, 3, 7, 2, (byte[] data) => (double)(data[7] * 256 + data[8]) * 0.1)
			{
				Minimum = 0.0,
				Maximum = 6553.5
			}
		};
	}

	public static PID[] GetPID22F525()
	{
		string command = "22F525";
		return new ModernPIDWithFloatValue[5]
		{
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.gramms, 0, 1319, 0, 1, 2, (byte[] data) => (double)(data[1] * 256 + data[2]) * 100000.0)
			{
				Minimum = 0.0,
				Maximum = 6553500000.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.kmh, 1, 1320, 1, 3, 2, (byte[] data) => (double)(data[3] * 256 + data[4]) * 0.01)
			{
				Minimum = 0.0,
				Maximum = 655.35
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 2, 1321, 2, 5, 4, (byte[] data) => (uint)((data[5] << 24) | (data[6] << 16) | (data[7] << 8) | data[8]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 3, 1322, 3, 9, 4, (byte[] data) => (uint)((data[9] << 24) | (data[10] << 16) | (data[11] << 8) | data[12]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			},
			new ModernPIDWithFloatValue(command, UnitsHelper.Units.None, 4, 1323, 4, 13, 4, (byte[] data) => (uint)((data[13] << 24) | (data[14] << 16) | (data[15] << 8) | data[16]))
			{
				Minimum = 0.0,
				Maximum = 4294967295.0
			}
		};
	}

	public static PID[] GetPID22F526()
	{
		string command = "22F526";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.05, UnitsHelper.Units.kW)
			{
				Id = 1324,
				Minimum = 0.0,
				Maximum = 3276.75
			}
		};
	}

	public static PID[] GetPID22F527()
	{
		string command = "22F527";
		PIDWithFloatValueFormula[] array = new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (int)data[0], UnitsHelper.Units.None)
			{
				Id = 1325,
				Minimum = 0.0,
				Maximum = 255.0
			}
		};
		array[0]._TextValuesDict[0] = "invalid";
		array[0]._TextValuesDict[1] = "vehicle sensors used (AC charging)";
		array[0]._TextValuesDict[2] = "vehicle sensors used (DC charging)";
		array[0]._TextValuesDict[3] = "off board sensors used";
		return array;
	}

	public static PID[] GetPID22F528()
	{
		string command = "22F528";
		return new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (double)(data[0] * 256 + data[1]) * 0.05, UnitsHelper.Units.kW)
			{
				Id = 1326,
				Minimum = 0.0,
				Maximum = 3276.75
			}
		};
	}

	public static PID[] GetPID22F529()
	{
		string command = "22F529";
		PIDWithFloatValueFormula[] array = new PIDWithFloatValueFormula[1]
		{
			new PIDWithFloatValueFormula(command, (byte[] data) => (int)data[0], UnitsHelper.Units.None)
			{
				Id = 1327,
				Minimum = 0.0,
				Maximum = 255.0
			}
		};
		array[0]._TextValuesDict[0] = "invalid";
		array[0]._TextValuesDict[1] = "vehicle sensors used";
		array[0]._TextValuesDict[2] = "off board sensors used";
		return array;
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221101_EngineCoolantTemperature()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0105"), "221101", (byte[] data) => data[0] - 50, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Id = 245,
			Role = Roles.Coolant
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221102_VehicleSpeed()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010D"), "221102", (byte[] data) => (double)(int)data[0] * 2.0 * SharedSettings.Current.SpeedCorrectionFactor, UnitsHelper.Units.kmh)
		{
			Minimum = 0.0,
			Maximum = 220.0,
			Role = Roles.Speed
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221103_ControlModuleVoltage()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0142"), "221103", (byte[] data) => (double)(int)data[0] * 0.08, UnitsHelper.Units.volts)
		{
			Minimum = 9.0,
			Maximum = 15.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221104_FuelTemperature()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221104"), "221104", (byte[] data) => data[0] - 50, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221105_EGRTemperature()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221105"), "221105", (byte[] data) => (double)(int)data[0] * 0.02, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221106_IntakeAirTemperature()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010F"), "221106", (byte[] data) => data[0] - 50, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0,
			Role = Roles.IAT
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221107_TimingAdvance2()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010E") + " #2", "221107", (byte[] data) => 50 - data[0], UnitsHelper.Units.grads)
		{
			Minimum = -45.0,
			Maximum = 45.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221108_TimingAdvance3()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010E") + " #3", "221108", (byte[] data) => 70 - data[0], UnitsHelper.Units.grads)
		{
			Minimum = -45.0,
			Maximum = 45.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221109_TimingAdvance4()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010E") + " #4", "221109", (byte[] data) => 80 - data[0], UnitsHelper.Units.grads)
		{
			Minimum = -45.0,
			Maximum = 45.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22110A_TimingAdvance1()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010E") + " #1", "22110A", (byte[] data) => 110 - data[0], UnitsHelper.Units.grads)
		{
			Minimum = -45.0,
			Maximum = 45.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22110B_IdleValve()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22110B_IdleValve"), "22110B", (byte[] data) => (double)(int)data[0] * 0.5, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22110C_IdleValveSteps()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22110B_IdleValveSteps"), "22110C", (byte[] data) => (double)(int)data[0] * 0.5, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 255.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22110D_IdleRPMSetpoint()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22110D_IdleRPMSetpoint"), "22110D", (byte[] data) => (double)(int)data[0] * 12.5, UnitsHelper.Units.rpm)
		{
			Minimum = 0.0,
			Maximum = 3000.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22110E_MAPSensorVoltage()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22110E_MAPSensorVoltage"), "22110E", (byte[] data) => (double)(int)data[0] * 0.02, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 3000.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22110F_EVAPSteps()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22110F_EVAPSteps"), "22110F", (byte[] data) => (int)data[0], UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 255.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221110_EVAPPercent()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221110_EVAPPercent"), "221110", (byte[] data) => (double)(int)data[0] * 0.5, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221111_FuelTemperature()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221104"), "221111", (byte[] data) => data[0] - 50, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221112_EGRSteps()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221112_EGRSteps"), "221112", (byte[] data) => (double)(int)data[0] * 0.5, UnitsHelper.Units.None)
		{
			Minimum = 0.0,
			Maximum = 255.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221114_FuelLevel()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_012F"), "221114", (byte[] data) => (double)(int)data[0] * 0.04, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Role = Roles.FuelLevelInputPercent
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221117_CalculatedLoadValue()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0104"), "221117", (byte[] data) => (double)(int)data[0] * 100.0 / 256.0, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Role = Roles.LOAD_PCT
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221118_O2B1S1()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0114"), "221118", (byte[] data) => (double)(int)data[0] / 100.0, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221119_O2B2S1()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0118"), "221119", (byte[] data) => (double)(int)data[0] / 100.0, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22111A_O2B1S2()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0115"), "22111A", (byte[] data) => (double)(int)data[0] / 100.0, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22111B_O2B2S2()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0119"), "22111B", (byte[] data) => (double)(int)data[0] / 100.0, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 1.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22111C_ThrottlePosition1()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0111") + " #1", "22111C", (byte[] data) => (double)(int)data[0] * 0.02, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Role = Roles.Throttle
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22111D_ThrottlePosition2()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0111") + " #2", "22111D", (byte[] data) => (double)(int)data[0] * 0.02, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Role = Roles.Throttle
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22111E_ThrottlePosition3()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0111") + " #3", "22111E", (byte[] data) => (double)(int)data[0] * 0.035, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Role = Roles.Throttle
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22111F_EngingeOilTemperature()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_015C"), "22111F", (byte[] data) => data[0] - 50, UnitsHelper.Units.celicium)
		{
			Minimum = -40.0,
			Maximum = 150.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221123_STFTBank1()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0106"), "221123", (byte[] data) => data[0] - 100, UnitsHelper.Units.percent)
		{
			Minimum = -25.0,
			Maximum = 25.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221124_STFTBank2()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0108"), "221124", (byte[] data) => data[0] - 100, UnitsHelper.Units.percent)
		{
			Minimum = -25.0,
			Maximum = 25.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221125_LTFTBank1()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0107"), "221125", (byte[] data) => data[0] - 100, UnitsHelper.Units.percent)
		{
			Minimum = -25.0,
			Maximum = 25.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221126_LTFTBank2()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0109"), "221126", (byte[] data) => data[0] - 100, UnitsHelper.Units.percent)
		{
			Minimum = -25.0,
			Maximum = 25.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221150_O2SensorHeaterDuty()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221150_O2SensorHeaterDuty"), "221150", (byte[] data) => (double)(int)data[0] * 10.0, UnitsHelper.Units.percent)
		{
			Minimum = 0.0,
			Maximum = 100.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221201_EngineRPM()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010C"), "221201", (byte[] data) => ABFormula(data) * 12.5, UnitsHelper.Units.rpm)
		{
			Minimum = 0.0,
			Maximum = 6000.0,
			Role = Roles.RPM
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221203_DistanceWithMIL()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0121"), "221203", (byte[] data) => ABFormula(data), UnitsHelper.Units.km)
		{
			Minimum = 0.0,
			Maximum = 66000.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221204_MAFVoltageB1()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221204_MAFVoltage") + "#1", "221204", (byte[] data) => ABFormula(data) * 0.005, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 66000.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221205_MAFVoltageB2()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221204_MAFVoltage") + "#2", "221205", (byte[] data) => ABFormula(data) * 0.005, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 66000.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221206_InjectionTimingB1()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221206_InjectionTiming") + "#1", "221206", (byte[] data) => ABFormula(data) * 0.01, UnitsHelper.Units.ms)
		{
			Minimum = 0.0,
			Maximum = 66000.0,
			Role = Roles.Injection
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221207_InjectionTimingB2()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221206_InjectionTiming") + "#2", "221207", (byte[] data) => ABFormula(data) * 0.01, UnitsHelper.Units.ms)
		{
			Minimum = 0.0,
			Maximum = 10.0,
			Role = Roles.Injection
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221208_BaseInjectionTiming()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221208_BaseInjectionTiming"), "221208", (byte[] data) => ABFormula(data) / 2048.0, UnitsHelper.Units.ms)
		{
			Minimum = 0.0,
			Maximum = 10.0,
			Role = Roles.Injection
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221209_MAF()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_0110"), "221209", (byte[] data) => ABFormula(data) * 0.01, UnitsHelper.Units.grams_sec)
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Role = Roles.MAF
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22120C_FuelPressure()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010A"), "22120C", (byte[] data) => ABFormula(data) * 20.0 / 65536.0, UnitsHelper.Units.kPa)
		{
			Minimum = 0.0,
			Maximum = 100.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22120D_AcceleratorPedalPositionSensor1Volts()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22120D_AcceleratorPedalPositionSensor1Volts"), "22120D", (byte[] data) => ABFormula(data) * 0.005, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 10.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22120E_AcceleratorPedalPositionSensor2Volts()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22120E_AcceleratorPedalPositionSensor2Volts"), "22120E", (byte[] data) => ABFormula(data) * 0.005, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 10.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22120F_ThrottlePositionSensor1Volts()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22120F_ThrottlePositionSensor1Volts"), "22120F", (byte[] data) => ABFormula(data) * 0.005, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 10.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_221210_ThrottlePositionSensor2Volts()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_221210_ThrottlePositionSensor2Volts"), "221210", (byte[] data) => ABFormula(data) * 0.005, UnitsHelper.Units.volts)
		{
			Minimum = 0.0,
			Maximum = 10.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_2212A1_VehicleSpeed()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_010D"), "2212A1", (byte[] data) => ABFormula(data) / 10.0, UnitsHelper.Units.kmh)
		{
			Minimum = 0.0,
			Maximum = 200.0,
			Role = Roles.Speed
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22121B_BaseInjectionTimingLowThreshold()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22121B_BaseInjectionTimingLowThreshold"), "22121B", (byte[] data) => ABFormula(data) / 2048.0, UnitsHelper.Units.ms)
		{
			Minimum = 0.0,
			Maximum = 10.0
		};
	}

	public static NC_PIDWithFloatValueFormula PID_Nissan_22121C_BaseInjectionTimingHighThreshold()
	{
		return new NC_PIDWithFloatValueFormula(PID.GetResourceString("PID_Nissan_22121C_BaseInjectionTimingHighThreshold"), "22121C", (byte[] data) => ABFormula(data) / 2048.0, UnitsHelper.Units.ms)
		{
			Minimum = 0.0,
			Maximum = 10.0
		};
	}
}
