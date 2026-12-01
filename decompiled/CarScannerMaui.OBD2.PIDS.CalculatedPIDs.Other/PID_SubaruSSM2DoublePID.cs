using System;
using System.Collections.Generic;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

public class PID_SubaruSSM2DoublePID : CalculatedPIDV2
{
	protected string s_pid_A;

	protected string s_pid_B;

	private IPIDFloatValue pid_A;

	private IPIDFloatValue pid_B;

	private Func<double, double, double> decode_action;

	public override bool IsAvailable
	{
		get
		{
			if (SharedSettings.Current.BrandAndProfile.Contains("SSM2"))
			{
				return true;
			}
			return false;
		}
		set
		{
		}
	}

	private PID_SubaruSSM2DoublePID(string command, string header, string name, string shortName, UnitsHelper.Units units, Roles role, string pid1, string pid2, Func<double, double, double> decode_action)
		: base(name, "", units)
	{
		Command = command;
		ShortName = shortName;
		Role = role;
		s_pid_A = pid1;
		s_pid_B = pid2;
		this.decode_action = decode_action;
		Minimum = 0.0;
		Maximum = 200.0;
		pid_A = new CustomPID("CARSCANNERGENERATEDPID", "GEN" + s_pid_A, s_pid_A, header, "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false, IsVisible: false);
		pid_B = new CustomPID("CARSCANNERGENERATEDPID", "GEN" + s_pid_B, s_pid_B, header, "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false, IsVisible: false);
	}

	public override void Initialize()
	{
		if (SharedSettings.Current.BrandAndProfile.Contains("SSM2"))
		{
			requiredPIDs.Clear();
			if (pid_A != null && pid_B != null)
			{
				requiredPIDs.Add(pid_A as PID);
				requiredPIDs.Add(pid_B as PID);
				DependencyPID = pid_B;
				IsAvailable = true;
			}
			else
			{
				IsAvailable = false;
			}
		}
		else
		{
			IsAvailable = false;
		}
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = decode_action(pid_A.Value, pid_B.Value);
		return true;
	}

	public static PID_SubaruSSM2DoublePID SSM2_RPM()
	{
		return new PID_SubaruSSM2DoublePID("SSM2_RPM", "7E0", Translate.GetString("PID_010C"), Translate.GetString("PID_010C"), UnitsHelper.Units.rpm, Roles.RPM, "A80000000E", "A80000000F", (double _A, double _B) => Math.Round((_A * 256.0 + _B) / 4.0))
		{
			Id = 636
		};
	}

	public static PID_SubaruSSM2DoublePID SSM2_MAF()
	{
		return new PID_SubaruSSM2DoublePID("SSM2_MAF", "7E0", Translate.GetString("PID_0110"), Translate.GetString("PID_0110_Short"), UnitsHelper.Units.grams_sec, Roles.MAF, "A800000013", "A800000014", (double _A, double _B) => (_A * 256.0 + _B) / 100.0)
		{
			Id = 637
		};
	}

	public static PID_SubaruSSM2DoublePID SSM2_O2S1()
	{
		return new PID_SubaruSSM2DoublePID("SSM2_O2S1", "7E0", Translate.GetString("PID_0114"), Translate.GetString("PID_0114"), UnitsHelper.Units.volts, Roles.None, "A800000016", "A800000017", (double _A, double _B) => (_A * 256.0 + _B) * 0.005)
		{
			Id = 638
		};
	}

	public static PID_SubaruSSM2DoublePID SSM2_O2S2()
	{
		return new PID_SubaruSSM2DoublePID("SSM2_O2S2", "7E0", Translate.GetString("PID_0115"), Translate.GetString("PID_0115"), UnitsHelper.Units.volts, Roles.None, "A800000018", "A800000019", (double _A, double _B) => (_A * 256.0 + _B) * 0.005)
		{
			Id = 639
		};
	}

	public static PID_SubaruSSM2DoublePID SSM2_O2S3()
	{
		return new PID_SubaruSSM2DoublePID("SSM2_O2S3", "7E0", Translate.GetString("PID_0118"), Translate.GetString("PID_0118"), UnitsHelper.Units.volts, Roles.None, "A80000001A", "A80000001B", (double _A, double _B) => (_A * 256.0 + _B) * 0.005)
		{
			Id = 640
		};
	}

	public static PID_SubaruSSM2DoublePID SSM2_ATF_DeteriorationDegree()
	{
		return new PID_SubaruSSM2DoublePID("SSM2_ATF_DeteriorationDegree", "7E1", "ATF deterioration", "ATF deterioration", UnitsHelper.Units.percent, Roles.None, "A800000296", "A800000297", (double _A, double _B) => (_A * 256.0 + _B) * 40.0 / 13107.0)
		{
			Id = 641
		};
	}

	public static IEnumerable<PID_SubaruSSM2DoublePID> GET_SSM2_PIDS()
	{
		return new List<PID_SubaruSSM2DoublePID>
		{
			new PID_SubaruSSM2DoublePID("SSM2_ActualFuelPumpCurrent", "7E0", "Actual fuel pump current", "Actual fuel pump current", UnitsHelper.Units.mA, Roles.None, "A8000001F8", "A8000001F9", (double _A, double _B) => _A * 256.0 + _B)
			{
				Id = 800
			},
			new PID_SubaruSSM2DoublePID("SSM2_ActualFuelPumpCurrent", "7E0", "DPF regeneration count", "DPF regeneration count", UnitsHelper.Units.None, Roles.None, "A80000029D", "A80000029E", (double _A, double _B) => _A * 256.0 + _B)
			{
				Id = 801
			},
			new PID_SubaruSSM2DoublePID("SSM2_FinalInjectionAmount", "7E0", "Final injection amount", "Final injection amount", UnitsHelper.Units.mm3, Roles.None, "A8000001E2", "A8000001E3", (double _A, double _B) => (_A * 256.0 + _B) * 0.0039)
			{
				Id = 802
			},
			new PID_SubaruSSM2DoublePID("SSM2_FinalMainInjectionPeriod", "7E0", "Final main injection period", "Final main injection period", UnitsHelper.Units.ms, Roles.None, "A800000257", "A800000258", (double _A, double _B) => (_A * 256.0 + _B) / 1000.0)
			{
				Id = 803
			},
			new PID_SubaruSSM2DoublePID("SSM2_FuelTankAirPresserPressure", "7E0", "Fuel tank air presser pressure", "Fuel tank air presser pressure", UnitsHelper.Units.MPa, Roles.None, "A800000172", "A800000173", (double _A, double _B) => (_A * 256.0 + _B) * 0.01)
			{
				Id = 803
			},
			new PID_SubaruSSM2DoublePID("SSM2_SteeringRotation", "7E1", "Steering rotation angle", "Steering rotation angle", UnitsHelper.Units.grads, Roles.None, "A80000008D", "A80000015A", (double _A, double _B) => (short)(int)(_A * 256.0 + _B))
			{
				Id = 804
			},
			new PID_SubaruSSM2DoublePID("SSM2_Odometer", "7E0", "Odometer", "Odometer", UnitsHelper.Units.km, Roles.None, "A80000010E", "A80000010F", (double _A, double _B) => (_A * 256.0 + _B) * 2.0)
			{
				Id = 805
			},
			new PID_SubaruSSM2DoublePID("SSM2_PumpDifference", "7E0", "Individual pump difference learning value", "Individual pump difference learning value", UnitsHelper.Units.mA, Roles.None, "A800000238", "A800000239", (double _A, double _B) => _A * 256.0 + _B - 1000.0)
			{
				Id = 806
			},
			new PID_SubaruSSM2DoublePID("SSM2_MileageAfterLearning", "7E0", "Mileage after injector learning", "Mileage after injector learning", UnitsHelper.Units.km, Roles.None, "A8000001FA", "A8000001FB", (double _A, double _B) => (_A * 256.0 + _B) * 5.0)
			{
				Id = 807
			},
			new PID_SubaruSSM2DoublePID("SSM2_MileageAfterReplacement", "7E0", "Mileage after injector replacement", "Mileage after injector replacement", UnitsHelper.Units.km, Roles.None, "A800000204", "A800000205", (double _A, double _B) => (_A * 256.0 + _B) * 5.0)
			{
				Id = 808
			},
			new PID_SubaruSSM2DoublePID("SSM2_DistanceSinceDPFRegen", "7E0", "Distance since last DPF regeneration", "Distance since last DPF regeneration", UnitsHelper.Units.km, Roles.None, "A80000029B", "A80000029C", (double _A, double _B) => _A * 256.0 + _B)
			{
				Id = 809
			},
			new PID_SubaruSSM2DoublePID("SSM2_SecondaryAirFlow", "7E0", "Secondary air flow", "Secondary air flow", UnitsHelper.Units.grams_sec, Roles.None, "A800000182", "A800000183", (double _A, double _B) => (_A * 256.0 + _B) * 0.01)
			{
				Id = 810
			},
			new PID_SubaruSSM2DoublePID("SSM2_TargetRPM", "7E0", "Target engine speed", "Target engine speed", UnitsHelper.Units.rpm, Roles.None, "A8000001EE", "A8000001EF", (double _A, double _B) => (_A * 256.0 + _B) * 0.25)
			{
				Id = 811
			},
			new PID_SubaruSSM2DoublePID("SSM2_TargetFuelPumpCurrent", "7E0", "Target fuel pump current", "Target fuel pump current", UnitsHelper.Units.rpm, Roles.None, "A8000001F6", "A8000001F7", (double _A, double _B) => _A * 256.0 + _B)
			{
				Id = 812
			}
		};
	}
}
