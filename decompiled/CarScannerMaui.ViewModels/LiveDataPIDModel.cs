using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;
using CarScannerMaui.OBD2.PIDS.InternalActions;
using CarScannerMaui.Settings;
using ZLinq;
using ZLinq.Linq;

namespace CarScannerMaui.ViewModels;

public static class LiveDataPIDModel
{
	private static List<PID> _PIDCollectionList = new List<PID>(256);

	private static object _pidCollectionLock = new object();

	public static IReadOnlyList<PID> PIDCollection
	{
		get
		{
			lock (_pidCollectionLock)
			{
				return _PIDCollectionList;
			}
		}
	}

	public static void AddPid(PID pid, bool checkIfAlreadyContains)
	{
		lock (_pidCollectionLock)
		{
			if (!checkIfAlreadyContains || !_PIDCollectionList.Contains(pid))
			{
				_PIDCollectionList.Add(pid);
			}
		}
	}

	public static void RemovePid(PID pid)
	{
		lock (_pidCollectionLock)
		{
			_PIDCollectionList.Remove(pid);
		}
	}

	public static void ClearPIDs()
	{
		lock (_pidCollectionLock)
		{
			_PIDCollectionList.Clear();
		}
	}

	public static void UpdatePIDCollection(OBDDataReader OBDDataReader)
	{
		lock (_pidCollectionLock)
		{
			ValueEnumerator<ListWhereSelect<PID, SensorPID>, SensorPID> enumerator = ValueEnumerableExtensions.GetEnumerator<ListWhereSelect<PID, SensorPID>, SensorPID>(in ILSpyHelper_AsRefReadOnly(from pID in App.OBDReader.CurrentCarData.LiveDataPIDs.AsValueEnumerable()
				where pID is SensorPID
				select (SensorPID)pID));
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Initialize();
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			IOrderedEnumerable<PID> orderedEnumerable = from pID in OBDDataReader.CurrentCarData.LiveDataPIDs
				where pID.IsAvailable && !(pID is CalculatedPIDV2) && (pID is IPIDFloatValue || pID is PIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status)
				orderby pID is PID_ATRV descending, !(pID is InternalActionPID), pID.Command
				select pID;
			IOrderedEnumerable<PID> orderedEnumerable2 = from pID in App.OBDReader.CurrentCarData.LiveDataPIDs
				where pID.IsAvailable && pID is CalculatedPIDV2
				orderby pID.Name
				select pID;
			_PIDCollectionList.Clear();
			_PIDCollectionList.Add(PID.Empty);
			foreach (PID item in orderedEnumerable)
			{
				_PIDCollectionList.Add(item);
			}
			foreach (PID item2 in orderedEnumerable2)
			{
				_PIDCollectionList.Add(item2);
			}
			foreach (CustomPID item3 in CustomPIDViewModel.CurrentProfile.PidCollection)
			{
				if (App.OBDReader.STCommandsStupported || !item3.RequiresSTCommands)
				{
					_PIDCollectionList.Add(item3);
					item3.IsAvailable = true;
				}
			}
			foreach (CustomPID item4 in CustomPIDViewModel.CurrentCustom.PidCollection)
			{
				if (App.OBDReader.STCommandsStupported || !item4.RequiresSTCommands)
				{
					_PIDCollectionList.Add(item4);
					item4.IsAvailable = true;
				}
			}
			SetShouldHideForSelectedPids();
			foreach (PID item5 in PIDCollection.Where((PID pID) => pID is IPIDFloatValue))
			{
				item5.ValueChanged -= PIDValueChangedFireRecordData;
				item5.ValueChanged += PIDValueChangedFireRecordData;
			}
			if (!App.OBDSimulator.IsActive)
			{
				SharedSettings.Current.LastCarAvailableSensors = GetAvailableSensorsString();
			}
			if (App.OBDReader != null && App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU && !OBDReaderSimulator.Current.IsActive)
			{
				App.OBDReader.DebugWrite("\r\n[AvailableSensors: " + SharedSettings.Current.LastCarAvailableSensors + "]\r\n");
			}
		}
		static ref readonly T ILSpyHelper_AsRefReadOnly<T>(in T temp)
		{
			//ILSpy generated this function to help ensure overload resolution can pick the overload using 'in'
			return ref temp;
		}
	}

