using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.Dashboard;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.CarPlay;

public class CarPlayDashboardModel : List<CarPlayDashboardPage>
{
	public bool PreserveOriginalPages { get; }

	public int MaxItems { get; set; } = 10;

	public int MaxTextItems { get; set; } = 10;

	public int CurrentPageIndex
	{
		get
		{
			int carPlayDashboardSelectedIndex = SharedSettings.Current.CarPlayDashboardSelectedIndex;
			if (carPlayDashboardSelectedIndex >= Count)
			{
				SharedSettings.Current.CarPlayDashboardSelectedIndex = 0;
			}
			if (carPlayDashboardSelectedIndex < 0)
			{
				SharedSettings.Current.CarPlayDashboardSelectedIndex = Count - 1;
			}
			return SharedSettings.Current.CarPlayDashboardSelectedIndex;
		}
		set
		{
			if (value >= Count)
			{
				value = 0;
			}
			if (value < 0)
			{
				value = Count - 1;
			}
			SharedSettings.Current.CarPlayDashboardSelectedIndex = value;
		}
	}

	public bool IsLoaded { get; private set; }

	public PagingList ListOfPages { get; private set; }

	public bool IsEmpty
	{
		get
		{
			if (this.All((CarPlayDashboardPage carPlayDashboardPage) => carPlayDashboardPage.Count == 0))
			{
				return true;
			}
			return false;
		}
	}

