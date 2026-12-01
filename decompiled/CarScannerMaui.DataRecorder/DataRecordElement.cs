using System;
using CarScannerMaui.Common;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.DataRecorder;

public class DataRecordElement : IDoubleValueItem
{
	public Point Position { get; set; }

	public double Value { get; set; }

	public TimeSpan TimeAdded { get; set; }

	public double SecondsAdded { get; set; }

	public DataRecordElement()
	{
	}

	public DataRecordElement(double Value, double secondsFromStart)
	{
		this.Value = Value;
		SecondsAdded = secondsFromStart;
		TimeAdded = TimeSpan.FromSeconds(secondsFromStart);
	}

	public void WriteToStreamDataElement(JsonTextWriter writer)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("Value");
		writer.WriteValue(Value);
		writer.WritePropertyName("SecondsAdded");
		writer.WriteValue(SecondsAdded);
		writer.WriteEndObject();
	}
}
