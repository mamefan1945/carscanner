using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using __XamlGeneratedCode__;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.DriveCyclesV2.DB;
using CarScannerMaui.Garage;
using CarScannerMaui.InApp;
using CarScannerMaui.Localization;
using CarScannerMaui.OBD2;
using CarScannerMaui.Pages;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using MR.Gestures;

namespace CarScannerMaui;

[XamlFilePath("App.xaml")]
public class App : Application
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAppInitTasks_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public App _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			App app = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				switch (num)
				{
				default:
					LifecycleLogger.LogFire("AppInitTasks", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 630);
					goto case 0;
				case 0:
				case 1:
					try
					{
						if (num != 0)
						{
							if (num == 1)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
								goto IL_0103;
							}
							awaiter = DriveCycleDatabase.Instance.InitializeAsync().GetAwaiter();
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
						awaiter = CarRepository.Instance.InitializeAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0103;
						IL_0103:
						awaiter.GetResult();
					}
					catch (Exception)
					{
					}
					goto case 2;
				case 2:
					try
					{
						if (num != 2)
						{
							awaiter = GarageModel.ConvertJsonToDB().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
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
					catch (Exception)
					{
					}
					goto case 3;
				case 3:
					try
					{
						if (num != 3)
						{
							awaiter = DriveCycleV1ToV2Converter.ConvertAllFiles().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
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
					catch (Exception)
					{
					}
					goto case 4;
				case 4:
				{
					try
					{
						TaskAwaiter<int> awaiter2;
						if (num != 4)
						{
							awaiter2 = CarRepository.Instance.EnsureCarsIntegrityAsync().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter2.GetResult();
					}
					catch (Exception)
					{
					}
					HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "upd_profiles.db", "upd_brands.db", "profiles_ver.txt", "temp_profiles.db", "temp_brands.db", "temp_ver.txt" };
					string[] files = Directory.GetFiles(FileSystem.Current.CacheDirectory);
					foreach (string text in files)
					{
						if (text != null && Path.GetExtension(text) == ".cbz")
						{
							try
							{
								File.Delete(text);
							}
							catch (Exception)
							{
							}
						}
						if (text != null && Path.GetExtension(text) == ".csv")
						{
							try
							{
								File.Delete(text);
							}
							catch (Exception)
							{
							}
						}
						if (text != null && hashSet.Contains(Path.GetFileName(text)))
						{
							try
							{
								File.Delete(text);
							}
							catch (Exception)
							{
							}
						}
					}
					if (File.Exists(FileSystemHelper.GetLocalFilePath("drivecycles.bin.bak")))
					{
						try
						{
							File.Delete(FileSystemHelper.GetLocalFilePath("drivecycles.bin.bak"));
						}
						catch (Exception)
						{
						}
					}
					if (File.Exists(FileSystemHelper.GetLocalFilePathXF("drivecycles.bin.bak")))
					{
						try
						{
							File.Delete(FileSystemHelper.GetLocalFilePathXF("drivecycles.bin.bak"));
						}
						catch (Exception)
						{
						}
					}
					awaiter = DriveCycleRepository.Instance.FixDatabase().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
				}
				case 5:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					break;
				}
				awaiter.GetResult();
				app.InitTasksCompleted = true;
				app.InitTasksGate.Release();
				LifecycleLogger.LogFire("AppInitTasks", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 832);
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
	private struct _003CCheckRPSafeAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public App _003C_003E4__this;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			App app = _003C_003E4__this;
			try
			{
				TaskAwaiter<bool> awaiter;
				if (num != 0)
				{
					if ((uint)(num - 1) <= 1u)
					{
						goto IL_0080;
					}
					awaiter = app._checkRPGate.WaitAsync(0).GetAwaiter();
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
				if (awaiter.GetResult())
				{
					goto IL_0080;
				}
				goto end_IL_000e;
				IL_0080:
				try
				{
					TaskAwaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f7;
					}
					if (num == 2)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0158;
					}
					if (!SharedSettings.Current.DeveloperMode)
					{
						if (OperatingSystem.IsAndroid())
						{
							awaiter2 = app.d().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_00f7;
						}
						if (OperatingSystem.IsIOS())
						{
							awaiter2 = app.CheckRP_IOS().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0158;
						}
					}
					goto end_IL_0080;
					IL_00f7:
					awaiter2.GetResult();
					goto end_IL_0080;
					IL_0158:
					awaiter2.GetResult();
					end_IL_0080:;
				}
				catch (Exception ex)
				{
					try
					{
						ExceptionUtils.RecordLastException(ex, "App.CheckRPSafeAsync");
					}
					catch
					{
					}
				}
				finally
				{
					if (num < 0)
					{
						app._checkRPGate.Release();
					}
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckRP_DROID_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<RuKeyV2Result> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				}
				TaskAwaiter<RuKeyV2Result> awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cd;
				}
				if (SharedSettings.Current.AdsProductPurchased || !SharedSettings.Current.DeveloperMode)
				{
					awaiter = Task.Delay(5000).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0086;
				}
				goto end_IL_0007;
				IL_01cd:
				awaiter2.GetResult();
				goto end_IL_0007;
				IL_0086:
				awaiter.GetResult();
				if (PlatformHelper.AppMarket == Markets.RUS)
				{
					if (SharedSettings.Current.AdsProductPurchased || (!string.IsNullOrEmpty(SharedSettings.Current.PurchaseOrderId) && SharedSettings.Current.PurchaseOrderId.Length == 27))
					{
						if (SharedSettings.Current.PurchaseToken != PlatformHelper.DroidService.DevicePermanentID_DeviceID)
						{
							SharedSettings.Current.AdsProductPurchased = false;
							SharedSettings.Current.PurchaseOrderId = "";
							SharedSettings.Current.PurchaseProductId = "";
							SharedSettings.Current.PurchaseToken = "";
						}
						else
						{
							long ticks = DateTimeNowHelper.NowSafe.Ticks;
							if (new TimeSpan(ticks - SharedSettings.Current.LastTimeLicenceChecked) >= SharedSettings.Current.LicenseCheckPeriod || SharedSettings.Current.LastTimeLicenceChecked > ticks)
							{
								awaiter2 = PlatformHelper.DroidService.RuKeyActivatorV2_CheckAsync(SharedSettings.Current.PurchaseOrderId, RuKeyV2Action.Verify).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_01cd;
							}
						}
					}
				}
				else if (SharedSettings.Current.WhitelistDeviceActivated)
				{
					if (string.IsNullOrEmpty(SharedSettings.Current.WhitelistDeviceSN))
					{
						SharedSettings.Current.AdsProductPurchased = false;
						PlatformHelper.CommonService.GetNewInAppManagerInstance().Restore();
					}
				}
				else
				{
					PlatformHelper.CommonService.GetNewInAppManagerInstance().Restore();
				}
				end_IL_0007:;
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

	public static volatile bool IsActive = false;

	private Window? _androidWindow;

	private static ResourceDictionary DefaultFontSizes = new ResourceDictionary();

	private static string[] fontSizeNames = new string[5] { "HeaderFontSize", "SubheaderFontSize", "NormalFontSize", "SmallFontSize", "TinyFontSize" };

	private static OBDDataReader _obdreader;

	public volatile bool InitTasksCompleted;

	public SemaphoreSlim InitTasksGate = new SemaphoreSlim(0, 1);

	private readonly SemaphoreSlim _checkRPGate = new SemaphoreSlim(1, 1);

	public static FlowDirection CurrentFlowDirection => GetFlowDirection();

	public static App Instance { get; private set; }

	public static IServiceProvider ServiceProvider { get; set; }

	public static ILocalizationResourceManager LocalizationManager { get; private set; }

	public static OBDDataReader OBDReader
	{
		get
		{
			if (_obdreader == null)
			{
				_obdreader = new OBDDataReader();
				OBDReader.CurrentCarData.CreateEmptyPIDS();
			}
			return _obdreader;
		}
	}

	public static OBDReaderSimulator OBDSimulator => OBDReaderSimulator.Current;

	public static string CurrentLanguageCode => LocalizationManager.CurrentCulture.TwoLetterISOLanguageName;

	public static string Version => PlatformHelper.CommonService.AppVersion;

	public static string Build => PlatformHelper.CommonService.AppBuild;

	public string Title { get; internal set; } = "Car Scanner";

	public static string AppTitle
	{
		get
		{
			if (PlatformHelper.AppMarket == Markets.RUS)
			{
				if (SharedSettings.Current.AdsProductPurchased)
				{
					return "Car Scanner Rus Pro";
				}
				return "Car Scanner Rus";
			}
			if (SharedSettings.Current.AdsProductPurchased)
			{
				if (SharedSettings.Current.WhitelistDeviceActivated)
				{
					if (SharedSettings.Current.BTLEDeviceName == "CAR2LS ScanX")
					{
						return "Car Scanner // ScanX Edition";
					}
					return "Car Scanner // " + SharedSettings.Current.BTLEDeviceName;
				}
				return "Car Scanner Pro";
			}
			return "Car Scanner";
		}
	}

	public event EventHandler AppResumed;

	public event EventHandler AppSleeped;

	public event EventHandler AppStarted;

	public App(ILocalizationResourceManager localizationResourceManager)
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 34);
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		AppDomain.CurrentDomain.FirstChanceException += CurrentDomain_FirstChanceException;
		Instance = this;
		LocalizationManager = localizationResourceManager;
		SetLocalizationManagerCulture(SharedSettings.Current.Language);
		MR.Gestures.Settings.MsUntilTapped = 0;
		InitializeComponent();
		ExceptionUtils.CacheCrashMetadata();
		string[] array = fontSizeNames;
		foreach (string index in array)
		{
			DefaultFontSizes[index] = Resources[index];
		}
		ApplyFontSizePatch();
		UserAppTheme = SharedSettings.Current.InterfaceTheme;
		if (OperatingSystem.IsAndroid())
		{
			RequestedThemeChanged += (object? _, AppThemeChangedEventArgs _) =>
			{
				NavigationBarThemeManager.Apply();
			};
			SharedSettings.Current.PropertyChanged += (object? _, PropertyChangedEventArgs e2) =>
			{
				bool flag;
				switch (e2.PropertyName)
				{
				case "InterfaceTheme":
				case "AndroidRecolorNavBar":
				case "DashboardTheme":
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (flag)
				{
					NavigationBarThemeManager.Apply();
				}
			};
			DeviceDisplay.Current.MainDisplayInfoChanged += (object? _, DisplayInfoChangedEventArgs _) =>
			{
				NavigationBarThemeManager.Apply();
			};
		}
		a();
	}

	private void CurrentDomain_FirstChanceException(object? sender, FirstChanceExceptionEventArgs e)
	{
		if (e == null || e.Exception == null)
		{
			return;
		}
		try
		{
			if (OperatingSystem.IsAndroid() && PlatformHelper.DroidService.IsDnsResolutionException(e.Exception))
			{
				LifecycleLogger.Log(e.Exception.ToStringLightWithInnerExceptions(), "CurrentDomain_FirstChanceException", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 136, writeToLog: true);
			}
		}
		catch
		{
		}
	}

	private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
	{
	}

	private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		try
		{
			LifecycleLogger.LogFire("CurrentDomain_UnhandledException", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 157);
		}
		catch
		{
		}
		if (e.ExceptionObject is UserRefusedEULAException || !(e.ExceptionObject is Exception ex))
		{
			return;
		}
		try
		{
			string? stackTrace = ex.StackTrace;
			if (stackTrace != null && stackTrace.Contains("com.google.android.gms.ads"))
			{
				return;
			}
			string message = ex.Message;
			if (message != null && message.Contains("android.os.DeadSystemException"))
			{
				return;
			}
		}
		catch
		{
		}
		ExceptionUtils.RecordLastException(ex, "CurrentDomain_UnhandledException");
	}

	public static FlowDirection GetFlowDirection()
	{
		if (!(LocalizationManager?.CurrentCulture ?? LocalizationManager?.DefaultCulture ?? CultureInfo.CurrentUICulture).TextInfo.IsRightToLeft)
		{
			return FlowDirection.LeftToRight;
		}
		return FlowDirection.RightToLeft;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		bool flag = OperatingSystem.IsAndroid();
		if (flag && _androidWindow != null)
		{
			IWindowReusePolicy obj = activationState?.Context.Services.GetService(typeof(IWindowReusePolicy)) as IWindowReusePolicy;
			if (obj != null && obj.CanReuse(_androidWindow))
			{
				LifecycleLogger.Log($"[WINDOW] Reusing Window={_androidWindow.GetHashCode()}, Shell={_androidWindow.Page?.GetHashCode()}, CurrentPage={(_androidWindow.Page as AppShell)?.CurrentPage?.GetType().Name}, RegisteredWindows={Windows.Count}", "CreateWindow", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 265, writeToLog: true);
				return _androidWindow;
			}
			LifecycleLogger.Log($"[WINDOW] Existing Window cannot be reused. Window={_androidWindow.GetHashCode()}, RegisteredWindows={Windows.Count}. Creating a separate Window.", "CreateWindow", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 275, writeToLog: true);
		}
		Page page = CreateInitialRootPage();
		page.FlowDirection = GetFlowDirection();
		Window window = new Window(new AppShell(page));
		if (flag)
		{
			window.Activated += (object? _, EventArgs _) =>
			{
				IsActive = true;
				NavigationBarThemeManager.Apply();
			};
			window.Deactivated += (object? _, EventArgs _) =>
			{
				IsActive = false;
			};
			if (_androidWindow == null)
			{
				_androidWindow = window;
			}
			LifecycleLogger.Log($"[WINDOW] Created Window={window.GetHashCode()}, Shell={window.Page?.GetHashCode()}, Primary={window == _androidWindow}", "CreateWindow", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 306, writeToLog: true);
		}
		return window;
	}

	private static Page CreateInitialRootPage()
	{
		if (!string.IsNullOrEmpty(SharedSettings.Current.LastException))
		{
			return new CrashPage();
		}
		if (SharedSettings.Current.FirstTimeLaunch)
		{
			if (PlatformHelper.AppMarket == Markets.RUS)
			{
				return new WelcomePage_EULA();
			}
			return new WelcomePage_Language();
		}
		return new SimpleMainPage();
	}

	internal NavigationPage CreateCrashReportPage()
	{
		return new NavigationPage(new CrashPage())
		{
			BarBackgroundColor = Color.FromHex("#0072bc"),
			BarTextColor = Colors.White
		};
	}

	protected override void OnStart()
	{
		LifecycleLogger.LogFire("OnStart", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 368);
		IsActive = true;
		base.OnStart();
		AppStarted?.Invoke(this, EventArgs.Empty);
		b();
		LifecycleLogger.LogFire("OnStart", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 373);
	}

	protected override void OnSleep()
	{
		LifecycleLogger.LogFire("OnSleep", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 381);
		IsActive = false;
		DriveCycleRecorderV2.Instance.SaveCurrentSync();
		AppSleeped?.Invoke(this, EventArgs.Empty);
		LifecycleLogger.LogFire("OnSleep", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 389);
		base.OnSleep();
	}

	protected override void OnResume()
	{
		LifecycleLogger.LogFire("OnResume", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 398);
		IsActive = true;
		base.OnResume();
		AppResumed?.Invoke(this, EventArgs.Empty);
		NavigationBarThemeManager.Apply();
		b();
		if (OperatingSystem.IsAndroid() && GetCurrentPage() is ConnectionPermissionsPage connectionPermissionsPage)
		{
			connectionPermissionsPage?.AndroidUpdatePermissionsStatus();
		}
		LifecycleLogger.LogFire("OnResume", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\App.xaml.cs", 411);
	}

	public void RaiseOnAppResumed()
	{
		AppResumed?.Invoke(this, EventArgs.Empty);
	}

	public static Page? GetCurrentPage()
	{
		IReadOnlyList<Window> readOnlyList = Application.Current?.Windows;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return null;
		}
		if (readOnlyList.FirstOrDefault((Window window) => window.IsActivated)?.Page is AppShell appShell)
		{
			return appShell.CurrentPage;
		}
		if (readOnlyList.Count == 1 && readOnlyList[0].Page is AppShell appShell2)
		{
			return appShell2.CurrentPage;
		}
		return null;
	}

	public static void SetLocalizationManagerCulture(int id)
	{
		if (LocalizationManager != null)
		{
			CultureInfo cultureInfo = ((PlatformHelper.AppMarket == Markets.RUS) ? LanguageCatalog.GetCulture(2, LocalizationManager.DefaultCulture) : LanguageCatalog.GetCulture(id, LocalizationManager.DefaultCulture));
			if (!string.Equals(LocalizationManager.CurrentCulture?.Name, cultureInfo.Name, StringComparison.OrdinalIgnoreCase))
			{
				LocalizationManager.CurrentCulture = cultureInfo;
				LanguageCatalog.NotifyCultureChanged();
			}
		}
	}

	public static void SetLanguageById(int id)
	{
		SetLocalizationManagerCulture(id);
		OBDReader.CurrentCarData.CreateEmptyPIDS();
		CustomPIDViewModel.ReloadAll();
		FlowDirection flowDirection = GetFlowDirection();
		if (Application.Current?.Windows == null)
		{
			return;
		}
		foreach (Window window in Application.Current.Windows)
		{
			Page page = window.Page;
			if (page == null)
			{
				continue;
			}
			if (page.FlowDirection != flowDirection)
			{
				page.FlowDirection = flowDirection;
			}
			if (!(page is Shell { CurrentPage: var currentPage } shell))
			{
				continue;
			}
			if (currentPage != null && currentPage.FlowDirection != flowDirection)
			{
				currentPage.FlowDirection = flowDirection;
			}
			if (shell.Navigation == null)
			{
				continue;
			}
			foreach (Page item in shell.Navigation.NavigationStack)
			{
				if (item != null && item.FlowDirection != flowDirection)
				{
					item.FlowDirection = flowDirection;
				}
			}
		}
	}

	public static void ApplyFontSizePatch()
	{
		if (DefaultFontSizes == null || Instance == null)
		{
			return;
		}
		string[] array = fontSizeNames;
		foreach (string index in array)
		{
			double num2 = (double)DefaultFontSizes[index];
			num2 += (double)SharedSettings.Current.FontSizePatch;
			if (num2 < 1.0)
			{
				num2 = 1.0;
			}
			if ((double)Instance.Resources[index] != num2)
			{
				Instance.Resources[index] = num2;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CAppInitTasks_003Ed__62))]
	[BabelProtect]
	public Task a()
	{
		_003CAppInitTasks_003Ed__62 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.c(69);
			int num2 = -9;
			while (true)
			{
				num2 ^= 0x4B;
				while (true)
				{
					IL_0037:
					int num3 = af.c(55);
					while (true)
					{
						switch (num3 ^ 0x41)
						{
						case 71:
							break;
						default:
							goto IL_0037;
						case 69:
							goto IL_0041;
						case 70:
							goto IL_004d;
						}
						break;
						IL_004d:
						switch (num2)
						{
						case -68:
							break;
						default:
							goto IL_0062;
						case -70:
							goto end_IL_0016;
						case -69:
							goto IL_0075;
						}
						goto IL_000f;
						IL_0075:
						switch (num)
						{
						case 64:
							goto IL_0098;
						case 65:
							goto IL_00ae;
						case 66:
							goto IL_00c3;
						case 67:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -15;
						break;
						IL_00c3:
						stateMachine._003C_003E4__this = this;
						num = 121;
						goto IL_000f;
						IL_00ae:
						stateMachine._003C_003E1__state = -1;
						num = al.ab(72);
						goto IL_000f;
						IL_0098:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 123;
						goto IL_000f;
						IL_0041:
						num2 = al.ab(66);
						num3 = 6;
						continue;
						IL_0062:
						num3 = 4;
						continue;
						IL_000f:
						num ^= 0x38;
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

	[BabelProtect]
	private void b()
	{
		c();
	}

	[AsyncStateMachine(typeof(_003CCheckRPSafeAsync_003Ed__65))]
	[BabelProtect]
	private Task c()
	{
		_003CCheckRPSafeAsync_003Ed__65 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = al.ab(68);
			int num2 = 10;
			while (true)
			{
				num2 ^= 0x46;
				while (true)
				{
					IL_003a:
					int num3 = al.ab(73);
					while (true)
					{
						switch (num3 ^ 0x49)
						{
						case -73:
							break;
						default:
							goto IL_003a;
						case -75:
							goto IL_0044;
						case -74:
							goto IL_0051;
						}
						break;
						IL_0051:
						switch (num2)
						{
						case 76:
							break;
						default:
							goto IL_0066;
						case 74:
							goto IL_006d;
						case 75:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case -69:
							goto IL_00a0;
						case -68:
							goto IL_00b6;
						case -67:
							goto IL_00c6;
						case -66:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 13;
						break;
						IL_00c6:
						stateMachine._003C_003E4__this = this;
						num = -5;
						goto IL_0012;
						IL_00b6:
						stateMachine._003C_003E1__state = -1;
						num = -4;
						goto IL_0012;
						IL_00a0:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -7;
						goto IL_0012;
						IL_0044:
						num2 = al.ab(75);
						num3 = -2;
						continue;
						IL_0066:
						num3 = -4;
						continue;
						IL_0012:
						num ^= 0x47;
						goto IL_0044;
					}
					break;
				}
				continue;
				end_IL_0019:
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckRP_DROID_003Ed__66))]
	[BabelProtect]
	private Task d()
	{
		_003CCheckRP_DROID_003Ed__66 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = al.ac(77);
			int num2 = 27;
			while (true)
			{
				num2 ^= 0x4F;
				while (true)
				{
					IL_0037:
					int num3 = al.ac(78);
					while (true)
					{
						switch (num3 ^ 0x52)
						{
						case -75:
							break;
						default:
							goto IL_0037;
						case -77:
							goto IL_0041;
						case -76:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case 84:
							break;
						default:
							goto IL_0056;
						case 82:
							goto end_IL_0016;
						case 83:
							goto IL_0077;
						}
						goto IL_000f;
						IL_0077:
						switch (num)
						{
						case 67:
							goto IL_0096;
						case 68:
							goto IL_00ab;
						case 69:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 29;
						break;
						IL_00ab:
						stateMachine._003C_003E1__state = -1;
						num = 2;
						goto IL_000f;
						IL_0096:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 4;
						goto IL_000f;
						IL_005b:
						num2 = al.ac(84);
						num3 = -25;
						continue;
						IL_0056:
						num3 = -26;
						continue;
						IL_000f:
						num ^= 0x41;
						goto IL_005b;
					}
					break;
				}
				continue;
				end_IL_0016:
				break;
			}
		}
	}

	private async Task CheckRP_IOS()
	{
		if (!SharedSettings.Current.AdsProductPurchased && SharedSettings.Current.DeveloperMode)
		{
			return;
		}
		long checkStartedTicks = DateTimeNowHelper.NowSafe.Ticks;
		if (SharedSettings.Current.WhitelistDeviceActivated)
		{
			if (string.IsNullOrEmpty(SharedSettings.Current.WhitelistDeviceSN))
			{
				await PlatformHelper.IOSService.StoreReceiptParser_LoadReceipt();
				SharedSettings.Current.LastTimeLicenceChecked = checkStartedTicks;
			}
		}
		else if (!(new TimeSpan(checkStartedTicks - SharedSettings.Current.LastTimeLicenceChecked) < SharedSettings.Current.LicenseCheckPeriod) || SharedSettings.Current.LastTimeLicenceChecked > checkStartedTicks)
		{
			await PlatformHelper.IOSService.StoreReceiptParser_LoadReceipt();
			SharedSettings.Current.LastTimeLicenceChecked = checkStartedTicks;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		ResourceDictionary resourceDictionary2 = new ResourceDictionary();
		ResourceDictionary resourceDictionary3 = new ResourceDictionary();
		bool flag = true;
		bool flag2 = false;
		double num = 40.0;
		string value = "■";
		BoolToNegativeConverter value2 = new BoolToNegativeConverter();
		Type typeFromHandle = typeof(bool);
		bool flag3 = true;
		bool flag4 = false;
		bool[] value3 = new bool[2] { flag3, flag4 };
		ResourceDictionary resourceDictionary4 = new ResourceDictionary();
		App app;
		NameScope value4 = (NameScope)(NameScope.GetNameScope(app = this) ?? new NameScope());
		NameScope.SetNameScope(app, value4);
		app.Resources = resourceDictionary4;
		Uri uri = new Uri("Resources/Styles/Colors.xaml;assembly=CarScannerMaui", UriKind.RelativeOrAbsolute);
		resourceDictionary.SetAndCreateSource<__Type2A56C2B96E47DC11>(uri);
		resourceDictionary.Source = uri;
		resourceDictionary4.MergedDictionaries.Add(resourceDictionary);
		Uri uri2 = new Uri("Resources/Styles/FontSizes.xaml;assembly=CarScannerMaui", UriKind.RelativeOrAbsolute);
		resourceDictionary2.SetAndCreateSource<__Type01D0167FE861C021>(uri2);
		resourceDictionary2.Source = uri2;
		resourceDictionary4.MergedDictionaries.Add(resourceDictionary2);
		Uri uri3 = new Uri("Resources/Styles/Styles.xaml;assembly=CarScannerMaui", UriKind.RelativeOrAbsolute);
		resourceDictionary3.SetAndCreateSource<__Type1DEF684178D9688F>(uri3);
		resourceDictionary3.Source = uri3;
		resourceDictionary4.MergedDictionaries.Add(resourceDictionary3);
		resourceDictionary4.Add("TrueValue", flag);
		resourceDictionary4.Add("FalseValue", flag2);
		resourceDictionary4.Add("ColorBoxFontSize", num);
		resourceDictionary4.Add("ColorSquare", value);
		resourceDictionary4.Add("BoolToNegativeConverter", value2);
		resourceDictionary4.Add("BoolArray", value3);
		app.Resources = resourceDictionary4;
	}
}
