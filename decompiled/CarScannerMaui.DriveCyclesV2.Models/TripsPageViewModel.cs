using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.DriveCyclesV2.Models;

internal class TripsPageViewModel : INotifyPropertyChanged
{
	internal enum BucketMode
	{
		Day,
		Week,
		Month
	}

	private bool _isBusy;

	private DateTime _FromDate;

	private DateTime _ToDate;

	private BucketMode _currentBucketMode;

	public SmartCollection<DriveCycleV2> FilteredRawDriveCycles { get; private set; } = new SmartCollection<DriveCycleV2>();

	public SmartCollection<DriveCycleV2> FilteredDayDriveCycles { get; private set; } = new SmartCollection<DriveCycleV2>();

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			if (value != _isBusy)
			{
				_isBusy = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsBusy"));
			}
		}
	}

	public double Distance { get; private set; }

	public double DistanceICE { get; private set; }

	public double DistanceEV { get; private set; }

	public double DistanceCombined { get; private set; }

	public double DistanceUnknown { get; private set; }

	public double AvgSpeed { get; private set; }

	public double FuelUsed { get; private set; }

	public double EnergyUsed { get; private set; }

	public double FuelCosts { get; private set; }

	public double EnergyCosts { get; private set; }

	public TimeSpan DrivingTime { get; private set; } = TimeSpan.Zero;

	public TimeSpan StandingTime { get; private set; } = TimeSpan.Zero;

	public TimeSpan TotalTime { get; private set; } = TimeSpan.Zero;

	public double AvgFuelConsumption { get; private set; }

	public double AvgEnergyConsumption { get; private set; }

	public DateTime FromDate
	{
		get
		{
			return _FromDate;
		}
		set
		{
			if (value != _FromDate)
			{
				_FromDate = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FromDate"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("PeriodText"));
			}
		}
	}

	public DateTime ToDate
	{
		get
		{
			return _ToDate;
		}
		set
		{
			if (value != _ToDate)
			{
				_ToDate = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ToDate"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("PeriodText"));
			}
		}
	}

	public string PeriodText => SharedSettings.Current.TripsPageLastPeriod switch
	{
		TripsPagePeriods.Today => Translate.GetString("TripsPage_Today"), 
		TripsPagePeriods.Yesterday => Translate.GetString("TripsPage_Yesterday"), 
		TripsPagePeriods.ThisWeek => Translate.GetString("TripsPage_ThisWeek"), 
		TripsPagePeriods.Last7Days => Translate.GetString("TripsPage_7Days"), 
		TripsPagePeriods.ThisMonths => Translate.GetString("TripsPage_ThisMonth"), 
		TripsPagePeriods.Last30Days => Translate.GetString("TripsPage_30Days"), 
		TripsPagePeriods.Last90Days => Translate.GetString("TripsPage_90Days"), 
		TripsPagePeriods.Last180Days => Translate.GetString("TripsPage_180Days"), 
		TripsPagePeriods.ThisYear => Translate.GetString("TripsPage_ThisYear"), 
		TripsPagePeriods.Last365Days => Translate.GetString("TripsPage_365Days"), 
		TripsPagePeriods.AllTime => Translate.GetString("TripsPage_AllTime"), 
		_ => FromDate.ToShortDateString() + " - " + ToDate.ToShortDateString(), 
	};

	internal BucketMode CurrentBucketMode => _currentBucketMode;

	public string XAxisLabelFormat => CurrentBucketMode switch
	{
		BucketMode.Day => "dd.MM", 
		BucketMode.Month => "MMM yyyy", 
		BucketMode.Week => "dd.MM", 
		_ => "dd.MM", 
	};

	public ICommand TodayCommand { get; }

	public ICommand YesterdayCommand { get; }

	public ICommand ThisWeekCommand { get; }

	public ICommand Last7DaysCommand { get; }

	public ICommand ThisMonthCommand { get; }

	public ICommand Last30DaysCommand { get; }

	public ICommand Last90DaysCommand { get; set; }

	public ICommand Last180DaysCommand { get; set; }

	public ICommand ThisYearCommand { get; }

	public ICommand Last365DaysCommand { get; }

	public ICommand AllTimeCommand { get; }

	public string DistanceUnit
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return "mi";
			}
			return "km";
		}
	}

	public string AvgSpeedUnit
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return "mph";
			}
			return "km/h";
		}
	}

	public string FuelUsedUnit
	{
		get
		{
			FuelConsumptionUnits fuelConsumptionUnit = SharedSettings.Current.FuelConsumptionUnit;
			if ((uint)fuelConsumptionUnit > 1u && fuelConsumptionUnit == FuelConsumptionUnits.MilesPerGallon)
			{
				if (!SharedSettings.Current.UseUSGallon)
				{
					return "Imp gal";
				}
				return "US gal";
			}
			return "L";
		}
	}

	public string AvgFuelConsumptionUnit
	{
		get
		{
			switch (SharedSettings.Current.FuelConsumptionUnit)
			{
			case FuelConsumptionUnits.MilesPerGallon:
				if (!SharedSettings.Current.UseUSGallon)
				{
					return "mpg (UK)";
				}
				return "mpg (US)";
			case FuelConsumptionUnits.KmPerLiter:
				return "km/L";
			default:
				return "L/100 km";
			}
		}
	}

	public string EnergyUsedUnit => "kWh";

	public string AvgEnergyConsumptionUnit
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return "kWh/100 mi";
			}
			return "kWh/100 km";
		}
	}

	public string DrivingTimeUnit => "h";

	public string StandingTimeUnit => "h";

	public string TotalTimeUnit => "h";

	public bool HasICEData
	{
		get
		{
			if (DistanceICE > 0.0 || FuelUsed > 0.0)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasEVData
	{
		get
		{
			if (DistanceEV > 0.0 || EnergyUsed > 0.0)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasBothICEAndEVData
	{
		get
		{
			if (HasICEData)
			{
				return HasEVData;
			}
			return false;
		}
	}

	public bool IsDrivingTimeAvailable => DrivingTime.Ticks > 0;

	public bool IsStandingTimeAvailable => StandingTime.Ticks > 0;

	public bool DisplayICEDistance
	{
		get
		{
			if (DistanceICE <= 0.0)
			{
				return false;
			}
			if (DistanceICE == Distance)
			{
				return false;
			}
			return true;
		}
	}

	public bool DisplayEVDistance
	{
		get
		{
			if (DistanceEV <= 0.0)
			{
				return false;
			}
			if (DistanceEV == Distance)
			{
				return false;
			}
			return true;
		}
	}

	public bool DisplayCombinedDistance
	{
		get
		{
			if (DistanceCombined <= 0.0)
			{
				return false;
			}
			if (DistanceCombined == Distance)
			{
				return false;
			}
			return true;
		}
	}

	public bool DisplayUnknownDistance
	{
		get
		{
			if (DistanceUnknown <= 0.0)
			{
				return false;
			}
			if (DistanceUnknown == Distance)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsDistanceUnknownAvailable => DistanceUnknown > 0.0;

	public bool IsDistanceCombinedAvailable => DistanceCombined > 0.0;

	public bool IsDistanceEVAvailable => DistanceEV > 0.0;

	public bool IsDistanceICEAvailable => DistanceICE > 0.0;

	public bool IsDifferentDistancesAvailable
	{
		get
		{
			int num = 0;
			if (IsDistanceICEAvailable)
			{
				num++;
			}
			if (IsDistanceEVAvailable)
			{
				num++;
			}
			if (IsDistanceCombinedAvailable)
			{
				num++;
			}
			if (IsDistanceUnknownAvailable)
			{
				num++;
			}
			return num > 1;
		}
	}

	public TripsPageChartModes ChartMode
	{
		get
		{
			try
			{
				return SharedSettings.Current.TripsPageChartMode;
			}
			catch (Exception)
			{
				return TripsPageChartModes.Distance_AvgConsumption;
			}
		}
		set
		{
			if (ChartMode != value)
			{
				SharedSettings.Current.TripsPageChartMode = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ChartMode"));
				ChartModeChanged?.Invoke(this, value);
			}
		}
	}

	public bool IsCurrencyBefore
	{
		get
		{
			NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
			if (numberFormat.CurrencyPositivePattern != 0)
			{
				return numberFormat.CurrencyPositivePattern == 2;
			}
			return true;
		}
	}

	public string CurrencySymbol => SharedSettings.Current.Currency;

	public bool IsTotalTimeAvailable => TotalTime.Ticks > 0;

	public bool HasICEDataAndTotalTimeAvailable
	{
		get
		{
			if (HasICEData)
			{
				return TotalTime.Ticks > 0;
			}
			return false;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public event EventHandler<TripsPageChartModes> ChartModeChanged;

	public TripsPageViewModel()
	{
		TodayCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.Today;
			SetRangeAndRefresh(TodayStart(), TodayEnd());
		}, () => !IsBusy);
		YesterdayCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.Yesterday;
			SetRangeAndRefresh(YesterdayStart(), YesterdayEnd());
		}, () => !IsBusy);
		ThisWeekCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.ThisWeek;
			SetRangeAndRefresh(ThisWeekStart(), TodayEnd());
		}, () => !IsBusy);
		Last7DaysCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.Last7Days;
			SetRangeAndRefresh(DateTime.Now.Date.AddDays(-6.0), TodayEnd());
		}, () => !IsBusy);
		ThisMonthCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.ThisMonths;
			SetRangeAndRefresh(ThisMonthStart(), TodayEnd());
		}, () => !IsBusy);
		Last30DaysCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.Last30Days;
			SetRangeAndRefresh(DateTime.Now.Date.AddDays(-29.0), TodayEnd());
		}, () => !IsBusy);
		Last90DaysCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.Last90Days;
			SetRangeAndRefresh(DateTime.Now.Date.AddDays(-89.0), TodayEnd());
		}, () => !IsBusy);
		Last180DaysCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.Last180Days;
			SetRangeAndRefresh(DateTime.Now.Date.AddDays(-179.0), TodayEnd());
		}, () => !IsBusy);
		ThisYearCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.ThisYear;
			SetRangeAndRefresh(ThisYearStart(), TodayEnd());
		}, () => !IsBusy);
		Last365DaysCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.Last365Days;
			SetRangeAndRefresh(DateTime.Now.Date.AddDays(-364.0), TodayEnd());
		}, () => !IsBusy);
		AllTimeCommand = new Command(() =>
		{
			SharedSettings.Current.TripsPageLastPeriod = TripsPagePeriods.AllTime;
			SetRangeAndRefresh(new DateTime(1970, 1, 1), TodayEnd());
		}, () => !IsBusy);
		FilteredRawDriveCycles.CollectionChanged += FilteredRawDriveCycles_CollectionChanged;
	}

	private void FilteredRawDriveCycles_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
	}

	private void SyncronizeFilteredRawDriveCycles(IReadOnlyList<DriveCycleV2> input, ObservableCollection<DriveCycleV2> output)
	{
		int num = 0;
		int num2 = 0;
		while (num < output.Count && num2 < input.Count)
		{
			DriveCycleV2 driveCycleV = output[num];
			DriveCycleV2 driveCycleV2 = input[num2];
			long id = driveCycleV.Id;
			long id2 = driveCycleV2.Id;
			if (id == id2)
			{
				if (driveCycleV != driveCycleV2)
				{
					output[num] = driveCycleV2;
				}
				num++;
				num2++;
			}
			else if (id < id2)
			{
				output.RemoveAt(num);
			}
			else
			{
				output.Insert(num, driveCycleV2);
				num++;
				num2++;
			}
		}
		for (int num3 = output.Count - 1; num3 >= num; num3--)
		{
			output.RemoveAt(num3);
		}
		for (; num2 < input.Count; num2++)
		{
			output.Add(input[num2]);
		}
	}

	private static BucketMode ChooseBucketMode(DateTime minLocalDay, DateTime maxLocalDay)
	{
		double num = (maxLocalDay.Date - minLocalDay.Date).TotalDays + 1.0;
		if (num < 180.0)
		{
			return BucketMode.Day;
		}
		if (num <= 700.0)
		{
			return BucketMode.Week;
		}
		return BucketMode.Month;
	}

	private static DateTime ToBucketKey(DateTime localDate, BucketMode mode)
	{
		localDate = localDate.Date;
		return mode switch
		{
			BucketMode.Day => localDate, 
			BucketMode.Week => StartOfWeek(localDate, DayOfWeek.Monday), 
			BucketMode.Month => new DateTime(localDate.Year, localDate.Month, 1), 
			_ => localDate, 
		};
	}

	private static DateTime NextBucketKey(DateTime key, BucketMode mode)
	{
		key = key.Date;
		return mode switch
		{
			BucketMode.Day => key.AddDays(1.0), 
			BucketMode.Week => key.AddDays(7.0), 
			BucketMode.Month => key.AddMonths(1), 
			_ => key.AddDays(1.0), 
		};
	}

	private static DateTime StartOfWeek(DateTime date, DayOfWeek firstDayOfWeek)
	{
		DateTime date2 = date.Date;
		int num = (7 + (date2.DayOfWeek - firstDayOfWeek)) % 7;
		return date2.AddDays(-num);
	}

	public async void UpdateFilter()
	{
		if (IsBusy)
		{
			return;
		}
		IsBusy = true;
		try
		{
			long carId = SharedSettings.Current.CurrentCarId;
			EnsureDefaultDates();
			(long fromUtcMs, long toUtcMs) tuple = BuildUtcRangeFromLocal(FromDate, ToDate);
			long item = tuple.fromUtcMs;
			long item2 = tuple.toUtcMs;
			TripQueryService tripQueryService = new TripQueryService(DriveCycleRepository.Instance);
			TripFilter filter = new TripFilter
			{
				CarIds = new List<long> { carId },
				FromUtcMs = item,
				ToUtcMs = item2
			};
			TripPageResult tripPageResult = await tripQueryService.GetTripPageAsync(filter, TripSort.StartedDesc, new PagingOptions
			{
				Limit = int.MaxValue,
				Offset = 0
			});
			if (tripPageResult.Items.Count > 1)
			{
				DriveCycleV2 data = tripPageResult.Items[tripPageResult.Items.Count - 1].Data;
				DriveCycleV2 data2 = tripPageResult.Items[0].Data;
				DateTime fromDate = ((data.DateTimeStartedUtc == 0L) ? DateTimeOffset.FromUnixTimeMilliseconds(data.DateTimeFinishedUtc).ToLocalTime().DateTime.Date : DateTimeOffset.FromUnixTimeMilliseconds(data.DateTimeStartedUtc).ToLocalTime().DateTime.Date);
				_ = DateTimeOffset.FromUnixTimeMilliseconds(data2.DateTimeStartedUtc).ToLocalTime().DateTime.Date;
				FromDate = fromDate;
			}
			FilteredRawDriveCycles.Reset(tripPageResult.Items.Select((TripDto tripDto) => tripDto.Data).ToList());
			if (tripPageResult.Items.Count == 0)
			{
				FilteredDayDriveCycles.Clear();
				Distance = 0.0;
				DistanceICE = 0.0;
				DistanceEV = 0.0;
				DistanceCombined = 0.0;
				DistanceUnknown = 0.0;
				FuelUsed = 0.0;
				EnergyUsed = 0.0;
				FuelCosts = 0.0;
				EnergyCosts = 0.0;
				DrivingTime = TimeSpan.Zero;
				StandingTime = TimeSpan.Zero;
				TotalTime = TimeSpan.Zero;
				AvgSpeed = 0.0;
				AvgFuelConsumption = 0.0;
				AvgEnergyConsumption = 0.0;
				RaiseUpdateProperties();
				ChartModeChanged?.Invoke(this, ChartMode);
				return;
			}
			DateTime dateTime = DateTime.MaxValue;
			DateTime dateTime2 = DateTime.MinValue;
			foreach (TripDto item4 in tripPageResult.Items)
			{
				DateTime date = DateTimeOffset.FromUnixTimeMilliseconds(item4.Data.DateTimeStartedUtc).ToLocalTime().Date;
				if (date < dateTime)
				{
					dateTime = date;
				}
				if (date > dateTime2)
				{
					dateTime2 = date;
				}
			}
			BucketMode bucketMode = ChooseBucketMode(dateTime, dateTime2);
			_currentBucketMode = bucketMode;
			Raise("XAxisLabelFormat");
			IEnumerable<IGrouping<DateTime, DriveCycleV2>> enumerable = from tripDto in tripPageResult.Items
				select tripDto.Data into driveCycleV
				group driveCycleV by ToBucketKey(DateTimeOffset.FromUnixTimeMilliseconds(driveCycleV.DateTimeStartedUtc).ToLocalTime().Date, bucketMode);
			Dictionary<DateTime, DriveCycleV2> dictionary = new Dictionary<DateTime, DriveCycleV2>();
			foreach (IGrouping<DateTime, DriveCycleV2> item5 in enumerable)
			{
				long num = 0L;
				long num2 = 0L;
				long num3 = 0L;
				long num4 = 0L;
				long num5 = 0L;
				long num6 = 0L;
				long num7 = 0L;
				long num8 = 0L;
				long num9 = 0L;
				long num10 = 0L;
				long num11 = 0L;
				DateTime key = item5.Key;
				long num12 = new DateTimeOffset(DateTimeNowHelper.SafeConvertTimeToUtc(key, TimeZoneInfo.Local)).ToUnixTimeMilliseconds();
				long num13 = num12;
				decimal dayFuelCosts = 0m;
				decimal dayEnergyCosts = 0m;
				foreach (DriveCycleV2 item6 in item5)
				{
					num += item6.DistanceTotal_mm;
					num2 += item6.DistanceICE_mm;
					num3 += item6.DistanceEV_mm;
					num4 += item6.DistanceCombined_mm;
					num5 += item6.DistanceUnknown_mm;
					num6 += item6.EnergyUsed_mWh;
					num7 += item6.EnergyRecuperated_mWh;
					num8 += item6.FuelUsed_ul;
					num9 += item6.DrivingTimeTicks;
					num10 += item6.TimeStandingTicks;
					num11 += item6.TotalTimeTicks;
					if (item6.DateTimeFinishedUtc > num13)
					{
						num13 = item6.DateTimeFinishedUtc;
					}
					decimal num14 = (decimal)item6.FuelUsed_L * item6.FuelPricePerL;
					if (num14 > 0m)
					{
						dayFuelCosts += num14;
					}
					decimal num15 = (decimal)item6.EnergyResult_kWh * item6.EnergyPricePerKWh;
					if (num15 > 0m)
					{
						dayEnergyCosts += num15;
					}
				}
				DriveCycleV2 value = new DriveCycleV2
				{
					CarId = carId,
					DateTimeStartedUtc = num12,
					DateTimeFinishedUtc = num13,
					DistanceTotal_mm = num,
					DistanceICE_mm = num2,
					DistanceEV_mm = num3,
					DistanceCombined_mm = num4,
					DistanceUnknown_mm = num5,
					EnergyUsed_mWh = num6,
					EnergyRecuperated_mWh = num7,
					FuelUsed_ul = num8,
					DrivingTimeTicks = num9,
					TimeStandingTicks = num10,
					TotalTimeTicks = num11,
					DayEnergyCosts = dayEnergyCosts,
					DayFuelCosts = dayFuelCosts
				};
				dictionary[key] = value;
			}
			FilteredDayDriveCycles.Clear();
			DateTime localDate = dictionary.Keys.Min();
			DateTime localDate2 = dictionary.Keys.Max();
			localDate = ToBucketKey(localDate, bucketMode);
			localDate2 = ToBucketKey(localDate2, bucketMode);
			DateTime dateTime3 = localDate;
			while (dateTime3 <= localDate2)
			{
				if (dictionary.TryGetValue(dateTime3, out var value2))
				{
					FilteredDayDriveCycles.AddWithoutNotification(value2);
				}
				else
				{
					long num16 = new DateTimeOffset(DateTimeNowHelper.SafeConvertTimeToUtc(dateTime3, TimeZoneInfo.Local)).ToUnixTimeMilliseconds();
					DriveCycleV2 item3 = new DriveCycleV2
					{
						CarId = carId,
						DateTimeStartedUtc = num16,
						DateTimeFinishedUtc = num16,
						DistanceTotal_mm = 0L,
						DistanceICE_mm = 0L,
						DistanceEV_mm = 0L,
						DistanceCombined_mm = 0L,
						DistanceUnknown_mm = 0L,
						EnergyUsed_mWh = 0L,
						EnergyRecuperated_mWh = 0L,
						FuelUsed_ul = 0L,
						DrivingTimeTicks = 0L,
						TimeStandingTicks = 0L,
						TotalTimeTicks = 0L,
						DayEnergyCosts = 0m,
						DayFuelCosts = 0m
					};
					FilteredDayDriveCycles.AddWithoutNotification(item3);
				}
				dateTime3 = NextBucketKey(dateTime3, bucketMode);
			}
			FilteredDayDriveCycles.NotifyCollectionChanged();
			double num17 = 0.0;
			double num18 = 0.0;
			double num19 = 0.0;
			double num20 = 0.0;
			double num21 = 0.0;
			double num22 = 0.0;
			double num23 = 0.0;
			long num24 = 0L;
			long num25 = 0L;
			long num26 = 0L;
			double num27 = 0.0;
			double num28 = 0.0;
			foreach (TripDto item7 in tripPageResult.Items)
			{
				DriveCycleV2 data3 = item7.Data;
				num17 += data3.DistanceTotal;
				num18 += data3.DistanceICE;
				num19 += data3.DistanceEV;
				num20 += data3.DistanceCombined;
				num21 += data3.DistanceUnknown;
				num24 += data3.DrivingTimeTicks;
				num25 += data3.TimeStandingTicks;
				num26 += data3.TotalTimeTicks;
				num23 += data3.EnergyResult_kWh;
				num22 += SelectFuelVolumeForAggregation(data3);
				double fuelUsed_L = data3.FuelUsed_L;
				double energyResult_kWh = data3.EnergyResult_kWh;
				num27 += fuelUsed_L * (double)data3.FuelPricePerL;
				num28 += energyResult_kWh * (double)data3.EnergyPricePerKWh;
			}
			Distance = num17;
			DistanceICE = num18;
			DistanceEV = num19;
			DistanceCombined = num20;
			DistanceUnknown = num21;
			FuelUsed = num22;
			EnergyUsed = num23;
			FuelCosts = num27;
			EnergyCosts = num28;
			DrivingTime = TimeSpan.FromTicks(num24);
			StandingTime = TimeSpan.FromTicks(num25);
			TotalTime = TimeSpan.FromTicks(num26);
			double totalHours = DrivingTime.TotalHours;
			AvgSpeed = ((totalHours > 0.0) ? (Distance / totalHours) : 0.0);
			AvgFuelConsumption = ComputeAggregatedFuelConsumption(Distance, num22);
			AvgEnergyConsumption = ComputeAggregatedEnergyConsumption(Distance, num23);
			RaiseUpdateProperties();
			ChartModeChanged?.Invoke(this, ChartMode);
		}
		catch (Exception)
		{
		}
		finally
		{
			IsBusy = false;
		}
	}

	private void RaiseUpdateProperties()
	{
		Raise("Distance", "DistanceICE", "DistanceEV", "DistanceCombined", "DistanceUnknown", "AvgSpeed", "FuelUsed", "EnergyUsed", "FuelCosts", "EnergyCosts", "DrivingTime", "StandingTime", "TotalTime", "AvgFuelConsumption", "AvgEnergyConsumption", "HasICEData", "HasEVData", "HasBothICEAndEVData", "IsDrivingTimeAvailable", "IsStandingTimeAvailable", "IsTotalTimeAvailable", "HasICEDataAndTotalTimeAvailable", "IsDifferentDistancesAvailable", "ChartMode", "DisplayCombinedDistance", "DisplayEVDistance", "DisplayICEDistance", "DisplayUnknownDistance");
	}

	private void EnsureDefaultDates()
	{
		if (_FromDate == default(DateTime))
		{
			_FromDate = DateTime.Now.Date.AddDays(-6.0);
		}
		if (_ToDate == default(DateTime))
		{
			_ToDate = DateTime.Now;
		}
	}

	private static (long fromUtcMs, long toUtcMs) BuildUtcRangeFromLocal(DateTime fromLocal, DateTime toLocal)
	{
		DateTime sourceTime = DateTime.SpecifyKind(fromLocal.Date, DateTimeKind.Unspecified);
		DateTime sourceTime2 = DateTime.SpecifyKind(toLocal.Date.AddDays(1.0).AddMilliseconds(-1.0), DateTimeKind.Unspecified);
		DateTime dateTime = DateTimeNowHelper.SafeConvertTimeToUtc(sourceTime, TimeZoneInfo.Local);
		return new ValueTuple<long, long>(item2: new DateTimeOffset(DateTimeNowHelper.SafeConvertTimeToUtc(sourceTime2, TimeZoneInfo.Local)).ToUnixTimeMilliseconds(), item1: new DateTimeOffset(dateTime).ToUnixTimeMilliseconds());
	}

	private void SetRangeAndRefresh(DateTime fromLocalDate, DateTime toLocalDate)
	{
		if (!IsBusy)
		{
			FromDate = fromLocalDate;
			ToDate = toLocalDate;
			UpdateFilter();
		}
	}

	private DateTime TodayStart()
	{
		return DateTime.Now.Date;
	}

	private DateTime TodayEnd()
	{
		return DateTime.Now.Date;
	}

	private DateTime YesterdayStart()
	{
		return DateTime.Now.Date.AddDays(-1.0);
	}

	private DateTime YesterdayEnd()
	{
		return DateTime.Now.Date.AddDays(-1.0);
	}

	private static DateTime ThisWeekStart()
	{
		DateTime date = DateTime.Now.Date;
		DayOfWeek firstDayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
		int num = (7 + (date.DayOfWeek - firstDayOfWeek)) % 7;
		return date.AddDays(-num);
	}

	private static DateTime ThisMonthStart()
	{
		return new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
	}

	private static DateTime ThisYearStart()
	{
		return new DateTime(DateTime.Now.Year, 1, 1);
	}

	private static double SelectFuelVolumeForAggregation(DriveCycleV2 d)
	{
		FuelConsumptionUnits fuelConsumptionUnit = SharedSettings.Current.FuelConsumptionUnit;
		if ((uint)fuelConsumptionUnit > 1u && fuelConsumptionUnit == FuelConsumptionUnits.MilesPerGallon)
		{
			if (!SharedSettings.Current.UseUSGallon)
			{
				return d.FuelUsed_galUK;
			}
			return d.FuelUsed_galUS;
		}
		return d.FuelUsed_L;
	}

	private static double ComputeAggregatedFuelConsumption(double totalDistance, double totalFuelVolume)
	{
		if (totalDistance <= 0.0 || totalFuelVolume <= 0.0)
		{
			return SharedSettings.Current.FuelConsumptionUnit switch
			{
				FuelConsumptionUnits.MilesPerGallon => 0.0, 
				FuelConsumptionUnits.KmPerLiter => 0.0, 
				_ => 0.0, 
			};
		}
		switch (SharedSettings.Current.FuelConsumptionUnit)
		{
		case FuelConsumptionUnits.MilesPerGallon:
			return totalDistance / totalFuelVolume;
		case FuelConsumptionUnits.KmPerLiter:
			if (!(totalFuelVolume > 0.0))
			{
				return 0.0;
			}
			return totalDistance / totalFuelVolume;
		default:
			return totalFuelVolume / totalDistance * 100.0;
		}
	}

	private static double ComputeAggregatedEnergyConsumption(double totalDistance, double totalEnergyKWh)
	{
		if (totalDistance <= 0.0 || totalEnergyKWh <= 0.0)
		{
			return 0.0;
		}
		_ = SharedSettings.Current.Use_km;
		return totalEnergyKWh / totalDistance * 100.0;
	}

	private void Raise(params string[] names)
	{
		if (PropertyChanged == null)
		{
			return;
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			string[] array = names;
			foreach (string propertyName in array)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		});
	}
}
