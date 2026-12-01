using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Coding;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.DTCv2;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Converters;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\SimpleMainPage.xaml")]
public class SimpleMainPage : AutoAdjustableContentPage
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckForNewVersion_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public SimpleMainPage _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SimpleMainPage CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = ae.a().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				if (!CS_0024_003C_003E8__locals4._resourcesFreed)
				{
					MainThreadHelper.InvokeOnMainThread(() =>
					{
						if (!CS_0024_003C_003E8__locals4._resourcesFreed)
						{
							if (ae.b)
							{
								CS_0024_003C_003E8__locals4.labelNewVersion.IsVisible = true;
							}
							else
							{
								CS_0024_003C_003E8__locals4.labelNewVersion.IsVisible = false;
							}
						}
					});
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckForOnlinePatchAndUpdateAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public SimpleMainPage _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SimpleMainPage CS_0024_003C_003E8__locals1 = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = Task.Run(async () =>
					{
						LifecycleLogger.LogFire("CheckForOnlinePatchAndUpdateAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 343);
						try
						{
							await CS_0024_003C_003E8__locals1.e();
						}
						catch (Exception)
						{
						}
						try
						{
							await x.a();
						}
						catch (Exception)
						{
						}
						if (SharedSettings.Current.AllowProfilesBackgroundUpdate)
						{
							try
							{
								await ProfileV2Model.DoBackgroundUpdate();
							}
							catch (Exception)
							{
							}
						}
						LifecycleLogger.LogFire("CheckForOnlinePatchAndUpdateAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 374);
					}).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPageInitAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public SimpleMainPage _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SimpleMainPage simpleMainPage = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				switch (num)
				{
				default:
					LifecycleLogger.LogFire("PageInitAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 191);
					ShowActivityFrame();
					if (!App.Instance.InitTasksCompleted)
					{
						awaiter = App.Instance.InitTasksGate.WaitAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00ad;
					}
					goto IL_00b4;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				case 1:
					try
					{
						if (num != 1)
						{
							awaiter = simpleMainPage.StartConnection().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter.GetResult();
					}
					catch (Exception ex)
					{
						LifecycleLogger.Log("[AUTO_START] StartConnection exception=" + ex, "PageInitAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 215, writeToLog: true);
					}
					if (!simpleMainPage._resourcesFreed)
					{
						goto IL_023c;
					}
					goto end_IL_000e;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a0;
				case 3:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02a0:
					awaiter.GetResult();
					awaiter = simpleMainPage.TryOpenDashboardOnLaunchAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
					IL_00ad:
					awaiter.GetResult();
					goto IL_00b4;
					IL_00b4:
					if (!simpleMainPage._resourcesFreed)
					{
						HideActivityFrame();
						simpleMainPage.c();
						bool flag = SharedSettings.Current.ConnectOnLaunch && SharedSettings.Current.FirstConnectionAttempted;
						simpleMainPage._autoDashboardPending = flag && SharedSettings.Current.OpenDashboardOnLaunch;
						LifecycleLogger.Log($"[AUTO_START] Enabled={flag}; Dashboard={simpleMainPage._autoDashboardPending}; Status={App.OBDReader.CurrentStatus}", "PageInitAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 204, writeToLog: true);
						if (flag && App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
						{
							LifecycleLogger.Log("[AUTO_START] Starting OBD connection", "PageInitAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 208, writeToLog: true);
							goto case 1;
						}
						goto IL_023c;
					}
					goto end_IL_000e;
					IL_023c:
					HideActivityFrame();
					simpleMainPage._autoStartupFlowCompleted = true;
					awaiter = Task.Delay(150).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_02a0;
				}
				awaiter.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private bool _resourcesFreed;

	private bool pageInitStarted;

	private bool pageInitCompleted;

	private bool _autoDashboardPending;

	private bool _autoStartupFlowCompleted;

	private bool _autoDashboardNavigationInProgress;

	private volatile bool app_kill_in_progress;

	private bool _connectOrDemoClicked;

	private bool _disconnectClicked;

	private volatile bool _workingOnMainButtonClick;

	private bool pageLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Picker ECUPicker;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelNewVersion;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private UniformGridLayout ButtonGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid StatusSectionGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout PortraitLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid PortraitConnectButtonsGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnConnectPortrait;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid LandscapeLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public Grid SafeAreaRootGrid => RootGrid;

	public static SimpleMainPage Instance { get; private set; }

	public SimpleMainPage()
	{
		SizeChanged += SimpleMainPage_SizeChanged;
		Title = App.AppTitle;
		if (OperatingSystem.IsAndroid() && !PlatformHelper.IsPlatformVersionNewerOrEqual(30, 0))
		{
			InitializeComponent();
		}
		else
		{
			SetLoadingContent();
		}
	}

	private void SetLoadingContent()
	{
		Image item = new Image
		{
			Source = "logo200_white.png",
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center,
			Aspect = Aspect.AspectFit,
			Margin = new Thickness(50.0),
			MaximumHeightRequest = 64.0,
			MinimumHeightRequest = 64.0
		};
		double bottom = 10.0;
		if (OperatingSystem.IsAndroid())
		{
			bottom = 68.0;
		}
		ActivityIndicator item2 = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.End,
			Color = Colors.White,
			Margin = new Thickness(10.0, 10.0, 10.0, bottom)
		};
		Grid content = new Grid
		{
			BackgroundColor = Color.FromHex("#0072bc"),
			Children = 
			{
				(IView)item,
				(IView)item2
			},
			RowDefinitions = 
			{
				new RowDefinition
				{
					Height = GridLength.Star
				}
			},
			SafeAreaEdges = SafeAreaEdges.All
		};
		Content = content;
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageInitStarted)
		{
			pageInitStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 143);
			if (!OperatingSystem.IsAndroid() || PlatformHelper.IsPlatformVersionNewerOrEqual(30, 0))
			{
				InitializeComponent();
			}
			Instance = this;
			b();
			Appearing += SimpleMainPage_Appearing;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 160);
			OnSizeAllocated(Width, Height);
			pageInitCompleted = true;
			a();
			if (OperatingSystem.IsAndroid())
			{
				PlatformHelper.DroidService?.ApplyGWMFullscreen(SharedSettings.Current.DroidGWMRemoveSideBar);
			}
		}
		base.OnNavigatedTo(args);
		NavigationBarThemeManager.Apply(this);
	}

	private void SimpleMainPage_SizeChanged(object? sender, EventArgs e)
	{
	}

	[AsyncStateMachine(typeof(_003CPageInitAsync_003Ed__12))]
	[BabelProtect]
	private Task a()
	{
		_003CPageInitAsync_003Ed__12 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = al.ac(76);
			int num2 = 25;
			while (true)
			{
				num2 ^= 0x4D;
				while (true)
				{
					IL_0037:
					int num3 = al.ac(87);
					while (true)
					{
						switch (num3 ^ 0x54)
						{
						case -92:
							break;
						default:
							goto IL_0037;
						case -94:
							goto IL_0041;
						case -93:
							goto IL_004e;
						}
						break;
						IL_004e:
						switch (num2)
						{
						case 84:
							break;
						default:
							goto IL_0063;
						case 82:
							goto end_IL_0016;
						case 83:
							goto IL_0077;
						}
						goto IL_000f;
						IL_0077:
						switch (num)
						{
						case 79:
							goto IL_009d;
						case 80:
							goto IL_00b2;
						case 81:
							goto IL_00c8;
						case 82:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 31;
						break;
						IL_00c8:
						stateMachine._003C_003E4__this = this;
						num = 1;
						goto IL_000f;
						IL_00b2:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 28;
						goto IL_000f;
						IL_009d:
						stateMachine._003C_003E1__state = -1;
						num = al.ac(85);
						goto IL_000f;
						IL_0041:
						num2 = al.ac(85);
						num3 = -16;
						continue;
						IL_0063:
						num3 = -10;
						continue;
						IL_000f:
						num ^= 0x4E;
						goto IL_0041;
					}
					break;
				}
				continue;
				end_IL_0016:
				break;
			}
		}
	}

	private async Task TryOpenDashboardOnLaunchAsync()
	{
		if (_resourcesFreed || !_autoStartupFlowCompleted || !_autoDashboardPending || _autoDashboardNavigationInProgress || _workingOnMainButtonClick)
		{
			return;
		}
		if (App.OBDReader.CurrentStatus != OBDDataReaderStatus.ConnectedToECU)
		{
			LifecycleLogger.Log($"[AUTO_DASH] Waiting for ConnectedToECU; status={App.OBDReader.CurrentStatus}", "TryOpenDashboardOnLaunchAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 240, writeToLog: true);
			return;
		}
		Page page = ((Window?.Page is Shell shell) ? shell.CurrentPage : App.GetCurrentPage());
		if (page != this)
		{
			LifecycleLogger.Log("[AUTO_DASH] Deferred: current=" + (page?.GetType().Name ?? "null") + "; window=" + (Window?.Page?.GetType().Name ?? "null"), "TryOpenDashboardOnLaunchAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 248, writeToLog: true);
			return;
		}
		_autoDashboardNavigationInProgress = true;
		_workingOnMainButtonClick = true;
		try
		{
			LifecycleLogger.Log("[AUTO_DASH] Navigating to DashboardXamlPage", "TryOpenDashboardOnLaunchAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 256, writeToLog: true);
			await AppNavigation.GoToAsync(AppRoutes.Dashboard.DashboardXamlPage);
			await Task.Delay(250);
			Page page2 = ((Window?.Page is Shell shell2) ? shell2.CurrentPage : App.GetCurrentPage());
			if (page2 is DashboardXamlPage)
			{
				_autoDashboardPending = false;
				LifecycleLogger.Log("[AUTO_DASH] Navigation completed", "TryOpenDashboardOnLaunchAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 263, writeToLog: true);
			}
			else
			{
				LifecycleLogger.Log("[AUTO_DASH] Navigation returned, but current=" + (page2?.GetType().Name ?? "null"), "TryOpenDashboardOnLaunchAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 267, writeToLog: true);
			}
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("[AUTO_DASH] Navigation exception=" + ex, "TryOpenDashboardOnLaunchAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 272, writeToLog: true);
		}
		finally
		{
			_workingOnMainButtonClick = false;
			_autoDashboardNavigationInProgress = false;
		}
	}

	[BabelRename]
	private void b()
	{
		if (!_resourcesFreed)
		{
			ad.IsVisible = !SharedSettings.Current.AdsProductPurchased;
			Title = App.AppTitle;
			MainPageConfigurationModel.Instance.Configuration.FirstOrDefault((MainPageConfigurationProxyItem mainPageConfigurationProxyItem) => mainPageConfigurationProxyItem.ButtonType == MainPageButtons.Purchase)?.NotifyVisibleChanged();
		}
	}

	protected override bool OnBackButtonPressed()
	{
		if (OperatingSystem.IsAndroid())
		{
			AskForExit();
			return true;
		}
		return base.OnBackButtonPressed();
	}

	private async void AskForExit()
	{
		if (app_kill_in_progress)
		{
			return;
		}
		if (!App.IsActive)
		{
			app_kill_in_progress = true;
			SharedSettings.Current.LastException = "";
			if (App.OBDReader.CurrentStatus != OBDDataReaderStatus.Disconnected)
			{
				await OBDHelper.Disconnect();
			}
			PlatformHelper.DroidService?.KillApp();
			app_kill_in_progress = false;
		}
		bool flag = App.IsActive;
		if (flag)
		{
			flag = await DisplayAlert(Translate.GetString("main_Exit"), "", "OK", Translate.GetString("common_Cancel"));
		}
		if (flag)
		{
			SharedSettings.Current.LastException = "";
			if (App.OBDReader.CurrentStatus != OBDDataReaderStatus.Disconnected)
			{
				btnDisconnect_Clicked(this, new EventArgs());
			}
			Task.Run(() =>
			{
				PlatformHelper.DroidService?.AndroidHelper_StopService();
			});
			await Task.Delay(300);
			PlatformHelper.DroidService?.KillApp();
		}
	}

	[AsyncStateMachine(typeof(_003CCheckForOnlinePatchAndUpdateAsync_003Ed__18))]
	[BabelProtect]
	private void c()
	{
		_003CCheckForOnlinePatchAndUpdateAsync_003Ed__18 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		while (true)
		{
			int num = al.ab(66);
			int num2 = 0;
			while (true)
			{
				num2 ^= 0x5E;
				while (true)
				{
					IL_003a:
					int num3 = af.d(91);
					while (true)
					{
						switch (num3 ^ 0x5B)
						{
						case 97:
							break;
						default:
							goto IL_003a;
						case 95:
							goto IL_0044;
						case 96:
							goto IL_005e;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case 94:
							break;
						default:
							goto IL_0059;
						case 92:
							goto IL_006d;
						case 93:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case -93:
							goto IL_009b;
						case -92:
							goto IL_00b6;
						case -91:
							goto IL_00c6;
						case -90:
							return;
						}
						num2 = 3;
						break;
						IL_00c6:
						stateMachine._003C_003E4__this = this;
						num = -15;
						goto IL_0012;
						IL_00b6:
						stateMachine._003C_003E1__state = -1;
						num = -10;
						goto IL_0012;
						IL_009b:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = al.ac(90);
						goto IL_0012;
						IL_005e:
						num2 = al.ab(74);
						num3 = 58;
						continue;
						IL_0059:
						num3 = 59;
						continue;
						IL_0012:
						num ^= 0x55;
						goto IL_005e;
					}
					break;
				}
				continue;
				end_IL_0019:
				break;
			}
		}
	}

	private void SimpleMainPage_Appearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SimpleMainPage_Appearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 385);
		NavigationBarThemeManager.Apply(this);
		MainAppRequestProducer.Delegate = null;
		OBDHelper.ReturnOBDToNormalMode();
		if (_autoDashboardPending && _autoStartupFlowCompleted)
		{
			TryOpenDashboardOnLaunchAsync();
		}
	}

	public void FreeResources()
	{
		if (!MainThread.IsMainThread)
		{
			throw new InvalidOperationException("SimpleMainPage.FreeResources must run on the UI thread.");
		}
		if (_resourcesFreed)
		{
			return;
		}
		_resourcesFreed = true;
		SizeChanged -= SimpleMainPage_SizeChanged;
		Appearing -= SimpleMainPage_Appearing;
		Loaded -= page_Loaded;
		UnsubscribeFromShellNavigationEvents();
		if (pageInitStarted)
		{
			try
			{
				activityFrame?.ClearButtonHandlers();
			}
			catch (Exception)
			{
			}
			try
			{
				ad?.FreeResources();
			}
			catch (Exception)
			{
			}
		}
		if (Instance == this)
		{
			Instance = null;
		}
	}

	internal static void HideActivityFrame()
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				HideActivityFrame();
			});
		}
		else if (Instance != null && Instance.activityFrame != null)
		{
			ActivityFrame activityFrame = Instance.activityFrame;
			activityFrame.IsVisible = false;
			activityFrame.ResetTextToDefault();
			activityFrame.ClearButtonHandlers();
		}
	}

	internal static void ShowActivityFrame(string text = null, bool isButtonVisible = false, string buttonText = null, EventHandler buttonClickAction = null)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				ShowActivityFrame(text, isButtonVisible, buttonText, buttonClickAction);
			});
		}
		else if (Instance != null && Instance.activityFrame != null)
		{
			ActivityFrame activityFrame = Instance.activityFrame;
			if (string.IsNullOrEmpty(text))
			{
				text = ActivityFrame.PLEASE_WAIT_TEXT;
			}
			activityFrame.Text = text;
			activityFrame.IsButtonVisible = isButtonVisible;
			if (string.IsNullOrEmpty(buttonText))
			{
				buttonText = Translate.GetString("common_Skip");
			}
			activityFrame.ButtonText = buttonText;
			activityFrame.ClearButtonHandlers();
			if (buttonClickAction != null)
			{
				activityFrame.ButtonTapped -= buttonClickAction;
				activityFrame.ButtonTapped += buttonClickAction;
			}
			activityFrame.IsVisible = true;
		}
	}

	private void SetActivityFrameText(string text = null)
	{
		if (_resourcesFreed)
		{
			return;
		}
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				SetActivityFrameText(text);
			});
		}
		else if (string.IsNullOrEmpty(text))
		{
			activityFrame.ResetTextToDefault();
		}
		else
		{
			activityFrame.Text = text;
		}
	}

	internal async void btnConnect_Clicked(object value, EventArgs empty)
	{
		LifecycleLogger.LogFire("btnConnect_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 542);
		if (_connectOrDemoClicked)
		{
			return;
		}
		_connectOrDemoClicked = true;
		try
		{
			_ = 1;
			try
			{
				if (SharedSettings.Current.FirstConnectionAttempted)
				{
					await StartConnection();
				}
				else
				{
					await DisplayFirstTimeConnectionPage();
				}
			}
			catch (Exception ex)
			{
				LifecycleLogger.Log(ExceptionUtils.ExceptionToString(ex), "btnConnect_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 578, writeToLog: true);
			}
		}
		finally
		{
			await Task.Delay(500);
			_connectOrDemoClicked = false;
			HideActivityFrame();
		}
	}

	private async Task DisplayFirstTimeConnectionPage()
	{
		LifecycleLogger.LogFire("DisplayFirstTimeConnectionPage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 590);
		bool displayGPS = false;
		bool displayBT = false;
		bool displayPermissionPage = false;
		bool displayBatteryOptimization = false;
		if (OperatingSystem.IsAndroid())
		{
			bool flag = PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0);
			if (flag)
			{
				flag = await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted;
			}
			if (flag)
			{
				displayGPS = false;
				displayBT = true;
				displayPermissionPage = true;
			}
			else if (PlatformHelper.IsPlatformVersionNewerOrEqual(23, 0) && !PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0))
			{
				displayBT = false;
				displayGPS = true;
				displayPermissionPage = true;
			}
			if (PlatformHelper.IsPlatformVersionNewerOrEqual(23, 0) && !PlatformHelper.DroidService.PowerHacks_IsIgnoringPowerOptimization())
			{
				displayBatteryOptimization = true;
			}
		}
		if (displayPermissionPage)
		{
			LifecycleLogger.Log("Display permission page", "DisplayFirstTimeConnectionPage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 623);
			ConnectionPermissionsPageNavigationArgs argument = new ConnectionPermissionsPageNavigationArgs(AppRoutes.FirstSetupPages.FirstTimeConnectionPage, displayBT, displayGPS, displayBatteryOptimization);
			await AppNavigation.GoToAsync(AppRoutes.FirstSetupPages.ConnectionPermissionsPage, argument);
		}
		else
		{
			LifecycleLogger.Log("Display first time connecting page", "DisplayFirstTimeConnectionPage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 630);
			await AppNavigation.GoToAsync(AppRoutes.FirstSetupPages.FirstTimeConnectionPage);
		}
	}

	public async void btnDisconnect_Clicked(object sender, EventArgs empty)
	{
		if (_disconnectClicked)
		{
			return;
		}
		_disconnectClicked = true;
		try
		{
			_ = 1;
			try
			{
				ShowActivityFrame();
				if (sender is VisualElement visualElement)
				{
					visualElement.IsEnabled = false;
				}
				await Task.Delay(100);
				await OBDHelper.Disconnect();
				if (sender is VisualElement visualElement2)
				{
					visualElement2.IsEnabled = true;
				}
			}
			catch
			{
			}
		}
		finally
		{
			await Task.Delay(750);
			HideActivityFrame();
			_disconnectClicked = false;
		}
	}

	public void UpdateMainButtons()
	{
		if (_resourcesFreed)
		{
			return;
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (!_resourcesFreed)
			{
				if (!string.IsNullOrEmpty(SharedSettings.Current.CurrentCarName))
				{
					MainPageConfigurationProxyItem mainPageConfigurationProxyItem = MainPageConfigurationModel.Instance.Configuration.FirstOrDefault((MainPageConfigurationProxyItem mainPageConfigurationProxyItem2) => mainPageConfigurationProxyItem2.ButtonType == MainPageButtons.MyCars);
					if (mainPageConfigurationProxyItem != null)
					{
						mainPageConfigurationProxyItem.LocalizedString = new LocalizedString(() => SharedSettings.Current.CurrentCarName);
					}
				}
				MainPageConfigurationModel.Instance.Configuration.FirstOrDefault((MainPageConfigurationProxyItem mainPageConfigurationProxyItem2) => mainPageConfigurationProxyItem2.ButtonType == MainPageButtons.Coding)?.NotifyVisibleChanged();
				b();
			}
		});
	}

	[BabelRename]
	public async Task<bool> d()
	{
		if (!SharedSettings.Current.UseOBD2)
		{
			return false;
		}
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
		{
			if (App.OBDReader.CurrentProtocolNumber < 3)
			{
				return false;
			}
			if (SharedSettings.Current.RequestECUInfo)
			{
				try
				{
					ShowActivityFrame("Loading ECU info...");
					await App.OBDReader.CarInfoModel.Load(LoadTests: false, TimeSpan.FromSeconds(3L));
				}
				catch (Exception ex)
				{
					HideActivityFrame();
					throw ex;
				}
				finally
				{
					HideActivityFrame();
				}
				return true;
			}
			return false;
		}
		return false;
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		if (_resourcesFreed)
		{
			return;
		}
		base.OnSizeAllocated(width, height);
		if (pageInitCompleted)
		{
			if (width > height)
			{
				VisualStateManager.GoToState(StatusSectionGrid, "Landscape");
				VisualStateManager.GoToState(ButtonGrid, "Landscape");
			}
			else
			{
				VisualStateManager.GoToState(StatusSectionGrid, "Portrait");
				VisualStateManager.GoToState(ButtonGrid, "Portrait");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckForNewVersion_003Ed__36))]
	[BabelProtect]
	private Task e()
	{
		_003CCheckForNewVersion_003Ed__36 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.d(88);
			int num2 = 61;
			while (true)
			{
				num2 ^= 0x5D;
				while (true)
				{
					IL_003a:
					int num3 = af.d(89);
					while (true)
					{
						switch (num3 ^ 0x5F)
						{
						case 89:
							break;
						default:
							goto IL_003a;
						case 87:
							goto IL_0044;
						case 88:
							goto IL_005d;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case 96:
							break;
						default:
							goto IL_0059;
						case 94:
							goto IL_006b;
						case 95:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006b:
						switch (num)
						{
						case -88:
							goto IL_009a;
						case -87:
							goto IL_00aa;
						case -86:
							goto IL_00c5;
						case -85:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 2;
						break;
						IL_00c5:
						stateMachine._003C_003E1__state = -1;
						num = -11;
						goto IL_0012;
						IL_00aa:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = al.ac(87);
						goto IL_0012;
						IL_009a:
						stateMachine._003C_003E4__this = this;
						num = -10;
						goto IL_0012;
						IL_005d:
						num2 = af.d(93);
						num3 = 6;
						continue;
						IL_0059:
						num3 = 7;
						continue;
						IL_0012:
						num ^= 0x5C;
						goto IL_005d;
					}
					break;
				}
				continue;
				end_IL_0019:
				break;
			}
		}
	}

	private async void LabelNewVersion_Clicked(object sender, TappedEventArgs e)
	{
		_ = 3;
		try
		{
			switch (PlatformHelper.AppMarket)
			{
			case Markets.RUS:
				await Launcher.OpenAsync(new Uri("https://ru.carscanner.info/install/", UriKind.Absolute));
				break;
			case Markets.GooglePlay:
				await Launcher.OpenAsync(new Uri("market://details?id=com.ovz.carscanner", UriKind.Absolute));
				break;
			case Markets.Rustore:
				await Launcher.OpenAsync(new Uri("https://apps.rustore.ru/app/com.ovz.carscanner.rustore", UriKind.Absolute));
				break;
			case Markets.AppStore:
			{
				string arg = "1259933623";
				await Launcher.OpenAsync(new Uri($"itms-apps://itunes.apple.com/app/id{arg}", UriKind.Absolute));
				break;
			}
			case Markets.HMS:
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	private void btnSwitchPurchase_Clicked(object sender, EventArgs e)
	{
		SharedSettings.Current.AdsProductPurchased = !SharedSettings.Current.AdsProductPurchased;
	}

	private void btnSwitchTerminalVisibility_Clicked(object sender, EventArgs e)
	{
		MainPageConfigurationProxyItem mainPageConfigurationProxyItem = MainPageConfigurationModel.Instance.Configuration.FirstOrDefault((MainPageConfigurationProxyItem mainPageConfigurationProxyItem2) => mainPageConfigurationProxyItem2.ButtonType == MainPageButtons.Terminal);
		if (mainPageConfigurationProxyItem != null)
		{
			mainPageConfigurationProxyItem.IsVisible = !mainPageConfigurationProxyItem.IsVisible;
		}
	}

	private async void btnCheckGPS_Clicked(object sender, EventArgs e)
	{
		await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
	}

	private async void btnDemo_Clicked(object sender, EventArgs e)
	{
		if (_connectOrDemoClicked)
		{
			return;
		}
		try
		{
			_ = 4;
			try
			{
				_connectOrDemoClicked = true;
				ShowActivityFrame();
				await Task.Delay(100);
				await CustomPIDViewModel.LoadAllSafeAsync();
				bool loadLastCarSensors = false;
				if (!string.IsNullOrEmpty(SharedSettings.Current.LastCarAvailableSensors))
				{
					string act_lastCar = Translate.GetString("main_DemoModeLastCar");
					string text = Translate.GetString("main_DemoModeAllSensors");
					string act_cancel = Translate.GetString("common_Cancel");
					string text2 = await this.DisplayActionSheetCustom(Translate.GetString("main_DemoModeSelectorTitle"), act_cancel, null, text, act_lastCar);
					if (text2 == act_lastCar)
					{
						loadLastCarSensors = true;
					}
					if (text2 == act_cancel)
					{
						_connectOrDemoClicked = false;
						HideActivityFrame();
						return;
					}
				}
				await Task.Run(async () =>
				{
					await App.OBDSimulator.Start(loadLastCarSensors);
				});
				LiveDataPIDModel.UpdatePIDCollectionDemo(App.OBDReader);
				App.OBDReader.SetStatusForTest(OBDDataReaderStatus.ConnectedToECU);
				await App.OBDReader.CarInfoModel.Load(LoadTests: false, TimeSpan.FromSeconds(1L));
			}
			catch
			{
			}
		}
		finally
		{
			_connectOrDemoClicked = false;
			await Task.Delay(750);
			HideActivityFrame();
		}
	}

	private async void mainButton_Tapped(object sender, EventArgs e)
	{
		if (_workingOnMainButtonClick)
		{
			return;
		}
		_workingOnMainButtonClick = true;
		_autoDashboardPending = false;
		try
		{
			if (sender is BindableObject { BindingContext: not null, BindingContext: MainPageConfigurationProxyItem bindingContext })
			{
				LifecycleLogger.Log("Button=" + bindingContext.ButtonType, "mainButton_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 930);
				bool flag = !pageInitCompleted;
				if (flag)
				{
					bool flag2;
					switch (bindingContext.ButtonType)
					{
					case MainPageButtons.Dashboard:
					case MainPageButtons.LiveData:
					case MainPageButtons.AllSensors:
					case MainPageButtons.DTC:
					case MainPageButtons.FreezeFrame:
					case MainPageButtons.Acceleration:
					case MainPageButtons.EcoTests:
					case MainPageButtons.Terminal:
					case MainPageButtons.Coding:
					case MainPageButtons.VersionInfo:
						flag2 = true;
						break;
					default:
						flag2 = false;
						break;
					}
					flag = flag2;
				}
				if (flag)
				{
					return;
				}
				switch (bindingContext.ButtonType)
				{
				case MainPageButtons.Settings:
					await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsRootPage);
					break;
				case MainPageButtons.AllSensors:
					await AppNavigation.GoToAsync(AppRoutes.MainPages.AllSensorsPage);
					break;
				case MainPageButtons.LiveData:
					switch (SharedSettings.Current.ChartsView)
					{
					case 0:
					{
						string act_separate = Translate.GetString("settingsInterface_ChartsMode_Separate");
						string act_combined = Translate.GetString("settingsInterface_ChartsMode_Combined");
						string text = await this.DisplayActionSheetCustom(App.LocalizationManager["settingsInterface_ChartsMode"], App.LocalizationManager["common_Cancel"], null, act_separate, act_combined);
						if (text == act_separate)
						{
							await AppNavigation.GoToAsync(AppRoutes.MainPages.LiveDataChartPage, new LiveDataChartPageNavigationArgs(null));
						}
						else if (text == act_combined)
						{
							await AppNavigation.GoToAsync(AppRoutes.MainPages.CombinedChartPage);
						}
						break;
					}
					case 1:
						await AppNavigation.GoToAsync(AppRoutes.MainPages.CombinedChartPage);
						break;
					case 2:
						await AppNavigation.GoToAsync(AppRoutes.MainPages.LiveDataChartPage, new LiveDataChartPageNavigationArgs(null));
						break;
					}
					break;
				case MainPageButtons.Dashboard:
					await AppNavigation.GoToAsync(AppRoutes.Dashboard.DashboardXamlPage);
					break;
				case MainPageButtons.EcoTests:
					await AppNavigation.GoToAsync(AppRoutes.MainPages.EcoTestPage);
					break;
				case MainPageButtons.Mode06:
					await AppNavigation.GoToAsync(AppRoutes.MainPages.Mode06Page);
					break;
				case MainPageButtons.Acceleration:
					await AppNavigation.GoToAsync(AppRoutes.MainPages.SpeedTestPage);
					break;
				case MainPageButtons.DataRecords:
					await AppNavigation.GoToAsync(AppRoutes.DataRecorder.DataRecorderFilesListPage);
					break;
				case MainPageButtons.DTC:
				{
					bool flag3 = false;
					if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP && ((SharedSettings.Current.DTCReadingModeV2 == DTCModeV2.ReplaceAuto && !string.IsNullOrEmpty(SharedSettings.Current.DTCReadingSequence)) || (SharedSettings.Current.DTCClearingModeV2 == DTCModeV2.ReplaceAuto && !string.IsNullOrEmpty(SharedSettings.Current.DTCClearingSequence))))
					{
						flag3 = true;
					}
					OBDRequestProducerStatic.CurrentWorkingMode = WorkingModes.Exclusive;
					if (App.OBDSimulator.IsActive || !DTCv2Model.IsDTCv2Available || flag3)
					{
						await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardStartPage);
					}
					else
					{
						await AppNavigation.GoToAsync(AppRoutes.DTC.DTCv3Setup);
					}
					CarPlayManager.Instance?.DisplayNonDismissableAlert(Translate.GetString("carPlay_NotAvailableInDTC"));
					break;
				}
				case MainPageButtons.VersionInfo:
					await AppNavigation.GoToAsync(AppRoutes.MainPages.EcuInfoPage);
					break;
				case MainPageButtons.FreezeFrame:
					await AppNavigation.GoToAsync(AppRoutes.MainPages.FreezeFramePage);
					break;
				case MainPageButtons.FuelStatistics:
					await AppNavigation.GoToAsync(AppRoutes.MainPages.TripsPage);
					break;
				case MainPageButtons.MyCars:
					await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsGarage);
					break;
				case MainPageButtons.Purchase:
					if (PlatformHelper.AppMarket == Markets.RUS)
					{
						await AppNavigation.GoToAsync(AppRoutes.MainPages.InAppPurchasePageRUS);
					}
					else
					{
						await AppNavigation.GoToAsync(AppRoutes.MainPages.InAppPurchasePageV2);
					}
					break;
				case MainPageButtons.Terminal:
					if (App.OBDSimulator.IsActive)
					{
						await AppNavigation.GoToAsync(AppRoutes.MainPages.TerminalPage);
					}
					else if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
					{
						if (await DisplayAlertAsync(Translate.GetString("terminal_ConnectToELMOnlyTitle"), Translate.GetString("terminal_ConnectToELMOnlyText"), "OK", Translate.GetString("common_Cancel")))
						{
							await StartConnection(InitECU: false);
							if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
							{
								await AppNavigation.GoToAsync(AppRoutes.MainPages.TerminalPage);
							}
						}
					}
					else if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU || App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToELM)
					{
						await AppNavigation.GoToAsync(AppRoutes.MainPages.TerminalPage);
					}
					break;
				case MainPageButtons.Coding:
					if (!CodingListModel.IsCodingAvailable(checkVin: false))
					{
						await DisplayAlert(Translate.GetString("coding_ModeNotSupportedTitle"), Translate.GetString("coding_ModeNotSupportedText"), "OK");
						return;
					}
					App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Universal;
					OBDRequestProducerStatic.CurrentWorkingMode = WorkingModes.Exclusive;
					await AppNavigation.GoToAsync(AppRoutes.Coding.CodingModeSelectionV2);
					break;
				}
			}
			await Task.Delay(150);
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log(ex.ToString(), "mainButton_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 1121);
		}
		finally
		{
			_workingOnMainButtonClick = false;
		}
	}

	public async Task StartConnection(bool InitECU = true)
	{
		LifecycleLogger.LogFire("StartConnection", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 1132);
		bool flag = await PreConnect(InitECU);
		LifecycleLogger.LogFire("StartConnection", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 1134);
		if (!flag)
		{
			return;
		}
		try
		{
			bool connected = false;
			App.OBDReader?.ELMStatus?.ResetErrorsState();
			if (CarPlayManager.Instance != null)
			{
				CarPlayManager.Instance.LastCarPlayScreenState = CarPlayPages.Unknown;
				CarPlayManager.Instance.LastDashboardListIndex = -1;
				CarPlayManager.Instance.LastDashboardPageIndex = -1;
			}
			try
			{
				if (SharedSettings.Current.SpeedCalibrationTaskPending && SpeedCalibrationModelV2.Instance == null)
				{
					SpeedCalibrationModelV2.Instance = new SpeedCalibrationModelV2();
				}
				OBDRequestQueueOptimizer.ClearOptimizationDictionary();
				ShowActivityFrame(Translate.GetString("main_ConnectingToELM"));
				await Task.Run(async () =>
				{
					connected = await App.OBDReader.Connect();
				}).ConfigureAwait(continueOnCapturedContext: true);
			}
			catch (Exception)
			{
			}
			finally
			{
				if (!connected)
				{
					HideActivityFrame();
				}
				if (connected && !InitECU)
				{
					HideActivityFrame();
				}
			}
			if (!connected && SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && SharedSettings.Current.SearchForBTLEIfConnectionFailed && !App.OBDReader.DisconnectRequested)
			{
				bool flag2 = false;
				try
				{
					ShowActivityFrame("Looking for BT LE device...");
					flag2 = await BTLEDeviceSelectorViewModel.FindDeviceWithRandomizedUUID();
				}
				finally
				{
					HideActivityFrame();
				}
				if (flag2)
				{
					try
					{
						ShowActivityFrame(Translate.GetString("main_ConnectingToELM"));
						OBDRequestQueueOptimizer.ClearOptimizationDictionary();
						await Task.Run(async () =>
						{
							connected = await App.OBDReader.Connect();
						}).ConfigureAwait(continueOnCapturedContext: true);
					}
					catch (Exception)
					{
					}
					finally
					{
						HideActivityFrame();
					}
				}
			}
			string device_id = "";
			switch (SharedSettings.Current.ConnectionType)
			{
			case ConnectionTypes.BluetoothLE:
				device_id = SharedSettings.Current.BTLEDeviceID;
				break;
			case ConnectionTypes.Bluetooth:
				device_id = SharedSettings.Current.BTDeviceID;
				break;
			case ConnectionTypes.WiFi:
				device_id = SharedSettings.Current.WiFiServer + ":" + SharedSettings.Current.WiFiPort;
				break;
			}
			aa.d(device_id);
			HideActivityFrame();
			if (connected && !App.OBDReader.DisconnectRequested)
			{
				if (InitECU)
				{
					if (App.OBDReader.DisconnectRequested)
					{
						return;
					}
					ShowActivityFrame(Translate.GetString("main_ConnectingToECU"));
					Progress<string> initprogress = new Progress<string>();
					initprogress.ProgressChanged += Initprogress_ProgressChanged;
					int attempts = 3;
					if (SharedSettings.Current.ProtocolNumber == 0 && SharedSettings.Current.UseDefaultInit)
					{
						attempts = 2;
					}
					App.OBDReader.CarInfoModel.Reset();
					bool initResult = false;
					await Task.Run(async () =>
					{
						initResult = await App.OBDReader.a(attempts, OBDDataReader.InitModes.Default, initprogress);
					}).ConfigureAwait(continueOnCapturedContext: true);
					if (initResult)
					{
						SharedSettings.Current.FreePeriodGoodConnections++;
						if (!SharedSettings.Current.AdsProductPurchased)
						{
							ab.c();
						}
						if (!SharedSettings.Current.AdsProductPurchased && SharedSettings.Current.FreePeriodGoodConnections == 5 && SharedSettings.Current.RequestReviewAfterConnection)
						{
							PlatformHelper.CommonService.RequestRating(forceOpenMarket: false);
						}
						if (OperatingSystem.IsAndroid() && SharedSettings.Current.AndroidStartBackgroundService)
						{
							PlatformHelper.DroidService?.AndroidHelper_StartService();
						}
						HideActivityFrame();
						if (SharedSettings.Current.ShouldCheckProfilePIDs && !SharedSettings.Current.IgnoreProfilePidsTestScheduled && (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit || App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit))
						{
							string detectingString = Translate.GetString("main_CheckingSupportedPids");
							CancellationTokenSource cts = new CancellationTokenSource();
							EventHandler buttonClickAction = async (object? cancelSender, EventArgs cancelArgs) =>
							{
								HideActivityFrame();
								cts.Cancel();
								App.OBDReader.ReplaceQueue(new OBDRequest[0]);
							};
							ShowActivityFrame(detectingString, isButtonVisible: true, Translate.GetString("common_Skip"), buttonClickAction);
							Progress<int> progress = new Progress<int>((int num) =>
							{
								SetActivityFrameText(detectingString + "\n" + SharedSettings.Current.SelectedBrand + " " + SharedSettings.Current.SelectedProfileV2Name + "\n" + num + "%");
							});
							ButtonGrid.IsEnabled = false;
							try
							{
								string text = await ProfileSupportedPidsTester.PerformTest(progress, cts.Token);
								if (!string.IsNullOrEmpty(text))
								{
									await DisplayAlert(Translate.GetString("main_PidDetectionInterruptedTitle"), text, "OK");
								}
							}
							catch (Exception)
							{
							}
							finally
							{
								HideActivityFrame();
							}
							ButtonGrid.IsEnabled = true;
						}
						App.OBDReader.CurrentCarData.Recorder?.Save();
						await Task.Delay(500);
						await d();
						await Task.Delay(500);
						HideActivityFrame();
						await Task.Delay(500);
						if (SharedSettings.Current.RecordData)
						{
							DataRecorderV2.StartRecording();
						}
						else
						{
							App.OBDReader.CurrentCarData.Recorder = null;
						}
						OBDRequestProducerStatic.UpdateOBDReaderRequests();
						if ((App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit || App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit) && !SharedSettings.Current.CANOptimizationWarningShowed && !SharedSettings.Current.CANOptimizeRequests && SharedSettings.Current.FreePeriodGoodConnections > 1 && !(SharedSettings.Current.SelectedBrand == "BYD"))
						{
							SharedSettings.Current.CANOptimizationWarningShowed = true;
							await MainThread.InvokeOnMainThreadAsync(async () =>
							{
								if (await DisplayAlertAsync(Translate.GetString("main_CANOptimizationTitle"), Translate.GetString("main_CANOptimizationText"), Translate.GetString("common_Yes"), Translate.GetString("common_No")))
								{
									SharedSettings.Current.CANOptimizeRequests = true;
									SharedSettings.Current.CANOptimizeMode22 = true;
								}
							});
						}
						if (SharedSettings.Current.UseRPMFix && !SharedSettings.Current.RPMFixWarningShowed)
						{
							SharedSettings.Current.RPMFixWarningShowed = true;
							await MainThread.InvokeOnMainThreadAsync(async () =>
							{
								try
								{
									await DisplayAlert(Translate.GetString("main_RPMFixWarning_Title"), Translate.GetString("main_RPMFixWarning_Text"), "OK");
								}
								catch
								{
								}
							});
						}
					}
				}
				else
				{
					App.OBDReader.Start("MainPage->StartConnection/InitECUFailed");
				}
				HideActivityFrame();
			}
			HideActivityFrame();
			if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToELM && !App.OBDReader.DisconnectRequested && InitECU)
			{
				try
				{
					await DisplayAlert(Translate.GetString("main_ConnectionTroubleshootingTitle"), Translate.GetString("main_ConnectionTroubleshootingTextNoECU"), "OK", Translate.GetString("common_Cancel"));
					App.OBDReader.Start("MainPage->StartConnection/InitECUFailed");
				}
				catch
				{
				}
			}
			if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected && !App.OBDReader.DisconnectRequested)
			{
				try
				{
					string text2 = Translate.GetString("main_ConnectionTroubleshootingTextNoELM");
					if (OperatingSystem.IsIOS())
					{
						if (SharedSettings.Current.ConnectionType == ConnectionTypes.WiFi && PlatformHelper.IsPlatformVersionNewerOrEqual(14, 0))
						{
							text2 = string.Format(Translate.GetString("main_ios14Warning"), DeviceInfo.VersionString) + "\n" + Translate.GetString("main_ios14WarningWiFi") + "\n" + text2;
						}
						else if ((SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE || SharedSettings.Current.ConnectionType == ConnectionTypes.MFI_OBDLinkMXPlus) && PlatformHelper.IsPlatformVersionNewerOrEqual(13, 0))
						{
							text2 = string.Format(Translate.GetString("main_ios14Warning"), DeviceInfo.VersionString) + "\n" + Translate.GetString("main_ios14WarningBluetooth") + "\n" + text2;
						}
					}
					if (!(await DisplayAlert(Translate.GetString("main_ConnectionTroubleshootingTitle"), text2, "OK", Translate.GetString("settingsAdapter_WiFiTroubleshooting"))))
					{
						try
						{
							if (SharedSettings.Current.ConnectionType != ConnectionTypes.WiFi)
							{
								await Launcher.OpenAsync("https://www.carscanner.info/bluetooth-troubleshooting/");
							}
							else
							{
								await Launcher.OpenAsync("https://www.carscanner.info/ios-wifi-troubleshooting/");
							}
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
				BluetoothHelper.TurnOffBluetoothIfNeedTo();
			}
			if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU && SharedSettings.Current.UseDefaultInit && (SharedSettings.Current.SelectedBrand == "Nissan" || SharedSettings.Current.SelectedBrand == "Infiniti") && (App.OBDReader.CurrentProtocolNumber == 3 || App.OBDReader.CurrentProtocolNumber == 4 || App.OBDReader.CurrentProtocolNumber == 5) && Enumerable.Count(App.OBDReader.CurrentCarData.LiveDataPIDs, (PID pID) => pID.IsAvailable && pID is IPIDFloatValue) <= 2)
			{
				try
				{
					await DisplayAlert("Nissan Consult II", Translate.GetString("main_NissanDetected"), "OK");
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			HideActivityFrame();
		}
	}

	private async Task<bool> PreConnect(bool InitECU)
	{
		LifecycleLogger.LogFire("PreConnect", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 1491);
		if (App.OBDReader.CurrentStatus != OBDDataReaderStatus.Disconnected)
		{
			return false;
		}
		try
		{
			ShowActivityFrame("Loading sensors...");
			try
			{
				await Task.Delay(100);
				await CustomPIDViewModel.LoadAllSafeAsync();
			}
			finally
			{
				HideActivityFrame();
			}
			if (!ae.a)
			{
				if (await DisplayAlert(Translate.GetString("main_VersionOutdatedTitle"), Translate.GetString("main_VersionOutdatedText"), "OK", Translate.GetString("common_Cancel")))
				{
					LabelNewVersion_Clicked(labelNewVersion, null);
				}
				return false;
			}
			string wifi_name = "";
			App.OBDReader.DisconnectRequested = false;
			LifecycleLogger.Log("OBDReader.stopwatch.Restart//MainPage.PreConnect", "PreConnect", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SimpleMainPage.xaml.cs", 1522, writeToLog: true);
			App.OBDReader.stopwatch.Restart();
			SharedSettings.Current.OptimizedRequestStuckCounter = 0;
			if (OperatingSystem.IsAndroid() && (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE || SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth) && PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0) && await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted)
			{
				await AppNavigation.GoToAsync(AppRoutes.Settings.DroidPermissionRequestPage);
				return false;
			}
			if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && string.IsNullOrEmpty(SharedSettings.Current.BTLEDeviceID))
			{
				try
				{
					await DisplayAlertAsync(Translate.GetString("main_NoBTLE_DeviceSelectedTitle"), Translate.GetString("main_NoBTLE_DeviceSelectedText"), "OK");
					if (App.GetCurrentPage() == this)
					{
						await AppNavigation.GoToAsync(AppRoutes.Selectors.BTLEDeviceSelectorPage);
					}
				}
				catch
				{
				}
				return false;
			}
			if ((SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth || SharedSettings.Current.ConnectionType == ConnectionTypes.MFI_OBDLinkMXPlus) && string.IsNullOrEmpty(SharedSettings.Current.BTDeviceID))
			{
				try
				{
					await DisplayAlertAsync(Translate.GetString("main_NoBT_DeviceSelectedTitle"), Translate.GetString("main_NoBT_DeviceSelectedText"), "OK");
					if (App.GetCurrentPage() == this)
					{
						await AppNavigation.GoToAsync(AppRoutes.Selectors.BTDeviceSelectorPage);
					}
				}
				catch
				{
				}
				return false;
			}
			if (OperatingSystem.IsIOS())
			{
				try
				{
					if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && PlatformHelper.IOSService.IsCoreBluetoothAuthorizationStatusDeniedOrRestricted())
					{
						await DisplayAlert(Translate.GetString("settings_DeviceSelector_Android12BluetoothPermissionMissing_Title"), Translate.GetString("main_NoBluetoothPermissionText"), "OK");
						PlatformHelper.IOSService.OpenSystemSettings();
						return false;
					}
				}
				catch (Exception)
				{
				}
				try
				{
					if (SharedSettings.Current.ConnectionType == ConnectionTypes.WiFi)
					{
						PlatformHelper.IOSService.LocalNetworkPermissionService_EasyWayRequest();
					}
				}
				catch (Exception)
				{
				}
			}
			if (OperatingSystem.IsAndroid())
			{
				if (SharedSettings.Current.CheckBluetoothTurnedOn && (SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth || SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE))
				{
					if (SharedSettings.Current.DroidTryTurnOnBluetooth && !PlatformHelper.CommonService.GetNewBluetooth2Manager().IsOn)
					{
						await PlatformHelper.DroidService.AndroidHelper_RequestBluetoothPowerOn();
						BluetoothHelper.BluetoothWasTurnedOnByTheApp = true;
					}
				}
				else
				{
					BluetoothHelper.BluetoothWasTurnedOnByTheApp = false;
				}
			}
			if (SharedSettings.Current.ConnectionType == ConnectionTypes.WiFi)
			{
				try
				{
					wifi_name = await CheckWiFiConnection();
				}
				catch (Exception)
				{
					wifi_name = "<unknown ssid>";
				}
				HideActivityFrame();
			}
			if (SharedSettings.Current.ForceProfileUpdateScheduled || (SharedSettings.Current.ProfileHasPids && CustomPIDViewModel.CurrentProfile.PidCollection.Count == 0))
			{
				ShowActivityFrame(ActivityFrame.PLEASE_WAIT_TEXT + "\nUpdating connection profile...");
				try
				{
					await Task.Run(() =>
					{
						w.c();
					});
				}
				finally
				{
					HideActivityFrame();
				}
			}
			ShowActivityFrame(Translate.GetString("main_ConnectingToELM"));
			if (SharedSettings.Current.ConnectionType == ConnectionTypes.WiFi)
			{
				if (string.IsNullOrEmpty(wifi_name))
				{
					if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted)
					{
						SetActivityFrameText(activityFrame.Text + "\r\n" + Translate.GetString("main_NoWiFi"));
					}
				}
				else
				{
					SetActivityFrameText(activityFrame.Text + "\r\nWiFi: " + wifi_name);
				}
				if (OperatingSystem.IsAndroid())
				{
					SetActivityFrameText(activityFrame.Text + "\r\n" + Translate.GetString("main_DroidDisableMobileData"));
				}
			}
			else if (SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth)
			{
				if (!string.IsNullOrEmpty(SharedSettings.Current.BTDeviceName))
				{
					SetActivityFrameText(activityFrame.Text + "\r\nBluetooth: " + SharedSettings.Current.BTDeviceName);
				}
			}
			else if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && !string.IsNullOrEmpty(SharedSettings.Current.BTLEDeviceName))
			{
				SetActivityFrameText(activityFrame.Text + "\r\nBluetooth LE: " + SharedSettings.Current.BTLEDeviceName);
			}
			if (InitECU && string.IsNullOrEmpty(SharedSettings.Current.ProfileUpdateAlias))
			{
				await DisplayAlertAsync(Translate.GetString("settingsRoot_ConnectionProfile"), Translate.GetString("main_SelectConnectionProfileText"), "OK");
				await AppNavigation.GoToAsync(AppRoutes.Selectors.BrandSelectorPage, new BrandSelectorPageNavigationArgs(null));
				HideActivityFrame();
				return false;
			}
			HideActivityFrame();
			return true;
		}
		finally
		{
			HideActivityFrame();
		}
	}

	private async Task<string> CheckWiFiConnection()
	{
		string wifi_name = PlatformHelper.CommonService.GetWiFiName();
		if (SharedSettings.Current.NoWiFiWarning || !SharedSettings.Current.TryConnectToLastWiFiNetwork)
		{
			return wifi_name;
		}
		if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted && string.IsNullOrEmpty(wifi_name) && string.IsNullOrEmpty(SharedSettings.Current.LastWiFiName))
		{
			if (SharedSettings.Current.NoWiFiWarning)
			{
				await DisplayAlert(Translate.GetString("main_NoWiFiWarning_Title"), Translate.GetString("main_NoWiFiWarning_Text"), "OK");
			}
		}
		else if (string.IsNullOrEmpty(wifi_name) && !string.IsNullOrEmpty(SharedSettings.Current.LastWiFiName) && SharedSettings.Current.TryConnectToLastWiFiNetwork)
		{
			ShowActivityFrame(string.Format(Translate.GetString("main_ConnectingToWiFiNetwork"), SharedSettings.Current.LastWiFiName));
			if (!(await PlatformHelper.CommonService.ConnectToNetwork(SharedSettings.Current.LastWiFiName)))
			{
				await DisplayAlert(Translate.GetString("main_NoWiFiWarning_Title"), Translate.GetString("main_NoWiFiWarning_Text"), "OK");
			}
		}
		else if (!string.IsNullOrEmpty(SharedSettings.Current.LastWiFiName) && !string.IsNullOrEmpty(wifi_name) && wifi_name != "<unknown ssid>" && SharedSettings.Current.LastWiFiName != wifi_name)
		{
			if (await DisplayAlert(Translate.GetString("common_WARNING"), string.Format(Translate.GetString("main_ChangeWiFiQuestion"), wifi_name, SharedSettings.Current.LastWiFiName), Translate.GetString("main_ChangeWiFiYes"), Translate.GetString("main_ChangeWiFiNo")))
			{
				ShowActivityFrame(string.Format(Translate.GetString("main_ConnectingToWiFiNetwork"), SharedSettings.Current.LastWiFiName));
				await PlatformHelper.CommonService.ConnectToNetwork(SharedSettings.Current.LastWiFiName);
				wifi_name = PlatformHelper.CommonService.GetWiFiName();
			}
		}
		else if (!string.IsNullOrEmpty(wifi_name) && wifi_name != "<unknown ssid>" && string.IsNullOrEmpty(SharedSettings.Current.LastWiFiName) && !wifi_name.Contains("obd", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("vlink", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("vgate", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("v-link", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("konnwei", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("nexpeak", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("scantool", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("elm", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("viecar", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("carly", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("obdclick", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("kiwi", StringComparison.InvariantCultureIgnoreCase) && !wifi_name.Contains("ancel", StringComparison.InvariantCultureIgnoreCase) && await DisplayAlert(Translate.GetString("common_WARNING"), string.Format(Translate.GetString("main_WrongNetwork"), wifi_name, SharedSettings.Current.LastWiFiName), Translate.GetString("main_Yes"), Translate.GetString("main_No")))
		{
			ShowActivityFrame(string.Format(Translate.GetString("main_ConnectingToWiFiNetwork"), SharedSettings.Current.LastWiFiName));
			await PlatformHelper.CommonService.ConnectToNetwork("WiFi_OBDII");
			wifi_name = PlatformHelper.CommonService.GetWiFiName();
		}
		return wifi_name;
	}

	private void Initprogress_ProgressChanged(object sender, string e)
	{
		SetActivityFrameText(e);
	}

	private void page_Loaded(object sender, EventArgs e)
	{
		if (_resourcesFreed || pageLoaded)
		{
			return;
		}
		pageLoaded = true;
		if (_autoDashboardPending && _autoStartupFlowCompleted)
		{
			TryOpenDashboardOnLaunchAsync();
		}
		if (!SharedSettings.Current.AdsProductPurchased)
		{
			if (OperatingSystem.IsIOS())
			{
				PlatformHelper.IOSService.InitAds();
			}
			PlatformHelper.CommonService.DisplayUMPConsentRequest();
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("RootGrid")]
	[MemberNotNull("ECUPicker")]
	[MemberNotNull("labelNewVersion")]
	[MemberNotNull("ButtonGrid")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("StatusSectionGrid")]
	[MemberNotNull("PortraitLayout")]
	[MemberNotNull("PortraitConnectButtonsGrid")]
	[MemberNotNull("btnConnectPortrait")]
	[MemberNotNull("LandscapeLayout")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		OBDReaderConnectedToECUStatusToTrue value = new OBDReaderConnectedToECUStatusToTrue();
		OBDReaderDisconnectedStatusToTrue value2 = new OBDReaderDisconnectedStatusToTrue();
		OBDReaderStatusConnectingToELMToTrueConverter value3 = new OBDReaderStatusConnectingToELMToTrueConverter();
		OBDReaderStatusConnectedToELMToTrueConverter value4 = new OBDReaderStatusConnectedToELMToTrueConverter();
		OBDReaderStatusConnectingToECUToTrueConverter value5 = new OBDReaderStatusConnectingToECUToTrueConverter();
		OBDReaderStatusConnectedToECUToTrueConverter value6 = new OBDReaderStatusConnectedToECUToTrueConverter();
		OBDReaderStatusDisconnectedFromECUToTrueConverter value7 = new OBDReaderStatusDisconnectedFromECUToTrueConverter();
		OBDReaderDisconnectedStatusToFalse value8 = new OBDReaderDisconnectedStatusToFalse();
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		RowDefinition rowDefinition = new RowDefinition();
		RowDefinition rowDefinition2 = new RowDefinition();
		RowDefinition rowDefinition3 = new RowDefinition();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		OBDDataReader oBDReader = App.OBDReader;
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		Picker picker = new Picker();
		Grid grid = new Grid();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		OBDDataReader oBDReader2 = App.OBDReader;
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Label label2 = new Label();
		BindingExtension bindingExtension6 = new BindingExtension();
		MainPageConfigurationModel instance = MainPageConfigurationModel.Instance;
		DataTemplate dataTemplate = new DataTemplate();
		Setter setter = new Setter();
		VisualState visualState = new VisualState();
		Setter setter2 = new Setter();
		VisualState visualState2 = new VisualState();
		VisualStateGroup visualStateGroup = new VisualStateGroup();
		UniformGridLayout uniformGridLayout = new UniformGridLayout();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		OBDDataReader oBDReader3 = App.OBDReader;
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label3 = new Label();
		BindingExtension bindingExtension8 = new BindingExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		Label label4 = new Label();
		BindingExtension bindingExtension10 = new BindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		Label label5 = new Label();
		BindingExtension bindingExtension12 = new BindingExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		Label label6 = new Label();
		BindingExtension bindingExtension15 = new BindingExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label7 = new Label();
		BindingExtension bindingExtension17 = new BindingExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		Label label8 = new Label();
		BindingExtension bindingExtension20 = new BindingExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label9 = new Label();
		BindingExtension bindingExtension22 = new BindingExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		Label label10 = new Label();
		Grid grid2 = new Grid();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		ActivityFrame activityFrame = new ActivityFrame();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		OBDDataReader oBDReader4 = App.OBDReader;
		Setter setter3 = new Setter();
		Setter setter4 = new Setter();
		VisualState visualState3 = new VisualState();
		Setter setter5 = new Setter();
		Setter setter6 = new Setter();
		VisualState visualState4 = new VisualState();
		VisualStateGroup visualStateGroup2 = new VisualStateGroup();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Label label11 = new Label();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		Label label12 = new Label();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		Label label13 = new Label();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		Label label14 = new Label();
		Grid grid3 = new Grid();
		TranslateExtension translateExtension10 = new TranslateExtension();
		Label label15 = new Label();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		TranslateExtension translateExtension11 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		Label label16 = new Label();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
		Label label17 = new Label();
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		TranslateExtension translateExtension13 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension9 = new AppThemeBindingExtension();
		Label label18 = new Label();
		Grid grid4 = new Grid();
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		TranslateExtension translateExtension14 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension15 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		Grid grid5 = new Grid();
		TranslateExtension translateExtension16 = new TranslateExtension();
		OBDDataReader oBDReader5 = App.OBDReader;
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		TranslateExtension translateExtension17 = new TranslateExtension();
		Label label19 = new Label();
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		TranslateExtension translateExtension18 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension10 = new AppThemeBindingExtension();
		Label label20 = new Label();
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		TranslateExtension translateExtension19 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension11 = new AppThemeBindingExtension();
		Label label21 = new Label();
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		TranslateExtension translateExtension20 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension12 = new AppThemeBindingExtension();
		Label label22 = new Label();
		Grid grid6 = new Grid();
		TranslateExtension translateExtension21 = new TranslateExtension();
		Label label23 = new Label();
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension();
		BindingExtension bindingExtension36 = new BindingExtension();
		TranslateExtension translateExtension22 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension13 = new AppThemeBindingExtension();
		Label label24 = new Label();
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		TranslateExtension translateExtension23 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension14 = new AppThemeBindingExtension();
		Label label25 = new Label();
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension();
		BindingExtension bindingExtension38 = new BindingExtension();
		TranslateExtension translateExtension24 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension15 = new AppThemeBindingExtension();
		Label label26 = new Label();
		Grid grid7 = new Grid();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		TranslateExtension translateExtension25 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		TranslateExtension translateExtension26 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension();
		SettingsButton settingsButton5 = new SettingsButton();
		Grid grid8 = new Grid();
		TranslateExtension translateExtension27 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension();
		BindingExtension bindingExtension40 = new BindingExtension();
		StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension();
		SettingsButton settingsButton6 = new SettingsButton();
		Grid grid9 = new Grid();
		Grid grid10 = new Grid();
		Grid grid11 = new Grid();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid12 = new Grid();
		SimpleMainPage simpleMainPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(simpleMainPage = this) ?? new NameScope());
		NameScope.SetNameScope(simpleMainPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)simpleMainPage);
		if (simpleMainPage.StyleId == null)
		{
			simpleMainPage.StyleId = "page";
		}
		grid12.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("RootGrid", (object)grid12);
		if (grid12.StyleId == null)
		{
			grid12.StyleId = "RootGrid";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		picker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ECUPicker", (object)picker);
		if (picker.StyleId == null)
		{
			picker.StyleId = "ECUPicker";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelNewVersion", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "labelNewVersion";
		}
		tapGestureRecognizer.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		uniformGridLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ButtonGrid", (object)uniformGridLayout);
		if (uniformGridLayout.StyleId == null)
		{
			uniformGridLayout.StyleId = "ButtonGrid";
		}
		NameScope nameScope2;
		((INameScope)(nameScope2 = new NameScope())).RegisterName("OrientationStates", (object)visualStateGroup);
		((INameScope)nameScope2).RegisterName("Portrait", (object)visualState);
		((INameScope)nameScope2).RegisterName("Landscape", (object)visualState2);
		grid2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		label9.transientNamescope = nameScope;
		label10.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		grid11.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("StatusSectionGrid", (object)grid11);
		if (grid11.StyleId == null)
		{
			grid11.StyleId = "StatusSectionGrid";
		}
		NameScope nameScope3;
		((INameScope)(nameScope3 = new NameScope())).RegisterName("OrientationStates", (object)visualStateGroup2);
		((INameScope)nameScope3).RegisterName("Portrait", (object)visualState3);
		((INameScope)nameScope3).RegisterName("Landscape", (object)visualState4);
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("PortraitLayout", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "PortraitLayout";
		}
		grid3.transientNamescope = nameScope;
		label11.transientNamescope = nameScope;
		label12.transientNamescope = nameScope;
		label13.transientNamescope = nameScope;
		label14.transientNamescope = nameScope;
		grid4.transientNamescope = nameScope;
		label15.transientNamescope = nameScope;
		label16.transientNamescope = nameScope;
		label17.transientNamescope = nameScope;
		label18.transientNamescope = nameScope;
		grid5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("PortraitConnectButtonsGrid", (object)grid5);
		if (grid5.StyleId == null)
		{
			grid5.StyleId = "PortraitConnectButtonsGrid";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnConnectPortrait", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnConnectPortrait";
		}
		settingsButton2.transientNamescope = nameScope;
		settingsButton3.transientNamescope = nameScope;
		grid10.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("LandscapeLayout", (object)grid10);
		if (grid10.StyleId == null)
		{
			grid10.StyleId = "LandscapeLayout";
		}
		verticalStackLayout3.transientNamescope = nameScope;
		grid6.transientNamescope = nameScope;
		label19.transientNamescope = nameScope;
		label20.transientNamescope = nameScope;
		label21.transientNamescope = nameScope;
		label22.transientNamescope = nameScope;
		grid7.transientNamescope = nameScope;
		label23.transientNamescope = nameScope;
		label24.transientNamescope = nameScope;
		label25.transientNamescope = nameScope;
		label26.transientNamescope = nameScope;
		grid9.transientNamescope = nameScope;
		grid8.transientNamescope = nameScope;
		settingsButton4.transientNamescope = nameScope;
		settingsButton5.transientNamescope = nameScope;
		settingsButton6.transientNamescope = nameScope;
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		page = simpleMainPage;
		RootGrid = grid12;
		ECUPicker = picker;
		labelNewVersion = label;
		ButtonGrid = uniformGridLayout;
		this.activityFrame = activityFrame;
		StatusSectionGrid = grid11;
		PortraitLayout = verticalStackLayout2;
		PortraitConnectButtonsGrid = grid5;
		btnConnectPortrait = settingsButton;
		LandscapeLayout = grid10;
		ad = complexAdViewV;
		simpleMainPage.Resources = resourceDictionary;
		resourceDictionary.Add("OBDReaderConnectedToECUStatusToTrue", value);
		resourceDictionary.Add("OBDReaderDisconnectedStatusToTrue", value2);
		resourceDictionary.Add("OBDReaderStatusConnectingToELMToTrueConverter", value3);
		resourceDictionary.Add("OBDReaderStatusConnectedToELMToTrueConverter", value4);
		resourceDictionary.Add("OBDReaderStatusConnectingToECUToTrueConverter", value5);
		resourceDictionary.Add("OBDReaderStatusConnectedToECUToTrueConverter", value6);
		resourceDictionary.Add("OBDReaderStatusDisconnectedFromECUToTrueConverter", value7);
		resourceDictionary.Add("OBDReaderDisconnectedStatusToFalse", value8);
		simpleMainPage.SetValue(Page.TitleProperty, "Car Scanner");
		simpleMainPage.SetValue(AutoAdjustableContentPage.BaseContentPaddingProperty, new Thickness(0.0));
		simpleMainPage.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		simpleMainPage.Loaded += simpleMainPage.page_Loaded;
		simpleMainPage.Resources = resourceDictionary;
		grid12.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("Container"));
		rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Star);
		((DefinitionCollection<RowDefinition>)grid12.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
		rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid12.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
		rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid12.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
		scrollView.SetValue(Grid.RowProperty, 0);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0));
		verticalStackLayout.SetValue(StackBase.SpacingProperty, 12.0);
		grid.SetValue(View.MarginProperty, new Thickness(0.0));
		grid.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0));
		staticResourceExtension.Key = "LightNavBarBackground";
		StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension
		{
			Key = "LightNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 6];
		array[0] = appThemeBindingExtension;
		array[1] = grid;
		array[2] = verticalStackLayout;
		array[3] = scrollView;
		array[4] = grid12;
		array[5] = simpleMainPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 21)));
		object light = staticResourceExtension64.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Light = light;
		staticResourceExtension2.Key = "DarkNavBarBackground";
		StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension
		{
			Key = "DarkNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 6];
		array2[0] = appThemeBindingExtension;
		array2[1] = grid;
		array2[2] = verticalStackLayout;
		array2[3] = scrollView;
		array2[4] = grid12;
		array2[5] = simpleMainPage;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 21)));
		object dark = staticResourceExtension65.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 21)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		grid.SetBinding(VisualElement.BackgroundProperty, binding);
		picker.SetValue(Picker.TitleProperty, "Выберите ЭБУ по умолчанию");
		staticResourceExtension3.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = picker;
		array3[1] = grid;
		array3[2] = verticalStackLayout;
		array3[3] = scrollView;
		array3[4] = grid12;
		array3[5] = simpleMainPage;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, View.MarginProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(55, 25)));
		object obj4 = staticResourceExtension66.ProvideValue(xamlServiceProvider4);
		picker.SetValue(View.MarginProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(Thickness)obj4) : obj4);
		picker.SetValue(BindableObject.BindingContextProperty, oBDReader);
		staticResourceExtension4.Key = "SmallFontSize";
		StaticResourceExtension staticResourceExtension67 = new StaticResourceExtension
		{
			Key = "SmallFontSize"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = picker;
		array4[1] = grid;
		array4[2] = verticalStackLayout;
		array4[3] = scrollView;
		array4[4] = grid12;
		array4[5] = simpleMainPage;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, Picker.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 25)));
		object obj6 = staticResourceExtension67.ProvideValue(xamlServiceProvider5);
		picker.SetValue(Picker.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "ECUSelectorVisible";
		bindingExtension.TypedBinding = new TypedBinding<OBDDataReader, bool>((OBDDataReader P_0) => (P_0 != null) ? (P_0.ECUSelectorVisible, true) : default((bool, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "ECUSelectorVisible")
		});
		bindingExtension.TypedBinding.Mode = bindingExtension.Mode;
		bindingExtension.TypedBinding.Converter = bindingExtension.Converter;
		bindingExtension.TypedBinding.ConverterParameter = bindingExtension.ConverterParameter;
		bindingExtension.TypedBinding.StringFormat = bindingExtension.StringFormat;
		bindingExtension.TypedBinding.Source = bindingExtension.Source;
		bindingExtension.TypedBinding.UpdateSourceEventName = bindingExtension.UpdateSourceEventName;
		bindingExtension.TypedBinding.FallbackValue = bindingExtension.FallbackValue;
		bindingExtension.TypedBinding.TargetNullValue = bindingExtension.TargetNullValue;
		BindingBase typedBinding = bindingExtension.TypedBinding;
		picker.SetBinding(VisualElement.IsVisibleProperty, typedBinding);
		bindingExtension2.Path = "FriendlyName";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider6.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver, typeof(SimpleMainPage).Assembly));
		BindingBase itemDisplayBinding = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider6);
		picker.ItemDisplayBinding = itemDisplayBinding;
		bindingExtension3.Path = "ECUHeaders";
		bindingExtension3.TypedBinding = new TypedBinding<OBDDataReader, ObservableCollection<ECUHeader>>((OBDDataReader P_0) => (P_0 != null) ? (P_0.ECUHeaders, true) : default((ObservableCollection<ECUHeader>, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "ECUHeaders")
		});
		bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
		bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
		bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
		bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
		bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
		bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
		bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
		bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
		BindingBase typedBinding2 = bindingExtension3.TypedBinding;
		picker.SetBinding(Picker.ItemsSourceProperty, typedBinding2);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "SelectedECU";
		bindingExtension4.TypedBinding = new TypedBinding<OBDDataReader, int>((OBDDataReader P_0) => (P_0 != null) ? (P_0.SelectedECU, true) : default((int, bool)), (OBDDataReader P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SelectedECU = P_1;
			}
		}, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "SelectedECU")
		});
		bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
		bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
		bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
		bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
		bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
		bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
		bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
		bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
		BindingBase typedBinding3 = bindingExtension4.TypedBinding;
		picker.SetBinding(Picker.SelectedIndexProperty, typedBinding3);
		staticResourceExtension5.Key = "DefaultPickerStyle";
		StaticResourceExtension staticResourceExtension68 = new StaticResourceExtension
		{
			Key = "DefaultPickerStyle"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = picker;
		array5[1] = grid;
		array5[2] = verticalStackLayout;
		array5[3] = scrollView;
		array5[4] = grid12;
		array5[5] = simpleMainPage;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 25)));
		object obj8 = staticResourceExtension68.ProvideValue(xamlServiceProvider7);
		picker.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		grid.Children.Add(picker);
		verticalStackLayout.Children.Add(grid);
		staticResourceExtension6.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension69 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = label;
		array6[1] = verticalStackLayout;
		array6[2] = scrollView;
		array6[3] = grid12;
		array6[4] = simpleMainPage;
		object obj9;
		xamlServiceProvider8.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array6, Label.PaddingProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(69, 21)));
		object obj10 = staticResourceExtension69.ProvideValue(xamlServiceProvider8);
		label.SetValue(Label.PaddingProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(Thickness)obj10) : obj10);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension7.Key = "SecondaryLabelStyle";
		StaticResourceExtension staticResourceExtension70 = new StaticResourceExtension
		{
			Key = "SecondaryLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = label;
		array7[1] = verticalStackLayout;
		array7[2] = scrollView;
		array7[3] = grid12;
		array7[4] = simpleMainPage;
		object obj11;
		xamlServiceProvider9.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(73, 21)));
		object obj12 = staticResourceExtension70.ProvideValue(xamlServiceProvider9);
		label.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension.Text = "main_NewVersionAvailable";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		staticResourceExtension8.Key = "DarkSuccess";
		StaticResourceExtension staticResourceExtension71 = new StaticResourceExtension
		{
			Key = "DarkSuccess"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 6];
		array8[0] = appThemeBindingExtension2;
		array8[1] = label;
		array8[2] = verticalStackLayout;
		array8[3] = scrollView;
		array8[4] = grid12;
		array8[5] = simpleMainPage;
		object obj13;
		xamlServiceProvider10.Add(typeFromHandle9, obj13 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 21)));
		object dark2 = staticResourceExtension71.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension9.Key = "LightSuccess";
		StaticResourceExtension staticResourceExtension72 = new StaticResourceExtension
		{
			Key = "LightSuccess"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = appThemeBindingExtension2;
		array9[1] = label;
		array9[2] = verticalStackLayout;
		array9[3] = scrollView;
		array9[4] = grid12;
		array9[5] = simpleMainPage;
		object obj14;
		xamlServiceProvider11.Add(typeFromHandle10, obj14 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 21)));
		object light2 = staticResourceExtension72.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 21)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider12);
		label.SetBinding(Label.TextColorProperty, binding3);
		label.SetValue(Label.TextDecorationsProperty, TextDecorations.Underline);
		tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
		tapGestureRecognizer.Tapped += simpleMainPage.LabelNewVersion_Clicked;
		label.GestureRecognizers.Add(tapGestureRecognizer);
		verticalStackLayout.Children.Add(label);
		staticResourceExtension10.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension73 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = label2;
		array10[1] = verticalStackLayout;
		array10[2] = scrollView;
		array10[3] = grid12;
		array10[4] = simpleMainPage;
		object obj15;
		xamlServiceProvider13.Add(typeFromHandle11, obj15 = new SimpleValueTargetProvider(array10, Label.PaddingProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(84, 21)));
		object obj16 = staticResourceExtension73.ProvideValue(xamlServiceProvider13);
		label2.SetValue(Label.PaddingProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? ((object)(Thickness)obj16) : obj16);
		label2.SetValue(BindableObject.BindingContextProperty, oBDReader2);
		bindingExtension5.Path = "BadELM";
		bindingExtension5.TypedBinding = new TypedBinding<OBDDataReader, bool>((OBDDataReader P_0) => (P_0 != null) ? (P_0.BadELM, true) : default((bool, bool)), (OBDDataReader P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BadELM = P_1;
			}
		}, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "BadELM")
		});
		bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
		bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
		bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
		bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
		bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
		bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
		bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
		bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
		BindingBase typedBinding4 = bindingExtension5.TypedBinding;
		label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
		staticResourceExtension11.Key = "SecondaryLabelStyle";
		StaticResourceExtension staticResourceExtension74 = new StaticResourceExtension
		{
			Key = "SecondaryLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = label2;
		array11[1] = verticalStackLayout;
		array11[2] = scrollView;
		array11[3] = grid12;
		array11[4] = simpleMainPage;
		object obj17;
		xamlServiceProvider14.Add(typeFromHandle12, obj17 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 21)));
		object obj18 = staticResourceExtension74.ProvideValue(xamlServiceProvider14);
		label2.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension2.Text = "main_BadELM";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding4);
		staticResourceExtension12.Key = "DarkError";
		StaticResourceExtension staticResourceExtension75 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 6];
		array12[0] = appThemeBindingExtension3;
		array12[1] = label2;
		array12[2] = verticalStackLayout;
		array12[3] = scrollView;
		array12[4] = grid12;
		array12[5] = simpleMainPage;
		object obj19;
		xamlServiceProvider15.Add(typeFromHandle13, obj19 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 21)));
		object dark3 = staticResourceExtension75.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension13.Key = "LightError";
		StaticResourceExtension staticResourceExtension76 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 6];
		array13[0] = appThemeBindingExtension3;
		array13[1] = label2;
		array13[2] = verticalStackLayout;
		array13[3] = scrollView;
		array13[4] = grid12;
		array13[5] = simpleMainPage;
		object obj20;
		xamlServiceProvider16.Add(typeFromHandle14, obj20 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 21)));
		object light3 = staticResourceExtension76.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		xamlServiceProvider17.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 21)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider17);
		label2.SetBinding(Label.TextColorProperty, binding5);
		verticalStackLayout.Children.Add(label2);
		uniformGridLayout.SetValue(View.MarginProperty, new Thickness(5.0, 0.0));
		bindingExtension6.Path = "Configuration";
		bindingExtension6.TypedBinding = new TypedBinding<MainPageConfigurationModel, ObservableCollection<MainPageConfigurationProxyItem>>((MainPageConfigurationModel P_0) => (P_0 != null) ? (P_0.Configuration, true) : default((ObservableCollection<MainPageConfigurationProxyItem>, bool)), (MainPageConfigurationModel P_0, ObservableCollection<MainPageConfigurationProxyItem> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Configuration = P_1;
			}
		}, new Tuple<Func<MainPageConfigurationModel, object>, string>[1]
		{
			new Tuple<Func<MainPageConfigurationModel, object>, string>((MainPageConfigurationModel P_0) => P_0, "Configuration")
		});
		bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
		bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
		bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
		bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
		bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
		bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
		bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
		bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
		BindingBase typedBinding5 = bindingExtension6.TypedBinding;
		uniformGridLayout.SetBinding(BindableLayout.ItemsSourceProperty, typedBinding5);
		uniformGridLayout.SetValue(BindableObject.BindingContextProperty, instance);
		uniformGridLayout.SetValue(UniformGridLayout.ColumnsProperty, 3);
		uniformGridLayout.SetValue(UniformGridLayout.HorizontalSpacingProperty, 5.0);
		uniformGridLayout.SetValue(UniformGridLayout.VerticalSpacingProperty, 15.0);
		NameScope _scope0 = nameScope;
		NameScope _scope1 = nameScope;
		NameScope _scope2 = nameScope;
		NameScope _scope3 = nameScope;
		NameScope _scope4 = nameScope;
		NameScope _scope5 = nameScope;
		NameScope _scope6 = nameScope;
		NameScope _scope7 = nameScope;
		NameScope _scope8 = nameScope;
		NameScope _scope9 = nameScope;
		NameScope _scope10 = nameScope;
		NameScope _scope11 = nameScope;
		NameScope _scope12 = nameScope;
		NameScope _scope13 = nameScope;
		NameScope _scope14 = nameScope;
		NameScope _scope15 = nameScope;
		NameScope _scope16 = nameScope;
		NameScope _scope17 = nameScope;
		NameScope _scope18 = nameScope;
		NameScope _scope19 = nameScope;
		NameScope _scope20 = nameScope;
		NameScope _scope21 = nameScope;
		NameScope _scope22 = nameScope;
		NameScope _scope23 = nameScope;
		NameScope _scope24 = nameScope;
		NameScope _scope25 = nameScope;
		NameScope _scope26 = nameScope;
		NameScope _scope27 = nameScope;
		NameScope _scope28 = nameScope;
		NameScope _scope29 = nameScope;
		NameScope _scope30 = nameScope;
		NameScope _scope31 = nameScope;
		NameScope _scope32 = nameScope;
		NameScope _scope33 = nameScope;
		NameScope _scope34 = nameScope;
		NameScope _scope35 = nameScope;
		NameScope _scope36 = nameScope;
		NameScope _scope37 = nameScope;
		NameScope _scope38 = nameScope;
		NameScope _scope39 = nameScope;
		NameScope _scope40 = nameScope;
		NameScope _scope41 = nameScope;
		NameScope _scope42 = nameScope;
		NameScope _scope43 = nameScope;
		NameScope _scope44 = nameScope;
		NameScope _scope45 = nameScope;
		NameScope _scope46 = nameScope;
		NameScope _scope47 = nameScope;
		NameScope _scope48 = nameScope;
		NameScope _scope49 = nameScope;
		NameScope _scope50 = nameScope;
		NameScope _scope51 = nameScope;
		NameScope _scope52 = nameScope;
		NameScope _scope53 = nameScope;
		NameScope _scope54 = nameScope;
		NameScope _scope55 = nameScope;
		NameScope _scope56 = nameScope;
		NameScope _scope57 = nameScope;
		NameScope _scope58 = nameScope;
		NameScope _scope59 = nameScope;
		NameScope _scope60 = nameScope;
		NameScope _scope61 = nameScope;
		NameScope _scope62 = nameScope;
		NameScope _scope63 = nameScope;
		NameScope _scope64 = nameScope;
		NameScope _scope65 = nameScope;
		NameScope _scope66 = nameScope;
		NameScope _scope67 = nameScope;
		NameScope _scope68 = nameScope;
		NameScope _scope69 = nameScope;
		NameScope _scope70 = nameScope;
		NameScope _scope71 = nameScope;
		NameScope _scope72 = nameScope;
		NameScope _scope73 = nameScope;
		NameScope _scope74 = nameScope;
		NameScope _scope75 = nameScope;
		NameScope _scope76 = nameScope;
		NameScope _scope77 = nameScope;
		NameScope _scope78 = nameScope;
		NameScope _scope79 = nameScope;
		NameScope _scope80 = nameScope;
		NameScope _scope81 = nameScope;
		NameScope _scope82 = nameScope;
		NameScope _scope83 = nameScope;
		NameScope _scope84 = nameScope;
		NameScope _scope85 = nameScope;
		NameScope _scope86 = nameScope;
		NameScope _scope87 = nameScope;
		NameScope _scope88 = nameScope;
		NameScope _scope89 = nameScope;
		NameScope _scope90 = nameScope;
		NameScope _scope91 = nameScope;
		NameScope _scope92 = nameScope;
		NameScope _scope93 = nameScope;
		NameScope _scope94 = nameScope;
		NameScope _scope95 = nameScope;
		NameScope _scope96 = nameScope;
		NameScope _scope97 = nameScope;
		NameScope _scope98 = nameScope;
		NameScope _scope99 = nameScope;
		NameScope _scope100 = nameScope;
		NameScope _scope101 = nameScope;
		NameScope _scope102 = nameScope;
		NameScope _scope103 = nameScope;
		NameScope _scope104 = nameScope;
		NameScope _scope105 = nameScope;
		NameScope _scope106 = nameScope;
		NameScope _scope107 = nameScope;
		NameScope _scope108 = nameScope;
		NameScope _scope109 = nameScope;
		NameScope _scope110 = nameScope;
		NameScope _scope111 = nameScope;
		NameScope _scope112 = nameScope;
		NameScope _scope113 = nameScope;
		NameScope _scope114 = nameScope;
		NameScope _scope115 = nameScope2;
		NameScope _scope116 = nameScope2;
		NameScope _scope117 = nameScope2;
		NameScope _scope118 = nameScope2;
		NameScope _scope119 = nameScope2;
		NameScope _scope120 = nameScope2;
		NameScope _scope121 = nameScope2;
		NameScope _scope122 = nameScope2;
		NameScope _scope123 = nameScope2;
		NameScope _scope124 = nameScope2;
		NameScope _scope125 = nameScope2;
		NameScope _scope126 = nameScope2;
		NameScope _scope127 = nameScope;
		NameScope _scope128 = nameScope;
		NameScope _scope129 = nameScope;
		NameScope _scope130 = nameScope;
		NameScope _scope131 = nameScope;
		NameScope _scope132 = nameScope;
		NameScope _scope133 = nameScope;
		NameScope _scope134 = nameScope;
		NameScope _scope135 = nameScope;
		NameScope _scope136 = nameScope;
		NameScope _scope137 = nameScope;
		NameScope _scope138 = nameScope;
		NameScope _scope139 = nameScope;
		NameScope _scope140 = nameScope;
		NameScope _scope141 = nameScope;
		NameScope _scope142 = nameScope;
		NameScope _scope143 = nameScope;
		NameScope _scope144 = nameScope;
		NameScope _scope145 = nameScope;
		NameScope _scope146 = nameScope;
		NameScope _scope147 = nameScope;
		NameScope _scope148 = nameScope;
		NameScope _scope149 = nameScope;
		NameScope _scope150 = nameScope;
		NameScope _scope151 = nameScope;
		NameScope _scope152 = nameScope;
		NameScope _scope153 = nameScope;
		NameScope _scope154 = nameScope;
		NameScope _scope155 = nameScope;
		NameScope _scope156 = nameScope;
		NameScope _scope157 = nameScope;
		NameScope _scope158 = nameScope;
		NameScope _scope159 = nameScope;
		NameScope _scope160 = nameScope;
		NameScope _scope161 = nameScope;
		NameScope _scope162 = nameScope;
		NameScope _scope163 = nameScope;
		NameScope _scope164 = nameScope;
		NameScope _scope165 = nameScope;
		NameScope _scope166 = nameScope;
		NameScope _scope167 = nameScope;
		NameScope _scope168 = nameScope;
		NameScope _scope169 = nameScope;
		NameScope _scope170 = nameScope;
		NameScope _scope171 = nameScope;
		NameScope _scope172 = nameScope;
		NameScope _scope173 = nameScope;
		NameScope _scope174 = nameScope;
		NameScope _scope175 = nameScope;
		NameScope _scope176 = nameScope;
		NameScope _scope177 = nameScope;
		NameScope _scope178 = nameScope;
		NameScope _scope179 = nameScope;
		NameScope _scope180 = nameScope;
		NameScope _scope181 = nameScope;
		NameScope _scope182 = nameScope;
		NameScope _scope183 = nameScope;
		NameScope _scope184 = nameScope;
		NameScope _scope185 = nameScope;
		NameScope _scope186 = nameScope;
		NameScope _scope187 = nameScope;
		NameScope _scope188 = nameScope;
		NameScope _scope189 = nameScope;
		NameScope _scope190 = nameScope;
		NameScope _scope191 = nameScope;
		NameScope _scope192 = nameScope;
		NameScope _scope193 = nameScope;
		NameScope _scope194 = nameScope;
		NameScope _scope195 = nameScope;
		NameScope _scope196 = nameScope;
		NameScope _scope197 = nameScope;
		NameScope _scope198 = nameScope;
		NameScope _scope199 = nameScope;
		NameScope _scope200 = nameScope;
		NameScope _scope201 = nameScope;
		NameScope _scope202 = nameScope;
		NameScope _scope203 = nameScope;
		NameScope _scope204 = nameScope;
		NameScope _scope205 = nameScope;
		NameScope _scope206 = nameScope;
		NameScope _scope207 = nameScope;
		NameScope _scope208 = nameScope;
		NameScope _scope209 = nameScope;
		NameScope _scope210 = nameScope;
		NameScope _scope211 = nameScope;
		NameScope _scope212 = nameScope;
		NameScope _scope213 = nameScope;
		NameScope _scope214 = nameScope;
		NameScope _scope215 = nameScope;
		NameScope _scope216 = nameScope;
		NameScope _scope217 = nameScope;
		NameScope _scope218 = nameScope;
		NameScope _scope219 = nameScope;
		NameScope _scope220 = nameScope;
		NameScope _scope221 = nameScope;
		NameScope _scope222 = nameScope;
		NameScope _scope223 = nameScope;
		NameScope _scope224 = nameScope;
		NameScope _scope225 = nameScope;
		NameScope _scope226 = nameScope;
		NameScope _scope227 = nameScope;
		NameScope _scope228 = nameScope;
		NameScope _scope229 = nameScope;
		NameScope _scope230 = nameScope;
		NameScope _scope231 = nameScope;
		NameScope _scope232 = nameScope;
		NameScope _scope233 = nameScope;
		NameScope _scope234 = nameScope;
		NameScope _scope235 = nameScope;
		NameScope _scope236 = nameScope;
		NameScope _scope237 = nameScope;
		NameScope _scope238 = nameScope;
		NameScope _scope239 = nameScope;
		NameScope _scope240 = nameScope;
		NameScope _scope241 = nameScope;
		NameScope _scope242 = nameScope;
		NameScope _scope243 = nameScope;
		NameScope _scope244 = nameScope3;
		NameScope _scope245 = nameScope3;
		NameScope _scope246 = nameScope3;
		NameScope _scope247 = nameScope3;
		NameScope _scope248 = nameScope3;
		NameScope _scope249 = nameScope3;
		NameScope _scope250 = nameScope3;
		NameScope _scope251 = nameScope3;
		NameScope _scope252 = nameScope3;
		NameScope _scope253 = nameScope3;
		NameScope _scope254 = nameScope3;
		NameScope _scope255 = nameScope3;
		NameScope _scope256 = nameScope3;
		NameScope _scope257 = nameScope3;
		NameScope _scope258 = nameScope3;
		NameScope _scope259 = nameScope3;
		NameScope _scope260 = nameScope3;
		NameScope _scope261 = nameScope3;
		NameScope _scope262 = nameScope3;
		NameScope _scope263 = nameScope3;
		NameScope _scope264 = nameScope3;
		NameScope _scope265 = nameScope3;
		NameScope _scope266 = nameScope3;
		NameScope _scope267 = nameScope3;
		NameScope _scope268 = nameScope;
		NameScope _scope269 = nameScope;
		NameScope _scope270 = nameScope;
		NameScope _scope271 = nameScope;
		NameScope _scope272 = nameScope;
		NameScope _scope273 = nameScope;
		NameScope _scope274 = nameScope;
		NameScope _scope275 = nameScope;
		NameScope _scope276 = nameScope;
		NameScope _scope277 = nameScope;
		NameScope _scope278 = nameScope;
		NameScope _scope279 = nameScope;
		NameScope _scope280 = nameScope;
		NameScope _scope281 = nameScope;
		NameScope _scope282 = nameScope;
		NameScope _scope283 = nameScope;
		NameScope _scope284 = nameScope;
		NameScope _scope285 = nameScope;
		NameScope _scope286 = nameScope;
		NameScope _scope287 = nameScope;
		NameScope _scope288 = nameScope;
		NameScope _scope289 = nameScope;
		NameScope _scope290 = nameScope;
		NameScope _scope291 = nameScope;
		NameScope _scope292 = nameScope;
		NameScope _scope293 = nameScope;
		NameScope _scope294 = nameScope;
		NameScope _scope295 = nameScope;
		NameScope _scope296 = nameScope;
		NameScope _scope297 = nameScope;
		NameScope _scope298 = nameScope;
		NameScope _scope299 = nameScope;
		NameScope _scope300 = nameScope;
		NameScope _scope301 = nameScope;
		NameScope _scope302 = nameScope;
		NameScope _scope303 = nameScope;
		NameScope _scope304 = nameScope;
		NameScope _scope305 = nameScope;
		NameScope _scope306 = nameScope;
		NameScope _scope307 = nameScope;
		NameScope _scope308 = nameScope;
		NameScope _scope309 = nameScope;
		NameScope _scope310 = nameScope;
		NameScope _scope311 = nameScope;
		NameScope _scope312 = nameScope;
		NameScope _scope313 = nameScope;
		NameScope _scope314 = nameScope;
		NameScope _scope315 = nameScope;
		NameScope _scope316 = nameScope;
		NameScope _scope317 = nameScope;
		NameScope _scope318 = nameScope;
		NameScope _scope319 = nameScope;
		NameScope _scope320 = nameScope;
		NameScope _scope321 = nameScope;
		NameScope _scope322 = nameScope;
		NameScope _scope323 = nameScope;
		NameScope _scope324 = nameScope;
		NameScope _scope325 = nameScope;
		NameScope _scope326 = nameScope;
		NameScope _scope327 = nameScope;
		NameScope _scope328 = nameScope;
		NameScope _scope329 = nameScope;
		NameScope _scope330 = nameScope;
		NameScope _scope331 = nameScope;
		NameScope _scope332 = nameScope;
		NameScope _scope333 = nameScope;
		NameScope _scope334 = nameScope;
		NameScope _scope335 = nameScope;
		NameScope _scope336 = nameScope;
		NameScope _scope337 = nameScope;
		NameScope _scope338 = nameScope;
		NameScope _scope339 = nameScope;
		NameScope _scope340 = nameScope;
		NameScope _scope341 = nameScope;
		NameScope _scope342 = nameScope;
		NameScope _scope343 = nameScope;
		NameScope _scope344 = nameScope;
		NameScope _scope345 = nameScope;
		NameScope _scope346 = nameScope;
		NameScope _scope347 = nameScope;
		NameScope _scope348 = nameScope;
		NameScope _scope349 = nameScope;
		NameScope _scope350 = nameScope;
		NameScope _scope351 = nameScope;
		NameScope _scope352 = nameScope;
		NameScope _scope353 = nameScope;
		NameScope _scope354 = nameScope;
		NameScope _scope355 = nameScope;
		NameScope _scope356 = nameScope;
		NameScope _scope357 = nameScope;
		NameScope _scope358 = nameScope;
		NameScope _scope359 = nameScope;
		NameScope _scope360 = nameScope;
		NameScope _scope361 = nameScope;
		NameScope _scope362 = nameScope;
		NameScope _scope363 = nameScope;
		NameScope _scope364 = nameScope;
		NameScope _scope365 = nameScope;
		NameScope _scope366 = nameScope;
		NameScope _scope367 = nameScope;
		NameScope _scope368 = nameScope;
		NameScope _scope369 = nameScope;
		NameScope _scope370 = nameScope;
		NameScope _scope371 = nameScope;
		NameScope _scope372 = nameScope;
		NameScope _scope373 = nameScope;
		NameScope _scope374 = nameScope;
		NameScope _scope375 = nameScope;
		NameScope _scope376 = nameScope;
		NameScope _scope377 = nameScope;
		NameScope _scope378 = nameScope;
		NameScope _scope379 = nameScope;
		NameScope _scope380 = nameScope;
		NameScope _scope381 = nameScope;
		NameScope _scope382 = nameScope;
		NameScope _scope383 = nameScope;
		NameScope _scope384 = nameScope;
		NameScope _scope385 = nameScope;
		NameScope _scope386 = nameScope;
		NameScope _scope387 = nameScope;
		NameScope _scope388 = nameScope;
		NameScope _scope389 = nameScope;
		NameScope _scope390 = nameScope;
		NameScope _scope391 = nameScope;
		NameScope _scope392 = nameScope;
		NameScope _scope393 = nameScope;
		NameScope _scope394 = nameScope;
		NameScope _scope395 = nameScope;
		NameScope _scope396 = nameScope;
		NameScope _scope397 = nameScope;
		NameScope _scope398 = nameScope;
		NameScope _scope399 = nameScope;
		NameScope _scope400 = nameScope;
		NameScope _scope401 = nameScope;
		NameScope _scope402 = nameScope;
		NameScope _scope403 = nameScope;
		NameScope _scope404 = nameScope;
		NameScope _scope405 = nameScope;
		NameScope _scope406 = nameScope;
		NameScope _scope407 = nameScope;
		NameScope _scope408 = nameScope;
		NameScope _scope409 = nameScope;
		NameScope _scope410 = nameScope;
		NameScope _scope411 = nameScope;
		NameScope _scope412 = nameScope;
		NameScope _scope413 = nameScope;
		NameScope _scope414 = nameScope;
		NameScope _scope415 = nameScope;
		NameScope _scope416 = nameScope;
		NameScope _scope417 = nameScope;
		NameScope _scope418 = nameScope;
		NameScope _scope419 = nameScope;
		NameScope _scope420 = nameScope;
		NameScope _scope421 = nameScope;
		NameScope _scope422 = nameScope;
		NameScope _scope423 = nameScope;
		NameScope _scope424 = nameScope;
		NameScope _scope425 = nameScope;
		NameScope _scope426 = nameScope;
		NameScope _scope427 = nameScope;
		NameScope _scope428 = nameScope;
		NameScope _scope429 = nameScope;
		NameScope _scope430 = nameScope;
		NameScope _scope431 = nameScope;
		NameScope _scope432 = nameScope;
		NameScope _scope433 = nameScope;
		NameScope _scope434 = nameScope;
		NameScope _scope435 = nameScope;
		NameScope _scope436 = nameScope;
		NameScope _scope437 = nameScope;
		NameScope _scope438 = nameScope;
		NameScope _scope439 = nameScope;
		NameScope _scope440 = nameScope;
		NameScope _scope441 = nameScope;
		NameScope _scope442 = nameScope;
		NameScope _scope443 = nameScope;
		NameScope _scope444 = nameScope;
		NameScope _scope445 = nameScope;
		NameScope _scope446 = nameScope;
		NameScope _scope447 = nameScope;
		NameScope _scope448 = nameScope;
		NameScope _scope449 = nameScope;
		NameScope _scope450 = nameScope;
		NameScope _scope451 = nameScope;
		NameScope _scope452 = nameScope;
		NameScope _scope453 = nameScope;
		NameScope _scope454 = nameScope;
		NameScope _scope455 = nameScope;
		NameScope _scope456 = nameScope;
		NameScope _scope457 = nameScope;
		NameScope _scope458 = nameScope;
		NameScope _scope459 = nameScope;
		NameScope _scope460 = nameScope;
		NameScope _scope461 = nameScope;
		NameScope _scope462 = nameScope;
		NameScope _scope463 = nameScope;
		NameScope _scope464 = nameScope;
		NameScope _scope465 = nameScope;
		NameScope _scope466 = nameScope;
		NameScope _scope467 = nameScope;
		NameScope _scope468 = nameScope;
		NameScope _scope469 = nameScope;
		NameScope _scope470 = nameScope;
		NameScope _scope471 = nameScope;
		NameScope _scope472 = nameScope;
		NameScope _scope473 = nameScope;
		NameScope _scope474 = nameScope;
		NameScope _scope475 = nameScope;
		NameScope _scope476 = nameScope;
		NameScope _scope477 = nameScope;
		NameScope _scope478 = nameScope;
		NameScope _scope479 = nameScope;
		NameScope _scope480 = nameScope;
		NameScope _scope481 = nameScope;
		NameScope _scope482 = nameScope;
		NameScope _scope483 = nameScope;
		NameScope _scope484 = nameScope;
		NameScope _scope485 = nameScope;
		NameScope _scope486 = nameScope;
		NameScope _scope487 = nameScope;
		NameScope _scope488 = nameScope;
		NameScope _scope489 = nameScope;
		NameScope _scope490 = nameScope;
		NameScope _scope491 = nameScope;
		NameScope _scope492 = nameScope;
		NameScope _scope493 = nameScope;
		NameScope _scope494 = nameScope;
		NameScope _scope495 = nameScope;
		NameScope _scope496 = nameScope;
		NameScope _scope497 = nameScope;
		NameScope _scope498 = nameScope;
		NameScope _scope499 = nameScope;
		NameScope _scope500 = nameScope;
		NameScope _scope501 = nameScope;
		NameScope _scope502 = nameScope;
		NameScope _scope503 = nameScope;
		NameScope _scope504 = nameScope;
		NameScope _scope505 = nameScope;
		NameScope _scope506 = nameScope;
		NameScope _scope507 = nameScope;
		NameScope _scope508 = nameScope;
		NameScope _scope509 = nameScope;
		NameScope _scope510 = nameScope;
		NameScope _scope511 = nameScope;
		NameScope _scope512 = nameScope;
		NameScope _scope513 = nameScope;
		NameScope _scope514 = nameScope;
		NameScope _scope515 = nameScope;
		NameScope _scope516 = nameScope;
		NameScope _scope517 = nameScope;
		NameScope _scope518 = nameScope;
		NameScope _scope519 = nameScope;
		NameScope _scope520 = nameScope;
		NameScope _scope521 = nameScope;
		NameScope _scope522 = nameScope;
		NameScope _scope523 = nameScope;
		NameScope _scope524 = nameScope;
		NameScope _scope525 = nameScope;
		NameScope _scope526 = nameScope;
		NameScope _scope527 = nameScope;
		NameScope _scope528 = nameScope;
		NameScope _scope529 = nameScope;
		NameScope _scope530 = nameScope;
		NameScope _scope531 = nameScope;
		NameScope _scope532 = nameScope;
		NameScope _scope533 = nameScope;
		NameScope _scope534 = nameScope;
		NameScope _scope535 = nameScope;
		NameScope _scope536 = nameScope;
		NameScope _scope537 = nameScope;
		NameScope _scope538 = nameScope;
		NameScope _scope539 = nameScope;
		NameScope _scope540 = nameScope;
		NameScope _scope541 = nameScope;
		NameScope _scope542 = nameScope;
		NameScope _scope543 = nameScope;
		NameScope _scope544 = nameScope;
		NameScope _scope545 = nameScope;
		NameScope _scope546 = nameScope;
		NameScope _scope547 = nameScope;
		NameScope _scope548 = nameScope;
		NameScope _scope549 = nameScope;
		NameScope _scope550 = nameScope;
		NameScope _scope551 = nameScope;
		NameScope _scope552 = nameScope;
		NameScope _scope553 = nameScope;
		NameScope _scope554 = nameScope;
		NameScope _scope555 = nameScope;
		object[] array14 = new object[0 + 6];
		array14[0] = dataTemplate;
		array14[1] = uniformGridLayout;
		array14[2] = verticalStackLayout;
		array14[3] = scrollView;
		array14[4] = grid12;
		array14[5] = simpleMainPage;
		object[] parentValues = array14;
		SimpleMainPage root = simpleMainPage;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope4 = _scope0;
			NameScope nameScope5 = _scope1;
			NameScope nameScope6 = _scope2;
			NameScope nameScope7 = _scope3;
			NameScope nameScope8 = _scope4;
			NameScope nameScope9 = _scope5;
			NameScope nameScope10 = _scope6;
			NameScope nameScope11 = _scope7;
			NameScope nameScope12 = _scope8;
			NameScope nameScope13 = _scope9;
			NameScope nameScope14 = _scope10;
			NameScope nameScope15 = _scope11;
			NameScope nameScope16 = _scope12;
			NameScope nameScope17 = _scope13;
			NameScope nameScope18 = _scope14;
			NameScope nameScope19 = _scope15;
			NameScope nameScope20 = _scope16;
			NameScope nameScope21 = _scope17;
			NameScope nameScope22 = _scope18;
			NameScope nameScope23 = _scope19;
			NameScope nameScope24 = _scope20;
			NameScope nameScope25 = _scope21;
			NameScope nameScope26 = _scope22;
			NameScope nameScope27 = _scope23;
			NameScope nameScope28 = _scope24;
			NameScope nameScope29 = _scope25;
			NameScope nameScope30 = _scope26;
			NameScope nameScope31 = _scope27;
			NameScope nameScope32 = _scope28;
			NameScope nameScope33 = _scope29;
			NameScope nameScope34 = _scope30;
			NameScope nameScope35 = _scope31;
			NameScope nameScope36 = _scope32;
			NameScope nameScope37 = _scope33;
			NameScope nameScope38 = _scope34;
			NameScope nameScope39 = _scope35;
			NameScope nameScope40 = _scope36;
			NameScope nameScope41 = _scope37;
			NameScope nameScope42 = _scope38;
			NameScope nameScope43 = _scope39;
			NameScope nameScope44 = _scope40;
			NameScope nameScope45 = _scope41;
			NameScope nameScope46 = _scope42;
			NameScope nameScope47 = _scope43;
			NameScope nameScope48 = _scope44;
			NameScope nameScope49 = _scope45;
			NameScope nameScope50 = _scope46;
			NameScope nameScope51 = _scope47;
			NameScope nameScope52 = _scope48;
			NameScope nameScope53 = _scope49;
			NameScope nameScope54 = _scope50;
			NameScope nameScope55 = _scope51;
			NameScope nameScope56 = _scope52;
			NameScope nameScope57 = _scope53;
			NameScope nameScope58 = _scope54;
			NameScope nameScope59 = _scope55;
			NameScope nameScope60 = _scope56;
			NameScope nameScope61 = _scope57;
			NameScope nameScope62 = _scope58;
			NameScope nameScope63 = _scope59;
			NameScope nameScope64 = _scope60;
			NameScope nameScope65 = _scope61;
			NameScope nameScope66 = _scope62;
			NameScope nameScope67 = _scope63;
			NameScope nameScope68 = _scope64;
			NameScope nameScope69 = _scope65;
			NameScope nameScope70 = _scope66;
			NameScope nameScope71 = _scope67;
			NameScope nameScope72 = _scope68;
			NameScope nameScope73 = _scope69;
			NameScope nameScope74 = _scope70;
			NameScope nameScope75 = _scope71;
			NameScope nameScope76 = _scope72;
			NameScope nameScope77 = _scope73;
			NameScope nameScope78 = _scope74;
			NameScope nameScope79 = _scope75;
			NameScope nameScope80 = _scope76;
			NameScope nameScope81 = _scope77;
			NameScope nameScope82 = _scope78;
			NameScope nameScope83 = _scope79;
			NameScope nameScope84 = _scope80;
			NameScope nameScope85 = _scope81;
			NameScope nameScope86 = _scope82;
			NameScope nameScope87 = _scope83;
			NameScope nameScope88 = _scope84;
			NameScope nameScope89 = _scope85;
			NameScope nameScope90 = _scope86;
			NameScope nameScope91 = _scope87;
			NameScope nameScope92 = _scope88;
			NameScope nameScope93 = _scope89;
			NameScope nameScope94 = _scope90;
			NameScope nameScope95 = _scope91;
			NameScope nameScope96 = _scope92;
			NameScope nameScope97 = _scope93;
			NameScope nameScope98 = _scope94;
			NameScope nameScope99 = _scope95;
			NameScope nameScope100 = _scope96;
			NameScope nameScope101 = _scope97;
			NameScope nameScope102 = _scope98;
			NameScope nameScope103 = _scope99;
			NameScope nameScope104 = _scope100;
			NameScope nameScope105 = _scope101;
			NameScope nameScope106 = _scope102;
			NameScope nameScope107 = _scope103;
			NameScope nameScope108 = _scope104;
			NameScope nameScope109 = _scope105;
			NameScope nameScope110 = _scope106;
			NameScope nameScope111 = _scope107;
			NameScope nameScope112 = _scope108;
			NameScope nameScope113 = _scope109;
			NameScope nameScope114 = _scope110;
			NameScope nameScope115 = _scope111;
			NameScope nameScope116 = _scope112;
			NameScope nameScope117 = _scope113;
			NameScope nameScope118 = _scope114;
			NameScope nameScope119 = _scope115;
			NameScope nameScope120 = _scope116;
			NameScope nameScope121 = _scope117;
			NameScope nameScope122 = _scope118;
			NameScope nameScope123 = _scope119;
			NameScope nameScope124 = _scope120;
			NameScope nameScope125 = _scope121;
			NameScope nameScope126 = _scope122;
			NameScope nameScope127 = _scope123;
			NameScope nameScope128 = _scope124;
			NameScope nameScope129 = _scope125;
			NameScope nameScope130 = _scope126;
			NameScope nameScope131 = _scope127;
			NameScope nameScope132 = _scope128;
			NameScope nameScope133 = _scope129;
			NameScope nameScope134 = _scope130;
			NameScope nameScope135 = _scope131;
			NameScope nameScope136 = _scope132;
			NameScope nameScope137 = _scope133;
			NameScope nameScope138 = _scope134;
			NameScope nameScope139 = _scope135;
			NameScope nameScope140 = _scope136;
			NameScope nameScope141 = _scope137;
			NameScope nameScope142 = _scope138;
			NameScope nameScope143 = _scope139;
			NameScope nameScope144 = _scope140;
			NameScope nameScope145 = _scope141;
			NameScope nameScope146 = _scope142;
			NameScope nameScope147 = _scope143;
			NameScope nameScope148 = _scope144;
			NameScope nameScope149 = _scope145;
			NameScope nameScope150 = _scope146;
			NameScope nameScope151 = _scope147;
			NameScope nameScope152 = _scope148;
			NameScope nameScope153 = _scope149;
			NameScope nameScope154 = _scope150;
			NameScope nameScope155 = _scope151;
			NameScope nameScope156 = _scope152;
			NameScope nameScope157 = _scope153;
			NameScope nameScope158 = _scope154;
			NameScope nameScope159 = _scope155;
			NameScope nameScope160 = _scope156;
			NameScope nameScope161 = _scope157;
			NameScope nameScope162 = _scope158;
			NameScope nameScope163 = _scope159;
			NameScope nameScope164 = _scope160;
			NameScope nameScope165 = _scope161;
			NameScope nameScope166 = _scope162;
			NameScope nameScope167 = _scope163;
			NameScope nameScope168 = _scope164;
			NameScope nameScope169 = _scope165;
			NameScope nameScope170 = _scope166;
			NameScope nameScope171 = _scope167;
			NameScope nameScope172 = _scope168;
			NameScope nameScope173 = _scope169;
			NameScope nameScope174 = _scope170;
			NameScope nameScope175 = _scope171;
			NameScope nameScope176 = _scope172;
			NameScope nameScope177 = _scope173;
			NameScope nameScope178 = _scope174;
			NameScope nameScope179 = _scope175;
			NameScope nameScope180 = _scope176;
			NameScope nameScope181 = _scope177;
			NameScope nameScope182 = _scope178;
			NameScope nameScope183 = _scope179;
			NameScope nameScope184 = _scope180;
			NameScope nameScope185 = _scope181;
			NameScope nameScope186 = _scope182;
			NameScope nameScope187 = _scope183;
			NameScope nameScope188 = _scope184;
			NameScope nameScope189 = _scope185;
			NameScope nameScope190 = _scope186;
			NameScope nameScope191 = _scope187;
			NameScope nameScope192 = _scope188;
			NameScope nameScope193 = _scope189;
			NameScope nameScope194 = _scope190;
			NameScope nameScope195 = _scope191;
			NameScope nameScope196 = _scope192;
			NameScope nameScope197 = _scope193;
			NameScope nameScope198 = _scope194;
			NameScope nameScope199 = _scope195;
			NameScope nameScope200 = _scope196;
			NameScope nameScope201 = _scope197;
			NameScope nameScope202 = _scope198;
			NameScope nameScope203 = _scope199;
			NameScope nameScope204 = _scope200;
			NameScope nameScope205 = _scope201;
			NameScope nameScope206 = _scope202;
			NameScope nameScope207 = _scope203;
			NameScope nameScope208 = _scope204;
			NameScope nameScope209 = _scope205;
			NameScope nameScope210 = _scope206;
			NameScope nameScope211 = _scope207;
			NameScope nameScope212 = _scope208;
			NameScope nameScope213 = _scope209;
			NameScope nameScope214 = _scope210;
			NameScope nameScope215 = _scope211;
			NameScope nameScope216 = _scope212;
			NameScope nameScope217 = _scope213;
			NameScope nameScope218 = _scope214;
			NameScope nameScope219 = _scope215;
			NameScope nameScope220 = _scope216;
			NameScope nameScope221 = _scope217;
			NameScope nameScope222 = _scope218;
			NameScope nameScope223 = _scope219;
			NameScope nameScope224 = _scope220;
			NameScope nameScope225 = _scope221;
			NameScope nameScope226 = _scope222;
			NameScope nameScope227 = _scope223;
			NameScope nameScope228 = _scope224;
			NameScope nameScope229 = _scope225;
			NameScope nameScope230 = _scope226;
			NameScope nameScope231 = _scope227;
			NameScope nameScope232 = _scope228;
			NameScope nameScope233 = _scope229;
			NameScope nameScope234 = _scope230;
			NameScope nameScope235 = _scope231;
			NameScope nameScope236 = _scope232;
			NameScope nameScope237 = _scope233;
			NameScope nameScope238 = _scope234;
			NameScope nameScope239 = _scope235;
			NameScope nameScope240 = _scope236;
			NameScope nameScope241 = _scope237;
			NameScope nameScope242 = _scope238;
			NameScope nameScope243 = _scope239;
			NameScope nameScope244 = _scope240;
			NameScope nameScope245 = _scope241;
			NameScope nameScope246 = _scope242;
			NameScope nameScope247 = _scope243;
			NameScope nameScope248 = _scope244;
			NameScope nameScope249 = _scope245;
			NameScope nameScope250 = _scope246;
			NameScope nameScope251 = _scope247;
			NameScope nameScope252 = _scope248;
			NameScope nameScope253 = _scope249;
			NameScope nameScope254 = _scope250;
			NameScope nameScope255 = _scope251;
			NameScope nameScope256 = _scope252;
			NameScope nameScope257 = _scope253;
			NameScope nameScope258 = _scope254;
			NameScope nameScope259 = _scope255;
			NameScope nameScope260 = _scope256;
			NameScope nameScope261 = _scope257;
			NameScope nameScope262 = _scope258;
			NameScope nameScope263 = _scope259;
			NameScope nameScope264 = _scope260;
			NameScope nameScope265 = _scope261;
			NameScope nameScope266 = _scope262;
			NameScope nameScope267 = _scope263;
			NameScope nameScope268 = _scope264;
			NameScope nameScope269 = _scope265;
			NameScope nameScope270 = _scope266;
			NameScope nameScope271 = _scope267;
			NameScope nameScope272 = _scope268;
			NameScope nameScope273 = _scope269;
			NameScope nameScope274 = _scope270;
			NameScope nameScope275 = _scope271;
			NameScope nameScope276 = _scope272;
			NameScope nameScope277 = _scope273;
			NameScope nameScope278 = _scope274;
			NameScope nameScope279 = _scope275;
			NameScope nameScope280 = _scope276;
			NameScope nameScope281 = _scope277;
			NameScope nameScope282 = _scope278;
			NameScope nameScope283 = _scope279;
			NameScope nameScope284 = _scope280;
			NameScope nameScope285 = _scope281;
			NameScope nameScope286 = _scope282;
			NameScope nameScope287 = _scope283;
			NameScope nameScope288 = _scope284;
			NameScope nameScope289 = _scope285;
			NameScope nameScope290 = _scope286;
			NameScope nameScope291 = _scope287;
			NameScope nameScope292 = _scope288;
			NameScope nameScope293 = _scope289;
			NameScope nameScope294 = _scope290;
			NameScope nameScope295 = _scope291;
			NameScope nameScope296 = _scope292;
			NameScope nameScope297 = _scope293;
			NameScope nameScope298 = _scope294;
			NameScope nameScope299 = _scope295;
			NameScope nameScope300 = _scope296;
			NameScope nameScope301 = _scope297;
			NameScope nameScope302 = _scope298;
			NameScope nameScope303 = _scope299;
			NameScope nameScope304 = _scope300;
			NameScope nameScope305 = _scope301;
			NameScope nameScope306 = _scope302;
			NameScope nameScope307 = _scope303;
			NameScope nameScope308 = _scope304;
			NameScope nameScope309 = _scope305;
			NameScope nameScope310 = _scope306;
			NameScope nameScope311 = _scope307;
			NameScope nameScope312 = _scope308;
			NameScope nameScope313 = _scope309;
			NameScope nameScope314 = _scope310;
			NameScope nameScope315 = _scope311;
			NameScope nameScope316 = _scope312;
			NameScope nameScope317 = _scope313;
			NameScope nameScope318 = _scope314;
			NameScope nameScope319 = _scope315;
			NameScope nameScope320 = _scope316;
			NameScope nameScope321 = _scope317;
			NameScope nameScope322 = _scope318;
			NameScope nameScope323 = _scope319;
			NameScope nameScope324 = _scope320;
			NameScope nameScope325 = _scope321;
			NameScope nameScope326 = _scope322;
			NameScope nameScope327 = _scope323;
			NameScope nameScope328 = _scope324;
			NameScope nameScope329 = _scope325;
			NameScope nameScope330 = _scope326;
			NameScope nameScope331 = _scope327;
			NameScope nameScope332 = _scope328;
			NameScope nameScope333 = _scope329;
			NameScope nameScope334 = _scope330;
			NameScope nameScope335 = _scope331;
			NameScope nameScope336 = _scope332;
			NameScope nameScope337 = _scope333;
			NameScope nameScope338 = _scope334;
			NameScope nameScope339 = _scope335;
			NameScope nameScope340 = _scope336;
			NameScope nameScope341 = _scope337;
			NameScope nameScope342 = _scope338;
			NameScope nameScope343 = _scope339;
			NameScope nameScope344 = _scope340;
			NameScope nameScope345 = _scope341;
			NameScope nameScope346 = _scope342;
			NameScope nameScope347 = _scope343;
			NameScope nameScope348 = _scope344;
			NameScope nameScope349 = _scope345;
			NameScope nameScope350 = _scope346;
			NameScope nameScope351 = _scope347;
			NameScope nameScope352 = _scope348;
			NameScope nameScope353 = _scope349;
			NameScope nameScope354 = _scope350;
			NameScope nameScope355 = _scope351;
			NameScope nameScope356 = _scope352;
			NameScope nameScope357 = _scope353;
			NameScope nameScope358 = _scope354;
			NameScope nameScope359 = _scope355;
			NameScope nameScope360 = _scope356;
			NameScope nameScope361 = _scope357;
			NameScope nameScope362 = _scope358;
			NameScope nameScope363 = _scope359;
			NameScope nameScope364 = _scope360;
			NameScope nameScope365 = _scope361;
			NameScope nameScope366 = _scope362;
			NameScope nameScope367 = _scope363;
			NameScope nameScope368 = _scope364;
			NameScope nameScope369 = _scope365;
			NameScope nameScope370 = _scope366;
			NameScope nameScope371 = _scope367;
			NameScope nameScope372 = _scope368;
			NameScope nameScope373 = _scope369;
			NameScope nameScope374 = _scope370;
			NameScope nameScope375 = _scope371;
			NameScope nameScope376 = _scope372;
			NameScope nameScope377 = _scope373;
			NameScope nameScope378 = _scope374;
			NameScope nameScope379 = _scope375;
			NameScope nameScope380 = _scope376;
			NameScope nameScope381 = _scope377;
			NameScope nameScope382 = _scope378;
			NameScope nameScope383 = _scope379;
			NameScope nameScope384 = _scope380;
			NameScope nameScope385 = _scope381;
			NameScope nameScope386 = _scope382;
			NameScope nameScope387 = _scope383;
			NameScope nameScope388 = _scope384;
			NameScope nameScope389 = _scope385;
			NameScope nameScope390 = _scope386;
			NameScope nameScope391 = _scope387;
			NameScope nameScope392 = _scope388;
			NameScope nameScope393 = _scope389;
			NameScope nameScope394 = _scope390;
			NameScope nameScope395 = _scope391;
			NameScope nameScope396 = _scope392;
			NameScope nameScope397 = _scope393;
			NameScope nameScope398 = _scope394;
			NameScope nameScope399 = _scope395;
			NameScope nameScope400 = _scope396;
			NameScope nameScope401 = _scope397;
			NameScope nameScope402 = _scope398;
			NameScope nameScope403 = _scope399;
			NameScope nameScope404 = _scope400;
			NameScope nameScope405 = _scope401;
			NameScope nameScope406 = _scope402;
			NameScope nameScope407 = _scope403;
			NameScope nameScope408 = _scope404;
			NameScope nameScope409 = _scope405;
			NameScope nameScope410 = _scope406;
			NameScope nameScope411 = _scope407;
			NameScope nameScope412 = _scope408;
			NameScope nameScope413 = _scope409;
			NameScope nameScope414 = _scope410;
			NameScope nameScope415 = _scope411;
			NameScope nameScope416 = _scope412;
			NameScope nameScope417 = _scope413;
			NameScope nameScope418 = _scope414;
			NameScope nameScope419 = _scope415;
			NameScope nameScope420 = _scope416;
			NameScope nameScope421 = _scope417;
			NameScope nameScope422 = _scope418;
			NameScope nameScope423 = _scope419;
			NameScope nameScope424 = _scope420;
			NameScope nameScope425 = _scope421;
			NameScope nameScope426 = _scope422;
			NameScope nameScope427 = _scope423;
			NameScope nameScope428 = _scope424;
			NameScope nameScope429 = _scope425;
			NameScope nameScope430 = _scope426;
			NameScope nameScope431 = _scope427;
			NameScope nameScope432 = _scope428;
			NameScope nameScope433 = _scope429;
			NameScope nameScope434 = _scope430;
			NameScope nameScope435 = _scope431;
			NameScope nameScope436 = _scope432;
			NameScope nameScope437 = _scope433;
			NameScope nameScope438 = _scope434;
			NameScope nameScope439 = _scope435;
			NameScope nameScope440 = _scope436;
			NameScope nameScope441 = _scope437;
			NameScope nameScope442 = _scope438;
			NameScope nameScope443 = _scope439;
			NameScope nameScope444 = _scope440;
			NameScope nameScope445 = _scope441;
			NameScope nameScope446 = _scope442;
			NameScope nameScope447 = _scope443;
			NameScope nameScope448 = _scope444;
			NameScope nameScope449 = _scope445;
			NameScope nameScope450 = _scope446;
			NameScope nameScope451 = _scope447;
			NameScope nameScope452 = _scope448;
			NameScope nameScope453 = _scope449;
			NameScope nameScope454 = _scope450;
			NameScope nameScope455 = _scope451;
			NameScope nameScope456 = _scope452;
			NameScope nameScope457 = _scope453;
			NameScope nameScope458 = _scope454;
			NameScope nameScope459 = _scope455;
			NameScope nameScope460 = _scope456;
			NameScope nameScope461 = _scope457;
			NameScope nameScope462 = _scope458;
			NameScope nameScope463 = _scope459;
			NameScope nameScope464 = _scope460;
			NameScope nameScope465 = _scope461;
			NameScope nameScope466 = _scope462;
			NameScope nameScope467 = _scope463;
			NameScope nameScope468 = _scope464;
			NameScope nameScope469 = _scope465;
			NameScope nameScope470 = _scope466;
			NameScope nameScope471 = _scope467;
			NameScope nameScope472 = _scope468;
			NameScope nameScope473 = _scope469;
			NameScope nameScope474 = _scope470;
			NameScope nameScope475 = _scope471;
			NameScope nameScope476 = _scope472;
			NameScope nameScope477 = _scope473;
			NameScope nameScope478 = _scope474;
			NameScope nameScope479 = _scope475;
			NameScope nameScope480 = _scope476;
			NameScope nameScope481 = _scope477;
			NameScope nameScope482 = _scope478;
			NameScope nameScope483 = _scope479;
			NameScope nameScope484 = _scope480;
			NameScope nameScope485 = _scope481;
			NameScope nameScope486 = _scope482;
			NameScope nameScope487 = _scope483;
			NameScope nameScope488 = _scope484;
			NameScope nameScope489 = _scope485;
			NameScope nameScope490 = _scope486;
			NameScope nameScope491 = _scope487;
			NameScope nameScope492 = _scope488;
			NameScope nameScope493 = _scope489;
			NameScope nameScope494 = _scope490;
			NameScope nameScope495 = _scope491;
			NameScope nameScope496 = _scope492;
			NameScope nameScope497 = _scope493;
			NameScope nameScope498 = _scope494;
			NameScope nameScope499 = _scope495;
			NameScope nameScope500 = _scope496;
			NameScope nameScope501 = _scope497;
			NameScope nameScope502 = _scope498;
			NameScope nameScope503 = _scope499;
			NameScope nameScope504 = _scope500;
			NameScope nameScope505 = _scope501;
			NameScope nameScope506 = _scope502;
			NameScope nameScope507 = _scope503;
			NameScope nameScope508 = _scope504;
			NameScope nameScope509 = _scope505;
			NameScope nameScope510 = _scope506;
			NameScope nameScope511 = _scope507;
			NameScope nameScope512 = _scope508;
			NameScope nameScope513 = _scope509;
			NameScope nameScope514 = _scope510;
			NameScope nameScope515 = _scope511;
			NameScope nameScope516 = _scope512;
			NameScope nameScope517 = _scope513;
			NameScope nameScope518 = _scope514;
			NameScope nameScope519 = _scope515;
			NameScope nameScope520 = _scope516;
			NameScope nameScope521 = _scope517;
			NameScope nameScope522 = _scope518;
			NameScope nameScope523 = _scope519;
			NameScope nameScope524 = _scope520;
			NameScope nameScope525 = _scope521;
			NameScope nameScope526 = _scope522;
			NameScope nameScope527 = _scope523;
			NameScope nameScope528 = _scope524;
			NameScope nameScope529 = _scope525;
			NameScope nameScope530 = _scope526;
			NameScope nameScope531 = _scope527;
			NameScope nameScope532 = _scope528;
			NameScope nameScope533 = _scope529;
			NameScope nameScope534 = _scope530;
			NameScope nameScope535 = _scope531;
			NameScope nameScope536 = _scope532;
			NameScope nameScope537 = _scope533;
			NameScope nameScope538 = _scope534;
			NameScope nameScope539 = _scope535;
			NameScope nameScope540 = _scope536;
			NameScope nameScope541 = _scope537;
			NameScope nameScope542 = _scope538;
			NameScope nameScope543 = _scope539;
			NameScope nameScope544 = _scope540;
			NameScope nameScope545 = _scope541;
			NameScope nameScope546 = _scope542;
			NameScope nameScope547 = _scope543;
			NameScope nameScope548 = _scope544;
			NameScope nameScope549 = _scope545;
			NameScope nameScope550 = _scope546;
			NameScope nameScope551 = _scope547;
			NameScope nameScope552 = _scope548;
			NameScope nameScope553 = _scope549;
			NameScope nameScope554 = _scope550;
			NameScope nameScope555 = _scope551;
			NameScope nameScope556 = _scope552;
			NameScope nameScope557 = _scope553;
			NameScope nameScope558 = _scope554;
			NameScope nameScope559 = _scope555;
			BindingExtension bindingExtension41 = new BindingExtension();
			BindingExtension bindingExtension42 = new BindingExtension();
			BindingExtension bindingExtension43 = new BindingExtension();
			BindingExtension bindingExtension44 = new BindingExtension();
			StaticResourceExtension staticResourceExtension127 = new StaticResourceExtension();
			BindingExtension bindingExtension45 = new BindingExtension();
			IconTintButton iconTintButton = new IconTintButton();
			NameScope nameScope560 = new NameScope();
			NameScope.SetNameScope(iconTintButton, nameScope560);
			bindingExtension41.Path = "TappedCommand";
			bindingExtension41.TypedBinding = new TypedBinding<MainPageConfigurationProxyItem, ICommand>((MainPageConfigurationProxyItem P_0) => (P_0 != null) ? (P_0.TappedCommand, true) : default((ICommand, bool)), (MainPageConfigurationProxyItem P_0, ICommand P_1) =>
			{
				if (P_0 != null)
				{
					P_0.TappedCommand = P_1;
				}
			}, new Tuple<Func<MainPageConfigurationProxyItem, object>, string>[1]
			{
				new Tuple<Func<MainPageConfigurationProxyItem, object>, string>((MainPageConfigurationProxyItem P_0) => P_0, "TappedCommand")
			});
			bindingExtension41.TypedBinding.Mode = bindingExtension41.Mode;
			bindingExtension41.TypedBinding.Converter = bindingExtension41.Converter;
			bindingExtension41.TypedBinding.ConverterParameter = bindingExtension41.ConverterParameter;
			bindingExtension41.TypedBinding.StringFormat = bindingExtension41.StringFormat;
			bindingExtension41.TypedBinding.Source = bindingExtension41.Source;
			bindingExtension41.TypedBinding.UpdateSourceEventName = bindingExtension41.UpdateSourceEventName;
			bindingExtension41.TypedBinding.FallbackValue = bindingExtension41.FallbackValue;
			bindingExtension41.TypedBinding.TargetNullValue = bindingExtension41.TargetNullValue;
			BindingBase typedBinding31 = bindingExtension41.TypedBinding;
			iconTintButton.SetBinding(IconTintButton.CommandProperty, typedBinding31);
			bindingExtension42.Mode = BindingMode.OneTime;
			bindingExtension42.Path = "Image";
			bindingExtension42.TypedBinding = new TypedBinding<MainPageConfigurationProxyItem, string>((MainPageConfigurationProxyItem P_0) => (P_0 != null) ? (P_0.Image, true) : default((string, bool)), null, null);
			bindingExtension42.TypedBinding.Mode = bindingExtension42.Mode;
			bindingExtension42.TypedBinding.Converter = bindingExtension42.Converter;
			bindingExtension42.TypedBinding.ConverterParameter = bindingExtension42.ConverterParameter;
			bindingExtension42.TypedBinding.StringFormat = bindingExtension42.StringFormat;
			bindingExtension42.TypedBinding.Source = bindingExtension42.Source;
			bindingExtension42.TypedBinding.UpdateSourceEventName = bindingExtension42.UpdateSourceEventName;
			bindingExtension42.TypedBinding.FallbackValue = bindingExtension42.FallbackValue;
			bindingExtension42.TypedBinding.TargetNullValue = bindingExtension42.TargetNullValue;
			BindingBase typedBinding32 = bindingExtension42.TypedBinding;
			iconTintButton.SetBinding(IconTintButton.IconSourceProperty, typedBinding32);
			bindingExtension43.Mode = BindingMode.OneWay;
			bindingExtension43.Path = "IsEnabled";
			bindingExtension43.TypedBinding = new TypedBinding<MainPageConfigurationProxyItem, bool>((MainPageConfigurationProxyItem P_0) => (P_0 != null) ? (P_0.IsEnabled, true) : default((bool, bool)), null, new Tuple<Func<MainPageConfigurationProxyItem, object>, string>[1]
			{
				new Tuple<Func<MainPageConfigurationProxyItem, object>, string>((MainPageConfigurationProxyItem P_0) => P_0, "IsEnabled")
			});
			bindingExtension43.TypedBinding.Mode = bindingExtension43.Mode;
			bindingExtension43.TypedBinding.Converter = bindingExtension43.Converter;
			bindingExtension43.TypedBinding.ConverterParameter = bindingExtension43.ConverterParameter;
			bindingExtension43.TypedBinding.StringFormat = bindingExtension43.StringFormat;
			bindingExtension43.TypedBinding.Source = bindingExtension43.Source;
			bindingExtension43.TypedBinding.UpdateSourceEventName = bindingExtension43.UpdateSourceEventName;
			bindingExtension43.TypedBinding.FallbackValue = bindingExtension43.FallbackValue;
			bindingExtension43.TypedBinding.TargetNullValue = bindingExtension43.TargetNullValue;
			BindingBase typedBinding33 = bindingExtension43.TypedBinding;
			iconTintButton.SetBinding(VisualElement.IsEnabledProperty, typedBinding33);
			bindingExtension44.Mode = BindingMode.OneWay;
			bindingExtension44.Path = "IsVisible";
			bindingExtension44.TypedBinding = new TypedBinding<MainPageConfigurationProxyItem, bool>((MainPageConfigurationProxyItem P_0) => (P_0 != null) ? (P_0.IsVisible, true) : default((bool, bool)), null, new Tuple<Func<MainPageConfigurationProxyItem, object>, string>[1]
			{
				new Tuple<Func<MainPageConfigurationProxyItem, object>, string>((MainPageConfigurationProxyItem P_0) => P_0, "IsVisible")
			});
			bindingExtension44.TypedBinding.Mode = bindingExtension44.Mode;
			bindingExtension44.TypedBinding.Converter = bindingExtension44.Converter;
			bindingExtension44.TypedBinding.ConverterParameter = bindingExtension44.ConverterParameter;
			bindingExtension44.TypedBinding.StringFormat = bindingExtension44.StringFormat;
			bindingExtension44.TypedBinding.Source = bindingExtension44.Source;
			bindingExtension44.TypedBinding.UpdateSourceEventName = bindingExtension44.UpdateSourceEventName;
			bindingExtension44.TypedBinding.FallbackValue = bindingExtension44.FallbackValue;
			bindingExtension44.TypedBinding.TargetNullValue = bindingExtension44.TargetNullValue;
			BindingBase typedBinding34 = bindingExtension44.TypedBinding;
			iconTintButton.SetBinding(VisualElement.IsVisibleProperty, typedBinding34);
			staticResourceExtension127.Key = "MainPageButton2";
			StaticResourceExtension staticResourceExtension128 = new StaticResourceExtension
			{
				Key = "MainPageButton2"
			};
			XamlServiceProvider xamlServiceProvider90 = new XamlServiceProvider();
			Type? typeFromHandle75 = typeof(IProvideValueTarget);
			int length;
			object[] array66 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array66, 1, length);
			array66[0] = iconTintButton;
			object obj82;
			xamlServiceProvider90.Add(typeFromHandle75, obj82 = new SimpleValueTargetProvider(array66, VisualElement.StyleProperty, new NameScope[8] { nameScope560, nameScope560, nameScope118, nameScope108, nameScope40, nameScope38, nameScope28, nameScope4 }, root));
			xamlServiceProvider90.Add(typeof(IReferenceProvider), obj82);
			xamlServiceProvider90.Add(typeof(IRootObjectProvider), obj82);
			xamlServiceProvider90.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(111, 33)));
			object obj83 = staticResourceExtension128.ProvideValue(xamlServiceProvider90);
			iconTintButton.SetValue(VisualElement.StyleProperty, (obj83 == null || !typeof(BindingBase).IsAssignableFrom(obj83.GetType())) ? obj83 : obj83);
			iconTintButton.Tapped += root.mainButton_Tapped;
			bindingExtension45.Mode = BindingMode.OneWay;
			bindingExtension45.Path = "LocalizedString.Localized";
			bindingExtension45.TypedBinding = new TypedBinding<MainPageConfigurationProxyItem, string>((MainPageConfigurationProxyItem P_0) =>
			{
				object obj84 = P_0;
				if (obj84 != null)
				{
					obj84 = ((MainPageConfigurationProxyItem)obj84).LocalizedString;
					if (obj84 != null)
					{
						return (((LocalizedString)obj84).Localized, true);
					}
				}
				return ((string, bool))default;
			}, null, new Tuple<Func<MainPageConfigurationProxyItem, object>, string>[2]
			{
				new Tuple<Func<MainPageConfigurationProxyItem, object>, string>((MainPageConfigurationProxyItem P_0) => P_0, "LocalizedString"),
				new Tuple<Func<MainPageConfigurationProxyItem, object>, string>((MainPageConfigurationProxyItem P_0) => P_0.LocalizedString, "Localized")
			});
			bindingExtension45.TypedBinding.Mode = bindingExtension45.Mode;
			bindingExtension45.TypedBinding.Converter = bindingExtension45.Converter;
			bindingExtension45.TypedBinding.ConverterParameter = bindingExtension45.ConverterParameter;
			bindingExtension45.TypedBinding.StringFormat = bindingExtension45.StringFormat;
			bindingExtension45.TypedBinding.Source = bindingExtension45.Source;
			bindingExtension45.TypedBinding.UpdateSourceEventName = bindingExtension45.UpdateSourceEventName;
			bindingExtension45.TypedBinding.FallbackValue = bindingExtension45.FallbackValue;
			bindingExtension45.TypedBinding.TargetNullValue = bindingExtension45.TargetNullValue;
			BindingBase typedBinding35 = bindingExtension45.TypedBinding;
			iconTintButton.SetBinding(IconTintButton.TextProperty, typedBinding35);
			return iconTintButton;
		};
		uniformGridLayout.SetValue(BindableLayout.ItemTemplateProperty, dataTemplate);
		visualStateGroup.Name = "OrientationStates";
		visualState.Name = "Portrait";
		setter.Property = UniformGridLayout.ColumnsProperty;
		setter.Value = "3";
		setter.Value = 3;
		visualState.Setters.Add(setter);
		visualStateGroup.States.Add(visualState);
		visualState2.Name = "Landscape";
		setter2.Property = UniformGridLayout.ColumnsProperty;
		setter2.Value = "4";
		setter2.Value = 4;
		visualState2.Setters.Add(setter2);
		visualStateGroup.States.Add(visualState2);
		((ICollection<VisualStateGroup>)uniformGridLayout.GetValue(VisualStateManager.VisualStateGroupsProperty)).Add(visualStateGroup);
		verticalStackLayout.Children.Add(uniformGridLayout);
		staticResourceExtension14.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension77 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = grid2;
		array15[1] = verticalStackLayout;
		array15[2] = scrollView;
		array15[3] = grid12;
		array15[4] = simpleMainPage;
		object obj21;
		xamlServiceProvider18.Add(typeFromHandle15, obj21 = new SimpleValueTargetProvider(array15, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(134, 21)));
		object obj22 = staticResourceExtension77.ProvideValue(xamlServiceProvider18);
		grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? ((object)(Thickness)obj22) : obj22);
		grid2.SetValue(BindableObject.BindingContextProperty, oBDReader3);
		grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		staticResourceExtension15.Key = "OBDReaderConnectedToECUStatusToTrue";
		StaticResourceExtension staticResourceExtension78 = new StaticResourceExtension
		{
			Key = "OBDReaderConnectedToECUStatusToTrue"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 6];
		array16[0] = bindingExtension7;
		array16[1] = grid2;
		array16[2] = verticalStackLayout;
		array16[3] = scrollView;
		array16[4] = grid12;
		array16[5] = simpleMainPage;
		object obj23;
		xamlServiceProvider19.Add(typeFromHandle16, obj23 = new SimpleValueTargetProvider(array16, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 21)));
		object converter = staticResourceExtension78.ProvideValue(xamlServiceProvider19);
		bindingExtension7.Converter = (IValueConverter)converter;
		bindingExtension7.Path = "CurrentStatus";
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider20.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SimpleMainPage).Assembly));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider20);
		grid2.SetBinding(VisualElement.IsVisibleProperty, binding6);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		label3.SetValue(Grid.RowProperty, 0);
		label3.SetValue(Grid.ColumnProperty, 0);
		translateExtension3.Text = "main_OBDProtocol";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding7);
		grid2.Children.Add(label3);
		label4.SetValue(Grid.RowProperty, 0);
		label4.SetValue(Grid.ColumnProperty, 1);
		bindingExtension8.Path = "CarInfoModel";
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver3.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider21.Add(typeFromHandle18, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SimpleMainPage).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider21);
		label4.SetBinding(BindableObject.BindingContextProperty, binding8);
		label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		label4.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "OBDProtocol";
		bindingExtension9.TypedBinding = new TypedBinding<CarInfoViewModel, string>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.OBDProtocol, true) : default((string, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "OBDProtocol")
		});
		bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
		bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
		bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
		bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
		bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
		bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
		bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
		bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
		BindingBase typedBinding6 = bindingExtension9.TypedBinding;
		label4.SetBinding(Label.TextProperty, typedBinding6);
		grid2.Children.Add(label4);
		label5.SetValue(Grid.RowProperty, 1);
		label5.SetValue(Grid.ColumnProperty, 0);
		bindingExtension10.Path = "CarInfoModel";
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver4.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver4.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider22.Add(typeFromHandle19, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SimpleMainPage).Assembly));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider22);
		label5.SetBinding(BindableObject.BindingContextProperty, binding9);
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "IsVINAvailable";
		bindingExtension11.TypedBinding = new TypedBinding<CarInfoViewModel, bool>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.IsVINAvailable, true) : default((bool, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "IsVINAvailable")
		});
		bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
		bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
		bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
		bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
		bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
		bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
		bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
		bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
		BindingBase typedBinding7 = bindingExtension11.TypedBinding;
		label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
		label5.SetValue(Label.TextProperty, "VIN:");
		grid2.Children.Add(label5);
		label6.SetValue(Grid.RowProperty, 1);
		label6.SetValue(Grid.ColumnProperty, 1);
		bindingExtension12.Path = "CarInfoModel";
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver5.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver5.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider23.Add(typeFromHandle20, new XamlTypeResolver(xmlNamespaceResolver5, typeof(SimpleMainPage).Assembly));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider23);
		label6.SetBinding(BindableObject.BindingContextProperty, binding10);
		label6.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		label6.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "IsVINAvailable";
		bindingExtension13.TypedBinding = new TypedBinding<CarInfoViewModel, bool>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.IsVINAvailable, true) : default((bool, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "IsVINAvailable")
		});
		bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
		bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
		bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
		bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
		bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
		bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
		bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
		bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
		BindingBase typedBinding8 = bindingExtension13.TypedBinding;
		label6.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		bindingExtension14.Mode = BindingMode.OneWay;
		bindingExtension14.Path = "VIN";
		bindingExtension14.TypedBinding = new TypedBinding<CarInfoViewModel, string>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.VIN, true) : default((string, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "VIN")
		});
		bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
		bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
		bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
		bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
		bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
		bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
		bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
		bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
		BindingBase typedBinding9 = bindingExtension14.TypedBinding;
		label6.SetBinding(Label.TextProperty, typedBinding9);
		grid2.Children.Add(label6);
		label7.SetValue(Grid.RowProperty, 2);
		label7.SetValue(Grid.ColumnProperty, 0);
		bindingExtension15.Path = "CarInfoModel";
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver6.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver6.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver6.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver6.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider24.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver6, typeof(SimpleMainPage).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider24);
		label7.SetBinding(BindableObject.BindingContextProperty, binding11);
		bindingExtension16.Mode = BindingMode.OneWay;
		bindingExtension16.Path = "IsECUNameAvailable";
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver7.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver7.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver7.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver7.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider25.Add(typeFromHandle22, new XamlTypeResolver(xmlNamespaceResolver7, typeof(SimpleMainPage).Assembly));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)bindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider25);
		label7.SetBinding(VisualElement.IsVisibleProperty, binding12);
		translateExtension4.Text = "main_ECUName";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding13);
		grid2.Children.Add(label7);
		label8.SetValue(Grid.RowProperty, 2);
		label8.SetValue(Grid.ColumnProperty, 1);
		bindingExtension17.Path = "CarInfoModel";
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
		xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver8.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver8.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver8.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver8.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver8.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver8.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver8.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider26.Add(typeFromHandle23, new XamlTypeResolver(xmlNamespaceResolver8, typeof(SimpleMainPage).Assembly));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)bindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider26);
		label8.SetBinding(BindableObject.BindingContextProperty, binding14);
		label8.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		label8.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
		bindingExtension18.Mode = BindingMode.OneWay;
		bindingExtension18.Path = "IsECUNameAvailable";
		bindingExtension18.TypedBinding = new TypedBinding<CarInfoViewModel, bool>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.IsECUNameAvailable, true) : default((bool, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "IsECUNameAvailable")
		});
		bindingExtension18.TypedBinding.Mode = bindingExtension18.Mode;
		bindingExtension18.TypedBinding.Converter = bindingExtension18.Converter;
		bindingExtension18.TypedBinding.ConverterParameter = bindingExtension18.ConverterParameter;
		bindingExtension18.TypedBinding.StringFormat = bindingExtension18.StringFormat;
		bindingExtension18.TypedBinding.Source = bindingExtension18.Source;
		bindingExtension18.TypedBinding.UpdateSourceEventName = bindingExtension18.UpdateSourceEventName;
		bindingExtension18.TypedBinding.FallbackValue = bindingExtension18.FallbackValue;
		bindingExtension18.TypedBinding.TargetNullValue = bindingExtension18.TargetNullValue;
		BindingBase typedBinding10 = bindingExtension18.TypedBinding;
		label8.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		bindingExtension19.Mode = BindingMode.OneWay;
		bindingExtension19.Path = "ECUName";
		bindingExtension19.TypedBinding = new TypedBinding<CarInfoViewModel, string>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.ECUName, true) : default((string, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "ECUName")
		});
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding11 = bindingExtension19.TypedBinding;
		label8.SetBinding(Label.TextProperty, typedBinding11);
		grid2.Children.Add(label8);
		label9.SetValue(Grid.RowProperty, 3);
		label9.SetValue(Grid.ColumnProperty, 0);
		bindingExtension20.Path = "CarInfoModel";
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver9 = new XmlNamespaceResolver();
		xmlNamespaceResolver9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver9.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver9.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver9.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver9.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver9.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver9.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver9.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver9.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver9.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider27.Add(typeFromHandle24, new XamlTypeResolver(xmlNamespaceResolver9, typeof(SimpleMainPage).Assembly));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)bindingExtension20).ProvideValue((IServiceProvider)xamlServiceProvider27);
		label9.SetBinding(BindableObject.BindingContextProperty, binding15);
		bindingExtension21.Mode = BindingMode.OneWay;
		bindingExtension21.Path = "IsCalibrationIdAvailable";
		bindingExtension21.TypedBinding = new TypedBinding<CarInfoViewModel, bool>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.IsCalibrationIdAvailable, true) : default((bool, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "IsCalibrationIdAvailable")
		});
		bindingExtension21.TypedBinding.Mode = bindingExtension21.Mode;
		bindingExtension21.TypedBinding.Converter = bindingExtension21.Converter;
		bindingExtension21.TypedBinding.ConverterParameter = bindingExtension21.ConverterParameter;
		bindingExtension21.TypedBinding.StringFormat = bindingExtension21.StringFormat;
		bindingExtension21.TypedBinding.Source = bindingExtension21.Source;
		bindingExtension21.TypedBinding.UpdateSourceEventName = bindingExtension21.UpdateSourceEventName;
		bindingExtension21.TypedBinding.FallbackValue = bindingExtension21.FallbackValue;
		bindingExtension21.TypedBinding.TargetNullValue = bindingExtension21.TargetNullValue;
		BindingBase typedBinding12 = bindingExtension21.TypedBinding;
		label9.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		translateExtension5.Text = "main_CalibrationId";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label9.SetBinding(Label.TextProperty, binding16);
		grid2.Children.Add(label9);
		label10.SetValue(Grid.RowProperty, 3);
		label10.SetValue(Grid.ColumnProperty, 1);
		bindingExtension22.Path = "CarInfoModel";
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver10 = new XmlNamespaceResolver();
		xmlNamespaceResolver10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver10.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver10.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver10.Add("ios", "clr-namespace:Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;assembly=Microsoft.Maui.Controls");
		xmlNamespaceResolver10.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver10.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver10.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver10.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver10.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver10.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider28.Add(typeFromHandle25, new XamlTypeResolver(xmlNamespaceResolver10, typeof(SimpleMainPage).Assembly));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)bindingExtension22).ProvideValue((IServiceProvider)xamlServiceProvider28);
		label10.SetBinding(BindableObject.BindingContextProperty, binding17);
		label10.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		label10.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
		bindingExtension23.Mode = BindingMode.OneWay;
		bindingExtension23.Path = "IsCalibrationIdAvailable";
		bindingExtension23.TypedBinding = new TypedBinding<CarInfoViewModel, bool>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.IsCalibrationIdAvailable, true) : default((bool, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "IsCalibrationIdAvailable")
		});
		bindingExtension23.TypedBinding.Mode = bindingExtension23.Mode;
		bindingExtension23.TypedBinding.Converter = bindingExtension23.Converter;
		bindingExtension23.TypedBinding.ConverterParameter = bindingExtension23.ConverterParameter;
		bindingExtension23.TypedBinding.StringFormat = bindingExtension23.StringFormat;
		bindingExtension23.TypedBinding.Source = bindingExtension23.Source;
		bindingExtension23.TypedBinding.UpdateSourceEventName = bindingExtension23.UpdateSourceEventName;
		bindingExtension23.TypedBinding.FallbackValue = bindingExtension23.FallbackValue;
		bindingExtension23.TypedBinding.TargetNullValue = bindingExtension23.TargetNullValue;
		BindingBase typedBinding13 = bindingExtension23.TypedBinding;
		label10.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		bindingExtension24.Mode = BindingMode.OneWay;
		bindingExtension24.Path = "CalibrationId";
		bindingExtension24.TypedBinding = new TypedBinding<CarInfoViewModel, string>((CarInfoViewModel P_0) => (P_0 != null) ? (P_0.CalibrationId, true) : default((string, bool)), null, new Tuple<Func<CarInfoViewModel, object>, string>[1]
		{
			new Tuple<Func<CarInfoViewModel, object>, string>((CarInfoViewModel P_0) => P_0, "CalibrationId")
		});
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension24.TypedBinding;
		label10.SetBinding(Label.TextProperty, typedBinding14);
		grid2.Children.Add(label10);
		verticalStackLayout.Children.Add(grid2);
		scrollView.Content = verticalStackLayout;
		grid12.Children.Add(scrollView);
		staticResourceExtension16.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension79 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 3];
		array17[0] = activityFrame;
		array17[1] = grid12;
		array17[2] = simpleMainPage;
		object obj24;
		xamlServiceProvider29.Add(typeFromHandle26, obj24 = new SimpleValueTargetProvider(array17, TemplatedView.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider29.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(251, 13)));
		object obj25 = staticResourceExtension79.ProvideValue(xamlServiceProvider29);
		activityFrame.SetValue(TemplatedView.PaddingProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? ((object)(Thickness)obj25) : obj25);
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 3];
		array18[0] = activityFrame;
		array18[1] = grid12;
		array18[2] = simpleMainPage;
		object obj26;
		xamlServiceProvider30.Add(typeFromHandle27, obj26 = new SimpleValueTargetProvider(array18, BindableObject.BindingContextProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj26);
		object obj27 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider30);
		activityFrame.SetValue(BindableObject.BindingContextProperty, (obj27 == null || !typeof(BindingBase).IsAssignableFrom(obj27.GetType())) ? obj27 : obj27);
		activityFrame.SetValue(ActivityFrame.ButtonTextProperty, "Skip");
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(ActivityFrame.IsButtonVisibleProperty, false);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid12.Children.Add(activityFrame);
		grid11.SetValue(Grid.RowProperty, 1);
		staticResourceExtension17.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension80 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 3];
		array19[0] = grid11;
		array19[1] = grid12;
		array19[2] = simpleMainPage;
		object obj28;
		xamlServiceProvider31.Add(typeFromHandle28, obj28 = new SimpleValueTargetProvider(array19, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(272, 13)));
		object obj29 = staticResourceExtension80.ProvideValue(xamlServiceProvider31);
		grid11.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj29 == null || !typeof(BindingBase).IsAssignableFrom(obj29.GetType())) ? ((object)(Thickness)obj29) : obj29);
		grid11.SetValue(BindableObject.BindingContextProperty, oBDReader4);
		visualStateGroup2.Name = "OrientationStates";
		visualState3.Name = "Portrait";
		setter3.TargetName = "PortraitLayout";
		setter3.Property = VisualElement.IsVisibleProperty;
		setter3.Value = "True";
		setter3.Value = new VisibilityConverter().ConvertFromInvariantString("True");
		visualState3.Setters.Add(setter3);
		setter4.TargetName = "LandscapeLayout";
		setter4.Property = VisualElement.IsVisibleProperty;
		setter4.Value = "False";
		setter4.Value = new VisibilityConverter().ConvertFromInvariantString("False");
		visualState3.Setters.Add(setter4);
		visualStateGroup2.States.Add(visualState3);
		visualState4.Name = "Landscape";
		setter5.TargetName = "PortraitLayout";
		setter5.Property = VisualElement.IsVisibleProperty;
		setter5.Value = "False";
		setter5.Value = new VisibilityConverter().ConvertFromInvariantString("False");
		visualState4.Setters.Add(setter5);
		setter6.TargetName = "LandscapeLayout";
		setter6.Property = VisualElement.IsVisibleProperty;
		setter6.Value = "True";
		setter6.Value = new VisibilityConverter().ConvertFromInvariantString("True");
		visualState4.Setters.Add(setter6);
		visualStateGroup2.States.Add(visualState4);
		((ICollection<VisualStateGroup>)grid11.GetValue(VisualStateManager.VisualStateGroupsProperty)).Add(visualStateGroup2);
		verticalStackLayout2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		verticalStackLayout2.SetValue(StackBase.SpacingProperty, 8.0);
		grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		label11.SetValue(Grid.ColumnProperty, 0);
		translateExtension6.Text = "main_ELM_Connection";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		label11.SetBinding(Label.TextProperty, binding18);
		grid3.Children.Add(label11);
		label12.SetValue(Grid.ColumnProperty, 1);
		label12.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension25.Mode = BindingMode.OneWay;
		staticResourceExtension18.Key = "OBDReaderDisconnectedStatusToTrue";
		StaticResourceExtension staticResourceExtension81 = new StaticResourceExtension
		{
			Key = "OBDReaderDisconnectedStatusToTrue"
		};
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 7];
		array20[0] = bindingExtension25;
		array20[1] = label12;
		array20[2] = grid3;
		array20[3] = verticalStackLayout2;
		array20[4] = grid11;
		array20[5] = grid12;
		array20[6] = simpleMainPage;
		object obj30;
		xamlServiceProvider32.Add(typeFromHandle29, obj30 = new SimpleValueTargetProvider(array20, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider32.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(286, 25)));
		object converter2 = staticResourceExtension81.ProvideValue(xamlServiceProvider32);
		bindingExtension25.Converter = (IValueConverter)converter2;
		bindingExtension25.Path = "CurrentStatus";
		bindingExtension25.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding15 = bindingExtension25.TypedBinding;
		label12.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		translateExtension7.Text = "main_StatusDisconnected";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		label12.SetBinding(Label.TextProperty, binding19);
		staticResourceExtension19.Key = "DarkError";
		StaticResourceExtension staticResourceExtension82 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 7];
		array21[0] = appThemeBindingExtension4;
		array21[1] = label12;
		array21[2] = grid3;
		array21[3] = verticalStackLayout2;
		array21[4] = grid11;
		array21[5] = grid12;
		array21[6] = simpleMainPage;
		object obj31;
		xamlServiceProvider33.Add(typeFromHandle30, obj31 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(288, 25)));
		object dark4 = staticResourceExtension82.ProvideValue(xamlServiceProvider33);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension20.Key = "LightError";
		StaticResourceExtension staticResourceExtension83 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 7];
		array22[0] = appThemeBindingExtension4;
		array22[1] = label12;
		array22[2] = grid3;
		array22[3] = verticalStackLayout2;
		array22[4] = grid11;
		array22[5] = grid12;
		array22[6] = simpleMainPage;
		object obj32;
		xamlServiceProvider34.Add(typeFromHandle31, obj32 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider34.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(288, 25)));
		object light4 = staticResourceExtension83.ProvideValue(xamlServiceProvider34);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		xamlServiceProvider35.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label12, Label.TextColorProperty));
		xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(288, 25)));
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider35);
		label12.SetBinding(Label.TextColorProperty, binding20);
		grid3.Children.Add(label12);
		label13.SetValue(Grid.ColumnProperty, 1);
		label13.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension26.Mode = BindingMode.OneWay;
		staticResourceExtension21.Key = "OBDReaderStatusConnectingToELMToTrueConverter";
		StaticResourceExtension staticResourceExtension84 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusConnectingToELMToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 7];
		array23[0] = bindingExtension26;
		array23[1] = label13;
		array23[2] = grid3;
		array23[3] = verticalStackLayout2;
		array23[4] = grid11;
		array23[5] = grid12;
		array23[6] = simpleMainPage;
		object obj33;
		xamlServiceProvider36.Add(typeFromHandle32, obj33 = new SimpleValueTargetProvider(array23, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider36.Add(typeof(IReferenceProvider), obj33);
		xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj33);
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(294, 25)));
		object converter3 = staticResourceExtension84.ProvideValue(xamlServiceProvider36);
		bindingExtension26.Converter = (IValueConverter)converter3;
		bindingExtension26.Path = "CurrentStatus";
		bindingExtension26.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension26.TypedBinding.Mode = bindingExtension26.Mode;
		bindingExtension26.TypedBinding.Converter = bindingExtension26.Converter;
		bindingExtension26.TypedBinding.ConverterParameter = bindingExtension26.ConverterParameter;
		bindingExtension26.TypedBinding.StringFormat = bindingExtension26.StringFormat;
		bindingExtension26.TypedBinding.Source = bindingExtension26.Source;
		bindingExtension26.TypedBinding.UpdateSourceEventName = bindingExtension26.UpdateSourceEventName;
		bindingExtension26.TypedBinding.FallbackValue = bindingExtension26.FallbackValue;
		bindingExtension26.TypedBinding.TargetNullValue = bindingExtension26.TargetNullValue;
		BindingBase typedBinding16 = bindingExtension26.TypedBinding;
		label13.SetBinding(VisualElement.IsVisibleProperty, typedBinding16);
		translateExtension8.Text = "main_StatusConnecting";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label13.SetBinding(Label.TextProperty, binding21);
		staticResourceExtension22.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension85 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 7];
		array24[0] = appThemeBindingExtension5;
		array24[1] = label13;
		array24[2] = grid3;
		array24[3] = verticalStackLayout2;
		array24[4] = grid11;
		array24[5] = grid12;
		array24[6] = simpleMainPage;
		object obj34;
		xamlServiceProvider37.Add(typeFromHandle33, obj34 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider37.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(296, 25)));
		object dark5 = staticResourceExtension85.ProvideValue(xamlServiceProvider37);
		appThemeBindingExtension5.Dark = dark5;
		staticResourceExtension23.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension86 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 7];
		array25[0] = appThemeBindingExtension5;
		array25[1] = label13;
		array25[2] = grid3;
		array25[3] = verticalStackLayout2;
		array25[4] = grid11;
		array25[5] = grid12;
		array25[6] = simpleMainPage;
		object obj35;
		xamlServiceProvider38.Add(typeFromHandle34, obj35 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider38.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(296, 25)));
		object light5 = staticResourceExtension86.ProvideValue(xamlServiceProvider38);
		appThemeBindingExtension5.Light = light5;
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		xamlServiceProvider39.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label13, Label.TextColorProperty));
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(296, 25)));
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider39);
		label13.SetBinding(Label.TextColorProperty, binding22);
		grid3.Children.Add(label13);
		label14.SetValue(Grid.ColumnProperty, 1);
		label14.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension27.Mode = BindingMode.OneWay;
		staticResourceExtension24.Key = "OBDReaderStatusConnectedToELMToTrueConverter";
		StaticResourceExtension staticResourceExtension87 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusConnectedToELMToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 7];
		array26[0] = bindingExtension27;
		array26[1] = label14;
		array26[2] = grid3;
		array26[3] = verticalStackLayout2;
		array26[4] = grid11;
		array26[5] = grid12;
		array26[6] = simpleMainPage;
		object obj36;
		xamlServiceProvider40.Add(typeFromHandle35, obj36 = new SimpleValueTargetProvider(array26, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider40.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider40.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(303, 25)));
		object converter4 = staticResourceExtension87.ProvideValue(xamlServiceProvider40);
		bindingExtension27.Converter = (IValueConverter)converter4;
		bindingExtension27.Path = "CurrentStatus";
		bindingExtension27.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension27.TypedBinding.Mode = bindingExtension27.Mode;
		bindingExtension27.TypedBinding.Converter = bindingExtension27.Converter;
		bindingExtension27.TypedBinding.ConverterParameter = bindingExtension27.ConverterParameter;
		bindingExtension27.TypedBinding.StringFormat = bindingExtension27.StringFormat;
		bindingExtension27.TypedBinding.Source = bindingExtension27.Source;
		bindingExtension27.TypedBinding.UpdateSourceEventName = bindingExtension27.UpdateSourceEventName;
		bindingExtension27.TypedBinding.FallbackValue = bindingExtension27.FallbackValue;
		bindingExtension27.TypedBinding.TargetNullValue = bindingExtension27.TargetNullValue;
		BindingBase typedBinding17 = bindingExtension27.TypedBinding;
		label14.SetBinding(VisualElement.IsVisibleProperty, typedBinding17);
		translateExtension9.Text = "main_StatusConnected";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		label14.SetBinding(Label.TextProperty, binding23);
		staticResourceExtension25.Key = "DarkSuccess";
		StaticResourceExtension staticResourceExtension88 = new StaticResourceExtension
		{
			Key = "DarkSuccess"
		};
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 7];
		array27[0] = appThemeBindingExtension6;
		array27[1] = label14;
		array27[2] = grid3;
		array27[3] = verticalStackLayout2;
		array27[4] = grid11;
		array27[5] = grid12;
		array27[6] = simpleMainPage;
		object obj37;
		xamlServiceProvider41.Add(typeFromHandle36, obj37 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider41.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider41.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider41.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(305, 25)));
		object dark6 = staticResourceExtension88.ProvideValue(xamlServiceProvider41);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension26.Key = "LightSuccess";
		StaticResourceExtension staticResourceExtension89 = new StaticResourceExtension
		{
			Key = "LightSuccess"
		};
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 7];
		array28[0] = appThemeBindingExtension6;
		array28[1] = label14;
		array28[2] = grid3;
		array28[3] = verticalStackLayout2;
		array28[4] = grid11;
		array28[5] = grid12;
		array28[6] = simpleMainPage;
		object obj38;
		xamlServiceProvider42.Add(typeFromHandle37, obj38 = new SimpleValueTargetProvider(array28, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider42.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider42.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(305, 25)));
		object light6 = staticResourceExtension89.ProvideValue(xamlServiceProvider42);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		xamlServiceProvider43.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label14, Label.TextColorProperty));
		xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(305, 25)));
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider43);
		label14.SetBinding(Label.TextColorProperty, binding24);
		grid3.Children.Add(label14);
		verticalStackLayout2.Children.Add(grid3);
		grid4.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		label15.SetValue(Grid.ColumnProperty, 0);
		translateExtension10.Text = "main_ECU_Connection";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		label15.SetBinding(Label.TextProperty, binding25);
		grid4.Children.Add(label15);
		label16.SetValue(Grid.ColumnProperty, 1);
		label16.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension28.Mode = BindingMode.OneWay;
		staticResourceExtension27.Key = "OBDReaderStatusDisconnectedFromECUToTrueConverter";
		StaticResourceExtension staticResourceExtension90 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusDisconnectedFromECUToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle38 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 7];
		array29[0] = bindingExtension28;
		array29[1] = label16;
		array29[2] = grid4;
		array29[3] = verticalStackLayout2;
		array29[4] = grid11;
		array29[5] = grid12;
		array29[6] = simpleMainPage;
		object obj39;
		xamlServiceProvider44.Add(typeFromHandle38, obj39 = new SimpleValueTargetProvider(array29, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider44.Add(typeof(IReferenceProvider), obj39);
		xamlServiceProvider44.Add(typeof(IRootObjectProvider), obj39);
		xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(316, 25)));
		object converter5 = staticResourceExtension90.ProvideValue(xamlServiceProvider44);
		bindingExtension28.Converter = (IValueConverter)converter5;
		bindingExtension28.Path = "CurrentStatus";
		bindingExtension28.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension28.TypedBinding.Mode = bindingExtension28.Mode;
		bindingExtension28.TypedBinding.Converter = bindingExtension28.Converter;
		bindingExtension28.TypedBinding.ConverterParameter = bindingExtension28.ConverterParameter;
		bindingExtension28.TypedBinding.StringFormat = bindingExtension28.StringFormat;
		bindingExtension28.TypedBinding.Source = bindingExtension28.Source;
		bindingExtension28.TypedBinding.UpdateSourceEventName = bindingExtension28.UpdateSourceEventName;
		bindingExtension28.TypedBinding.FallbackValue = bindingExtension28.FallbackValue;
		bindingExtension28.TypedBinding.TargetNullValue = bindingExtension28.TargetNullValue;
		BindingBase typedBinding18 = bindingExtension28.TypedBinding;
		label16.SetBinding(VisualElement.IsVisibleProperty, typedBinding18);
		translateExtension11.Text = "main_StatusDisconnected";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		label16.SetBinding(Label.TextProperty, binding26);
		staticResourceExtension28.Key = "DarkError";
		StaticResourceExtension staticResourceExtension91 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		Type? typeFromHandle39 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 7];
		array30[0] = appThemeBindingExtension7;
		array30[1] = label16;
		array30[2] = grid4;
		array30[3] = verticalStackLayout2;
		array30[4] = grid11;
		array30[5] = grid12;
		array30[6] = simpleMainPage;
		object obj40;
		xamlServiceProvider45.Add(typeFromHandle39, obj40 = new SimpleValueTargetProvider(array30, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider45.Add(typeof(IReferenceProvider), obj40);
		xamlServiceProvider45.Add(typeof(IRootObjectProvider), obj40);
		xamlServiceProvider45.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(318, 25)));
		object dark7 = staticResourceExtension91.ProvideValue(xamlServiceProvider45);
		appThemeBindingExtension7.Dark = dark7;
		staticResourceExtension29.Key = "LightError";
		StaticResourceExtension staticResourceExtension92 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
		Type? typeFromHandle40 = typeof(IProvideValueTarget);
		object[] array31 = new object[0 + 7];
		array31[0] = appThemeBindingExtension7;
		array31[1] = label16;
		array31[2] = grid4;
		array31[3] = verticalStackLayout2;
		array31[4] = grid11;
		array31[5] = grid12;
		array31[6] = simpleMainPage;
		object obj41;
		xamlServiceProvider46.Add(typeFromHandle40, obj41 = new SimpleValueTargetProvider(array31, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider46.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider46.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider46.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(318, 25)));
		object light7 = staticResourceExtension92.ProvideValue(xamlServiceProvider46);
		appThemeBindingExtension7.Light = light7;
		XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
		xamlServiceProvider47.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label16, Label.TextColorProperty));
		xamlServiceProvider47.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(318, 25)));
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider47);
		label16.SetBinding(Label.TextColorProperty, binding27);
		grid4.Children.Add(label16);
		label17.SetValue(Grid.ColumnProperty, 1);
		label17.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension29.Mode = BindingMode.OneWay;
		staticResourceExtension30.Key = "OBDReaderStatusConnectingToECUToTrueConverter";
		StaticResourceExtension staticResourceExtension93 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusConnectingToECUToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
		Type? typeFromHandle41 = typeof(IProvideValueTarget);
		object[] array32 = new object[0 + 7];
		array32[0] = bindingExtension29;
		array32[1] = label17;
		array32[2] = grid4;
		array32[3] = verticalStackLayout2;
		array32[4] = grid11;
		array32[5] = grid12;
		array32[6] = simpleMainPage;
		object obj42;
		xamlServiceProvider48.Add(typeFromHandle41, obj42 = new SimpleValueTargetProvider(array32, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider48.Add(typeof(IReferenceProvider), obj42);
		xamlServiceProvider48.Add(typeof(IRootObjectProvider), obj42);
		xamlServiceProvider48.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(324, 25)));
		object converter6 = staticResourceExtension93.ProvideValue(xamlServiceProvider48);
		bindingExtension29.Converter = (IValueConverter)converter6;
		bindingExtension29.Path = "CurrentStatus";
		bindingExtension29.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension29.TypedBinding.Mode = bindingExtension29.Mode;
		bindingExtension29.TypedBinding.Converter = bindingExtension29.Converter;
		bindingExtension29.TypedBinding.ConverterParameter = bindingExtension29.ConverterParameter;
		bindingExtension29.TypedBinding.StringFormat = bindingExtension29.StringFormat;
		bindingExtension29.TypedBinding.Source = bindingExtension29.Source;
		bindingExtension29.TypedBinding.UpdateSourceEventName = bindingExtension29.UpdateSourceEventName;
		bindingExtension29.TypedBinding.FallbackValue = bindingExtension29.FallbackValue;
		bindingExtension29.TypedBinding.TargetNullValue = bindingExtension29.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension29.TypedBinding;
		label17.SetBinding(VisualElement.IsVisibleProperty, typedBinding19);
		translateExtension12.Text = "main_StatusConnecting";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label17.SetBinding(Label.TextProperty, binding28);
		staticResourceExtension31.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension94 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
		Type? typeFromHandle42 = typeof(IProvideValueTarget);
		object[] array33 = new object[0 + 7];
		array33[0] = appThemeBindingExtension8;
		array33[1] = label17;
		array33[2] = grid4;
		array33[3] = verticalStackLayout2;
		array33[4] = grid11;
		array33[5] = grid12;
		array33[6] = simpleMainPage;
		object obj43;
		xamlServiceProvider49.Add(typeFromHandle42, obj43 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider49.Add(typeof(IReferenceProvider), obj43);
		xamlServiceProvider49.Add(typeof(IRootObjectProvider), obj43);
		xamlServiceProvider49.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(326, 25)));
		object dark8 = staticResourceExtension94.ProvideValue(xamlServiceProvider49);
		appThemeBindingExtension8.Dark = dark8;
		staticResourceExtension32.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension95 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider50 = new XamlServiceProvider();
		Type? typeFromHandle43 = typeof(IProvideValueTarget);
		object[] array34 = new object[0 + 7];
		array34[0] = appThemeBindingExtension8;
		array34[1] = label17;
		array34[2] = grid4;
		array34[3] = verticalStackLayout2;
		array34[4] = grid11;
		array34[5] = grid12;
		array34[6] = simpleMainPage;
		object obj44;
		xamlServiceProvider50.Add(typeFromHandle43, obj44 = new SimpleValueTargetProvider(array34, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider50.Add(typeof(IReferenceProvider), obj44);
		xamlServiceProvider50.Add(typeof(IRootObjectProvider), obj44);
		xamlServiceProvider50.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(326, 25)));
		object light8 = staticResourceExtension95.ProvideValue(xamlServiceProvider50);
		appThemeBindingExtension8.Light = light8;
		XamlServiceProvider xamlServiceProvider51 = new XamlServiceProvider();
		xamlServiceProvider51.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label17, Label.TextColorProperty));
		xamlServiceProvider51.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(326, 25)));
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider51);
		label17.SetBinding(Label.TextColorProperty, binding29);
		grid4.Children.Add(label17);
		label18.SetValue(Grid.ColumnProperty, 1);
		label18.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension30.Mode = BindingMode.OneWay;
		staticResourceExtension33.Key = "OBDReaderStatusConnectedToECUToTrueConverter";
		StaticResourceExtension staticResourceExtension96 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusConnectedToECUToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider52 = new XamlServiceProvider();
		Type? typeFromHandle44 = typeof(IProvideValueTarget);
		object[] array35 = new object[0 + 7];
		array35[0] = bindingExtension30;
		array35[1] = label18;
		array35[2] = grid4;
		array35[3] = verticalStackLayout2;
		array35[4] = grid11;
		array35[5] = grid12;
		array35[6] = simpleMainPage;
		object obj45;
		xamlServiceProvider52.Add(typeFromHandle44, obj45 = new SimpleValueTargetProvider(array35, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider52.Add(typeof(IReferenceProvider), obj45);
		xamlServiceProvider52.Add(typeof(IRootObjectProvider), obj45);
		xamlServiceProvider52.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(333, 25)));
		object converter7 = staticResourceExtension96.ProvideValue(xamlServiceProvider52);
		bindingExtension30.Converter = (IValueConverter)converter7;
		bindingExtension30.Path = "CurrentStatus";
		bindingExtension30.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension30.TypedBinding.Mode = bindingExtension30.Mode;
		bindingExtension30.TypedBinding.Converter = bindingExtension30.Converter;
		bindingExtension30.TypedBinding.ConverterParameter = bindingExtension30.ConverterParameter;
		bindingExtension30.TypedBinding.StringFormat = bindingExtension30.StringFormat;
		bindingExtension30.TypedBinding.Source = bindingExtension30.Source;
		bindingExtension30.TypedBinding.UpdateSourceEventName = bindingExtension30.UpdateSourceEventName;
		bindingExtension30.TypedBinding.FallbackValue = bindingExtension30.FallbackValue;
		bindingExtension30.TypedBinding.TargetNullValue = bindingExtension30.TargetNullValue;
		BindingBase typedBinding20 = bindingExtension30.TypedBinding;
		label18.SetBinding(VisualElement.IsVisibleProperty, typedBinding20);
		translateExtension13.Text = "main_StatusConnected";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		label18.SetBinding(Label.TextProperty, binding30);
		staticResourceExtension34.Key = "DarkSuccess";
		StaticResourceExtension staticResourceExtension97 = new StaticResourceExtension
		{
			Key = "DarkSuccess"
		};
		XamlServiceProvider xamlServiceProvider53 = new XamlServiceProvider();
		Type? typeFromHandle45 = typeof(IProvideValueTarget);
		object[] array36 = new object[0 + 7];
		array36[0] = appThemeBindingExtension9;
		array36[1] = label18;
		array36[2] = grid4;
		array36[3] = verticalStackLayout2;
		array36[4] = grid11;
		array36[5] = grid12;
		array36[6] = simpleMainPage;
		object obj46;
		xamlServiceProvider53.Add(typeFromHandle45, obj46 = new SimpleValueTargetProvider(array36, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider53.Add(typeof(IReferenceProvider), obj46);
		xamlServiceProvider53.Add(typeof(IRootObjectProvider), obj46);
		xamlServiceProvider53.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(335, 25)));
		object dark9 = staticResourceExtension97.ProvideValue(xamlServiceProvider53);
		appThemeBindingExtension9.Dark = dark9;
		staticResourceExtension35.Key = "LightSuccess";
		StaticResourceExtension staticResourceExtension98 = new StaticResourceExtension
		{
			Key = "LightSuccess"
		};
		XamlServiceProvider xamlServiceProvider54 = new XamlServiceProvider();
		Type? typeFromHandle46 = typeof(IProvideValueTarget);
		object[] array37 = new object[0 + 7];
		array37[0] = appThemeBindingExtension9;
		array37[1] = label18;
		array37[2] = grid4;
		array37[3] = verticalStackLayout2;
		array37[4] = grid11;
		array37[5] = grid12;
		array37[6] = simpleMainPage;
		object obj47;
		xamlServiceProvider54.Add(typeFromHandle46, obj47 = new SimpleValueTargetProvider(array37, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider54.Add(typeof(IReferenceProvider), obj47);
		xamlServiceProvider54.Add(typeof(IRootObjectProvider), obj47);
		xamlServiceProvider54.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(335, 25)));
		object light9 = staticResourceExtension98.ProvideValue(xamlServiceProvider54);
		appThemeBindingExtension9.Light = light9;
		XamlServiceProvider xamlServiceProvider55 = new XamlServiceProvider();
		xamlServiceProvider55.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label18, Label.TextColorProperty));
		xamlServiceProvider55.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(335, 25)));
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider55);
		label18.SetBinding(Label.TextColorProperty, binding31);
		grid4.Children.Add(label18);
		verticalStackLayout2.Children.Add(grid4);
		grid5.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(new GridLength(7.0, GridUnitType.Star)), new ColumnDefinition(new GridLength(3.0, GridUnitType.Star))));
		grid5.SetValue(Grid.ColumnSpacingProperty, 5.0);
		staticResourceExtension36.Key = "OBDReaderDisconnectedStatusToTrue";
		StaticResourceExtension staticResourceExtension99 = new StaticResourceExtension
		{
			Key = "OBDReaderDisconnectedStatusToTrue"
		};
		XamlServiceProvider xamlServiceProvider56 = new XamlServiceProvider();
		Type? typeFromHandle47 = typeof(IProvideValueTarget);
		object[] array38 = new object[0 + 6];
		array38[0] = bindingExtension31;
		array38[1] = grid5;
		array38[2] = verticalStackLayout2;
		array38[3] = grid11;
		array38[4] = grid12;
		array38[5] = simpleMainPage;
		object obj48;
		xamlServiceProvider56.Add(typeFromHandle47, obj48 = new SimpleValueTargetProvider(array38, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider56.Add(typeof(IReferenceProvider), obj48);
		xamlServiceProvider56.Add(typeof(IRootObjectProvider), obj48);
		xamlServiceProvider56.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(343, 21)));
		object converter8 = staticResourceExtension99.ProvideValue(xamlServiceProvider56);
		bindingExtension31.Converter = (IValueConverter)converter8;
		bindingExtension31.Path = "CurrentStatus";
		bindingExtension31.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), (OBDDataReader P_0, OBDDataReaderStatus P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CurrentStatus = P_1;
			}
		}, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension31.TypedBinding.Mode = bindingExtension31.Mode;
		bindingExtension31.TypedBinding.Converter = bindingExtension31.Converter;
		bindingExtension31.TypedBinding.ConverterParameter = bindingExtension31.ConverterParameter;
		bindingExtension31.TypedBinding.StringFormat = bindingExtension31.StringFormat;
		bindingExtension31.TypedBinding.Source = bindingExtension31.Source;
		bindingExtension31.TypedBinding.UpdateSourceEventName = bindingExtension31.UpdateSourceEventName;
		bindingExtension31.TypedBinding.FallbackValue = bindingExtension31.FallbackValue;
		bindingExtension31.TypedBinding.TargetNullValue = bindingExtension31.TargetNullValue;
		BindingBase typedBinding21 = bindingExtension31.TypedBinding;
		grid5.SetBinding(VisualElement.IsVisibleProperty, typedBinding21);
		translateExtension14.Text = "main_BtnConnect";
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding32);
		settingsButton.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension37.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension100 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider57 = new XamlServiceProvider();
		Type? typeFromHandle48 = typeof(IProvideValueTarget);
		object[] array39 = new object[0 + 6];
		array39[0] = settingsButton;
		array39[1] = grid5;
		array39[2] = verticalStackLayout2;
		array39[3] = grid11;
		array39[4] = grid12;
		array39[5] = simpleMainPage;
		object obj49;
		xamlServiceProvider57.Add(typeFromHandle48, obj49 = new SimpleValueTargetProvider(array39, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider57.Add(typeof(IReferenceProvider), obj49);
		xamlServiceProvider57.Add(typeof(IRootObjectProvider), obj49);
		xamlServiceProvider57.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(348, 25)));
		object obj50 = staticResourceExtension100.ProvideValue(xamlServiceProvider57);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj50 == null || !typeof(BindingBase).IsAssignableFrom(obj50.GetType())) ? obj50 : obj50);
		settingsButton.Tapped += simpleMainPage.btnConnect_Clicked;
		grid5.Children.Add(settingsButton);
		translateExtension15.Text = "main_btnDemo";
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding33);
		settingsButton2.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension38.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension101 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider58 = new XamlServiceProvider();
		Type? typeFromHandle49 = typeof(IProvideValueTarget);
		object[] array40 = new object[0 + 6];
		array40[0] = settingsButton2;
		array40[1] = grid5;
		array40[2] = verticalStackLayout2;
		array40[3] = grid11;
		array40[4] = grid12;
		array40[5] = simpleMainPage;
		object obj51;
		xamlServiceProvider58.Add(typeFromHandle49, obj51 = new SimpleValueTargetProvider(array40, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider58.Add(typeof(IReferenceProvider), obj51);
		xamlServiceProvider58.Add(typeof(IRootObjectProvider), obj51);
		xamlServiceProvider58.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(353, 25)));
		object obj52 = staticResourceExtension101.ProvideValue(xamlServiceProvider58);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj52 == null || !typeof(BindingBase).IsAssignableFrom(obj52.GetType())) ? obj52 : obj52);
		settingsButton2.Tapped += simpleMainPage.btnDemo_Clicked;
		grid5.Children.Add(settingsButton2);
		verticalStackLayout2.Children.Add(grid5);
		translateExtension16.Text = "main_BtnDisconnect";
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding34);
		bindingExtension32.Source = oBDReader5;
		bindingExtension32.Path = "CurrentStatus";
		staticResourceExtension39.Key = "OBDReaderDisconnectedStatusToFalse";
		StaticResourceExtension staticResourceExtension102 = new StaticResourceExtension
		{
			Key = "OBDReaderDisconnectedStatusToFalse"
		};
		XamlServiceProvider xamlServiceProvider59 = new XamlServiceProvider();
		Type? typeFromHandle50 = typeof(IProvideValueTarget);
		object[] array41 = new object[0 + 6];
		array41[0] = bindingExtension32;
		array41[1] = settingsButton3;
		array41[2] = verticalStackLayout2;
		array41[3] = grid11;
		array41[4] = grid12;
		array41[5] = simpleMainPage;
		object obj53;
		xamlServiceProvider59.Add(typeFromHandle50, obj53 = new SimpleValueTargetProvider(array41, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider59.Add(typeof(IReferenceProvider), obj53);
		xamlServiceProvider59.Add(typeof(IRootObjectProvider), obj53);
		xamlServiceProvider59.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(359, 21)));
		object converter9 = staticResourceExtension102.ProvideValue(xamlServiceProvider59);
		bindingExtension32.Converter = (IValueConverter)converter9;
		bindingExtension32.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), (OBDDataReader P_0, OBDDataReaderStatus P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CurrentStatus = P_1;
			}
		}, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension32.TypedBinding.Mode = bindingExtension32.Mode;
		bindingExtension32.TypedBinding.Converter = bindingExtension32.Converter;
		bindingExtension32.TypedBinding.ConverterParameter = bindingExtension32.ConverterParameter;
		bindingExtension32.TypedBinding.StringFormat = bindingExtension32.StringFormat;
		bindingExtension32.TypedBinding.Source = bindingExtension32.Source;
		bindingExtension32.TypedBinding.UpdateSourceEventName = bindingExtension32.UpdateSourceEventName;
		bindingExtension32.TypedBinding.FallbackValue = bindingExtension32.FallbackValue;
		bindingExtension32.TypedBinding.TargetNullValue = bindingExtension32.TargetNullValue;
		BindingBase typedBinding22 = bindingExtension32.TypedBinding;
		settingsButton3.SetBinding(VisualElement.IsVisibleProperty, typedBinding22);
		staticResourceExtension40.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension103 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider60 = new XamlServiceProvider();
		Type? typeFromHandle51 = typeof(IProvideValueTarget);
		object[] array42 = new object[0 + 5];
		array42[0] = settingsButton3;
		array42[1] = verticalStackLayout2;
		array42[2] = grid11;
		array42[3] = grid12;
		array42[4] = simpleMainPage;
		object obj54;
		xamlServiceProvider60.Add(typeFromHandle51, obj54 = new SimpleValueTargetProvider(array42, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider60.Add(typeof(IReferenceProvider), obj54);
		xamlServiceProvider60.Add(typeof(IRootObjectProvider), obj54);
		xamlServiceProvider60.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(360, 21)));
		object obj55 = staticResourceExtension103.ProvideValue(xamlServiceProvider60);
		settingsButton3.SetValue(VisualElement.StyleProperty, (obj55 == null || !typeof(BindingBase).IsAssignableFrom(obj55.GetType())) ? obj55 : obj55);
		settingsButton3.Tapped += simpleMainPage.btnDisconnect_Clicked;
		verticalStackLayout2.Children.Add(settingsButton3);
		grid11.Children.Add(verticalStackLayout2);
		grid10.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid10.SetValue(Grid.ColumnSpacingProperty, 5.0);
		grid10.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		verticalStackLayout3.SetValue(Grid.ColumnProperty, 0);
		verticalStackLayout3.SetValue(StackBase.SpacingProperty, 8.0);
		grid6.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		label19.SetValue(Grid.ColumnProperty, 0);
		translateExtension17.Text = "main_ELM_Connection";
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		label19.SetBinding(Label.TextProperty, binding35);
		grid6.Children.Add(label19);
		label20.SetValue(Grid.ColumnProperty, 1);
		label20.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension33.Mode = BindingMode.OneWay;
		staticResourceExtension41.Key = "OBDReaderDisconnectedStatusToTrue";
		StaticResourceExtension staticResourceExtension104 = new StaticResourceExtension
		{
			Key = "OBDReaderDisconnectedStatusToTrue"
		};
		XamlServiceProvider xamlServiceProvider61 = new XamlServiceProvider();
		Type? typeFromHandle52 = typeof(IProvideValueTarget);
		object[] array43 = new object[0 + 8];
		array43[0] = bindingExtension33;
		array43[1] = label20;
		array43[2] = grid6;
		array43[3] = verticalStackLayout3;
		array43[4] = grid10;
		array43[5] = grid11;
		array43[6] = grid12;
		array43[7] = simpleMainPage;
		object obj56;
		xamlServiceProvider61.Add(typeFromHandle52, obj56 = new SimpleValueTargetProvider(array43, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider61.Add(typeof(IReferenceProvider), obj56);
		xamlServiceProvider61.Add(typeof(IRootObjectProvider), obj56);
		xamlServiceProvider61.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(378, 29)));
		object converter10 = staticResourceExtension104.ProvideValue(xamlServiceProvider61);
		bindingExtension33.Converter = (IValueConverter)converter10;
		bindingExtension33.Path = "CurrentStatus";
		bindingExtension33.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension33.TypedBinding.Mode = bindingExtension33.Mode;
		bindingExtension33.TypedBinding.Converter = bindingExtension33.Converter;
		bindingExtension33.TypedBinding.ConverterParameter = bindingExtension33.ConverterParameter;
		bindingExtension33.TypedBinding.StringFormat = bindingExtension33.StringFormat;
		bindingExtension33.TypedBinding.Source = bindingExtension33.Source;
		bindingExtension33.TypedBinding.UpdateSourceEventName = bindingExtension33.UpdateSourceEventName;
		bindingExtension33.TypedBinding.FallbackValue = bindingExtension33.FallbackValue;
		bindingExtension33.TypedBinding.TargetNullValue = bindingExtension33.TargetNullValue;
		BindingBase typedBinding23 = bindingExtension33.TypedBinding;
		label20.SetBinding(VisualElement.IsVisibleProperty, typedBinding23);
		translateExtension18.Text = "main_StatusDisconnected";
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		label20.SetBinding(Label.TextProperty, binding36);
		staticResourceExtension42.Key = "DarkError";
		StaticResourceExtension staticResourceExtension105 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider62 = new XamlServiceProvider();
		Type? typeFromHandle53 = typeof(IProvideValueTarget);
		object[] array44 = new object[0 + 8];
		array44[0] = appThemeBindingExtension10;
		array44[1] = label20;
		array44[2] = grid6;
		array44[3] = verticalStackLayout3;
		array44[4] = grid10;
		array44[5] = grid11;
		array44[6] = grid12;
		array44[7] = simpleMainPage;
		object obj57;
		xamlServiceProvider62.Add(typeFromHandle53, obj57 = new SimpleValueTargetProvider(array44, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider62.Add(typeof(IReferenceProvider), obj57);
		xamlServiceProvider62.Add(typeof(IRootObjectProvider), obj57);
		xamlServiceProvider62.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(380, 29)));
		object dark10 = staticResourceExtension105.ProvideValue(xamlServiceProvider62);
		appThemeBindingExtension10.Dark = dark10;
		staticResourceExtension43.Key = "LightError";
		StaticResourceExtension staticResourceExtension106 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider63 = new XamlServiceProvider();
		Type? typeFromHandle54 = typeof(IProvideValueTarget);
		object[] array45 = new object[0 + 8];
		array45[0] = appThemeBindingExtension10;
		array45[1] = label20;
		array45[2] = grid6;
		array45[3] = verticalStackLayout3;
		array45[4] = grid10;
		array45[5] = grid11;
		array45[6] = grid12;
		array45[7] = simpleMainPage;
		object obj58;
		xamlServiceProvider63.Add(typeFromHandle54, obj58 = new SimpleValueTargetProvider(array45, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider63.Add(typeof(IReferenceProvider), obj58);
		xamlServiceProvider63.Add(typeof(IRootObjectProvider), obj58);
		xamlServiceProvider63.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(380, 29)));
		object light10 = staticResourceExtension106.ProvideValue(xamlServiceProvider63);
		appThemeBindingExtension10.Light = light10;
		XamlServiceProvider xamlServiceProvider64 = new XamlServiceProvider();
		xamlServiceProvider64.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label20, Label.TextColorProperty));
		xamlServiceProvider64.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(380, 29)));
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider64);
		label20.SetBinding(Label.TextColorProperty, binding37);
		grid6.Children.Add(label20);
		label21.SetValue(Grid.ColumnProperty, 1);
		label21.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension34.Mode = BindingMode.OneWay;
		staticResourceExtension44.Key = "OBDReaderStatusConnectingToELMToTrueConverter";
		StaticResourceExtension staticResourceExtension107 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusConnectingToELMToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider65 = new XamlServiceProvider();
		Type? typeFromHandle55 = typeof(IProvideValueTarget);
		object[] array46 = new object[0 + 8];
		array46[0] = bindingExtension34;
		array46[1] = label21;
		array46[2] = grid6;
		array46[3] = verticalStackLayout3;
		array46[4] = grid10;
		array46[5] = grid11;
		array46[6] = grid12;
		array46[7] = simpleMainPage;
		object obj59;
		xamlServiceProvider65.Add(typeFromHandle55, obj59 = new SimpleValueTargetProvider(array46, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider65.Add(typeof(IReferenceProvider), obj59);
		xamlServiceProvider65.Add(typeof(IRootObjectProvider), obj59);
		xamlServiceProvider65.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(386, 29)));
		object converter11 = staticResourceExtension107.ProvideValue(xamlServiceProvider65);
		bindingExtension34.Converter = (IValueConverter)converter11;
		bindingExtension34.Path = "CurrentStatus";
		bindingExtension34.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension34.TypedBinding.Mode = bindingExtension34.Mode;
		bindingExtension34.TypedBinding.Converter = bindingExtension34.Converter;
		bindingExtension34.TypedBinding.ConverterParameter = bindingExtension34.ConverterParameter;
		bindingExtension34.TypedBinding.StringFormat = bindingExtension34.StringFormat;
		bindingExtension34.TypedBinding.Source = bindingExtension34.Source;
		bindingExtension34.TypedBinding.UpdateSourceEventName = bindingExtension34.UpdateSourceEventName;
		bindingExtension34.TypedBinding.FallbackValue = bindingExtension34.FallbackValue;
		bindingExtension34.TypedBinding.TargetNullValue = bindingExtension34.TargetNullValue;
		BindingBase typedBinding24 = bindingExtension34.TypedBinding;
		label21.SetBinding(VisualElement.IsVisibleProperty, typedBinding24);
		translateExtension19.Text = "main_StatusConnecting";
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		label21.SetBinding(Label.TextProperty, binding38);
		staticResourceExtension45.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension108 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider66 = new XamlServiceProvider();
		Type? typeFromHandle56 = typeof(IProvideValueTarget);
		object[] array47 = new object[0 + 8];
		array47[0] = appThemeBindingExtension11;
		array47[1] = label21;
		array47[2] = grid6;
		array47[3] = verticalStackLayout3;
		array47[4] = grid10;
		array47[5] = grid11;
		array47[6] = grid12;
		array47[7] = simpleMainPage;
		object obj60;
		xamlServiceProvider66.Add(typeFromHandle56, obj60 = new SimpleValueTargetProvider(array47, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider66.Add(typeof(IReferenceProvider), obj60);
		xamlServiceProvider66.Add(typeof(IRootObjectProvider), obj60);
		xamlServiceProvider66.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(388, 29)));
		object dark11 = staticResourceExtension108.ProvideValue(xamlServiceProvider66);
		appThemeBindingExtension11.Dark = dark11;
		staticResourceExtension46.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension109 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider67 = new XamlServiceProvider();
		Type? typeFromHandle57 = typeof(IProvideValueTarget);
		object[] array48 = new object[0 + 8];
		array48[0] = appThemeBindingExtension11;
		array48[1] = label21;
		array48[2] = grid6;
		array48[3] = verticalStackLayout3;
		array48[4] = grid10;
		array48[5] = grid11;
		array48[6] = grid12;
		array48[7] = simpleMainPage;
		object obj61;
		xamlServiceProvider67.Add(typeFromHandle57, obj61 = new SimpleValueTargetProvider(array48, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider67.Add(typeof(IReferenceProvider), obj61);
		xamlServiceProvider67.Add(typeof(IRootObjectProvider), obj61);
		xamlServiceProvider67.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(388, 29)));
		object light11 = staticResourceExtension109.ProvideValue(xamlServiceProvider67);
		appThemeBindingExtension11.Light = light11;
		XamlServiceProvider xamlServiceProvider68 = new XamlServiceProvider();
		xamlServiceProvider68.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label21, Label.TextColorProperty));
		xamlServiceProvider68.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(388, 29)));
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider68);
		label21.SetBinding(Label.TextColorProperty, binding39);
		grid6.Children.Add(label21);
		label22.SetValue(Grid.ColumnProperty, 1);
		label22.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension35.Mode = BindingMode.OneWay;
		staticResourceExtension47.Key = "OBDReaderStatusConnectedToELMToTrueConverter";
		StaticResourceExtension staticResourceExtension110 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusConnectedToELMToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider69 = new XamlServiceProvider();
		Type? typeFromHandle58 = typeof(IProvideValueTarget);
		object[] array49 = new object[0 + 8];
		array49[0] = bindingExtension35;
		array49[1] = label22;
		array49[2] = grid6;
		array49[3] = verticalStackLayout3;
		array49[4] = grid10;
		array49[5] = grid11;
		array49[6] = grid12;
		array49[7] = simpleMainPage;
		object obj62;
		xamlServiceProvider69.Add(typeFromHandle58, obj62 = new SimpleValueTargetProvider(array49, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider69.Add(typeof(IReferenceProvider), obj62);
		xamlServiceProvider69.Add(typeof(IRootObjectProvider), obj62);
		xamlServiceProvider69.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(395, 29)));
		object converter12 = staticResourceExtension110.ProvideValue(xamlServiceProvider69);
		bindingExtension35.Converter = (IValueConverter)converter12;
		bindingExtension35.Path = "CurrentStatus";
		bindingExtension35.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension35.TypedBinding.Mode = bindingExtension35.Mode;
		bindingExtension35.TypedBinding.Converter = bindingExtension35.Converter;
		bindingExtension35.TypedBinding.ConverterParameter = bindingExtension35.ConverterParameter;
		bindingExtension35.TypedBinding.StringFormat = bindingExtension35.StringFormat;
		bindingExtension35.TypedBinding.Source = bindingExtension35.Source;
		bindingExtension35.TypedBinding.UpdateSourceEventName = bindingExtension35.UpdateSourceEventName;
		bindingExtension35.TypedBinding.FallbackValue = bindingExtension35.FallbackValue;
		bindingExtension35.TypedBinding.TargetNullValue = bindingExtension35.TargetNullValue;
		BindingBase typedBinding25 = bindingExtension35.TypedBinding;
		label22.SetBinding(VisualElement.IsVisibleProperty, typedBinding25);
		translateExtension20.Text = "main_StatusConnected";
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		label22.SetBinding(Label.TextProperty, binding40);
		staticResourceExtension48.Key = "DarkSuccess";
		StaticResourceExtension staticResourceExtension111 = new StaticResourceExtension
		{
			Key = "DarkSuccess"
		};
		XamlServiceProvider xamlServiceProvider70 = new XamlServiceProvider();
		Type? typeFromHandle59 = typeof(IProvideValueTarget);
		object[] array50 = new object[0 + 8];
		array50[0] = appThemeBindingExtension12;
		array50[1] = label22;
		array50[2] = grid6;
		array50[3] = verticalStackLayout3;
		array50[4] = grid10;
		array50[5] = grid11;
		array50[6] = grid12;
		array50[7] = simpleMainPage;
		object obj63;
		xamlServiceProvider70.Add(typeFromHandle59, obj63 = new SimpleValueTargetProvider(array50, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider70.Add(typeof(IReferenceProvider), obj63);
		xamlServiceProvider70.Add(typeof(IRootObjectProvider), obj63);
		xamlServiceProvider70.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(397, 29)));
		object dark12 = staticResourceExtension111.ProvideValue(xamlServiceProvider70);
		appThemeBindingExtension12.Dark = dark12;
		staticResourceExtension49.Key = "LightSuccess";
		StaticResourceExtension staticResourceExtension112 = new StaticResourceExtension
		{
			Key = "LightSuccess"
		};
		XamlServiceProvider xamlServiceProvider71 = new XamlServiceProvider();
		Type? typeFromHandle60 = typeof(IProvideValueTarget);
		object[] array51 = new object[0 + 8];
		array51[0] = appThemeBindingExtension12;
		array51[1] = label22;
		array51[2] = grid6;
		array51[3] = verticalStackLayout3;
		array51[4] = grid10;
		array51[5] = grid11;
		array51[6] = grid12;
		array51[7] = simpleMainPage;
		object obj64;
		xamlServiceProvider71.Add(typeFromHandle60, obj64 = new SimpleValueTargetProvider(array51, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider71.Add(typeof(IReferenceProvider), obj64);
		xamlServiceProvider71.Add(typeof(IRootObjectProvider), obj64);
		xamlServiceProvider71.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(397, 29)));
		object light12 = staticResourceExtension112.ProvideValue(xamlServiceProvider71);
		appThemeBindingExtension12.Light = light12;
		XamlServiceProvider xamlServiceProvider72 = new XamlServiceProvider();
		xamlServiceProvider72.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label22, Label.TextColorProperty));
		xamlServiceProvider72.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(397, 29)));
		BindingBase binding41 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider72);
		label22.SetBinding(Label.TextColorProperty, binding41);
		grid6.Children.Add(label22);
		verticalStackLayout3.Children.Add(grid6);
		grid7.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		label23.SetValue(Grid.ColumnProperty, 0);
		translateExtension21.Text = "main_ECU_Connection";
		BindingBase binding42 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		label23.SetBinding(Label.TextProperty, binding42);
		grid7.Children.Add(label23);
		label24.SetValue(Grid.ColumnProperty, 1);
		label24.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension36.Mode = BindingMode.OneWay;
		staticResourceExtension50.Key = "OBDReaderStatusDisconnectedFromECUToTrueConverter";
		StaticResourceExtension staticResourceExtension113 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusDisconnectedFromECUToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider73 = new XamlServiceProvider();
		Type? typeFromHandle61 = typeof(IProvideValueTarget);
		object[] array52 = new object[0 + 8];
		array52[0] = bindingExtension36;
		array52[1] = label24;
		array52[2] = grid7;
		array52[3] = verticalStackLayout3;
		array52[4] = grid10;
		array52[5] = grid11;
		array52[6] = grid12;
		array52[7] = simpleMainPage;
		object obj65;
		xamlServiceProvider73.Add(typeFromHandle61, obj65 = new SimpleValueTargetProvider(array52, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider73.Add(typeof(IReferenceProvider), obj65);
		xamlServiceProvider73.Add(typeof(IRootObjectProvider), obj65);
		xamlServiceProvider73.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(408, 29)));
		object converter13 = staticResourceExtension113.ProvideValue(xamlServiceProvider73);
		bindingExtension36.Converter = (IValueConverter)converter13;
		bindingExtension36.Path = "CurrentStatus";
		bindingExtension36.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension36.TypedBinding.Mode = bindingExtension36.Mode;
		bindingExtension36.TypedBinding.Converter = bindingExtension36.Converter;
		bindingExtension36.TypedBinding.ConverterParameter = bindingExtension36.ConverterParameter;
		bindingExtension36.TypedBinding.StringFormat = bindingExtension36.StringFormat;
		bindingExtension36.TypedBinding.Source = bindingExtension36.Source;
		bindingExtension36.TypedBinding.UpdateSourceEventName = bindingExtension36.UpdateSourceEventName;
		bindingExtension36.TypedBinding.FallbackValue = bindingExtension36.FallbackValue;
		bindingExtension36.TypedBinding.TargetNullValue = bindingExtension36.TargetNullValue;
		BindingBase typedBinding26 = bindingExtension36.TypedBinding;
		label24.SetBinding(VisualElement.IsVisibleProperty, typedBinding26);
		translateExtension22.Text = "main_StatusDisconnected";
		BindingBase binding43 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		label24.SetBinding(Label.TextProperty, binding43);
		staticResourceExtension51.Key = "DarkError";
		StaticResourceExtension staticResourceExtension114 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider74 = new XamlServiceProvider();
		Type? typeFromHandle62 = typeof(IProvideValueTarget);
		object[] array53 = new object[0 + 8];
		array53[0] = appThemeBindingExtension13;
		array53[1] = label24;
		array53[2] = grid7;
		array53[3] = verticalStackLayout3;
		array53[4] = grid10;
		array53[5] = grid11;
		array53[6] = grid12;
		array53[7] = simpleMainPage;
		object obj66;
		xamlServiceProvider74.Add(typeFromHandle62, obj66 = new SimpleValueTargetProvider(array53, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider74.Add(typeof(IReferenceProvider), obj66);
		xamlServiceProvider74.Add(typeof(IRootObjectProvider), obj66);
		xamlServiceProvider74.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(410, 29)));
		object dark13 = staticResourceExtension114.ProvideValue(xamlServiceProvider74);
		appThemeBindingExtension13.Dark = dark13;
		staticResourceExtension52.Key = "LightError";
		StaticResourceExtension staticResourceExtension115 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider75 = new XamlServiceProvider();
		Type? typeFromHandle63 = typeof(IProvideValueTarget);
		object[] array54 = new object[0 + 8];
		array54[0] = appThemeBindingExtension13;
		array54[1] = label24;
		array54[2] = grid7;
		array54[3] = verticalStackLayout3;
		array54[4] = grid10;
		array54[5] = grid11;
		array54[6] = grid12;
		array54[7] = simpleMainPage;
		object obj67;
		xamlServiceProvider75.Add(typeFromHandle63, obj67 = new SimpleValueTargetProvider(array54, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider75.Add(typeof(IReferenceProvider), obj67);
		xamlServiceProvider75.Add(typeof(IRootObjectProvider), obj67);
		xamlServiceProvider75.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(410, 29)));
		object light13 = staticResourceExtension115.ProvideValue(xamlServiceProvider75);
		appThemeBindingExtension13.Light = light13;
		XamlServiceProvider xamlServiceProvider76 = new XamlServiceProvider();
		xamlServiceProvider76.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label24, Label.TextColorProperty));
		xamlServiceProvider76.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(410, 29)));
		BindingBase binding44 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider76);
		label24.SetBinding(Label.TextColorProperty, binding44);
		grid7.Children.Add(label24);
		label25.SetValue(Grid.ColumnProperty, 1);
		label25.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension37.Mode = BindingMode.OneWay;
		staticResourceExtension53.Key = "OBDReaderStatusConnectingToECUToTrueConverter";
		StaticResourceExtension staticResourceExtension116 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusConnectingToECUToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider77 = new XamlServiceProvider();
		Type? typeFromHandle64 = typeof(IProvideValueTarget);
		object[] array55 = new object[0 + 8];
		array55[0] = bindingExtension37;
		array55[1] = label25;
		array55[2] = grid7;
		array55[3] = verticalStackLayout3;
		array55[4] = grid10;
		array55[5] = grid11;
		array55[6] = grid12;
		array55[7] = simpleMainPage;
		object obj68;
		xamlServiceProvider77.Add(typeFromHandle64, obj68 = new SimpleValueTargetProvider(array55, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider77.Add(typeof(IReferenceProvider), obj68);
		xamlServiceProvider77.Add(typeof(IRootObjectProvider), obj68);
		xamlServiceProvider77.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(416, 29)));
		object converter14 = staticResourceExtension116.ProvideValue(xamlServiceProvider77);
		bindingExtension37.Converter = (IValueConverter)converter14;
		bindingExtension37.Path = "CurrentStatus";
		bindingExtension37.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension37.TypedBinding.Mode = bindingExtension37.Mode;
		bindingExtension37.TypedBinding.Converter = bindingExtension37.Converter;
		bindingExtension37.TypedBinding.ConverterParameter = bindingExtension37.ConverterParameter;
		bindingExtension37.TypedBinding.StringFormat = bindingExtension37.StringFormat;
		bindingExtension37.TypedBinding.Source = bindingExtension37.Source;
		bindingExtension37.TypedBinding.UpdateSourceEventName = bindingExtension37.UpdateSourceEventName;
		bindingExtension37.TypedBinding.FallbackValue = bindingExtension37.FallbackValue;
		bindingExtension37.TypedBinding.TargetNullValue = bindingExtension37.TargetNullValue;
		BindingBase typedBinding27 = bindingExtension37.TypedBinding;
		label25.SetBinding(VisualElement.IsVisibleProperty, typedBinding27);
		translateExtension23.Text = "main_StatusConnecting";
		BindingBase binding45 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		label25.SetBinding(Label.TextProperty, binding45);
		staticResourceExtension54.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension117 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider78 = new XamlServiceProvider();
		Type? typeFromHandle65 = typeof(IProvideValueTarget);
		object[] array56 = new object[0 + 8];
		array56[0] = appThemeBindingExtension14;
		array56[1] = label25;
		array56[2] = grid7;
		array56[3] = verticalStackLayout3;
		array56[4] = grid10;
		array56[5] = grid11;
		array56[6] = grid12;
		array56[7] = simpleMainPage;
		object obj69;
		xamlServiceProvider78.Add(typeFromHandle65, obj69 = new SimpleValueTargetProvider(array56, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider78.Add(typeof(IReferenceProvider), obj69);
		xamlServiceProvider78.Add(typeof(IRootObjectProvider), obj69);
		xamlServiceProvider78.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(418, 29)));
		object dark14 = staticResourceExtension117.ProvideValue(xamlServiceProvider78);
		appThemeBindingExtension14.Dark = dark14;
		staticResourceExtension55.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension118 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider79 = new XamlServiceProvider();
		Type? typeFromHandle66 = typeof(IProvideValueTarget);
		object[] array57 = new object[0 + 8];
		array57[0] = appThemeBindingExtension14;
		array57[1] = label25;
		array57[2] = grid7;
		array57[3] = verticalStackLayout3;
		array57[4] = grid10;
		array57[5] = grid11;
		array57[6] = grid12;
		array57[7] = simpleMainPage;
		object obj70;
		xamlServiceProvider79.Add(typeFromHandle66, obj70 = new SimpleValueTargetProvider(array57, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider79.Add(typeof(IReferenceProvider), obj70);
		xamlServiceProvider79.Add(typeof(IRootObjectProvider), obj70);
		xamlServiceProvider79.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(418, 29)));
		object light14 = staticResourceExtension118.ProvideValue(xamlServiceProvider79);
		appThemeBindingExtension14.Light = light14;
		XamlServiceProvider xamlServiceProvider80 = new XamlServiceProvider();
		xamlServiceProvider80.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label25, Label.TextColorProperty));
		xamlServiceProvider80.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(418, 29)));
		BindingBase binding46 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider80);
		label25.SetBinding(Label.TextColorProperty, binding46);
		grid7.Children.Add(label25);
		label26.SetValue(Grid.ColumnProperty, 1);
		label26.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension38.Mode = BindingMode.OneWay;
		staticResourceExtension56.Key = "OBDReaderStatusConnectedToECUToTrueConverter";
		StaticResourceExtension staticResourceExtension119 = new StaticResourceExtension
		{
			Key = "OBDReaderStatusConnectedToECUToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider81 = new XamlServiceProvider();
		Type? typeFromHandle67 = typeof(IProvideValueTarget);
		object[] array58 = new object[0 + 8];
		array58[0] = bindingExtension38;
		array58[1] = label26;
		array58[2] = grid7;
		array58[3] = verticalStackLayout3;
		array58[4] = grid10;
		array58[5] = grid11;
		array58[6] = grid12;
		array58[7] = simpleMainPage;
		object obj71;
		xamlServiceProvider81.Add(typeFromHandle67, obj71 = new SimpleValueTargetProvider(array58, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider81.Add(typeof(IReferenceProvider), obj71);
		xamlServiceProvider81.Add(typeof(IRootObjectProvider), obj71);
		xamlServiceProvider81.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(425, 29)));
		object converter15 = staticResourceExtension119.ProvideValue(xamlServiceProvider81);
		bindingExtension38.Converter = (IValueConverter)converter15;
		bindingExtension38.Path = "CurrentStatus";
		bindingExtension38.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension38.TypedBinding.Mode = bindingExtension38.Mode;
		bindingExtension38.TypedBinding.Converter = bindingExtension38.Converter;
		bindingExtension38.TypedBinding.ConverterParameter = bindingExtension38.ConverterParameter;
		bindingExtension38.TypedBinding.StringFormat = bindingExtension38.StringFormat;
		bindingExtension38.TypedBinding.Source = bindingExtension38.Source;
		bindingExtension38.TypedBinding.UpdateSourceEventName = bindingExtension38.UpdateSourceEventName;
		bindingExtension38.TypedBinding.FallbackValue = bindingExtension38.FallbackValue;
		bindingExtension38.TypedBinding.TargetNullValue = bindingExtension38.TargetNullValue;
		BindingBase typedBinding28 = bindingExtension38.TypedBinding;
		label26.SetBinding(VisualElement.IsVisibleProperty, typedBinding28);
		translateExtension24.Text = "main_StatusConnected";
		BindingBase binding47 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		label26.SetBinding(Label.TextProperty, binding47);
		staticResourceExtension57.Key = "DarkSuccess";
		StaticResourceExtension staticResourceExtension120 = new StaticResourceExtension
		{
			Key = "DarkSuccess"
		};
		XamlServiceProvider xamlServiceProvider82 = new XamlServiceProvider();
		Type? typeFromHandle68 = typeof(IProvideValueTarget);
		object[] array59 = new object[0 + 8];
		array59[0] = appThemeBindingExtension15;
		array59[1] = label26;
		array59[2] = grid7;
		array59[3] = verticalStackLayout3;
		array59[4] = grid10;
		array59[5] = grid11;
		array59[6] = grid12;
		array59[7] = simpleMainPage;
		object obj72;
		xamlServiceProvider82.Add(typeFromHandle68, obj72 = new SimpleValueTargetProvider(array59, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider82.Add(typeof(IReferenceProvider), obj72);
		xamlServiceProvider82.Add(typeof(IRootObjectProvider), obj72);
		xamlServiceProvider82.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(427, 29)));
		object dark15 = staticResourceExtension120.ProvideValue(xamlServiceProvider82);
		appThemeBindingExtension15.Dark = dark15;
		staticResourceExtension58.Key = "LightSuccess";
		StaticResourceExtension staticResourceExtension121 = new StaticResourceExtension
		{
			Key = "LightSuccess"
		};
		XamlServiceProvider xamlServiceProvider83 = new XamlServiceProvider();
		Type? typeFromHandle69 = typeof(IProvideValueTarget);
		object[] array60 = new object[0 + 8];
		array60[0] = appThemeBindingExtension15;
		array60[1] = label26;
		array60[2] = grid7;
		array60[3] = verticalStackLayout3;
		array60[4] = grid10;
		array60[5] = grid11;
		array60[6] = grid12;
		array60[7] = simpleMainPage;
		object obj73;
		xamlServiceProvider83.Add(typeFromHandle69, obj73 = new SimpleValueTargetProvider(array60, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider83.Add(typeof(IReferenceProvider), obj73);
		xamlServiceProvider83.Add(typeof(IRootObjectProvider), obj73);
		xamlServiceProvider83.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(427, 29)));
		object light15 = staticResourceExtension121.ProvideValue(xamlServiceProvider83);
		appThemeBindingExtension15.Light = light15;
		XamlServiceProvider xamlServiceProvider84 = new XamlServiceProvider();
		xamlServiceProvider84.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label26, Label.TextColorProperty));
		xamlServiceProvider84.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(427, 29)));
		BindingBase binding48 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider84);
		label26.SetBinding(Label.TextColorProperty, binding48);
		grid7.Children.Add(label26);
		verticalStackLayout3.Children.Add(grid7);
		grid10.Children.Add(verticalStackLayout3);
		grid9.SetValue(Grid.ColumnProperty, 1);
		grid9.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid8.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(new GridLength(7.0, GridUnitType.Star)), new ColumnDefinition(new GridLength(3.0, GridUnitType.Star))));
		grid8.SetValue(Grid.ColumnSpacingProperty, 5.0);
		staticResourceExtension59.Key = "OBDReaderDisconnectedStatusToTrue";
		StaticResourceExtension staticResourceExtension122 = new StaticResourceExtension
		{
			Key = "OBDReaderDisconnectedStatusToTrue"
		};
		XamlServiceProvider xamlServiceProvider85 = new XamlServiceProvider();
		Type? typeFromHandle70 = typeof(IProvideValueTarget);
		object[] array61 = new object[0 + 7];
		array61[0] = bindingExtension39;
		array61[1] = grid8;
		array61[2] = grid9;
		array61[3] = grid10;
		array61[4] = grid11;
		array61[5] = grid12;
		array61[6] = simpleMainPage;
		object obj74;
		xamlServiceProvider85.Add(typeFromHandle70, obj74 = new SimpleValueTargetProvider(array61, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider85.Add(typeof(IReferenceProvider), obj74);
		xamlServiceProvider85.Add(typeof(IRootObjectProvider), obj74);
		xamlServiceProvider85.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(438, 25)));
		object converter16 = staticResourceExtension122.ProvideValue(xamlServiceProvider85);
		bindingExtension39.Converter = (IValueConverter)converter16;
		bindingExtension39.Path = "CurrentStatus";
		bindingExtension39.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), (OBDDataReader P_0, OBDDataReaderStatus P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CurrentStatus = P_1;
			}
		}, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension39.TypedBinding.Mode = bindingExtension39.Mode;
		bindingExtension39.TypedBinding.Converter = bindingExtension39.Converter;
		bindingExtension39.TypedBinding.ConverterParameter = bindingExtension39.ConverterParameter;
		bindingExtension39.TypedBinding.StringFormat = bindingExtension39.StringFormat;
		bindingExtension39.TypedBinding.Source = bindingExtension39.Source;
		bindingExtension39.TypedBinding.UpdateSourceEventName = bindingExtension39.UpdateSourceEventName;
		bindingExtension39.TypedBinding.FallbackValue = bindingExtension39.FallbackValue;
		bindingExtension39.TypedBinding.TargetNullValue = bindingExtension39.TargetNullValue;
		BindingBase typedBinding29 = bindingExtension39.TypedBinding;
		grid8.SetBinding(VisualElement.IsVisibleProperty, typedBinding29);
		translateExtension25.Text = "main_BtnConnect";
		BindingBase binding49 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding49);
		settingsButton4.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension60.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension123 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider86 = new XamlServiceProvider();
		Type? typeFromHandle71 = typeof(IProvideValueTarget);
		object[] array62 = new object[0 + 7];
		array62[0] = settingsButton4;
		array62[1] = grid8;
		array62[2] = grid9;
		array62[3] = grid10;
		array62[4] = grid11;
		array62[5] = grid12;
		array62[6] = simpleMainPage;
		object obj75;
		xamlServiceProvider86.Add(typeFromHandle71, obj75 = new SimpleValueTargetProvider(array62, VisualElement.StyleProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider86.Add(typeof(IReferenceProvider), obj75);
		xamlServiceProvider86.Add(typeof(IRootObjectProvider), obj75);
		xamlServiceProvider86.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(442, 29)));
		object obj76 = staticResourceExtension123.ProvideValue(xamlServiceProvider86);
		settingsButton4.SetValue(VisualElement.StyleProperty, (obj76 == null || !typeof(BindingBase).IsAssignableFrom(obj76.GetType())) ? obj76 : obj76);
		settingsButton4.Tapped += simpleMainPage.btnConnect_Clicked;
		grid8.Children.Add(settingsButton4);
		translateExtension26.Text = "main_btnDemo";
		BindingBase binding50 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		settingsButton5.SetBinding(SettingsItemBase.TitleProperty, binding50);
		settingsButton5.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension61.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension124 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider87 = new XamlServiceProvider();
		Type? typeFromHandle72 = typeof(IProvideValueTarget);
		object[] array63 = new object[0 + 7];
		array63[0] = settingsButton5;
		array63[1] = grid8;
		array63[2] = grid9;
		array63[3] = grid10;
		array63[4] = grid11;
		array63[5] = grid12;
		array63[6] = simpleMainPage;
		object obj77;
		xamlServiceProvider87.Add(typeFromHandle72, obj77 = new SimpleValueTargetProvider(array63, VisualElement.StyleProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider87.Add(typeof(IReferenceProvider), obj77);
		xamlServiceProvider87.Add(typeof(IRootObjectProvider), obj77);
		xamlServiceProvider87.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(447, 29)));
		object obj78 = staticResourceExtension124.ProvideValue(xamlServiceProvider87);
		settingsButton5.SetValue(VisualElement.StyleProperty, (obj78 == null || !typeof(BindingBase).IsAssignableFrom(obj78.GetType())) ? obj78 : obj78);
		settingsButton5.Tapped += simpleMainPage.btnDemo_Clicked;
		grid8.Children.Add(settingsButton5);
		grid9.Children.Add(grid8);
		translateExtension27.Text = "main_BtnDisconnect";
		BindingBase binding51 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsButton6.SetBinding(SettingsItemBase.TitleProperty, binding51);
		staticResourceExtension62.Key = "OBDReaderDisconnectedStatusToFalse";
		StaticResourceExtension staticResourceExtension125 = new StaticResourceExtension
		{
			Key = "OBDReaderDisconnectedStatusToFalse"
		};
		XamlServiceProvider xamlServiceProvider88 = new XamlServiceProvider();
		Type? typeFromHandle73 = typeof(IProvideValueTarget);
		object[] array64 = new object[0 + 7];
		array64[0] = bindingExtension40;
		array64[1] = settingsButton6;
		array64[2] = grid9;
		array64[3] = grid10;
		array64[4] = grid11;
		array64[5] = grid12;
		array64[6] = simpleMainPage;
		object obj79;
		xamlServiceProvider88.Add(typeFromHandle73, obj79 = new SimpleValueTargetProvider(array64, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider88.Add(typeof(IReferenceProvider), obj79);
		xamlServiceProvider88.Add(typeof(IRootObjectProvider), obj79);
		xamlServiceProvider88.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(453, 25)));
		object converter17 = staticResourceExtension125.ProvideValue(xamlServiceProvider88);
		bindingExtension40.Converter = (IValueConverter)converter17;
		bindingExtension40.Path = "CurrentStatus";
		bindingExtension40.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), (OBDDataReader P_0, OBDDataReaderStatus P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CurrentStatus = P_1;
			}
		}, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
		});
		bindingExtension40.TypedBinding.Mode = bindingExtension40.Mode;
		bindingExtension40.TypedBinding.Converter = bindingExtension40.Converter;
		bindingExtension40.TypedBinding.ConverterParameter = bindingExtension40.ConverterParameter;
		bindingExtension40.TypedBinding.StringFormat = bindingExtension40.StringFormat;
		bindingExtension40.TypedBinding.Source = bindingExtension40.Source;
		bindingExtension40.TypedBinding.UpdateSourceEventName = bindingExtension40.UpdateSourceEventName;
		bindingExtension40.TypedBinding.FallbackValue = bindingExtension40.FallbackValue;
		bindingExtension40.TypedBinding.TargetNullValue = bindingExtension40.TargetNullValue;
		BindingBase typedBinding30 = bindingExtension40.TypedBinding;
		settingsButton6.SetBinding(VisualElement.IsVisibleProperty, typedBinding30);
		staticResourceExtension63.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension126 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider89 = new XamlServiceProvider();
		Type? typeFromHandle74 = typeof(IProvideValueTarget);
		object[] array65 = new object[0 + 6];
		array65[0] = settingsButton6;
		array65[1] = grid9;
		array65[2] = grid10;
		array65[3] = grid11;
		array65[4] = grid12;
		array65[5] = simpleMainPage;
		object obj80;
		xamlServiceProvider89.Add(typeFromHandle74, obj80 = new SimpleValueTargetProvider(array65, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, simpleMainPage));
		xamlServiceProvider89.Add(typeof(IReferenceProvider), obj80);
		xamlServiceProvider89.Add(typeof(IRootObjectProvider), obj80);
		xamlServiceProvider89.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(454, 25)));
		object obj81 = staticResourceExtension126.ProvideValue(xamlServiceProvider89);
		settingsButton6.SetValue(VisualElement.StyleProperty, (obj81 == null || !typeof(BindingBase).IsAssignableFrom(obj81.GetType())) ? obj81 : obj81);
		settingsButton6.Tapped += simpleMainPage.btnDisconnect_Clicked;
		grid9.Children.Add(settingsButton6);
		grid10.Children.Add(grid9);
		grid11.Children.Add(grid10);
		grid12.Children.Add(grid11);
		complexAdViewV.SetValue(Grid.RowProperty, 2);
		complexAdViewV.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid12.Children.Add(complexAdViewV);
		simpleMainPage.SetValue(ContentPage.ContentProperty, grid12);
	}
}
