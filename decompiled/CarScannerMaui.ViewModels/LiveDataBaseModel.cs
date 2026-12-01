using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.UserControls;
using CommunityToolkit.Maui.Core;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.ViewModels;

public class LiveDataBaseModel : INotifyPropertyChanged, IDisposable
{
	protected static PropertyChangedEventArgs PCEA_Name = new PropertyChangedEventArgs("Name");

	protected static PropertyChangedEventArgs PCEA_TextValue = new PropertyChangedEventArgs("TextValue");

	protected static PropertyChangedEventArgs PCEA_FloatValue = new PropertyChangedEventArgs("FloatValue");

	protected static PropertyChangedEventArgs PCEA_IsFloatPID = new PropertyChangedEventArgs("IsFloatPID");

	protected static PropertyChangedEventArgs PCEA_Units = new PropertyChangedEventArgs("Units");

	protected static PropertyChangedEventArgs PCEA_TextValueWithUnits = new PropertyChangedEventArgs("TextValueWithUnits");

	protected static PropertyChangedEventArgs PCEA_Ping = new PropertyChangedEventArgs("Ping");

	protected static PropertyChangedEventArgs PCEA_LastReadTime = new PropertyChangedEventArgs("LastReadTime");

	protected static string hideValueString = Translate.GetString("inapp_TrialExpired");

	private TimeSpan _lastReadTime = TimeSpan.Zero;

	private IPID _selectedPID;

	private int _DoubleFormatIdx = 2;

	private double _FloatValue;

	private bool _HideValueFlag;

	private string _TextValue = string.Empty;

	private string _Units = "";

	private UnitsHelper.Units CustomUnit;

	private long _Ping;

	private bool _IsSelected;

	public virtual IPID SelectedPID
	{
		get
		{
			return _selectedPID;
		}
		set
		{
			if (_selectedPID == value)
			{
				return;
			}
			Unsubscribe();
			_selectedPID = value;
			TextValue = "";
			if (_selectedPID != null)
			{
				_selectedPID.ValueChanged -= OnPIDValueChanged;
				_selectedPID.ValueChanged += OnPIDValueChanged;
				_selectedPID.PropertyChanged -= OnPIDPropertyChanged;
				_selectedPID.PropertyChanged += OnPIDPropertyChanged;
				if (_selectedPID is IPIDFloatValue iPIDFloatValue)
				{
					CustomUnit = iPIDFloatValue.CustomUnit;
					if (CustomUnit == UnitsHelper.Units.None)
					{
						Units = UnitsHelper.GetCaption(iPIDFloatValue.Units);
					}
					else
					{
						Units = UnitsHelper.GetCaptionInvariant(CustomUnit);
					}
				}
			}
			_lastReadTime = TimeSpan.MinValue;
			NotifyPropertyChanged("SelectedPID");
			NotifyPropertyChanged(PCEA_Name);
			NotifyPropertyChanged("ShortName");
			NotifyPropertyChanged(PCEA_TextValue);
			NotifyPropertyChanged(PCEA_FloatValue);
			NotifyPropertyChanged("IsFloatPID");
		}
	}

	public virtual string Name
	{
		get
		{
			if (SelectedPID == null)
			{
				return App.LocalizationManager["pid_Empty"];
			}
			return SelectedPID.Name;
		}
	}

	public virtual string ShortName
	{
		get
		{
			if (SelectedPID == null)
			{
				return App.LocalizationManager["pid_Empty"];
			}
			return SelectedPID.ShortName;
		}
	}

	public virtual string TextValueWithUnits
	{
		get
		{
			if (Units == "")
			{
				return TextValue;
			}
			return TextValue + " " + Units;
		}
	}

	public virtual TimeSpan LastReadTime
	{
		get
		{
			return _lastReadTime;
		}
		set
		{
			if (_lastReadTime != value)
			{
				_lastReadTime = value;
				NotifyPropertyChanged(PCEA_LastReadTime);
			}
		}
	}

	public virtual int DoubleFormatIdx
	{
		get
		{
			return _DoubleFormatIdx;
		}
		set
		{
			if (value != _DoubleFormatIdx)
			{
				_DoubleFormatIdx = value;
				NotifyPropertyChanged("DoubleFormatIdx");
				NotifyPropertyChanged("DoubleFormat");
			}
		}
	}

	public string DoubleFormat => StaticLists.DoubleFormats[DoubleFormatIdx];

	public virtual double FloatValue
	{
		get
		{
			return _FloatValue;
		}
		set
		{
			if (_FloatValue != value)
			{
				_FloatValue = value;
				NotifyPropertyChanged(PCEA_FloatValue, forceMainThread: true);
			}
		}
	}

	public bool HideValueFlag
	{
		get
		{
			return _HideValueFlag;
		}
		set
		{
			if (value != HideValueFlag)
			{
				_HideValueFlag = value;
				NotifyPropertyChanged("HideValueFlag", forceMainThread: true);
				NotifyPropertyChanged("IsFloatPID", forceMainThread: true);
			}
		}
	}

