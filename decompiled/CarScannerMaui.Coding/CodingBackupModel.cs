using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

public class CodingBackupModel : INotifyPropertyChanged
{
	private List<CodingLogItem> AllItems;

	private bool _ShowHidden;

	private string _Filter = "";

	public IReadOnlyList<CodingLogItem> RawItems => AllItems;

	public bool ShowHidden
	{
		get
		{
			return _ShowHidden;
		}
		set
		{
			if (_ShowHidden != value)
			{
				_ShowHidden = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ShowHidden"));
				UpdateFilter();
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
			if (_Filter != value)
			{
				_Filter = value;
				UpdateFilter();
			}
		}
	}

	public SmartCollection<CodingLogItem> VisibleItems { get; private set; } = new SmartCollection<CodingLogItem>();

	public event PropertyChangedEventHandler? PropertyChanged;

	public async Task Load()
	{
		await Task.Run(() => AllItems = CodingLogItem.LoadLogItems());
		await UpdateFilter();
	}

	private async Task UpdateFilter()
	{
		string cachedFilter = Filter;
		await Task.Delay(1000);
		if (cachedFilter != Filter)
		{
			return;
		}
		List<CodingLogItem> tempList;
		if (ShowHidden)
		{
			tempList = AllItems.ToList();
		}
		else
		{
			tempList = AllItems.Where((CodingLogItem codingLogItem) => codingLogItem.IsVisible).ToList();
		}
		await Task.Run(() =>
		{
			try
			{
				if (!string.IsNullOrEmpty(cachedFilter))
				{
					string[] array = cachedFilter.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string word in array)
					{
						tempList = tempList.Where((CodingLogItem codingLogItem) => (!string.IsNullOrEmpty(codingLogItem.Title) && codingLogItem.Title.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(codingLogItem.VIN) && codingLogItem.VIN.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(codingLogItem.Date) && codingLogItem.Date.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
					}
				}
			}
			catch (Exception)
			{
			}
		});
		VisibleItems.Reset(tempList);
	}

	public List<string> GetVINCodes()
	{
		List<string> list = AllItems.Select((CodingLogItem codingLogItem) => codingLogItem.VIN).Distinct().ToList();
		for (int num = 0; num < list.Count; num++)
		{
			if (string.IsNullOrEmpty(list[num]))
			{
				list[num] = "NO VIN";
			}
		}
		return list;
	}

	public async Task CreateRestoreToStockItemsForVinCode(string vin)
	{
		List<CodingLogItemGroup> list = new List<CodingLogItemGroup>();
		foreach (CodingLogItem item in AllItems)
		{
			CodingLogItemGroup codingLogItemGroup = list.FirstOrDefault((CodingLogItemGroup codingLogItemGroup2) => codingLogItemGroup2.CanAdd(item));
			if (codingLogItemGroup == null)
			{
				codingLogItemGroup = new CodingLogItemGroup(item);
				list.Add(codingLogItemGroup);
			}
			else
			{
				codingLogItemGroup.Add(item);
			}
		}
		List<CodingLogItemGroup> list2 = list.Where((CodingLogItemGroup codingLogItemGroup2) => codingLogItemGroup2.VIN == vin).ToList();
		List<CodingLogItem> list3 = new List<CodingLogItem>();
		for (int num = 0; num < list2.Count; num++)
		{
			CodingLogItem itemForRestore = list2[num].GetItemForRestore();
			if (itemForRestore != null)
			{
				CodingLogItem codingLogItem = JsonConvert.DeserializeObject<CodingLogItem>(JsonConvert.SerializeObject(itemForRestore));
				codingLogItem.NewData = "";
				codingLogItem.Timestamp = DateTimeNowHelper.NowSafe.Ticks;
				list3.Add(codingLogItem);
			}
		}
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			list3[num2].Title = $"{vin}: {Translate.GetString("coding_RestoreToInitialBtn")}, ID={list3[num2].Address}, {num2 + 1}/{list3.Count}";
			list3[num2].UserFriendlyValue = "";
		}
		AllItems = list3.Concat(AllItems).ToList();
		CodingLogItem.SaveLogItems(AllItems);
		foreach (CodingLogItem allItem in AllItems)
		{
			allItem.Selected = false;
		}
		foreach (CodingLogItem item2 in list3)
		{
			item2.Selected = true;
		}
		await UpdateFilter();
	}
}
