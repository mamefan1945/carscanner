using System.ComponentModel;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Coding.Models;

public class ColorObject : INotifyPropertyChanged
{
	private Color _Color = new Color();

	public int Number { get; set; }

	public Color Color
	{
		get
		{
			return _Color;
		}
		set
		{
			_Color = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Color"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ColorObject()
	{
	}

	public ColorObject(byte r, byte g, byte b)
	{
		string colorAsHex = r.ToString("X2") + g.ToString("X2") + b.ToString("X2");
		Color = Microsoft.Maui.Graphics.Color.FromArgb(colorAsHex);
	}
}
