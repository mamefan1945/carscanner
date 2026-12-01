using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CarScannerMaui.DTC;
using CarScannerMaui.Settings;

namespace CarScannerMaui.DataRecorder;

internal class DTCListModel : ObservableCollection<DTCItemV2>
{
	private List<DTCItemV2> fullList;

	public DTCListModel(List<DTCItemV2> fullList)
	{
		this.fullList = fullList;
		SharedSettings.Current.PropertyChanged += SharedSettings_PropertyChanged;
		UpdateCollection();
	}

	private void UpdateCollection()
	{
		List<DTCItemV2> list = fullList.ToList();
		if (SharedSettings.Current.HideArchiveDTC)
		{
			list = list.Where((DTCItemV2 dTCItemV) => !dTCItemV.IsArchive).ToList();
		}
		if (SharedSettings.Current.HideDTCWithUncomplitedTests)
		{
			list = list.Where((DTCItemV2 dTCItemV) => !dTCItemV.OnlyTestNotComplitedDTC).ToList();
		}
		Clear();
		DTCItemV2[] array = list.ToArray();
		foreach (DTCItemV2 item in array)
		{
			Add(item);
		}
	}

	private void SharedSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "HideArchiveDTC" || e.PropertyName == "HideDTCWithUncomplitedTests")
		{
			UpdateCollection();
		}
	}
}
