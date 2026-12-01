using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.ABRP;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2.RequestProducers;

internal class AbrpRequestProducer : IRequestProducer
{
	private readonly HashSet<ABRPRoles> _missingRoles = new HashSet<ABRPRoles>();

	private readonly List<PID> _pidsList = new List<PID>(10);

	private static readonly ABRPRoles[] RequiredRoles = new ABRPRoles[23]
	{
		ABRPRoles.batteryCapacity,
		ABRPRoles.batteryTemperature,
		ABRPRoles.cabinSetPoint,
		ABRPRoles.cabinTemperature,
		ABRPRoles.chargingState,
		ABRPRoles.drivingState,
		ABRPRoles.elevation,
		ABRPRoles.estimatedBatteryRange,
		ABRPRoles.externalTemperature,
		ABRPRoles.hvacPower,
		ABRPRoles.chargingEnergyAdded,
		ABRPRoles.odometer,
		ABRPRoles.power,
		ABRPRoles.soc,
		ABRPRoles.soe,
		ABRPRoles.soh,
		ABRPRoles.speed,
		ABRPRoles.voltage,
		ABRPRoles.heading,
		ABRPRoles.current,
		ABRPRoles.chargingState_AC,
		ABRPRoles.chargingState_DC,
		ABRPRoles.chargingState_Plugged_IN
	};

	public void AddRequests(List<OBDRequest> requests)
	{
		try
		{
			if (!SharedSettings.Current.AbrpEnabled || string.IsNullOrEmpty(SharedSettings.Current.AbrpVehicleToken))
			{
				return;
			}
			if (SharedSettings.Current.AbrpSendLocation && SharedSettings.Current.UseGPS)
			{
				GPSDataCollector.Instance.StartUpdates();
			}
			try
			{
				_missingRoles.Clear();
				ABRPRoles[] requiredRoles = RequiredRoles;
				foreach (ABRPRoles item in requiredRoles)
				{
					_missingRoles.Add(item);
				}
				foreach (OBDRequest request in requests)
				{
					foreach (PID pID in request.PIDs)
					{
						_missingRoles.Remove(pID.ABRPRole);
					}
				}
				_pidsList.Clear();
				foreach (PID item2 in LiveDataPIDModel.PIDCollection)
				{
					if (item2 != null && item2.IsAvailable && _missingRoles.Contains(item2.ABRPRole) && item2 is IPIDFloatValue iPIDFloatValue && VerifyValidUnitsForRole(item2.ABRPRole, iPIDFloatValue.Units))
					{
						_pidsList.Add(item2);
						_missingRoles.Remove(item2.ABRPRole);
					}
				}
				foreach (PID pids in _pidsList)
				{
					LiveDataPIDModel.GetRequests(pids, requests);
				}
			}
			catch (Exception)
			{
			}
		}
		catch (Exception)
		{
		}
	}

	private bool VerifyValidUnitsForRole(ABRPRoles role, UnitsHelper.Units inputUnits)
	{
		UnitsHelper.Units targetUnitsForAbrpRole = AbrpTelemetryBuffer.GetTargetUnitsForAbrpRole(role);
		if (targetUnitsForAbrpRole == inputUnits)
		{
			return true;
		}
		return targetUnitsForAbrpRole switch
		{
			UnitsHelper.Units.percent => false, 
			UnitsHelper.Units.None => false, 
			_ => UnitsHelper.GetConverterForUnit(targetUnitsForAbrpRole)?.CanConvert(inputUnits) ?? false, 
		};
	}

	private void DebugPrintAbrpRequests(List<OBDRequest> requests)
	{
		foreach (PID item in (from pID in requests.SelectMany((OBDRequest oBDRequest) => oBDRequest.PIDs).Distinct()
			where pID.ABRPRole != ABRPRoles.None && pID.ABRPRole != ABRPRoles.UNDEFINED
			select pID).ToList())
		{
			_ = item;
		}
	}
}
