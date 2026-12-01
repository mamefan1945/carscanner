using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Newtonsoft.Json;

namespace CarScannerMaui.Controls;

[XamlFilePath("Controls\\ComplexAdViewV2.xaml")]
public class ComplexAdViewV2 : ContentView
{
	private enum AdViewStates
	{
		Default,
		Rus,
		AdMob
	}

	private sealed class RusAdConfig
	{
		public string? Title { get; set; }

		public string? Url { get; set; }

		public string? Erid { get; set; }
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public ComplexAdViewV2 _003C_003E4__this;

		public RusAdConfig cfg;

		internal void _003CInitializeAsync_003Eb__0()
		{
			if (!_003C_003E4__this._resourcesFreed)
			{
				_003C_003E4__this.eridLabel.Text = "Erid: " + cfg.Erid;
				_003C_003E4__this.RusTitleLabel.Text = cfg.Title;
				_003C_003E4__this.rusUrl = cfg.Url;
				_003C_003E4__this.RusContainer.IsVisible = true;
				_003C_003E4__this.HeaderGrid.IsVisible = true;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckIsRusStage1_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				TaskAwaiter<bool> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				}
				if (PlatformHelper.AppMarket != Markets.Rustore && PlatformHelper.AppMarket != Markets.RUS)
				{
					if (z.g() && z.i())
					{
						awaiter = z.a().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_007f;
					}
					goto IL_008c;
				}
				result = true;
				goto end_IL_0007;
				IL_007f:
				if (!awaiter.GetResult())
				{
					goto IL_008c;
				}
				result = true;
				goto end_IL_0007;
				IL_008c:
				result = false;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CEnsureRusConfigAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<RusAdConfig> _003C_003Et__builder;

		public ComplexAdViewV2 _003C_003E4__this;

		private TaskAwaiter<RusAdConfig?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ComplexAdViewV2 complexAdViewV = _003C_003E4__this;
			RusAdConfig s_rusConfigCached;
			try
			{
				TaskAwaiter<RusAdConfig> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b2;
				}
				if (ComplexAdViewV2.s_rusConfigCached == null)
				{
					object s_cacheLock = ComplexAdViewV2.s_cacheLock;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(s_cacheLock, ref lockTaken);
						if (s_rusConfigTask == null)
						{
							s_rusConfigTask = d(complexAdViewV.RusConfigUrl);
						}
					}
					finally
					{
						if (num < 0 && lockTaken)
						{
							Monitor.Exit(s_cacheLock);
						}
					}
					awaiter = s_rusConfigTask.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00b2;
				}
				s_rusConfigCached = ComplexAdViewV2.s_rusConfigCached;
				goto end_IL_000e;
				IL_00b2:
				ComplexAdViewV2.s_rusConfigCached = awaiter.GetResult();
				s_rusConfigCached = ComplexAdViewV2.s_rusConfigCached;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(s_rusConfigCached);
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
	private struct _003CFetchRusConfigAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<RusAdConfig> _003C_003Et__builder;

		public string url;

