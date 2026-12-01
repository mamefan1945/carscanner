using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;

[BabelProtect]
internal static class ab
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetFPGC_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public int localFPGC;

		private HttpClient _003Chttp_003E5__2;

		private StringContent _003Ccontent_003E5__3;

		private HttpResponseMessage _003Cresp_003E5__4;

		private Stream _003Cstream_003E5__5;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		private TaskAwaiter<Stream> _003C_003Eu__2;

		private TaskAwaiter<JsonDocument> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			int result2;
			try
			{
				string value = default;
				string value2 = default;
				string text = default;
				string device_id = default;
				if ((uint)num > 2u)
				{
					value = "";
					value2 = "";
					text = "";
					if (OperatingSystem.IsAndroid())
					{
						value = "A1";
						value2 = "android";
						text = "42913eff3d717c1340205be172d731b19c29fd65f9885cdf15051b5604f1bfd7";
					}
					else if (OperatingSystem.IsIOS())
					{
						value = "I1";
						value2 = "ios";
						text = "fcbe4e09591deb99285d482b4efe3d170a8e805ca513a747c20523e1b79d5db2";
					}
					DeviceHardwareInfo deviceHardwareInfo = PlatformHelper.CommonService.GetDeviceHardwareInfo();
					byte[] array = Convert.FromHexString(b());
					string text2 = $"{deviceHardwareInfo.Platform}||{deviceHardwareInfo.PrimaryId}||{deviceHardwareInfo.Manufacturer}||{deviceHardwareInfo.Model}";
					byte[] bytes = Encoding.UTF8.GetBytes(text2);
					byte[] array2 = new byte[bytes.Length + array.Length];
					Buffer.BlockCopy(bytes, 0, array2, 0, bytes.Length);
					Buffer.BlockCopy(array, 0, array2, bytes.Length, array.Length);
					device_id = Convert.ToHexString(SHA256.HashData(array2)).ToLowerInvariant();
				}
				try
				{
					string content = default;
					string text3 = default;
					string value3 = default;
					if ((uint)num > 2u)
					{
						content = JsonSerializer.Serialize(new
						{
							device_id = device_id,
							app_version = AppInfo.Current.VersionString,
							fp_gc = localFPGC
						});
						byte[] bytes2 = Encoding.UTF8.GetBytes(content);
						text3 = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
						string text4 = "POST\n/trial\n" + text3 + "\n";
						byte[] bytes3 = Encoding.UTF8.GetBytes(text4);
						byte[] array3 = new byte[bytes3.Length + bytes2.Length];
						Buffer.BlockCopy(bytes3, 0, array3, 0, bytes3.Length);
						Buffer.BlockCopy(bytes2, 0, array3, bytes3.Length, bytes2.Length);
						value3 = Convert.ToHexString(HMACSHA256.HashData(Convert.FromHexString(text), array3));
						_003Chttp_003E5__2 = new HttpClient();
					}
					try
					{
						if ((uint)num > 2u)
						{
							_003Ccontent_003E5__3 = new StringContent(content, Encoding.UTF8, "application/json");
						}
						try
						{
							TaskAwaiter<HttpResponseMessage> awaiter;
							if (num != 0)
							{
								if ((uint)(num - 1) <= 1u)
								{
									goto IL_030d;
								}
								_003Ccontent_003E5__3.Headers.ContentType = new MediaTypeHeaderValue("application/json");
								HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, a())
								{
									Content = _003Ccontent_003E5__3
								};
								httpRequestMessage.Headers.Add("X-Platform", value2);
								httpRequestMessage.Headers.Add("X-Kid", value);
								httpRequestMessage.Headers.Add("X-Timestamp", text3);
								httpRequestMessage.Headers.Add("X-Signature", value3);
								awaiter = _003Chttp_003E5__2.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead).GetAwaiter();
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
							HttpResponseMessage result = awaiter.GetResult();
							_003Cresp_003E5__4 = result;
							goto IL_030d;
							IL_030d:
							try
							{
								TaskAwaiter<Stream> awaiter2;
								if (num == 1)
								{
									awaiter2 = _003C_003Eu__2;
									_003C_003Eu__2 = default;
									num = (_003C_003E1__state = -1);
									goto IL_0392;
								}
								if (num == 2)
								{
									goto IL_03a4;
								}
								if (_003Cresp_003E5__4.IsSuccessStatusCode)
								{
									awaiter2 = _003Cresp_003E5__4.Content.ReadAsStreamAsync().GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_0392;
								}
								result2 = localFPGC;
								goto end_IL_030d;
								IL_03a4:
								try
								{
									TaskAwaiter<JsonDocument> awaiter3;
									if (num != 2)
									{
										awaiter3 = JsonDocument.ParseAsync(_003Cstream_003E5__5).GetAwaiter();
										if (!awaiter3.IsCompleted)
										{
											num = (_003C_003E1__state = 2);
											_003C_003Eu__3 = awaiter3;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
											return;
										}
									}
									else
									{
										awaiter3 = _003C_003Eu__3;
										_003C_003Eu__3 = default;
										num = (_003C_003E1__state = -1);
									}
									JsonDocument result3 = awaiter3.GetResult();
									try
									{
										result2 = ((!result3.RootElement.TryGetProperty("affected", out var value4) || value4.ValueKind != JsonValueKind.Number) ? localFPGC : value4.GetInt32());
									}
									finally
									{
										if (num < 0)
										{
											((IDisposable)result3)?.Dispose();
										}
									}
								}
								finally
								{
									if (num < 0 && _003Cstream_003E5__5 != null)
									{
										((IDisposable)_003Cstream_003E5__5).Dispose();
									}
								}
								goto end_IL_030d;
								IL_0392:
								Stream result4 = awaiter2.GetResult();
								_003Cstream_003E5__5 = result4;
								goto IL_03a4;
								end_IL_030d:;
							}
							finally
							{
								if (num < 0 && _003Cresp_003E5__4 != null)
								{
									((IDisposable)_003Cresp_003E5__4).Dispose();
								}
							}
						}
						finally
						{
							if (num < 0 && _003Ccontent_003E5__3 != null)
							{
								((IDisposable)_003Ccontent_003E5__3).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Chttp_003E5__2 != null)
						{
							((IDisposable)_003Chttp_003E5__2).Dispose();
						}
					}
				}
				catch (Exception)
				{
					result2 = localFPGC;
				}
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
	private struct _003CRefreshFPGCAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private TaskAwaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				try
				{
					TaskAwaiter<int> awaiter;
					if (num != 0)
					{
						awaiter = d(SharedSettings.Current.FreePeriodGoodConnections).GetAwaiter();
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
					int result = awaiter.GetResult();
					if (result > SharedSettings.Current.FreePeriodGoodConnections)
					{
						SharedSettings.Current.FreePeriodGoodConnections = result;
					}
				}
				catch
				{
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

	private static string a()
	{
		return af.a(23372);
	}

	private static string b()
	{
		return af.a(22730);
	}

	[AsyncStateMachine(typeof(_003CRefreshFPGCAsync_003Ed__2))]
	public static Task c()
	{
		_003CRefreshFPGCAsync_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = al.ac(77);
			int num2 = -28;
			while (true)
			{
				num2 ^= 0x6B;
				while (true)
				{
					IL_003a:
					int num3 = al.ab(73);
					while (true)
					{
						switch (num3 ^ 0x6D)
						{
						case -108:
							break;
						default:
							goto IL_003a;
						case -110:
							goto IL_0044;
						case -109:
							goto IL_005e;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case -113:
							break;
						default:
							goto IL_0059;
						case -115:
							goto IL_006d;
						case -114:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 102:
							goto IL_0099;
						case 103:
							goto IL_00a8;
						case 104:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -27;
						break;
						IL_00a8:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 11;
						goto IL_0012;
						IL_0099:
						stateMachine._003C_003E1__state = -1;
						num = 4;
						goto IL_0012;
						IL_005e:
						num2 = al.ac(83);
						num3 = -7;
						continue;
						IL_0059:
						num3 = -2;
						continue;
						IL_0012:
						num ^= 0x63;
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

	[AsyncStateMachine(typeof(_003CGetFPGC_003Ed__3))]
	private static Task<int> d(int localFPGC)
	{
		_003CGetFPGC_003Ed__3 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<int>.Create();
		while (true)
		{
			int num = al.ac(79);
			int num2 = -27;
			while (true)
			{
				num2 ^= 0x71;
				while (true)
				{
					IL_0037:
					int num3 = al.ac(79);
					while (true)
					{
						switch (num3 ^ 0x6D)
						{
						case -109:
							break;
						default:
							goto IL_0037;
						case -111:
							goto IL_0041;
						case -110:
							goto IL_005a;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case -108:
							break;
						default:
							goto IL_0056;
						case -110:
							goto end_IL_0016;
						case -109:
							goto IL_0076;
						}
						goto IL_000f;
						IL_0076:
						switch (num)
						{
						case -113:
							goto IL_009c;
						case -112:
							goto IL_00b1;
						case -111:
							goto IL_00c1;
						case -110:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -29;
						break;
						IL_00c1:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -31;
						goto IL_000f;
						IL_00b1:
						stateMachine._003C_003E1__state = -1;
						num = -30;
						goto IL_000f;
						IL_009c:
						stateMachine.localFPGC = localFPGC;
						num = ah.z(115);
						goto IL_000f;
						IL_005a:
						num2 = ah.z(107);
						num3 = -2;
						continue;
						IL_0056:
						num3 = -1;
						continue;
						IL_000f:
						num ^= 0x73;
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
}
