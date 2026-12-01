using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CommunityToolkit.Maui.Behaviors;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Newtonsoft.Json;

namespace CarScannerMaui.InApp;

[XamlFilePath("InApp\\InAppPurchasePageV2.xaml")]
public class InAppPurchasePageV2 : ContentPagePlus
{
	private enum Platforms
	{
		DroidGP,
		DroidHuawei,
		iOS,
		RuStore
	}

	private enum UserActions
	{
		None,
		RequestProducts,
		StartPurchase,
		RestorePurchases
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public InAppPurchasePageV2 _003C_003E4__this;

		public bool showButton;

		internal async Task? _003CSetRusPurchase_003Eb__0()
		{
			try
			{
				if (await HttpDownloader.Get(new string[2]
				{
					"https://node2.carscanner.info/droidruspurchasehint/" + App.Version,
					"https://node3.carscanner.info/droidruspurchasehint/" + App.Version
				}, 15) == "1")
				{
					showButton = true;
				}
			}
			catch (Exception)
			{
			}
		}

		internal bool _003CSetRusPurchase_003Eb__1()
		{
			return _003C_003E4__this.btnDroidRusPurchase.IsVisible = showButton;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckIsCSRusPurchaseAllowed_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		private bool _003Cresult_003E5__2;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num != 0)
				{
					_003Cresult_003E5__2 = false;
				}
				try
				{
					TaskAwaiter<string> awaiter;
					if (num != 0)
					{
						awaiter = HttpDownloader.Get(new string[2]
						{
							"https://node2.carscanner.info/droidruspurchasehint/" + App.Version,
							"https://node3.carscanner.info/droidruspurchasehint/" + App.Version
						}, 5).GetAwaiter();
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
					if (awaiter.GetResult() == "1")
					{
						_003Cresult_003E5__2 = true;
					}
				}
				catch (Exception)
				{
				}
				result = _003Cresult_003E5__2;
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
	private struct _003CCheckIsRusAndSetInterface_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public InAppPurchasePageV2 _003C_003E4__this;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private TaskAwaiter<bool?> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			InAppPurchasePageV2 CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			bool result;
			try
			{
				TaskAwaiter<bool?> awaiter2;
				TaskAwaiter<bool> awaiter;
				bool flag;
				bool flag2;
				switch (num)
				{
				default:
					LifecycleLogger.LogFire("CheckIsRusAndSetInterface", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 703);
					if (!z.g() || !z.i())
					{
						break;
					}
					awaiter = a().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_009c;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				case 2:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0178;
					}
					IL_0178:
					flag = awaiter.GetResult();
					goto IL_0181;
					IL_0181:
					if (!flag)
					{
						break;
					}
					MainThreadHelper.InvokeOnMainThread(async () =>
					{
						CS_0024_003C_003E8__locals4.ruDetected = true;
						CS_0024_003C_003E8__locals4.contentStack.IsVisible = false;
						CS_0024_003C_003E8__locals4.rusContentStack.IsVisible = true;
						await CS_0024_003C_003E8__locals4.e();
					});
					result = true;
					goto end_IL_000e;
					IL_010e:
					flag2 = awaiter2.GetResult() == true;
					goto IL_0120;
					IL_009c:
					if (!awaiter.GetResult())
					{
						break;
					}
					flag2 = SharedSettings.Current.DroidGPCheckCurrencyR;
					if (flag2)
					{
						awaiter2 = z.k().GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_010e;
					}
					goto IL_0120;
					IL_0120:
					flag = flag2;
					if (!flag)
					{
						awaiter = z.a().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0178;
					}
					goto IL_0181;
				}
				result = false;
				end_IL_000e:;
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
	private struct _003CLoadProductsRus_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public InAppPurchasePageV2 _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			InAppPurchasePageV2 CS_0024_003C_003E8__locals3 = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				LifecycleLogger.LogFire("LoadProductsRus", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 732);
				if (OperatingSystem.IsAndroid() && (PlatformHelper.AppMarket == Markets.GooglePlay || PlatformHelper.AppMarket == Markets.RUS))
				{
					awaiter = Task.Run(async () =>
					{
						try
						{
							InAppPurchasePageV2 inAppPurchasePageV = CS_0024_003C_003E8__locals3;
							string text = "https://node2.carscanner.info/p/ru.json";
							string text2 = "https://node3.carscanner.info/p/ru.json";
							string text3 = "https://www.carscanner.info/p/ru.json";
							Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(await HttpDownloader.Get(new string[3] { text, text2, text3 }, 15));
							_ = dictionary["price"];
							string purchaseDetailsShort = dictionary["details"];
							string purchaseBtnLabel = dictionary["purchaseButton"];
							string text4 = dictionary["price_list"];
							string[] prices = text4.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
							MainThread.BeginInvokeOnMainThread(() =>
							{
								inAppPurchasePageV.panelNewStylePurchaseButtonsRus.Children.Clear();
								for (int num2 = 0; num2 < prices.Length; num2++)
								{
									string arg = prices[num2];
									string title = string.Format(purchaseBtnLabel, arg);
									SettingsButton settingsButton = new SettingsButton
									{
										Style = (Style)Application.Current.Resources["ApplySettingsButton"],
										ClassId = (num2 + 1).ToString(),
										Title = title,
										IsEnabled = true
									};
									settingsButton.Tapped += inAppPurchasePageV.btnPurchaseRus_Clicked;
									inAppPurchasePageV.panelNewStylePurchaseButtonsRus.Children.Add(settingsButton);
								}
								inAppPurchasePageV.lbPurchaseDetailsShort.Text = purchaseDetailsShort;
								inAppPurchasePageV.activityFrame.IsVisible = false;
								inAppPurchasePageV.activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
							});
						}
						catch (Exception)
						{
							MainThread.BeginInvokeOnMainThread(async () =>
							{
								await CS_0024_003C_003E8__locals3.DisplayAlert("Ошибка!", Translate.GetString("inapp_rus_ErrorConnectionFail"), "OK");
								if (App.GetCurrentPage() == CS_0024_003C_003E8__locals3)
								{
									await AppNavigation.GoBackAsync();
								}
							});
						}
					}).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0099;
				}
				goto end_IL_000e;
				IL_0099:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnProductsReceived_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public List<IProduct> _products;

		public InAppPurchasePageV2 _003C_003E4__this;

		public string DebugString;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			InAppPurchasePageV2 inAppPurchasePageV = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0204;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025f;
				}
				if (_products.Count <= 0)
				{
					string format = Translate.GetString("inapp_PurchaseCantGetProductsTitle");
					format = string.Format(format, inAppPurchasePageV.GetStoreName());
					if (PlatformHelper.AppMarket == Markets.HMS && DebugString != null && DebugString.Contains("60050: account not logged in"))
					{
						format = Translate.GetString("inapp_huawei_NotLoggedIn") + "\n" + format;
					}
					if (PlatformHelper.AppMarket == Markets.Rustore && DebugString != null && DebugString.Contains("RuStore User Not Authorized", StringComparison.OrdinalIgnoreCase))
					{
						DebugString = "Сначала зайдите в свою учетную запись (авторизуйтесь) в приложении RuStore!";
					}
					inAppPurchasePageV.WasLoaded = false;
					awaiter = inAppPurchasePageV.DisplayAlert(format, Translate.GetString("inapp_PurchaseCantGetProductsText") + "\n" + DebugString, "OK").GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0204;
				}
				inAppPurchasePageV.products.Clear();
				List<IProduct>.Enumerator enumerator = _products.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						IProduct p2 = enumerator.Current;
						if (inAppPurchasePageV.product_ids.Any((string text) => text == p2.ProductID))
						{
							inAppPurchasePageV.products.Add(p2);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				inAppPurchasePageV.CreatePurchaseButtons(_products);
				inAppPurchasePageV.WasLoaded = true;
				inAppPurchasePageV.contentStack.IsVisible = true;
				inAppPurchasePageV.activityFrame.IsVisible = false;
				inAppPurchasePageV.activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
				if (inAppPurchasePageV.RestoreOnAppear)
				{
					inAppPurchasePageV.RestoreOnAppear = false;
					inAppPurchasePageV.btnRestore_Clicked(inAppPurchasePageV.btnRestore2, EventArgs.Empty);
				}
				goto end_IL_000e;
				IL_0204:
				awaiter.GetResult();
				awaiter = AppNavigation.GoBackAsync().GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_025f;
				IL_025f:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestProducts_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public InAppPurchasePageV2 _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			InAppPurchasePageV2 CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals11.product_ids.Clear();
					awaiter = Task.Run(async () =>
					{
						MainThreadHelper.InvokeOnMainThread(() =>
						{
							CS_0024_003C_003E8__locals11.activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + Translate.GetString("inapp_LoadingIDs");
						});
						string[] array = new string[4] { "https://carscanner.cc/p/", "https://node4.carscanner.info/p/", "https://node2.carscanner.info/p/", "https://node3.carscanner.info/p/" };
						if (PlatformHelper.AppMarket == Markets.HMS)
						{
							array = new string[5] { "https://carscanner.cc/p/", "https://node3.carscanner.info/p/", "https://node2.carscanner.info/p/", "https://www.carscanner.info/p/", "https://node4.carscanner.info/p/" };
						}
						for (int num2 = 0; num2 < array.Length; num2++)
						{
							array[num2] = string.Concat(str1: PlatformHelper.AppMarket switch
							{
								Markets.AppStore => "iosv2.json", 
								Markets.HMS => "hms.json", 
								Markets.Rustore => "rustore.json", 
								Markets.GooglePlay => "droidv2.json", 
								Markets.RUS => "ru.json", 
								_ => throw new NotImplementedException("Unknown market"), 
							}, str0: array[num2]);
						}
						Func<string, string, bool> verifyData = (string uri, string input) =>
						{
							try
							{
								if (string.IsNullOrEmpty(input) || input == "[]")
								{
									throw new ArgumentException("input");
								}
								JsonConvert.DeserializeObject<List<string>>(input);
								return true;
							}
							catch (Exception)
							{
								return false;
							}
						};
						string value = await HttpDownloader.Get(array, 7, verifyData);
						bool flag = false;
						if (!string.IsNullOrEmpty(value))
						{
							try
							{
								CS_0024_003C_003E8__locals11.product_ids = JsonConvert.DeserializeObject<List<string>>(value);
								flag = true;
							}
							catch (Exception)
							{
								flag = false;
							}
						}
						if (!flag && await z.j())
						{
							switch (PlatformHelper.AppMarket)
							{
							case Markets.AppStore:
								CS_0024_003C_003E8__locals11.product_ids = new List<string> { "ovz.CarScanner.ProS6M", "ovz.CarScanner.ProS1Y", "ovz.CarScanner.ProL4" };
								break;
							case Markets.HMS:
								CS_0024_003C_003E8__locals11.product_ids = new List<string> { "ovz.carscanner.s1m", "ovz.carscanner.s1y", "ovz.carscanner.pro3" };
								break;
							case Markets.Rustore:
								CS_0024_003C_003E8__locals11.product_ids = new List<string> { "ovz.carscanner.pro3" };
								break;
							case Markets.GooglePlay:
								CS_0024_003C_003E8__locals11.product_ids = new List<string> { "ovz.carscanner.s3m", "ovz.carscanner.s1y", "ovz.carscanner.pro3" };
								break;
							}
						}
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
				CS_0024_003C_003E8__locals11.activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + Translate.GetString("inapp_LoadingPrices") + " (" + CS_0024_003C_003E8__locals11.product_ids.Count + ")";
				CS_0024_003C_003E8__locals11.manager.RequestProductData(CS_0024_003C_003E8__locals11.product_ids);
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
	private struct _003CSetRusPurchase_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public InAppPurchasePageV2 _003C_003E4__this;

		private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			InAppPurchasePageV2 inAppPurchasePageV = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				bool flag;
				TaskAwaiter<bool> awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0177;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass27_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					LifecycleLogger.LogFire("SetRusPurchase", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 477);
					if (!OperatingSystem.IsIOS())
					{
						goto IL_00d0;
					}
					flag = z.g() && z.i();
					if (!flag)
					{
						goto IL_00c1;
					}
					awaiter2 = z.a().GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				flag = awaiter2.GetResult();
				goto IL_00c1;
				IL_0177:
				awaiter.GetResult();
				if (PlatformHelper.AppMarket == Markets.HMS)
				{
					MainThread.InvokeOnMainThreadAsync(() => _003C_003E8__1._003C_003E4__this.btnDroidRusPurchase.IsVisible = _003C_003E8__1.showButton);
				}
				goto end_IL_000e;
				IL_00d0:
				if (OperatingSystem.IsAndroid() && PlatformHelper.DroidService.Resources_Configuration_Locale_Country == "RU" && App.CurrentLanguageCode == "ru")
				{
					_003C_003E8__1.showButton = false;
					awaiter = Task.Run(async () =>
					{
						try
						{
							if (await HttpDownloader.Get(new string[2]
							{
								"https://node2.carscanner.info/droidruspurchasehint/" + App.Version,
								"https://node3.carscanner.info/droidruspurchasehint/" + App.Version
							}, 15) == "1")
							{
								_003C_003E8__1.showButton = true;
							}
						}
						catch (Exception)
						{
						}
					}).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0177;
				}
				goto end_IL_000e;
				IL_00c1:
				if (flag)
				{
					inAppPurchasePageV.lbiOSRusHint.IsVisible = true;
				}
				goto IL_00d0;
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

	private string faqLabelUri = "https://www.carscanner.info/purchase-restore/";

	private Platforms Platform;

	private bool ruDetected;

	private ICustomInAppManager manager;

	private bool WasLoaded;

	private bool forceNoRussia;

	public List<string> product_ids = new List<string>();

	public List<IProduct> products;

	private UserActions LastUserAction;

	private bool rating_requested;

	private bool _RestoreOnAppear;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout contentStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbRustore;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbRustoreEULA;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private TapGestureRecognizer lbRustoreEULA_Tap;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnDroidRusPurchase;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelNewStylePurchaseButtons;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnRestore2;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label faqLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private TapGestureRecognizer faqLabelTapped;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbiOSRusHint;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbSubscriptionHint;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rusContentStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbPurchaseDetailsShort;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label eulaLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private TapGestureRecognizer eulaLabelTapped;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox EulaSwitch;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnRestoreRus;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private StackLayout panelNewStylePurchaseButtonsRus;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnRestore3;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNotRus;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public bool RestoreOnAppear
	{
		get
		{
			return _RestoreOnAppear;
		}
		set
		{
			_RestoreOnAppear = value;
		}
	}

	public InAppPurchasePageV2()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 25);
		InitializeComponent();
		if (z.g())
		{
			faqLabelUri = "https://www.carscanner.info/ru/purchase-restore/";
		}
		contentStack.IsVisible = false;
		activityFrame.IsVisible = true;
		products = new List<IProduct>();
		manager = InAppManager.GetInstance();
		manager.Initialize();
		manager.OnProductsReceived -= c;
		manager.OnProductsReceived += c;
		manager.Error -= Manager_Error;
		manager.Error += Manager_Error;
		manager.ActionFinished -= Manager_ActionFinished;
		manager.ActionFinished += Manager_ActionFinished;
		SharedSettings.Current.PropertyChanged -= Settings_PropertyChanged;
		SharedSettings.Current.PropertyChanged += Settings_PropertyChanged;
		if (PlatformHelper.AppMarket == Markets.HMS)
		{
			lbSubscriptionHint.Text = Translate.GetString("inapp_SubscriptionHintHuawei");
		}
		if (PlatformHelper.AppMarket == Markets.AppStore)
		{
			Platform = Platforms.iOS;
		}
		else if (PlatformHelper.AppMarket == Markets.HMS)
		{
			Platform = Platforms.DroidHuawei;
		}
		else if (PlatformHelper.AppMarket == Markets.GooglePlay)
		{
			Platform = Platforms.DroidGP;
		}
		else if (PlatformHelper.AppMarket == Markets.Rustore)
		{
			Platform = Platforms.RuStore;
			lbRustore.IsVisible = true;
		}
	}

	private async void faqLabelTapped_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("faqLabelTapped_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 79);
		try
		{
			await Launcher.OpenAsync(faqLabelUri);
		}
		catch
		{
		}
	}

	[BabelStringEncryption]
	private async void eulaLabelTapped_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("eulaLabelTapped_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 89);
		try
		{
			await Launcher.OpenAsync("http://ru.carscanner.info/eula/");
		}
		catch
		{
		}
	}

	private async void ContentPagePlus_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ContentPagePlus_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 99);
		if (WasLoaded)
		{
			return;
		}
		activityFrame.IsVisible = true;
		switch (Platform)
		{
		case Platforms.DroidGP:
		{
			bool flag = forceNoRussia;
			if (!flag)
			{
				flag = !(await d());
			}
			if (flag)
			{
				contentStack.IsVisible = true;
				rusContentStack.IsVisible = false;
				await RequestProducts();
			}
			break;
		}
		case Platforms.iOS:
			contentStack.IsVisible = true;
			rusContentStack.IsVisible = false;
			await RequestProducts();
			await b();
			break;
		case Platforms.DroidHuawei:
			contentStack.IsVisible = true;
			rusContentStack.IsVisible = false;
			await RequestProducts();
			break;
		case Platforms.RuStore:
			contentStack.IsVisible = true;
			rusContentStack.IsVisible = false;
			await RequestProducts();
			break;
		}
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 148);
		manager.OnProductsReceived -= c;
		SharedSettings.Current.PropertyChanged -= Settings_PropertyChanged;
		manager.ActionFinished -= Manager_ActionFinished;
		manager.Error -= Manager_Error;
		manager.FreeResources();
		return base.OnBackButtonPressed();
	}

	private async void Manager_Error(object sender, string ErrorMessage)
	{
		LifecycleLogger.Log(ErrorMessage ?? "ErrorMessage==null", "Manager_Error", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 173);
		string msg = Translate.GetString("inapp_PurchaseSomethingWrongText") + "\r\n" + ErrorMessage;
		if (OperatingSystem.IsIOS())
		{
			msg += Translate.GetString("inapp_ios_Restrictions");
		}
		if (OperatingSystem.IsAndroid())
		{
			msg += Translate.GetString("inapp_droid_Restore");
			if (Platform == Platforms.RuStore && !string.IsNullOrEmpty(ErrorMessage))
			{
				msg = ErrorMessage;
			}
		}
		if (PlatformHelper.AppMarket == Markets.HMS && ErrorMessage != null && ErrorMessage.Contains("60050: account not logged in"))
		{
			msg = Translate.GetString("inapp_huawei_NotLoggedIn") + "\n" + msg;
		}
		if (OperatingSystem.IsAndroid() && LastUserAction == UserActions.RestorePurchases)
		{
			if (PlatformHelper.AppMarket == Markets.GooglePlay)
			{
				if (ruDetected && !forceNoRussia)
				{
					msg = msg + "\n" + string.Format(Translate.GetString("inapp_ru_WrongVersionRestorePurchases"), "Google Play");
				}
			}
			else if (PlatformHelper.AppMarket == Markets.Rustore)
			{
				msg = msg + "\n" + string.Format(Translate.GetString("inapp_ru_WrongVersionRestorePurchases"), "RuStore");
			}
			else if (PlatformHelper.AppMarket == Markets.HMS && ruDetected && !forceNoRussia)
			{
				msg = msg + "\n" + string.Format(Translate.GetString("inapp_ru_WrongVersionRestorePurchases"), "Huawei AppGallery");
			}
		}
		MainThreadHelper.InvokeOnMainThread(async () =>
		{
			await DisplayAlert(Translate.GetString("inapp_PurchaseSomethingWrongTitle"), msg, "OK");
			if (ruDetected && !forceNoRussia)
			{
				rusContentStack.IsVisible = true;
			}
			else
			{
				contentStack.IsVisible = true;
			}
			activityFrame.IsVisible = false;
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			if (OperatingSystem.IsAndroid() && Platform == Platforms.RuStore)
			{
				if (ErrorMessage == Translate.GetString("rustore_err_RustoreNotInstalled"))
				{
					PlatformHelper.DroidService.Rustore_OpenInstallationInstructions();
				}
				else if (ErrorMessage == Translate.GetString("rustore_err_UserNotAuthorized"))
				{
					PlatformHelper.DroidService.Rustore_OpenUserAuthorization();
				}
			}
		});
	}

	private void Manager_ActionFinished(object sender, EventArgs e)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (ruDetected && !forceNoRussia)
			{
				rusContentStack.IsVisible = true;
			}
			else
			{
				contentStack.IsVisible = true;
			}
			activityFrame.IsVisible = false;
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			LastUserAction = UserActions.None;
		});
	}

	private void Settings_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "AdsProductPurchased") && !(e.PropertyName == "LicenseFinishDate"))
		{
			return;
		}
		MainThread.BeginInvokeOnMainThread(async () =>
		{
			contentStack.IsVisible = true;
			activityFrame.IsVisible = false;
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			if (SharedSettings.Current.AdsProductPurchased)
			{
				SharedSettings.Current.PropertyChanged -= Settings_PropertyChanged;
				try
				{
					if (App.GetCurrentPage() == this)
					{
						try
						{
							await DisplayAlert(Translate.GetString("inapp_ThankYou"), Translate.GetString("inapp_RMA_TEXT"), "OK");
							await RequestRating();
							await AppNavigation.GoBackAsync();
							return;
						}
						catch
						{
							return;
						}
					}
				}
				catch (Exception)
				{
				}
			}
		});
	}

	private async Task RequestRating()
	{
		string title = string.Format(Translate.GetString("inapp_AboutRatingsTitle"), GetStoreName());
		bool flag = !rating_requested;
		if (flag)
		{
			bool flag2 = OperatingSystem.IsIOS();
			if (!flag2)
			{
				flag2 = await DisplayAlert(title, Translate.GetString("inapp_AboutRatings"), "OK", Translate.GetString("common_Cancel"));
			}
			flag = flag2;
		}
		if (flag)
		{
			rating_requested = true;
			PlatformHelper.CommonService.RequestRating(forceOpenMarket: false);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestProducts_003Ed__25))]
	[BabelStringEncryption]
	[BabelControlFlow]
	private Task RequestProducts()
	{
		_003CRequestProducts_003Ed__25 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = al.ac(79);
			int num2 = 15;
			while (true)
			{
				num2 ^= 0x66;
				while (true)
				{
					IL_0037:
					int num3 = al.ac(77);
					while (true)
					{
						switch (num3 ^ 0x6B)
						{
						case 111:
							break;
						default:
							goto IL_0037;
						case 109:
							goto IL_0041;
						case 110:
							goto IL_004d;
						}
						break;
						IL_004d:
						switch (num2)
						{
						case 105:
							break;
						default:
							goto IL_0062;
						case 103:
							goto end_IL_0016;
						case 104:
							goto IL_0075;
						}
						goto IL_000f;
						IL_0075:
						switch (num)
						{
						case -100:
							goto IL_0097;
						case -99:
							goto IL_00b2;
						case -98:
							goto IL_00c2;
						case -97:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 1;
						break;
						IL_00c2:
						stateMachine._003C_003E4__this = this;
						num = -1;
						goto IL_000f;
						IL_00b2:
						stateMachine._003C_003E1__state = -1;
						num = -2;
						goto IL_000f;
						IL_0097:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = af.d(105);
						goto IL_000f;
						IL_0041:
						num2 = af.d(99);
						num3 = 4;
						continue;
						IL_0062:
						num3 = 6;
						continue;
						IL_000f:
						num ^= 0x62;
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

	[AsyncStateMachine(typeof(_003CCheckIsCSRusPurchaseAllowed_003Ed__26))]
	[BabelProtect]
	internal static Task<bool> a()
	{
		_003CCheckIsCSRusPurchaseAllowed_003Ed__26 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = al.ab(68);
			int num2 = 2;
			while (true)
			{
				num2 ^= 0x6E;
				while (true)
				{
					IL_0037:
					int num3 = ah.z(110);
					while (true)
					{
						switch (num3 ^ 0x6D)
						{
						case -105:
							break;
						default:
							goto IL_0037;
						case -107:
							goto IL_0041;
						case -106:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case 108:
							break;
						default:
							goto IL_0056;
						case 106:
							goto end_IL_0016;
						case 107:
							goto IL_0076;
						}
						goto IL_000f;
						IL_0076:
						switch (num)
						{
						case -109:
							goto IL_0094;
						case -108:
							goto IL_00aa;
						case -107:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 4;
						break;
						IL_00aa:
						stateMachine._003C_003E1__state = -1;
						num = -3;
						goto IL_000f;
						IL_0094:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -5;
						goto IL_000f;
						IL_005b:
						num2 = al.ac(77);
						num3 = -6;
						continue;
						IL_0056:
						num3 = -5;
						continue;
						IL_000f:
						num ^= 0x6E;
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

	[AsyncStateMachine(typeof(_003CSetRusPurchase_003Ed__27))]
	[BabelProtect]
	private Task b()
	{
		_003CSetRusPurchase_003Ed__27 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.c(59);
			int num2 = -11;
			while (true)
			{
				num2 ^= 0x6C;
				while (true)
				{
					IL_0037:
					int num3 = al.ac(79);
					while (true)
					{
						switch (num3 ^ 0x6B)
						{
						case -103:
							break;
						default:
							goto IL_0037;
						case -105:
							goto IL_0041;
						case -104:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case -103:
							break;
						default:
							goto IL_0056;
						case -105:
							goto end_IL_0016;
						case -104:
							goto IL_0077;
						}
						goto IL_000f;
						IL_0077:
						switch (num)
						{
						case 105:
							goto IL_009d;
						case 106:
							goto IL_00ac;
						case 107:
							goto IL_00bb;
						case 108:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -5;
						break;
						IL_00bb:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = al.ac(82);
						goto IL_000f;
						IL_00ac:
						stateMachine._003C_003E4__this = this;
						num = 3;
						goto IL_000f;
						IL_009d:
						stateMachine._003C_003E1__state = -1;
						num = 1;
						goto IL_000f;
						IL_005b:
						num2 = af.d(88);
						num3 = -14;
						continue;
						IL_0056:
						num3 = -13;
						continue;
						IL_000f:
						num ^= 0x6A;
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

	[BabelStringEncryption]
	private async void btnDroidRusPurchase_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnDroidRusPurchase_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 519);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/ru/payment-options-in-russia/");
		}
		catch
		{
		}
	}

	[AsyncStateMachine(typeof(_003COnProductsReceived_003Ed__29))]
	[BabelProtect]
	private void c(List<IProduct> _products, string DebugString)
	{
		_003COnProductsReceived_003Ed__29 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		while (true)
		{
			int num = ah.z(125);
			int num2 = 0;
			while (true)
			{
				num2 ^= 0x77;
				while (true)
				{
					IL_0037:
					int num3 = al.ac(77);
					while (true)
					{
						switch (num3 ^ 0x73)
						{
						case 120:
							break;
						default:
							goto IL_0037;
						case 118:
							goto IL_0041;
						case 119:
							goto IL_005a;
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
							goto IL_0075;
						}
						goto IL_000f;
						IL_0075:
						switch (num)
						{
						case 109:
							goto IL_00a2;
						case 110:
							goto IL_00b2;
						case 111:
							goto IL_00c8;
						case 112:
							goto IL_00d7;
						case 113:
							goto IL_00e6;
						case 114:
							return;
						}
						num2 = 2;
						break;
						IL_00e6:
						stateMachine._003C_003E4__this = this;
						num = af.d(91);
						goto IL_000f;
						IL_00d7:
						stateMachine.DebugString = DebugString;
						num = 6;
						goto IL_000f;
						IL_00c8:
						stateMachine._003C_003E1__state = -1;
						num = 7;
						goto IL_000f;
						IL_00b2:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 27;
						goto IL_000f;
						IL_00a2:
						stateMachine._products = _products;
						num = 25;
						goto IL_000f;
						IL_005a:
						num2 = af.c(64);
						num3 = 11;
						continue;
						IL_0056:
						num3 = 4;
						continue;
						IL_000f:
						num ^= 0x69;
						goto IL_005a;
					}
					break;
				}
				continue;
				end_IL_0016:
				break;
			}
		}
	}

	private async void btnRestore_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnRestore_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 578);
		contentStack.IsVisible = false;
		activityFrame.IsVisible = true;
		bool flag = Platform != Platforms.RuStore;
		if (flag)
		{
			flag = !(await manager.CanMakePayments());
		}
		if (flag)
		{
			string title = string.Format(Translate.GetString("inapp_StoreUnavailable_Title"), GetStoreName());
			await DisplayAlert(title, OperatingSystem.IsIOS() ? (Translate.GetString("inapp_StoreUnavailable_Text") + "\n" + Translate.GetString("inapp_ios_Restrictions")) : Translate.GetString("inapp_StoreUnavailable_Text"), "OK");
		}
		else
		{
			LastUserAction = UserActions.RestorePurchases;
			manager.Restore();
		}
	}

	private async void btnNotRus_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNotRus_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 600);
		WasLoaded = false;
		forceNoRussia = true;
		ContentPagePlus_Loaded(this, EventArgs.Empty);
	}

	private void CreatePurchaseButtons(List<IProduct> _products)
	{
		panelNewStylePurchaseButtons.Children.Clear();
		foreach (IProduct _product in _products)
		{
			SettingsButton settingsButton = new SettingsButton
			{
				Style = (Style)Application.Current.Resources["ApplySettingsButton"],
				ClassId = _product.ProductID
			};
			switch (_product.ProductID)
			{
			case "ovz.carscanner.s7d":
				settingsButton.Title = _product.LocalizedPriceString + " / 7 days";
				break;
			case "ovz.carscanner.s1m":
			case "ovz.CarScanner.ProS1M":
				settingsButton.Title = _product.LocalizedPriceString + " / " + Translate.GetString("inapp_SubscriptionTitle1m");
				break;
			case "ovz.carscanner.s3m":
			case "ovz.CarScanner.ProS3M":
				settingsButton.Title = _product.LocalizedPriceString + " / " + Translate.GetString("inapp_SubscriptionTitle3m");
				break;
			case "ovz.carscanner.s6m":
			case "ovz.CarScanner.ProS6M":
				settingsButton.Title = _product.LocalizedPriceString + " / " + Translate.GetString("inapp_SubscriptionTitle6m");
				break;
			case "ovz.carscanner.s1y":
			case "ovz.CarScanner.ProS1Y":
				settingsButton.Title = _product.LocalizedPriceString + " / " + Translate.GetString("inapp_SubscriptionTitle1y");
				break;
			case "ovz.CarScanner.ProL2":
				settingsButton.Title = _product.LocalizedPriceString + " / " + Translate.GetString("inapp_Forever");
				break;
			case "ovz.CarScanner.ProL3":
				settingsButton.Title = _product.LocalizedPriceString + " / " + Translate.GetString("inapp_Forever");
				break;
			case "ovz.CarScanner.ProL4":
			case "ovz.carscanner.pro3":
			case "ovz.carscanner.pro1":
			case "ovz.carscanner.pro2":
				settingsButton.Title = _product.LocalizedPriceString + " / " + Translate.GetString("inapp_Forever");
				break;
			default:
				settingsButton.Title = _product.LocalizedPriceString + " / " + _product.ProductName;
				break;
			}
			settingsButton.Tapped += PurchaseBtn_Clicked;
			panelNewStylePurchaseButtons.Children.Add(settingsButton);
		}
	}

	private async void PurchaseBtn_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("PurchaseBtn_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 661);
		SettingsButton settingsButton = (SettingsButton)sender;
		string productId = settingsButton.ClassId;
		if (!SharedSettings.Current.AdsProductPurchased || !SharedSettings.Current.WhitelistDeviceActivated || await DisplayAlert("Please confirm Car Scanner Pro purchase", $"Hello! You already have all Pro version features, because you're using {SharedSettings.Current.BTLEDeviceName} device.\nYou can purchase Pro version if you want to support developer or if you want to us all features with another device.\nDo you want to purchase Car Scanner Pro?", "OK", Translate.GetString("common_Cancel")))
		{
			PurchaseWithProduct(productId);
		}
	}

	private async void PurchaseWithProduct(string productId)
	{
		bool flag = Platform != Platforms.RuStore;
		if (flag)
		{
			flag = !(await manager.CanMakePayments());
		}
		if (flag)
		{
			string title = string.Format(Translate.GetString("inapp_StoreUnavailable_Title"), GetStoreName());
			await DisplayAlert(title, OperatingSystem.IsIOS() ? (Translate.GetString("inapp_StoreUnavailable_Text") + "\n" + Translate.GetString("inapp_ios_Restrictions")) : Translate.GetString("inapp_StoreUnavailable_Text"), "OK");
			return;
		}
		LastUserAction = UserActions.StartPurchase;
		contentStack.IsVisible = false;
		activityFrame.IsVisible = true;
		manager.Purchase(productId);
	}

	private string GetStoreName()
	{
		return PlatformHelper.AppMarketTitle;
	}

	[AsyncStateMachine(typeof(_003CCheckIsRusAndSetInterface_003Ed__36))]
	[BabelProtect]
	private Task<bool> d()
	{
		_003CCheckIsRusAndSetInterface_003Ed__36 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = al.ab(74);
			int num2 = 2;
			while (true)
			{
				num2 ^= 0x7A;
				while (true)
				{
					IL_003a:
					int num3 = af.c(71);
					while (true)
					{
						switch (num3 ^ 0x7B)
						{
						case -121:
							break;
						default:
							goto IL_003a;
						case -123:
							goto IL_0044;
						case -122:
							goto IL_005e;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case 120:
							break;
						default:
							goto IL_0059;
						case 118:
							goto IL_006d;
						case 119:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 125:
							goto IL_009f;
						case 126:
							goto IL_00b8;
						case 127:
							goto IL_00cd;
						case 128:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 13;
						break;
						IL_00cd:
						stateMachine._003C_003E1__state = -1;
						num = 1;
						goto IL_0012;
						IL_00b8:
						stateMachine._003C_003E4__this = this;
						num = af.d(93);
						goto IL_0012;
						IL_009f:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 252;
						goto IL_0012;
						IL_005e:
						num2 = al.ab(75);
						num3 = -4;
						continue;
						IL_0059:
						num3 = -3;
						continue;
						IL_0012:
						num ^= 0x7C;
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

	[AsyncStateMachine(typeof(_003CLoadProductsRus_003Ed__37))]
	[BabelProtect]
	private Task e()
	{
		_003CLoadProductsRus_003Ed__37 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.d(97);
			int num2 = 4;
			while (true)
			{
				num2 ^= 0x7C;
				while (true)
				{
					IL_003a:
					int num3 = af.c(59);
					while (true)
					{
						switch (num3 ^ 0x7B)
						{
						case 124:
							break;
						default:
							goto IL_003a;
						case 122:
							goto IL_0044;
						case 123:
							goto IL_0050;
						}
						break;
						IL_0050:
						switch (num2)
						{
						case 120:
							break;
						default:
							goto IL_0065;
						case 118:
							goto IL_006b;
						case 119:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006b:
						switch (num)
						{
						case -115:
							goto IL_009a;
						case -114:
							goto IL_00b0;
						case -113:
							goto IL_00c0;
						case -112:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 11;
						break;
						IL_00c0:
						stateMachine._003C_003E1__state = -1;
						num = -11;
						goto IL_0012;
						IL_00b0:
						stateMachine._003C_003E4__this = this;
						num = -9;
						goto IL_0012;
						IL_009a:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -24;
						goto IL_0012;
						IL_0044:
						num2 = af.d(86);
						num3 = 7;
						continue;
						IL_0065:
						num3 = 1;
						continue;
						IL_0012:
						num ^= 0x78;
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

	[BabelStringEncryption]
	private async void btnPurchaseRus_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPurchaseRus_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageV2.xaml.cs", 798);
		if (!(await Launcher.TryOpenAsync("https://ru.carscanner.info/buy/")))
		{
			await DisplayAlert("Ошибка!", "Ошибка при попытке запустить браузер для оплаты.\nПожалуйста, убедитесь, что у вас установлен браузер.", "ОК");
		}
	}

	private void EulaSwitch_CheckedChanged(object sender, CheckedChangedEventArgs e)
	{
		foreach (IView child in panelNewStylePurchaseButtons.Children)
		{
			if (child is View view)
			{
				view.IsEnabled = EulaSwitch.Value;
			}
		}
		btnRestoreRus.IsEnabled = EulaSwitch.Value;
	}

	private async void btnRestoreRus_Clicked(object sender, EventArgs e)
	{
	}

	private void lbRustoreEULA_Tap_Tapped(object sender, TappedEventArgs e)
	{
		AppNavigation.GoToAsync(AppRoutes.MainPages.PageEULA);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("contentStack")]
	[MemberNotNull("lbRustore")]
	[MemberNotNull("lbRustoreEULA")]
	[MemberNotNull("lbRustoreEULA_Tap")]
	[MemberNotNull("btnDroidRusPurchase")]
	[MemberNotNull("panelNewStylePurchaseButtons")]
	[MemberNotNull("btnRestore2")]
	[MemberNotNull("faqLabel")]
	[MemberNotNull("faqLabelTapped")]
	[MemberNotNull("lbiOSRusHint")]
	[MemberNotNull("lbSubscriptionHint")]
	[MemberNotNull("rusContentStack")]
	[MemberNotNull("lbPurchaseDetailsShort")]
	[MemberNotNull("eulaLabel")]
	[MemberNotNull("eulaLabelTapped")]
	[MemberNotNull("EulaSwitch")]
	[MemberNotNull("btnRestoreRus")]
	[MemberNotNull("panelNewStylePurchaseButtonsRus")]
	[MemberNotNull("btnRestore3")]
	[MemberNotNull("btnNotRus")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		IconTintColorBehavior iconTintColorBehavior = new IconTintColorBehavior();
		Image image = new Image();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Label label2 = new Label();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		Label label3 = new Label();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		TranslateExtension translateExtension4 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		TranslateExtension translateExtension5 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer2 = new TapGestureRecognizer();
		Label label5 = new Label();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		Label label6 = new Label();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Label label7 = new Label();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		IconTintColorBehavior iconTintColorBehavior2 = new IconTintColorBehavior();
		Image image2 = new Image();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label8 = new Label();
		Label label9 = new Label();
		TranslateExtension translateExtension9 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer3 = new TapGestureRecognizer();
		Label label10 = new Label();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension10 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension11 = new TranslateExtension();
		Label label11 = new Label();
		StackLayout stackLayout = new StackLayout();
		TranslateExtension translateExtension12 = new TranslateExtension();
		Label label12 = new Label();
		TranslateExtension translateExtension13 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		TranslateExtension translateExtension14 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		SettingsButton settingsButton5 = new SettingsButton();
		TranslateExtension translateExtension15 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer4 = new TapGestureRecognizer();
		Label label13 = new Label();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		Grid grid = new Grid();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid2 = new Grid();
		InAppPurchasePageV2 inAppPurchasePageV;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(inAppPurchasePageV = this) ?? new NameScope());
		NameScope.SetNameScope(inAppPurchasePageV, nameScope);
		grid2.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("contentStack", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "contentStack";
		}
		image.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbRustore", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "lbRustore";
		}
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbRustoreEULA", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "lbRustoreEULA";
		}
		tapGestureRecognizer.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbRustoreEULA_Tap", (object)tapGestureRecognizer);
		if (tapGestureRecognizer.StyleId == null)
		{
			tapGestureRecognizer.StyleId = "lbRustoreEULA_Tap";
		}
		label4.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDroidRusPurchase", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnDroidRusPurchase";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelNewStylePurchaseButtons", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "panelNewStylePurchaseButtons";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRestore2", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnRestore2";
		}
		label5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("faqLabel", (object)label5);
		if (label5.StyleId == null)
		{
			label5.StyleId = "faqLabel";
		}
		tapGestureRecognizer2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("faqLabelTapped", (object)tapGestureRecognizer2);
		if (tapGestureRecognizer2.StyleId == null)
		{
			tapGestureRecognizer2.StyleId = "faqLabelTapped";
		}
		label6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbiOSRusHint", (object)label6);
		if (label6.StyleId == null)
		{
			label6.StyleId = "lbiOSRusHint";
		}
		label7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbSubscriptionHint", (object)label7);
		if (label7.StyleId == null)
		{
			label7.StyleId = "lbSubscriptionHint";
		}
		verticalStackLayout3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rusContentStack", (object)verticalStackLayout3);
		if (verticalStackLayout3.StyleId == null)
		{
			verticalStackLayout3.StyleId = "rusContentStack";
		}
		image2.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		label9.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbPurchaseDetailsShort", (object)label9);
		if (label9.StyleId == null)
		{
			label9.StyleId = "lbPurchaseDetailsShort";
		}
		label10.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("eulaLabel", (object)label10);
		if (label10.StyleId == null)
		{
			label10.StyleId = "eulaLabel";
		}
		tapGestureRecognizer3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("eulaLabelTapped", (object)tapGestureRecognizer3);
		if (tapGestureRecognizer3.StyleId == null)
		{
			tapGestureRecognizer3.StyleId = "eulaLabelTapped";
		}
		settingsCheckBox.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("EulaSwitch", (object)settingsCheckBox);
		if (settingsCheckBox.StyleId == null)
		{
			settingsCheckBox.StyleId = "EulaSwitch";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRestoreRus", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnRestoreRus";
		}
		label11.transientNamescope = nameScope;
		stackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelNewStylePurchaseButtonsRus", (object)stackLayout);
		if (stackLayout.StyleId == null)
		{
			stackLayout.StyleId = "panelNewStylePurchaseButtonsRus";
		}
		label12.transientNamescope = nameScope;
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRestore3", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnRestore3";
		}
		settingsButton5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNotRus", (object)settingsButton5);
		if (settingsButton5.StyleId == null)
		{
			settingsButton5.StyleId = "btnNotRus";
		}
		label13.transientNamescope = nameScope;
		tapGestureRecognizer4.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		contentStack = verticalStackLayout2;
		lbRustore = label2;
		lbRustoreEULA = label3;
		lbRustoreEULA_Tap = tapGestureRecognizer;
		btnDroidRusPurchase = settingsButton;
		panelNewStylePurchaseButtons = verticalStackLayout;
		btnRestore2 = settingsButton2;
		faqLabel = label5;
		faqLabelTapped = tapGestureRecognizer2;
		lbiOSRusHint = label6;
		lbSubscriptionHint = label7;
		rusContentStack = verticalStackLayout3;
		lbPurchaseDetailsShort = label9;
		eulaLabel = label10;
		eulaLabelTapped = tapGestureRecognizer3;
		EulaSwitch = settingsCheckBox;
		btnRestoreRus = settingsButton3;
		panelNewStylePurchaseButtonsRus = stackLayout;
		btnRestore3 = settingsButton4;
		btnNotRus = settingsButton5;
		this.activityFrame = activityFrame;
		inAppPurchasePageV.SetValue(Page.TitleProperty, "Car Scanner Pro");
		staticResourceExtension.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = inAppPurchasePageV;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Page.PaddingProperty, new NameScope[2] { nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 5)));
		object obj2 = staticResourceExtension23.ProvideValue(xamlServiceProvider);
		inAppPurchasePageV.SetValue(Page.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		inAppPurchasePageV.Loaded += inAppPurchasePageV.ContentPagePlus_Loaded;
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		verticalStackLayout2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		staticResourceExtension2.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = verticalStackLayout2;
		array2[1] = grid;
		array2[2] = scrollView;
		array2[3] = grid2;
		array2[4] = inAppPurchasePageV;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 21)));
		object obj4 = staticResourceExtension24.ProvideValue(xamlServiceProvider2);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		image.SetValue(Grid.RowProperty, 0);
		image.SetValue(Image.AspectProperty, Aspect.AspectFit);
		image.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		image.SetValue(Image.SourceProperty, ImageSource.FromFile("logo200.png"));
		image.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		appThemeBindingExtension.Dark = "White";
		appThemeBindingExtension.Light = "Black";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintColorBehavior, IconTintColorBehavior.TintColorProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 60)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		iconTintColorBehavior.SetBinding(IconTintColorBehavior.TintColorProperty, binding);
		((ICollection<Behavior>)image.GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)iconTintColorBehavior);
		verticalStackLayout2.Children.Add(image);
		label.SetValue(Grid.RowProperty, 1);
		label.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		translateExtension.Text = "inapp_CarScannerProAdvantages";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout2.Children.Add(label);
		label2.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		label2.SetValue(Label.TextProperty, "Вы покупаете лицензию через магазин RuStore. Ваша покупка будет связана с вашей учетной записью в магазине RuStore и активируется автоматически при установке из RuStore. Никакого ключа активации для версии Car Scanner из RuStore не существует.");
		staticResourceExtension3.Key = "DarkError";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 7];
		array3[0] = appThemeBindingExtension2;
		array3[1] = label2;
		array3[2] = verticalStackLayout2;
		array3[3] = grid;
		array3[4] = scrollView;
		array3[5] = grid2;
		array3[6] = inAppPurchasePageV;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 25)));
		object dark = staticResourceExtension25.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension2.Dark = dark;
		staticResourceExtension4.Key = "LightError";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 7];
		array4[0] = appThemeBindingExtension2;
		array4[1] = label2;
		array4[2] = verticalStackLayout2;
		array4[3] = grid;
		array4[4] = scrollView;
		array4[5] = grid2;
		array4[6] = inAppPurchasePageV;
		object obj6;
		xamlServiceProvider5.Add(typeFromHandle4, obj6 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 25)));
		object light = staticResourceExtension26.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Light = light;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 25)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider6);
		label2.SetBinding(Label.TextColorProperty, binding3);
		verticalStackLayout2.Children.Add(label2);
		label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		referenceExtension.Name = "lbRustore";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 7];
		array5[0] = bindingExtension;
		array5[1] = label3;
		array5[2] = verticalStackLayout2;
		array5[3] = grid;
		array5[4] = scrollView;
		array5[5] = grid2;
		array5[6] = inAppPurchasePageV;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle5, obj7 = new SimpleValueTargetProvider(array5, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider7);
		bindingExtension.Source = source;
		bindingExtension.Path = "IsVisible";
		bindingExtension.Mode = BindingMode.OneWay;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider8.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver, typeof(InAppPurchasePageV2).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		label3.SetBinding(VisualElement.IsVisibleProperty, binding4);
		label3.SetValue(Label.TextProperty, "Совершая оплату вы соглашаетесь с условиями лицензионного соглашения в полном объеме (коснитесь, чтобы открыть)");
		staticResourceExtension5.Key = "LightButtonPrimaryBackground";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "LightButtonPrimaryBackground"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = label3;
		array6[1] = verticalStackLayout2;
		array6[2] = grid;
		array6[3] = scrollView;
		array6[4] = grid2;
		array6[5] = inAppPurchasePageV;
		object obj8;
		xamlServiceProvider9.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array6, Label.TextColorProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 25)));
		object obj9 = staticResourceExtension27.ProvideValue(xamlServiceProvider9);
		label3.SetValue(Label.TextColorProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
		label3.SetValue(Label.TextDecorationsProperty, TextDecorations.Underline);
		tapGestureRecognizer.Tapped += inAppPurchasePageV.lbRustoreEULA_Tap_Tapped;
		label3.GestureRecognizers.Add(tapGestureRecognizer);
		verticalStackLayout2.Children.Add(label3);
		translateExtension2.Text = "inapp_ChoosePriceWithSubscriptions";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout2.Children.Add(label4);
		translateExtension3.Text = "inapp_RusPaymentButton";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsButton.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension6.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = settingsButton;
		array7[1] = verticalStackLayout2;
		array7[2] = grid;
		array7[3] = scrollView;
		array7[4] = grid2;
		array7[5] = inAppPurchasePageV;
		object obj10;
		xamlServiceProvider10.Add(typeFromHandle8, obj10 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(60, 25)));
		object obj11 = staticResourceExtension28.ProvideValue(xamlServiceProvider10);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? obj11 : obj11);
		settingsButton.Tapped += inAppPurchasePageV.btnDroidRusPurchase_Clicked;
		verticalStackLayout2.Children.Add(settingsButton);
		staticResourceExtension7.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 6];
		array8[0] = verticalStackLayout;
		array8[1] = verticalStackLayout2;
		array8[2] = grid;
		array8[3] = scrollView;
		array8[4] = grid2;
		array8[5] = inAppPurchasePageV;
		object obj12;
		xamlServiceProvider11.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 80)));
		object obj13 = staticResourceExtension29.ProvideValue(xamlServiceProvider11);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj13 == null || !typeof(BindingBase).IsAssignableFrom(obj13.GetType())) ? obj13 : obj13);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		translateExtension4.Text = "inapp_RestorePurchases";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding7);
		staticResourceExtension8.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = settingsButton2;
		array9[1] = verticalStackLayout2;
		array9[2] = grid;
		array9[3] = scrollView;
		array9[4] = grid2;
		array9[5] = inAppPurchasePageV;
		object obj14;
		xamlServiceProvider12.Add(typeFromHandle10, obj14 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(67, 25)));
		object obj15 = staticResourceExtension30.ProvideValue(xamlServiceProvider12);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj15 == null || !typeof(BindingBase).IsAssignableFrom(obj15.GetType())) ? obj15 : obj15);
		settingsButton2.Tapped += inAppPurchasePageV.btnRestore_Clicked;
		verticalStackLayout2.Children.Add(settingsButton2);
		label5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label5.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		translateExtension5.Text = "inapp_FAQLabel";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding8);
		staticResourceExtension9.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 7];
		array10[0] = appThemeBindingExtension3;
		array10[1] = label5;
		array10[2] = verticalStackLayout2;
		array10[3] = grid;
		array10[4] = scrollView;
		array10[5] = grid2;
		array10[6] = inAppPurchasePageV;
		object obj16;
		xamlServiceProvider13.Add(typeFromHandle11, obj16 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 25)));
		object dark2 = staticResourceExtension31.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension3.Dark = dark2;
		staticResourceExtension10.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 7];
		array11[0] = appThemeBindingExtension3;
		array11[1] = label5;
		array11[2] = verticalStackLayout2;
		array11[3] = grid;
		array11[4] = scrollView;
		array11[5] = grid2;
		array11[6] = inAppPurchasePageV;
		object obj17;
		xamlServiceProvider14.Add(typeFromHandle12, obj17 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 25)));
		object light2 = staticResourceExtension32.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension3.Light = light2;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label5, Label.TextColorProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 25)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label5.SetBinding(Label.TextColorProperty, binding9);
		label5.SetValue(Label.TextDecorationsProperty, TextDecorations.Underline);
		tapGestureRecognizer2.Tapped += inAppPurchasePageV.faqLabelTapped_Tapped;
		label5.GestureRecognizers.Add(tapGestureRecognizer2);
		verticalStackLayout2.Children.Add(label5);
		label6.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension11.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 6];
		array12[0] = label6;
		array12[1] = verticalStackLayout2;
		array12[2] = grid;
		array12[3] = scrollView;
		array12[4] = grid2;
		array12[5] = inAppPurchasePageV;
		object obj18;
		xamlServiceProvider16.Add(typeFromHandle13, obj18 = new SimpleValueTargetProvider(array12, Label.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 25)));
		object obj19 = staticResourceExtension33.ProvideValue(xamlServiceProvider16);
		label6.SetValue(Label.FontSizeProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? ((object)(double)obj19) : obj19);
		label6.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("false"));
		translateExtension6.Text = "inapp_RusPaymentsHint";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding10);
		staticResourceExtension12.Key = "DarkError";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 7];
		array13[0] = appThemeBindingExtension4;
		array13[1] = label6;
		array13[2] = verticalStackLayout2;
		array13[3] = grid;
		array13[4] = scrollView;
		array13[5] = grid2;
		array13[6] = inAppPurchasePageV;
		object obj20;
		xamlServiceProvider17.Add(typeFromHandle14, obj20 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 25)));
		object dark3 = staticResourceExtension34.ProvideValue(xamlServiceProvider17);
		appThemeBindingExtension4.Dark = dark3;
		staticResourceExtension13.Key = "LightError";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 7];
		array14[0] = appThemeBindingExtension4;
		array14[1] = label6;
		array14[2] = verticalStackLayout2;
		array14[3] = grid;
		array14[4] = scrollView;
		array14[5] = grid2;
		array14[6] = inAppPurchasePageV;
		object obj21;
		xamlServiceProvider18.Add(typeFromHandle15, obj21 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 25)));
		object light3 = staticResourceExtension35.ProvideValue(xamlServiceProvider18);
		appThemeBindingExtension4.Light = light3;
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		xamlServiceProvider19.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label6, Label.TextColorProperty));
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 25)));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider19);
		label6.SetBinding(Label.TextColorProperty, binding11);
		verticalStackLayout2.Children.Add(label6);
		staticResourceExtension14.Key = "SmallFontSize";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "SmallFontSize"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 6];
		array15[0] = label7;
		array15[1] = verticalStackLayout2;
		array15[2] = grid;
		array15[3] = scrollView;
		array15[4] = grid2;
		array15[5] = inAppPurchasePageV;
		object obj22;
		xamlServiceProvider20.Add(typeFromHandle16, obj22 = new SimpleValueTargetProvider(array15, Label.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 25)));
		object obj23 = staticResourceExtension36.ProvideValue(xamlServiceProvider20);
		label7.SetValue(Label.FontSizeProperty, (obj23 == null || !typeof(BindingBase).IsAssignableFrom(obj23.GetType())) ? ((object)(double)obj23) : obj23);
		label7.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label7.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		translateExtension7.Text = "inapp_SubscriptionHint";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding12);
		verticalStackLayout2.Children.Add(label7);
		grid.Children.Add(verticalStackLayout2);
		verticalStackLayout3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension15.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 5];
		array16[0] = verticalStackLayout3;
		array16[1] = grid;
		array16[2] = scrollView;
		array16[3] = grid2;
		array16[4] = inAppPurchasePageV;
		object obj24;
		xamlServiceProvider21.Add(typeFromHandle17, obj24 = new SimpleValueTargetProvider(array16, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 21)));
		object obj25 = staticResourceExtension37.ProvideValue(xamlServiceProvider21);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
		image2.SetValue(Grid.RowProperty, 0);
		image2.SetValue(Image.AspectProperty, Aspect.AspectFit);
		image2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		image2.SetValue(Image.SourceProperty, ImageSource.FromFile("logo200.png"));
		image2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		appThemeBindingExtension5.Dark = "White";
		appThemeBindingExtension5.Light = "Black";
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		xamlServiceProvider22.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintColorBehavior2, IconTintColorBehavior.TintColorProperty));
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 60)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider22);
		iconTintColorBehavior2.SetBinding(IconTintColorBehavior.TintColorProperty, binding13);
		((ICollection<Behavior>)image2.GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)iconTintColorBehavior2);
		verticalStackLayout3.Children.Add(image2);
		label8.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		translateExtension8.Text = "inapp_CarScannerProAdvantages";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label8.SetBinding(Label.TextProperty, binding14);
		verticalStackLayout3.Children.Add(label8);
		label9.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		label9.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		verticalStackLayout3.Children.Add(label9);
		label10.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label10.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		translateExtension9.Text = "inapp_FAQLabel";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		label10.SetBinding(Label.TextProperty, binding15);
		staticResourceExtension16.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 7];
		array17[0] = appThemeBindingExtension6;
		array17[1] = label10;
		array17[2] = verticalStackLayout3;
		array17[3] = grid;
		array17[4] = scrollView;
		array17[5] = grid2;
		array17[6] = inAppPurchasePageV;
		object obj26;
		xamlServiceProvider23.Add(typeFromHandle18, obj26 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(126, 25)));
		object dark4 = staticResourceExtension38.ProvideValue(xamlServiceProvider23);
		appThemeBindingExtension6.Dark = dark4;
		staticResourceExtension17.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 7];
		array18[0] = appThemeBindingExtension6;
		array18[1] = label10;
		array18[2] = verticalStackLayout3;
		array18[3] = grid;
		array18[4] = scrollView;
		array18[5] = grid2;
		array18[6] = inAppPurchasePageV;
		object obj27;
		xamlServiceProvider24.Add(typeFromHandle19, obj27 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(126, 25)));
		object light4 = staticResourceExtension39.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension6.Light = light4;
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		xamlServiceProvider25.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label10, Label.TextColorProperty));
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(126, 25)));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider25);
		label10.SetBinding(Label.TextColorProperty, binding16);
		label10.SetValue(Label.TextDecorationsProperty, TextDecorations.Underline);
		tapGestureRecognizer3.Tapped += inAppPurchasePageV.eulaLabelTapped_Tapped;
		label10.GestureRecognizers.Add(tapGestureRecognizer3);
		verticalStackLayout3.Children.Add(label10);
		settingsCheckBox.SetValue(SettingsItemBase.TitleProperty, "Условия лицензионного соглашения прочитаны. Оплата является подтверждением принятия условий лицензионного соглашения");
		settingsCheckBox.CheckedChanged += inAppPurchasePageV.EulaSwitch_CheckedChanged;
		settingsCheckBox.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsCheckBox.SetValue(SettingsCheckBox.ValueProperty, false);
		verticalStackLayout3.Children.Add(settingsCheckBox);
		translateExtension10.Text = "rus_ActivateKey";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsButton3.SetValue(VisualElement.IsEnabledProperty, false);
		settingsButton3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension18.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 6];
		array19[0] = settingsButton3;
		array19[1] = verticalStackLayout3;
		array19[2] = grid;
		array19[3] = scrollView;
		array19[4] = grid2;
		array19[5] = inAppPurchasePageV;
		object obj28;
		xamlServiceProvider26.Add(typeFromHandle20, obj28 = new SimpleValueTargetProvider(array19, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 25)));
		object obj29 = staticResourceExtension40.ProvideValue(xamlServiceProvider26);
		settingsButton3.SetValue(VisualElement.StyleProperty, (obj29 == null || !typeof(BindingBase).IsAssignableFrom(obj29.GetType())) ? obj29 : obj29);
		settingsButton3.Tapped += inAppPurchasePageV.btnRestoreRus_Clicked;
		verticalStackLayout3.Children.Add(settingsButton3);
		translateExtension11.Text = "rus_GP_Text";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		label11.SetBinding(Label.TextProperty, binding18);
		verticalStackLayout3.Children.Add(label11);
		stackLayout.SetValue(StackLayout.OrientationProperty, StackOrientation.Vertical);
		verticalStackLayout3.Children.Add(stackLayout);
		translateExtension12.Text = "rus_GP_restoreOldGooglePurchase";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label12.SetBinding(Label.TextProperty, binding19);
		verticalStackLayout3.Children.Add(label12);
		translateExtension13.Text = "inapp_RestorePurchases";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding20);
		staticResourceExtension19.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 6];
		array20[0] = settingsButton4;
		array20[1] = verticalStackLayout3;
		array20[2] = grid;
		array20[3] = scrollView;
		array20[4] = grid2;
		array20[5] = inAppPurchasePageV;
		object obj30;
		xamlServiceProvider27.Add(typeFromHandle21, obj30 = new SimpleValueTargetProvider(array20, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(157, 25)));
		object obj31 = staticResourceExtension41.ProvideValue(xamlServiceProvider27);
		settingsButton4.SetValue(VisualElement.StyleProperty, (obj31 == null || !typeof(BindingBase).IsAssignableFrom(obj31.GetType())) ? obj31 : obj31);
		settingsButton4.Tapped += inAppPurchasePageV.btnRestore_Clicked;
		verticalStackLayout3.Children.Add(settingsButton4);
		translateExtension14.Text = "inapp_ru_notRu";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsButton5.SetBinding(SettingsItemBase.TitleProperty, binding21);
		staticResourceExtension20.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 6];
		array21[0] = settingsButton5;
		array21[1] = verticalStackLayout3;
		array21[2] = grid;
		array21[3] = scrollView;
		array21[4] = grid2;
		array21[5] = inAppPurchasePageV;
		object obj32;
		xamlServiceProvider28.Add(typeFromHandle22, obj32 = new SimpleValueTargetProvider(array21, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(163, 25)));
		object obj33 = staticResourceExtension42.ProvideValue(xamlServiceProvider28);
		settingsButton5.SetValue(VisualElement.StyleProperty, (obj33 == null || !typeof(BindingBase).IsAssignableFrom(obj33.GetType())) ? obj33 : obj33);
		settingsButton5.Tapped += inAppPurchasePageV.btnNotRus_Clicked;
		verticalStackLayout3.Children.Add(settingsButton5);
		label13.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label13.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		translateExtension15.Text = "inapp_FAQLabel";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		label13.SetBinding(Label.TextProperty, binding22);
		staticResourceExtension21.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 7];
		array22[0] = appThemeBindingExtension7;
		array22[1] = label13;
		array22[2] = verticalStackLayout3;
		array22[3] = grid;
		array22[4] = scrollView;
		array22[5] = grid2;
		array22[6] = inAppPurchasePageV;
		object obj34;
		xamlServiceProvider29.Add(typeFromHandle23, obj34 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider29.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(170, 25)));
		object dark5 = staticResourceExtension43.ProvideValue(xamlServiceProvider29);
		appThemeBindingExtension7.Dark = dark5;
		staticResourceExtension22.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 7];
		array23[0] = appThemeBindingExtension7;
		array23[1] = label13;
		array23[2] = verticalStackLayout3;
		array23[3] = grid;
		array23[4] = scrollView;
		array23[5] = grid2;
		array23[6] = inAppPurchasePageV;
		object obj35;
		xamlServiceProvider30.Add(typeFromHandle24, obj35 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageV));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(170, 25)));
		object light5 = staticResourceExtension44.ProvideValue(xamlServiceProvider30);
		appThemeBindingExtension7.Light = light5;
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		xamlServiceProvider31.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label13, Label.TextColorProperty));
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(170, 25)));
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider31);
		label13.SetBinding(Label.TextColorProperty, binding23);
		label13.SetValue(Label.TextDecorationsProperty, TextDecorations.Underline);
		tapGestureRecognizer4.Tapped += inAppPurchasePageV.faqLabelTapped_Tapped;
		label13.GestureRecognizers.Add(tapGestureRecognizer4);
		verticalStackLayout3.Children.Add(label13);
		grid.Children.Add(verticalStackLayout3);
		scrollView.Content = grid;
		grid2.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.InputTransparentProperty, true);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid2.Children.Add(activityFrame);
		inAppPurchasePageV.SetValue(ContentPage.ContentProperty, grid2);
	}
}
