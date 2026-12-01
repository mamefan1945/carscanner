using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CarScannerMaui;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

[BabelProtect]
internal static class x
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetPatch_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				try
				{
					TaskAwaiter<string> awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cd;
					}
					if (!(new TimeSpan(DateTimeNowHelper.NowSafe.Ticks - SharedSettings.Current.LastTimePatchUpdateChecked) < TimeSpan.FromHours(1)))
					{
						awaiter = HttpDownloader.Get(new string[2]
						{
							"https://node2.carscanner.info/patch/" + App.Version + ".txt",
							"https://node3.carscanner.info/patch/" + App.Version + ".txt"
						}).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00cd;
					}
					goto end_IL_000a;
					IL_00cd:
					string result = awaiter.GetResult();
					if (!string.IsNullOrEmpty(result))
					{
						SharedSettings.Current.LastTimePatchUpdateChecked = DateTimeNowHelper.NowSafe.Ticks;
						string[] array = (from text4 in result.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
							where text4.Contains('=')
							select text4).ToArray();
						Type typeFromHandle = typeof(SharedSettings);
						string[] array2 = array;
						foreach (string text in array2)
						{
							try
							{
								string[] array3 = (from text4 in text.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries)
									select text4.Trim()).ToArray();
								string text2 = array3[0];
								string text3 = array3[1];
								if (SharedSettings.SkipListBase.Contains(text2) && !SharedSettings.OnlinePatchAllowedList.Contains(text2))
								{
									continue;
								}
								PropertyInfo property = typeFromHandle.GetProperty(text2);
								if (!(property != null))
								{
									continue;
								}
								Type propertyType = property.PropertyType;
								if (propertyType.IsEnum || propertyType == typeof(int))
								{
									int num3 = int.Parse(text3, CultureInfo.InvariantCulture);
									property.SetValue(SharedSettings.Current, num3);
								}
								else if (propertyType == typeof(long))
								{
									long num4 = long.Parse(text3, CultureInfo.InvariantCulture);
									property.SetValue(SharedSettings.Current, num4);
								}
								else if (propertyType == typeof(double))
								{
									double num5 = double.Parse(text3, CultureInfo.InvariantCulture);
									property.SetValue(SharedSettings.Current, num5);
								}
								else if (propertyType == typeof(string))
								{
									property.SetValue(SharedSettings.Current, text3);
								}
								else if (propertyType == typeof(bool))
								{
									switch (text3)
									{
									case "true":
									case "1":
										property.SetValue(SharedSettings.Current, true);
										break;
									case "false":
									case "0":
										property.SetValue(SharedSettings.Current, false);
										break;
									}
								}
							}
							catch (Exception)
							{
							}
						}
					}
					end_IL_000a:;
				}
				catch (Exception)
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

	[AsyncStateMachine(typeof(_003CGetPatch_003Ed__0))]
	public static Task a()
	{
		_003CGetPatch_003Ed__0 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.c(55);
			int num2 = 123;
			while (true)
			{
				num2 ^= 0x40;
				while (true)
				{
					IL_003a:
					int num3 = af.c(59);
					while (true)
					{
						switch (num3 ^ 0x3B)
						{
						case 61:
							break;
						default:
							goto IL_003a;
						case 59:
							goto IL_0044;
						case 60:
							goto IL_005d;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case 59:
							break;
						default:
							goto IL_0059;
						case 57:
							goto IL_006b;
						case 58:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006b:
						switch (num)
						{
						case 61:
							goto IL_0097;
						case 62:
							goto IL_00a6;
						case 63:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 122;
						break;
						IL_00a6:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 5;
						goto IL_0012;
						IL_0097:
						stateMachine._003C_003E1__state = -1;
						num = 4;
						goto IL_0012;
						IL_005d:
						num2 = af.c(63);
						num3 = 6;
						continue;
						IL_0059:
						num3 = 7;
						continue;
						IL_0012:
						num ^= 0x3A;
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
}