		private CancellationTokenSource _003Ccts_003E5__2;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			RusAdConfig result;
			try
			{
				if (num == 0)
				{
					goto IL_0034;
				}
				LifecycleLogger.LogFire("FetchRusConfigAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Controls\\ComplexAdViewV2.xaml.cs", 182);
				if (!string.IsNullOrWhiteSpace(url))
				{
					goto IL_0034;
				}
				result = null;
				goto end_IL_0007;
				IL_0034:
				try
				{
					if (num != 0)
					{
						_003Ccts_003E5__2 = new CancellationTokenSource(TimeSpan.FromSeconds(6L));
					}
					try
					{
						TaskAwaiter<string> awaiter;
						if (num != 0)
						{
							awaiter = s_http.GetStringAsync(url, _003Ccts_003E5__2.Token).GetAwaiter();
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
						string result2 = awaiter.GetResult();
						if (string.IsNullOrWhiteSpace(result2))
						{
							result = null;
						}
						else
						{
							RusAdConfig rusAdConfig = JsonConvert.DeserializeObject<RusAdConfig>(result2);
							result = ((rusAdConfig != null && !string.IsNullOrWhiteSpace(rusAdConfig.Title) && !string.IsNullOrWhiteSpace(rusAdConfig.Url)) ? rusAdConfig : null);
						}
					}
					finally
					{
						if (num < 0 && _003Ccts_003E5__2 != null)
						{
							((IDisposable)_003Ccts_003E5__2).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					LifecycleLogger.Log(ex.ToString(), "FetchRusConfigAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Controls\\ComplexAdViewV2.xaml.cs", 202);
					result = null;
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
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CInitializeAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ComplexAdViewV2 _003C_003E4__this;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		private bool _003Crus_003E5__2;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private TaskAwaiter<RusAdConfig?> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ComplexAdViewV2 complexAdViewV = _003C_003E4__this;
			try
			{
				TaskAwaiter<bool> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				TaskAwaiter<RusAdConfig> awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass14_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (!complexAdViewV._resourcesFreed)
				{
					_003Crus_003E5__2 = false;
					awaiter = complexAdViewV.b().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_000e;
				IL_019b:
				if (!complexAdViewV._resourcesFreed && !_003Crus_003E5__2)
				{
					complexAdViewV.RusContainer.IsVisible = false;
					complexAdViewV.CreateBanner();
				}
				goto end_IL_000e;
				IL_009c:
				bool result = awaiter.GetResult();
				if (!complexAdViewV._resourcesFreed)
				{
					if (result)
					{
						awaiter2 = complexAdViewV.c().GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_010e;
					}
					goto IL_019b;
				}
				goto end_IL_000e;
				IL_010e:
				RusAdConfig result2 = awaiter2.GetResult();
				_003C_003E8__1.cfg = result2;
				if (!complexAdViewV._resourcesFreed)
				{
					if (_003C_003E8__1.cfg != null && !string.IsNullOrWhiteSpace(_003C_003E8__1.cfg.Title) && !string.IsNullOrWhiteSpace(_003C_003E8__1.cfg.Url))
					{
						_003Crus_003E5__2 = true;
						complexAdViewV.CurrentState = AdViewStates.Rus;
						complexAdViewV.bannerView = new ContentView();
						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (!_003C_003E8__1._003C_003E4__this._resourcesFreed)
							{
								_003C_003E8__1._003C_003E4__this.eridLabel.Text = "Erid: " + _003C_003E8__1.cfg.Erid;
								_003C_003E8__1._003C_003E4__this.RusTitleLabel.Text = _003C_003E8__1.cfg.Title;
								_003C_003E8__1._003C_003E4__this.rusUrl = _003C_003E8__1.cfg.Url;
								_003C_003E8__1._003C_003E4__this.RusContainer.IsVisible = true;
								_003C_003E8__1._003C_003E4__this.HeaderGrid.IsVisible = true;
							}
						});
					}
					goto IL_019b;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private AdViewStates CurrentState;

	private static RusAdConfig? s_rusConfigCached;

	private static Task<RusAdConfig?>? s_rusConfigTask;

	private static readonly object s_cacheLock = new object();

	private static readonly HttpClient s_http = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(5L)
	};

	private bool _resourcesFreed;

	private Action? _unsubscribeBannerEvents;

	private bool wasLoaded;

	private string rusUrl = "";

	private View bannerView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private TapGestureRecognizer mainTapGestureRecognizer;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid HeaderGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label HeaderLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid BodyGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label BuyProContainer;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid RusContainer;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label RusTitleLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label eridLabel;

	public string RusConfigUrl
	{
		get
		{
			string text = PlatformHelper.AppMarket.ToString().Replace(" ", "").ToLowerInvariant();
			return "https://node4.carscanner.info/rads/" + text + "/rads.json";
		}
	}

	public ComplexAdViewV2()
	{
		InitializeComponent();
		if (!SharedSettings.Current.AdsProductPurchased)
		{
			Loaded += ComplexAdViewV2_Loaded;
		}
	}

	private async void ComplexAdViewV2_Loaded(object? sender, EventArgs e)
	{
		if (_resourcesFreed || SharedSettings.Current.AdsProductPurchased || wasLoaded)
		{
			return;
		}
		wasLoaded = true;
		try
		{
			await a();
		}
		catch (Exception)
		{
		}
	}

	private void CreateBanner()
	{
		if (_resourcesFreed)
		{
			return;
		}
		bool flag = false;
		if (SharedSettings.Current.Language == 2 || App.CurrentLanguageCode == "ru" || App.CurrentLanguageCode == "RU")
		{
			flag = true;
		}
		if (!flag && (PlatformHelper.AppMarket == Markets.AppStore || PlatformHelper.AppMarket == Markets.GooglePlay))
		{
			IAdmobView banner = PlatformHelper.CommonService.CreateBanner();
			banner.OnBannerAdFailedToLoad += Banner_OnBannerAdFailedToLoad;
			banner.OnBannerAdLoaded += Banner_OnBannerAdLoaded;
			_unsubscribeBannerEvents = () =>
			{
				banner.OnBannerAdFailedToLoad -= Banner_OnBannerAdFailedToLoad;
				banner.OnBannerAdLoaded -= Banner_OnBannerAdLoaded;
			};
			bannerView = (View)banner;
			Grid.SetRow((BindableObject)bannerView, 0);
			BodyGrid.Add(bannerView);
		}
		else
		{
			bannerView = new ContentView();
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__14))]
	[BabelProtect]
	private Task a()
	{
		_003CInitializeAsync_003Ed__14 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.c(71);
			int num2 = -11;
			while (true)
			{
				num2 ^= 0x7B;
				while (true)
				{
					IL_003a:
					int num3 = af.d(101);
					while (true)
					{
						switch (num3 ^ 0x73)
						{
						case 126:
							break;
						default:
							goto IL_003a;
						case 124:
							goto IL_0044;
						case 125:
							goto IL_005e;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case -114:
							break;
						default:
							goto IL_0059;
						case -116:
							goto IL_006d;
						case -115:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case -117:
							goto IL_00a0;
						case -116:
							goto IL_00b0;
						case -115:
							goto IL_00c6;
						case -114:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -10;
						break;
						IL_00c6:
						stateMachine._003C_003E1__state = -1;
						num = af.e(120);
						goto IL_0012;
						IL_00b0:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -5;
						goto IL_0012;
						IL_00a0:
						stateMachine._003C_003E4__this = this;
						num = -8;
						goto IL_0012;
						IL_005e:
						num2 = al.ac(87);
						num3 = 13;
						continue;
						IL_0059:
						num3 = 14;
						continue;
						IL_0012:
						num ^= 0x75;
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

	[AsyncStateMachine(typeof(_003CCheckIsRusStage1_003Ed__15))]
	[BabelProtect]
	private Task<bool> b()
	{
		_003CCheckIsRusStage1_003Ed__15 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = al.ac(82);
			int num2 = 2;
			while (true)
			{
				num2 ^= 0x75;
				while (true)
				{
					IL_0037:
					int num3 = af.d(99);
					while (true)
					{
						switch (num3 ^ 0x76)
						{
						case 122:
							break;
						default:
							goto IL_0037;
						case 120:
							goto IL_0041;
						case 121:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case 119:
							break;
						default:
							goto IL_0056;
						case 117:
							goto end_IL_0016;
						case 118:
							goto IL_0076;
						}
						goto IL_000f;
						IL_0076:
						switch (num)
						{
						case 117:
							goto IL_0094;
						case 118:
							goto IL_00a3;
						case 119:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 0;
						break;
						IL_00a3:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 4;
						goto IL_000f;
						IL_0094:
						stateMachine._003C_003E1__state = -1;
						num = 5;
						goto IL_000f;
						IL_005b:
						num2 = af.d(93);
						num3 = 12;
						continue;
						IL_0056:
						num3 = 15;
						continue;
						IL_000f:
						num ^= 0x73;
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

	[AsyncStateMachine(typeof(_003CEnsureRusConfigAsync_003Ed__18))]
	[BabelProtect]
	private Task<RusAdConfig?> c()
	{
		_003CEnsureRusConfigAsync_003Ed__18 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<RusAdConfig>.Create();
		while (true)
		{
			int num = af.d(100);
			int num2 = 6;
			while (true)
			{
				num2 ^= 0x7C;
				while (true)
				{
					IL_003a:
					int num3 = af.d(97);
					while (true)
					{
						switch (num3 ^ 0x78)
						{
						case -113:
							break;
						default:
							goto IL_003a;
						case -115:
							goto IL_0044;
						case -114:
							goto IL_0051;
						}
						break;
						IL_0051:
						switch (num2)
						{
						case 122:
							break;
						default:
							goto IL_0066;
						case 120:
							goto IL_006d;
						case 121:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 119:
							goto IL_009b;
						case 120:
							goto IL_00aa;
						case 121:
							goto IL_00b9;
						case 122:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 5;
						break;
						IL_00b9:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 0;
						goto IL_0012;
						IL_00aa:
						stateMachine._003C_003E1__state = -1;
						num = 3;
						goto IL_0012;
						IL_009b:
						stateMachine._003C_003E4__this = this;
						num = 2;
						goto IL_0012;
						IL_0044:
						num2 = af.d(91);
						num3 = -9;
						continue;
						IL_0066:
						num3 = -11;
						continue;
						IL_0012:
						num ^= 0x7A;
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

	[AsyncStateMachine(typeof(_003CFetchRusConfigAsync_003Ed__19))]
	[BabelProtect]
	private static Task<RusAdConfig?> d(string url)
	{
		_003CFetchRusConfigAsync_003Ed__19 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<RusAdConfig>.Create();
		while (true)
		{
			int num = af.c(59);
			int num2 = -15;
			while (true)
			{
				num2 ^= 0x77;
				while (true)
				{
					IL_003a:
					int num3 = af.d(104);
					while (true)
					{
						switch (num3 ^ 0x7C)
						{
						case -118:
							break;
						default:
							goto IL_003a;
						case -120:
							goto IL_0044;
						case -119:
							goto IL_0051;
						}
						break;
						IL_0051:
						switch (num2)
						{
						case -122:
							break;
						default:
							goto IL_0066;
						case -124:
							goto IL_006d;
						case -123:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 115:
							goto IL_00a0;
						case 116:
							goto IL_00b5;
						case 117:
							goto IL_00ca;
						case 118:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -14;
						break;
						IL_00ca:
						stateMachine._003C_003E1__state = -1;
						num = 7;
						goto IL_0012;
						IL_00b5:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 5;
						goto IL_0012;
						IL_00a0:
						stateMachine.url = url;
						num = al.ac(82);
						goto IL_0012;
						IL_0044:
						num2 = al.ac(90);
						num3 = -10;
						continue;
						IL_0066:
						num3 = -12;
						continue;
						IL_0012:
						num ^= 0x73;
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

	private void Banner_OnBannerAdLoaded(object? sender, EventArgs e)
	{
		if (!_resourcesFreed)
		{
			LifecycleLogger.LogFire("Banner_OnBannerAdLoaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Controls\\ComplexAdViewV2.xaml.cs", 220);
			CurrentState = AdViewStates.AdMob;
			BuyProContainer.IsVisible = false;
			HeaderGrid.IsVisible = true;
		}
	}

	private void Banner_OnBannerAdFailedToLoad(object? sender, string e)
	{
		if (!_resourcesFreed)
		{
			LifecycleLogger.LogFire("Banner_OnBannerAdFailedToLoad", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Controls\\ComplexAdViewV2.xaml.cs", 231);
			CurrentState = AdViewStates.Default;
			BuyProContainer.IsVisible = true;
		}
	}

	private async void mainTapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (_resourcesFreed)
		{
			return;
		}
		LifecycleLogger.LogFire("mainTapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Controls\\ComplexAdViewV2.xaml.cs", 241);
		IsEnabled = false;
		InputTransparent = true;
		switch (CurrentState)
		{
		case AdViewStates.Default:
			try
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
				await Task.Delay(2000);
			}
			catch (Exception)
			{
			}
			break;
		case AdViewStates.Rus:
			try
			{
				await Launcher.OpenAsync(rusUrl);
				await Task.Delay(2000);
			}
			catch
			{
			}
			break;
		}
		if (!_resourcesFreed)
		{
			IsEnabled = true;
			InputTransparent = false;
		}
	}

	public void FreeResources()
	{
		if (!MainThread.IsMainThread)
		{
			throw new InvalidOperationException("ComplexAdViewV2.FreeResources must run on the UI thread.");
		}
		if (_resourcesFreed)
		{
			return;
		}
		_resourcesFreed = true;
		Loaded -= ComplexAdViewV2_Loaded;
		try
		{
			_unsubscribeBannerEvents?.Invoke();
		}
		finally
		{
			_unsubscribeBannerEvents = null;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("mainTapGestureRecognizer")]
	[MemberNotNull("HeaderGrid")]
	[MemberNotNull("HeaderLabel")]
	[MemberNotNull("BodyGrid")]
	[MemberNotNull("BuyProContainer")]
	[MemberNotNull("RusContainer")]
	[MemberNotNull("RusTitleLabel")]
	[MemberNotNull("eridLabel")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Grid grid = new Grid();
		DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Grid grid2 = new Grid();
		Grid grid3 = new Grid();
		DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		AutoFitTwoLinesBehavior autoFitTwoLinesBehavior = new AutoFitTwoLinesBehavior();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		AutoFitTwoLinesBehavior autoFitTwoLinesBehavior2 = new AutoFitTwoLinesBehavior();
		Label label3 = new Label();
		DynamicResourceExtension dynamicResourceExtension3 = new DynamicResourceExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		Label label4 = new Label();
		Grid grid4 = new Grid();
		Grid grid5 = new Grid();
		Grid grid6 = new Grid();
		ComplexAdViewV2 complexAdViewV;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(complexAdViewV = this) ?? new NameScope());
		NameScope.SetNameScope(complexAdViewV, nameScope);
		grid6.transientNamescope = nameScope;
		tapGestureRecognizer.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("mainTapGestureRecognizer", (object)tapGestureRecognizer);
		if (tapGestureRecognizer.StyleId == null)
		{
			tapGestureRecognizer.StyleId = "mainTapGestureRecognizer";
		}
		grid3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("HeaderGrid", (object)grid3);
		if (grid3.StyleId == null)
		{
			grid3.StyleId = "HeaderGrid";
		}
		grid.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("HeaderLabel", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "HeaderLabel";
		}
		grid2.transientNamescope = nameScope;
		grid5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("BodyGrid", (object)grid5);
		if (grid5.StyleId == null)
		{
			grid5.StyleId = "BodyGrid";
		}
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("BuyProContainer", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "BuyProContainer";
		}
		grid4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("RusContainer", (object)grid4);
		if (grid4.StyleId == null)
		{
			grid4.StyleId = "RusContainer";
		}
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("RusTitleLabel", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "RusTitleLabel";
		}
		label4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("eridLabel", (object)label4);
		if (label4.StyleId == null)
		{
			label4.StyleId = "eridLabel";
		}
		mainTapGestureRecognizer = tapGestureRecognizer;
		HeaderGrid = grid3;
		HeaderLabel = label;
		BodyGrid = grid5;
		BuyProContainer = label2;
		RusContainer = grid4;
		RusTitleLabel = label3;
		eridLabel = label4;
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = grid6;
		array[1] = complexAdViewV;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[3] { nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(9, 11)));
		object obj2 = staticResourceExtension16.ProvideValue(xamlServiceProvider);
		grid6.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		grid6.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		tapGestureRecognizer.Tapped += complexAdViewV.mainTapGestureRecognizer_Tapped;
		grid6.GestureRecognizers.Add(tapGestureRecognizer);
		grid3.SetValue(Grid.RowProperty, 0);
		grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		grid3.SetValue(Grid.ColumnSpacingProperty, 3.0);
		grid3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension2.Key = "DarkDivider";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "DarkDivider"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = appThemeBindingExtension;
		array2[1] = grid;
		array2[2] = grid3;
		array2[3] = grid6;
		array2[4] = complexAdViewV;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 17)));
		object dark = staticResourceExtension17.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension3.Key = "LightDivider";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "LightDivider"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = appThemeBindingExtension;
		array3[1] = grid;
		array3[2] = grid3;
		array3[3] = grid6;
		array3[4] = complexAdViewV;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle3, obj4 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 17)));
		object light = staticResourceExtension18.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		xamlServiceProvider4.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 17)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		grid.SetBinding(VisualElement.BackgroundColorProperty, binding);
		grid.SetValue(VisualElement.HeightRequestProperty, 1.0);
		grid.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid3.Children.Add(grid);
		label.SetValue(Grid.ColumnProperty, 1);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		dynamicResourceExtension.Key = "TinyFontSize";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 17)));
		DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		((IDynamicResourceHandler)label).SetDynamicResource(Label.FontSizeProperty, dynamicResource.Key);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label.SetValue(VisualElement.OpacityProperty, 0.7);
		translateExtension.Text = "inapp_Ads";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		staticResourceExtension4.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = appThemeBindingExtension2;
		array4[1] = label;
		array4[2] = grid3;
		array4[3] = grid6;
		array4[4] = complexAdViewV;
		object obj5;
		xamlServiceProvider6.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		object dark2 = staticResourceExtension19.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension5.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = appThemeBindingExtension2;
		array5[1] = label;
		array5[2] = grid3;
		array5[3] = grid6;
		array5[4] = complexAdViewV;
		object obj6;
		xamlServiceProvider7.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		object light2 = staticResourceExtension20.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider8);
		label.SetBinding(Label.TextColorProperty, binding3);
		label.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Center);
		grid3.Children.Add(label);
		grid2.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension6.Key = "DarkDivider";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "DarkDivider"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = appThemeBindingExtension3;
		array6[1] = grid2;
		array6[2] = grid3;
		array6[3] = grid6;
		array6[4] = complexAdViewV;
		object obj7;
		xamlServiceProvider9.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 17)));
		object dark3 = staticResourceExtension21.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension7.Key = "LightDivider";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "LightDivider"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = appThemeBindingExtension3;
		array7[1] = grid2;
		array7[2] = grid3;
		array7[3] = grid6;
		array7[4] = complexAdViewV;
		object obj8;
		xamlServiceProvider10.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 17)));
		object light3 = staticResourceExtension22.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 17)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider11);
		grid2.SetBinding(VisualElement.BackgroundColorProperty, binding4);
		grid2.SetValue(VisualElement.HeightRequestProperty, 1.0);
		grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid3.Children.Add(grid2);
		grid6.Children.Add(grid3);
		grid5.SetValue(Grid.RowProperty, 1);
		grid5.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto)));
		label2.SetValue(Grid.RowProperty, 0);
		dynamicResourceExtension2.Key = "HeaderFontSize";
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 17)));
		DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider12);
		((IDynamicResourceHandler)label2).SetDynamicResource(Label.FontSizeProperty, dynamicResource2.Key);
		label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		label2.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		translateExtension2.Text = "inapp_UpgradeToPro";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding5);
		staticResourceExtension8.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension4;
		array8[1] = label2;
		array8[2] = grid5;
		array8[3] = grid6;
		array8[4] = complexAdViewV;
		object obj9;
		xamlServiceProvider13.Add(typeFromHandle8, obj9 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 17)));
		object dark4 = staticResourceExtension23.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension9.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = appThemeBindingExtension4;
		array9[1] = label2;
		array9[2] = grid5;
		array9[3] = grid6;
		array9[4] = complexAdViewV;
		object obj10;
		xamlServiceProvider14.Add(typeFromHandle9, obj10 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 17)));
		object light4 = staticResourceExtension24.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 17)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label2.SetBinding(Label.TextColorProperty, binding6);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		autoFitTwoLinesBehavior.SetValue(AutoFitTwoLinesBehavior.MaxFontSizeProperty, 18.0);
		autoFitTwoLinesBehavior.SetValue(AutoFitTwoLinesBehavior.MinFontSizeProperty, 8.0);
		((ICollection<Behavior>)label2.GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)autoFitTwoLinesBehavior);
		grid5.Children.Add(label2);
		grid4.SetValue(Grid.RowProperty, 0);
		staticResourceExtension10.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = appThemeBindingExtension5;
		array10[1] = grid4;
		array10[2] = grid5;
		array10[3] = grid6;
		array10[4] = complexAdViewV;
		object obj11;
		xamlServiceProvider16.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 17)));
		object dark5 = staticResourceExtension25.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension5.Dark = dark5;
		staticResourceExtension11.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = appThemeBindingExtension5;
		array11[1] = grid4;
		array11[2] = grid5;
		array11[3] = grid6;
		array11[4] = complexAdViewV;
		object obj12;
		xamlServiceProvider17.Add(typeFromHandle11, obj12 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 17)));
		object light5 = staticResourceExtension26.ProvideValue(xamlServiceProvider17);
		appThemeBindingExtension5.Light = light5;
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		xamlServiceProvider18.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid4, VisualElement.BackgroundColorProperty));
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 17)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider18);
		grid4.SetBinding(VisualElement.BackgroundColorProperty, binding7);
		grid4.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		label3.SetValue(Label.FontSizeProperty, 18.0);
		label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label3.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		staticResourceExtension12.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 6];
		array12[0] = appThemeBindingExtension6;
		array12[1] = label3;
		array12[2] = grid4;
		array12[3] = grid5;
		array12[4] = grid6;
		array12[5] = complexAdViewV;
		object obj13;
		xamlServiceProvider19.Add(typeFromHandle12, obj13 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 21)));
		object dark6 = staticResourceExtension27.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension13.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 6];
		array13[0] = appThemeBindingExtension6;
		array13[1] = label3;
		array13[2] = grid4;
		array13[3] = grid5;
		array13[4] = grid6;
		array13[5] = complexAdViewV;
		object obj14;
		xamlServiceProvider20.Add(typeFromHandle13, obj14 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 21)));
		object light6 = staticResourceExtension28.ProvideValue(xamlServiceProvider20);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		xamlServiceProvider21.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label3, Label.TextColorProperty));
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 21)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider21);
		label3.SetBinding(Label.TextColorProperty, binding8);
		label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		autoFitTwoLinesBehavior2.SetValue(AutoFitTwoLinesBehavior.MaxFontSizeProperty, 18.0);
		autoFitTwoLinesBehavior2.SetValue(AutoFitTwoLinesBehavior.MinFontSizeProperty, 8.0);
		((ICollection<Behavior>)label3.GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)autoFitTwoLinesBehavior2);
		grid4.Children.Add(label3);
		dynamicResourceExtension3.Key = "TinyFontSize";
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 21)));
		DynamicResource dynamicResource3 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider22);
		((IDynamicResourceHandler)label4).SetDynamicResource(Label.FontSizeProperty, dynamicResource3.Key);
		label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		label4.SetValue(VisualElement.InputTransparentProperty, true);
		referenceExtension.Name = "RusTitleLabel";
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 6];
		array14[0] = bindingExtension;
		array14[1] = label4;
		array14[2] = grid4;
		array14[3] = grid5;
		array14[4] = grid6;
		array14[5] = complexAdViewV;
		object obj15;
		xamlServiceProvider23.Add(typeFromHandle14, obj15 = new SimpleValueTargetProvider(array14, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj15);
		object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider23);
		bindingExtension.Source = source;
		bindingExtension.Path = "IsVisible";
		bindingExtension.TypedBinding = new TypedBinding<ComplexAdViewV2, bool>((ComplexAdViewV2 P_0) => (P_0 != null) ? (P_0.IsVisible, true) : default((bool, bool)), (ComplexAdViewV2 P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsVisible = P_1;
			}
		}, new Tuple<Func<ComplexAdViewV2, object>, string>[1]
		{
			new Tuple<Func<ComplexAdViewV2, object>, string>((ComplexAdViewV2 P_0) => P_0, "IsVisible")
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
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding);
		label4.SetValue(VisualElement.OpacityProperty, 0.7);
		staticResourceExtension14.Key = "DarkTextSecondary";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "DarkTextSecondary"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 6];
		array15[0] = appThemeBindingExtension7;
		array15[1] = label4;
		array15[2] = grid4;
		array15[3] = grid5;
		array15[4] = grid6;
		array15[5] = complexAdViewV;
		object obj16;
		xamlServiceProvider24.Add(typeFromHandle15, obj16 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
		object dark7 = staticResourceExtension29.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension7.Dark = dark7;
		staticResourceExtension15.Key = "LightTextSecondary";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "LightTextSecondary"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 6];
		array16[0] = appThemeBindingExtension7;
		array16[1] = label4;
		array16[2] = grid4;
		array16[3] = grid5;
		array16[4] = grid6;
		array16[5] = complexAdViewV;
		object obj17;
		xamlServiceProvider25.Add(typeFromHandle16, obj17 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, complexAdViewV));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
		object light7 = staticResourceExtension30.ProvideValue(xamlServiceProvider25);
		appThemeBindingExtension7.Light = light7;
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		xamlServiceProvider26.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label4, Label.TextColorProperty));
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider26);
		label4.SetBinding(Label.TextColorProperty, binding9);
		label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		grid4.Children.Add(label4);
		grid5.Children.Add(grid4);
		grid6.Children.Add(grid5);
		complexAdViewV.SetValue(ContentView.ContentProperty, grid6);
	}
}
