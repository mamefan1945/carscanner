using System.Collections.Generic;
using System.ComponentModel;
using CarScannerMaui.OBD2.PIDS;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.DataRecorder;

public class DataRecord : INotifyPropertyChanged
{
	private bool _IsSelected;

	public int PID_Id { get; set; }

	public string Name { get; set; }

	public string ShortName { get; set; }

	public string NameWithUnits
	{
		get
		{
			string caption = UnitsHelper.GetCaption(Units);
			if (string.IsNullOrEmpty(caption))
			{
				return Name;
			}
			return Name + " [" + caption + "]";
		}
	}

	public string ShortNameWithUnits
	{
		get
		{
			string caption = UnitsHelper.GetCaption(Units);
			if (string.IsNullOrEmpty(caption))
			{
				return Name;
			}
			return Name + " [" + caption + "]";
		}
	}

	public int ChartVisibleTime { get; set; }

	public List<DataRecordElement> Elements { get; private set; }

	public UnitsHelper.Units Units { get; set; }

	public bool IsSelected
	{
		get
		{
			return _IsSelected;
		}
		set
		{
			if (value != _IsSelected)
			{
				_IsSelected = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			}
		}
	}

	public List<Brush> Brushes { get; set; } = new List<Brush> { (Color)Application.Current.Resources["LightAccentPrimary"] };

	public event PropertyChangedEventHandler PropertyChanged;

	public DataRecord()
	{
		Elements = new List<DataRecordElement>(2048);
	}

	public void AddElement(double Value, double secondsFromStart)
	{
		DataRecordElement item = new DataRecordElement(Value, secondsFromStart);
		Elements.Add(item);
	}

	public void WriteToStreamDataRecord(JsonTextWriter writer)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("PID_Id");
		writer.WriteValue(PID_Id);
		writer.WritePropertyName("Name");
		writer.WriteValue(Name);
		writer.WritePropertyName("ShortName");
		writer.WriteValue(ShortName);
		writer.WritePropertyName("Units");
		writer.WriteValue(Units);
		writer.WritePropertyName("Elements");
		writer.WriteStartArray();
		foreach (DataRecordElement element in Elements)
		{
			element.WriteToStreamDataElement(writer);
		}
		writer.WriteEndArray();
		writer.WriteEndObject();
	}
}
