using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Pages;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.Devices;
using Newtonsoft.Json;

[BabelProtect]
internal static class aa
{
	private enum OnlineResult
	{
		Valid,
		NotValid,
		ConnectionFail
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<KeyValuePair<string, string>, bool> _003C_003E9__8_0;

		public static Func<KeyValuePair<string, string>, bool> _003C_003E9__8_1;

		public static Func<KeyValuePair<string, string>, bool> _003C_003E9__8_2;

		public static Func<KeyValuePair<string, string>, string> _003C_003E9__8_3;

		public static Func<KeyValuePair<string, string>, string> _003C_003E9__8_4;

		public static Func<string, string> _003C_003E9__8_5;

		internal bool _003CGetSignature_003Eb__8_0(KeyValuePair<string, string> x)
		{
			return x.Value != "";
		}

		internal bool _003CGetSignature_003Eb__8_1(KeyValuePair<string, string> x)
		{
			return x.Key != "signature";
		}

		internal bool _003CGetSignature_003Eb__8_2(KeyValuePair<string, string> x)
		{
			return x.Value != null;
		}

		internal string _003CGetSignature_003Eb__8_3(KeyValuePair<string, string> x)
		{
			return x.Key;
		}

		internal string _003CGetSignature_003Eb__8_4(KeyValuePair<string, string> x)
		{
			return x.Value;
		}