	public virtual string TextValue
	{
		get
		{
			return _TextValue;
		}
		private set
		{
			if (string.IsNullOrEmpty(value))
			{
				SetRealTextValue(value);
			}
			else
			{
				if (SelectedPID == null)
				{
					return;
				}
				if (!SelectedPID.ShouldHideValue)
				{
					SetRealTextValue(value);
					return;
				}
				if (SharedSettings.Current.FreePeriodGoodConnections > 25)
				{
					SetTrialExpiredTextValue();
					return;
				}
				int num = SharedSettings.Current.FreePeriodGoodConnections - 15;
				if (num < 3)
				{
					num = 3;
				}
				int num2 = LastReadTime.Seconds % 10;
				if (num > num2)
				{
					SetRealTextValue(value);
				}
				else
				{
					SetTrialExpiredTextValue();
				}
			}
		}
	}

	public bool IsFloatPID
	{
		get
		{
			if (SelectedPID == null)
			{
				return false;
			}
			if (HideValueFlag)
			{
				return false;
			}
			if (SelectedPID is IPIDFloatValue)
			{
				if (SelectedPID is CustomPID && (SelectedPID as CustomPID).IsAction)
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool IsAction
	{
		get
		{
			if (SelectedPID == null)
			{
				return false;
			}
			if (SelectedPID is CustomPID && (SelectedPID as CustomPID).IsAction)
			{
				return true;
			}
			return false;
		}
	}

	public virtual string Units
	{
		get
		{
			return _Units;
		}
		set
		{
			_Units = value;
			NotifyPropertyChanged(PCEA_Units);
			NotifyPropertyChanged(PCEA_TextValueWithUnits);
		}
	}

	public long Ping
	{
		get
		{
			return _Ping;
		}
		set
		{
			if (_Ping != value)
			{
				_Ping = value;
				NotifyPropertyChanged(PCEA_Ping);
			}
		}
	}

	public bool ShowPing
	{
		get
		{
			return SharedSettings.Current.ShowPing;
		}
		set
		{
			if (value != ShowPing)
			{
				SharedSettings.Current.ShowPing = value;
				NotifyPropertyChanged("ShowPing");
			}
		}
	}

	public ICommand Action => new Command(() =>
	{
		if (SelectedPID != null && SelectedPID is CustomPID cpid)
		{
			ExecuteAction(cpid);
		}
	});

	public bool IsSelected
	{
		get
		{
			return _IsSelected;
		}
		set
		{
			if (_IsSelected != value)
			{
				_IsSelected = value;
				NotifyPropertyChanged("IsSelected");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void NotifyPropertyChanged(string propertyName, bool forceMainThread = false)
	{
		if (forceMainThread)
		{
			if (MainThread.IsMainThread)
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
				return;
			}
			MainThread.BeginInvokeOnMainThread(() =>
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			});
		}
		else
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	protected void NotifyPropertyChanged(PropertyChangedEventArgs propertyArgs, bool forceMainThread = false)
	{
		if (forceMainThread)
		{
			if (MainThread.IsMainThread)
			{
				PropertyChanged?.Invoke(this, propertyArgs);
				return;
			}
			MainThread.BeginInvokeOnMainThread(() =>
			{
				PropertyChanged?.Invoke(this, propertyArgs);
			});
		}
		else
		{
			PropertyChanged?.Invoke(this, propertyArgs);
		}
	}

	public virtual void Dispose()
	{
		Unsubscribe();
	}

	public void Unsubscribe()
	{
		if (_selectedPID != null)
		{
			_selectedPID.ValueChanged -= OnPIDValueChanged;
			_selectedPID.PropertyChanged -= OnPIDPropertyChanged;
		}
	}

	public void Subscribe()
	{
		if (_selectedPID != null && _selectedPID != PID.Empty)
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				_selectedPID.ValueChanged -= OnPIDValueChanged;
				_selectedPID.ValueChanged += OnPIDValueChanged;
				_selectedPID.PropertyChanged -= OnPIDPropertyChanged;
				_selectedPID.PropertyChanged += OnPIDPropertyChanged;
			});
		}
	}

	protected virtual void OnPIDPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name" || e.PropertyName == "CustomName")
		{
			NotifyPropertyChanged("Name");
		}
		if (e.PropertyName == "ShortName" || e.PropertyName == "CustomShortName")
		{
			NotifyPropertyChanged("ShortName");
		}
		if (!(e.PropertyName == "Units") && !(e.PropertyName == "CustomUnit"))
		{
			return;
		}
		if (SelectedPID is IPIDFloatValue iPIDFloatValue)
		{
			CustomUnit = iPIDFloatValue.CustomUnit;
			if (CustomUnit == UnitsHelper.Units.None)
			{
				Units = UnitsHelper.GetCaption(iPIDFloatValue.Units);
			}
			else
			{
				Units = UnitsHelper.GetCaptionInvariant(CustomUnit);
			}
		}
		NotifyPropertyChanged("Units");
	}

	protected virtual void OnPIDValueChanged(object? sender, PID e)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (e != null && e == SelectedPID && !(LastReadTime == e.TimeStamp))
			{
				if (_lastReadTime != TimeSpan.MinValue)
				{
					TimeSpan timeSpan = e.TimeStamp - _lastReadTime;
					_lastReadTime = e.TimeStamp;
					Ping = (long)timeSpan.TotalMilliseconds;
				}
				else
				{
					_lastReadTime = e.TimeStamp;
				}
				if (SelectedPID is IPIDFloatValue fpid)
				{
					CalculateFloatPid(fpid);
				}
				else if (SelectedPID is PIDWithStringValue spid)
				{
					CalculatePIDWithStringValue(spid);
				}
				else if (SelectedPID is PID_Status statusPid)
				{
					CalculateStatusPid(statusPid);
				}
				else if (SelectedPID is PID0103_FuelSystemStatus fssPID)
				{
					CalculateFuelSystemStatusPid(fssPID);
				}
			}
		});
	}

	protected virtual void CalculateFuelSystemStatusPid(PID0103_FuelSystemStatus fssPID)
	{
		if (fssPID.Value[1] == PID0103_FuelSystemStatus.FuelSystemStatuses.None)
		{
			string fullCaption = PID0103_FuelSystemStatus.GetFullCaption(fssPID.Value[0]);
			TextValue = fullCaption;
		}
		else
		{
			string textValue = "ECU #1: " + PID0103_FuelSystemStatus.GetFullCaption(fssPID.Value[0]) + "\nECU #2: " + PID0103_FuelSystemStatus.GetFullCaption(fssPID.Value[1]);
			TextValue = textValue;
		}
	}

	protected virtual void CalculateStatusPid(PID_Status statusPid)
	{
		TextValue = statusPid.Value.ToString();
	}

	protected virtual void CalculatePIDWithStringValue(PIDWithStringValue spid)
	{
		TextValue = spid.Value;
	}

	protected virtual void CalculateFloatPid(IPIDFloatValue fpid)
	{
		if (fpid.CustomUnit != UnitsHelper.Units.None)
		{
			double floatValue = UnitsHelper.Convert(fpid.Value, fpid.Units, fpid.CustomUnit);
			FloatValue = floatValue;
		}
		else
		{
			FloatValue = UnitsHelper.GetValue(fpid.Value, fpid.Units);
		}
		if (double.IsInfinity(FloatValue))
		{
			TextValue = "∞";
			return;
		}
		if (double.IsNaN(FloatValue))
		{
			TextValue = "n/a";
			return;
		}
		string textValueVariantOrNull = fpid.GetTextValueVariantOrNull(FloatValue);
		if (textValueVariantOrNull != null)
		{
			TextValue = textValueVariantOrNull;
		}
		else
		{
			TextValue = FloatValue.ToString(StaticLists.DoubleFormats[DoubleFormatIdx], CultureInfo.InvariantCulture);
		}
	}

	private void SetTrialExpiredTextValue()
	{
		if (_TextValue != hideValueString)
		{
			_TextValue = hideValueString;
			NotifyPropertyChanged(PCEA_TextValue);
			NotifyPropertyChanged(PCEA_TextValueWithUnits);
		}
		HideValueFlag = true;
	}

	private void SetRealTextValue(string value)
	{
		if (_TextValue != value)
		{
			_TextValue = value;
			NotifyPropertyChanged(PCEA_TextValue);
			NotifyPropertyChanged(PCEA_TextValueWithUnits);
		}
		HideValueFlag = false;
	}

	public static void ExecuteAction(CustomPID cpid)
	{
		if (!cpid.IsAction)
		{
			return;
		}
		if (cpid.Command.StartsWith("INTERNAL:"))
		{
			if (cpid.Command == "INTERNAL:RESETFUELDISTANCESPEED")
			{
				App.OBDReader.CurrentCarData.ResetFuelDistanceSpeed();
			}
			return;
		}
		OBDRequest[] array = (from cmd in cpid.Command.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
			select new OBDRequest(cmd, cpid.Header, cpid.BeforeCommand, cpid.AfterCommand, Repeat: false, new List<PID> { cpid })).ToArray();
		if (array != null && array.Length != 0)
		{
			array[^1].ResponseReceived += Action_ResponseReceived;
			OBDRequest[] array2 = array;
			foreach (OBDRequest request in array2)
			{
				App.OBDReader.AddRequestToQueue(request);
			}
		}
	}

	private static void Action_ResponseReceived(OBDRequest request, string data)
	{
		request.ResponseReceived -= Action_ResponseReceived;
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			ToastHelper.DisplayToast("Request: " + request.Command + ". Response: " + data, ToastDuration.Long);
		});
	}

	public void GetRequests(List<OBDRequest> requests, string addKey = null, string addValue = "")
	{
		if (SelectedPID != null && SelectedPID != PID.Empty)
		{
			LiveDataPIDModel.GetRequests(SelectedPID, requests, addKey, addValue);
		}
	}
}
