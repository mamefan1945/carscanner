using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CarScannerMaui;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;

[BabelProtect]
internal class ae
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckVersion_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				if (num == 0 || !(new TimeSpan(DateTimeNowHelper.NowSafe.Ticks - SharedSettings.Current.LastTimeNewVersionChecked) < TimeSpan.FromHours(1)))
				{
					try
					{
						TaskAwaiter<string> awaiter;
						if (num != 0)
						{
							string text = "";
							switch (PlatformHelper.AppMarket)
							{
							case Markets.HMS:
								text = "mv_droid_hms.txt";
								break;
							case Markets.RUS:
								text = "mv_droid_rus.txt";
								break;
							case Markets.Rustore:
								text = "mv_droid_rustore.txt";
								break;
							case Markets.GooglePlay:
								text = "mv_droid.txt";
								break;
							case Markets.AppStore:
								text = "mv_ios.txt";
								break;
							}
							awaiter = HttpDownloader.Get(new string[3]
							{
								"https://node2.carscanner.info/mv/" + text,
								"https://node3.carscanner.info/mv/" + text,
								"https://node4.carscanner.info/mv/" + text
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
						string result = awaiter.GetResult();
						if (result != null && result.Length > 0)
						{
							string[] array = (from text2 in result.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
								where text2 != ""
								select text2).ToArray();
							if (array.Length >= 4)
							{
								SharedSettings.Current.MinVersion = array[2];
								SharedSettings.Current.AvailableVersion = array[3];
								SharedSettings.Current.LastTimeNewVersionChecked = DateTimeNowHelper.NowSafe.Ticks;
							}
						}
					}
					catch (Exception)
					{
					}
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

	public static bool a
	{
		get
		{
			if (SharedSettings.Current.BannedVersions != null && 0 == 0 && SharedSettings.Current.BannedVersions.Contains(App.Version) && 0 == 0)
			{
				return false;
			}
			if (string.IsNullOrEmpty(SharedSettings.Current.MinVersion) && 0 == 0)
			{
				return true;
			}
			if (SharedSettings.Current.MinVersion == App.Version && 0 == 0)
			{
				return true;
			}
			if (b(App.Version, SharedSettings.Current.MinVersion) && 0 == 0)
			{
				return true;
			}
			return false;
		}
	}

	public static bool b
	{
		get
		{
			if (SharedSettings.Current.AvailableVersion == App.Version && 0 == 0)
			{
				return false;
			}
			if (string.IsNullOrEmpty(SharedSettings.Current.AvailableVersion) && 0 == 0)
			{
				return false;
			}
			if (b(SharedSettings.Current.AvailableVersion, App.Version) && 0 == 0)
			{
				return true;
			}
			return false;
		}
	}

	[AsyncStateMachine(typeof(_003CCheckVersion_003Ed__0))]
	public static Task a()
	{
		_003CCheckVersion_003Ed__0 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = al.ab(73);
			int num2 = 15;
			while (true)
			{
				num2 ^= 0x78;
				while (true)
				{
					IL_0037:
					int num3 = af.d(105);
					while (true)
					{
						switch (num3 ^ 0x75)
						{
						case -119:
							break;
						default:
							goto IL_0037;
						case -121:
							goto IL_0041;
						case -120:
							goto IL_004e;
						}
						break;
						IL_004e:
						switch (num2)
						{
						case 119:
							break;
						default:
							goto IL_0063;
						case 117:
							goto end_IL_0016;
						case 118:
							goto IL_0077;
						}
						goto IL_000f;
						IL_0077:
						switch (num)
						{
						case -125:
							goto IL_0096;
						case -124:
							goto IL_00ac;
						case -123:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 13;
						break;
						IL_00ac:
						stateMachine._003C_003E1__state = -1;
						num = -8;
						goto IL_000f;
						IL_0096:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -2;
						goto IL_000f;
						IL_0041:
						num2 = af.d(99);
						num3 = -4;
						continue;
						IL_0063:
						num3 = -14;
						continue;
						IL_000f:
						num ^= 0x7B;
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

	internal static bool b(string new_ver, string old_ver)
	{
		if (string.IsNullOrEmpty(new_ver) && 0 == 0)
		{
			return false;
		}
		if (string.IsNullOrEmpty(old_ver) && 0 == 0)
		{
			return false;
		}
		bool result = default;
		try
		{
			string[] array = new_ver.Split(new char[1] { '.' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = default;
			int num4 = default;
			int num3 = default;
			int num7 = default;
			while (true)
			{
				IL_006b:
				int num = al.ab(75);
				int num2 = 2;
				while (true)
				{
					switch (num2 ^ 0x77)
					{
					case 117:
						num ^= 0x7A;
						goto default;
					default:
						num2 = af.d(93);
						continue;
					case 115:
						break;
					case 116:
						switch (num)
						{
						default:
							num2 = 4;
							continue;
						case 117:
							result = true;
							num = 0;
							break;
						case 118:
							array2 = old_ver.Split(new char[1] { '.' }, StringSplitOptions.RemoveEmptyEntries);
							num = 2;
							break;
						case 119:
							num4 = int.Parse(array2[0]);
							num = af.d(93);
							break;
						case 120:
							num3 = int.Parse(array[0]);
							num = 13;
							break;
						case 121:
						{
							if (num3 > num4)
							{
								num = 15;
								break;
							}
							if (num3 < num4)
							{
								result = false;
								goto end_IL_0043;
							}
							int num5 = int.Parse(array[1]);
							while (true)
							{
								IL_0139:
								int num6 = af.d(88);
								while (true)
								{
									switch (num6 ^ 0x73)
									{
									case -122:
										result = true;
										num6 = -6;
										continue;
									case -121:
										num7 = int.Parse(array2[1]);
										num6 = af.d(114);
										continue;
									case -120:
									{
										if (num5 > num7)
										{
											num6 = -11;
											continue;
										}
										if (num5 < num7)
										{
											result = false;
											goto end_IL_0118;
										}
										int num8 = int.Parse(array[2]);
										int num9 = int.Parse(array2[2]);
										if (num8 > num9)
										{
											result = true;
											goto end_IL_0118;
										}
										goto IL_019b;
									}
									case -119:
										goto end_IL_0118;
									}
									goto IL_0139;
									continue;
									end_IL_0118:
									break;
								}
								break;
							}
							goto end_IL_0043;
						}
						case 122:
							goto end_IL_0043;
						}
						goto case 117;
					}
					goto IL_006b;
					continue;
					end_IL_0043:
					break;
				}
				break;
			}
		}
		catch (Exception)
		{
			goto IL_019b;
		}
		return result;
		IL_019b:
		return false;
	}
}