	public CarPlayDashboardModel(int maxItems, int maxTextItems, bool preserveOriginalPages = false)
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayDashboardModel.cs", 31);
		MaxItems = maxItems;
		MaxTextItems = maxTextItems;
		PreserveOriginalPages = preserveOriginalPages;
		ListOfPages = new PagingList(new List<KeyValuePair<string, int>>(0), maxItems, "", "");
	}

	public CarPlayDashboardPage GetCurrentPage()
	{
		if (Count == 0)
		{
			return new CarPlayDashboardPage(0);
		}
		return base[CurrentPageIndex];
	}

	public void LoadFromSettings()
	{
		ClearAndUnsubscribe();
		int num = Math.Min(MaxTextItems, SharedSettings.Current.CarPlayDashboardMaxItemsOnPage);
		try
		{
			foreach (DashboardPageModel item in DashboardConfirurationHelper.Load())
			{
				CarPlayDashboardStyle carPlayDashboardStyle = ((!PreserveOriginalPages) ? CarPlayDashboardStyle.TextTable : ResolveCarPlayStyle(item));
				if (carPlayDashboardStyle != CarPlayDashboardStyle.TextTable)
				{
					List<DashboardItem> list = item.Items.Where((DashboardItem dashboardItem) => dashboardItem != null && dashboardItem.ItemType != DashboardItemTypes.EmptyPlace).ToList();
					CarPlayDashboardPage carPlayDashboardPage = new CarPlayDashboardPage(list.Count)
					{
						Title = item.Title,
						UpdateInBackground = item.UpdateInBackground,
						CarPlayStyle = carPlayDashboardStyle,
						EffectiveCarPlayStyle = carPlayDashboardStyle
					};
					foreach (DashboardItem item2 in list)
					{
						carPlayDashboardPage.Add(new CarPlayDashboardItem(item2));
					}
					Add(carPlayDashboardPage);
					continue;
				}
				DashboardPageModel dashboardPageModel = DashboardConfirurationHelper.FlattenPage(item);
				if (dashboardPageModel.Items.Count > num)
				{
					int num2 = 1;
					int value = (int)Math.Ceiling((double)dashboardPageModel.Items.Count / (double)num);
					for (int num3 = 0; num3 < dashboardPageModel.Items.Count; num3 += num)
					{
						IEnumerable<DashboardItem> enumerable = dashboardPageModel.Items.Skip(num3).Take(num);
						CarPlayDashboardPage carPlayDashboardPage2 = new CarPlayDashboardPage(num)
						{
							Title = $"{dashboardPageModel.Title} ({num2}/{value})",
							UpdateInBackground = dashboardPageModel.UpdateInBackground,
							CarPlayStyle = CarPlayDashboardStyle.TextTable,
							EffectiveCarPlayStyle = CarPlayDashboardStyle.TextTable
						};
						foreach (DashboardItem item3 in enumerable)
						{
							carPlayDashboardPage2.Add(new CarPlayDashboardItem(item3));
						}
						Add(carPlayDashboardPage2);
						num2++;
					}
					continue;
				}
				CarPlayDashboardPage carPlayDashboardPage3 = new CarPlayDashboardPage(dashboardPageModel.Items.Count)
				{
					Title = dashboardPageModel.Title,
					UpdateInBackground = dashboardPageModel.UpdateInBackground,
					CarPlayStyle = CarPlayDashboardStyle.TextTable,
					EffectiveCarPlayStyle = CarPlayDashboardStyle.TextTable
				};
				foreach (DashboardItem item4 in dashboardPageModel.Items)
				{
					carPlayDashboardPage3.Add(new CarPlayDashboardItem(item4));
				}
				Add(carPlayDashboardPage3);
			}
		}
		catch (Exception value2)
		{
			App.OBDReader?.DebugWrite($"\r\n[CPDashboard LoadFromSettings error: {value2}]\r\n");
			Clear();
			LoadDefaultDashboard();
		}
		CurrentPageIndex = SharedSettings.Current.CarPlayDashboardSelectedIndex;
		List<KeyValuePair<string, int>> list2 = new List<KeyValuePair<string, int>>();
		for (int num4 = 0; num4 < Count; num4++)
		{
			list2.Add(new KeyValuePair<string, int>($"{num4 + 1}) {base[num4].Title}", num4));
		}
		ListOfPages = new PagingList(list2, MaxItems, Translate.GetString("carPlay_PrevPages"), Translate.GetString("carPlay_NextPages"));
		if (App.OBDReader != null)
		{
			IsLoaded = true;
		}
	}

	public void ClearAndUnsubscribe()
	{
		using (List<CarPlayDashboardPage>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				foreach (CarPlayDashboardItem item in enumerator.Current)
				{
					item?.Model?.Unsubscribe();
					item?.Dispose();
				}
			}
		}
		Clear();
	}

	private static CarPlayDashboardStyle ResolveCarPlayStyle(DashboardPageModel page)
	{
		if (page.CarPlayStyle != CarPlayDashboardStyle.Automatic)
		{
			return page.CarPlayStyle;
		}
		return GetAutomaticCarPlayStyle(page);
	}

	private static CarPlayDashboardStyle GetAutomaticCarPlayStyle(DashboardPageModel page)
	{
		return CarPlayDashboardStyle.TextTable;
	}

	private void LoadDefaultDashboard()
	{
		App.OBDReader.DebugWriteSync($"\r\n{DateTime.Now}: [CPDashboard: LoadDefaultDashboard #199]\r\n");
		CarPlayDashboardPage carPlayDashboardPage = new CarPlayDashboardPage
		{
			Title = Translate.GetString("main_btnDashboard") + " 1"
		};
		App.OBDReader.DebugWriteSync($"\r\n{DateTime.Now}: [CPDashboard: LoadDefaultDashboard #201]\r\n");
		PID pID = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.RPM) as PID;
		App.OBDReader.DebugWriteSync($"\r\n{DateTime.Now}: [CPDashboard: LoadDefaultDashboard #203]\r\n");
		if (pID != null)
		{
			carPlayDashboardPage.Add(new CarPlayDashboardItem(pID));
			App.OBDReader.DebugWriteSync($"\r\n{DateTime.Now}: [CPDashboard: LoadDefaultDashboard #207]\r\n");
		}
		PID pID2 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed) as PID;
		if (pID2 == null)
		{
			pID2 = LiveDataPIDModel.PIDCollection.FirstOrDefault((PID pID9) => pID9 is IPIDFloatValue && (pID9 as IPIDFloatValue).Units == UnitsHelper.Units.kmh);
		}
		if (pID2 != null)
		{
			carPlayDashboardPage.Add(new CarPlayDashboardItem(pID2));
		}
		if (App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Coolant) is PID pid)
		{
			carPlayDashboardPage.Add(new CarPlayDashboardItem(pid));
		}
		CarPlayDashboardPage item = new CarPlayDashboardPage(0)
		{
			Title = Translate.GetString("Dashboard_CustomizablePage")
		};
		CarPlayDashboardPage carPlayDashboardPage2 = new CarPlayDashboardPage(3);
		CalculatedPIDV2[] source = new CalculatedPIDV2[0];
		try
		{
			source = (from pID9 in LiveDataPIDModel.PIDCollection
				where pID9 is CalculatedPIDV2
				select pID9 as CalculatedPIDV2).ToArray();
		}
		catch (Exception)
		{
		}
		PID pID3 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_InstantFuelRate);
		PID pID4 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_AVGFuelConsumption);
		PID pID5 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_InstantFuelConsumption);
		PID pID6 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_AvgSpeed);
		PID pID7 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_TotalDistance);
		PID pID8 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_TotalFuelUsed);
		PID[] source2 = new PID[8] { pID3, pID4, pID5, pID2, pID, pID6, pID7, pID8 };
		carPlayDashboardPage2.AddRange(from pid2 in source2
			where pid2 != null
			select new CarPlayDashboardItem(pid2));
		Add(carPlayDashboardPage);
		Add(item);
		Add(carPlayDashboardPage2);
		carPlayDashboardPage2.Title = Translate.GetString("settingsRoot_FuelConsumption");
	}
}
