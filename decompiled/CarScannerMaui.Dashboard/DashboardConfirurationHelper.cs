using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CarScannerMaui.Common;
using CarScannerMaui.Dashboard.DashboardPageTemplates;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ProxySettings;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.Dashboard;

internal class DashboardConfirurationHelper
{
	public static void Save(IEnumerable<DashboardPageModel> pageModels)
	{
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
		jsonSerializerSettings.Converters.Add(new MauiColorJsonConverter());
		string dashboardV = JsonConvert.SerializeObject(pageModels, jsonSerializerSettings);
		SharedSettings.Current.DashboardV2 = dashboardV;
	}

	public static void Save(IEnumerable<BaseDashboardPage> basePages)
	{
		Save(basePages.Select((BaseDashboardPage basePage) => new DashboardPageModel
		{
			DashboardType = basePage.DashboardType,
			ItemsCount = basePage.ItemsCount,
			Items = basePage.ItemsModels.Select((DashboardItemViewModel itemModel) => itemModel.Item).ToList(),
			Title = basePage.Title,
			UpdateInBackground = basePage.UpdateInBackground,
			CarPlayStyle = basePage.CarPlayStyle
		}));
	}

	public static List<DashboardPageModel> Load()
	{
		ProxyDashboardItemConverter.Convert();
		List<DashboardPageModel> list = LoadFromSettings();
		if (list == null || list.Count == 0)
		{
			list = BuildDefaultDashboard();
		}
		FixErrors(list);
		return list;
	}

	private static void FixErrors(List<DashboardPageModel> pages)
	{
		foreach (DashboardPageModel page in pages)
		{
			foreach (DashboardItem item in page.Items)
			{
				if (item.DesiredHeight <= 0.0)
				{
					item.DesiredHeight = 50.0;
				}
				if (item.DesiredWidth <= 0.0)
				{
					item.DesiredWidth = 50.0;
				}
				if (item.PositionX < 0.0)
				{
					item.PositionX = 0.0;
				}
				if (item.PositionY < 0.0)
				{
					item.PositionY = 0.0;
				}
				item.AnimateNeedle = true;
				if (item.ValueFontName == FontNames.Default && item.ValueUseLCDFont)
				{
					item.ValueFontName = FontNames.LCD;
				}
			}
		}
	}

	private static List<DashboardPageModel> LoadFromSettings()
	{
		string dashboardV = SharedSettings.Current.DashboardV2;
		if (string.IsNullOrEmpty(dashboardV))
		{
			return new List<DashboardPageModel>();
		}
		try
		{
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			jsonSerializerSettings.Converters.Add(new MauiColorJsonConverter());
			return JsonConvert.DeserializeObject<List<DashboardPageModel>>(dashboardV, jsonSerializerSettings);
		}
		catch (Exception)
		{
			return new List<DashboardPageModel>();
		}
	}

	private static List<DashboardPageModel> BuildDefaultDashboard()
	{
		if (SharedSettings.Current.FuelType == FuelTypes.EvNoFuel)
		{
			return BuildEVDashboard();
		}
		return BuildICEDashboard();
	}

