using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.OBD2.PIDS;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.ViewModels;

public class PidListModel : SmartCollection<PID>, INotifyPropertyChanged
{
	public enum PidListModelTypes
	{
		Custom,
		OBDII,
		ProfileActive,
		ProfileDisabled,
		ProfileAll,
		Supported,
		WithPriority,
		WithRole,
		Abrp
	}

	private List<PID> allPids;

	private string _Filter = "";

	private object lock_obj = new object();

	public PidListModelTypes ModelType { get; private set; }

	public bool DisplayExportImport { get; private set; }

	public bool IsEnableButtonVisible { get; private set; }

	public bool IsDisableButtonVisible { get; private set; }

	public bool IsTestSupportedButtonVisible { get; private set; }

	public bool IsResetRolesButtonVisible { get; private set; }

	public bool IsDeleteAllButtonVisible { get; private set; }

	public string Title { get; private set; }

	public string Filter
	{
		get
		{
			return _Filter;
		}
		set
		{
			if (_Filter != value)
			{
				_Filter = value;
				WaitForFilterChanged();
			}
		}
	}

	public PidListModel(string title, List<PID> pids, PidListModelTypes modelType, bool displayExportImport = false, bool isEnableButtonVisible = false, bool isDisableButtonVisible = false, bool isTestSupportedButtonVisible = false, bool isResetRolesButtonVisible = false, bool isDeleteAllButtonVisible = false)
	{
		ModelType = modelType;
		DisplayExportImport = displayExportImport;
		IsEnableButtonVisible = isEnableButtonVisible;
		IsDisableButtonVisible = isDisableButtonVisible;
		IsTestSupportedButtonVisible = isTestSupportedButtonVisible;
		IsResetRolesButtonVisible = isResetRolesButtonVisible;
		IsDeleteAllButtonVisible = isDeleteAllButtonVisible;
		allPids = pids;
		Title = title;
		Reset(pids);
	}

	public void UpdatePidsList(IEnumerable<PID> pids)
	{
		allPids.Clear();
		allPids.AddRange(pids);
		UpdateFilter();
	}

	private async void WaitForFilterChanged()
	{
		string old_filter = Filter;
		await Task.Delay(500);
		if (old_filter == Filter)
		{
			UpdateFilter();
		}
	}

	private List<PID> GetPidsWithFilter()
	{
		if (string.IsNullOrEmpty(_Filter))
		{
			return allPids;
		}
		List<PID> list = new List<PID>(allPids);
		string[] array = _Filter.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string word in array)
		{
			list = list.Where((PID pID) => (pID.OriginalName != null && pID.OriginalName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (pID.OriginalShortName != null && pID.OriginalShortName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (pID.CustomName != null && pID.CustomName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (pID.CustomShortName != null && pID.CustomShortName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
		}
		return list;
	}

	private async void UpdateFilter()
	{
		List<PID> filtered = GetPidsWithFilter();
		MainThread.BeginInvokeOnMainThread(() =>
		{
			lock (lock_obj)
			{
				if (!this.SequenceEqual(filtered))
				{
					Clear();
					Reset(filtered);
				}
			}
		});
	}
}
