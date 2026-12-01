using System;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls.FastChart;

public class FastLineChartXAxis
{
	private Color _axisLineColor = Colors.Gray;

	private double _axisLineThickness = 1.0;

	private Color _gridLineColor = Colors.LightGray;

	private double _gridLineThickness = 0.5;

	private Color _labelColor = Colors.Black;

	private double _labelFontSize = 11.0;

	private string _labelFormat = "m\\:ss";

	public Color AxisLineColor
	{
		get
		{
			return _axisLineColor;
		}
		set
		{
			if (_axisLineColor != value)
			{
				_axisLineColor = value;
				OnChanged?.Invoke();
			}
		}
	}

	public double AxisLineThickness
	{
		get
		{
			return _axisLineThickness;
		}
		set
		{
			if (_axisLineThickness != value)
			{
				_axisLineThickness = value;
				OnChanged?.Invoke();
			}
		}
	}

	public Color GridLineColor
	{
		get
		{
			return _gridLineColor;
		}
		set
		{
			if (_gridLineColor != value)
			{
				_gridLineColor = value;
				OnChanged?.Invoke();
			}
		}
	}

	public double GridLineThickness
	{
		get
		{
			return _gridLineThickness;
		}
		set
		{
			if (_gridLineThickness != value)
			{
				_gridLineThickness = value;
				OnChanged?.Invoke();
			}
		}
	}

	public Color LabelColor
	{
		get
		{
			return _labelColor;
		}
		set
		{
			if (_labelColor != value)
			{
				_labelColor = value;
				OnChanged?.Invoke();
			}
		}
	}

	public double LabelFontSize
	{
		get
		{
			return _labelFontSize;
		}
		set
		{
			if (_labelFontSize != value)
			{
				_labelFontSize = value;
				OnChanged?.Invoke();
			}
		}
	}

	public string LabelFormat
	{
		get
		{
			return _labelFormat;
		}
		set
		{
			if (_labelFormat != value)
			{
				_labelFormat = value;
				OnChanged?.Invoke();
			}
		}
	}

	public event Action OnChanged;
}
