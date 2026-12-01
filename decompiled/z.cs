using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;

[BabelProtect]
public class z
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public bool isCurrencyRub;

		public SemaphoreSlim semaphore;

		internal void _003CIsRuCurrency_003Eb__0(List<IProduct> products, string DebugString)
		{
			if (products == null || products.Count == 0 || (products.Count > 0 && products[0] == null))
			{
				try
				{
					if (semaphore.CurrentCount < 1)
					{
						semaphore.Release();
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			IProduct product = products[0];
			if (product.CurrencyCode == "RUB" || product.CurrencyCode == "rub" || product.CurrencyCode == "Rub")
			{
				isCurrencyRub = true;
			}
			try
			{
				if (semaphore.CurrentCount < 1)
				{
					semaphore.Release();
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetResponseFromDB_IP_COM_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				TaskAwaiter<string> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0067;
				}
				if (db_ip_response == null)
				{
					awaiter = HttpDownloader.Get("https://api.db-ip.com/v2/free/self", 5).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0067;
				}
				goto end_IL_0007;
				IL_0067:
				string result = awaiter.GetResult();
				if (result != null && result.Contains("countryCode"))
				{
					db_ip_response = result;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CIsRuCurrency_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool?> _003C_003Et__builder;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		private string _003CproductId_003E5__2;

		private ICustomInAppManager _003Cmanager_003E5__3;

		private ProductsReceivedEvent _003ConProductsReceived_003E5__4;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool? result;
			try
			{
				TaskAwaiter<bool> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0201;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
				if (PlatformHelper.AppMarket != Markets.Rustore && PlatformHelper.AppMarket != Markets.RUS)
				{
					_003C_003E8__1.isCurrencyRub = false;
					if (PlatformHelper.AppMarket == Markets.GooglePlay || PlatformHelper.AppMarket == Markets.HMS || PlatformHelper.AppMarket == Markets.AppStore)
					{
						_003CproductId_003E5__2 = "";
						switch (PlatformHelper.AppMarket)
						{
						case Markets.GooglePlay:
							_003CproductId_003E5__2 = "ovz.carscanner.pro3";
							break;
						case Markets.HMS:
							_003CproductId_003E5__2 = "ovz.carscanner.pro3";
							break;
						case Markets.AppStore:
							_003CproductId_003E5__2 = "ovz.CarScanner.ProL4";
							break;
						}
						_003Cmanager_003E5__3 = PlatformHelper.CommonService.GetNewInAppManagerInstance();
						_003Cmanager_003E5__3.Initialize();
						awaiter = _003Cmanager_003E5__3.CanMakePayments().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_011f;
					}
					goto IL_023a;
				}
				result = true;
				goto end_IL_0007;
				IL_0201:
				awaiter.GetResult();
				_003Cmanager_003E5__3.OnProductsReceived -= _003ConProductsReceived_003E5__4;
				_003Cmanager_003E5__3.FreeResources();
				_003CproductId_003E5__2 = null;
				_003Cmanager_003E5__3 = null;
				_003ConProductsReceived_003E5__4 = null;
				goto IL_023a;
				IL_011f:
				if (awaiter.GetResult())
				{
					_003C_003E8__1.semaphore = new SemaphoreSlim(0, 1);
					_003ConProductsReceived_003E5__4 = (List<IProduct> products, string DebugString) =>
					{
						if (products == null || products.Count == 0 || (products.Count > 0 && products[0] == null))
						{
							try
							{
								if (_003C_003E8__1.semaphore.CurrentCount < 1)
								{
									_003C_003E8__1.semaphore.Release();
								}
								return;
							}
							catch (Exception)
							{
								return;
							}
						}
						IProduct product = products[0];
						if (product.CurrencyCode == "RUB" || product.CurrencyCode == "rub" || product.CurrencyCode == "Rub")
						{
							_003C_003E8__1.isCurrencyRub = true;
						}
						try
						{
							if (_003C_003E8__1.semaphore.CurrentCount < 1)
							{
								_003C_003E8__1.semaphore.Release();
							}
						}
						catch (Exception)
						{
						}
					};
					_003Cmanager_003E5__3.OnProductsReceived -= _003ConProductsReceived_003E5__4;
					_003Cmanager_003E5__3.OnProductsReceived += _003ConProductsReceived_003E5__4;
					_003Cmanager_003E5__3.RequestProductData(new List<string> { _003CproductId_003E5__2 });
					awaiter = _003C_003E8__1.semaphore.WaitAsync(TimeSpan.FromSeconds(5L)).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0201;
				}
				result = null;
				goto end_IL_0007;
				IL_023a:
				result = _003C_003E8__1.isCurrencyRub;
				end_IL_0007:;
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
	private struct _003CIsRuIP_003Ed__0 : IAsyncStateMachine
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
				if (num == 0)
				{
					goto IL_003c;
				}
				TaskAwaiter<bool> awaiter;
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				}
				int num2;
				if (!PrecachedIsRuIP.HasValue || !PrecachedIsRuIP.HasValue)
				{
					num2 = 0;
					goto IL_003c;
				}
				result = PrecachedIsRuIP.Value;
				goto end_IL_0007;
				IL_0115:
				bool result2 = awaiter.GetResult();
				PrecachedIsRuIP = result2;
				result = result2;
				goto end_IL_0007;
				IL_003c:
				object obj;
				try
				{
					if (num != 0)
					{
						awaiter = b().GetAwaiter();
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
					bool result3 = awaiter.GetResult();
					PrecachedIsRuIP = result3;
					result = result3;
				}
				catch (Exception ex)
				{
					obj = ex;
					num2 = 1;
					goto IL_00b7;
				}
				goto end_IL_0007;
				IL_00b7:
				if (num2 == 1)
				{
					_ = (Exception)obj;
					awaiter = e().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0115;
				}
				throw null;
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
	private struct _003CIsRuIPV1_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				try
				{
					TaskAwaiter<string> awaiter;
					if (num != 0)
					{
						awaiter = HttpDownloader.Get(Encoding.ASCII.GetString(Convert.FromBase64String(Translate.GetString("ru_ipValidUri"))), 5).GetAwaiter();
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
					string result = awaiter.GetResult();
					if (result == null || !result.Contains("{\"countryCode\":\"RU\"}"))
					{
						goto end_IL_000a;
					}
					result2 = true;
					goto end_IL_0007;
					end_IL_000a:;
				}
				catch (Exception)
				{
				}
				result2 = false;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CIsRuIPV2_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = c().GetAwaiter();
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
				if (db_ip_response == null || !db_ip_response.Contains("countryCode"))
				{
					throw new ArgumentException("null data");
				}
				result = ((db_ip_response.Contains("\"countryCode\": \"RU\"") || db_ip_response.Contains("\"countryCode\": \"ru\"")) ? true : false);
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
	private struct _003CIsUA_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder<bool> _003C_003Et__builder;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num == 0 || ((f("RU") || f("UK")) && (h("RU") || h("UA"))))
				{
					try
					{
						TaskAwaiter<bool> awaiter;
						if (num != 0)
						{
							awaiter = d().GetAwaiter();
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
						if (!awaiter.GetResult())
						{
							goto end_IL_003e;
						}
						result = true;
						goto end_IL_0007;
						end_IL_003e:;
					}
					catch (Exception)
					{
						result = false;
						goto end_IL_0007;
					}
				}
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
	private struct _003CIsUkrIPV2_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				TaskAwaiter<string> awaiter;
				if (num != 0)
				{
					if (db_ip_response != null)
					{
						goto IL_0076;
					}
					awaiter = HttpDownloader.Get("https://api.db-ip.com/v2/free/self", 5).GetAwaiter();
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
				db_ip_response = awaiter.GetResult();
				goto IL_0076;
				IL_0076:
				if (db_ip_response == null)
				{
					throw new ArgumentException("null data");
				}
				result = ((db_ip_response.Contains("\"countryCode\": \"UA\"") || db_ip_response.Contains("\"countryCode\": \"ua\"")) ? true : false);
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

	public static bool? PrecachedIsRuIP;

	private static string db_ip_response;

	[AsyncStateMachine(typeof(_003CIsRuIP_003Ed__0))]
	public static Task<bool> a()
	{
		_003CIsRuIP_003Ed__0 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = af.d(114);
			int num2 = -1;
			while (true)
			{
				num2 ^= 0x6F;
				while (true)
				{
					IL_0037:
					int num3 = ah.z(107);
					while (true)
					{
						switch (num3 ^ 0x6C)
						{
						case -112:
							break;
						default:
							goto IL_0037;
						case -114:
							goto IL_0041;
						case -113:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case -112:
							break;
						default:
							goto IL_0056;
						case -114:
							goto end_IL_0016;
						case -113:
							goto IL_0076;
						}
						goto IL_000f;
						IL_0076:
						switch (num)
						{
						case -103:
							goto IL_0095;
						case -102:
							goto IL_00ab;
						case -101:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -31;
						break;
						IL_00ab:
						stateMachine._003C_003E1__state = -1;
						num = -8;
						goto IL_000f;
						IL_0095:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -6;
						goto IL_000f;
						IL_005b:
						num2 = ah.z(113);
						num3 = -4;
						continue;
						IL_0056:
						num3 = -29;
						continue;
						IL_000f:
						num ^= 0x61;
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

	[AsyncStateMachine(typeof(_003CIsRuIPV2_003Ed__2))]
	public static Task<bool> b()
	{
		_003CIsRuIPV2_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = ah.z(109);
			int num2 = 25;
			while (true)
			{
				num2 ^= 0x6B;
				while (true)
				{
					IL_003a:
					int num3 = ah.z(108);
					while (true)
					{
						switch (num3 ^ 0x69)
						{
						case -103:
							break;
						default:
							goto IL_003a;
						case -105:
							goto IL_0044;
						case -104:
							goto IL_0051;
						}
						break;
						IL_0051:
						switch (num2)
						{
						case 114:
							break;
						default:
							goto IL_0066;
						case 112:
							goto IL_006d;
						case 113:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 105:
							goto IL_0099;
						case 106:
							goto IL_00a9;
						case 107:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 26;
						break;
						IL_00a9:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 25;
						goto IL_0012;
						IL_0099:
						stateMachine._003C_003E1__state = -1;
						num = 24;
						goto IL_0012;
						IL_0044:
						num2 = ah.z(109);
						num3 = -16;
						continue;
						IL_0066:
						num3 = -2;
						continue;
						IL_0012:
						num ^= 0x72;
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

	[AsyncStateMachine(typeof(_003CGetResponseFromDB_IP_COM_003Ed__3))]
	[BabelProtect]
	private static Task c()
	{
		_003CGetResponseFromDB_IP_COM_003Ed__3 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = ah.z(107);
			int num2 = -7;
			while (true)
			{
				num2 ^= 0x6B;
				while (true)
				{
					IL_0037:
					int num3 = ah.z(109);
					while (true)
					{
						switch (num3 ^ 0x72)
						{
						case 107:
							break;
						default:
							goto IL_0037;
						case 105:
							goto IL_0041;
						case 106:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case -110:
							break;
						default:
							goto IL_0056;
						case -112:
							goto end_IL_0016;
						case -111:
							goto IL_0077;
						}
						goto IL_000f;
						IL_0077:
						switch (num)
						{
						case -110:
							goto IL_0096;
						case -109:
							goto IL_00a6;
						case -108:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -5;
						break;
						IL_00a6:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -28;
						goto IL_000f;
						IL_0096:
						stateMachine._003C_003E1__state = -1;
						num = -29;
						goto IL_000f;
						IL_005b:
						num2 = al.ab(68);
						num3 = 25;
						continue;
						IL_0056:
						num3 = 24;
						continue;
						IL_000f:
						num ^= 0x70;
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

	[AsyncStateMachine(typeof(_003CIsUkrIPV2_003Ed__4))]
	public static Task<bool> d()
	{
		_003CIsUkrIPV2_003Ed__4 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = al.ac(82);
			int num2 = -7;
			while (true)
			{
				num2 ^= 0x73;
				while (true)
				{
					IL_0037:
					int num3 = af.d(114);
					while (true)
					{
						switch (num3 ^ 0x73)
						{
						case -118:
							break;
						default:
							goto IL_0037;
						case -120:
							goto IL_0041;
						case -119:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case -118:
							break;
						default:
							goto IL_0056;
						case -120:
							goto end_IL_0016;
						case -119:
							goto IL_0077;
						}
						goto IL_000f;
						IL_0077:
						switch (num)
						{
						case 123:
							goto IL_0096;
						case 124:
							goto IL_00ab;
						case 125:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -5;
						break;
						IL_00ab:
						stateMachine._003C_003E1__state = -1;
						num = 1;
						goto IL_000f;
						IL_0096:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 7;
						goto IL_000f;
						IL_005b:
						num2 = al.ab(68);
						num3 = -7;
						continue;
						IL_0056:
						num3 = -6;
						continue;
						IL_000f:
						num ^= 0x7A;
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

	[AsyncStateMachine(typeof(_003CIsRuIPV1_003Ed__6))]
	public static Task<bool> e()
	{
		_003CIsRuIPV1_003Ed__6 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = al.ac(77);
			int num2 = -13;
			while (true)
			{
				num2 ^= 0x78;
				while (true)
				{
					IL_0037:
					int num3 = af.d(89);
					while (true)
					{
						switch (num3 ^ 0x74)
						{
						case 125:
							break;
						default:
							goto IL_0037;
						case 123:
							goto IL_0041;
						case 124:
							goto IL_004e;
						}
						break;
						IL_004e:
						switch (num2)
						{
						case -117:
							break;
						default:
							goto IL_0063;
						case -119:
							goto end_IL_0016;
						case -118:
							goto IL_0077;
						}
						goto IL_000f;
						IL_0077:
						switch (num)
						{
						case 121:
							goto IL_0096;
						case 122:
							goto IL_00a5;
						case 123:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -15;
						break;
						IL_00a5:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 7;
						goto IL_000f;
						IL_0096:
						stateMachine._003C_003E1__state = -1;
						num = 6;
						goto IL_000f;
						IL_0041:
						num2 = af.e(118);
						num3 = 9;
						continue;
						IL_0063:
						num3 = 15;
						continue;
						IL_000f:
						num ^= 0x7C;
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

	public static bool f(string lang)
	{
		if (lang == null || 1 == 0)
		{
			return false;
		}
		try
		{
			if (lang.Equals(App.CurrentLanguageCode, StringComparison.OrdinalIgnoreCase) && 0 == 0)
			{
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool g()
	{
		return f(af.a(23419));
	}

	public static bool h(string lang)
	{
		if (lang == null || 1 == 0)
		{
			return false;
		}
		try
		{
			if (OperatingSystem.IsIOS() && 0 == 0 && lang.Equals(App.CurrentLanguageCode, StringComparison.OrdinalIgnoreCase) && 0 == 0)
			{
				return true;
			}
			if (OperatingSystem.IsAndroid() && 0 == 0)
			{
				string resources_Configuration_Locale_Country = PlatformHelper.DroidService.Resources_Configuration_Locale_Country;
				if ((lang.Equals(resources_Configuration_Locale_Country, StringComparison.OrdinalIgnoreCase) ? 1 : 0) != 0 || lang.Equals(App.CurrentLanguageCode, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool i()
	{
		return h(af.a(22696));
	}

	[AsyncStateMachine(typeof(_003CIsUA_003Ed__11))]
	public static ValueTask<bool> j()
	{
		_003CIsUA_003Ed__11 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncValueTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = al.ac(87);
			int num2 = 0;
			while (true)
			{
				num2 ^= 0x76;
				while (true)
				{
					IL_0037:
					int num3 = af.d(104);
					while (true)
					{
						switch (num3 ^ 0x79)
						{
						case -114:
							break;
						default:
							goto IL_0037;
						case -116:
							goto IL_0041;
						case -115:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case 118:
							break;
						default:
							goto IL_0056;
						case 116:
							goto end_IL_0016;
						case 117:
							goto IL_0076;
						}
						goto IL_000f;
						IL_0076:
						switch (num)
						{
						case -117:
							goto IL_0094;
						case -116:
							goto IL_00a4;
						case -115:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 2;
						break;
						IL_00a4:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -15;
						goto IL_000f;
						IL_0094:
						stateMachine._003C_003E1__state = -1;
						num = -16;
						goto IL_000f;
						IL_005b:
						num2 = af.d(93);
						num3 = -9;
						continue;
						IL_0056:
						num3 = -12;
						continue;
						IL_000f:
						num ^= 0x7C;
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

	[AsyncStateMachine(typeof(_003CIsRuCurrency_003Ed__12))]
	internal static Task<bool?> k()
	{
		_003CIsRuCurrency_003Ed__12 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool?>.Create();
		while (true)
		{
			int num = af.c(59);
			int num2 = -1;
			while (true)
			{
				num2 ^= 0x78;
				while (true)
				{
					IL_003a:
					int num3 = af.d(104);
					while (true)
					{
						switch (num3 ^ 0x73)
						{
						case -121:
							break;
						default:
							goto IL_003a;
						case -123:
							goto IL_0044;
						case -122:
							goto IL_0051;
						}
						break;
						IL_0051:
						switch (num2)
						{
						case -121:
							break;
						default:
							goto IL_0066;
						case -123:
							goto IL_006d;
						case -122:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 118:
							goto IL_0098;
						case 119:
							goto IL_00a7;
						case 120:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -2;
						break;
						IL_00a7:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 14;
						goto IL_0012;
						IL_0098:
						stateMachine._003C_003E1__state = -1;
						num = 1;
						goto IL_0012;
						IL_0044:
						num2 = af.d(105);
						num3 = -12;
						continue;
						IL_0066:
						num3 = -10;
						continue;
						IL_0012:
						num ^= 0x76;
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
