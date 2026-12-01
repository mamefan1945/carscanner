using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ViewModels;

internal class PIDEditorListModel : SmartCollection<IPID>, INotifyPropertyChanged
{
	public enum ViewByType
	{
		All,
		OBDII,
		ProfilePids,
		ActiveProfilePids,
		DisabledProfilePids,
		UserPids,
		LastCarSupported,
		WithRoles
	}

	private List<IPID> BaseList = new List<IPID>();

	private ViewByType _View;

	private string _Filter = "";

	private bool _IsSelectProfileButtonVisible;

	public ViewByType View
	{
		get
		{
			return _View;
		}
		set
		{
			if (_View != value)
			{
				_View = value;
				OnPropertyChanged(new PropertyChangedEventArgs("View"));
				SharedSettings.Current.PidListLastViewByType = value;
				UpdateBaseList(withDelay: true);
			}
		}
	}

	public string Filter
	{
		get
		{
			return _Filter;
		}
		set
		{
			if (value != _Filter)
			{
				_Filter = value;
				OnPropertyChanged(new PropertyChangedEventArgs("Filter"));
				UpdateFilter(updateWithDelay: true);
			}
		}
	}

	public bool IsSelectProfileButtonVisible
	{
		get
		{
			return _IsSelectProfileButtonVisible;
		}
		set
		{
			_IsSelectProfileButtonVisible = value;
			OnPropertyChanged(new PropertyChangedEventArgs("IsSelectProfileButtonVisible"));
		}
	}

	public PIDEditorListModel()
	{
		_View = SharedSettings.Current.PidListLastViewByType;
	}

	private async Task UpdateFilter(bool updateWithDelay)
	{
		string remember = _Filter;
		if (updateWithDelay)
		{
			await Task.Delay(500);
		}
		if (!(_Filter == remember))
		{
			return;
		}
		if (string.IsNullOrEmpty(_Filter))
		{
			Reset(BaseList);
			return;
		}
		List<IPID> list = new List<IPID>(BaseList);
		string[] array = _Filter.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string word in array)
		{
			list = list.Where((IPID iPID) => (iPID.OriginalName != null && iPID.OriginalName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (iPID.OriginalShortName != null && iPID.OriginalShortName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (iPID.CustomName != null && iPID.CustomName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (iPID.CustomShortName != null && iPID.CustomShortName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
		}
		Reset(list);
	}

	public async Task UpdateBaseList(bool withDelay)
	{
		ViewByType selectedView = View;
		if (OperatingSystem.IsIOS() && withDelay)
		{
			await Task.Delay(500);
		}
		if (View != selectedView)
		{
			return;
		}
		IsSelectProfileButtonVisible = false;
		switch (View)
		{
		case ViewByType.All:
			BaseList.Clear();
			BaseList.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => (pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status) && !pID.Command.StartsWith("09") && !pID.Command.StartsWith("1A")));
			BaseList.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection);
			BaseList.AddRange(CustomPIDViewModel.DisabledProfile.PidCollection);
			BaseList.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection);
			break;
		case ViewByType.OBDII:
			BaseList.Clear();
			BaseList.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => (pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status) && !pID.Command.StartsWith("09") && !pID.Command.StartsWith("1A")));
			break;
		case ViewByType.ProfilePids:
			BaseList.Clear();
			BaseList.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection);
			BaseList.AddRange(CustomPIDViewModel.DisabledProfile.PidCollection);
			if (BaseList.Count == 0)
			{
				IsSelectProfileButtonVisible = true;
			}
			break;
		case ViewByType.ActiveProfilePids:
			BaseList.Clear();
			BaseList.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection);
			if (BaseList.Count == 0)
			{
				IsSelectProfileButtonVisible = true;
			}
			break;
		case ViewByType.DisabledProfilePids:
			BaseList.Clear();
			BaseList.AddRange(CustomPIDViewModel.DisabledProfile.PidCollection);
			if (BaseList.Count == 0)
			{
				IsSelectProfileButtonVisible = true;
			}
			break;
		case ViewByType.UserPids:
			BaseList.Clear();
			BaseList.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection);
			if (BaseList.Count != 0)
			{
			}
			break;
		case ViewByType.LastCarSupported:
			BaseList.Clear();
			if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
			{
				List<PID> collection = LiveDataPIDModel.PIDCollection.Where((PID pID) => pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status).ToList();
				BaseList.AddRange(collection);
			}
			else
			{
				if (string.IsNullOrEmpty(SharedSettings.Current.LastCarAvailableSensors))
				{
					break;
				}
				IEnumerable<int> enumerable = from text in SharedSettings.Current.LastCarAvailableSensors.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
					select int.Parse(text);
				List<IPID> list = new List<IPID>();
				list.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status));
				list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection);
				list.AddRange(CustomPIDViewModel.DisabledProfile.PidCollection);
				list.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection);
				foreach (int id in enumerable)
				{
					IPID iPID = list.FirstOrDefault((IPID iPID2) => iPID2.Id == id);
					if (iPID != null)
					{
						BaseList.Add(iPID);
					}
				}
			}
			break;
		case ViewByType.WithRoles:
			BaseList.Clear();
			BaseList.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => (pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status) && !pID.Command.StartsWith("09") && !pID.Command.StartsWith("1A") && pID.Role != Roles.None));
			BaseList.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
			BaseList.AddRange(CustomPIDViewModel.DisabledProfile.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
			BaseList.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
			break;
		}
		await UpdateFilter(updateWithDelay: false);
	}
}
