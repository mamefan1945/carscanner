using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class CollectionItemSelectable : Border
{
	private readonly CheckBox _checkBox;

	private readonly ContentPresenter _contentPresenter;

	public new static readonly BindableProperty ContentProperty = BindableProperty.Create("ContentView", typeof(View), typeof(CollectionItemSelectable), null, BindingMode.OneWay, null, OnContentChanged);

	public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create("IsSelected", typeof(bool), typeof(CollectionItemSelectable), false, BindingMode.TwoWay);

	public static readonly BindableProperty IsSelectionModeProperty = BindableProperty.Create("IsSelectionMode", typeof(bool), typeof(CollectionItemSelectable), false);

	public static readonly BindableProperty CheckboxColorProperty = BindableProperty.Create("CheckboxColor", typeof(Color), typeof(CollectionItemSelectable), Colors.Black);

	public static readonly BindableProperty CheckboxVerticalAlignmentProperty = BindableProperty.Create("CheckboxVerticalAlignment", typeof(LayoutOptions), typeof(CollectionItemSelectable), LayoutOptions.Start);

	public View ContentView
	{
		get
		{
			return (View)GetValue(ContentProperty);
		}
		set
		{
			SetValue(ContentProperty, value);
		}
	}

	public bool IsSelected
	{
		get
		{
			return (bool)GetValue(IsSelectedProperty);
		}
		set
		{
			SetValue(IsSelectedProperty, value);
		}
	}

	public bool IsSelectionMode
	{
		get
		{
			return (bool)GetValue(IsSelectionModeProperty);
		}
		set
		{
			SetValue(IsSelectionModeProperty, value);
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

	public CollectionItemSelectable()
	{
		Grid grid = new Grid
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
			}
		};
		_checkBox = new CheckBox
		{
			VerticalOptions = CheckboxVerticalAlignment,
			Color = CheckboxColor,
			Margin = 0.0
		};
		_checkBox.SetBinding(CheckBox.IsCheckedProperty, new Binding("IsSelected", BindingMode.TwoWay, null, null, null, this));
		_checkBox.SetBinding(CheckBox.ColorProperty, new Binding("CheckboxColor", BindingMode.Default, null, null, null, this));
		_checkBox.SetBinding(View.VerticalOptionsProperty, new Binding("CheckboxVerticalAlignment", BindingMode.Default, null, null, null, this));
		_checkBox.CheckedChanged += (object? obj, CheckedChangedEventArgs e2) =>
		{
			IsSelected = e2.Value;
		};
		_checkBox.SetBinding(VisualElement.IsVisibleProperty, new Binding("IsSelectionMode", BindingMode.Default, null, null, null, this));
		_contentPresenter = new ContentPresenter
		{
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.Fill
		};
		_contentPresenter.SetBinding(VisualElement.InputTransparentProperty, new Binding("IsSelectionMode", BindingMode.Default, null, null, null, this));
		grid.Children.Add(_checkBox);
		grid.Children.Add(_contentPresenter);
		Grid.SetColumn((BindableObject)_contentPresenter, 1);
		Content = grid;
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		tapGestureRecognizer.Tapped += (object? obj, TappedEventArgs e2) =>
		{
			if (IsSelectionMode)
			{
				IsSelected = !IsSelected;
			}
		};
		GestureRecognizers.Add(tapGestureRecognizer);
	}

	private static void OnContentChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is CollectionItemSelectable collectionItemSelectable && newValue is View content)
		{
			collectionItemSelectable._contentPresenter.Content = content;
		}
	}
}
