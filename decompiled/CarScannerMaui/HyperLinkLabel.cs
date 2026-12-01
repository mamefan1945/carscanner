using System;
using System.Windows.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace CarScannerMaui;

public class HyperLinkLabel : Label
{
	public static readonly BindableProperty SubjectProperty;

	public static readonly BindableProperty NavigateUriProperty;

	public static readonly BindableProperty NavigateCommandProperty;

	private TapGestureRecognizer _tapGestureRecognizer;

	public string Subject
	{
		get
		{
			return (string)GetValue(SubjectProperty);
		}
		set
		{
			SetValue(SubjectProperty, value);
		}
	}

	public string NavigateUri
	{
		get
		{
			return (string)GetValue(NavigateUriProperty);
		}
		set
		{
			SetValue(NavigateUriProperty, value);
		}
	}

	public ICommand NavigateCommand
	{
		get
		{
			return (ICommand)GetValue(NavigateCommandProperty);
		}
		set
		{
			SetValue(NavigateCommandProperty, value);
		}
	}

	static HyperLinkLabel()
	{
		SubjectProperty = BindableProperty.Create("Subject", typeof(string), typeof(HyperLinkLabel), string.Empty);
		NavigateUriProperty = BindableProperty.Create("NavigateUri", typeof(string), typeof(HyperLinkLabel), string.Empty);
		NavigateCommandProperty = BindableProperty.Create("NavigateCommand", typeof(ICommand), typeof(HyperLinkLabel));
	}

	public HyperLinkLabel()
	{
		NavigateCommand = new Command(() =>
		{
			Launcher.Default.TryOpenAsync(new Uri(NavigateUri));
		});
		_tapGestureRecognizer = new TapGestureRecognizer
		{
			Command = NavigateCommand
		};
		GestureRecognizers.Add(_tapGestureRecognizer);
	}

	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);
		if (propertyName == "NavigateCommand")
		{
			GestureRecognizers.Remove(_tapGestureRecognizer);
			_tapGestureRecognizer = new TapGestureRecognizer
			{
				Command = NavigateCommand
			};
			GestureRecognizers.Add(_tapGestureRecognizer);
		}
	}
}
