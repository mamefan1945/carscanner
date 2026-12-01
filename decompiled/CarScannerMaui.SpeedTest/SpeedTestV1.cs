using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.SpeedTest;

public class SpeedTestV1 : ISpeedTest, ISpeedTestBase, INotifyPropertyChanged, IDisposable
{
	protected enum TestStates
	{
		StartConditionNotReady,
		Measuring,
		Finished
	}

	protected IPIDFloatValue SpeedPID;

	protected bool BeforeStartFlag;

	protected Stopwatch sw;

	private TimeSpan _CurrentTime;

	private TestStates _CurrentState;

	private string _Value = "00:00.000";

	public virtual double StartSpeed { get; set; }

	public virtual double EndSpeed { get; set; }

	protected OBDDataReader Reader => App.OBDReader;

	protected TimeSpan CurrentTime
	{
		get
		{
			return _CurrentTime;
		}
		set
		{
			_CurrentTime = value;
			CalculateTextValue();
		}
	}

	protected TestStates CurrentState
	{
		get
		{
			return _CurrentState;
		}
		set
		{
			_CurrentState = value;
			if (value == TestStates.Finished)
			{
				IsTestFinished = true;
			}
			else
			{
				IsTestFinished = false;
			}
			MainThread.BeginInvokeOnMainThread(() =>
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsTestFinished"));
			});
		}
	}

	public string Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
			NotifyPropertyChanged("Value");
		}
	}

	public virtual string Name
	{
		get
		{
			try
			{
				string value = App.LocalizationManager["SpeedTest_AccelerationTime"];
				return $"{value} {StartSpeed}-{EndSpeed} {SpeedTestViewModel.Instance.Units}";
			}
			catch (Exception ex)
			{
				return ex.ToString();
			}
		}
	}

	public string Description { get; set; }

	public bool IsTestFinished { get; set; }

	public virtual SpeedTestTypes TestType => SpeedTestTypes.AcclerationTest;

	public event EventHandler TestCompleted;

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void CalculateTextValue()
	{
		Value = CurrentTime.ToString("mm\\:ss\\.fff", CultureInfo.InvariantCulture);
	}

	public SpeedTestV1()
	{
		sw = new Stopwatch();
	}

	public SpeedTestV1(OBDDataReader Reader, double StartSpeed, double EndSpeed)
	{
		sw = new Stopwatch();
		this.StartSpeed = StartSpeed;
		this.EndSpeed = EndSpeed;
		BeforeStartFlag = false;
	}

	public virtual void RefreshSpeedPID()
	{
		if (SpeedPID != null)
		{
			SpeedPID.ValueChanged -= SpeedTest_ValueChanged;
		}
		SpeedPID = SpeedTestViewModel.Instance.SpeedPID;
		SpeedPID.ValueChanged -= SpeedTest_ValueChanged;
		SpeedPID.ValueChanged += SpeedTest_ValueChanged;
	}

	public virtual void Start()
	{
		CurrentTime = default;
		sw.Restart();
		CurrentState = TestStates.StartConditionNotReady;
		BeforeStartFlag = false;
		if (SpeedPID != null)
		{
			SpeedPID.ValueChanged -= SpeedTest_ValueChanged;
		}
		SpeedPID = SpeedTestViewModel.Instance.SpeedPID;
		SpeedPID.ValueChanged -= SpeedTest_ValueChanged;
		SpeedPID.ValueChanged += SpeedTest_ValueChanged;
		OBDRequest oBDRequest = null;
		if (SpeedPID is CustomPID)
		{
			CustomPID customPID = SpeedPID as CustomPID;
			oBDRequest = new OBDRequest(customPID.Command, customPID.Header, customPID.BeforeCommand, customPID.AfterCommand, Repeat: true);
		}
		else
		{
			oBDRequest = new OBDRequest(SpeedPID.Command, Repeat: true);
		}
		Reader.AddRequestToQueue(oBDRequest);
	}

	private void SpeedTest_ValueChanged(object sender, PID e)
	{
		switch (CurrentState)
		{
		case TestStates.StartConditionNotReady:
			OnStartConditionNotReadyCheck(SpeedPID);
			_ = CurrentState;
			_ = 1;
			break;
		case TestStates.Measuring:
			OnMeasuringCheck(SpeedPID);
			break;
		}
	}

	protected virtual void OnMeasuringCheck(IPIDFloatValue fpid)
	{
		double num = (SharedSettings.Current.Use_km ? fpid.Value : (fpid.Value * 0.621371));
		if (num <= StartSpeed)
		{
			CurrentState = TestStates.StartConditionNotReady;
			BeforeStartFlag = true;
			sw.Restart();
			CurrentTime = default;
			return;
		}
		CurrentTime = sw.Elapsed;
		if (num >= EndSpeed)
		{
			CurrentState = TestStates.Finished;
			sw.Stop();
			OnTestCompleted();
			CalculateTextValue();
		}
	}

	protected virtual void OnStartConditionNotReadyCheck(IPIDFloatValue fpid)
	{
		double num = (SharedSettings.Current.Use_km ? fpid.Value : (fpid.Value * 0.621371));
		if (num <= StartSpeed)
		{
			BeforeStartFlag = true;
			sw.Restart();
			CurrentTime = default;
		}
		if (num > StartSpeed && BeforeStartFlag)
		{
			CurrentState = TestStates.Measuring;
			CurrentTime = default;
		}
	}

	public virtual void Cancel()
	{
		if (Reader != null && Reader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU && SpeedPID != null)
		{
			(SpeedPID as PID).ValueChanged -= SpeedTest_ValueChanged;
		}
		CurrentState = TestStates.StartConditionNotReady;
	}

	protected virtual void OnTestCompleted()
	{
		TestCompleted?.Invoke(this, EventArgs.Empty);
		try
		{
			if (!App.OBDSimulator.IsActive)
			{
				App.OBDReader.CurrentCarData.Recorder?.Record(this);
			}
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		if (SpeedPID != null)
		{
			(SpeedPID as PID).ValueChanged -= SpeedTest_ValueChanged;
		}
	}

	protected void NotifyPropertyChanged(string PropertyName)
	{
		PropertyChangedEventHandler propertyChanged = PropertyChanged;
		if (propertyChanged != null)
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				propertyChanged(this, new PropertyChangedEventArgs(PropertyName));
			});
		}
	}
}
