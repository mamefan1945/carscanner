using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

public class PID_EconomizerFSSandThrottlePosition : CalculatedPIDV2
{
	private int ECU_ID;

	private IPIDFloatValue PercentIndicatorPID;

	private IPIDFloatValue customZeroPid;

	private PID0103_FuelSystemStatus FSSPid;

	public PID_EconomizerFSSandThrottlePosition(int ECU_ID)
		: base(PID.GetResourceString("PID_EconmizerFSSandThrottlePosition"), "ECONOMIZER")
	{
		this.ECU_ID = 0;
		Minimum = 0.0;
		Maximum = 2.0;
		Command = "ECONOMIZER";
		Id = 229;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pid == PercentIndicatorPID)
		{
			if (FSSPid.Value[ECU_ID] == PID0103_FuelSystemStatus.FuelSystemStatuses.OpenLoopDueToInsufficientEngineTemperature || FSSPid.Value[ECU_ID] == PID0103_FuelSystemStatus.FuelSystemStatuses.OpenLoopDueToSystemFailure)
			{
				result = -1.0;
				return true;
			}
			if (FSSPid.Value[ECU_ID] == PID0103_FuelSystemStatus.FuelSystemStatuses.ClosedLoopOK || FSSPid.Value[ECU_ID] == PID0103_FuelSystemStatus.FuelSystemStatuses.ClosedLoopButFail)
			{
				result = 1.0;
				return true;
			}
			if (FSSPid.Value[0] != PID0103_FuelSystemStatus.FuelSystemStatuses.OpenLoopDueToEngineLoadOrFuelCut || FSSPid.Value[1] == PID0103_FuelSystemStatus.FuelSystemStatuses.ClosedLoopOK)
			{
				result = 1.0;
				return true;
			}
			if (FSSPid.Value[1] == PID0103_FuelSystemStatus.FuelSystemStatuses.OpenLoopDueToEngineLoadOrFuelCut || FSSPid.Value[1] == PID0103_FuelSystemStatus.FuelSystemStatuses.None)
			{
				if (PercentIndicatorPID.Value >= 20.0)
				{
					result = 2.0;
					return true;
				}
				result = 0.0;
				return true;
			}
		}
		if (pid == customZeroPid)
		{
			if (SharedSettings.Current.ZeroConsumptionWhenZero)
			{
				if (Math.Abs(customZeroPid.Value) < double.Epsilon)
				{
					result = 0.0;
					return true;
				}
				result = 1.0;
				return true;
			}
			if (customZeroPid.Value > 0.0)
			{
				result = 0.0;
				return true;
			}
			result = 1.0;
			return true;
		}
		result = 1.0;
		return false;
	}

	public override void Initialize()
	{
		List<PID> liveDataPIDs = App.OBDReader.CurrentCarData.LiveDataPIDs;
		FSSPid = null;
		PercentIndicatorPID = null;
		IsAvailable = false;
		SetValue(1.0);
		requiredPIDs.Clear();
		if (SharedSettings.Current.ZeroConsumptionPIDId > 0)
		{
			customZeroPid = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID) => customPID.Id == SharedSettings.Current.ZeroConsumptionPIDId);
			if (customZeroPid == null)
			{
				customZeroPid = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault((CustomPID customPID) => customPID.Id == SharedSettings.Current.ZeroConsumptionPIDId);
			}
			if (customZeroPid == null)
			{
				customZeroPid = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == SharedSettings.Current.ZeroConsumptionPIDId) as IPIDFloatValue;
			}
			if (customZeroPid is PID_EconomizerFSSandThrottlePosition)
			{
				customZeroPid = null;
			}
		}
		FSSPid = liveDataPIDs.FirstOrDefault((PID pID) => pID is PID0103_FuelSystemStatus) as PID0103_FuelSystemStatus;
		PercentIndicatorPID = null;
		if (SharedSettings.Current.FuelFlowCalculationScheme == FuelFlowCalculationSchemes.LOAD_ABS)
		{
			IPIDFloatValue iPIDFloatValue = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.LOAD_ABS);
			if (iPIDFloatValue != null && iPIDFloatValue.IsAvailable)
			{
				PercentIndicatorPID = iPIDFloatValue;
			}
		}
		if (PercentIndicatorPID == null)
		{
			IPIDFloatValue iPIDFloatValue2 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.LOAD_PCT);
			IPIDFloatValue iPIDFloatValue3 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.AcceleratorPedalPosition);
			IPIDFloatValue iPIDFloatValue4 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Throttle);
			IPIDFloatValue iPIDFloatValue5 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.LOAD_ABS);
			IPIDFloatValue[] source = new IPIDFloatValue[4] { iPIDFloatValue4, iPIDFloatValue2, iPIDFloatValue5, iPIDFloatValue3 };
			PercentIndicatorPID = source.FirstOrDefault((IPIDFloatValue iPIDFloatValue6) => iPIDFloatValue6?.IsAvailable ?? false);
		}
		if (SharedSettings.Current.UseCustomPIDForZeroConsumption && customZeroPid != null)
		{
			requiredPIDs.Add(customZeroPid);
			DependencyPID = customZeroPid;
			IsAvailable = true;
		}
		else if (FSSPid != null && PercentIndicatorPID != null && FSSPid.IsAvailable && PercentIndicatorPID.IsAvailable)
		{
			requiredPIDs.Add(FSSPid);
			requiredPIDs.Add(PercentIndicatorPID);
			DependencyPID = PercentIndicatorPID;
			IsAvailable = true;
		}
		else
		{
			IsAvailable = false;
		}
		base.Initialize();
	}
}