	private static List<DashboardPageModel> BuildEVDashboard()
	{
		List<DashboardPageModel> list = new List<DashboardPageModel>();
		IPIDFloatValue iPIDFloatValue = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
		IPIDFloatValue iPIDFloatValue2 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_BatterySoC);
		App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_BatteryCurrent);
		App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_BatteryVoltage);
		CalculatedPIDV2 calculatedPIDV = (from pID in LiveDataPIDModel.PIDCollection
			where pID is CalculatedPIDV2
			select pID as CalculatedPIDV2).ToArray().FirstOrDefault((CalculatedPIDV2 calculatedPIDV2) => calculatedPIDV2 is PID_EV_BatteryPower);
		Color itemColor = Colors.White;
		switch (SharedSettings.Current.DashboardTheme)
		{
		case DashboardThemes.Dark:
		case DashboardThemes.CarScanner:
			itemColor = Colors.White;
			break;
		case DashboardThemes.Light:
			itemColor = Colors.DarkGray;
			break;
		}
		List<DashboardItem> list2 = new List<DashboardItem>();
		if (calculatedPIDV != null)
		{
			DashboardItem dashboardItem = new DashboardItem();
			dashboardItem.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = calculatedPIDV.Id,
				ItemColor = itemColor
			});
			dashboardItem.ItemType = DashboardItemTypes.Gauge;
			dashboardItem.Minimum = -100.0;
			dashboardItem.Maximum = 100.0;
			dashboardItem.GaugeRedRangeVisible = false;
			dashboardItem.GaugeRedRangeColor = Colors.Red;
			dashboardItem.GaugeRedRangeStartValue = 80.0;
			dashboardItem.GaugeRedRangeEndValue = 100.0;
			dashboardItem.UseCustomInterval = true;
			dashboardItem.CustomInterval = 10.0;
			list2.Add(dashboardItem);
		}
		if (iPIDFloatValue != null)
		{
			DashboardItem dashboardItem2 = new DashboardItem();
			dashboardItem2.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue.Id,
				ItemColor = itemColor
			});
			dashboardItem2.ItemType = DashboardItemTypes.TextVertical;
			dashboardItem2.Minimum = 0.0;
			dashboardItem2.Maximum = 200.0;
			if (!SharedSettings.Current.Use_km)
			{
				dashboardItem2.Maximum = 150.0;
			}
			list2.Add(dashboardItem2);
		}
		if (iPIDFloatValue2 != null)
		{
			DashboardItem dashboardItem3 = new DashboardItem();
			dashboardItem3.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue2.Id,
				ItemColor = itemColor
			});
			dashboardItem3.ItemType = DashboardItemTypes.Gauge;
			dashboardItem3.Minimum = 0.0;
			dashboardItem3.Maximum = 100.0;
			dashboardItem3.GaugeRedRangeVisible = false;
			dashboardItem3.GaugeBlueRangeVisible = false;
			dashboardItem3.UseCustomInterval = true;
			dashboardItem3.CustomInterval = 20.0;
			list2.Add(dashboardItem3);
		}
		DashboardPageModel dashboardPageModel = new DashboardPageModel();
		dashboardPageModel.Items.AddRange(list2);
		dashboardPageModel.ItemsCount = list2.Count;
		switch (list2.Count)
		{
		case 1:
			dashboardPageModel.DashboardType = DashboardTypes.Just1;
			break;
		case 2:
			dashboardPageModel.DashboardType = DashboardTypes.Just2;
			break;
		case 3:
			dashboardPageModel.DashboardType = DashboardTypes.OneAndTwo;
			break;
		}
		if (dashboardPageModel.Items.Count > 0)
		{
			list.Add(dashboardPageModel);
		}
		DashboardPageModel item = new DashboardPageModel
		{
			DashboardType = DashboardTypes.Custom
		};
		list.Add(item);
		List<DashboardItem> list3 = new List<DashboardItem>();
		List<IPIDFloatValue> list4 = new List<IPIDFloatValue>(App.OBDReader.CurrentCarData.FindPIDsByRole(Roles.EV_BatteryTemperatures));
		if (list4.Count == 1)
		{
			DashboardItem dashboardItem4 = new DashboardItem();
			dashboardItem4.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = list4[0].Id,
				ItemColor = itemColor
			});
			dashboardItem4.ItemType = DashboardItemTypes.Gauge;
			if (SharedSettings.Current.Use_celcium)
			{
				dashboardItem4.Minimum = -20.0;
				dashboardItem4.Maximum = 60.0;
				dashboardItem4.GaugeRedRangeStartValue = 45.0;
				dashboardItem4.GaugeRedRangeEndValue = 60.0;
				dashboardItem4.GaugeBlueRangeStartValue = -20.0;
				dashboardItem4.GaugeBlueRangeEndValue = 10.0;
			}
			else
			{
				dashboardItem4.Minimum = 0.0;
				dashboardItem4.Maximum = 140.0;
				dashboardItem4.GaugeRedRangeStartValue = 110.0;
				dashboardItem4.GaugeRedRangeEndValue = 140.0;
				dashboardItem4.GaugeBlueRangeStartValue = 0.0;
				dashboardItem4.GaugeBlueRangeEndValue = 50.0;
			}
			dashboardItem4.GaugeRedRangeVisible = true;
			dashboardItem4.GaugeRedRangeColor = Colors.Red;
			dashboardItem4.GaugeBlueLineColor = Colors.Blue;
			dashboardItem4.GaugeBlueRangeVisible = true;
			dashboardItem4.UseCustomInterval = true;
			dashboardItem4.CustomInterval = 20.0;
			list3.Add(dashboardItem4);
		}
		else if (list4.Count > 1)
		{
			DashboardItem dashboardItem5 = new DashboardItem();
			foreach (IPIDFloatValue item2 in list4)
			{
				dashboardItem5.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = item2.Id
				});
			}
			dashboardItem5.ItemType = DashboardItemTypes.MultiPidBarChart;
			dashboardItem5.OverrideName = true;
			dashboardItem5.CustomName = "Battery Temperatures";
			if (SharedSettings.Current.Use_celcium)
			{
				dashboardItem5.Minimum = -20.0;
				dashboardItem5.Maximum = 60.0;
				dashboardItem5.GaugeRedRangeStartValue = 45.0;
				dashboardItem5.GaugeRedRangeEndValue = 60.0;
				dashboardItem5.GaugeBlueRangeStartValue = -20.0;
				dashboardItem5.GaugeBlueRangeEndValue = 10.0;
			}
			else
			{
				dashboardItem5.Minimum = 0.0;
				dashboardItem5.Maximum = 140.0;
				dashboardItem5.GaugeRedRangeStartValue = 110.0;
				dashboardItem5.GaugeRedRangeEndValue = 140.0;
				dashboardItem5.GaugeBlueRangeStartValue = 0.0;
				dashboardItem5.GaugeBlueRangeEndValue = 50.0;
			}
			list3.Add(dashboardItem5);
		}
		IPIDFloatValue iPIDFloatValue3 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_MinCellVoltage);
		IPIDFloatValue iPIDFloatValue4 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_MaxCellVoltage);
		List<IPIDFloatValue> list5 = new List<IPIDFloatValue>(App.OBDReader.CurrentCarData.FindPIDsByRole(Roles.EV_CellVoltage));
		if (iPIDFloatValue3 != null && iPIDFloatValue4 != null)
		{
			DashboardItem dashboardItem6 = new DashboardItem();
			dashboardItem6.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue3.Id,
				ItemColor = itemColor
			});
			dashboardItem6.ItemType = DashboardItemTypes.TextVertical;
			list3.Add(dashboardItem6);
			DashboardItem dashboardItem7 = new DashboardItem();
			dashboardItem7.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue4.Id,
				ItemColor = itemColor
			});
			dashboardItem7.ItemType = DashboardItemTypes.TextVertical;
			list3.Add(dashboardItem7);
		}
		else if (list5.Count > 0)
		{
			DashboardItem dashboardItem8 = new DashboardItem();
			foreach (IPIDFloatValue item3 in list5)
			{
				dashboardItem8.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = item3.Id
				});
			}
			dashboardItem8.ItemType = DashboardItemTypes.MultiPidBarChart;
			dashboardItem8.OverrideName = true;
			dashboardItem8.CustomName = "Battery Cells";
			if (list5[0].Units == UnitsHelper.Units.volts)
			{
				dashboardItem8.Minimum = 0.0;
				dashboardItem8.Maximum = 5.0;
			}
			else if (list5[0].Units == UnitsHelper.Units.mV)
			{
				dashboardItem8.Minimum = 0.0;
				dashboardItem8.Maximum = 5000.0;
			}
			list3.Add(dashboardItem8);
		}
		DashboardPageModel dashboardPageModel2 = new DashboardPageModel();
		dashboardPageModel2.Items.AddRange(list3);
		dashboardPageModel2.ItemsCount = list3.Count;
		switch (list3.Count)
		{
		case 1:
			dashboardPageModel.DashboardType = DashboardTypes.Just1;
			break;
		case 2:
			dashboardPageModel.DashboardType = DashboardTypes.Just2;
			break;
		case 3:
			dashboardPageModel.DashboardType = DashboardTypes.OneAndTwo;
			break;
		}
		if (dashboardPageModel2.Items.Count > 0)
		{
			list.Add(dashboardPageModel2);
		}
		else
		{
			list.Add(new DashboardPageModel
			{
				DashboardType = DashboardTypes.Custom
			});
		}
		string format = Translate.GetString("Dashboard_PageN");
		for (int num = 0; num < list.Count; num++)
		{
			list[num].Title = string.Format(format, num + 1);
		}
		foreach (DashboardPageModel item4 in list)
		{
			foreach (DashboardItem item5 in item4.Items)
			{
				switch (SharedSettings.Current.DashboardTheme)
				{
				case DashboardThemes.Dark:
					item5.ApplyDarkTheme();
					break;
				case DashboardThemes.Light:
					item5.ApplyLightTheme();
					break;
				case DashboardThemes.CarScanner:
					item5.ApplyCarScannerTheme();
					break;
				}
			}
		}
		return list;
	}

	private static List<DashboardPageModel> BuildICEDashboard()
	{
		List<DashboardPageModel> list = new List<DashboardPageModel>();
		IPIDFloatValue iPIDFloatValue = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.RPM);
		IPIDFloatValue iPIDFloatValue2 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
		IPIDFloatValue iPIDFloatValue3 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Coolant);
		IPIDFloatValue iPIDFloatValue4 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.ATF_Temperature);
		IPIDFloatValue iPIDFloatValue5 = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Oil_Temperature);
		Color itemColor = Colors.White;
		switch (SharedSettings.Current.DashboardTheme)
		{
		case DashboardThemes.Dark:
		case DashboardThemes.CarScanner:
			itemColor = Colors.Red;
			break;
		case DashboardThemes.Light:
			itemColor = Colors.Red;
			break;
		}
		List<DashboardItem> list2 = new List<DashboardItem>();
		if (iPIDFloatValue != null)
		{
			DashboardItem dashboardItem = new DashboardItem();
			dashboardItem.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue.Id,
				ItemColor = itemColor
			});
			dashboardItem.ItemType = DashboardItemTypes.Gauge;
			dashboardItem.Minimum = 0.0;
			dashboardItem.Maximum = 7000.0;
			dashboardItem.GaugeRedRangeVisible = true;
			dashboardItem.GaugeRedRangeColor = Colors.Red;
			dashboardItem.GaugeRedRangeStartValue = 6000.0;
			dashboardItem.GaugeRedRangeEndValue = 7000.0;
			dashboardItem.UseCustomInterval = true;
			dashboardItem.CustomInterval = 1000.0;
			list2.Add(dashboardItem);
		}
		if (iPIDFloatValue3 != null)
		{
			DashboardItem dashboardItem2 = new DashboardItem();
			dashboardItem2.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue3.Id,
				ItemColor = itemColor
			});
			dashboardItem2.ItemType = DashboardItemTypes.Gauge;
			if (SharedSettings.Current.Use_celcium)
			{
				dashboardItem2.Minimum = -20.0;
				dashboardItem2.Maximum = 120.0;
				dashboardItem2.GaugeRedRangeStartValue = 110.0;
				dashboardItem2.GaugeRedRangeEndValue = 120.0;
				dashboardItem2.GaugeBlueRangeStartValue = -20.0;
				dashboardItem2.GaugeBlueRangeEndValue = 0.0;
			}
			else
			{
				dashboardItem2.Minimum = 0.0;
				dashboardItem2.Maximum = 260.0;
				dashboardItem2.GaugeRedRangeStartValue = 230.0;
				dashboardItem2.GaugeRedRangeEndValue = 260.0;
				dashboardItem2.GaugeBlueRangeStartValue = 0.0;
				dashboardItem2.GaugeBlueRangeEndValue = 30.0;
			}
			dashboardItem2.GaugeRedRangeVisible = true;
			dashboardItem2.GaugeRedRangeColor = Colors.Red;
			dashboardItem2.GaugeBlueLineColor = Colors.Blue;
			dashboardItem2.GaugeBlueRangeVisible = true;
			dashboardItem2.UseCustomInterval = true;
			dashboardItem2.CustomInterval = 20.0;
			list2.Add(dashboardItem2);
		}
		if (iPIDFloatValue2 != null)
		{
			DashboardItem dashboardItem3 = new DashboardItem();
			dashboardItem3.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue2.Id,
				ItemColor = itemColor
			});
			dashboardItem3.ItemType = DashboardItemTypes.TextVertical;
			dashboardItem3.Minimum = 0.0;
			dashboardItem3.Maximum = 200.0;
			if (!SharedSettings.Current.Use_km)
			{
				dashboardItem3.Maximum = 150.0;
			}
			list2.Add(dashboardItem3);
		}
		if (iPIDFloatValue4 != null)
		{
			DashboardItem dashboardItem4 = new DashboardItem();
			dashboardItem4.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue4.Id,
				ItemColor = itemColor
			});
			dashboardItem4.ItemType = DashboardItemTypes.Gauge;
			if (SharedSettings.Current.Use_celcium)
			{
				dashboardItem4.Minimum = -20.0;
				dashboardItem4.Maximum = 120.0;
				dashboardItem4.GaugeRedRangeStartValue = 110.0;
				dashboardItem4.GaugeRedRangeEndValue = 120.0;
				dashboardItem4.GaugeBlueRangeStartValue = -20.0;
				dashboardItem4.GaugeBlueRangeEndValue = 50.0;
			}
			else
			{
				dashboardItem4.Minimum = 0.0;
				dashboardItem4.Maximum = 260.0;
				dashboardItem4.GaugeRedRangeStartValue = 230.0;
				dashboardItem4.GaugeRedRangeEndValue = 260.0;
				dashboardItem4.GaugeBlueRangeStartValue = 0.0;
				dashboardItem4.GaugeBlueRangeEndValue = 120.0;
			}
			dashboardItem4.GaugeRedRangeVisible = true;
			dashboardItem4.GaugeRedRangeColor = Colors.Red;
			dashboardItem4.GaugeBlueLineColor = Colors.Blue;
			dashboardItem4.GaugeBlueRangeVisible = true;
			dashboardItem4.UseCustomInterval = true;
			dashboardItem4.CustomInterval = 10.0;
			list2.Add(dashboardItem4);
		}
		if (iPIDFloatValue5 != null)
		{
			DashboardItem dashboardItem5 = new DashboardItem();
			dashboardItem5.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = iPIDFloatValue5.Id,
				ItemColor = itemColor
			});
			dashboardItem5.ItemType = DashboardItemTypes.Gauge;
			if (SharedSettings.Current.Use_celcium)
			{
				dashboardItem5.Minimum = -20.0;
				dashboardItem5.Maximum = 120.0;
				dashboardItem5.GaugeRedRangeStartValue = 110.0;
				dashboardItem5.GaugeRedRangeEndValue = 120.0;
				dashboardItem5.GaugeBlueRangeStartValue = -20.0;
				dashboardItem5.GaugeBlueRangeEndValue = 50.0;
			}
			else
			{
				dashboardItem5.Minimum = 0.0;
				dashboardItem5.Maximum = 260.0;
				dashboardItem5.GaugeRedRangeStartValue = 230.0;
				dashboardItem5.GaugeRedRangeEndValue = 260.0;
				dashboardItem5.GaugeBlueRangeStartValue = 0.0;
				dashboardItem5.GaugeBlueRangeEndValue = 120.0;
			}
			dashboardItem5.GaugeRedRangeVisible = true;
			dashboardItem5.GaugeRedRangeColor = Colors.Red;
			dashboardItem5.GaugeBlueLineColor = Colors.Blue;
			dashboardItem5.GaugeBlueRangeVisible = true;
			dashboardItem5.UseCustomInterval = true;
			dashboardItem5.CustomInterval = 10.0;
			list2.Add(dashboardItem5);
		}
		DashboardPageModel dashboardPageModel = new DashboardPageModel();
		dashboardPageModel.Items.AddRange(list2);
		dashboardPageModel.ItemsCount = list2.Count;
		switch (list2.Count)
		{
		case 1:
			dashboardPageModel.DashboardType = DashboardTypes.Just1;
			break;
		case 2:
			dashboardPageModel.DashboardType = DashboardTypes.Just2;
			break;
		case 3:
			dashboardPageModel.DashboardType = DashboardTypes.OneAndTwo;
			break;
		case 4:
			dashboardPageModel.DashboardType = DashboardTypes.FourTable;
			break;
		case 5:
			dashboardPageModel.DashboardType = DashboardTypes.FiveBigTop;
			break;
		}
		if (dashboardPageModel.Items.Count > 0)
		{
			list.Add(dashboardPageModel);
		}
		DashboardPageModel item = new DashboardPageModel
		{
			DashboardType = DashboardTypes.Custom
		};
		list.Add(item);
		CalculatedPIDV2[] source = (from pID in LiveDataPIDModel.PIDCollection
			where pID is CalculatedPIDV2
			select pID as CalculatedPIDV2).ToArray();
		List<DashboardItem> list3 = new List<DashboardItem>();
		if (source.Any((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_InstantFuelRate))
		{
			IPIDFloatValue iPIDFloatValue6 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_InstantFuelRate);
			if (iPIDFloatValue6 != null)
			{
				DashboardItem dashboardItem6 = new DashboardItem();
				dashboardItem6.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = iPIDFloatValue6.Id,
					ItemColor = itemColor
				});
				dashboardItem6.ItemType = DashboardItemTypes.TextVertical;
				dashboardItem6.Minimum = 0.0;
				dashboardItem6.Maximum = 200.0;
				list3.Add(dashboardItem6);
			}
			IPIDFloatValue iPIDFloatValue7 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_AVGFuelConsumption);
			if (iPIDFloatValue7 != null)
			{
				DashboardItem dashboardItem7 = new DashboardItem();
				dashboardItem7.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = iPIDFloatValue7.Id,
					ItemColor = itemColor
				});
				dashboardItem7.ItemType = DashboardItemTypes.TextVertical;
				dashboardItem7.Minimum = 0.0;
				dashboardItem7.Maximum = 200.0;
				list3.Add(dashboardItem7);
			}
			IPIDFloatValue iPIDFloatValue8 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_InstantFuelConsumption);
			if (iPIDFloatValue8 != null)
			{
				DashboardItem dashboardItem8 = new DashboardItem();
				dashboardItem8.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = iPIDFloatValue8.Id,
					ItemColor = itemColor
				});
				dashboardItem8.ItemType = DashboardItemTypes.TextVertical;
				dashboardItem8.Minimum = 0.0;
				dashboardItem8.Maximum = 200.0;
				list3.Add(dashboardItem8);
			}
			if (iPIDFloatValue2 != null)
			{
				DashboardItem dashboardItem9 = new DashboardItem();
				dashboardItem9.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = iPIDFloatValue2.Id,
					ItemColor = itemColor
				});
				dashboardItem9.ItemType = DashboardItemTypes.TextVertical;
				dashboardItem9.Minimum = 0.0;
				dashboardItem9.Maximum = 200.0;
				list3.Add(dashboardItem9);
			}
			if (iPIDFloatValue != null)
			{
				DashboardItem dashboardItem10 = new DashboardItem();
				dashboardItem10.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = iPIDFloatValue.Id,
					ItemColor = itemColor
				});
				dashboardItem10.ItemType = DashboardItemTypes.TextVertical;
				dashboardItem10.Minimum = 0.0;
				dashboardItem10.Maximum = 7000.0;
				list3.Add(dashboardItem10);
			}
			IPIDFloatValue iPIDFloatValue9 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_TotalDistance);
			if (iPIDFloatValue9 != null)
			{
				DashboardItem dashboardItem11 = new DashboardItem();
				dashboardItem11.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = iPIDFloatValue9.Id,
					ItemColor = itemColor
				});
				dashboardItem11.ItemType = DashboardItemTypes.TextVertical;
				dashboardItem11.Minimum = 0.0;
				dashboardItem11.Maximum = 7000.0;
				list3.Add(dashboardItem11);
			}
			IPIDFloatValue iPIDFloatValue10 = source.FirstOrDefault((CalculatedPIDV2 calculatedPIDV) => calculatedPIDV is PID_TotalFuelUsed);
			if (iPIDFloatValue10 != null)
			{
				DashboardItem dashboardItem12 = new DashboardItem();
				dashboardItem12.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = iPIDFloatValue10.Id,
					ItemColor = itemColor
				});
				dashboardItem12.ItemType = DashboardItemTypes.TextVertical;
				dashboardItem12.Minimum = 0.0;
				dashboardItem12.Maximum = 7000.0;
				list3.Add(dashboardItem12);
			}
			DashboardPageModel dashboardPageModel2 = new DashboardPageModel();
			switch (list3.Count)
			{
			case 3:
				dashboardPageModel2.DashboardType = DashboardTypes.ThreeInARow;
				break;
			case 4:
				dashboardPageModel2.DashboardType = DashboardTypes.FourTable;
				break;
			case 5:
				dashboardPageModel2.DashboardType = DashboardTypes.FiveBigCenter;
				break;
			case 6:
				dashboardPageModel2.DashboardType = DashboardTypes.SixTable;
				break;
			case 7:
				dashboardPageModel2.DashboardType = DashboardTypes.Dash_3_1_3;
				break;
			case 8:
				dashboardPageModel2.DashboardType = DashboardTypes.EightTable;
				break;
			}
			dashboardPageModel2.Items.AddRange(list3);
			dashboardPageModel2.ItemsCount = list3.Count;
			if (dashboardPageModel2.Items.Count >= 3)
			{
				list.Add(dashboardPageModel2);
			}
		}
		else
		{
			DashboardPageModel item2 = new DashboardPageModel
			{
				DashboardType = DashboardTypes.Custom
			};
			list.Add(item2);
		}
		string format = Translate.GetString("Dashboard_PageN");
		for (int num = 0; num < list.Count; num++)
		{
			list[num].Title = string.Format(format, num + 1);
		}
		foreach (DashboardPageModel item3 in list)
		{
			foreach (DashboardItem item4 in item3.Items)
			{
				switch (SharedSettings.Current.DashboardTheme)
				{
				case DashboardThemes.Dark:
					item4.ApplyDarkTheme();
					break;
				case DashboardThemes.Light:
					item4.ApplyLightTheme();
					break;
				case DashboardThemes.CarScanner:
					item4.ApplyCarScannerTheme();
					break;
				}
			}
		}
		return list;
	}

	public static List<DashboardItem> FlattenItemsForCarPlay(List<DashboardItem> items)
	{
		List<DashboardItem> list = new List<DashboardItem>(items.Count);
		foreach (DashboardItem item in items)
		{
			if (item.DataSources.Count == 1)
			{
				list.Add(item);
			}
			else
			{
				if (item.DataSources.Count <= 1)
				{
					continue;
				}
				int num = 1;
				foreach (DashboardItemDataSource dataSource in item.DataSources)
				{
					DashboardItem dashboardItem = new DashboardItem();
					PropertyInfo[] properties = typeof(DashboardItem).GetProperties();
					foreach (PropertyInfo propertyInfo in properties)
					{
						if (propertyInfo.CanWrite && propertyInfo.Name != "DataSources")
						{
							propertyInfo.SetValue(dashboardItem, propertyInfo.GetValue(item));
						}
					}
					dashboardItem.DataSources = new List<DashboardItemDataSource> { dataSource };
					if (dashboardItem.OverrideName)
					{
						dashboardItem.CustomName = item.CustomName + " " + num;
					}
					list.Add(dashboardItem);
				}
			}
		}
		return list;
	}

	public static DashboardPageModel FlattenPage(DashboardPageModel oldPage)
	{
		DashboardPageModel dashboardPageModel = new DashboardPageModel
		{
			DashboardType = oldPage.DashboardType,
			Title = oldPage.Title,
			UpdateInBackground = oldPage.UpdateInBackground,
			CarPlayStyle = oldPage.CarPlayStyle,
			Items = FlattenItemsForCarPlay(oldPage.Items)
		};
		dashboardPageModel.ItemsCount = dashboardPageModel.Items.Count;
		return dashboardPageModel;
	}
}
