using System.ComponentModel;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class CheckBoxWithLabel : ContentView
{
	public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create("IsChecked", typeof(bool), typeof(CheckBoxWithLabel), false, BindingMode.TwoWay, null, OnIsCheckedChanged);

	public static readonly BindableProperty CheckboxColorProperty = BindableProperty.Create("CheckboxColor", typeof(Color), typeof(CheckBoxWithLabel), Colors.Black);

	public static readonly BindableProperty CheckboxVerticalAlignmentProperty = BindableProperty.Create("CheckboxVerticalAlignment", typeof(LayoutOptions), typeof(CheckBoxWithLabel), LayoutOptions.Start);

	public static readonly BindableProperty LabelTextProperty = BindableProperty.Create("LabelText", typeof(string), typeof(CheckBoxWithLabel), string.Empty);

	public static readonly BindableProperty FormattedTextProperty = BindableProperty.Create("FormattedText", typeof(FormattedString), typeof(CheckBoxWithLabel));

	public static readonly BindableProperty LabelTextColorProperty = BindableProperty.Create("LabelTextColor", typeof(Color), typeof(CheckBoxWithLabel), Colors.Black);

	public static readonly BindableProperty LabelFontSizeProperty = BindableProperty.Create("LabelFontSize", typeof(double), typeof(CheckBoxWithLabel), 14.0);

	public static readonly BindableProperty LabelFontAttributesProperty = BindableProperty.Create("LabelFontAttributes", typeof(FontAttributes), typeof(CheckBoxWithLabel), FontAttributes.None);

	private readonly CheckBox _checkBox;

	private readonly Label _label;

	private readonly Grid _layoutGrid;

	public bool IsChecked
	{
		get
		{
			return (bool)GetValue(IsCheckedProperty);
		}
		set
		{
			SetValue(IsCheckedProperty, value);
		}
	}

	public Color CheckboxColor
	{
		get
		{
			return (Color)GetValue(CheckboxColorProperty);
		}
		set
		{
			SetValue(CheckboxColorProperty, value);
		}
	}

	public LayoutOptions CheckboxVerticalAlignment
	{
		get
		{
			return (LayoutOptions)GetValue(CheckboxVerticalAlignmentProperty);
		}
		set
		{
			SetValue(CheckboxVerticalAlignmentProperty, value);
		}
	}

	public string LabelText
	{
		get
		{
			return (string)GetValue(LabelTextProperty);
		}
		set
		{
			SetValue(LabelTextProperty, value);
		}
	}

	public FormattedString FormattedText
	{
		get
		{
			return (FormattedString)GetValue(FormattedTextProperty);
		}
		set
		{
			SetValue(FormattedTextProperty, value);
		}
	}

	public Color LabelTextColor
	{
		get
		{
			return (Color)GetValue(LabelTextColorProperty);
		}
		set
		{
			SetValue(LabelTextColorProperty, value);
		}
	}

	public double LabelFontSize
	{
		get
		{
			return (double)GetValue(LabelFontSizeProperty);
		}
		set
		{
			SetValue(LabelFontSizeProperty, value);
		}
	}

	public FontAttributes LabelFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(LabelFontAttributesProperty);
		}
		set
		{
			SetValue(LabelFontAttributesProperty, value);
		}
	}

	public CheckBoxWithLabel()
	{
		_checkBox = new CheckBox
		{
			VerticalOptions = CheckboxVerticalAlignment,
			Color = CheckboxColor,
			IsChecked = IsChecked
		};
		_label = new Label
		{
			VerticalOptions = LayoutOptions.Center,
			LineBreakMode = LineBreakMode.WordWrap
		};
		UpdateCheckboxProperties();
		UpdateLabelProperties();
		_layoutGrid = new Grid
		{
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition
				{
					Width = GridLength.Star
				}
			},
			VerticalOptions = LayoutOptions.Center
		};
		GridExtensions.Add(_layoutGrid, _checkBox);
		_layoutGrid.Add(_label, 1);
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		tapGestureRecognizer.Tapped += (object? obj, TappedEventArgs e2) =>
		{
			IsChecked = !IsChecked;
		};
		_label.GestureRecognizers.Add(tapGestureRecognizer);
		Content = _layoutGrid;
		PropertyChanged += CheckBoxWithLabel_PropertyChanged;
		_checkBox.CheckedChanged += (object? obj, CheckedChangedEventArgs e2) =>
		{
			if (IsChecked != e2.Value)
			{
				IsChecked = e2.Value;
			}
		};
	}

	private void CheckBoxWithLabel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsChecked")
		{
			_checkBox.IsChecked = IsChecked;
		}
		if (e.PropertyName == "CheckboxColor")
		{
			_checkBox.Color = CheckboxColor;
		}
		if (e.PropertyName == "CheckboxVerticalAlignment")
		{
			_checkBox.VerticalOptions = CheckboxVerticalAlignment;
		}
		if (e.PropertyName == "LabelText" || e.PropertyName == "FormattedText")
		{
			if (FormattedText != null)
			{
				_label.FormattedText = FormattedText;
			}
			else
			{
				_label.Text = LabelText;
			}
		}
		if (e.PropertyName == "LabelTextColor")
		{
			_label.TextColor = LabelTextColor;
		}
		if (e.PropertyName == "LabelFontSize")
		{
			_label.FontSize = LabelFontSize;
		}
		if (e.PropertyName == "LabelFontAttributes")
		{
			_label.FontAttributes = LabelFontAttributes;
		}
	}

	private static void OnIsCheckedChanged(BindableObject bindable, object oldValue, object newValue)
	{
		CheckBoxWithLabel checkBoxWithLabel = (CheckBoxWithLabel)bindable;
		if (checkBoxWithLabel._checkBox.IsChecked != (bool)newValue)
		{
			checkBoxWithLabel._checkBox.IsChecked = (bool)newValue;
		}
	}

	private void UpdateCheckboxProperties()
	{
		_checkBox.Color = CheckboxColor;
		_checkBox.VerticalOptions = CheckboxVerticalAlignment;
		_checkBox.IsChecked = IsChecked;
	}

	private void UpdateLabelProperties()
	{
		_label.Text = LabelText;
		_label.TextColor = LabelTextColor;
		_label.FontSize = LabelFontSize;
		_label.FontAttributes = LabelFontAttributes;
		_label.LineBreakMode = LineBreakMode.WordWrap;
		if (FormattedText != null)
		{
			_label.FormattedText = FormattedText;
		}
	}
}
