using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.DataRecorder;

public class DataRecordElementCollectionWithContainerReference : ObservableCollection<DataRecordElement>, IIsVisibleCollectionItem, INotifyPropertyChanged
{
	private const double MAX_DIFFERENCE = 5.0;

	private bool _IsVisible;

	public DataRecord DataRecord { get; set; }

	public string LegendTitleWithValue { get; private set; }

	public string AdaptedUnitsTitle => UnitsHelper.GetCaption(DataRecord.Units);

	public string TextValue { get; set; }

	public double Value { get; set; }

	public bool IsVisible
	{
		get
		{
			return _IsVisible;
		}
		private set
		{
			if (_IsVisible != value)
			{
				_IsVisible = value;
				OnPropertyChanged(new PropertyChangedEventArgs("IsVisible"));
			}
		}
	}

	public string Name => DataRecord.Name;

	public DataRecordElementCollectionWithContainerReference(DataRecord dataRecord, IEnumerable<DataRecordElement> elements)
		: base(elements)
	{
		DataRecord = dataRecord;
	}

	public DataRecordElementCollectionWithContainerReference(DataRecord dataRecord)
	{
		DataRecord = dataRecord;
	}

	public void UpdateForLastTime(double lastTime)
	{
		int num = DataRecord.Elements.FindLastIndex((DataRecordElement dataRecordElement) => dataRecordElement.SecondsAdded <= lastTime);
		int num2 = Count - 1;
		if (num == -1)
		{
			Clear();
		}
		else if (num2 != num)
		{
			if (num2 < num)
			{
				IEnumerable<DataRecordElement> enumerable = DataRecord.Elements.Skip(Count).Take(num - Count + 1);
				try
				{
					foreach (DataRecordElement item in enumerable)
					{
						Add(item);
					}
				}
				catch (Exception)
				{
				}
			}
			else if (num2 > num)
			{
				try
				{
					while (Count > 0 && Count > num + 1)
					{
						RemoveAt(Count - 1);
					}
				}
				catch (Exception)
				{
				}
			}
		}
		if (Count == 0)
		{
			LegendTitleWithValue = DataRecord.ShortName + " [" + UnitsHelper.GetCaption(DataRecord.Units) + "]";
			OnPropertyChanged(new PropertyChangedEventArgs("LegendTitleWithValue"));
			TextValue = "n/a";
			Value = double.NaN;
			IsVisible = false;
			OnPropertyChanged(new PropertyChangedEventArgs("LegendTitleWithValue"));
			OnPropertyChanged(new PropertyChangedEventArgs("TextValue"));
			OnPropertyChanged(new PropertyChangedEventArgs("Value"));
			OnPropertyChanged(new PropertyChangedEventArgs("IsVisible"));
			return;
		}
		if (Math.Abs(base[Count - 1].SecondsAdded - lastTime) > 5.0)
		{
			Items.Add(new DataRecordElement(double.NaN, lastTime));
		}
		double original_value = (Value = base[Count - 1].Value);
		if (double.IsInfinity(original_value))
		{
			TextValue = "∞";
		}
		else if (double.IsNaN(original_value))
		{
			TextValue = "n/a";
			LegendTitleWithValue = DataRecord.ShortName + " [" + UnitsHelper.GetCaption(DataRecord.Units) + "]";
			OnPropertyChanged(new PropertyChangedEventArgs("LegendTitleWithValue"));
		}
		else
		{
			double value2 = UnitsHelper.GetValue(original_value, DataRecord.Units);
			LegendTitleWithValue = DataRecord.ShortName + " [" + value2 + " " + UnitsHelper.GetCaption(DataRecord.Units) + "]";
			TextValue = original_value.ToString("0.##", CultureInfo.InvariantCulture);
		}
		OnPropertyChanged(new PropertyChangedEventArgs("LegendTitleWithValue"));
		OnPropertyChanged(new PropertyChangedEventArgs("TextValue"));
		OnPropertyChanged(new PropertyChangedEventArgs("Value"));
		if (double.IsNaN(Value))
		{
			IsVisible = false;
		}
		else
		{
			IsVisible = true;
		}
	}
}
