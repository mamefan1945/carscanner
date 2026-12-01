using System;
using System.Collections.Generic;
using CarScannerMaui.Dashboard;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.CarPlay;

public sealed class CarPlayDashboardItem : IDisposable
{
	private readonly DashboardItem _item;

	private bool _initialized;

	public DashboardItem Item => _item;

	public DashboardItemTypes ItemType => _item.ItemType;

	public DashboardItemViewModel? ViewModel { get; private set; }

	public LiveDataBaseModel? Model => ViewModel?.FirstLiveDataModel;

	public string Title
	{
		get
		{
			if (ViewModel != null)
			{
				return ViewModel.Title;
			}
			if (_item.OverrideName)
			{
				return _item.CustomName ?? string.Empty;
			}
			return string.Empty;
		}
	}

	public string Value
	{
		get
		{
			LiveDataBaseModel model = Model;
			if (model == null)
			{
				return string.Empty;
			}
			if (!string.IsNullOrEmpty(model.Units))
			{
				return model.TextValue + " " + model.Units;
			}
			return model.TextValue;
		}
	}

	public CarPlayDashboardItem(DashboardItem item)
	{
		_item = item ?? throw new ArgumentNullException("item");
	}

	public CarPlayDashboardItem(PID? pid)
	{
		if (pid == null)
		{
			pid = PID.Empty;
		}
		_item = new DashboardItem
		{
			ItemType = DashboardItemTypes.TextVertical,
			DataSources = new List<DashboardItemDataSource>
			{
				new DashboardItemDataSource
				{
					PID_Id = pid.Id,
					ItemColor = Colors.Blue
				}
			}
		};
	}

	public void Initialize()
	{
		if (!_initialized)
		{
			ViewModel = new DashboardItemViewModel(_item, DashboardItemViewModelMode.CarPlay);
			_initialized = true;
		}
	}

	public void GetRequests(List<OBDRequest> requests)
	{
		if (requests == null)
		{
			return;
		}
		Initialize();
		if (ViewModel?.LiveDataModels == null)
		{
			return;
		}
		foreach (LiveDataChartModelV2 liveDataModel in ViewModel.LiveDataModels)
		{
			liveDataModel?.GetRequests(requests, "CarPlay");
		}
	}

	public void ExecuteAction()
	{
		Initialize();
		ViewModel?.FirstLiveDataModel?.Action?.Execute(null);
	}

	public void Dispose()
	{
		ViewModel?.Dispose();
		ViewModel = null;
		_initialized = false;
	}
}