		internal string _003CGetSignature_003Eb__8_5(string x)
		{
			return x;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckAtDeviceSelection_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string device_name;

		public string device_id;

		private string _003Csn_003E5__2;

		private TaskAwaiter<(bool, string, string, string)> _003C_003Eu__1;

		private TaskAwaiter<OnlineResult> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				TaskAwaiter<(bool, string, string, string)> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				TaskAwaiter<OnlineResult> awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0175;
				}
				if (!SharedSettings.Current.AdsProductPurchased || SharedSettings.Current.WhitelistDeviceActivated)
				{
					if (PlatformHelper.AppMarket == Markets.RUS || PlatformHelper.AppMarket == Markets.Rustore)
					{
						SharedSettings.Current.WhitelistDeviceActivated = false;
						SharedSettings.Current.WhitelistDeviceSN = "";
					}
					else if (!(device_name != a()))
					{
						awaiter = e(device_id).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d3;
					}
				}
				goto end_IL_0007;
				IL_0175:
				if (awaiter2.GetResult() == OnlineResult.Valid)
				{
					SharedSettings.Current.WhitelistDeviceActivated = true;
					SharedSettings.Current.WhitelistDeviceSN = _003Csn_003E5__2;
					SharedSettings.Current.AdsProductPurchased = true;
					LiveDataPIDModel.SetShouldHideForSelectedPids();
					c();
				}
				goto end_IL_0007;
				IL_00d3:
				(bool, string, string, string) result = awaiter.GetResult();
				_003Csn_003E5__2 = result.Item2;
				string item = result.Item3;
				string item2 = result.Item4;
				if (!string.IsNullOrEmpty(_003Csn_003E5__2) && !string.IsNullOrEmpty(item) && !string.IsNullOrEmpty(item2))
				{
					awaiter2 = p(_003Csn_003E5__2, item, item2).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0175;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csn_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csn_003E5__2 = null;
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
	private struct _003CCheckDeviceAtConnection_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string device_id;

		private string _003Csn_003E5__2;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<(bool, string, string, string)> _003C_003Eu__2;

		private long _003CdtTicks_003E5__3;

		private TaskAwaiter<OnlineResult> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				TaskAwaiter awaiter3;
				TaskAwaiter<(bool, string, string, string)> awaiter2;
				TaskAwaiter<OnlineResult> awaiter;
				bool flag;
				string text2;
				string text3;
				switch (num)
				{
				default:
					if (!SharedSettings.Current.AdsProductPurchased || SharedSettings.Current.WhitelistDeviceActivated)
					{
						Guid result;
						if (PlatformHelper.AppMarket == Markets.RUS || PlatformHelper.AppMarket == Markets.Rustore)
						{
							SharedSettings.Current.WhitelistDeviceActivated = false;
							SharedSettings.Current.WhitelistDeviceSN = "";
						}
						else if (!Guid.TryParse(device_id, out result))
						{
							if (SharedSettings.Current.AdsProductPurchased && SharedSettings.Current.WhitelistDeviceActivated)
							{
								SharedSettings.Current.AdsProductPurchased = false;
								SharedSettings.Current.WhitelistDeviceActivated = false;
								SharedSettings.Current.WhitelistDeviceSN = "";
								c();
							}
						}
						else
						{
							string text = "";
							if (SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth)
							{
								text = SharedSettings.Current.BTDeviceName;
							}
							if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE)
							{
								text = SharedSettings.Current.BTLEDeviceName;
							}
							if (text == a() && !SharedSettings.Current.AdsProductPurchased)
							{
								awaiter3 = b(device_id, text).GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
								goto IL_016b;
							}
							if (SharedSettings.Current.WhitelistDeviceActivated)
							{
								if (text != a())
								{
									SharedSettings.Current.WhitelistDeviceActivated = false;
									SharedSettings.Current.WhitelistDeviceSN = "";
									SharedSettings.Current.AdsProductPurchased = false;
									c();
								}
								awaiter2 = e(device_id).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_021b;
							}
						}
					}
					goto end_IL_0007;
				case 0:
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016b;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021b;
				case 2:
					awaiter = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02fd;
				case 3:
					{
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02fd:
					switch (awaiter.GetResult())
					{
					case OnlineResult.Valid:
						SharedSettings.Current.LastTimeLicenceChecked = _003CdtTicks_003E5__3;
						break;
					default:
						SharedSettings.Current.WhitelistDeviceActivated = false;
						SharedSettings.Current.WhitelistDeviceSN = "";
						SharedSettings.Current.AdsProductPurchased = false;
						c();
						break;
					case OnlineResult.ConnectionFail:
						break;
					}
					goto end_IL_0007;
					IL_016b:
					awaiter3.GetResult();
					goto end_IL_0007;
					IL_021b:
					(flag, _003Csn_003E5__2, text2, text3) = awaiter2.GetResult();
					if (flag)
					{
						_003CdtTicks_003E5__3 = DateTimeNowHelper.NowSafe.Ticks;
						if (new TimeSpan(_003CdtTicks_003E5__3 - SharedSettings.Current.LastTimeLicenceChecked) >= SharedSettings.Current.LicenseCheckPeriod || SharedSettings.Current.LastTimeLicenceChecked > _003CdtTicks_003E5__3)
						{
							awaiter = p(_003Csn_003E5__2, text2, text3).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_02fd;
						}
					}
					else
					{
						if (!string.IsNullOrEmpty(_003Csn_003E5__2) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
						{
							awaiter = p(_003Csn_003E5__2, text2, text3).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__3 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							break;
						}
						if (SharedSettings.Current.WhitelistDeviceActivated)
						{
							SharedSettings.Current.WhitelistDeviceActivated = false;
							SharedSettings.Current.WhitelistDeviceSN = "";
							SharedSettings.Current.AdsProductPurchased = false;
							c();
						}
					}
					goto end_IL_0007;
				}
				if (awaiter.GetResult() == OnlineResult.Valid)
				{
					SharedSettings.Current.WhitelistDeviceActivated = true;
					SharedSettings.Current.WhitelistDeviceSN = _003Csn_003E5__2;
					SharedSettings.Current.AdsProductPurchased = true;
					c();
				}
				else
				{
					SharedSettings.Current.WhitelistDeviceActivated = false;
					SharedSettings.Current.WhitelistDeviceSN = "";
					SharedSettings.Current.AdsProductPurchased = false;
					c();
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csn_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csn_003E5__2 = null;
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
	private struct _003CCheckOffline_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(bool, string, string, string)> _003C_003Et__builder;

		public string device_id;

		private BTLEDeviceSelectorViewModel _003CbtModel_003E5__2;

		private TaskAwaiter<(string, string)> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(bool, string, string, string) result;
			try
			{
				if (num == 0)
				{
					goto IL_0041;
				}
				if (PlatformHelper.AppMarket != Markets.RUS && PlatformHelper.AppMarket != Markets.Rustore)
				{
					_003CbtModel_003E5__2 = new BTLEDeviceSelectorViewModel();
					goto IL_0041;
				}
				result = (false, "", "", "");
				goto end_IL_0007;
				IL_0041:
				try
				{
					TaskAwaiter<(string, string)> awaiter;
					if (num != 0)
					{
						awaiter = f(device_id).GetAwaiter();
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
					var (text, text2) = awaiter.GetResult();
					if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || !text.Contains(" SN"))
					{
						SharedSettings.Current.WhitelistDeviceSN = "";
						if (SharedSettings.Current.WhitelistDeviceActivated)
						{
							SharedSettings.Current.WhitelistDeviceActivated = false;
							SharedSettings.Current.AdsProductPurchased = false;
							c();
						}
					}
					string text3 = text.Substring(text.IndexOf(" SN") + 3);
					string item = text.Substring(0, text.IndexOf(" "));
					result = ((!(SharedSettings.Current.WhitelistDeviceSN == text3)) ? (false, text3, text2, item) : (true, text3, text2, item));
				}
				catch (Exception)
				{
					result = (false, "", "", "");
				}
				finally
				{
					if (num < 0)
					{
						_003CbtModel_003E5__2?.Dispose();
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbtModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbtModel_003E5__2 = null;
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
	private struct _003CCheckOnline_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<OnlineResult> _003C_003Et__builder;

		public string sn;

		public string seed;

		public string key;

		private Dictionary<string, string> _003CrequestDict_003E5__2;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			OnlineResult result;
			try
			{
				TaskAwaiter<string> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				}
				if (PlatformHelper.AppMarket != Markets.RUS && PlatformHelper.AppMarket != Markets.Rustore)
				{
					_003CrequestDict_003E5__2 = k(sn, seed, key);
					string data = JsonConvert.SerializeObject(_003CrequestDict_003E5__2);
					awaiter = HttpDownloader.Post("https://node4.carscanner.info/scanx", data).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00ad;
				}
				result = OnlineResult.NotValid;
				goto end_IL_0007;
				IL_00ad:
				string result2 = awaiter.GetResult();
				if (string.IsNullOrEmpty(result2))
				{
					result = OnlineResult.ConnectionFail;
				}
				else
				{
					try
					{
						Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(result2);
						if (dictionary == null || !o(_003CrequestDict_003E5__2, dictionary) || !(dictionary["isValid"] == "true") || !(_003CrequestDict_003E5__2["sn"] == dictionary["sn"]) || !(_003CrequestDict_003E5__2["seed"] == dictionary["seed"]) || !(_003CrequestDict_003E5__2["key"] == dictionary["key"]))
						{
							goto end_IL_00c5;
						}
						result = OnlineResult.Valid;
						goto end_IL_0007;
						end_IL_00c5:;
					}
					catch (Exception)
					{
					}
					result = OnlineResult.NotValid;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrequestDict_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrequestDict_003E5__2 = null;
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
	private struct _003CReadSNFromRokodil_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(string, string)> _003C_003Et__builder;

		public string device_guid;

		private BTLEConnection _003Cconnection_003E5__2;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private int _003Cseed_003E5__3;

		private TaskAwaiter _003C_003Eu__2;

		private ValueTaskAwaiter<byte[]> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(string, string) result;
			try
			{
				TaskAwaiter<bool> awaiter3;
				TaskAwaiter awaiter2;
				ValueTaskAwaiter<byte[]> awaiter;
				byte[] result2;
				string item;
				switch (num)
				{
				default:
				{
					Guid service = Guid.Parse("(0000fee0-0000-1000-8000-00805f9b34fb)");
					Guid input = Guid.Parse("(0000fee2-0000-1000-8000-00805f9b34fb)");
					Guid output = Guid.Parse("(0000fee1-0000-1000-8000-00805f9b34fb)");
					_003Cconnection_003E5__2 = new BTLEConnection(service, input, output);
					awaiter3 = _003Cconnection_003E5__2.ConnectAsync(device_guid, PCLDebugStream.CurrentInstance).GetAwaiter();
					if (!awaiter3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
					goto IL_00b5;
				}
				case 0:
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				case 2:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c1;
				case 3:
					{
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0228;
					}
					IL_015f:
					awaiter2.GetResult();
					awaiter2 = Task.Delay(1000).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_01c1;
					IL_00b5:
					if (awaiter3.GetResult())
					{
						Random random = new Random();
						_003Cseed_003E5__3 = random.Next(1000, 9999);
						awaiter2 = _003Cconnection_003E5__2.WriteBytesAsync(Encoding.ASCII.GetBytes("ATI" + _003Cseed_003E5__3.ToString("0000"))).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_015f;
					}
					result = ("", "");
					break;
					IL_0228:
					result2 = awaiter.GetResult();
					item = Encoding.ASCII.GetString(result2);
					_003Cconnection_003E5__2.Disconect();
					result = (item, _003Cseed_003E5__3.ToString("0000"));
					break;
					IL_01c1:
					awaiter2.GetResult();
					awaiter = _003Cconnection_003E5__2.ReadBytesAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__3 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0228;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconnection_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconnection_003E5__2 = null;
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
	private struct _003CTest_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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

	public static string a()
	{
		return af.a(23391);
	}

	[AsyncStateMachine(typeof(_003CCheckAtDeviceSelection_003Ed__1))]
	internal static Task b(string device_id, string device_name)
	{
		_003CCheckAtDeviceSelection_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.d(101);
			int num2 = -11;
			while (true)
			{
				num2 ^= 0x79;
				while (true)
				{
					IL_003a:
					int num3 = af.e(118);
					while (true)
					{
						switch (num3 ^ 0x78)
						{
						case -116:
							break;
						default:
							goto IL_003a;
						case -118:
							goto IL_0044;
						case -117:
							goto IL_005e;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case -116:
							break;
						default:
							goto IL_0059;
						case -118:
							goto IL_006d;
						case -117:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 121:
							goto IL_00a4;
						case 122:
							goto IL_00b9;
						case 123:
							goto IL_00c9;
						case 124:
							goto IL_00d9;
						case 125:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -14;
						break;
						IL_00d9:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 8;
						goto IL_0012;
						IL_00c9:
						stateMachine._003C_003E1__state = -1;
						num = 9;
						goto IL_0012;
						IL_00b9:
						stateMachine.device_id = device_id;
						num = 12;
						goto IL_0012;
						IL_00a4:
						stateMachine.device_name = device_name;
						num = af.d(99);
						goto IL_0012;
						IL_005e:
						num2 = al.ac(90);
						num3 = -12;
						continue;
						IL_0059:
						num3 = -13;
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

	private static void c()
	{
		SimpleMainPage.Instance?.UpdateMainButtons();
		if (App.OBDReader != null && 0 == 0 && App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
		{
			try
			{
				LiveDataPIDModel.SetShouldHideForSelectedPids();
				SimpleMainPage.Instance?.UpdateMainButtons();
			}
			catch (Exception)
			{
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckDeviceAtConnection_003Ed__3))]
	internal static Task d(string device_id)
	{
		_003CCheckDeviceAtConnection_003Ed__3 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.e(120);
			int num2 = -13;
			while (true)
			{
				num2 ^= 0x75;
				while (true)
				{
					IL_003a:
					int num3 = af.d(86);
					while (true)
					{
						switch (num3 ^ 0x73)
						{
						case 122:
							break;
						default:
							goto IL_003a;
						case 120:
							goto IL_0044;
						case 121:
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
						case -117:
							goto IL_00a0;
						case -116:
							goto IL_00b0;
						case -115:
							goto IL_00c6;
						case -114:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -16;
						break;
						IL_00c6:
						stateMachine.device_id = device_id;
						num = al.ab(73);
						goto IL_0012;
						IL_00b0:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -6;
						goto IL_0012;
						IL_00a0:
						stateMachine._003C_003E1__state = -1;
						num = -8;
						goto IL_0012;
						IL_0044:
						num2 = ah.z(108);
						num3 = 9;
						continue;
						IL_0066:
						num3 = 11;
						continue;
						IL_0012:
						num ^= 0x74;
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

	[AsyncStateMachine(typeof(_003CCheckOffline_003Ed__4))]
	private static Task<(bool, string, string, string)> e(string device_id)
	{
		_003CCheckOffline_003Ed__4 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(bool, string, string, string)>.Create();
		while (true)
		{
			int num = af.e(119);
			int num2 = -9;
			while (true)
			{
				num2 ^= 0x7D;
				while (true)
				{
					IL_003a:
					int num3 = al.ab(68);
					while (true)
					{
						switch (num3 ^ 0x77)
						{
						case -114:
							break;
						default:
							goto IL_003a;
						case -116:
							goto IL_0044;
						case -115:
							goto IL_0051;
						}
						break;
						IL_0051:
						switch (num2)
						{
						case -118:
							break;
						default:
							goto IL_0066;
						case -120:
							goto IL_006d;
						case -119:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 120:
							goto IL_00a0;
						case 121:
							goto IL_00b5;
						case 122:
							goto IL_00c5;
						case 123:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -12;
						break;
						IL_00c5:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 8;
						goto IL_0012;
						IL_00b5:
						stateMachine._003C_003E1__state = -1;
						num = 9;
						goto IL_0012;
						IL_00a0:
						stateMachine.device_id = device_id;
						num = af.d(86);
						goto IL_0012;
						IL_0044:
						num2 = af.d(104);
						num3 = -7;
						continue;
						IL_0066:
						num3 = -5;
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

	[AsyncStateMachine(typeof(_003CReadSNFromRokodil_003Ed__5))]
	private static Task<(string, string)> f(string device_guid)
	{
		_003CReadSNFromRokodil_003Ed__5 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(string, string)>.Create();
		while (true)
		{
			int num = af.c(59);
			int num2 = -6;
			while (true)
			{
				num2 ^= 0x77;
				while (true)
				{
					IL_003a:
					int num3 = af.d(91);
					while (true)
					{
						switch (num3 ^ 0x7D)
						{
						case 122:
							break;
						default:
							goto IL_003a;
						case 120:
							goto IL_0044;
						case 121:
							goto IL_0050;
						}
						break;
						IL_0050:
						switch (num2)
						{
						case -115:
							break;
						default:
							goto IL_0065;
						case -117:
							goto IL_006b;
						case -116:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006b:
						switch (num)
						{
						case 117:
							goto IL_009b;
						case 118:
							goto IL_00b0;
						case 119:
							goto IL_00c6;
						case 120:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -5;
						break;
						IL_00c6:
						stateMachine._003C_003E1__state = -1;
						num = 3;
						goto IL_0012;
						IL_00b0:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 13;
						goto IL_0012;
						IL_009b:
						stateMachine.device_guid = device_guid;
						num = al.ab(74);
						goto IL_0012;
						IL_0044:
						num2 = al.ac(79);
						num3 = 7;
						continue;
						IL_0065:
						num3 = 5;
						continue;
						IL_0012:
						num ^= 0x75;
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

	private static string g(string str)
	{
		return h(str + h(str));
	}

	private static string h(string input)
	{
		SHA1Managed sHA1Managed = new SHA1Managed();
		try
		{
			byte[] array = sHA1Managed.ComputeHash(Encoding.UTF8.GetBytes(input));
			StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
			byte[] array2 = array;
			int num4 = default;
			byte b2 = default;
			while (true)
			{
				int num = af.c(55);
				int num2 = 1;
				while (true)
				{
					num2 ^= 0x7A;
					while (true)
					{
						IL_0054:
						int num3 = al.ab(68);
						while (true)
						{
							switch (num3 ^ 0x77)
							{
							case -114:
								break;
							default:
								goto IL_0054;
							case -116:
								goto IL_005f;
							case -115:
								goto IL_006e;
							}
							break;
							IL_006e:
							switch (num2)
							{
							case 123:
								break;
							default:
								goto IL_0084;
							case 121:
								goto end_IL_002e;
							case 122:
								goto IL_009a;
							}
							goto IL_0025;
							IL_009a:
							switch (num)
							{
							case 123:
								if (num4 != 0)
								{
									goto IL_00c8;
								}
								goto IL_0111;
							case 124:
								goto IL_00d0;
							case 125:
								goto IL_00e3;
							case 126:
								goto IL_00ed;
							case 127:
								{
									num4++;
									goto IL_0111;
								}
								IL_0111:
								if (num4 >= array2.Length)
								{
									return stringBuilder.ToString();
								}
								goto IL_00d0;
							}
							num2 = 3;
							break;
							IL_00ed:
							stringBuilder.Append(b2.ToString(af.a(22701)));
							num = 5;
							goto IL_0025;
							IL_00e3:
							num4 = 0;
							num = 1;
							goto IL_0025;
							IL_00c8:
							num = 6;
							goto IL_0025;
							IL_00d0:
							b2 = array2[num4];
							num = af.d(91);
							goto IL_0025;
							IL_005f:
							num2 = af.c(59);
							num3 = -7;
							continue;
							IL_0084:
							num3 = -5;
							continue;
							IL_0025:
							num ^= 0x7A;
							goto IL_005f;
						}
						break;
					}
					continue;
					end_IL_002e:
					break;
				}
			}
		}
		finally
		{
			if (sHA1Managed != null && 0 == 0)
			{
				((IDisposable)sHA1Managed).Dispose();
			}
		}
	}

	private static string i(IDictionary<string, string> formData, string secretKey = "")
	{
		if (string.IsNullOrEmpty(secretKey) && 0 == 0)
		{
			secretKey = af.a(22702);
		}
		Func<KeyValuePair<string, string>, bool> func = _003C_003Ec._003C_003E9__8_0;
		if (func == null || 1 == 0)
		{
			func = (_003C_003Ec._003C_003E9__8_0 = (KeyValuePair<string, string> keyValuePair) => keyValuePair.Value != "");
		}
		IEnumerable<KeyValuePair<string, string>> source = formData.Where(func);
		Func<KeyValuePair<string, string>, bool> func2 = _003C_003Ec._003C_003E9__8_1;
		if (func2 == null || 1 == 0)
		{
			func2 = (_003C_003Ec._003C_003E9__8_1 = (KeyValuePair<string, string> keyValuePair) => keyValuePair.Key != "signature");
		}
		IEnumerable<KeyValuePair<string, string>> source2 = source.Where(func2);
		Func<KeyValuePair<string, string>, bool> func3 = _003C_003Ec._003C_003E9__8_2;
		if (func3 == null || 1 == 0)
		{
			func3 = (_003C_003Ec._003C_003E9__8_2 = (KeyValuePair<string, string> keyValuePair) => keyValuePair.Value != null);
		}
		IEnumerable<KeyValuePair<string, string>> source3 = source2.Where(func3);
		Func<KeyValuePair<string, string>, string> func4 = _003C_003Ec._003C_003E9__8_3;
		if (func4 == null || 1 == 0)
		{
			func4 = (_003C_003Ec._003C_003E9__8_3 = (KeyValuePair<string, string> keyValuePair) => keyValuePair.Key);
		}
		IOrderedEnumerable<KeyValuePair<string, string>> source4 = source3.OrderBy(func4);
		Func<KeyValuePair<string, string>, string> func5 = _003C_003Ec._003C_003E9__8_4;
		if (func5 == null || 1 == 0)
		{
			func5 = (_003C_003Ec._003C_003E9__8_4 = (KeyValuePair<string, string> keyValuePair) => keyValuePair.Value);
		}
		string[] source5 = source4.Select(func5).ToArray();
		Func<string, string> func6 = _003C_003Ec._003C_003E9__8_5;
		if (func6 == null || 1 == 0)
		{
			func6 = (_003C_003Ec._003C_003E9__8_5 = (string result) => result);
		}
		return g(g(string.Join("", source5.Select(func6)) + secretKey));
	}

	private static string j()
	{
		return g(Hardware.DeviceID + DeviceInfo.Manufacturer + DeviceInfo.Model);
	}

	private static Dictionary<string, string> k(string sn, string seed, string key)
	{
		Random random = new Random();
		byte[] array = new byte[12];
		random.NextBytes(array);
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			[af.a(22541)] = sn,
			[af.a(22640)] = seed,
			[af.a(22647)] = key,
			[af.a(22635)] = j(),
			[af.a(22626)] = BitHelpers.ByteArrayToHexString(array)
		};
		string value = i(dictionary);
		dictionary[af.a(22617)] = value;
		return dictionary;
	}

	[AsyncStateMachine(typeof(_003CTest_003Ed__11))]
	public static void l()
	{
		_003CTest_003Ed__11 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		while (true)
		{
			int num = al.ac(82);
			int num2 = -1;
			while (true)
			{
				num2 ^= 0x73;
				while (true)
				{
					IL_0037:
					int num3 = al.ab(66);
					while (true)
					{
						switch (num3 ^ 0x7A)
						{
						case -116:
							break;
						default:
							goto IL_0037;
						case -118:
							goto IL_0041;
						case -117:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case -116:
							break;
						default:
							goto IL_0056;
						case -118:
							goto end_IL_0016;
						case -117:
							goto IL_0076;
						}
						goto IL_000f;
						IL_0076:
						switch (num)
						{
						case 115:
							goto IL_0095;
						case 116:
							goto IL_00a4;
						case 117:
							return;
						}
						num2 = -7;
						break;
						IL_00a4:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 0;
						goto IL_000f;
						IL_0095:
						stateMachine._003C_003E1__state = -1;
						num = 1;
						goto IL_000f;
						IL_005b:
						num2 = ah.z(110);
						num3 = -10;
						continue;
						IL_0056:
						num3 = -15;
						continue;
						IL_000f:
						num ^= 0x75;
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

	private static int m(string str, int seed)
	{
		int num = seed;
		int num5 = default;
		while (true)
		{
			int num2 = af.d(89);
			int num3 = -7;
			while (true)
			{
				num3 ^= 0x73;
				while (true)
				{
					IL_0033:
					int num4 = af.d(97);
					while (true)
					{
						switch (num4 ^ 0x7A)
						{
						case -114:
							break;
						default:
							goto IL_0033;
						case -116:
							goto IL_003e;
						case -115:
							goto IL_0059;
						}
						break;
						IL_003e:
						switch (num3)
						{
						case -118:
							break;
						default:
							goto IL_0053;
						case -120:
							goto IL_0069;
						case -119:
							goto end_IL_000f;
						}
						goto IL_0008;
						IL_0069:
						switch (num2)
						{
						case 121:
							if (num5 % 2 != 0)
							{
								goto IL_00a5;
							}
							goto IL_00e3;
						case 122:
							if (num5 != 0)
							{
								goto IL_00b0;
							}
							goto IL_00f1;
						case 123:
							goto IL_00b8;
						case 124:
							goto IL_00d1;
						case 125:
							{
								if (1 == 0)
								{
									goto IL_00e3;
								}
								num -= num5;
								goto IL_00ed;
							}
							IL_00f1:
							if (num5 >= str.Length)
							{
								return Math.Abs(num);
							}
							goto IL_00b8;
							IL_00e3:
							num ^= num5;
							goto IL_00ed;
							IL_00ed:
							num5++;
							goto IL_00f1;
						}
						num3 = -6;
						break;
						IL_00d1:
						num5 = 0;
						num2 = 14;
						goto IL_0008;
						IL_00b0:
						num2 = 15;
						goto IL_0008;
						IL_00a5:
						num2 = 9;
						goto IL_0008;
						IL_00b8:
						num = (num + str[num5]) ^ seed;
						num2 = af.d(100);
						goto IL_0008;
						IL_0059:
						num3 = af.d(114);
						num4 = -12;
						continue;
						IL_0053:
						num4 = -9;
						continue;
						IL_0008:
						num2 ^= 0x74;
						goto IL_0059;
					}
					break;
				}
				continue;
				end_IL_000f:
				break;
			}
		}
	}

	private static int n(string s_key, string s_devid, string s_salt)
	{
		DateTime lastUtcTime = OnlineTime.LastUtcTime;
		int seed = lastUtcTime.Day * lastUtcTime.Month * (int)lastUtcTime.DayOfWeek;
		int num = m(s_key, seed);
		int num2 = m(s_devid, seed);
		int num3 = m(s_salt, seed);
		return num ^ num2 ^ num3;
	}

	private static bool o(Dictionary<string, string> request, Dictionary<string, string> response)
	{
		if (!response.ContainsKey(af.a(22611)) || false || !response.ContainsKey(af.a(22612)) || false || !response.ContainsKey(af.a(22611)) || false || !response.ContainsKey(af.a(22607)) || false || !response.ContainsKey(af.a(22599)) || false || !response.ContainsKey(af.a(22971)) || false || !response.ContainsKey(af.a(22963)) || false || !response.ContainsKey(af.a(22966)) || false || !response.ContainsKey(af.a(22959)) || false || !response.ContainsKey(af.a(22946)) || 1 == 0)
		{
			return false;
		}
		if (n(request[af.a(22611)] + request[af.a(22959)] + request[af.a(22599)], request[af.a(22612)], response[af.a(22963)]).ToString(CultureInfo.InvariantCulture) != response[af.a(22966)] && 0 == 0)
		{
			return false;
		}
		if (i(response) != response[af.a(22946)] && 0 == 0)
		{
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CCheckOnline_003Ed__16))]
	private static Task<OnlineResult> p(string sn, string seed, string key)
	{
		_003CCheckOnline_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<OnlineResult>.Create();
		while (true)
		{
			int num = af.c(64);
			int num2 = -6;
			while (true)
			{
				num2 ^= 0x75;
				while (true)
				{
					IL_003a:
					int num3 = al.ac(82);
					while (true)
					{
						switch (num3 ^ 0x7C)
						{
						case 123:
							break;
						default:
							goto IL_003a;
						case 121:
							goto IL_0044;
						case 122:
							goto IL_0050;
						}
						break;
						IL_0050:
						switch (num2)
						{
						case -113:
							break;
						default:
							goto IL_0065;
						case -115:
							goto IL_006b;
						case -114:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006b:
						switch (num)
						{
						case 117:
							goto IL_00a6;
						case 118:
							goto IL_00b6;
						case 119:
							goto IL_00cc;
						case 120:
							goto IL_00e1;
						case 121:
							goto IL_00f0;
						case 122:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -5;
						break;
						IL_00f0:
						stateMachine._003C_003E1__state = -1;
						num = 2;
						goto IL_0012;
						IL_00e1:
						stateMachine.seed = seed;
						num = 3;
						goto IL_0012;
						IL_00cc:
						stateMachine.key = key;
						num = af.d(100);
						goto IL_0012;
						IL_00b6:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 14;
						goto IL_0012;
						IL_00a6:
						stateMachine.sn = sn;
						num = 12;
						goto IL_0012;
						IL_0044:
						num2 = ah.z(110);
						num3 = 7;
						continue;
						IL_0065:
						num3 = 5;
						continue;
						IL_0012:
						num ^= 0x74;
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
}