	private static string GetAvailableSensorsString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int num = 0; num < PIDCollection.Count; num++)
		{
			if (PIDCollection[num] != null && PIDCollection[num].IsAvailable)
			{
				stringBuilder.Append(PIDCollection[num].Id.ToString());
				stringBuilder.Append(";");
			}
		}
		return stringBuilder.ToString();
	}

	private static void PIDValueChangedFireRecordData(object sender, IPID e)
	{
		if (e is IPIDFloatValue pid)
		{
			App.OBDReader.CurrentCarData.Recorder?.Record(pid, e.TimeStamp.TotalSeconds);
		}
	}

	public static void SetShouldHideForSelectedPids()
	{
		try
		{
			List<PID> list = new List<PID>(PIDCollection);
			if (SharedSettings.Current.AdsProductPurchased)
			{
				foreach (PID item in list)
				{
					item.ShouldHideValue = false;
				}
				return;
			}
			if (SharedSettings.Current.FreePeriodGoodConnections >= 15)
			{
				foreach (PID item2 in list)
				{
					item2.ShouldHideValue = false;
				}
				List<PID> list2 = list.Where((PID pID) => pID is CustomPID || pID is CalculatedPIDV2).ToList();
				if (list.Count - list2.Count > 2)
				{
					for (int num = 0; num < list2.Count; num++)
					{
						list2[num].ShouldHideValue = true;
					}
				}
				else
				{
					for (int num2 = list2.Count / 2; num2 < list2.Count; num2++)
					{
						list2[num2].ShouldHideValue = true;
					}
				}
				return;
			}
			foreach (PID item3 in list.Where((PID pID) => pID is CustomPID || pID is CalculatedPIDV2))
			{
				item3.ShouldHideValue = false;
			}
		}
		catch (Exception)
		{
		}
	}

	public static void UpdatePIDCollectionDemo(OBDDataReader OBDDataReader)
	{
		lock (_pidCollectionLock)
		{
			IOrderedEnumerable<PID> orderedEnumerable = from pID2 in App.OBDReader.CurrentCarData.LiveDataPIDs
				where pID2.IsAvailable && !(pID2 is CalculatedPIDV2) && (pID2 is IPIDFloatValue || pID2 is PIDWithStringValue || pID2 is PID0103_FuelSystemStatus || pID2 is PID_Status)
				orderby pID2.Id
				select pID2;
			IOrderedEnumerable<PID> orderedEnumerable2 = from pID2 in App.OBDReader.CurrentCarData.LiveDataPIDs
				where pID2.IsAvailable && pID2 is CalculatedPIDV2
				orderby pID2.Name
				select pID2;
			_PIDCollectionList.Clear();
			_PIDCollectionList.Add(PID.Empty);
			foreach (PID item in orderedEnumerable2)
			{
				_PIDCollectionList.Add(item);
			}
			if (SharedSettings.Current.UseOBD2)
			{
				foreach (PID item2 in orderedEnumerable)
				{
					_PIDCollectionList.Add(item2);
				}
			}
			else
			{
				PID pID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID2) => pID2 is PID_ATRV);
				if (pID != null)
				{
					_PIDCollectionList.Add(pID);
				}
			}
			foreach (CustomPID item3 in CustomPIDViewModel.CurrentProfile.PidCollection)
			{
				if (item3.IsAvailable)
				{
					_PIDCollectionList.Add(item3);
				}
			}
			foreach (CustomPID item4 in CustomPIDViewModel.CurrentCustom.PidCollection)
			{
				if (item4.IsAvailable)
				{
					_PIDCollectionList.Add(item4);
				}
			}
			SetShouldHideForSelectedPids();
			foreach (PID item5 in PIDCollection.Where((PID pID2) => pID2 is IPIDFloatValue))
			{
				item5.ValueChanged -= PIDValueChangedFireRecordData;
				item5.ValueChanged += PIDValueChangedFireRecordData;
			}
		}
	}

	public static void AddFuelConsumptionRequests(List<OBDRequest> requests)
	{
		try
		{
			PID pID = PIDCollection.FirstOrDefault((PID pID2) => pID2 is PID_AVGFuelConsumption);
			if (pID != null)
			{
				GetRequests(pID, requests);
			}
		}
		catch
		{
		}
	}

	public static void GetRequests(IPID pid, List<OBDRequest> requestsQueue, string addKey = null, string addValue = "")
	{
		if (pid == null || requestsQueue == null)
		{
			return;
		}
		if (pid is SensorPID)
		{
			(pid as SensorPID).Start();
			return;
		}
		if (pid is CalculatedPIDV2)
		{
			foreach (IPID requiredPID in (pid as CalculatedPIDV2).RequiredPIDs)
			{
				GetRequests(requiredPID, requestsQueue);
			}
			return;
		}
		if (pid is CustomPID customPID)
		{
			if (customPID.IsAction)
			{
				return;
			}
			OBDRequest req = null;
			if (pid.Name == "CARSCANNERGENERATEDPID")
			{
				req = new OBDRequest(customPID.Command, customPID.Header, customPID.BeforeCommand, customPID.AfterCommand, Repeat: true, pid);
				req.SkipCyclesTarget = pid.SkipCycles;
				OBDRequest oBDRequest = requestsQueue.FirstOrDefault((OBDRequest oBDRequest4) => oBDRequest4.Equals(req));
				if (oBDRequest == null)
				{
					if (addKey != null)
					{
						req.Keys[addKey] = addValue;
					}
					requestsQueue.Add(req);
				}
				else if (oBDRequest.SkipCyclesTarget > req.SkipCyclesTarget)
				{
					oBDRequest.SkipCyclesTarget = req.SkipCyclesTarget;
				}
			}
			else if (!string.IsNullOrEmpty(customPID.Command))
			{
				req = new OBDRequest(customPID.Command, customPID.Header, customPID.BeforeCommand, customPID.AfterCommand, Repeat: true);
				req.SkipCyclesTarget = pid.SkipCycles;
				req.CheckLength = SharedSettings.Current.ForceUseManualFlowControlWhileReadingData;
				OBDRequest oBDRequest2 = requestsQueue.FirstOrDefault((OBDRequest oBDRequest4) => oBDRequest4.Equals(req));
				if (oBDRequest2 == null)
				{
					if (addKey != null)
					{
						req.Keys[addKey] = addValue;
					}
					requestsQueue.Add(req);
				}
				else if (oBDRequest2.SkipCyclesTarget > req.SkipCyclesTarget)
				{
					oBDRequest2.SkipCyclesTarget = req.SkipCyclesTarget;
				}
			}
			{
				foreach (IPID requiredPID2 in customPID.RequiredPIDs)
				{
					GetRequests(requiredPID2, requestsQueue);
				}
				return;
			}
		}
		if (string.IsNullOrEmpty(pid.Command))
		{
			return;
		}
		OBDRequest req2 = new OBDRequest(pid.Command, pid.Header, Repeat: true);
		req2.SkipCyclesTarget = pid.SkipCycles;
		req2.CheckLength = SharedSettings.Current.ForceUseManualFlowControlWhileReadingData;
		OBDRequest oBDRequest3 = requestsQueue.FirstOrDefault((OBDRequest oBDRequest4) => oBDRequest4.Equals(req2));
		if (oBDRequest3 == null)
		{
			if (addKey != null)
			{
				req2.Keys[addKey] = addValue;
			}
			requestsQueue.Add(req2);
		}
		else if (oBDRequest3.SkipCyclesTarget > req2.SkipCyclesTarget)
		{
			oBDRequest3.SkipCyclesTarget = req2.SkipCyclesTarget;
		}
	}

	public static bool CheckIfRequestInQueue(OBDRequest request, IEnumerable<OBDRequest> queue)
	{
		return queue.Any((OBDRequest oBDRequest) => oBDRequest.Equals(request));
	}
}
