using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Pages;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CarScannerMaui.SpeedTest;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.CarPlay;

public class CarPlayManager : ICarPlayManager, INotifyPropertyChanged
{
	private static CarPlayManager _instance = null;

	private ICarPlayDelegate _cpDelegate;

	protected CarPlayDashboardModel _DashboardModel = new CarPlayDashboardModel(10, 10);

	private int _loopCurrentId;

	private int _delegateSessionId;

	private bool _pendingDefaultDashboardRefresh;

	private long lastDashboardListIdxClick;

	private static readonly long debounceTicks = TimeSpan.FromMilliseconds(500L).Ticks;

	public static CarPlayManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CarPlayManager();
			}
			return _instance;
		}
	}

	public bool IsEnhancedDashboardSupported => _cpDelegate?.EnhancedDashboardSupported ?? false;

	public bool IsMixedDashboardPageSupported => _cpDelegate?.MixedDashboardPageSupported ?? false;

	public CarPlayPages LastCarPlayScreenState { get; set; }

	public int LastDashboardListIndex { get; set; } = -1;

	public int LastDashboardPageIndex { get; set; } = -1;

	public virtual CarPlayPages CurrentPage { get; protected set; }

	public virtual bool IsConnected { get; protected set; }

	public virtual CarPlayDashboardModel DashboardModel
	{
		get
		{
			if (_DashboardModel == null)
			{
				_DashboardModel = new CarPlayDashboardModel((_cpDelegate == null) ? 10 : _cpDelegate.MaxListItems, (_cpDelegate == null) ? 10 : _cpDelegate.MaxTextItems);
			}
			return _DashboardModel;
		}
	}

	public bool IsDelegateConnected
	{
		get
		{
			if (_cpDelegate == null)
			{
				return false;
			}
			return true;
		}
	}

	public bool NonDismissableAlertRequested { get; private set; }

	public ICarPlayDelegate CarPlayDelegate => _cpDelegate;

	public string NonDismissableMessage { get; private set; } = "";

	public event EventHandler Connected;

	public event EventHandler Disconnected;

	public event EventHandler<CarPlayPages> CarPlayPageChanged;

	public event PropertyChangedEventHandler? PropertyChanged;

	private void ApplyDashboardCapabilities(CarPlayDashboardPage page)
	{
		CarPlayDashboardStyle carPlayDashboardStyle = page.CarPlayStyle;
		if (carPlayDashboardStyle == CarPlayDashboardStyle.Mixed)
		{
			ICarPlayDelegate cpDelegate = _cpDelegate;
			if (cpDelegate == null || !cpDelegate.MixedDashboardPageSupported)
			{
				carPlayDashboardStyle = CarPlayDashboardStyle.Card;
			}
		}
		page.EffectiveCarPlayStyle = carPlayDashboardStyle;
	}

	private bool ShouldUseEnhancedDashboard(CarPlayDashboardPage? page)
	{
		ICarPlayDelegate cpDelegate = _cpDelegate;
		if (cpDelegate == null || !cpDelegate.EnhancedDashboardSupported || page == null)
		{
			return false;
		}
		ApplyDashboardCapabilities(page);
		return page.EffectiveCarPlayStyle != CarPlayDashboardStyle.TextTable;
	}

	public static void AddRequests(List<OBDRequest> requests)
	{
		if (!App.OBDSimulator.IsActive)
		{
			Instance?.UpdateRequests(requests);
		}
	}

	protected CarPlayManager()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 90);
	}

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public virtual void OnAccelerationConfigurationChanged()
	{
		LifecycleLogger.LogFire("OnAccelerationConfigurationChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 125);
		UpdateAccelerationPage();
	}

	protected void UpdateAccelerationPage()
	{
		try
		{
			List<KeyValuePair<string, string>> accelerationValues = GetAccelerationValues();
			_cpDelegate?.UpdateAcceleration(accelerationValues, $"{SpeedTestViewModel.Instance.SpeedPID.ShortName}: {SpeedTestViewModel.Instance.Speed} {SpeedTestViewModel.Instance.Units}");
		}
		catch (Exception)
		{
		}
	}

	public static List<KeyValuePair<string, string>> GetAccelerationValues()
	{
		if (!SpeedTestViewModel.Instance.WasLoaded)
		{
			SpeedTestViewModel.Instance.LoadFromFile();
		}
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>(SpeedTestViewModel.Instance.TestCollection.Count + 1);
		if (OperatingSystem.IsIOS() && SpeedTestViewModel.Instance.SpeedPID != null && SpeedTestViewModel.Instance.Units != null)
		{
			KeyValuePair<string, string> item = new KeyValuePair<string, string>(SpeedTestViewModel.Instance.SpeedPID.ShortName, SpeedTestViewModel.Instance.Speed + " " + SpeedTestViewModel.Instance.Units);
			list.Add(item);
		}
		for (int num = 0; num < SpeedTestViewModel.Instance.TestCollection.Count; num++)
		{
			ISpeedTest speedTest = SpeedTestViewModel.Instance.TestCollection[num];
			KeyValuePair<string, string> item2 = new KeyValuePair<string, string>(speedTest.Name, speedTest.Value);
			list.Add(item2);
		}
		return list;
	}

	public virtual void OnDashboardConfigurationUpdated()
	{
		LifecycleLogger.LogFire("OnDashboardConfigurationUpdated", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 172);
		if (IsConnected)
		{
			if (!IsEmptyDashboardConfiguration())
			{
				_pendingDefaultDashboardRefresh = false;
			}
			DashboardModel.LoadFromSettings();
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				_cpDelegate?.UpdateDashboardPagesList(DashboardModel.ListOfPages.GetCurrentPage());
				_cpDelegate?.OnDashboardConfigurationUpdated();
				OBDRequestProducerStatic.UpdateOBDReaderRequests();
			});
		}
	}

	private static bool IsEmptyDashboardConfiguration()
	{
		string dashboardV = SharedSettings.Current.DashboardV2;
		if (!string.IsNullOrWhiteSpace(dashboardV))
		{
			return dashboardV.Trim() == "[]";
		}
		return true;
	}

	public virtual void OnOBDStatusChanged(OBDDataReaderStatus status)
	{
		if (_cpDelegate != null)
		{
			if (_pendingDefaultDashboardRefresh && status == OBDDataReaderStatus.ConnectedToECU && IsEmptyDashboardConfiguration())
			{
				_pendingDefaultDashboardRefresh = false;
				OnDashboardConfigurationUpdated();
			}
			UpdateStatusPage();
		}
	}

	protected virtual async Task Loop(int loopId)
	{
		while (IsConnected)
		{
			try
			{
				if (Volatile.Read(in _loopCurrentId) != loopId || _cpDelegate == null)
				{
					break;
				}
				CarPlayPages currentPage = _cpDelegate.GetCurrentPage();
				if (currentPage != CurrentPage)
				{
					OnPageChanged(currentPage);
				}
				switch (CurrentPage)
				{
				case CarPlayPages.Dashboard:
					UpdateDashboard();
					break;
				case CarPlayPages.Acceleration:
					UpdateAccelerationPage();
					break;
				}
				await Task.Delay(SharedSettings.Current.CarPlayUpdateInterval);
				if (Volatile.Read(in _loopCurrentId) != loopId)
				{
					break;
				}
			}
			catch (Exception)
			{
			}
		}
	}

	protected virtual void OnPageChanged(CarPlayPages newPage)
	{
		LifecycleLogger.LogFire("OnPageChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 279);
		if (!IsDelegateConnected)
		{
			return;
		}
		if (CurrentPage == CarPlayPages.Acceleration && App.Instance != null && Shell.Current != null && Shell.Current.Navigation != null && Shell.Current.Navigation.NavigationStack != null && !Shell.Current.Navigation.NavigationStack.Any((Page page) => page != null && page is SpeedTestPage))
		{
			SpeedTestViewModel.Instance.Stop();
		}
		CurrentPage = newPage;
		if (SharedSettings.Current.ShowExperimental)
		{
			App.OBDReader?.DebugWrite($"\r\n[CarPlayManager.OnPageChanged. NewPage={newPage}]\r\n");
		}
		LifecycleLogger.Log(newPage.ToString(), "OnPageChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 308);
		switch (newPage)
		{
		case CarPlayPages.DashboardPagesList:
			UpdateDashboardPagesList();
			LastCarPlayScreenState = CarPlayPages.DashboardPagesList;
			break;
		case CarPlayPages.Dashboard:
			UpdateDashboard();
			LastCarPlayScreenState = CarPlayPages.Dashboard;
			break;
		case CarPlayPages.ConnectionStatus:
			UpdateStatusPage();
			LastCarPlayScreenState = CarPlayPages.ConnectionStatus;
			break;
		case CarPlayPages.Acceleration:
			SpeedTestViewModel.Instance.Initialize();
			if (!SpeedTestViewModel.Instance.IsStarted)
			{
				SpeedTestViewModel.Instance.Start();
			}
			if (!SpeedTestViewModel.Instance.WasLoaded)
			{
				SpeedTestViewModel.Instance.LoadFromFile();
			}
			UpdateAccelerationPage();
			LastCarPlayScreenState = CarPlayPages.Acceleration;
			break;
		default:
			LastCarPlayScreenState = CarPlayPages.Unknown;
			break;
		}
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	public async void OnDelegateConnected(ICarPlayDelegate appDelegate, bool hostWillRestoreNavigation = false)
	{
		if (appDelegate == null || (IsConnected && _cpDelegate == appDelegate))
		{
			return;
		}
		if (_cpDelegate != null)
		{
			_cpDelegate.UserSelectedDashboardPageIndex -= OnDashboardPageSelectedIndex;
		}
		int sessionId = Interlocked.Increment(ref _delegateSessionId);
		LifecycleLogger.LogFire("OnDelegateConnected", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 384, writeToLog: true);
		_cpDelegate = appDelegate;
		_cpDelegate.UserSelectedDashboardPageIndex -= OnDashboardPageSelectedIndex;
		_cpDelegate.UserSelectedDashboardPageIndex += OnDashboardPageSelectedIndex;
		IsConnected = true;
		OnPropertyChanged("IsDelegateConnected");
		Connected?.Invoke(this, EventArgs.Empty);
		if (App.OBDReader != null)
		{
			UpdateStatusPage();
		}
		if (IsEmptyDashboardConfiguration())
		{
			_pendingDefaultDashboardRefresh = true;
		}
		else
		{
			_pendingDefaultDashboardRefresh = false;
		}
		_DashboardModel = new CarPlayDashboardModel(_cpDelegate?.MaxListItems ?? 10, _cpDelegate?.MaxTextItems ?? 10, IsEnhancedDashboardSupported);
		DashboardModel.LoadFromSettings();
		if (OperatingSystem.IsIOS() && PlatformHelper.IsPlatformVersionNewerOrEqual(18, 5))
		{
			UpdateDashboardPagesList();
			UpdateAccelerationPage();
		}
		if (NonDismissableAlertRequested)
		{
			_cpDelegate?.ShowNonDismissableAlert(NonDismissableMessage);
		}
		int loopId = Interlocked.Increment(ref _loopCurrentId);
		Task.Run(async () =>
		{
			try
			{
				await Loop(loopId);
			}
			catch (Exception)
			{
			}
		});
		if (SimpleMainPage.Instance == null && SharedSettings.Current.ConnectOnLaunch)
		{
			await Connect();
			if (sessionId != Volatile.Read(in _delegateSessionId) || !IsConnected || _cpDelegate != appDelegate)
			{
				return;
			}
			if (!hostWillRestoreNavigation && !NonDismissableAlertRequested && SharedSettings.Current.OpenDashboardOnLaunch && _cpDelegate.GetCurrentPage() != CarPlayPages.Dashboard && App.OBDReader != null && App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
			{
				UpdateDashboardPagesList();
				OnDashboardPageSelectedIndex(this, SharedSettings.Current.CarPlayDashboardSelectedIndex);
			}
		}
		if (!NonDismissableAlertRequested)
		{
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
		}
		LifecycleLogger.LogFire("OnDelegateConnected", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 466, writeToLog: true);
	}

	public void OnDelegateDisconnected(ICarPlayDelegate appDelegate)
	{
		if (_cpDelegate != appDelegate)
		{
			return;
		}
		Interlocked.Increment(ref _delegateSessionId);
		Interlocked.Increment(ref _loopCurrentId);
		LifecycleLogger.LogFire("OnDelegateDisconnected", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 481, writeToLog: true);
		_pendingDefaultDashboardRefresh = false;
		IsConnected = false;
		if (_cpDelegate != null)
		{
			_cpDelegate.UserSelectedDashboardPageIndex -= OnDashboardPageSelectedIndex;
		}
		_cpDelegate = null;
		OnPropertyChanged("IsDelegateConnected");
		Disconnected?.Invoke(this, EventArgs.Empty);
		if (App.OBDReader != null)
		{
			List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
			queueCopy.RemoveAll((OBDRequest oBDRequest) => oBDRequest.Keys.ContainsKey("CarPlay"));
			App.OBDReader.ReplaceQueue(queueCopy);
		}
		if (DashboardModel != null)
		{
			foreach (CarPlayDashboardPage item in DashboardModel)
			{
				foreach (CarPlayDashboardItem item2 in item)
				{
					item2.Model?.Unsubscribe();
				}
			}
		}
		if (!NonDismissableAlertRequested)
		{
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
		}
		LifecycleLogger.LogFire("OnDelegateDisconnected", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 513, writeToLog: true);
	}

	public virtual void UpdateRequests(List<OBDRequest> requests)
	{
		if (!IsDelegateConnected)
		{
			return;
		}
		if (SharedSettings.Current.ShowExperimental)
		{
			App.OBDReader?.DebugWrite("\r\n[CarPlayManager.UpdateRequests]\r\n");
		}
		switch (CurrentPage)
		{
		case CarPlayPages.Acceleration:
			SpeedTestViewModel.Instance.Initialize();
			LiveDataPIDModel.GetRequests(SpeedTestViewModel.Instance.SpeedPID, requests, "CarPlay");
			break;
		case CarPlayPages.ConnectionStatus:
			break;
		case CarPlayPages.Dashboard:
		{
			CarPlayDashboardPage dashPage = DashboardModel.GetCurrentPage();
			dashPage?.GetRequests(requests);
			try
			{
				foreach (CarPlayDashboardPage item in DashboardModel.Where((CarPlayDashboardPage carPlayDashboardPage) => carPlayDashboardPage != null && carPlayDashboardPage.UpdateInBackground && carPlayDashboardPage != dashPage).ToList())
				{
					item.Initialize();
					item.GetRequests(requests);
				}
				break;
			}
			catch (Exception)
			{
				break;
			}
		}
		case CarPlayPages.CodingAndServiceOpened:
		case CarPlayPages.DashboardPagesList:
			break;
		}
	}

	protected void UpdateDashboard()
	{
		if (!IsConnected)
		{
			return;
		}
		try
		{
			CarPlayDashboardPage currentPage = DashboardModel.GetCurrentPage();
			if (currentPage != null)
			{
				if (ShouldUseEnhancedDashboard(currentPage))
				{
					currentPage.Initialize();
					_cpDelegate?.UpdateEnhancedDashboard(currentPage);
				}
				else
				{
					KeyValuePair<string, string>[] dashboardValues = GetDashboardValues();
					_cpDelegate?.UpdateDashboardValues(dashboardValues);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public KeyValuePair<string, string>[] GetDashboardValues()
	{
		CarPlayDashboardPage currentPage = DashboardModel.GetCurrentPage();
		KeyValuePair<string, string>[] array = new KeyValuePair<string, string>[currentPage.Count];
		for (int num = 0; num < currentPage.Count; num++)
		{
			CarPlayDashboardItem carPlayDashboardItem = currentPage[num];
			string key = carPlayDashboardItem.Title;
			if (string.IsNullOrEmpty(carPlayDashboardItem.Title))
			{
				key = ((carPlayDashboardItem.Model == null || carPlayDashboardItem.Model.SelectedPID == null || string.IsNullOrEmpty(carPlayDashboardItem.Model.SelectedPID.ShortName)) ? ("#" + num) : carPlayDashboardItem.Model.SelectedPID.ShortName);
			}
			KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>(key, carPlayDashboardItem.Value);
			array[num] = keyValuePair;
		}
		return array;
	}

	protected virtual void UpdateStatusPage()
	{
		try
		{
			GetOBDStatusValues(out KeyValuePair<string, string>[] values, out ConnectButtonVisible button);
			_cpDelegate?.UpdateStatusTab(values, button);
		}
		catch (Exception)
		{
		}
	}

	public static void GetOBDStatusValues(out KeyValuePair<string, string>[] values, out ConnectButtonVisible button)
	{
		string text = Translate.GetString("main_StatusDisconnected");
		string text2 = Translate.GetString("main_StatusConnected");
		string text3 = Translate.GetString("main_StatusConnecting");
		string value = "";
		string value2 = "";
		if (App.OBDReader == null)
		{
			value = text;
			value2 = text;
		}
		else
		{
			switch (App.OBDReader.CurrentStatus)
			{
			case OBDDataReaderStatus.Disconnected:
				value = text;
				value2 = text;
				break;
			case OBDDataReaderStatus.ConnectingToELM:
				value = text3;
				value2 = text;
				break;
			case OBDDataReaderStatus.ConnectedToELM:
				value = text2;
				value2 = text;
				break;
			case OBDDataReaderStatus.ConnectingToECU:
				value = text2;
				value2 = text3;
				break;
			case OBDDataReaderStatus.ConnectedToECU:
				value = text2;
				value2 = text2;
				break;
			}
		}
		KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>(Translate.GetString("main_ELM_Connection"), value);
		KeyValuePair<string, string> keyValuePair2 = new KeyValuePair<string, string>(Translate.GetString("main_ECU_Connection"), value2);
		if (App.OBDReader != null && App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU && App.OBDReader.CarInfoModel != null && App.OBDReader.CarInfoModel.IsVINAvailable)
		{
			KeyValuePair<string, string> keyValuePair3 = new KeyValuePair<string, string>("VIN", App.OBDReader.CarInfoModel.VIN);
			values = new KeyValuePair<string, string>[3] { keyValuePair, keyValuePair2, keyValuePair3 };
		}
		else
		{
			values = new KeyValuePair<string, string>[2] { keyValuePair, keyValuePair2 };
		}
		button = ConnectButtonVisible.None;
		if (App.OBDReader == null)
		{
			button = ConnectButtonVisible.Connect;
			return;
		}
		switch (App.OBDReader.CurrentStatus)
		{
		case OBDDataReaderStatus.Disconnecting:
			button = ConnectButtonVisible.None;
			break;
		case OBDDataReaderStatus.ConnectingToELM:
		case OBDDataReaderStatus.ConnectedToELM:
		case OBDDataReaderStatus.ConnectingToECU:
		case OBDDataReaderStatus.ConnectedToECU:
			button = ConnectButtonVisible.Disconnect;
			break;
		case OBDDataReaderStatus.Disconnected:
			button = ConnectButtonVisible.Connect;
			break;
		}
	}

	public void OnDisconnectTapped()
	{
		LifecycleLogger.LogFire("OnDisconnectTapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 766);
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnecting || App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected || App.OBDReader.DisconnectRequested)
		{
			return;
		}
		if (App.OBDSimulator != null && App.OBDSimulator.IsActive)
		{
			App.OBDReader.SetStatusForTest(OBDDataReaderStatus.Disconnected);
			App.OBDSimulator.Stop();
			LiveDataPIDModel.ClearPIDs();
			SimpleMainPage.Instance?.d();
		}
		if (SimpleMainPage.Instance != null)
		{
			SimpleMainPage.Instance.btnDisconnect_Clicked(null, EventArgs.Empty);
		}
		else
		{
			App.OBDReader.DisconnectRequested = true;
			App.OBDReader.Disconnect("UserClickbtnDisconnectCarPlay");
			DataRecorderV2.StopRecording(OBDDataReaderStatus.Disconnected);
			if (OperatingSystem.IsAndroid())
			{
				PlatformHelper.DroidService?.AndroidHelper_StopService();
			}
		}
		UpdateStatusPage();
	}

	public async void OnConnectTapped()
	{
		LifecycleLogger.LogFire("OnConnectTapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 802);
		await Connect();
	}

	private async Task Connect()
	{
		LifecycleLogger.LogFire("Connect", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 817);
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
		{
			if (!SharedSettings.Current.FirstConnectionAttempted || string.IsNullOrEmpty(SharedSettings.Current.SelectedProfileV2Name))
			{
				_cpDelegate?.DisplayAlert(Translate.GetString("carPlay_FirstConnectionRequired"));
			}
			else if (SimpleMainPage.Instance == null)
			{
				CarPlayOBDHelper.Initialize();
				await CarPlayOBDHelper.StartConnectionLight();
			}
			else
			{
				SimpleMainPage.Instance.btnConnect_Clicked(null, EventArgs.Empty);
			}
		}
	}

	public void ResetAcceleration()
	{
		LifecycleLogger.LogFire("ResetAcceleration", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 847);
		if (SpeedTestViewModel.Instance.TestCollection == null)
		{
			return;
		}
		foreach (ISpeedTest item in SpeedTestViewModel.Instance.TestCollection)
		{
			item.Cancel();
			item.Start();
		}
	}

	protected void UpdateDashboardPagesList()
	{
		_cpDelegate?.UpdateDashboardPagesList(DashboardModel.ListOfPages.GetCurrentPage());
	}

	public void DisplayAlert(string message)
	{
		LifecycleLogger.LogFire("DisplayAlert", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 865);
		_cpDelegate?.DisplayAlert(message);
	}

	public void OnDashboardPageSelectedIndex(object sender, int idx)
	{
		if (DateTime.Now.Ticks - lastDashboardListIdxClick < debounceTicks)
		{
			return;
		}
		LifecycleLogger.LogFire("OnDashboardPageSelectedIndex", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 881);
		switch (idx)
		{
		case int.MinValue:
			DashboardModel.ListOfPages.PrevPage();
			UpdateDashboardPagesList();
			LastDashboardListIndex = DashboardModel.ListOfPages.CurrentPage;
			return;
		case int.MaxValue:
			DashboardModel.ListOfPages.NextPage();
			UpdateDashboardPagesList();
			LastDashboardListIndex = DashboardModel.ListOfPages.CurrentPage;
			return;
		}
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectingToECU || App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectingToELM || App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnecting)
		{
			_cpDelegate?.DisplayAlert(Translate.GetString("main_ConnectionInProgressText"));
		}
		else if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToELM)
		{
			_cpDelegate?.DisplayAlert(Translate.GetString("main_ConnectedToElmOnlyTitle"));
		}
		else if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
		{
			_cpDelegate?.DisplayAlert(Translate.GetString("main_DisconnectedFromELMTitle"), Translate.GetString("main_DisconnectedFromELMText"));
		}
		else if (!SharedSettings.Current.AdsProductPurchased && idx > 2)
		{
			_cpDelegate?.DisplayAlert(Translate.GetString("carPlay_DashboardOnlyFirst3AvailableInFree"));
		}
		else
		{
			OpenDashboardPage(idx);
		}
	}

	public void OpenDashboardPage(int idx)
	{
		LifecycleLogger.LogFire("OpenDashboardPage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 926);
		if (!DashboardModel.IsLoaded)
		{
			DashboardModel.LoadFromSettings();
		}
		DashboardModel.CurrentPageIndex = idx;
		LastDashboardPageIndex = idx;
		CarPlayDashboardPage currentPage = DashboardModel.GetCurrentPage();
		if (currentPage != null)
		{
			currentPage.Initialize();
			if (ShouldUseEnhancedDashboard(currentPage))
			{
				_cpDelegate?.OpenEnhancedDashboard(currentPage);
				_cpDelegate?.UpdateEnhancedDashboard(currentPage);
			}
			else
			{
				UpdateDashboard();
				_cpDelegate?.OpenDashboard(currentPage.Title);
			}
		}
	}

	public void OnVINLoaded(string VIN)
	{
		UpdateStatusPage();
	}

	public void DisplayNonDismissableAlert(string message)
	{
		LifecycleLogger.LogFire("DisplayNonDismissableAlert", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 965);
		if (OperatingSystem.IsAndroid() && message != null)
		{
			message = message.Replace("CarPlay", "Android Auto");
		}
		NonDismissableAlertRequested = true;
		NonDismissableMessage = message;
		_cpDelegate?.ShowNonDismissableAlert(message);
	}

	public void HideNonDismissableAlert()
	{
		LifecycleLogger.LogFire("HideNonDismissableAlert", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayManager.cs", 981);
		NonDismissableAlertRequested = false;
		NonDismissableMessage = "";
		_cpDelegate?.HideNonDismissableAlert();
	}

	private bool RefreshDefaultDashboardIfEmpty()
	{
		if (!string.IsNullOrWhiteSpace(SharedSettings.Current.DashboardV2))
		{
			return false;
		}
		if (!DashboardModel.IsEmpty)
		{
			return false;
		}
		if (App.OBDReader?.CurrentCarData == null)
		{
			return false;
		}
		DashboardModel.LoadFromSettings();
		return true;
	}
}
