using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Common;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.OBD2.VWTP20;
using CarScannerMaui.Pages;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings;
using CarScannerMaui.UserControls;
using CarScannerMaui.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.OBD2;

public class OBDDataReader : INotifyPropertyChanged
{
	public enum RemoteDeviceLastAction
	{
		Read,
		Write
	}

	public enum OBDModes
	{
		Universal,
		Mode06,
		ReadDTC,
		ClearDTC,
		Terminal
	}

	public enum InitModes
	{
		Default,
		RestoreConnection
	}

	private enum OBDReadingModes
	{
		Mode01PIDS,
		Mode02PIDs,
		DTC03,
		ResetDTC04,
		DTC07
	}

	private enum DisconnectReason
	{
		Unknown,
		UserRequested,
		NoDataReceived,
		ELMStuck
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__181 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public OBDDataReader _003C_003E4__this;

		public InitModes initMode;

		public int Attempts;

		public IProgress<string> progress;

		private int _003CDefaultProtocol_003E5__2;

		private bool _003CUseCustom_003E5__3;

		private string _003CCustomInitString_003E5__4;

		private TaskAwaiter _003C_003Eu__1;

		private bool _003CinitSuccess_003E5__5;

		private int _003Ci_003E5__6;

		private string _003CprogressString_003E5__7;

		private object _003C_003E7__wrap7;

		private int _003C_003E7__wrap8;

		private TaskAwaiter<bool> _003C_003Eu__2;

		private string _003Cold_progress_003E5__10;

		private TaskAwaiter<int> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			OBDDataReader CS_0024_003C_003E8__locals45 = _003C_003E4__this;
			bool result;
			try
			{
				object obj;
				TaskAwaiter awaiter;
				int num2;
				switch (num)
				{
				default:
					awaiter = CS_0024_003C_003E8__locals45.DebugWrite("\nInitialize(initMode=" + initMode.ToString() + ")\n").GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00c4;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011e;
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
					try
					{
						TaskAwaiter<int> awaiter3;
						TaskAwaiter<bool> awaiter2;
						int result3;
						switch (num)
						{
						default:
							_003CinitSuccess_003E5__5 = false;
							if (CS_0024_003C_003E8__locals45.DisconnectRequested)
							{
								CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
								result = false;
								goto end_IL_000f;
							}
							CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.ConnectingToECU;
							_003Ci_003E5__6 = 0;
							goto IL_08f8;
						case 2:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_03a9;
						case 3:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0408;
						case 4:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_047c;
						case 5:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_050b;
						case 6:
						case 7:
						case 8:
						case 9:
						{
							try
							{
								bool result2;
								switch (num)
								{
								default:
									if (_003CUseCustom_003E5__3)
									{
										awaiter2 = CS_0024_003C_003E8__locals45.b(_003CCustomInitString_003E5__4, initMode).GetAwaiter();
										if (!awaiter2.IsCompleted)
										{
											num = (_003C_003E1__state = 6);
											_003C_003Eu__2 = awaiter2;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										}
										goto IL_05c8;
									}
									if (_003Ci_003E5__6 == Attempts - 1 && !SharedSettings.Current.ForceOnlyOneProtocol)
									{
										awaiter2 = CS_0024_003C_003E8__locals45.c(0, initMode).GetAwaiter();
										if (!awaiter2.IsCompleted)
										{
											num = (_003C_003E1__state = 7);
											_003C_003Eu__2 = awaiter2;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										}
										goto IL_0661;
									}
									awaiter2 = CS_0024_003C_003E8__locals45.c(_003CDefaultProtocol_003E5__2, initMode).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 8);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_06f0;
								case 6:
									awaiter2 = _003C_003Eu__2;
									_003C_003Eu__2 = default;
									num = (_003C_003E1__state = -1);
									goto IL_05c8;
								case 7:
									awaiter2 = _003C_003Eu__2;
									_003C_003Eu__2 = default;
									num = (_003C_003E1__state = -1);
									goto IL_0661;
								case 8:
									awaiter2 = _003C_003Eu__2;
									_003C_003Eu__2 = default;
									num = (_003C_003E1__state = -1);
									goto IL_06f0;
								case 9:
									{
										awaiter2 = _003C_003Eu__2;
										_003C_003Eu__2 = default;
										num = (_003C_003E1__state = -1);
										goto IL_07ba;
									}
									IL_0701:
									if (_003CinitSuccess_003E5__5)
									{
										if (CS_0024_003C_003E8__locals45.DisconnectRequested)
										{
											CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
											result = false;
											goto end_IL_000f;
										}
										_003Cold_progress_003E5__10 = _003CprogressString_003E5__7;
										_003CprogressString_003E5__7 = Translate.GetString("main_RequestingPIDs");
										progress?.Report(_003CprogressString_003E5__7);
										if (initMode != InitModes.Default)
										{
											break;
										}
										awaiter2 = CS_0024_003C_003E8__locals45.CheckSupportedPIDsV2().GetAwaiter();
										if (!awaiter2.IsCompleted)
										{
											num = (_003C_003E1__state = 9);
											_003C_003Eu__2 = awaiter2;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										}
										goto IL_07ba;
									}
									goto end_IL_0544;
									IL_0661:
									result2 = awaiter2.GetResult();
									_003CinitSuccess_003E5__5 = result2;
									if (_003CinitSuccess_003E5__5)
									{
										SharedSettings.Current.ProtocolNumber = 0;
									}
									goto IL_0701;
									IL_05c8:
									result2 = awaiter2.GetResult();
									_003CinitSuccess_003E5__5 = result2;
									goto IL_0701;
									IL_06f0:
									result2 = awaiter2.GetResult();
									_003CinitSuccess_003E5__5 = result2;
									goto IL_0701;
									IL_07ba:
									if (!awaiter2.GetResult())
									{
										_003CprogressString_003E5__7 = _003Cold_progress_003E5__10;
										progress?.Report(_003CprogressString_003E5__7);
										throw new Exception("Error requesting supported parameters");
									}
									LiveDataPIDModel.UpdatePIDCollection(CS_0024_003C_003E8__locals45);
									break;
								}
								if (CS_0024_003C_003E8__locals45.DisconnectRequested)
								{
									CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
									result = false;
									goto end_IL_000f;
								}
								CS_0024_003C_003E8__locals45.Start("From Initialize_initSuccess");
								CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.ConnectedToECU;
								goto IL_0909;
								end_IL_0544:;
							}
							catch (Exception ex2)
							{
								_003C_003E7__wrap7 = ex2;
								_003C_003E7__wrap8 = 1;
							}
							int num3 = _003C_003E7__wrap8;
							if (num3 != 1)
							{
								goto IL_08d8;
							}
							_ = (Exception)_003C_003E7__wrap7;
							if (CS_0024_003C_003E8__locals45.DisconnectRequested)
							{
								CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
								result = false;
								goto end_IL_000f;
							}
							awaiter2 = CS_0024_003C_003E8__locals45.Connect().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 10);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_08c8;
						}
						case 10:
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_08c8;
						case 11:
							awaiter3 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_09ab;
						case 12:
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
								goto IL_0a42;
							}
							IL_0a42:
							if (!awaiter2.GetResult())
							{
								throw new Exception("Error requesting supported parameters");
							}
							LiveDataPIDModel.UpdatePIDCollection(CS_0024_003C_003E8__locals45);
							CS_0024_003C_003E8__locals45.Start("From Initialize_initSuccess_after_SearchingForProtocol");
							break;
							IL_03a9:
							awaiter.GetResult();
							awaiter = Task.Delay(5000).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0408;
							IL_08f8:
							if (_003Ci_003E5__6 >= Attempts)
							{
								goto IL_0909;
							}
							if (CS_0024_003C_003E8__locals45.DisconnectRequested)
							{
								CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
								result = false;
								goto end_IL_000f;
							}
							_003CprogressString_003E5__7 = "";
							try
							{
								if (_003CUseCustom_003E5__3)
								{
									_003CprogressString_003E5__7 = Translate.GetString("main_ECUinitProgressStage1_Advanced") + "\n" + Translate.GetString("main_SelectedConnectionProfile") + " " + SharedSettings.Current.BrandAndProfile;
									_003CprogressString_003E5__7 = string.Format(_003CprogressString_003E5__7, (_003Ci_003E5__6 + 1).ToString(), Attempts.ToString());
								}
								else
								{
									_003CprogressString_003E5__7 = Translate.GetString("main_ECUinitProgressStage1") + "\n" + Translate.GetString("main_SelectedConnectionProfile") + " " + SharedSettings.Current.BrandAndProfile;
									_003CprogressString_003E5__7 = string.Format(_003CprogressString_003E5__7, StaticLists.Protocols[_003CDefaultProtocol_003E5__2], (_003Ci_003E5__6 + 1).ToString(), Attempts.ToString());
								}
								progress?.Report(_003CprogressString_003E5__7);
							}
							catch (Exception)
							{
							}
							if (initMode == InitModes.Default)
							{
								if (OperatingSystem.IsAndroid() && !PlatformHelper.DroidService.GetSignaturesStrings().Any((string text) => (PlatformHelper.AppMarket == Markets.RUS && text.Equals("Lrc7gArwidVPdp9SPHGRH0v9GbM=")) || text.Equals("Y5kpo3aphxDnrKsp2if0BMjSUvo=") || text.Equals("VWq6xreY9eTH4u5UC5tJ0t2GYuI=") || text.Equals("Y5kpo3aphxDnrKsp2if0BMjSUvo=") || text.Equals("VWq6xreY9eTH4u5UC5tJ0t2GYuI=") || text.Equals("W8RPrUKpDE0NIvMkG9bDYSf4D1E=") || text.Equals("v9gdPRvdsuLO6CXYxBIIJ5wEhjQ=") || text.Equals("mNw1LxrrKB9OePApqtSZRV/9GuI=")))
								{
									awaiter = CS_0024_003C_003E8__locals45.DebugWrite("\n\rATSF\n\r>").GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__1 = awaiter;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_03a9;
								}
								awaiter = MainThread.InvokeOnMainThreadAsync((Action)CS_0024_003C_003E8__locals45.ResetVars).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 4);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_047c;
							}
							CS_0024_003C_003E8__locals45.ELM327_LastSentHeader = "";
							CS_0024_003C_003E8__locals45.ELM327_LastSentBeforeCommands = new string[0];
							CS_0024_003C_003E8__locals45.ELM327_PendingAfterCommands = new string[0];
							goto IL_04b3;
							IL_08c8:
							if (!awaiter2.GetResult())
							{
								_003CinitSuccess_003E5__5 = false;
							}
							goto IL_08d8;
							IL_0408:
							awaiter.GetResult();
							CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.ConnectedToELM;
							result = false;
							goto end_IL_015c;
							IL_04b3:
							awaiter = Task.Delay(300).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_050b;
							IL_047c:
							awaiter.GetResult();
							CS_0024_003C_003E8__locals45.CurrentCarData.ResetAvailablePids();
							goto IL_04b3;
							IL_09ab:
							result3 = awaiter3.GetResult();
							if (result3 <= 0)
							{
								break;
							}
							_003CinitSuccess_003E5__5 = true;
							SharedSettings.Current.ProtocolNumber = result3;
							progress?.Report(Translate.GetString("main_RequestingPIDs"));
							awaiter2 = CS_0024_003C_003E8__locals45.CheckSupportedPIDsV2().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 12);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0a42;
							IL_08d8:
							_003C_003E7__wrap7 = null;
							_003CprogressString_003E5__7 = null;
							_003Ci_003E5__6++;
							goto IL_08f8;
							IL_050b:
							awaiter.GetResult();
							CS_0024_003C_003E8__locals45.BadELM = false;
							if (CS_0024_003C_003E8__locals45.DisconnectRequested)
							{
								CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
								result = false;
								goto end_IL_000f;
							}
							if (CS_0024_003C_003E8__locals45.CurrentStatus != OBDDataReaderStatus.Disconnected)
							{
								_003C_003E7__wrap8 = 0;
								goto case 6;
							}
							goto IL_0909;
							IL_0909:
							if (_003CinitSuccess_003E5__5 || _003CUseCustom_003E5__3 || _003CDefaultProtocol_003E5__2 != 0 || initMode != InitModes.Default)
							{
								break;
							}
							if (CS_0024_003C_003E8__locals45.DisconnectRequested)
							{
								CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
								result = false;
								goto end_IL_000f;
							}
							awaiter3 = CS_0024_003C_003E8__locals45.SearchForProtocol(progress).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 11);
								_003C_003Eu__3 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_09ab;
						}
						if (_003CinitSuccess_003E5__5)
						{
							goto IL_0a8e;
						}
						if (CS_0024_003C_003E8__locals45.DisconnectRequested)
						{
							CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
							result = false;
							break;
						}
						CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.ConnectedToELM;
						goto IL_0a8e;
						IL_0a8e:
						OBDRequestQueueOptimizer.RefreshOBD2Dictionary();
						if (CS_0024_003C_003E8__locals45.DisconnectRequested)
						{
							CS_0024_003C_003E8__locals45.CurrentStatus = OBDDataReaderStatus.Disconnected;
							result = false;
						}
						else
						{
							result = _003CinitSuccess_003E5__5;
						}
						end_IL_015c:;
					}
					catch (Exception ex3)
					{
						obj = ex3;
						num2 = 1;
						goto IL_0abe;
					}
					break;
				case 13:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0b35;
				case 14:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0b93;
					}
					IL_0b35:
					awaiter.GetResult();
					awaiter = CS_0024_003C_003E8__locals45.Disconnect("Initialize result:false").GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 14);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0b93;
					IL_00c4:
					awaiter.GetResult();
					awaiter = CustomPIDViewModel.LoadAllSafeAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_011e;
					IL_0b93:
					awaiter.GetResult();
					MainThreadHelper.InvokeOnMainThread(() =>
					{
						CS_0024_003C_003E8__locals45.ECUHeaders.Clear();
					});
					result = false;
					break;
					IL_011e:
					awaiter.GetResult();
					_003CDefaultProtocol_003E5__2 = SharedSettings.Current.ProtocolNumber;
					_003CUseCustom_003E5__3 = !SharedSettings.Current.UseDefaultInit;
					_003CCustomInitString_003E5__4 = SharedSettings.Current.CustomInitString;
					num2 = 0;
					goto case 2;
					IL_0abe:
					if (num2 == 1)
					{
						Exception ex4 = (Exception)obj;
						awaiter = CS_0024_003C_003E8__locals45.DebugWrite(Encoding.UTF8.GetBytes(ex4.ToString())).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0b35;
					}
					_003CCustomInitString_003E5__4 = null;
					throw null;
					end_IL_000f:
					break;
				}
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

	private long lastTimeConnected;

	private IVWTPManager _vwTPManager;

	private volatile RemoteDeviceLastAction LastAction;

	private string ELM327_LastSentHeader = "";

	private string[] ELM327_LastSentBeforeCommands = new string[0];

	private string[] ELM327_PendingAfterCommands = new string[0];

	private long CommandsCounter;

	private object curModeLock = new object();

	private OBDModes _CurrentMode;

	protected TimeSpan LastReadOrWriteTimeStamp = TimeSpan.Zero;

	public int SendDelay;

	public int NO_DATA_Counter;

	public ELMFormat CurrentELMFormat;

	public volatile bool DisconnectRequested;

	protected volatile ConcurrentQueue<OBDRequest> _CommandQueue = new ConcurrentQueue<OBDRequest>();

	protected IOBDConnection Connection;

	private volatile bool _Running;

	protected volatile bool RWCycleEnded = true;

	protected OBDDataReaderStatus _CurrentStatus;

	private string[] EmptyStringArray = new string[0];

	protected ObservableCollection<ECUHeader> _ECUHeaders;

	protected string LastDeviceID = "";

	protected ConnectionTypes LastUsedConnectionType;

	private bool DroidWiFiV2Failed;

	private int initFailCounterOnAT;

	private bool _BadELM;

	protected int _ECU_ID;

	protected TimeSpan _ReadDelay;

	private bool _ECUSelectorVisible;

	private volatile QueueDrainGate _gate = new QueueDrainGate();

	private CarData _CurrentCarData;

	private Queue<string> readBufferQueue = new Queue<string>();

	private string unfinishedReadLine = "";

	private StringBuilder readSb = new StringBuilder(64);

	private int loopId;

	private object lock_obj = new object();

	private volatile bool WorkingWithQueue;

	private static StringBuilder filterSb = new StringBuilder(64);

	public static char[] line_splitter = new char[2] { '\r', '\n' };

	private ulong decodeCounter;

	private IVWTPManager vwTPManager
	{
		get
		{
			if (_vwTPManager == null)
			{
				_vwTPManager = new VWTPManager();
			}
			return _vwTPManager;
		}
	}

	public CarInfoViewModel CarInfoModel { get; private set; } = new CarInfoViewModel();

	internal ELMState ELMStatus { get; private set; } = new ELMState();

	public bool STCommandsStupported { get; private set; }

	public bool VTCommandsStupported { get; private set; }

	public OBDModes CurrentMode
	{
		get
		{
			return _CurrentMode;
		}
		set
		{
			lock (curModeLock)
			{
				_CurrentMode = value;
			}
		}
	}

	private bool LongResponsesSafeMode
	{
		get
		{
			return SharedSettings.Current.LongResponsesSafeMode;
		}
		set
		{
			SharedSettings.Current.LongResponsesSafeMode = value;
		}
	}

	protected ConcurrentQueue<OBDRequest> CommandQueue => _CommandQueue;

	private bool Running => _Running;

	public bool AllowPing { get; set; } = true;

	public int CurrentProtocolNumber { get; protected set; }

	public ObservableCollection<ECUHeader> ECUHeaders => _ECUHeaders;

	public TimeSpan LastReadTimeStamp { get; private set; } = TimeSpan.Zero;

	public bool BadELM
	{
		get
		{
			if (!SharedSettings.Current.ShowBadELMWarning)
			{
				return false;
			}
			return _BadELM;
		}
		set
		{
			if (value != _BadELM)
			{
				_BadELM = value;
				NotifyPropertyChanged("BadELM");
			}
		}
	}

	public int SelectedECU
	{
		get
		{
			return _ECU_ID;
		}
		set
		{
			_ECU_ID = value;
			NotifyPropertyChanged("SelectedECU");
		}
	}

	public TimeSpan ReadDelay
	{
		get
		{
			return _ReadDelay;
		}
		set
		{
			_ReadDelay = value;
			NotifyPropertyChanged("ReadDelay");
		}
	}

	public OBDDataReaderStatus CurrentStatus
	{
		get
		{
			return _CurrentStatus;
		}
		protected set
		{
			if (_CurrentStatus != value)
			{
				OBDDataReaderStatus currentStatus = _CurrentStatus;
				_CurrentStatus = value;
				NotifyPropertyChanged("CurrentStatus");
				OnStatusChanged(value, currentStatus);
			}
		}
	}

	public bool ECUSelectorVisible
	{
		get
		{
			return _ECUSelectorVisible;
		}
		set
		{
			_ECUSelectorVisible = value;
			NotifyPropertyChanged("ECUSelectorVisible");
		}
	}

	public bool IsNissanConsult2Protocol
	{
		get
		{
			if (CurrentProtocolNumber == 11 || CurrentProtocolNumber == 43 || CurrentProtocolNumber == 46)
			{
				return true;
			}
			return false;
		}
	}

	public Stopwatch stopwatch { get; private set; }

	public CarData CurrentCarData
	{
		get
		{
			if (_CurrentCarData == null)
			{
				_CurrentCarData = new CarData();
			}
			return _CurrentCarData;
		}
		set
		{
			_CurrentCarData = value;
		}
	}

	public TimeSpan LastSuccessfulPing { get; private set; }

	public event EventHandler<int> DTCReadingQueueProgress;

	protected event EventHandler QueueCompleted;

	public event CurrentStatusChangedEvent StatusChanged;

	public event PropertyChangedEventHandler PropertyChanged;

	public OBDDataReader()
	{
		CurrentMode = OBDModes.Universal;
		CurrentStatus = OBDDataReaderStatus.Disconnected;
		_ECUHeaders = new ObservableCollection<ECUHeader>();
		_ECUHeaders.CollectionChanged += _ECUHeaders_CollectionChanged;
		stopwatch = new Stopwatch();
		stopwatch.Start();
	}

	public void SetELM327_LastSentHeader(string header)
	{
		ELM327_LastSentHeader = header;
	}

	private void SetRunning(bool val, string predstavsa_mraz)
	{
		DebugWrite($"\r\n[SetRunning({val},{predstavsa_mraz})]\r\n");
		_Running = val;
	}

	internal void ClearPendingAfterCommands()
	{
		ELM327_PendingAfterCommands = new string[0];
	}

	public int GetQueueCount()
	{
		return CommandQueue.Count;
	}

	public List<OBDRequest> GetQueueCopy()
	{
		return CommandQueue.ToList();
	}

	internal void RemoveFromQueue(Predicate<OBDRequest> match)
	{
		List<OBDRequest> queueCopy = GetQueueCopy();
		queueCopy.RemoveAll(match);
		ReplaceQueue(queueCopy);
	}

	internal void InsertRequestInQueue(OBDRequest request)
	{
		List<OBDRequest> queueCopy = GetQueueCopy();
		queueCopy.Insert(0, request);
		ReplaceQueue(queueCopy);
	}

	public void DebugWriteSync(byte[] data)
	{
		PCLDebugStream.CurrentInstance.Write(data);
	}

	public void DebugWriteSync(string data)
	{
		DebugWriteSync(Encoding.UTF8.GetBytes(data));
	}

	public async Task DebugWrite(byte[] data)
	{
		try
		{
			await PCLDebugStream.CurrentInstance.WriteAsync(data);
			if (SharedSettings.Current.FlushLog)
			{
				PCLDebugStream.CurrentInstance.Flush();
			}
		}
		catch (Exception)
		{
		}
	}

	public async Task DebugWrite(byte data)
	{
		try
		{
			PCLDebugStream.CurrentInstance.WriteByte(data);
			if (SharedSettings.Current.FlushLog)
			{
				PCLDebugStream.CurrentInstance.Flush();
			}
		}
		catch (Exception)
		{
		}
	}

	public async Task DebugWrite(string data)
	{
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(data);
			await DebugWrite(bytes);
			if (SharedSettings.Current.FlushLog)
			{
				PCLDebugStream.CurrentInstance.Flush();
			}
		}
		catch (Exception)
		{
		}
	}

	protected virtual void NotifyPropertyChanged(string PropertyName)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
		});
	}

	protected void _ECUHeaders_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (_ECUHeaders.Count > 1)
		{
			ECUSelectorVisible = true;
		}
		else
		{
			ECUSelectorVisible = false;
		}
	}

	protected virtual void OnStatusChanged(OBDDataReaderStatus newStatus, OBDDataReaderStatus oldStatus)
	{
		LifecycleLogger.Log(newStatus.ToString(), "OnStatusChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\OBD2\\OBDDataReader.cs", 417);
		if (newStatus == OBDDataReaderStatus.ConnectedToECU)
		{
			SharedSettings.Current.FlushLog = false;
		}
		else
		{
			SharedSettings.Current.FlushLog = true;
		}
		OBDDataReaderStatus status = CurrentStatus;
		if (status == OBDDataReaderStatus.Disconnected)
		{
			try
			{
				DebugWriteSync("\r\n===== DISCONNECTED AT: " + DateTimeNowHelper.NowSafe.ToString("dd.MM.yyyy HH:mm:ss"));
			}
			catch (Exception)
			{
			}
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				PlatformHelper.CommonService.LetScreenOff();
			});
		}
		else
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				try
				{
					PlatformHelper.CommonService.KeepScreenOn();
				}
				catch (Exception)
				{
				}
			});
		}
		DriveCycleRecorderV2.Instance.SaveCurrentSync();
		CurrentStatusChangedEvent Event = StatusChanged;
		if (Event != null)
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				Event(status);
			});
		}
		if (status == OBDDataReaderStatus.Disconnected)
		{
			PCLDebugStream.CurrentInstance.Flush();
		}
		if (status == OBDDataReaderStatus.ConnectedToECU)
		{
			lastTimeConnected = stopwatch.Elapsed.Ticks;
		}
		PlatformHelper.DroidService?.BackgroundService_UpdateStatus(newStatus);
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			CarPlayManager.Instance?.OnOBDStatusChanged(newStatus);
		});
		if (SharedSettings.Current.ShowConnectionStatusOverlay)
		{
			ToastHelper.DisplayOBDStatusToast(status);
		}
		if (status == OBDDataReaderStatus.Disconnected)
		{
			DeviceTimePID.Instance.Stop();
		}
		else
		{
			DeviceTimePID.Instance.Start();
		}
	}

	protected bool CheckNoData(string reply)
	{
		if (CurrentMode == OBDModes.Universal)
		{
			if (reply.Contains("NO DATA") || reply.Contains("UNABLE") || reply.Contains("ERROR") || reply.Contains("STOPPED"))
			{
				NO_DATA_Counter++;
				return true;
			}
			if (!reply.Contains('.') || !reply.Contains('V'))
			{
				if (CurrentELMFormat == ELMFormat.CAN11bit && reply.Length >= 7 && reply[5] == '7' && (reply[6] == 'F' || reply[6] == 'f'))
				{
					if (reply[9] == '7' && reply[10] == '8')
					{
						return false;
					}
					return true;
				}
				NO_DATA_Counter = 0;
				return false;
			}
		}
		return false;
	}

	public bool CheckIfRequestInQueue(OBDRequest request)
	{
		return CommandQueue.Any((OBDRequest oBDRequest) => oBDRequest.Equals(request));
	}

	protected async Task<int> GetCurrentProtocolNumber()
	{
		await SendString("ATDPN");
		return OBDResponseAnalyzer.ParseProtocolNumberResponseString(await ReadData());
	}

	protected string PrepareResponseLine(string line)
	{
		StringBuilder stringBuilder = new StringBuilder(line.Length);
		for (int num = 0; num < line.Length; num++)
		{
			if (char.IsLetterOrDigit(line, num) || line[num] == '\r')
			{
				stringBuilder.Append(line[num]);
			}
		}
		return stringBuilder.ToString();
	}

	protected int CountStringInString(string source, string pattern)
	{
		int length = source.Length;
		int length2 = source.Replace(pattern, string.Empty).Length;
		return (length - length2) / pattern.Length;
	}

	public async Task WaitForCommandQueue()
	{
		await _gate.WaitForCommandQueue();
	}

	public string GetDefaultHeader()
	{
		if (SharedSettings.Current.UseDefaultInit || (!SharedSettings.Current.UseDefaultInit && string.IsNullOrEmpty(SharedSettings.Current.DefaultFunctionalHeader)))
		{
			if (SharedSettings.Current.ProtocolNumber >= 32 && SharedSettings.Current.ProtocolNumber <= 45)
			{
				return SharedSettings.Current.ProtocolNumber switch
				{
					32 => "8013F1", 
					33 => "8013F0", 
					34 => "8213F0", 
					35 => "8013FC", 
					36 => "8013F1", 
					37 => "8113F1", 
					38 => "8110FC", 
					39 => "8013F1", 
					40 => "8113F1", 
					41 => "8213F1", 
					42 => "686AF1", 
					43 => "7E0", 
					44 => "8110F1", 
					45 => "7E0", 
					_ => GetHeaderFromCurrentProtocol(), 
				};
			}
			return GetHeaderFromCurrentProtocol();
		}
		return SharedSettings.Current.DefaultFunctionalHeader;
	}

	private string GetHeaderFromCurrentProtocol()
	{
		switch (CurrentProtocolNumber)
		{
		case 1:
			return "616AF1";
		case 2:
		case 3:
			return "686AF1";
		case 4:
		case 5:
			return "C233F1";
		case 6:
		case 8:
			return "7DF";
		case 7:
		case 9:
			return "DB33F1";
		case 11:
			return "8110FC";
		default:
			return "";
		}
	}

	public void ReplaceQueue(OBDRequest pid)
	{
		ReplaceQueue(new OBDRequest[1] { pid });
	}

	public void ReplaceQueue(IEnumerable<OBDRequest> new_queue)
	{
		if (STCommandsStupported && (CurrentELMFormat == ELMFormat.CAN11bit || CurrentELMFormat == ELMFormat.CAN29bit))
		{
			foreach (OBDRequest item in new_queue)
			{
				if (item.Header != null && item.Header.Length >= 6)
				{
					CAN29bitHelper.SetKeysForSTN(item);
				}
				else
				{
					CAN11bitHelper.SetKeysForSTN(item);
				}
			}
		}
		if (SharedSettings.Current.CANOptimizeRequests && SharedSettings.Current.CANOptimizeMode22SelfLearningMode && (CurrentELMFormat == ELMFormat.CAN11bit || CurrentELMFormat == ELMFormat.CAN29bit))
		{
			foreach (OBDRequest item2 in new_queue)
			{
				OBDRequestQueueOptimizer.SetupRequestForLearning(item2);
			}
			OBDRequestQueueOptimizer.SetQueueReoptimize(new_queue);
		}
		if (new_queue != null)
		{
			_gate.NotifyWorkScheduled();
		}
		_CommandQueue = new ConcurrentQueue<OBDRequest>(new_queue);
	}

	public async Task SendRequest(OBDRequest request)
	{
		if (request.Header != ELM327_LastSentHeader && (!string.IsNullOrEmpty(request.Header) || !string.IsNullOrEmpty(ELM327_LastSentHeader)))
		{
			if (ELM327_PendingAfterCommands != null && ELM327_PendingAfterCommands.Length != 0)
			{
				string[] eLM327_PendingAfterCommands = ELM327_PendingAfterCommands;
				foreach (string data in eLM327_PendingAfterCommands)
				{
					await SendString(data);
					await ReadData();
				}
				ELM327_PendingAfterCommands = new string[0];
			}
			string text;
			if (!string.IsNullOrEmpty(request.Header))
			{
				text = (ELM327_LastSentHeader = request.Header);
			}
			else
			{
				text = GetDefaultHeader();
				ELM327_LastSentHeader = "";
			}
			await SendString("ATSH" + text);
			await ReadData();
			ELM327_LastSentBeforeCommands = new string[0];
		}
		if (request.BeforeCommands != null && request.BeforeCommands.Length != 0)
		{
			string[] eLM327_PendingAfterCommands = request.BeforeCommands;
			foreach (string data2 in eLM327_PendingAfterCommands)
			{
				await SendString(data2);
				await ReadData();
			}
		}
		await SendString(request.Command);
		ELM327_PendingAfterCommands = request.AfterCommands;
	}

	public void SetStatusForTest(OBDDataReaderStatus NewStatus)
	{
		CurrentStatus = NewStatus;
	}

	public async Task<bool> Connect(bool checkELM = true)
	{
		SharedSettings.Current.AdapterConnectionAttempts++;
		LastAction = RemoteDeviceLastAction.Read;
		string DeviceID = GetDeviceIdForConnection();
		BadELM = false;
		SendDelay = SharedSettings.Current.SendDelay;
		for (int Attempt = 0; Attempt < SharedSettings.Current.ELM327ConnectionAttempts || SharedSettings.Current.ELM327ConnectionAttempts <= 0; Attempt++)
		{
			if (DisconnectRequested)
			{
				return false;
			}
			try
			{
				if (DisconnectRequested)
				{
					CurrentStatus = OBDDataReaderStatus.Disconnected;
					return false;
				}
				CurrentStatus = OBDDataReaderStatus.ConnectingToELM;
				if (Attempt > 0)
				{
					await Task.Delay(1000);
					if (DisconnectRequested)
					{
						return false;
					}
				}
				DateTime nowSafe = DateTimeNowHelper.NowSafe;
				byte[] bytes = Encoding.UTF8.GetBytes("\r\n===== LOG STARTED: " + nowSafe.ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture) + "=====\r\n=====Version=" + App.Version + " Build=" + App.Build + " P=" + SharedSettings.Current.AdsProductPurchased + " NoDelayELM327Init=" + SharedSettings.Current.NoDelayELM327Init + "\r\n====Connection profile=" + SharedSettings.Current.BrandAndProfile);
				await DebugWrite(bytes);
				if (Connection != null)
				{
					try
					{
						Connection.Disconect();
					}
					catch (Exception)
					{
					}
				}
				switch (SharedSettings.Current.ConnectionType)
				{
				case ConnectionTypes.WiFi:
				{
					await DebugWrite("\r\n[Connection type: WIFI]\r\n");
					string text3 = PlatformHelper.CommonService.GetWiFiName();
					if (text3 == null)
					{
						text3 = "<null>";
					}
					await DebugWrite("\r\n[WiFi name: " + text3 + "]\r\n");
					if (OperatingSystem.IsAndroid())
					{
						switch (SharedSettings.Current.AndroidWiFiMode)
						{
						case AndroidWiFiConnectionModes.ModernBind:
						{
							ITCPConnectionV2Droid service4 = App.ServiceProvider.GetService<ITCPConnectionV2Droid>();
							service4.Bind = true;
							Connection = service4;
							break;
						}
						case AndroidWiFiConnectionModes.ModernDontBind:
						{
							ITCPConnectionV2Droid service3 = App.ServiceProvider.GetService<ITCPConnectionV2Droid>();
							service3.Bind = false;
							Connection = service3;
							break;
						}
						case AndroidWiFiConnectionModes.LegacyBind:
						{
							ITCPConnectionV1Droid service6 = App.ServiceProvider.GetService<ITCPConnectionV1Droid>();
							service6.Bind = true;
							Connection = service6;
							break;
						}
						case AndroidWiFiConnectionModes.LegacyDontBind:
						{
							ITCPConnectionV1Droid service5 = App.ServiceProvider.GetService<ITCPConnectionV1Droid>();
							service5.Bind = false;
							Connection = service5;
							break;
						}
						default:
							if (DroidWiFiV2Failed)
							{
								ITCPConnectionV1Droid service = App.ServiceProvider.GetService<ITCPConnectionV1Droid>();
								service.Bind = true;
								Connection = service;
							}
							else
							{
								ITCPConnectionV2Droid service2 = App.ServiceProvider.GetService<ITCPConnectionV2Droid>();
								service2.Bind = true;
								Connection = service2;
							}
							break;
						}
					}
					else if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst())
					{
						Connection = App.ServiceProvider.GetService<ITCPConnection>();
					}
					if (Connection == null)
					{
						if (OperatingSystem.IsAndroid())
						{
							App.ServiceProvider.GetService<ITCPConnectionV2Droid>();
						}
						else
						{
							Connection = App.ServiceProvider.GetService<ITCPConnection>();
						}
						await DebugWrite("[Connection==null]");
					}
					break;
				}
				case ConnectionTypes.BluetoothLE:
					await DebugWrite("\r\n[Connection type: BluetoothLE; DeviceName=" + SharedSettings.Current.BTLEDeviceName + "]\r\n");
					Connection = new BTLEConnection(new Guid(SharedSettings.Current.BTLEServiceID), new Guid(SharedSettings.Current.BTLEInputID), new Guid(SharedSettings.Current.BTLEOutputID));
					break;
				case ConnectionTypes.Bluetooth:
					await DebugWrite("\r\n[Connection type: Bluetooth; DeviceName=" + SharedSettings.Current.BTDeviceName + "]\r\n");
					Connection = App.ServiceProvider.GetService<IBluetoothConnection>();
					if (Connection == null)
					{
						await DebugWrite("Connection==null");
						Connection = App.ServiceProvider.GetService<IBluetoothConnection>();
					}
					break;
				case ConnectionTypes.MFI_OBDLinkMXPlus:
					await DebugWrite("\r\nConnection type: BluetoothMFI\r\n");
					Connection = App.ServiceProvider.GetService<IBluetoothConnection>();
					break;
				case ConnectionTypes.USB:
					await DebugWrite("\r\nConnection type: USB\r\n");
					Connection = App.ServiceProvider.GetService<IUSBConnection>();
					DeviceID = $"baud={SharedSettings.Current.USBSpeed}";
					if (!string.IsNullOrEmpty(SharedSettings.Current.USBVid))
					{
						string text = SharedSettings.Current.USBVid;
						if (!text.StartsWith("0x"))
						{
							text = "0x" + text;
						}
						DeviceID = DeviceID + ";vid=" + text;
					}
					if (!string.IsNullOrEmpty(SharedSettings.Current.USBPid))
					{
						string text2 = SharedSettings.Current.USBPid;
						if (!text2.StartsWith("0x"))
						{
							text2 = "0x" + text2;
						}
						DeviceID = DeviceID + ";pid=" + text2;
					}
					break;
				}
				await DebugWrite("\r\n[Connecting to " + DeviceID + "]\r\n");
				initFailCounterOnAT = 0;
				if (await Connection.ConnectAsync(DeviceID, PCLDebugStream.CurrentInstance))
				{
					await DebugWrite("\r\n[Connected to " + DeviceID + "]\r\n");
					if (DisconnectRequested)
					{
						await DebugWrite("\r\n[Disconnect requested at connection stage]\r\n");
						try
						{
							if (Connection != null)
							{
								Connection.Disconect();
								Connection = null;
							}
						}
						catch (Exception)
						{
						}
						CurrentStatus = OBDDataReaderStatus.Disconnected;
						return false;
					}
					if (!checkELM)
					{
						SharedSettings.Current.AdapterConnections++;
						return true;
					}
					bool flag = await CheckIsELM327();
					if (DisconnectRequested)
					{
						await DebugWrite("\r\n[Disconnect requested at connection stage]\r\n");
						try
						{
							if (Connection != null)
							{
								Connection.Disconect();
								Connection = null;
							}
						}
						catch (Exception)
						{
						}
						CurrentStatus = OBDDataReaderStatus.Disconnected;
						return false;
					}
					if (flag)
					{
						CurrentStatus = OBDDataReaderStatus.ConnectedToELM;
						SharedSettings.Current.AdapterConnections++;
						return true;
					}
					CurrentStatus = OBDDataReaderStatus.Disconnected;
				}
				else
				{
					if (OperatingSystem.IsAndroid())
					{
						DroidWiFiV2Failed = !DroidWiFiV2Failed;
					}
					await DebugWrite("\r\nConnection failed.\r\n");
					CurrentStatus = OBDDataReaderStatus.Disconnected;
				}
			}
			catch (Exception ex4)
			{
				await DebugWrite("\r\n[Connection error: " + ex4.ToString() + "]\r\n");
				await DebugWrite("\r\n[Connection failed.]\r\n");
				CurrentStatus = OBDDataReaderStatus.Disconnected;
			}
		}
		await DebugWrite("\r\n[Connection attempts failed]\r\n");
		CurrentStatus = OBDDataReaderStatus.Disconnected;
		return false;
	}

	private string GetDeviceIdForConnection()
	{
		string result = "";
		switch (SharedSettings.Current.ConnectionType)
		{
		case ConnectionTypes.WiFi:
			LastDeviceID = SharedSettings.Current.WiFiServer + ":" + SharedSettings.Current.WiFiPort;
			LastUsedConnectionType = ConnectionTypes.WiFi;
			result = LastDeviceID;
			break;
		case ConnectionTypes.BluetoothLE:
			LastUsedConnectionType = ConnectionTypes.BluetoothLE;
			result = SharedSettings.Current.BTLEDeviceID;
			break;
		case ConnectionTypes.Bluetooth:
			LastUsedConnectionType = ConnectionTypes.Bluetooth;
			result = SharedSettings.Current.BTDeviceID;
			break;
		case ConnectionTypes.MFI_OBDLinkMXPlus:
			LastUsedConnectionType = ConnectionTypes.MFI_OBDLinkMXPlus;
			result = SharedSettings.Current.BTDeviceID;
			break;
		}
		return result;
	}

	private async Task<bool> CheckIsELM327()
	{
		_ = 1;
		try
		{
			if (!SharedSettings.Current.NoDelayELM327Init)
			{
				await Task.Delay(500);
			}
			if ((await SendATZ()).Contains('>'))
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private async ValueTask<bool> CheckIsSTCommandsSupported()
	{
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth && SharedSettings.Current.BTDeviceName != null && (SharedSettings.Current.BTDeviceName.Contains("OBDLink", StringComparison.InvariantCultureIgnoreCase) || SharedSettings.Current.BTDeviceName.Contains("vlinker", StringComparison.InvariantCultureIgnoreCase)))
		{
			await DebugWrite("\r\n[STSupported=True(ByName)]");
			return true;
		}
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && SharedSettings.Current.BTLEDeviceName != null && (SharedSettings.Current.BTLEDeviceName.Contains("OBDLink", StringComparison.InvariantCultureIgnoreCase) || SharedSettings.Current.BTLEDeviceName.Contains("vlinker", StringComparison.InvariantCultureIgnoreCase)))
		{
			await DebugWrite("\r\n[STSupported=True(ByName)]");
			return true;
		}
		await SendString("STI");
		string text = await ReadData();
		if (text != null && (text.Contains("STN") || text.Contains('.')) && !text.Contains('?') && !text.Contains("ELM"))
		{
			await DebugWrite("\r\n[STSupported=True(ByResponse)]");
			return true;
		}
		await DebugWrite("\r\n[STSupported=False(ByResponse)]");
		return false;
	}

	private async ValueTask<bool> CheckIsVTCommandsSupported()
	{
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth && SharedSettings.Current.BTDeviceName != null && SharedSettings.Current.BTDeviceName.Contains("vlinker", StringComparison.InvariantCultureIgnoreCase))
		{
			await DebugWrite("\r\n[VTSupported=True(ByName)]");
			return true;
		}
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && SharedSettings.Current.BTLEDeviceName != null && SharedSettings.Current.BTLEDeviceName.Contains("vlinker", StringComparison.InvariantCultureIgnoreCase))
		{
			await DebugWrite("\r\n[VTSupported=True(ByName)]");
			return true;
		}
		await SendString("VTI");
		string text = await ReadData();
		if (text != null && text.Contains('.') && !text.Contains('?') && !text.Contains("ELM"))
		{
			await DebugWrite("\r\n[VTSupported=True(ByResponse)]");
			return true;
		}
		await DebugWrite("\r\n[VTSupported=False(ByResponse)]");
		return false;
	}

	private string[] GetStartDiagnosticsCommands()
	{
		string text = SharedSettings.Current.BrandAndProfile.ToLowerInvariant();
		if (text.Contains("renault") || text.Contains("dacia") || text.Contains("nissan") || text.Contains("citroen") || text.Contains("peugeot"))
		{
			return new string[2] { "1081", "10C0" };
		}
		if (text.Contains("hyundai") || text.Contains("kia"))
		{
			return new string[2] { "1003", "1090" };
		}
		if (text.Contains("opel") || text.Contains("chevrolet") || text.Contains("gm") || text.Contains("general motors") || text.Contains("opel") || text.Contains("chevrolet"))
		{
			return new string[3] { "1003", "1081", "1090" };
		}
		if (text.Contains("dodge") || text.Contains("chrysler") || text.Contains("fiat"))
		{
			return new string[0];
		}
		return new string[2] { "1081", "1090" };
	}

	public void Start(string predstavsa_mraz)
	{
		Task.Run(() =>
		{
			StartLoopV3(predstavsa_mraz);
		});
	}

	public async Task SendString(string data)
	{
		ELMStatus.UpdateStatusFromCommand(data);
		if (LongResponsesSafeMode && data != null && !data.StartsWith("AT", StringComparison.OrdinalIgnoreCase) && !data.StartsWith("ST", StringComparison.OrdinalIgnoreCase) && !data.StartsWith("VT", StringComparison.OrdinalIgnoreCase))
		{
			data = ((data.Length % 2 != 0) ? (data.Substring(0, data.Length - 1) + "F") : (data + "F"));
		}
		byte[] req_bytes = new byte[data.Length + 1];
		Encoding.ASCII.GetBytes(data, 0, data.Length, req_bytes, 0);
		req_bytes[^1] = 13;
		int seconds = 5;
		if (data.Length > 17)
		{
			seconds = 15;
		}
		TimeSpan timeout = new TimeSpan(0, 0, seconds);
		try
		{
			if (LastAction == RemoteDeviceLastAction.Write)
			{
				return;
			}
			await Connection.WriteBytesAsync(req_bytes).TimeoutAfter(timeout);
			if (Connection.NeedFlush)
			{
				await Connection.FlushAsync().TimeoutAfter(timeout);
			}
			LastAction = RemoteDeviceLastAction.Write;
			LastReadOrWriteTimeStamp = stopwatch.Elapsed;
			CommandsCounter++;
			await DebugWrite(req_bytes);
		}
		catch (OperationCanceledException ex)
		{
			await DebugWrite("\r\nWriteDataTimeoutException(Write timeout exception) for data: " + data + "\r\n" + ex.ToString());
			LastAction = RemoteDeviceLastAction.Write;
			throw new WriteDataTimeoutException("Write timeout exception", ex);
		}
		catch (Exception ex2)
		{
			await DebugWrite("\r\nWriteDataTimeoutException(Write timeout exception)\r\n" + ex2.ToString());
			LastAction = RemoteDeviceLastAction.Write;
			throw new GeneralWriteException("Write general exception", ex2);
		}
	}

	public async Task<string> ReadData(int timeout_ms = 2500, Action lengthTooBigHandler = null, int maxLines = -1, int maxLengthBytes = 2048)
	{
		bool wasRunningWhenLaunched = Running;
		if (SendDelay > 0)
		{
			TimeSpan timeSpan = stopwatch.Elapsed - LastReadOrWriteTimeStamp;
			if ((int)timeSpan.TotalMilliseconds > 0)
			{
				int num = SendDelay / 2 - (int)timeSpan.TotalMilliseconds;
				if (num > 0)
				{
					await Task.Delay(num);
					if (wasRunningWhenLaunched && !Running)
					{
						return "";
					}
				}
			}
		}
		readSb.Clear();
		int dataCount = 0;
		bool hasFinishCharacter = false;
		Stopwatch swReadData = new Stopwatch();
		swReadData.Start();
		int loopcounter = 0;
		int receivedLines = 0;
		string res;
		while (true)
		{
			if (swReadData.ElapsedMilliseconds < timeout_ms)
			{
				loopcounter++;
				byte[] bytes;
				try
				{
					bytes = await Connection.ReadBytesAsync();
					if (bytes.Length == 0)
					{
						await Task.Delay(10);
						continue;
					}
				}
				catch (Exception innerException)
				{
					LastAction = RemoteDeviceLastAction.Read;
					throw new GeneralReadingException("General read exception", innerException);
				}
				if (bytes != null && bytes.Length != 0)
				{
					await DebugWrite(bytes);
				}
				bool flag = false;
				int num2 = 0;
				for (int num3 = 0; num3 < bytes.Length; num3++)
				{
					if (bytes[num3] != 0)
					{
						num2++;
					}
				}
				int partLineCounter = 0;
				string value = string.Create(num2, bytes, (Span<char> span, byte[] src) =>
				{
					int num4 = 0;
					foreach (byte b2 in src)
					{
						if (b2 != 0)
						{
							span[num4++] = (char)b2;
						}
						if (b2 == 62)
						{
							hasFinishCharacter = true;
						}
						if (b2 == 13 || b2 == 10)
						{
							partLineCounter++;
						}
					}
				});
				if (!string.IsNullOrEmpty(value))
				{
					readSb.Append(value);
					flag = true;
				}
				if (hasFinishCharacter)
				{
					swReadData.Stop();
				}
				else
				{
					if (maxLines > 0 && !hasFinishCharacter)
					{
						receivedLines += partLineCounter;
						if (receivedLines > maxLines)
						{
							goto IL_0449;
						}
					}
					dataCount += num2;
					if (lengthTooBigHandler == null || dataCount <= maxLengthBytes)
					{
						if (flag)
						{
							swReadData.Restart();
						}
						continue;
					}
					lengthTooBigHandler?.Invoke();
					hasFinishCharacter = true;
				}
			}
			goto IL_0449;
			IL_0449:
			res = readSb.ToString();
			if (hasFinishCharacter || timeout_ms != 2500 || !res.Contains("SEARCHING"))
			{
				break;
			}
			timeout_ms = 7500;
		}
		swReadData.Stop();
		if (hasFinishCharacter)
		{
			initFailCounterOnAT = 0;
			LastAction = RemoteDeviceLastAction.Read;
			ELMStatus.CheckForErrors(res);
			return res;
		}
		await DebugWrite("\n[NoFinishCharacter, timeElapsed=" + swReadData.ElapsedMilliseconds + " loopCounter=" + loopcounter + " res.length=" + res.Length + "]\n");
		ELMStatus.CheckForErrors(res);
		switch (SharedSettings.Current.ReadPartialErrorAction)
		{
		case ReadPartialErrorActions.Ignore:
			initFailCounterOnAT++;
			if (initFailCounterOnAT > SharedSettings.Current.NoDataLimit)
			{
				throw new GeneralReadingException("initFailCounterOnAT>" + SharedSettings.Current.NoDataLimit);
			}
			LastAction = RemoteDeviceLastAction.Read;
			if (res == null)
			{
				res = "";
			}
			return res.Trim();
		case ReadPartialErrorActions.ResetConnection:
			Connection.Disconect();
			if (await Connect(checkELM: false))
			{
				CurrentStatus = OBDDataReaderStatus.ConnectedToECU;
				LastAction = RemoteDeviceLastAction.Read;
				return res;
			}
			CurrentStatus = OBDDataReaderStatus.ConnectedToECU;
			throw new GeneralReadingException("Fast reconnect failed");
		default:
			throw new GeneralReadingException("Data packet not finished: [" + res + "]");
		}
	}

	private bool CheckResponseForELM327Reset(OBDRequest req, string response)
	{
		if (response == null)
		{
			return false;
		}
		bool flag = false;
		if (response.StartsWith(req.Command))
		{
			flag = true;
		}
		bool flag2 = false;
		if (response.Count((char c2) => c2 == ' ') >= 1)
		{
			flag2 = true;
		}
		if (flag & flag2)
		{
			return true;
		}
		return false;
	}

	public OBDRequest GetPingRequest()
	{
		string text;
		if (SharedSettings.Current.UseDefaultInit)
		{
			text = ((!IsNissanConsult2Protocol) ? (SharedSettings.Current.Mode01Prefix + "00" + (SharedSettings.Current.DaihatsuKLine ? "01" : "")) : "221201");
		}
		else
		{
			text = SharedSettings.Current.TesterPresentCommand;
			if (string.IsNullOrEmpty(text))
			{
				text = GetDefaultPidCommand();
			}
		}
		return new OBDRequest(text, "", "", "", Repeat: false, new List<PID>(0))
		{
			DoNotDecode = true
		};
	}

	public async void StartLoopV3(string predstavsa_mraz)
	{
		TimeSpan lastPing = TimeSpan.Zero;
		string ping_cmd;
		if (SharedSettings.Current.UseDefaultInit)
		{
			ping_cmd = ((!IsNissanConsult2Protocol) ? (SharedSettings.Current.Mode01Prefix + "00") : "221201");
		}
		else
		{
			ping_cmd = SharedSettings.Current.TesterPresentCommand;
			if (string.IsNullOrEmpty(ping_cmd))
			{
				ping_cmd = GetDefaultPidCommand();
			}
		}
		OBDRequest pingrequest = new OBDRequest(ping_cmd, "", "", "", Repeat: false, new List<PID>(0))
		{
			DoNotDecode = true
		};
		pingrequest.ResponseReceived += Pingrequest_ResponseReceived;
		if (pingrequest.ResponseMarker != null && pingrequest.ResponseMarker.Length > 2)
		{
			pingrequest.ResponseMarker = pingrequest.ResponseMarker.Substring(0, 2);
		}
		OBDRequest request = null;
		if (Running)
		{
			await Task.Delay(1000);
			if (Running || DisconnectRequested)
			{
				await DebugWrite("\r\n[STARTLOOP_ALREADY_RUNNING. STOPPING START_LOOP_ID]");
				return;
			}
		}
		else
		{
			SetRunning(val: true, "From Start #2518");
		}
		int local_loopId = (loopId = new Random().Next());
		while (Running && !DisconnectRequested && local_loopId == loopId)
		{
			if (DisconnectRequested)
			{
				await DebugWrite($"\r\n[START_LOOP:DisconnectRequested. STOPPING START_LOOP_ID {local_loopId}]");
				break;
			}
			if (local_loopId != loopId)
			{
				break;
			}
			try
			{
				if (CommandQueue.TryDequeue(out request))
				{
					goto IL_0587;
				}
				try
				{
					_gate.NotifyQueueDrained();
					await Task.Delay(150);
				}
				catch (Exception)
				{
				}
				if (!SharedSettings.Current.AlwaysPingECU || CurrentStatus != OBDDataReaderStatus.ConnectedToECU || !AllowPing)
				{
					await Task.Delay(50);
					continue;
				}
				if ((double)stopwatch.ElapsedMilliseconds - lastPing.TotalMilliseconds > 200.0)
				{
					request = pingrequest;
					lastPing = stopwatch.Elapsed;
					goto IL_0587;
				}
				await Task.Delay(50);
				continue;
				IL_0587:
				if (!string.IsNullOrEmpty(request.Command))
				{
					if (request.Repeat)
					{
						CommandQueue.Enqueue(request);
					}
					if (request.SkipCyclesTarget <= 0 || CommandQueue.Count <= 1)
					{
						goto IL_0676;
					}
					if (request.SkippedCycles == 0)
					{
						request.SkippedCycles++;
						goto IL_0676;
					}
					request.SkippedCycles++;
					if (request.SkippedCycles > request.SkipCyclesTarget)
					{
						request.SkippedCycles = 0;
					}
				}
				continue;
				IL_0676:
				RWCycleEnded = false;
				if ((request.Header != ELM327_LastSentHeader && (!string.IsNullOrEmpty(request.Header) || !string.IsNullOrEmpty(ELM327_LastSentHeader))) || (request.Header == ELM327_LastSentHeader && ELM327_PendingAfterCommands != null && ELM327_PendingAfterCommands.Contains("ATCAF1") && request.BeforeCommands != null && !request.BeforeCommands.Contains("ATCAF0") && Array.IndexOf(ELM327_PendingAfterCommands, "ATCAF0") > Array.IndexOf(ELM327_PendingAfterCommands, "ATCAF1")) || (request.Header == ELM327_LastSentHeader && ELM327_PendingAfterCommands != null && ELM327_PendingAfterCommands.Contains("ATAR") && !ArrayHelpers.ArrayEquals(ELM327_PendingAfterCommands, request.AfterCommands)))
				{
					if (ELM327_PendingAfterCommands != null && ELM327_PendingAfterCommands.Length != 0)
					{
						string[] array = ELM327_PendingAfterCommands.ToArray();
						if (request == pingrequest && ELMStatus.Protocol != CurrentProtocolNumber)
						{
							Array.Resize(ref array, array.Length + 1);
							array[^1] = "ATSP" + CurrentProtocolNumber;
						}
						ELM327_PendingAfterCommands = new string[0];
						await SendBeforeOrAfterCommands(request, array, isBeforeCommands: false);
					}
					string text;
					if (!string.IsNullOrEmpty(request.Header))
					{
						text = (ELM327_LastSentHeader = request.Header);
					}
					else
					{
						text = GetDefaultHeader();
						ELM327_LastSentHeader = "";
					}
					if (request.ELMFormat != ELMFormat.VwTp20 || !(request.Header == "000"))
					{
						await SendString("ATSH" + text);
						await ReadData();
						ELM327_LastSentBeforeCommands = new string[0];
					}
				}
				if (!ArrayHelpers.ArrayEquals(ELM327_LastSentBeforeCommands, request.BeforeCommands))
				{
					if (request.BeforeCommands != null && request.BeforeCommands.Length != 0)
					{
						bool flag = CheckIfNewCommandsContainsAllExistingCommands(ELM327_LastSentBeforeCommands, request.BeforeCommands);
						string[] commandsToSend = request.BeforeCommands;
						if (flag)
						{
							commandsToSend = request.BeforeCommands.Except(ELM327_LastSentBeforeCommands).ToArray();
						}
						await SendBeforeOrAfterCommands(request, commandsToSend, isBeforeCommands: true);
					}
					ELM327_LastSentBeforeCommands = request.BeforeCommands;
				}
				if (request.AfterCommands != null && request.AfterCommands.Length != 0)
				{
					ELM327_PendingAfterCommands = request.AfterCommands;
				}
				ELMFormat requestElmFormat = request.ELMFormat;
				if (requestElmFormat == ELMFormat.Unknown)
				{
					requestElmFormat = CurrentELMFormat;
				}
				int num = 14;
				if (ELMStatus.ATCEA != "")
				{
					num = 12;
				}
				string request_result;
				if (request.Command.Length > num && (requestElmFormat == ELMFormat.CAN11bit || request.ELMFormat == ELMFormat.CAN29bit))
				{
					request_result = ((!(request is OBDMultiRequest)) ? (await SendLongCanRequest(request)) : (await SendLongCANMultiRequest(request as OBDMultiRequest)));
				}
				else if (requestElmFormat == ELMFormat.CAN11bit && request.ForceManualFlowControl && !string.IsNullOrEmpty(request.Header))
				{
					request_result = await ReadDataWithManualFlowControl_CAN(request);
				}
				else if (request.ELMFormat == ELMFormat.VwTp20 && request.Header == "000")
				{
					request_result = await vwTPManager.SendCommand(request.Command);
				}
				else
				{
					string text2 = OBDRequestQueueOptimizer.SetExpectedCounterForRequestCommand(request);
					if (SharedSettings.Current.ExpectedResponseCountOptimization && text2.Length == 4 && text2.StartsWith("10") && request.ELMFormat != ELMFormat.VwTp20)
					{
						text2 += "1";
					}
					await SendString(text2);
					request_result = await ReadData(2500, null, request.MaxLines);
					if ((requestElmFormat == ELMFormat.CAN11bit || requestElmFormat == ELMFormat.CAN29bit) && request.CheckLength && request.Header != "" && request.Header != null && request_result.Contains("BUFFER FULL"))
					{
						request_result = await ReadDataWithManualFlowControl_CAN(request);
						request.ForceManualFlowControl = true;
					}
				}
				if (CheckResponseForELM327Reset(request, request_result) && ELMStatus.ELMSupportsATS0)
				{
					ELMStatus.ELMUnexpectedResetDetected = true;
					await SendString("ATE0");
					await ReadData();
					await SendString("ATS0");
					await ReadData();
					await SendString("ATH1");
					await ReadData();
				}
				if (string.IsNullOrEmpty(request_result) && SharedSettings.Current.ReadPartialErrorAction != ReadPartialErrorActions.ResetConnection)
				{
					request.FailCounter++;
					NO_DATA_Counter++;
					if (request is OBDMultiRequest)
					{
						DisassembleFailedMultiRequest(request);
					}
				}
				else
				{
					request.FailCounter = 0;
				}
				RWCycleEnded = true;
				try
				{
					request.OnResponseReceived(request_result);
				}
				catch (Exception)
				{
				}
				if (request.DoNotDecode)
				{
					if (request == pingrequest && CheckNoData(request_result) && NO_DATA_Counter > SharedSettings.Current.NoDataLimit)
					{
						NO_DATA_Counter = 0;
						SetRunning(val: false, "LOOPV3_NO_DATA_LIMIT_REACHED");
						ReinitializeConnectionToECU("LOOPV3_NO_DATA_LIMIT_REACHED");
						break;
					}
					if (CurrentMode == OBDModes.ReadDTC || CurrentMode == OBDModes.ClearDTC)
					{
						DTCReadingQueueProgress?.Invoke(this, CommandQueue.Count);
					}
				}
				else
				{
					OBDModes oBDModes = request.OBDMode;
					if (CurrentMode != OBDModes.Universal)
					{
						oBDModes = CurrentMode;
					}
					switch (oBDModes)
					{
					case OBDModes.ReadDTC:
						DecodeDTC(request_result, request);
						break;
					case OBDModes.Terminal:
						PushDataToTerminalPage(request_result, request);
						break;
					case OBDModes.Mode06:
						await DecodeMode06Data(request_result, request.Command);
						break;
					default:
					{
						if (CheckNoData(request_result))
						{
							DisassembleFailedMultiRequest(request);
							if (NO_DATA_Counter > SharedSettings.Current.NoDataLimit)
							{
								NO_DATA_Counter = 0;
								SetRunning(val: false, $"LOOPV3_NO_DATA_LIMIT_REACHED, LOOP_ID {local_loopId}");
								ReinitializeConnectionToECU("LOOPV3_NO_DATA_LIMIT_REACHED");
								return;
							}
						}
						if (request.Command.StartsWith("06", StringComparison.Ordinal))
						{
							await DecodeMode06Data(request_result, request.Command);
							break;
						}
						if (request.Command == "ATRV")
						{
							ParseATRV(request, request_result);
							if (SharedSettings.Current.AlwaysPingECU && request.Repeat && CommandQueue.Count == 1)
							{
								await SendString(ping_cmd);
								CheckNoData(await ReadData());
							}
							break;
						}
						bool flag2 = ((request.ELMFormat != ELMFormat.VwTp20 || !(request.Header == "000")) ? (await DecodeData(request_result, request)) : (await DecodeVWTPData(request_result, request)));
						if (flag2)
						{
							request.FailCounter = 0;
						}
						if (request is OBDMultiRequest)
						{
							if (flag2 && SharedSettings.Current.OptimizedRequestStuckCounter > 0)
							{
								SharedSettings.Current.OptimizedRequestStuckCounter = 0;
							}
							else if (!flag2 && SharedSettings.Current.DisableOptimizationIfItFails)
							{
								request.FailCounter = 2;
								DisassembleFailedMultiRequest(request);
							}
						}
						break;
					}
					case OBDModes.ClearDTC:
						break;
					}
				}
				if (CommandQueue.Count == 0)
				{
					try
					{
						_gate.NotifyQueueDrained();
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception ex4)
			{
				SetRunning(val: false, "StartLoopV3_ReadDataTimeoutException");
				if (request.ELMFormat == ELMFormat.VwTp20 && request.Header != "000")
				{
					request.OnResponseReceived("ELMFAILTP20");
				}
				if (ex4 is ReadDataTimeoutException && request is OBDMultiRequest)
				{
					DisassembleFailedMultiRequest(request);
				}
				request.FailCounter += 1;
				if (request.FailCounter >= 2 && CommandQueue.TryPeek(out OBDRequest result) && request == result)
				{
					List<OBDRequest> list = CommandQueue.ToList();
					list.RemoveAll((OBDRequest oBDRequest) => oBDRequest == request);
					ReplaceQueue(list);
				}
				else if (request != pingrequest && request.FailCounter < 2)
				{
					List<OBDRequest> list2 = CommandQueue.ToList();
					if (!list2.Contains(request))
					{
						list2.Insert(0, request);
						ReplaceQueue(list2);
					}
				}
				if (local_loopId == loopId)
				{
					lastTimeConnected = stopwatch.Elapsed.Ticks;
					OnDisconnectDetected(DisconnectReason.ELMStuck);
				}
				break;
			}
		}
	}

	private async ValueTask<bool> DecodeVWTPData(string request_result, OBDRequest request)
	{
		TimeSpan elapsed = stopwatch.Elapsed;
		if (string.IsNullOrEmpty(request_result) || request_result.Contains("NO DATA"))
		{
			request.OnResponseDecoded(EmptyArrays.EmptyByteArray, decodeResult: false, "");
			return false;
		}
		try
		{
			byte[] array = BitHelpers.ConvertHexToBytesX(request_result);
			int num = request.ResponseMarker.Length / 2 + 2;
			byte[] dataWithoutMarker = new byte[array.Length - num];
			Array.Copy(array, num, dataWithoutMarker, 0, dataWithoutMarker.Length);
			bool flag = await CurrentCarData.Decode(request.Command, "000", request, dataWithoutMarker, elapsed);
			request.OnResponseDecoded(dataWithoutMarker, flag, "");
			return flag;
		}
		catch (Exception)
		{
			request.OnResponseDecoded(EmptyArrays.EmptyByteArray, decodeResult: false, "");
			return false;
		}
	}

	private void DisassembleFailedMultiRequest(OBDRequest request)
	{
		if (request.FailCounter <= 1 || !(request is OBDMultiRequest mreq) || !SharedSettings.Current.DisableOptimizationIfItFails)
		{
			return;
		}
		List<OBDRequest> list = new List<OBDRequest>(CommandQueue);
		list.Remove(request);
		list.AddRange(OBDMultiRequest.Disassemble(mreq));
		ReplaceQueue(list);
		SharedSettings.Current.OptimizedRequestStuckCounter++;
		if (SharedSettings.Current.OptimizedRequestStuckCounter <= 3)
		{
			return;
		}
		SharedSettings.Current.CANOptimizeRequests = false;
		List<OBDRequest> list2 = new List<OBDRequest>(list.Count);
		foreach (OBDRequest item in list)
		{
			if (item is OBDMultiRequest mreq2)
			{
				list2.AddRange(OBDMultiRequest.Disassemble(mreq2));
			}
			else
			{
				list2.Add(item);
			}
		}
		App.OBDReader.ReplaceQueue(list2);
	}

	private async ValueTask SendBeforeOrAfterCommands(OBDRequest request, string[] commandsToSend, bool isBeforeCommands)
	{
		if (commandsToSend == null)
		{
			return;
		}
		bool atOptimization = SharedSettings.Current.ATCommandStateOptimization;
		foreach (string text in commandsToSend)
		{
			if (text == null)
			{
				continue;
			}
			if (text == "REINIT")
			{
				if (SharedSettings.Current.UseDefaultInit)
				{
					await c(SharedSettings.Current.ProtocolNumber, InitModes.RestoreConnection);
				}
				else
				{
					await b(SharedSettings.Current.CustomInitString, InitModes.RestoreConnection);
				}
				continue;
			}
			string fcmd = text;
			if (fcmd.IndexOf(' ') >= 0)
			{
				fcmd = fcmd.Replace(" ", "");
			}
			if (SharedSettings.Current.ExpectedResponseCountOptimization && ((fcmd.StartsWith("10") && fcmd.Length == 4) || fcmd == "20"))
			{
				await SendString(fcmd + "1");
			}
			else if (STCommandsStupported && !VTCommandsStupported && "ATCEA".Equals(fcmd, StringComparison.OrdinalIgnoreCase))
			{
				await SendString("STCAF0");
			}
			else if (STCommandsStupported && !VTCommandsStupported && fcmd.StartsWith("ATCEA", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = fcmd.Substring(5);
				string data = "STCAF1," + text2;
				await SendString(data);
			}
			else if (STCommandsStupported && fcmd.StartsWith("ATFCSH", StringComparison.OrdinalIgnoreCase))
			{
				string fcheader = "";
				string rcvheader = "";
				request.Keys.TryGetValue("ST_FC_REQ", out fcheader);
				request.Keys.TryGetValue("ST_FC_RES", out rcvheader);
				if (fcheader != null)
				{
					_ = rcvheader;
				}
				if (ELMStatus.FlowControlHeader != fcmd.Substring(6))
				{
					await SendString(fcmd);
					await ReadData();
				}
				if (ELMStatus.HasSTFlowControlPair(fcheader, rcvheader) || VTCommandsStupported)
				{
					continue;
				}
				await SendString("STCFCPA" + fcheader + "," + rcvheader);
			}
			else
			{
				if ((atOptimization && fcmd == "ATCFC1" && ELMStatus.CANFlowControl_CFC) || (atOptimization && fcmd == "ATCFC0" && !ELMStatus.CANFlowControl_CFC) || (atOptimization && fcmd == "ATCAF1" && ELMStatus.CANAutoFormat_CAF) || (atOptimization && fcmd == "ATCAF0" && !ELMStatus.CANAutoFormat_CAF) || (atOptimization && fcmd == "ATFCSM0" && ELMStatus.FlowControlMode == ELMState.FlowControlModes.Auto_0) || (atOptimization && fcmd == "ATFCSM1" && ELMStatus.FlowControlMode == ELMState.FlowControlModes.UserDefinedFull_1) || (atOptimization && fcmd == "ATFCSM2" && ELMStatus.FlowControlMode == ELMState.FlowControlModes.UserDefinedData_2))
				{
					continue;
				}
				int result2;
				if (atOptimization && fcmd == "ATFCSM0")
				{
					if (!isBeforeCommands && request.BeforeCommands != null && request.BeforeCommands.Contains("ATFCSM1"))
					{
						continue;
					}
					await SendString(fcmd);
				}
				else if (fcmd.StartsWith("ATTA", StringComparison.OrdinalIgnoreCase) && fcmd.Length == 6)
				{
					if (atOptimization && fcmd.Substring(4) == ELMStatus.TesterAddress)
					{
						continue;
					}
					if (SharedSettings.Current.ReplaceATTAWithATCER)
					{
						string data2 = fcmd.Replace("ATTA", "ATCER");
						await SendString(data2);
					}
					else
					{
						await SendString(fcmd);
						if (STCommandsStupported && VTCommandsStupported)
						{
							await ReadData();
							string data3 = fcmd.Replace("ATTA", "ATCER");
							await SendString(data3);
						}
					}
				}
				else if (atOptimization && fcmd.StartsWith("ATFCSH", StringComparison.OrdinalIgnoreCase))
				{
					string text3 = fcmd.Substring(6);
					if (ELMStatus.FlowControlHeader == text3)
					{
						continue;
					}
					await SendString(fcmd);
				}
				else if (atOptimization && fcmd.StartsWith("ATFCSD", StringComparison.OrdinalIgnoreCase) && fcmd.Length > 6)
				{
					if (fcmd.Substring(6) == ELMStatus.FlowControlData)
					{
						continue;
					}
					await SendString(fcmd);
				}
				else if (atOptimization && fcmd.StartsWith("ATCRA"))
				{
					string text4 = fcmd.Substring(5);
					if (ELMStatus.ATCRA == text4 || (SharedSettings.Current.ATCRAOptimization && (ELMStatus.ATCM == "000" || ELMStatus.ATCM == "00000000")))
					{
						continue;
					}
					if (!SharedSettings.Current.ATCRAOptimization)
					{
						await SendString(fcmd);
					}
					else
					{
						await SendString("ATCM000");
					}
				}
				else if (atOptimization && fcmd == "ATAR")
				{
					if (SharedSettings.Current.ATCRAOptimization && (ELMStatus.ATCM == "000" || ELMStatus.ATCM == "00000000"))
					{
						continue;
					}
					await SendString(fcmd);
				}
				else if (atOptimization && fcmd != "ATCEA" && fcmd.StartsWith("ATCEA"))
				{
					string text5 = fcmd.Substring(5);
					if (ELMStatus.ATCEA == text5)
					{
						continue;
					}
					await SendString(fcmd);
				}
				else if (atOptimization && fcmd.StartsWith("ATCP"))
				{
					string text6 = fcmd.Substring(4);
					if (ELMStatus.CAN29bitPriority == text6)
					{
						continue;
					}
					await SendString(fcmd);
				}
				else if (atOptimization && fcmd.StartsWith("ATSP") && fcmd.Length == 5 && fcmd != "ATSP0" && !fcmd.StartsWith("ATSPA"))
				{
					if (int.TryParse(fcmd.Substring(4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
					{
						if (result == ELMStatus.Protocol)
						{
							continue;
						}
						await SendString(fcmd);
					}
				}
				else if (!atOptimization || !fcmd.StartsWith("STP") || fcmd.Length != 5)
				{
					await SendString(fcmd);
				}
				else if (int.TryParse(fcmd.Substring(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2))
				{
					if (result2 == ELMStatus.Protocol)
					{
						continue;
					}
					await SendString(fcmd);
				}
			}
			await ReadData();
		}
	}

	private static bool CheckIfNewCommandsContainsAllExistingCommands(string[] existingCommands, string[] newCommands)
	{
		if (existingCommands == null || newCommands == null)
		{
			return false;
		}
		if (existingCommands.Length > newCommands.Length)
		{
			return false;
		}
		if (existingCommands.Length == 0)
		{
			return false;
		}
		foreach (string value in existingCommands)
		{
			if (!newCommands.Contains(value))
			{
				return false;
			}
		}
		return true;
	}

	private async Task<string> ReadDataWithManualFlowControl_CAN(OBDRequest request)
	{
		if (CurrentMode == OBDModes.ReadDTC || CurrentMode == OBDModes.ClearDTC)
		{
			await SendString("3E");
			await ReadData();
		}
		if (request.ELMFormat == ELMFormat.Unknown)
		{
			request.ELMFormat = CurrentELMFormat;
		}
		int max_frames = 8;
		string atfcsd = "30" + max_frames.ToString("X2") + "00";
		bool has_extended_address = false;
		string text = request.BeforeCommands.FirstOrDefault((string text3) => text3.StartsWith("ATCEA") && text3 != "ATCEA");
		if (text != null)
		{
			text.Replace("ATCEA", "");
			has_extended_address = true;
		}
		await SendString("ATCAF0");
		await ReadData();
		await SendString("ATCFC0");
		await ReadData();
		await SendString("ATAL");
		await ReadData();
		string data = (request.Command.Length / 2).ToString("X2") + request.Command;
		await SendString(data);
		string[] source = FilterHexAndNewLineOnly(await ReadData(2500, () =>
		{
		}, -1, 5120)).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries);
		List<CANFrame> resultFrames = (from data_line in source
			where data_line != null && !data_line.Contains("ERROR") && !data_line.Contains("BUFFER")
			select new CANFrame(data_line, request.ELMFormat, has_extended_address)).ToList();
		CANFrame cANFrame = resultFrames.FirstOrDefault((CANFrame cANFrame3) => cANFrame3.Type == CANFrame.CANFrameTypes.MultiFrameFirstFrame);
		while (cANFrame != null)
		{
			int num = (has_extended_address ? 5 : 6);
			int num2 = (has_extended_address ? 6 : 7);
			int num3 = cANFrame.ExpectedLength - num;
			int num4 = num3 / num2;
			if (num3 % num2 != 0)
			{
				num4++;
			}
			int read_cycles = num4 / max_frames;
			if (read_cycles == 0)
			{
				read_cycles = 1;
			}
			else if (num4 % max_frames > 0)
			{
				read_cycles++;
			}
			for (int i2 = 0; i2 < read_cycles; i2++)
			{
				await SendString(atfcsd);
				bool exit = false;
				string text2 = await ReadData(2500, () =>
				{
					exit = true;
				}, -1, 5120);
				if (text2.Contains("NO DATA") || exit)
				{
					goto end_IL_061c;
				}
				CANFrame[] array = (from data_line in FilterHexAndNewLineOnly(text2).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
					select new CANFrame(data_line, request.ELMFormat, has_extended_address)).ToArray();
				if (array.Length == 1 && array[0].Data.Length >= 3 && array[0].Data[0] == 3 && array[0].Data[1] == 127 && array[0].Data[2] == max_frames && array[0].Data[3] == 34)
				{
					SharedSettings.Current.ForceUseManualFlowControlWhileReadingData = false;
					request.ForceManualFlowControl = false;
					goto end_IL_061c;
				}
				resultFrames.AddRange(array);
				request.Progress?.Report($"{i2 + 1}/{read_cycles}");
			}
			if (resultFrames.Count <= 1)
			{
				break;
			}
			CANFrame cANFrame2 = resultFrames.Last();
			if (cANFrame2.Type != CANFrame.CANFrameTypes.SingleFrame && cANFrame2.Type != CANFrame.CANFrameTypes.MultiFrameFirstFrame)
			{
				break;
			}
			cANFrame = cANFrame2;
			continue;
			end_IL_061c:
			break;
		}
		await SendString("ATCAF1");
		await ReadData();
		await SendString("ATCFC1");
		await ReadData();
		StringBuilder stringBuilder = new StringBuilder(resultFrames.Count * 2 + 1);
		foreach (CANFrame item in resultFrames)
		{
			stringBuilder.Append(item.ToString());
			stringBuilder.Append('\r');
		}
		return stringBuilder.ToString();
	}

	private async Task<string> SendLongCanRequest(OBDRequest request)
	{
		if (STCommandsStupported && SharedSettings.Current.CANRequestSegmentationSTNLevel && request.Command.Length < 1000)
		{
			return await SendLongCanRequestSTN(request);
		}
		await SendString("ATCAF0");
		await ReadData();
		await SendString("ATCFC0");
		await ReadData();
		await SendString("ATAL");
		await ReadData();
		bool atr0 = SharedSettings.Current.CANLongRequestATR0;
		if (atr0)
		{
			await SendString("ATR0");
			await ReadData();
		}
		bool hasExtendedAddress = request.BeforeCommands.Any((string text) => text.Contains("ATCEA") && text != "ATCEA");
		string[] frames = ((!(request is OBDMultiRequest)) ? OBDMultiRequest.PrepareCanFrames(request.Command, hasExtendedAddress) : (request as OBDMultiRequest).CanFrames);
		int delay = 0;
		int frameIdx = 0;
		string data = "";
		bool sent_atcfc1 = false;
		string[] tp = new string[0];
		string value = "";
		if (request.Keys.TryGetValue("TesterPresent", out value) && !string.IsNullOrEmpty(value))
		{
			tp = value.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		}
		ELMFormat elmFormat = request.ELMFormat;
		if (elmFormat == ELMFormat.Unknown)
		{
			elmFormat = CurrentELMFormat;
		}
		int sendTPPeriod = SharedSettings.Current.SendTesterPresentWhileLongUploadTimeMs;
		Stopwatch sw = new Stopwatch();
		sw.Start();
		while (frameIdx < frames.Length)
		{
			if (frameIdx == frames.Length - 1)
			{
				sent_atcfc1 = true;
				await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
				await SendString("ATCFC1");
				await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
				await ReadData();
				await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
				if (atr0)
				{
					await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
					await SendString("ATR1");
					await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
					await ReadData();
					await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
				}
			}
			if (atr0 && delay > 0)
			{
				await Task.Delay(delay);
			}
			await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
			await SendString(frames[frameIdx]);
			if (DisconnectRequested || !Running)
			{
				return data;
			}
			await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
			data = await ReadData();
			await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
			if (sendTPPeriod > 0 && tp != null && tp.Length != 0 && sw.ElapsedMilliseconds > sendTPPeriod)
			{
				string[] array = tp;
				foreach (string data2 in array)
				{
					await SendString(data2);
					await ReadData();
				}
				sw.Restart();
			}
			if (DisconnectRequested || !Running)
			{
				return data;
			}
			frameIdx++;
			request.Progress?.Report($"{frameIdx}/{frames.Length}");
			try
			{
				if (frameIdx < frames.Length && ParseFlowControlFrame(data, elmFormat, out var _, out var delay2))
				{
					delay = delay2;
				}
			}
			catch (Exception)
			{
			}
		}
		await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
		await SendString("ATCAF1");
		await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
		await ReadData();
		await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
		if (!sent_atcfc1)
		{
			await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
			await SendString("ATCFC1");
			await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
			await ReadData();
			await App.OBDReader.DebugWrite("\n[" + App.OBDReader.stopwatch.Elapsed.TotalSeconds + "]\n");
		}
		return data;
	}

	private async Task<string> SendLongCanRequestSTN(OBDRequest request)
	{
		if (!ELMStatus.STNTransmitSegmentation)
		{
			await SetSTNLevelCANTransmitSegmentation(value: true);
		}
		await SendString(request.Command);
		return await ReadData();
	}

	private async Task<string> SendLongCANMultiRequest(OBDMultiRequest request)
	{
		if (STCommandsStupported && SharedSettings.Current.CANRequestSegmentationSTNLevel && request.Command.Length < 500)
		{
			return await SendLongCanRequestSTN(request);
		}
		int delay = 0;
		int frameIdx = 0;
		string data = "";
		ELMFormat elmFormat = request.ELMFormat;
		if (elmFormat == ELMFormat.Unknown)
		{
			elmFormat = CurrentELMFormat;
		}
		await SendString("ATCFC0");
		await ReadData();
		while (frameIdx < request.CanFrames.Length)
		{
			if (frameIdx == request.CanFrames.Length - 1)
			{
				await SendString("ATCFC1");
				await ReadData();
			}
			else if (delay > 0)
			{
				await Task.Delay(delay);
			}
			await SendString(request.CanFrames[frameIdx]);
			frameIdx++;
			data = await ReadData();
			if (DisconnectRequested || !Running)
			{
				return data;
			}
			try
			{
				if (frameIdx < request.CanFrames.Length && ParseFlowControlFrame(data, elmFormat, out var _, out var delay2))
				{
					delay = delay2;
				}
			}
			catch (Exception)
			{
			}
		}
		return data;
	}

	private bool ParseFlowControlFrame(string frame, ELMFormat elmFormat, out int max_burst, out int delay)
	{
		frame = FilterHexAndNewLineOnly(frame).Replace("\r", "").Replace("\n", "");
		if (string.IsNullOrEmpty(frame))
		{
			max_burst = 0;
			delay = 0;
			return false;
		}
		switch (elmFormat)
		{
		case ELMFormat.CAN11bit:
		{
			if (frame.Length < 9)
			{
				max_burst = 0;
				delay = 0;
				return false;
			}
			byte[] array2 = BitHelpers.ConvertHexToBytesX(frame.Substring(3).Substring(0, 6));
			max_burst = array2[1];
			if (max_burst == 0)
			{
				max_burst = 4095;
			}
			delay = array2[2];
			if (delay >= 241)
			{
				delay *= 100;
			}
			if (array2[0] == 48)
			{
				return true;
			}
			return false;
		}
		case ELMFormat.CAN29bit:
		{
			if (frame.Length < 14)
			{
				max_burst = 0;
				delay = 0;
				return false;
			}
			byte[] array = BitHelpers.ConvertHexToBytesX(frame.Substring(8));
			max_burst = array[1];
			if (max_burst == 0)
			{
				max_burst = 4095;
			}
			delay = array[2];
			if (array[0] == 48)
			{
				return true;
			}
			return false;
		}
		default:
			max_burst = 0;
			delay = 0;
			return false;
		}
	}

	public async Task<bool> ReinitializeConnectionToECU(string predstavsa_mraz)
	{
		await DebugWrite("\nReinitializeConnectionToECU(" + predstavsa_mraz + ")\n");
		try
		{
			CurrentStatus = OBDDataReaderStatus.ConnectingToECU;
			DriveCycleRecorderV2.Instance.SaveCurrentSync();
			if (!SharedSettings.Current.UseDefaultInit)
			{
				await b(SharedSettings.Current.CustomInitString, InitModes.RestoreConnection);
			}
			else
			{
				await c(SharedSettings.Current.ProtocolNumber, InitModes.RestoreConnection);
			}
			CurrentStatus = OBDDataReaderStatus.ConnectedToECU;
			ELM327_LastSentHeader = "";
			ELM327_LastSentBeforeCommands = new string[0];
			ELM327_PendingAfterCommands = new string[0];
			Start("From ReinitializeConnectionToECU_Success");
			return true;
		}
		catch (Exception ex)
		{
			_ = ex;
			CurrentStatus = OBDDataReaderStatus.ConnectingToECU;
			SetRunning(val: false, "From ReinitializeConnectionToECU #2239");
			ELM327_LastSentHeader = "";
			ELM327_LastSentBeforeCommands = new string[0];
			ELM327_PendingAfterCommands = new string[0];
			await OnDisconnectDetected(DisconnectReason.ELMStuck);
			await Task.Delay(500);
			if (!Running)
			{
				Start("From ReinitializeConnectionToECU_Exception");
			}
			return false;
		}
	}

	private void PushDataToTerminalPage(string reply, OBDRequest request)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			if (TerminalPage.Instance != null)
			{
				TerminalPage.Instance.OnResponseReceived(reply, request);
			}
		});
	}

	private string GetDefaultPidCommand()
	{
		if (CustomPIDViewModel.CurrentProfile.PidCollection.Count > 0)
		{
			return CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault().Command;
		}
		if (CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.IsAvailable).Count() > 0)
		{
			return CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.IsAvailable).FirstOrDefault().Command;
		}
		return SharedSettings.Current.Mode01Prefix + "00";
	}

	internal OBDRequest GetDefaultPidRequest()
	{
		if (CustomPIDViewModel.CurrentProfile.PidCollection.Count > 0)
		{
			CustomPID customPID = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault();
			return new OBDRequest(customPID.Command, customPID.Header, customPID.BeforeCommand, customPID.AfterCommand, Repeat: false);
		}
		if (CustomPIDViewModel.CurrentCustom.PidCollection.Count > 0)
		{
			CustomPID customPID2 = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault();
			return new OBDRequest(customPID2.Command, customPID2.Header, customPID2.BeforeCommand, customPID2.AfterCommand, Repeat: false);
		}
		return new OBDRequest(SharedSettings.Current.Mode01Prefix + "00", Repeat: false);
	}

	public async Task ClearRequestQueue()
	{
		OBDRequest result;
		while (CommandQueue.TryDequeue(out result))
		{
		}
		await Task.Delay(50);
		while (CommandQueue.TryDequeue(out result))
		{
		}
	}

	public void AddRequestToQueue(OBDRequest request)
	{
		if (request == null || string.IsNullOrEmpty(request.Command) || CheckIfRequestInQueue(request))
		{
			return;
		}
		if (SharedSettings.Current.CANOptimizeRequests && SharedSettings.Current.CANOptimizeMode22SelfLearningMode && (CurrentELMFormat == ELMFormat.CAN11bit || CurrentELMFormat == ELMFormat.CAN29bit))
		{
			OBDRequestQueueOptimizer.SetupRequestForLearning(request);
		}
		if (STCommandsStupported && (CurrentELMFormat == ELMFormat.CAN11bit || CurrentELMFormat == ELMFormat.CAN29bit))
		{
			if (request.Header != null && request.Header.Length >= 6)
			{
				CAN29bitHelper.SetKeysForSTN(request);
			}
			else
			{
				CAN11bitHelper.SetKeysForSTN(request);
			}
		}
		_gate.NotifyWorkScheduled();
		CommandQueue.Enqueue(request);
	}

	public void AddRequestToQueue(string request)
	{
		if (request != null)
		{
			OBDRequest request2 = new OBDRequest(request, Repeat: false);
			AddRequestToQueue(request2);
		}
	}

	private void ResetVars()
	{
		WorkingWithQueue = false;
		CurrentMode = OBDModes.Universal;
		SelectedECU = 0;
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			ECUHeaders.Clear();
		});
		CurrentELMFormat = ELMFormat.Unknown;
		ECUSelectorVisible = false;
		NO_DATA_Counter = 0;
		LastReadTimeStamp = TimeSpan.Zero;
		LastSuccessfulPing = TimeSpan.Zero;
		CommandsCounter = 0L;
		ELM327_LastSentHeader = "";
		ELM327_LastSentBeforeCommands = new string[0];
		ELM327_PendingAfterCommands = new string[0];
		initFailCounterOnAT = 0;
		STCommandsStupported = false;
		VTCommandsStupported = false;
		AllowPing = true;
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__181))]
	[BabelProtect]
	public Task<bool> a(int Attempts, InitModes initMode, IProgress<string> progress)
	{
		_003CInitialize_003Ed__181 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		while (true)
		{
			int num = al.ab(68);
			int num2 = 2;
			while (true)
			{
				num2 ^= 0x5D;
				while (true)
				{
					IL_003a:
					int num3 = af.d(104);
					while (true)
					{
						switch (num3 ^ 0x68)
						{
						case -98:
							break;
						default:
							goto IL_003a;
						case -100:
							goto IL_0044;
						case -99:
							goto IL_0051;
						}
						break;
						IL_0051:
						switch (num2)
						{
						case 95:
							break;
						default:
							goto IL_0066;
						case 93:
							goto IL_006d;
						case 94:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case -94:
							goto IL_00aa;
						case -93:
							goto IL_00ba;
						case -92:
							goto IL_00d5;
						case -91:
							goto IL_00e4;
						case -90:
							goto IL_00f4;
						case -89:
							goto IL_0104;
						case -88:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 3;
						break;
						IL_0104:
						stateMachine.progress = progress;
						num = -2;
						goto IL_0012;
						IL_00f4:
						stateMachine._003C_003E1__state = -1;
						num = -5;
						goto IL_0012;
						IL_00e4:
						stateMachine.Attempts = Attempts;
						num = -4;
						goto IL_0012;
						IL_00d5:
						stateMachine.initMode = initMode;
						num = -1;
						goto IL_0012;
						IL_00ba:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = al.ab(66);
						goto IL_0012;
						IL_00aa:
						stateMachine._003C_003E4__this = this;
						num = -3;
						goto IL_0012;
						IL_0044:
						num2 = af.c(59);
						num3 = -10;
						continue;
						IL_0066:
						num3 = -12;
						continue;
						IL_0012:
						num ^= 0x58;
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

	[BabelRename]
	private async Task<bool> b(string InitString, InitModes initMode = InitModes.Default, bool Decode = true)
	{
		await DebugWrite("\r\nInitializeCustomInitString(initMode=" + initMode.ToString() + ")\r\n");
		bool initSuccess = false;
		try
		{
			if (InitString.IndexOf("ATE0", StringComparison.OrdinalIgnoreCase) < 0)
			{
				InitString += "\nATE0";
			}
			if (InitString.IndexOf("ATH1", StringComparison.OrdinalIgnoreCase) < 0)
			{
				InitString += "\nATH1";
			}
			if (InitString.IndexOf("ATH1", StringComparison.OrdinalIgnoreCase) < 0)
			{
				InitString += "\nATS0";
			}
			string[] StringArray = InitString.Split(new string[4] { "\n", "\r", "\\n", ";" }, StringSplitOptions.RemoveEmptyEntries);
			for (int num = 0; num < StringArray.Length; num++)
			{
				StringArray[num] = StringArray[num].Trim().Replace("\r", "").ToUpperInvariant();
			}
			if (initMode == InitModes.RestoreConnection)
			{
				await SendATZ();
			}
			await SendString("ATE0");
			await Task.Delay(300);
			await ReadData();
			await SendString("ATE0");
			await Task.Delay(300);
			await ReadData();
			STCommandsStupported = await CheckIsSTCommandsSupported();
			VTCommandsStupported = await CheckIsVTCommandsSupported();
			string[] array = StringArray;
			foreach (string s2 in array)
			{
				if (s2.StartsWith("DELAY"))
				{
					string text = s2.Substring(5);
					int result = 0;
					if (int.TryParse(text, out result))
					{
						await Task.Delay(result);
					}
				}
				else if (s2.StartsWith("WAIT"))
				{
					string text2 = s2.Substring(4);
					int result2 = 0;
					if (int.TryParse(text2, out result2))
					{
						await Task.Delay(result2);
					}
				}
				else
				{
					await SendString(s2);
					bool flag = !s2.StartsWith("AT") || ((s2.Contains("ATFI") || s2.Contains("ATSI")) ? true : false);
					string reply = ((!flag) ? (await ReadData()) : (await ReadData(15000)));
					CheckReplyForBadELM(s2, reply);
				}
			}
			if (!Decode)
			{
				return true;
			}
			bool DecodeResult = false;
			for (int num2 = 0; num2 < 2; num2++)
			{
				OBDRequest cmd = null;
				if (string.IsNullOrEmpty(SharedSettings.Current.DetectECUConnectionPID))
				{
					cmd = GetDefaultPidRequest();
				}
				else
				{
					cmd = new OBDRequest(SharedSettings.Current.DetectECUConnectionPID, Repeat: false);
				}
				string s2 = "";
				for (int num3 = 0; num3 < 2; num3++)
				{
					await SendRequest(cmd);
					s2 = await ReadData(15000, async () =>
					{
						LongResponsesSafeMode = true;
						await DebugWrite("\r\n[InitializeCustomInitString:LengthTooBigHandler]\r\n");
					});
				}
				if (initMode == InitModes.Default)
				{
					try
					{
						int num4 = OBDResponseAnalyzer.GetProtocolNumberFromInitString(InitString);
						if (num4 <= 0 || num4 >= 10)
						{
							num4 = await GetCurrentProtocolNumber();
						}
						if (num4 >= 1 && num4 <= 10)
						{
							CurrentProtocolNumber = num4;
							CurrentELMFormat = OBDResponseAnalyzer.GetELMFormatFromProtocolNumber(num4);
						}
						else
						{
							CurrentELMFormat = OBDResponseAnalyzer.AnalyzeResponse(cmd.Command, s2);
							switch (CurrentELMFormat)
							{
							case ELMFormat.CAN11bit:
								CurrentProtocolNumber = 6;
								break;
							case ELMFormat.CAN29bit:
								CurrentProtocolNumber = 7;
								break;
							case ELMFormat.KWP:
								CurrentProtocolNumber = 4;
								break;
							}
						}
						ParseECUHeaders(cmd.Command, s2);
						List<PID> pids = (from pID in CurrentCarData.LiveDataPIDs.Concat(CustomPIDViewModel.CurrentProfile.PidCollection).Concat(CustomPIDViewModel.CurrentCustom.PidCollection)
							where pID.Command == cmd.Command
							select pID).ToList();
						if (SharedSettings.Current.CheckOnlyPositiveResponseMarker && s2 != null)
						{
							string responseMarkerFromCommand = OBDRequest.GetResponseMarkerFromCommand(cmd.Command);
							if (FilterHexAndNewLineOnly(s2).Contains(responseMarkerFromCommand))
							{
								DecodeResult = true;
							}
						}
						else
						{
							DecodeResult = await DecodeData(s2, new OBDRequest(cmd.Command, Repeat: false, pids));
						}
						if (DecodeResult)
						{
							if (s2 != null && s2.Count((char c2) => c2 == ' ') >= 1)
							{
								ELMStatus.ELMSupportsATS0 = false;
							}
							break;
						}
					}
					catch (Exception)
					{
					}
				}
				else
				{
					DecodeResult = await DecodeData(s2, cmd);
				}
			}
			if (DecodeResult)
			{
				await SetSTNLevelCANTransmitSegmentation(SharedSettings.Current.CANRequestSegmentationSTNLevel);
				await SetSTNLevelCANReceiveSegmentation(SharedSettings.Current.CANResponseSegmentationSTNLevel);
				initSuccess = true;
			}
		}
		catch (Exception ex2)
		{
			throw ex2;
		}
		return initSuccess;
	}

	private async ValueTask SetSTNLevelCANTransmitSegmentation(bool value)
	{
		if (STCommandsStupported && SharedSettings.Current.CANRequestSegmentationSTNLevel)
		{
			if (!value)
			{
				await SendString("STCSEGT0");
			}
			else
			{
				await SendString("STCSEGT1");
			}
			string text = await ReadData();
			if (text != null && text.Contains("OK"))
			{
				ELMStatus.SetSTNTransmitSegmentation(value);
			}
			else
			{
				SharedSettings.Current.CANRequestSegmentationSTNLevel = false;
			}
		}
	}

	private async ValueTask SetSTNLevelCANReceiveSegmentation(bool value)
	{
		if (STCommandsStupported && SharedSettings.Current.CANResponseSegmentationSTNLevel)
		{
			if (!value)
			{
				await SendString("STCSEGR0");
			}
			else
			{
				await SendString("STCSEGR1");
			}
			string text = await ReadData();
			if (text != null && text.Contains("OK"))
			{
				ELMStatus.SetSTNReceiveSegmentation(value);
			}
			else
			{
				SharedSettings.Current.CANResponseSegmentationSTNLevel = false;
			}
		}
	}

	private void CheckReplyForBadELM(string cmd, string reply)
	{
		if (cmd.StartsWith("AT", StringComparison.OrdinalIgnoreCase))
		{
			if (reply.Contains("?"))
			{
				BadELM = true;
				ELMStatus.ReportATCommandNotSupported(cmd);
			}
			else if (cmd.StartsWith("ATSP") && reply.Contains("not"))
			{
				BadELM = true;
				ELMStatus.ReportATCommandNotSupported(cmd);
			}
			else if (cmd.StartsWith("ATIB") && reply.Contains("KBAUD"))
			{
				BadELM = true;
				ELMStatus.ReportATCommandNotSupported(cmd);
			}
			else if (!reply.EndsWith("\r\r>"))
			{
				BadELM = true;
				ELMStatus.ReportATCommandNotSupported(cmd);
			}
		}
	}

	private async Task<string> SendInitCommand(string command, int customReadTimeout_ms = -1)
	{
		if (string.IsNullOrEmpty(command))
		{
			return "";
		}
		command = command.ToUpperInvariant();
		if (command.StartsWith("DELAY"))
		{
			string text = command.Substring(5);
			int result = 0;
			if (int.TryParse(text, out result))
			{
				await Task.Delay(result);
			}
			return "";
		}
		if (command.StartsWith("WAIT"))
		{
			string text2 = command.Substring(4);
			int result2 = 0;
			if (int.TryParse(text2, out result2))
			{
				await Task.Delay(result2);
			}
			return "";
		}
		await SendString(command);
		string text3 = ((customReadTimeout_ms <= 0) ? (await ReadData()) : (await ReadData(customReadTimeout_ms)));
		if (text3 != null && text3.Contains("STOPPED"))
		{
			await SendString(command);
			await Task.Delay(200);
			text3 = ((customReadTimeout_ms <= 0) ? (await ReadData()) : (await ReadData(customReadTimeout_ms)));
		}
		CheckReplyForBadELM(command, text3);
		return text3;
	}

	[BabelRename]
	private async Task<bool> c(int ProtocolNumber, InitModes initMode = InitModes.Default, bool useATST96 = false, bool Decode = true, int sendConnectCmdAttempts = 3)
	{
		await DebugWrite("\r\n\nInitializeDefaultInitString(ProtocolNumber=" + ProtocolNumber + ",initMode=" + initMode.ToString() + ",useATST96=" + useATST96 + ")\r\n");
		bool initSuccess = false;
		string reply = string.Empty;
		string[] default_init = new string[4] { "ATD", "ATD0", "ATE0", "ATH1" };
		string[] post_init = new string[6]
		{
			"ATE0",
			"ATH1",
			"ATM0",
			"ATS0",
			"ATAT" + SharedSettings.Current.AdaptiveTimings.ToString(CultureInfo.InvariantCulture),
			"ATAL"
		};
		string[] nc2_init = new string[17]
		{
			"ATD",
			"ATD0",
			"ATE0",
			"ATH1",
			"ATM0",
			"ATS0",
			"ATAT" + SharedSettings.Current.AdaptiveTimings.ToString(CultureInfo.InvariantCulture),
			"ATSP5",
			"ATAL",
			"ATIB10",
			"ATSH8110FC",
			"ATST20",
			"ATSW05",
			"2212010401",
			"221201",
			"ATSW05",
			"ATWM221201"
		};
		try
		{
			if (ProtocolNumber == 11)
			{
				await SendInitCommandsNissanConsult2(initMode, nc2_init);
			}
			else
			{
				if (initMode == InitModes.Default)
				{
					bool nissanProtocolEnabled = false;
					if (ProtocolNumber == 43 || ProtocolNumber == 46)
					{
						nissanProtocolEnabled = true;
					}
					CurrentCarData.AddOrRemoveNissanConsultPIDsV2(nissanProtocolEnabled);
				}
				if (initMode == InitModes.RestoreConnection)
				{
					await SendATZ();
				}
				await SendString("ATE0");
				await Task.Delay(300);
				await ReadData();
				await SendString("ATE0");
				await Task.Delay(300);
				await ReadData();
				STCommandsStupported = await CheckIsSTCommandsSupported();
				VTCommandsStupported = await CheckIsVTCommandsSupported();
				string[] array = default_init;
				foreach (string command in array)
				{
					await SendInitCommand(command);
				}
				if (ProtocolNumber < 11)
				{
					await SendString("ATSP" + ProtocolNumber.ToString("X1", CultureInfo.InvariantCulture));
					reply = await ReadData();
					string.IsNullOrEmpty(reply);
					CheckReplyForBadELM("ATSP", reply);
				}
				if (ProtocolNumber > 11)
				{
					List<string> additionalInit = GetAdditionalInit(ProtocolNumber);
					foreach (string item in additionalInit)
					{
						await SendInitCommand(item);
					}
				}
				array = post_init;
				foreach (string command2 in array)
				{
					await SendInitCommand(command2);
				}
				await SetSTNLevelCANReceiveSegmentation(SharedSettings.Current.CANResponseSegmentationSTNLevel);
				await SetSTNLevelCANTransmitSegmentation(SharedSettings.Current.CANRequestSegmentationSTNLevel);
			}
			if (!Decode)
			{
				return true;
			}
			bool DecodeResult = false;
			string atst = "64";
			if (useATST96)
			{
				atst = "96";
			}
			else
			{
				atst = SharedSettings.Current.GetATST();
			}
			for (int num = 0; num < 2; num++)
			{
				if (atst != "")
				{
					await SendString("ATST" + atst);
					await ReadData();
				}
				string cmd = ((ProtocolNumber != 11 && ProtocolNumber != 43) ? (SharedSettings.Current.Mode01Prefix + "00") : "221201");
				int timeout = (((ProtocolNumber < 6 || ProtocolNumber > 9) && ProtocolNumber != 43) ? 15 : 10);
				if (initMode == InitModes.Default)
				{
					for (int num2 = 0; num2 < sendConnectCmdAttempts; num2++)
					{
						bool atstChangedBecauseOfLengthTooBigHandler = false;
						Action lengthTooBigHandler = () =>
						{
							LongResponsesSafeMode = true;
							int result = 72;
							if (int.TryParse(atst, NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat, out result))
							{
								switch (result)
								{
								case 255:
									atst = "96";
									break;
								case 150:
									atst = "32";
									break;
								case 100:
									atst = "16";
									break;
								case 22:
								case 50:
									atst = "08";
									break;
								}
								atstChangedBecauseOfLengthTooBigHandler = true;
							}
						};
						await SendString(cmd);
						string cmd_reply = await ReadData(timeout * 1000, lengthTooBigHandler);
						await DebugWrite("\r\n[cmd_reply=] " + (cmd_reply ?? "null") + "\r\n");
						if (atstChangedBecauseOfLengthTooBigHandler)
						{
							await SendString("ATST" + atst);
							await ReadData();
							await SendString("ATST" + atst);
							await ReadData();
							switch (atst)
							{
							case "08":
								SharedSettings.Current.ATSTIdx = 2;
								break;
							case "16":
								SharedSettings.Current.ATSTIdx = 3;
								break;
							case "32":
								SharedSettings.Current.ATSTIdx = 4;
								break;
							case "48":
								SharedSettings.Current.ATSTIdx = 5;
								break;
							case "64":
								SharedSettings.Current.ATSTIdx = 6;
								break;
							case "96":
								SharedSettings.Current.ATSTIdx = 7;
								break;
							}
						}
						if (cmd_reply != null)
						{
							cmd_reply = cmd_reply.Replace("SEARCHING", "").Replace("UNABLE TO CONNECT", "").Replace("CAN ERROR", "");
						}
						try
						{
							int _protocol = ProtocolNumber;
							if ((ProtocolNumber == 6 || ProtocolNumber == 7) && cmd_reply != null && SharedSettings.Current.OBDonUDS != OBDonUDSModes.Disable && (cmd_reply.Contains("NO DATA") || SharedSettings.Current.OBDonUDS == OBDonUDSModes.PreferOBDonUDS))
							{
								string data = "22F810";
								await SendString(data);
								await ReadData(timeout * 1000, lengthTooBigHandler);
								string wwh_cmd = "22F400";
								await SendString(wwh_cmd);
								string text = await ReadData(timeout * 1000, lengthTooBigHandler);
								if (text != null && !text.Contains("NO DATA") && text.Contains("62") && text.Contains("F4") && text.Contains("00"))
								{
									SharedSettings.Current.Mode01Prefix = "22F4";
									CurrentCarData.CreateEmptyPIDS();
									cmd = wwh_cmd;
									cmd_reply = text;
								}
							}
							if (_protocol == 0)
							{
								_protocol = await GetCurrentProtocolNumber();
								await DebugWrite($"\r\nProtocolFromATDPN={_protocol}\r\n");
							}
							if ((_protocol >= 1 && _protocol <= 11) || _protocol == 43)
							{
								CurrentProtocolNumber = _protocol;
								CurrentELMFormat = OBDResponseAnalyzer.GetELMFormatFromProtocolNumber(_protocol);
							}
							else
							{
								CurrentELMFormat = OBDResponseAnalyzer.AnalyzeResponse(cmd, cmd_reply);
								switch (CurrentELMFormat)
								{
								case ELMFormat.CAN11bit:
									CurrentProtocolNumber = 6;
									break;
								case ELMFormat.CAN29bit:
									CurrentProtocolNumber = 7;
									break;
								case ELMFormat.KWP:
									CurrentProtocolNumber = 4;
									break;
								}
							}
							if (CurrentELMFormat == ELMFormat.CAN11bit && (SharedSettings.Current.SelectedBrand == "Toyota" || SharedSettings.Current.SelectedBrand == "Lexus") && cmd == "0100" && cmd_reply != null && !cmd_reply.Contains("4100") && cmd_reply.Contains("7E8037F0111"))
							{
								SharedSettings.Current.ProfileUpdateAlias = "ad685c0700ea4f348b9078befe8d5709";
								new ProfileV2Model().GetProfileForUpdate("ad685c0700ea4f348b9078befe8d5709").Apply(SharedSettings.Current.SelectedBrand, forceReplaceDashboard: false);
								CurrentCarData.CreateEmptyPIDS();
								return await b(SharedSettings.Current.CustomInitString, initMode, Decode);
							}
							ParseECUHeaders(cmd, cmd_reply);
							if (SharedSettings.Current.CheckOnlyPositiveResponseMarker)
							{
								if (cmd_reply != null)
								{
									string responseMarkerFromCommand = OBDRequest.GetResponseMarkerFromCommand(cmd);
									if (cmd_reply.Replace(" ", "").Contains(responseMarkerFromCommand))
									{
										DecodeResult = true;
									}
								}
							}
							else
							{
								await DebugWrite("\r\n[Trying to decode:\r\n" + cmd_reply + "\r\nELMFormat=" + CurrentELMFormat.ToString() + "]\r\n");
								DecodeResult = await DecodeData(cmd_reply, new OBDRequest(cmd, Repeat: false));
							}
							await DebugWrite($"\r\n[DecodeResult={DecodeResult}]\r\n");
							if (DecodeResult && cmd_reply != null && cmd_reply.Count((char c2) => c2 == ' ') >= 1)
							{
								ELMStatus.ELMSupportsATS0 = false;
							}
							if (!DecodeResult && CurrentELMFormat == ELMFormat.KWP && _protocol >= 1 && _protocol <= 5 && cmd_reply != null && cmd_reply.Count((char c2) => c2 == '\r') >= 9)
							{
								string[] array2 = cmd_reply.Split(line_splitter, StringSplitOptions.RemoveEmptyEntries);
								if (array2.Count((string line) => line.Length == 2) >= 9)
								{
									int num3 = Array.FindIndex(array2, (string text2) => text2.Length == 2);
									StringBuilder stringBuilder = new StringBuilder(12);
									for (int num4 = num3; num4 < array2.Length; num4++)
									{
										if (array2[num4].Length == 2)
										{
											stringBuilder.Append(array2[num4]);
										}
									}
									string reply2 = stringBuilder.ToString();
									ParseECUHeaders(cmd, reply2);
									SharedSettings.Current.KWPConcatResponseLines = true;
									DecodeResult = await DecodeData(cmd_reply, new OBDRequest(cmd, Repeat: false));
								}
							}
						}
						catch (Exception ex)
						{
							await DebugWrite(Encoding.UTF8.GetBytes($"\r\nInit decode attempt #{num2} failed! Command: {cmd}, cmd_reply:\r\n {cmd_reply} \r\nException:\r\n {ex.ToString()} \r\n"));
						}
						if (DecodeResult)
						{
							break;
						}
					}
					if (DecodeResult)
					{
						break;
					}
				}
				else
				{
					OBDRequest request = new OBDRequest(cmd, GetDefaultHeader(), "", "", Repeat: false);
					await SendRequest(request);
					reply = await ReadData(15000, async () =>
					{
						LongResponsesSafeMode = true;
						await DebugWrite($"\r\n[LengthTooBig On InitializeDefaultInitString with initMode={initMode}]\r\n");
					});
					DecodeResult = await DecodeData(reply, request);
				}
			}
			if (DecodeResult)
			{
				initSuccess = true;
				SharedSettings.Current.LastSuccessfulProtocol = ProtocolNumber;
			}
		}
		catch (Exception ex2)
		{
			await DebugWrite(Encoding.UTF8.GetBytes("\r\nInit error!\r\nData:\r\n" + reply + "\r\nException:\r\n" + ex2.ToString() + "\r\n"));
			throw ex2;
		}
		return initSuccess;
	}

	private async Task SendInitCommandsNissanConsult2(InitModes initMode, string[] nc2_init)
	{
		if (initMode == InitModes.Default)
		{
			CurrentCarData.AddOrRemoveNissanConsultPIDsV2(NissanProtocolEnabled: true);
		}
		if (initMode == InitModes.RestoreConnection)
		{
			await SendATZ();
		}
		foreach (string cmd in nc2_init)
		{
			if (cmd == "2212010401")
			{
				string text = await SendInitCommand(cmd, 10000);
				if (text != null && text.Contains("BUS INIT: ERROR"))
				{
					await SendInitCommand(cmd, 10000);
				}
			}
			else
			{
				await SendInitCommand(cmd);
			}
		}
	}

	private async Task<string> SendATZ()
	{
		bool flag = false;
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth && SharedSettings.Current.BTDeviceName != null && SharedSettings.Current.BTDeviceName.Contains("Vlink", StringComparison.InvariantCultureIgnoreCase))
		{
			flag = true;
		}
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && SharedSettings.Current.BTLEDeviceName != null && SharedSettings.Current.BTLEDeviceName.Contains("Vlink", StringComparison.InvariantCultureIgnoreCase))
		{
			flag = true;
		}
		bool flag2 = false;
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth && SharedSettings.Current.BTDeviceName != null && SharedSettings.Current.BTDeviceName.Contains("obdlink", StringComparison.InvariantCultureIgnoreCase))
		{
			flag2 = true;
		}
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && SharedSettings.Current.BTLEDeviceName != null && SharedSettings.Current.BTLEDeviceName.Contains("obdlink", StringComparison.InvariantCultureIgnoreCase))
		{
			flag2 = true;
		}
		if (!SharedSettings.Current.SendATZATE || SharedSettings.Current.ConnectionType == ConnectionTypes.USB || flag || flag2)
		{
			await SendString("ATZ");
			ELMStatus.Reset();
		}
		else
		{
			await SendString("ATZ\rATE0\r\r\r\r\r\r\r\r\r\r");
			ELMStatus.Reset();
			ELMStatus.UpdateStatusFromCommand("ATE0");
		}
		if (!SharedSettings.Current.NoDelayELM327Init)
		{
			await Task.Delay(400);
		}
		string reply = await ReadData(6000);
		if (SharedSettings.Current.ShowExperimental)
		{
			try
			{
				byte[] discardBuffer = await Connection.ReadBytesAsync();
				if (discardBuffer != null && discardBuffer.Length != 0)
				{
					await DebugWrite("[DiscardBuffer=" + BitHelpers.ByteArrayToHexString(discardBuffer) + "]");
					await DebugWrite(discardBuffer);
				}
			}
			catch (Exception)
			{
			}
		}
		return reply;
	}

	private static List<string> GetAdditionalInit(int ProtocolNumber)
	{
		List<string> list = new List<string>(8);
		switch (ProtocolNumber)
		{
		case 12:
			list.Add("ATSP5");
			list.Add("ATIB96");
			break;
		case 13:
			list.Add("ATSP5");
			list.Add("ATIB48");
			break;
		case 14:
			list.Add("ATSP5");
			list.Add("ATIB48");
			list.Add("ATIIA7A");
			break;
		case 15:
			list.Add("ATSP5");
			list.Add("ATIB48");
			list.Add("ATIIA13");
			break;
		case 16:
			list.Add("ATSP5");
			list.Add("ATIB48");
			list.Add("ATIIA33");
			break;
		case 17:
			list.Add("ATSP4");
			list.Add("ATIB96");
			break;
		case 18:
			list.Add("ATSP4");
			list.Add("ATIB48");
			break;
		case 19:
			list.Add("ATSP4");
			list.Add("ATIB48");
			list.Add("ATIIA7A");
			break;
		case 20:
			list.Add("ATSP4");
			list.Add("ATIB48");
			list.Add("ATIIA13");
			break;
		case 21:
			list.Add("ATSP4");
			list.Add("ATIB48");
			list.Add("ATIIA33");
			break;
		case 22:
			list.Add("ATSP3");
			list.Add("ATIB96");
			break;
		case 23:
			list.Add("ATSP3");
			list.Add("ATIB48");
			break;
		case 24:
			list.Add("ATSP3");
			list.Add("ATIB48");
			list.Add("ATIIA7A");
			break;
		case 25:
			list.Add("ATSP3");
			list.Add("ATIB48");
			list.Add("ATIIA13");
			break;
		case 26:
			list.Add("ATSP3");
			list.Add("ATIB48");
			list.Add("ATIIA33");
			break;
		case 27:
			list.Add("ATSP5");
			list.Add("ATSH8013F1");
			list.Add("ATIB10");
			list.Add("ATIIA13");
			break;
		case 28:
			list.Add("ATSP5");
			list.Add("ATSH8013F0");
			list.Add("ATIB96");
			list.Add("ATIIA13");
			break;
		case 29:
			list.Add("ATSP5");
			list.Add("ATSH8213F0");
			list.Add("ATIB96");
			list.Add("ATIIA13");
			break;
		case 30:
			list.Add("ATSP5");
			list.Add("ATSH8013FC");
			list.Add("ATIB10");
			list.Add("ATIIA10");
			break;
		case 31:
			list.Add("ATSP5");
			list.Add("ATSH8013FC");
			list.Add("ATIB96");
			list.Add("ATIIA10");
			break;
		case 32:
			list.Add("ATSP4");
			list.Add("ATSH8013F1");
			list.Add("ATIB10");
			list.Add("ATIIA13");
			break;
		case 33:
			list.Add("ATSP4");
			list.Add("ATSH8013F0");
			list.Add("ATIB96");
			list.Add("ATIIA13");
			break;
		case 34:
			list.Add("ATSP4");
			list.Add("ATSH8213F0");
			list.Add("ATIB96");
			list.Add("ATIIA13");
			break;
		case 35:
			list.Add("ATSP4");
			list.Add("ATSH8013FC");
			list.Add("ATIB10");
			list.Add("ATIIA13");
			break;
		case 36:
			list.Add("ATSP4");
			list.Add("ATSH8013F1");
			list.Add("ATIB96");
			list.Add("ATIIA13");
			break;
		case 37:
			list.Add("ATSP4");
			list.Add("ATSH8113F1");
			list.Add("ATIB96");
			list.Add("ATIIA13");
			break;
		case 38:
			list.Add("ATSP5");
			list.Add("ATSH8110FC");
			list.Add("ATIB10");
			list.Add("ATIIA10");
			break;
		case 39:
			list.Add("ATSP4");
			list.Add("ATSH8013F1");
			list.Add("ATIB10");
			list.Add("ATIIA13");
			break;
		case 40:
			list.Add("ATSP5");
			list.Add("ATSH8113F1");
			list.Add("ATIB96");
			list.Add("ATIIA13");
			break;
		case 41:
			list.Add("ATSP5");
			list.Add("ATSH8213F1");
			list.Add("ATIB96");
			list.Add("ATIIA13");
			break;
		case 42:
			list.Add("ATSP3");
			list.Add("ATSH686AF1");
			list.Add("ATIB10");
			list.Add("ATIIA33");
			break;
		case 43:
			list.Add("ATSP6");
			list.Add("ATSH7E0");
			list.Add("10C0");
			break;
		case 44:
			list.Add("ATSP5");
			list.Add("ATSH8110F1");
			list.Add("ATIB10");
			list.Add("ATST20");
			break;
		case 45:
			list.Add("ATSP6");
			list.Add("ATFCSH7E0");
			list.Add("ATFCSD30000000");
			list.Add("ATFCSM1");
			break;
		}
		return list;
	}

	public async Task<int> SearchForProtocol(IProgress<string> progress)
	{
		CurrentStatus = OBDDataReaderStatus.ConnectingToECU;
		int[] array = new int[17]
		{
			0, 6, 7, 4, 5, 3, 1, 2, 8, 9,
			10, 11, 37, 33, 43, 44, 45
		};
		int[] array2 = new int[39]
		{
			0, 6, 7, 4, 5, 3, 37, 33, 44, 12,
			13, 14, 15, 16, 17, 18, 19, 20, 21, 22,
			23, 24, 25, 26, 27, 28, 29, 30, 31, 32,
			34, 35, 36, 38, 39, 40, 41, 42, 45
		};
		int[] protocols = array;
		if (SharedSettings.Current.SelectedBrand == "Toyota" || SharedSettings.Current.SelectedBrand == "Lexus")
		{
			protocols = array2;
		}
		for (int num = 1; num < protocols.Length; num++)
		{
			if (DisconnectRequested)
			{
				return 0;
			}
			string format = Translate.GetString("main_ECUinitProgressStage2") + "\n[" + num + "/" + protocols.Length + "]";
			string arg = StaticLists.Protocols[protocols[num]];
			format = string.Format(format, arg);
			progress?.Report(format);
			bool result = false;
			int attempts = 0;
			while (attempts < 3)
			{
				if (DisconnectRequested)
				{
					return 0;
				}
				attempts++;
				try
				{
					result = await c(protocols[num], InitModes.Default, useATST96: true, Decode: true, 2);
				}
				catch (Exception ex)
				{
					_ = ex;
					if (!(await Connect()) && attempts == 2)
					{
						return 0;
					}
					goto IL_026c;
				}
				break;
				IL_026c:
				if (DisconnectRequested)
				{
					return 0;
				}
			}
			if (result)
			{
				CurrentStatus = OBDDataReaderStatus.ConnectedToECU;
				SharedSettings.Current.ATSTIdx = 7;
				return protocols[num];
			}
		}
		return 0;
	}

	public static string FilterHexAndNewLineOnly(string input)
	{
		if (input == null)
		{
			return "";
		}
		int num = 0;
		if (input.StartsWith("SEARCHING...", StringComparison.Ordinal))
		{
			num = 12;
		}
		bool flag = false;
		bool flag2 = false;
		for (int num2 = num; num2 < input.Length; num2++)
		{
			char c2 = input[num2];
			if ((c2 < '0' || c2 > '9') && (c2 < 'A' || c2 > 'Z'))
			{
				switch (c2)
				{
				case '\n':
				case '\r':
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
				case 'g':
				case 'h':
				case 'i':
				case 'j':
				case 'k':
				case 'l':
				case 'm':
				case 'n':
				case 'o':
				case 'p':
				case 'q':
				case 'r':
				case 's':
				case 't':
				case 'u':
				case 'v':
				case 'w':
				case 'x':
				case 'y':
				case 'z':
					continue;
				}
				if (num2 == input.Length - 1)
				{
					flag2 = true;
				}
				else
				{
					flag = true;
				}
				break;
			}
		}
		if (flag2)
		{
			return input.Substring(0, input.Length - 1);
		}
		if (flag)
		{
			filterSb.Clear();
			foreach (char c3 in input)
			{
				if ((c3 < '0' || c3 > '9') && (c3 < 'A' || c3 > 'Z'))
				{
					switch (c3)
					{
					case '\n':
					case '\r':
					case 'a':
					case 'b':
					case 'c':
					case 'd':
					case 'e':
					case 'f':
					case 'g':
					case 'h':
					case 'i':
					case 'j':
					case 'k':
					case 'l':
					case 'm':
					case 'n':
					case 'o':
					case 'p':
					case 'q':
					case 'r':
					case 's':
					case 't':
					case 'u':
					case 'v':
					case 'w':
					case 'x':
					case 'y':
					case 'z':
						break;
					default:
						continue;
					}
				}
				filterSb.Append(c3);
			}
			return filterSb.ToString();
		}
		return input;
	}

	public static ReadOnlySpan<char> FilterHexAndNewLineOnlyAsSpan(string input)
	{
		if (input == null)
		{
			return ReadOnlySpan<char>.Empty;
		}
		int num = 0;
		if (input.StartsWith("SEARCHING...", StringComparison.Ordinal))
		{
			num = 12;
		}
		bool flag = false;
		bool flag2 = false;
		for (int num2 = num; num2 < input.Length; num2++)
		{
			char c2 = input[num2];
			if ((c2 < '0' || c2 > '9') && (c2 < 'A' || c2 > 'Z'))
			{
				switch (c2)
				{
				case '\n':
				case '\r':
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
				case 'g':
				case 'h':
				case 'i':
				case 'j':
				case 'k':
				case 'l':
				case 'm':
				case 'n':
				case 'o':
				case 'p':
				case 'q':
				case 'r':
				case 's':
				case 't':
				case 'u':
				case 'v':
				case 'w':
				case 'x':
				case 'y':
				case 'z':
					continue;
				}
				if (num2 == input.Length - 1)
				{
					flag2 = true;
				}
				else
				{
					flag = true;
				}
				break;
			}
		}
		if (flag2)
		{
			return input.AsSpan(0, input.Length - 1);
		}
		if (flag)
		{
			filterSb.Clear();
			foreach (char c3 in input)
			{
				if ((c3 < '0' || c3 > '9') && (c3 < 'A' || c3 > 'Z'))
				{
					switch (c3)
					{
					case '\n':
					case '\r':
					case 'a':
					case 'b':
					case 'c':
					case 'd':
					case 'e':
					case 'f':
					case 'g':
					case 'h':
					case 'i':
					case 'j':
					case 'k':
					case 'l':
					case 'm':
					case 'n':
					case 'o':
					case 'p':
					case 'q':
					case 'r':
					case 's':
					case 't':
					case 'u':
					case 'v':
					case 'w':
					case 'x':
					case 'y':
					case 'z':
						break;
					default:
						continue;
					}
				}
				filterSb.Append(c3);
			}
			return filterSb.ToString();
		}
		return input;
	}

	private void ParseECUHeaders(string cmd, string reply0100)
	{
		reply0100 = FilterHexAndNewLineOnly(reply0100);
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			_ECUHeaders.Clear();
		});
		string reply_marker = OBDRequest.GetResponseMarkerFromCommand(cmd);
		string[] array = (from text4 in reply0100.Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
			select text4.Trim() into text4
			where text4.Length > 3 && text4.Contains(reply_marker)
			select text4).ToArray();
		if (array.Length == 0)
		{
			return;
		}
		List<string> tHeaders = new List<string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				int num2 = text.IndexOf(reply_marker);
				string text2 = text.Substring(0, num2);
				switch (CurrentELMFormat)
				{
				case ELMFormat.CAN11bit:
				{
					string text3 = text2.Substring(0, 3);
					text.Substring(num2);
					if (text.Length % 2 == 0 && text[1] == '7')
					{
						text3 = text2.Substring(1, 3);
					}
					text2 = text3;
					break;
				}
				case ELMFormat.CAN29bit:
					text2 = ((num2 != 10 && num2 != 12 && (!ELMStatus.STNReceiveSegmentation || num2 != 8) && num2 != 10) ? "" : text2.Substring(6, 2));
					break;
				case ELMFormat.KWP:
					text2 = text2.Substring(4, 2);
					break;
				case ELMFormat.Unknown:
					ParseECUHeadersOld(cmd, reply0100);
					break;
				}
				if (!string.IsNullOrEmpty(text2))
				{
					tHeaders.Add(text2);
				}
			}
			catch (Exception)
			{
			}
		}
		if (tHeaders.Any((string text4) => text4.Length == 3) && tHeaders.Any((string text4) => text4.Length != 3))
		{
			tHeaders.RemoveAll((string text4) => text4.Length != 3);
		}
		tHeaders.Sort();
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			foreach (string item in tHeaders)
			{
				_ECUHeaders.Add(new ECUHeader(item));
			}
		});
		SelectedECU = 0;
	}

	public void ParseECUHeadersOld(string cmd, string reply0100)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			_ECUHeaders.Clear();
		});
		string reply_marker = OBDRequest.GetResponseMarkerFromCommand(cmd);
		string[] array = (from text4 in reply0100.Replace(" ", string.Empty).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
			select text4.Trim() into text4
			where text4.Contains(reply_marker)
			select text4).ToArray();
		List<string> tHeaders = new List<string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			int num2 = text.IndexOf(reply_marker);
			if (num2 > 0)
			{
				string text2 = text.Substring(0, num2);
				switch (text2.Length)
				{
				case 5:
					text2 = text2.Substring(0, 3);
					break;
				case 10:
				{
					int num3 = BitHelpers.ConvertHexToInt(text2.Substring(text2.Length - 2));
					string text3 = text.Substring(num2);
					text2 = ((num3 != text3.Length / 2) ? text2.Substring(text2.Length - 2) : text2.Substring(text2.Length - 4, 2));
					break;
				}
				default:
					text2 = text2.Substring(text2.Length - 2);
					break;
				}
				tHeaders.Add(text2);
			}
		}
		tHeaders.Sort();
		if (tHeaders.Any((string text4) => text4.Length == 3) && tHeaders.Any((string text4) => text4.Length != 3))
		{
			tHeaders.RemoveAll((string text4) => text4.Length != 3);
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			foreach (string item in tHeaders)
			{
				_ECUHeaders.Add(new ECUHeader(item));
			}
		});
		SelectedECU = 0;
	}

	public async Task Stop(string message)
	{
		await DebugWrite("\nStop(" + message + ")\n");
		SetRunning(val: false, "From Stop #3640");
		try
		{
			await WaitForCommandQueue().TimeoutAfter(TimeSpan.FromSeconds(2L));
		}
		catch (Exception)
		{
		}
		await DebugWrite("\nStopped\n");
	}

	private async Task OnDisconnectDetected(DisconnectReason reason)
	{
		DriveCycleRecorderV2.Instance.SaveCurrentSync();
		await DebugWrite("\r\nOnDisconnectDetected, reason" + reason.ToString() + " " + DateTimeNowHelper.NowSafe.ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture) + "\r\n");
		if (reason == DisconnectReason.UserRequested)
		{
			await Disconnect("OnDisconnectDetected-UserRequested#1");
			return;
		}
		if (LastUsedConnectionType == ConnectionTypes.WiFi && CommandsCounter == 1 && SharedSettings.Current.AndroidWiFiMode == AndroidWiFiConnectionModes.Auto)
		{
			DroidWiFiV2Failed = !DroidWiFiV2Failed;
		}
		OBDRequest[] old_queue = CommandQueue.ToArray();
		DataRecorderV2 old_recorder = App.OBDReader.CurrentCarData.Recorder;
		if (old_recorder != null)
		{
			App.OBDReader.StatusChanged -= DataRecorderV2.StopRecording;
			old_recorder.Save();
		}
		_003C_003Ec__DisplayClass198_0 CS_0024_003C_003E8__locals2;
		while (!DisconnectRequested)
		{
			if (SharedSettings.Current.StopConnectionAttemptsAfterFailsMinutes > 0 && (stopwatch.Elapsed - new TimeSpan(lastTimeConnected)).TotalMinutes > (double)SharedSettings.Current.StopConnectionAttemptsAfterFailsMinutes)
			{
				Disconnect("StopConnectionAttemptsAfterFailsMinutes");
				if (OperatingSystem.IsAndroid())
				{
					PlatformHelper.DroidService?.AndroidHelper_StopService();
				}
				MainThreadHelper.InvokeOnMainThread(async () =>
				{
					PlatformHelper.CommonService.LetScreenOff();
					try
					{
						await SafeNavigationService.RunAsync(async () =>
						{
							_ = 4;
							try
							{
								bool flag = App.Instance != null && App.Instance.MainPage != null;
								if (flag)
								{
									flag = await (App.GetCurrentPage()?.DisplayAlert("Car Scanner", Translate.GetString("obdreader_DisconnectedBecauseMaxAttempts_Text"), "OK", Translate.GetString("common_Cancel")));
								}
								if (flag)
								{
									if (SimpleMainPage.Instance != null)
									{
										await SimpleMainPage.Instance.StartConnection();
									}
									else
									{
										await CarPlayOBDHelper.StartConnectionLight();
									}
									if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
									{
										if (CS_0024_003C_003E8__locals2 != null && ((Array)(object)CS_0024_003C_003E8__locals2).Length != 0)
										{
											await DebugWrite("\r\n[OnDisconnectDetected: #5958 Replaced queue with old queue]\r\n");
											App.OBDReader.ReplaceQueue((IEnumerable<OBDRequest>)(object)CS_0024_003C_003E8__locals2);
										}
										else
										{
											await DebugWrite("\r\n[OnDisconnectDetected: #5963 old queue is empty, running UpdateRequests]\r\n");
											OBDRequestProducerStatic.UpdateOBDReaderRequests();
										}
									}
								}
							}
							catch (Exception)
							{
							}
						});
					}
					catch (Exception)
					{
					}
				});
				break;
			}
			CurrentStatus = OBDDataReaderStatus.ConnectingToELM;
			if (SharedSettings.Current.DelayBeforeReconnect > 0)
			{
				await Task.Delay(TimeSpan.FromSeconds(SharedSettings.Current.DelayBeforeReconnect));
			}
			else
			{
				await Task.Delay(1000);
			}
			if (DisconnectRequested)
			{
				await Disconnect("OnDisconnectDetected-UserRequested#2");
				break;
			}
			if (Connection != null && Connection.Connected)
			{
				try
				{
					Connection.Disconect();
					await Task.Delay(500);
				}
				catch (Exception)
				{
				}
			}
			if (await App.OBDReader.Connect())
			{
				if (DisconnectRequested)
				{
					await Disconnect("OnDisconnectDetected-UserRequested#2");
					break;
				}
				if (await App.OBDReader.a(3, InitModes.RestoreConnection, new Progress<string>()))
				{
					OBDRequestQueueOptimizer.RefreshOBD2Dictionary();
					if (old_queue != null && old_queue.Length != 0)
					{
						await DebugWrite("\r\n[OnDisconnectDetected: #6027 Replaced queue with old queue]\r\n");
						ReplaceQueue(old_queue);
					}
					else
					{
						await DebugWrite("\r\n[OnDisconnectDetected: #6032 old queue is empty, running UpdateRequests]\r\n");
						OBDRequestProducerStatic.UpdateOBDReaderRequests();
					}
					if (old_recorder != null)
					{
						App.OBDReader.StatusChanged -= DataRecorderV2.StopRecording;
						App.OBDReader.StatusChanged += DataRecorderV2.StopRecording;
						App.OBDReader.CurrentCarData.Recorder = old_recorder;
					}
					if (!Running)
					{
						Start("Start from OnDisconnectRequestedAfterReconnect #4316");
					}
					break;
				}
			}
			if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU && !DisconnectRequested)
			{
				break;
			}
		}
	}

	public async Task<bool> DecodeMode06Data(string data, string cmd)
	{
		_ = cmd.Length;
		bool result = false;
		try
		{
			if (data.Length < 2 || data.Contains("NO DATA") || data.Contains("ELM"))
			{
				return false;
			}
			string header_filter = ECUHeaders[SelectedECU].Id;
			string value = "4" + cmd.Substring(1);
			bool IsCAN = false;
			string[] array;
			if (header_filter.Length == 3)
			{
				array = (from text4 in data.Replace(" ", string.Empty).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
					select text4.Trim() into text4
					where text4.StartsWith(header_filter)
					select text4).ToArray();
				IsCAN = true;
			}
			else
			{
				array = (from text4 in data.Replace(" ", string.Empty).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
					select text4.Trim()).Where((string text4) =>
				{
					int num5 = text4.IndexOf(header_filter);
					if (num5 % 2 != 0)
					{
						num5 = text4.IndexOf(header_filter, num5 + 1);
					}
					if (num5 >= 6 && num5 <= 8 && num5 <= text4.Length - header_filter.Length - 2)
					{
						IsCAN = true;
						return true;
					}
					return (num5 == 4 && num5 <= text4.Length - header_filter.Length - 2) ? true : false;
				}).ToArray();
			}
			if (array.Length == 0)
			{
				result = false;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(array.Length);
				for (int num = 0; num < array.Length; num++)
				{
					string text = PrepareResponseLine(array[num]);
					int num2 = text.IndexOf(header_filter);
					if (num2 != 0 && num2 % 2 != 0)
					{
						num2 = text.IndexOf(header_filter, num2 + 1);
					}
					array[num] = text.Substring(num2 + header_filter.Length);
				}
				array = array.OrderBy((string result2) => result2).ToArray();
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					string text2 = ((num3 != 0) ? "2" : "1");
					if (array[num3].Substring(0, 1) == text2)
					{
						array[num3] = array[num3].Substring(2);
					}
					stringBuilder.Append(array[num3]);
				}
				string text3 = stringBuilder.ToString();
				int num4 = text3.IndexOf(value, StringComparison.Ordinal);
				if (num4 >= 0)
				{
					text3 = ((!cmd.StartsWith("06", StringComparison.Ordinal)) ? text3.Substring(num4 + cmd.Length) : text3.Substring(num4 + 2));
				}
				if (string.IsNullOrEmpty(text3))
				{
					result = false;
				}
				else
				{
					byte[] data2 = BitHelpers.ConvertHexToBytesX(text3);
					if (cmd.StartsWith("06", StringComparison.Ordinal))
					{
						result = ((CurrentMode != OBDModes.Mode06) ? CurrentCarData.DecodeWithoutRequest(cmd, data2, stopwatch.Elapsed, "", header_filter) : CurrentCarData.DecodeMode06(cmd, data2, IsCAN));
					}
				}
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	public async ValueTask<Tuple<bool, byte[]>> DecodeCAN11bitOptimized(string data, OBDMultiRequest request, TimeSpan timeStamp, string override_header = null)
	{
		if (data == null || data == "" || data.Contains("NO DATA"))
		{
			return new Tuple<bool, byte[]>(item1: false, new byte[0]);
		}
		try
		{
			if (ELMStatus.STNReceiveSegmentation && data != null && data.Contains("<DATA ERROR"))
			{
				if (request.CheckLength)
				{
					return new Tuple<bool, byte[]>(item1: false, null);
				}
				data = data[..data.IndexOf("<")];
			}
			data = FilterHexAndNewLineOnly(data);
			string header_filter;
			if (!string.IsNullOrEmpty(ELM327_LastSentHeader))
			{
				header_filter = CAN11bitHelper.GetPossibleResponseHeader(ELM327_LastSentHeader, SharedSettings.Current.SelectedBrand, request);
			}
			else
			{
				header_filter = ECUHeaders[SelectedECU].Id;
			}
			if (override_header != null)
			{
				header_filter = override_header;
			}
			string cmd_response = request.ResponseMarker;
			string[] array = data.Split(line_splitter, StringSplitOptions.RemoveEmptyEntries);
			List<string> list = new List<string>(array.Length);
			bool flag = false;
			int start_searching_response_from_position = 5;
			if (ELMStatus.STNReceiveSegmentation)
			{
				request.CheckLength = false;
				start_searching_response_from_position = 3;
			}
			string[] array2 = array;
			foreach (string text in array2)
			{
				int num2 = text.IndexOf(header_filter, StringComparison.Ordinal);
				if (num2 >= 0 && num2 <= 1)
				{
					list.Add(text);
					if (!flag && text.IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal) >= 0)
					{
						flag = true;
					}
				}
			}
			if (override_header == null && !flag)
			{
				list.Clear();
				List<string> headers = GetHeaders(cmd_response, array, request.ELMFormat);
				if (headers.Count > 0)
				{
					header_filter = headers.FirstOrDefault((string text6) => text6 != header_filter);
					if (header_filter == null)
					{
						return new Tuple<bool, byte[]>(item1: false, null);
					}
					array2 = array;
					foreach (string text2 in array2)
					{
						int num3 = text2.IndexOf(header_filter, StringComparison.Ordinal);
						if (num3 >= 0 && num3 <= 1)
						{
							list.Add(text2);
						}
					}
				}
			}
			string text3 = null;
			string input = null;
			if (list.Count > 0)
			{
				if (list.Count == 1)
				{
					string text4 = list[0];
					int num4 = text4.IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal);
					if (num4 >= 0)
					{
						text3 = text4.Substring(num4);
						input = text4.Substring(num4 - 2, 2);
					}
				}
				else if (list.Count > 1)
				{
					int num5 = Array.FindIndex(list.ToArray(), (string text6) => text6.Length > 5 && text6.IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal) >= 0);
					if (num5 >= 0)
					{
						int num6 = list[num5].IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal);
						if (num6 >= 0)
						{
							StringBuilder stringBuilder = new StringBuilder(list.Count);
							int num7 = 0;
							for (int num8 = num5; num8 < list.Count; num8++)
							{
								string line;
								if (num8 == num5)
								{
									num7++;
									line = list[num8].Substring(num6);
									input = list[num8].Substring(num6 - 3, 3);
								}
								else
								{
									string text5 = list[num8];
									if (text5[num6 - 4] != '2' || text5[num6 - 3] != num7.ToString("X1")[0])
									{
										break;
									}
									line = text5.Substring(num6 - 2);
									num7++;
									if (num7 > 15)
									{
										num7 = 0;
									}
								}
								line = PrepareResponseLine(line);
								stringBuilder.Append(line);
							}
							text3 = stringBuilder.ToString();
						}
					}
				}
				if (text3 != null)
				{
					int num9 = BitHelpers.ConvertHexToInt(input) * 2;
					int num10 = text3.Length;
					if (text3.Length > num9)
					{
						num10 = num9;
					}
					int num11 = 2;
					num10 -= 2;
					if (text3.Length % 2 != 0)
					{
						num10--;
					}
					if (ELMStatus.STNReceiveSegmentation)
					{
						num10 = text3.Length - num11;
					}
					byte[] decoded_bytes = BitHelpers.ConvertHexToBytesX(text3, num11, num10);
					return new Tuple<bool, byte[]>(await DecodeMultiResponseCanData(request, timeStamp, header_filter, decoded_bytes), decoded_bytes);
				}
			}
		}
		catch (Exception)
		{
		}
		return new Tuple<bool, byte[]>(item1: false, null);
	}

	public async ValueTask<Tuple<bool, byte[]>> DecodeCAN11bit(string data, OBDRequest req, TimeSpan timeStamp, string override_header_filter = null)
	{
		if (data == null || data == "" || data.Contains("NO DATA"))
		{
			return new Tuple<bool, byte[]>(item1: false, new byte[0]);
		}
		string command = req.Command;
		try
		{
			if (ELMStatus.STNReceiveSegmentation && data != null && data.Contains("<DATA ERROR"))
			{
				if (req.CheckLength)
				{
					return new Tuple<bool, byte[]>(item1: false, null);
				}
				data = data[..data.IndexOf("<")];
			}
			data = FilterHexAndNewLineOnly(data);
			string text = null;
			string header_filter;
			if (!string.IsNullOrEmpty(ELM327_LastSentHeader) || (req.BeforeCommands != null && req.BeforeCommands.Length != 0))
			{
				header_filter = CAN11bitHelper.GetPossibleResponseHeader(ELM327_LastSentHeader, SharedSettings.Current.SelectedBrand, req);
			}
			else
			{
				header_filter = ECUHeaders[SelectedECU].Id;
			}
			if (override_header_filter != null)
			{
				header_filter = override_header_filter;
			}
			string input = null;
			string cmd_response = req.ResponseMarker;
			if (data.IndexOf(' ') >= 0)
			{
				data = data.Replace(" ", "");
			}
			string[] array = data.Split(line_splitter, StringSplitOptions.RemoveEmptyEntries);
			List<string> list = new List<string>(array.Length);
			bool flag = false;
			int start_searching_response_from_position = 5;
			if (ELMStatus.STNReceiveSegmentation || (command.Length == 6 && command.StartsWith("AA")))
			{
				req.CheckLength = false;
				start_searching_response_from_position = 3;
			}
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				int num2 = text2.IndexOf(header_filter, StringComparison.Ordinal);
				if (num2 >= 0 && num2 <= 1 && !text2.Substring(num2 + 3).StartsWith("037F" + req.Command.Substring(0, 2)))
				{
					list.Add(text2);
					if (!flag && text2.IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal) >= 0)
					{
						flag = true;
					}
				}
			}
			if (!flag && req.ResponseMarker != null && req.ResponseMarker.Length > 2 && SharedSettings.Current.UseServiceResponseForPositiveResponseMarker)
			{
				string text3 = req.ResponseMarker.Substring(0, 2);
				list.Clear();
				array2 = array;
				foreach (string text4 in array2)
				{
					int num3 = text4.IndexOf(header_filter, StringComparison.Ordinal);
					if (num3 >= 0 && num3 <= 1 && !text4.Substring(num3 + 3).StartsWith("037F" + req.Command.Substring(0, 2)))
					{
						list.Add(text4);
						if (!flag && text4.IndexOf(text3, start_searching_response_from_position, StringComparison.Ordinal) >= 0)
						{
							flag = true;
							cmd_response = text3;
						}
					}
				}
			}
			if (override_header_filter == null && !flag)
			{
				list.Clear();
				List<string> headers = GetHeaders(cmd_response, array, req.ELMFormat);
				if (headers.Count > 0)
				{
					header_filter = headers.FirstOrDefault((string text9) => text9 != header_filter);
					if (header_filter == null)
					{
						return new Tuple<bool, byte[]>(item1: false, null);
					}
					array2 = array;
					foreach (string text5 in array2)
					{
						int num4 = text5.IndexOf(header_filter, StringComparison.Ordinal);
						if (num4 >= 0 && num4 <= 1)
						{
							list.Add(text5);
						}
					}
				}
			}
			if (list != null && list.Count > 0)
			{
				if (list.Count == 1)
				{
					string text6 = list[0];
					int num5 = text6.IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal);
					if (num5 >= 0)
					{
						text = text6.Substring(num5);
						input = text6.Substring(num5 - 2, 2);
					}
				}
				else if (list.Count > 1)
				{
					int num6 = list.FindIndex((string text9) => text9 != null && text9.Length > 5 && text9.IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal) >= 0);
					if (num6 >= 0)
					{
						int num7 = list[num6].IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal);
						if (num7 >= 0)
						{
							StringBuilder stringBuilder = new StringBuilder(list.Count);
							int num8 = 0;
							for (int num9 = num6; num9 < list.Count; num9++)
							{
								string text7;
								if (num9 == num6)
								{
									num8++;
									text7 = list[num9].Substring(num7);
									int num10 = num7 - 3;
									input = list[num9].Substring(num10, 3);
									if (list[num9][num10 - 1] != '1' || ((num10 != 4 || text7.Length != 12) && (num10 != 6 || text7.Length != 10)))
									{
										input = list[num9].Substring(num10 + 1, 2);
										stringBuilder.Append(text7);
										break;
									}
								}
								else
								{
									string text8 = list[num9];
									if (text8[num7 - 4] != '2' || text8[num7 - 3] != num8.ToString("X1")[0])
									{
										break;
									}
									text7 = text8.Substring(num7 - 2);
									num8++;
									if (num8 > 15)
									{
										num8 = 0;
									}
								}
								stringBuilder.Append(text7);
							}
							text = stringBuilder.ToString();
						}
					}
				}
				if (text != null)
				{
					int num11 = BitHelpers.ConvertHexToInt(input);
					if (ELMStatus.STNReceiveSegmentation)
					{
						num11 = text.Length / 2;
					}
					int num12 = num11 * 2;
					if (text.Length > num12)
					{
						text = text.Substring(0, num12);
					}
					if (req.CheckLength && text.Length < num12)
					{
						ELMStatus.LostCANMultiframeCounter++;
						return new Tuple<bool, byte[]>(item1: false, null);
					}
					int num13 = 0;
					_ = text.Length;
					if (!command.StartsWith("06", StringComparison.Ordinal))
					{
						if (text.Length > command.Length && !command.StartsWith("2C"))
						{
							if (command.StartsWith("22"))
							{
								num13 = 6;
							}
							else if (command.Length == 6 && command.StartsWith("AA"))
							{
								num13 = cmd_response.Length;
							}
							else if (command.StartsWith("01"))
							{
								num13 = cmd_response.Length;
							}
							else if (command.StartsWith("21") && command.EndsWith("8001"))
							{
								num13 = cmd_response.Length;
							}
							else
							{
								num13 = ((req.OBDMode != OBDModes.ReadDTC) ? command.Length : req.ResponseMarker.Length);
							}
						}
						else if (text.Length > cmd_response.Length)
						{
							num13 = cmd_response.Length;
						}
					}
					int num14 = text.Length - num13;
					if (text.Length % 2 != 0)
					{
						num14--;
					}
					byte[] decoded_bytes = BitHelpers.ConvertHexToBytesX(text, num13, num14);
					if (req.OBDMode == OBDModes.ReadDTC)
					{
						bool item = ((text != null && text.Length > 0) ? true : false);
						return new Tuple<bool, byte[]>(item, decoded_bytes);
					}
					return new Tuple<bool, byte[]>(await CurrentCarData.Decode(command, header_filter, req, decoded_bytes, timeStamp), decoded_bytes);
				}
			}
		}
		catch
		{
		}
		return new Tuple<bool, byte[]>(item1: false, null);
	}

	public async ValueTask<Tuple<bool, byte[]>> DecodeCAN29bitOptimized(string data, OBDMultiRequest request, TimeSpan timeStamp, string override_header = null)
	{
		if (data == null || data == "" || data.Contains("NO DATA"))
		{
			return new Tuple<bool, byte[]>(item1: false, new byte[0]);
		}
		try
		{
			if (ELMStatus.STNReceiveSegmentation && data != null && data.Contains("<DATA ERROR"))
			{
				if (request.CheckLength)
				{
					return new Tuple<bool, byte[]>(item1: false, null);
				}
				data = data[..data.IndexOf("<")];
			}
			data = FilterHexAndNewLineOnly(data);
			string[] array = data.Split(line_splitter, StringSplitOptions.RemoveEmptyEntries);
			string header_filter;
			if (!string.IsNullOrEmpty(ELM327_LastSentHeader))
			{
				header_filter = CAN29bitHelper.GetPossibleResponseHeaderFilter(ELM327_LastSentHeader, SharedSettings.Current.BrandForDTC, request);
			}
			else
			{
				header_filter = ECUHeaders[SelectedECU].Id;
			}
			if (override_header != null)
			{
				header_filter = override_header;
			}
			_ = request.Commands.First().Key;
			string responseMarker = request.ResponseMarker;
			List<string> list = new List<string>(array.Length);
			bool flag = false;
			int startIndex = 10;
			if (ELMStatus.STNReceiveSegmentation)
			{
				request.CheckLength = false;
				startIndex = 8;
			}
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Length >= 8 && text.Substring(6, 2) == header_filter)
				{
					list.Add(text);
					if (text.IndexOf(responseMarker, startIndex, StringComparison.Ordinal) >= 0)
					{
						flag = true;
					}
				}
				else if (text.Length >= 8 && header_filter == "??" && text.IndexOf(responseMarker, startIndex, StringComparison.Ordinal) >= 0)
				{
					flag = true;
					header_filter = text.Substring(6, 2);
					list.Add(text);
				}
			}
			if (header_filter == null && !flag)
			{
				list.Clear();
				List<string> headers = GetHeaders(responseMarker, array, request.ELMFormat);
				if (headers.Count > 0)
				{
					header_filter = headers.FirstOrDefault((string text5) => text5 != header_filter);
					if (header_filter == null)
					{
						return new Tuple<bool, byte[]>(item1: false, null);
					}
					array2 = array;
					foreach (string text2 in array2)
					{
						if (text2.Length >= 8 && text2.Substring(6, 2) == header_filter)
						{
							list.Add(text2);
						}
					}
				}
			}
			string text3 = null;
			string input = null;
			if (list.Count > 0)
			{
				if (list.Count == 1)
				{
					string text4 = list[0];
					int num2 = text4.IndexOf(responseMarker, startIndex, StringComparison.Ordinal);
					if (num2 >= 0)
					{
						text3 = text4.Substring(num2);
						input = text4.Substring(num2 - 2, 2);
					}
				}
				else if (list.Count > 1)
				{
					int num3 = list[0].IndexOf(responseMarker, startIndex, StringComparison.Ordinal);
					if (num3 >= 0)
					{
						StringBuilder stringBuilder = new StringBuilder(list.Count);
						for (int num4 = 0; num4 < list.Count; num4++)
						{
							string line;
							if (num4 == 0)
							{
								line = list[num4].Substring(num3);
								input = list[num4].Substring(num3 - 2, 2);
							}
							else
							{
								line = list[num4].Substring(num3 - 2);
							}
							line = PrepareResponseLine(line);
							stringBuilder.Append(line);
						}
						text3 = stringBuilder.ToString();
					}
				}
				if (text3 != null)
				{
					int num5 = BitHelpers.ConvertHexToInt(input) * 2;
					if (text3.Length > num5 && !ELMStatus.STNReceiveSegmentation)
					{
						text3 = text3.Substring(0, num5);
					}
					text3 = text3.Substring(2);
					if (text3.Length % 2 != 0)
					{
						text3 = text3.Substring(0, text3.Length - 1);
					}
					byte[] decoded_bytes = BitHelpers.ConvertHexToBytesX(text3);
					return new Tuple<bool, byte[]>(await DecodeMultiResponseCanData(request, timeStamp, header_filter, decoded_bytes), decoded_bytes);
				}
			}
		}
		catch
		{
		}
		return new Tuple<bool, byte[]>(item1: false, null);
	}

	private async ValueTask<bool> DecodeMultiResponseCanData(OBDMultiRequest request, TimeSpan timeStamp, string header_filter, byte[] decoded_bytes)
	{
		bool result = true;
		MemoryStream ms = new MemoryStream(decoded_bytes);
		int counter = 0;
		if (request.Command.StartsWith("01"))
		{
			while (ms.CanRead && ms.Position < ms.Length && counter < request.Commands.Count)
			{
				string text = "01" + ms.ReadByte().ToString("X2", CultureInfo.InvariantCulture);
				if (!request.Commands.ContainsKey(text))
				{
					SharedSettings.Current.OptimizedRequestStuckCounter++;
					return false;
				}
				int num = request.Commands[text];
				byte[] array = new byte[num];
				if (ms.Length - ms.Position < num)
				{
					break;
				}
				ms.Read(array, 0, num);
				if (!(await CurrentCarData.Decode(text, header_filter, request, array, timeStamp)))
				{
					result = false;
					break;
				}
				counter++;
			}
		}
		else if (request.Command.StartsWith("22"))
		{
			while (ms.CanRead && ms.Position < ms.Length && counter < request.Commands.Count)
			{
				int num2 = ms.ReadByte();
				int num3 = ms.ReadByte();
				string text2 = "22" + num2.ToString("X2", CultureInfo.InvariantCulture) + num3.ToString("X2", CultureInfo.InvariantCulture);
				if (!request.Commands.ContainsKey(text2))
				{
					SharedSettings.Current.OptimizedRequestStuckCounter++;
					return false;
				}
				int num4 = request.Commands[text2];
				byte[] array2 = new byte[num4];
				if (ms.Length - ms.Position < num4)
				{
					break;
				}
				ms.Read(array2, 0, num4);
				if (!(await CurrentCarData.Decode(text2, header_filter, request, array2, timeStamp)))
				{
					result = false;
					break;
				}
				counter++;
			}
		}
		return result;
	}

	public async ValueTask<Tuple<bool, byte[]>> DecodeCAN29bit(string data, OBDRequest req, TimeSpan timeStamp, string override_header)
	{
		if (data == null || data == "" || data.Contains("NO DATA"))
		{
			return new Tuple<bool, byte[]>(item1: false, new byte[0]);
		}
		string command = req.Command;
		try
		{
			if (ELMStatus.STNReceiveSegmentation && data != null && data.Contains("<DATA ERROR"))
			{
				if (req.CheckLength)
				{
					return new Tuple<bool, byte[]>(item1: false, null);
				}
				data = data[..data.IndexOf("<")];
			}
			data = FilterHexAndNewLineOnly(data);
			string header_filter;
			if (!string.IsNullOrEmpty(ELM327_LastSentHeader))
			{
				header_filter = CAN29bitHelper.GetPossibleResponseHeaderFilter(ELM327_LastSentHeader, SharedSettings.Current.BrandForDTC, req);
			}
			else
			{
				header_filter = ECUHeaders[SelectedECU].Id;
			}
			if (override_header != null)
			{
				header_filter = override_header;
			}
			string text = req.ResponseMarker;
			string[] array = data.Split(line_splitter, StringSplitOptions.RemoveEmptyEntries);
			List<string> list = new List<string>(array.Length);
			bool flag = false;
			int startIndex = 10;
			if (ELMStatus.STNReceiveSegmentation)
			{
				req.CheckLength = false;
				startIndex = 8;
			}
			for (int num = 0; num < array.Length; num++)
			{
				string text2 = array[num];
				if (text2.Length >= 11 && text2.Length % 2 != 0 && SharedSettings.Current.BadDeviceCAN29bitSafeMode)
				{
					int num2 = text2.IndexOf(text, 8, StringComparison.Ordinal);
					if (num2 >= 0 && num2 % 2 != 0)
					{
						string text3 = text2.Substring(0, 8) + "0" + text2.Substring(8);
						array[num] = text3;
					}
				}
				if (text2.Length >= 8 && text2.Substring(6, 2) == header_filter)
				{
					if (!flag && text2.IndexOf(text, startIndex, StringComparison.Ordinal) >= 0)
					{
						flag = true;
					}
					if (flag)
					{
						list.Add(text2);
					}
				}
				else if (text2.Length >= 8 && header_filter == "??" && text2.IndexOf(text, startIndex, StringComparison.Ordinal) >= 0)
				{
					flag = true;
					header_filter = text2.Substring(6, 2);
					list.Add(text2);
				}
			}
			if (!flag && req.ResponseMarker != null && req.ResponseMarker.Length > 2 && SharedSettings.Current.UseServiceResponseForPositiveResponseMarker)
			{
				string text4 = req.ResponseMarker.Substring(0, 2);
				list.Clear();
				string[] array2 = array;
				foreach (string text5 in array2)
				{
					if (text5.Length >= 8 && text5.Substring(6, 2) == header_filter)
					{
						if (!flag && text5.IndexOf(text4, startIndex, StringComparison.Ordinal) >= 0)
						{
							text = text4;
							flag = true;
						}
						if (flag)
						{
							list.Add(text5);
						}
					}
				}
			}
			string input = null;
			string text6 = null;
			if (override_header == null && !flag)
			{
				list.Clear();
				List<string> headers = GetHeaders(text, array, req.ELMFormat);
				if (headers.Count > 0)
				{
					header_filter = headers.FirstOrDefault((string text9) => text9 != header_filter);
					if (header_filter == null)
					{
						return new Tuple<bool, byte[]>(item1: false, null);
					}
					string[] array2 = array;
					foreach (string text7 in array2)
					{
						if (!flag && text7.IndexOf(text, startIndex, StringComparison.Ordinal) >= 0)
						{
							flag = true;
						}
						if (flag && text7.Length >= 8 && text7.Substring(6, 2) == header_filter)
						{
							list.Add(text7);
						}
					}
				}
			}
			if (list != null && list.Count > 0)
			{
				if (list.Count == 1)
				{
					string text8 = list[0];
					int num4 = text8.IndexOf(text, startIndex, StringComparison.Ordinal);
					if (num4 >= 0)
					{
						text6 = text8.Substring(num4);
						input = text8.Substring(num4 - 2, 2);
					}
				}
				else if (list.Count > 1)
				{
					int num5 = list[0].IndexOf(text, startIndex, StringComparison.Ordinal);
					if (num5 >= 0)
					{
						StringBuilder stringBuilder = new StringBuilder(list.Count);
						for (int num6 = 0; num6 < list.Count; num6++)
						{
							string line;
							if (num6 == 0)
							{
								line = list[num6].Substring(num5);
								input = list[num6].Substring(num5 - 3, 3);
							}
							else
							{
								line = list[num6].Substring(num5 - 2);
							}
							line = PrepareResponseLine(line);
							stringBuilder.Append(line);
						}
						text6 = stringBuilder.ToString();
					}
				}
				if (text6 != null)
				{
					int num7 = BitHelpers.ConvertHexToInt(input) * 2;
					if (ELMStatus.STNReceiveSegmentation)
					{
						num7 = text6.Length;
					}
					if (text6.Length > num7)
					{
						text6 = text6.Substring(0, num7);
					}
					if (!command.StartsWith("06", StringComparison.Ordinal))
					{
						text6 = text6.Substring(text.Length);
					}
					if (text6.Length % 2 != 0)
					{
						text6 = text6.Substring(0, text6.Length - 1);
					}
					byte[] decoded_bytes = BitHelpers.ConvertHexToBytesX(text6);
					return new Tuple<bool, byte[]>(await CurrentCarData.Decode(command, header_filter, req, decoded_bytes, timeStamp), decoded_bytes);
				}
			}
		}
		catch (Exception)
		{
		}
		return new Tuple<bool, byte[]>(item1: false, null);
	}

	public void DebugWithStopWatch(string str)
	{
	}

	public async ValueTask<Tuple<bool, byte[]>> DecodeKWP(string data, OBDRequest request, TimeSpan timeStamp, string override_header = null)
	{
		if (data == null || data == "" || data.Contains("NO DATA"))
		{
			return new Tuple<bool, byte[]>(item1: false, new byte[0]);
		}
		string command = request.Command;
		try
		{
			data = FilterHexAndNewLineOnly(data);
			string header_filter;
			if (!string.IsNullOrEmpty(ELM327_LastSentHeader) && ELM327_LastSentHeader.Length >= 6)
			{
				header_filter = ELM327_LastSentHeader.Substring(2, 2);
			}
			else
			{
				header_filter = ECUHeaders[SelectedECU].Id;
			}
			if (override_header != null)
			{
				header_filter = override_header;
			}
			string cmd_response = request.ResponseMarker;
			if (SharedSettings.Current.DaihatsuKLine && cmd_response.Length == 6)
			{
				cmd_response = cmd_response.Substring(0, 4);
			}
			if (data.IndexOf(' ') >= 0)
			{
				data = data.Replace(" ", "");
			}
			string[] array = data.Split(line_splitter, StringSplitOptions.RemoveEmptyEntries);
			string[] array2;
			if (array.Length > 4 && SharedSettings.Current.KWPConcatResponseLines)
			{
				StringBuilder stringBuilder = new StringBuilder(array.Length);
				array2 = array;
				foreach (string text in array2)
				{
					if (text.Length >= 2)
					{
						stringBuilder.Append(text);
					}
				}
				array = new string[1] { stringBuilder.ToString() };
			}
			List<string> list = new List<string>(array.Length);
			bool flag = false;
			array2 = array;
			foreach (string text2 in array2)
			{
				if (text2.Length >= 6 && text2.Substring(4, 2) == header_filter)
				{
					list.Add(text2);
					if (!flag && text2.IndexOf(cmd_response, 6, StringComparison.Ordinal) >= 0)
					{
						flag = true;
					}
				}
			}
			if (!command.StartsWith(SharedSettings.Current.Mode01Prefix) && list.Count == 1 && array.Length >= 2)
			{
				list = new List<string>(1) { data.Replace("\n", "").Replace("\r", "") };
			}
			if (override_header == null && !flag)
			{
				list.Clear();
				List<string> headers = GetHeaders(cmd_response, array, request.ELMFormat);
				if (headers.Count > 0)
				{
					header_filter = headers.FirstOrDefault((string text7) => text7 != header_filter);
					if (header_filter == null)
					{
						return new Tuple<bool, byte[]>(item1: false, null);
					}
					array2 = array;
					foreach (string text3 in array2)
					{
						if (text3.Substring(4, 2) == header_filter)
						{
							list.Add(text3);
						}
					}
				}
			}
			if ((CurrentProtocolNumber == 1 || CurrentProtocolNumber == 2) && !flag && command.Length >= 2 && list.Count == 0)
			{
				array2 = array;
				foreach (string text4 in array2)
				{
					if (text4.Length >= 8 && text4[6] == command[0] && text4[7] == command[1])
					{
						list.Add(text4);
						cmd_response = command.Substring(0, 2);
					}
				}
			}
			if (list != null && list.Count > 0)
			{
				if (SharedSettings.Current.DecodeMUT2Compatible && command.Length == 4 && !command.StartsWith("0", StringComparison.Ordinal) && command.StartsWith("A", StringComparison.Ordinal))
				{
					cmd_response = cmd_response.Substring(0, 2);
				}
				string text5 = null;
				if (list.Count > 1)
				{
					list = list.SkipWhile((string text7) => text7.IndexOf(cmd_response, 6, StringComparison.Ordinal) < 0).ToList();
					for (int num2 = 0; num2 < list.Count; num2++)
					{
						string text6 = list[num2];
						int num3 = text6.IndexOf(cmd_response, 6, StringComparison.Ordinal);
						if (num3 >= 0)
						{
							if (BitHelpers.GetCheckSummHex(text6.Substring(0, text6.Length - 2)) == text6.Substring(text6.Length - 2))
							{
								text6 = text6.Substring(0, text6.Length - 2);
							}
							list[num2] = text6.Substring(num3 + cmd_response.Length);
						}
					}
					StringBuilder stringBuilder2 = new StringBuilder(list.Count);
					foreach (string item in list)
					{
						stringBuilder2.Append(item);
					}
					text5 = stringBuilder2.ToString();
				}
				else
				{
					int num4 = list[0].IndexOf(cmd_response, 6, StringComparison.Ordinal);
					if (num4 > 0)
					{
						text5 = list[0].Substring(num4 + request.ResponseMarker.Length);
					}
				}
				if (text5 != null)
				{
					byte[] decoded_bytes = BitHelpers.ConvertHexToBytesX(text5);
					return new Tuple<bool, byte[]>(await CurrentCarData.Decode(command, header_filter, request, decoded_bytes, timeStamp), decoded_bytes);
				}
			}
		}
		catch (Exception)
		{
		}
		return new Tuple<bool, byte[]>(item1: false, null);
	}

	private ELMFormat GetELMFormatFromBeforeCommands(string[] commands)
	{
		if (commands == null)
		{
			return ELMFormat.Unknown;
		}
		foreach (string text in commands)
		{
			if (text != null && !(text == ""))
			{
				switch (text.ToUpperInvariant().Replace(" ", "").Trim())
				{
				case "ATSP6":
				case "ATSP8":
				case "ATSPB":
					return ELMFormat.CAN11bit;
				case "ATSP7":
				case "ATSP9":
					return ELMFormat.CAN29bit;
				case "ATSP1":
				case "ATSP2":
				case "ATSP3":
				case "ATSP4":
				case "ATSP5":
					return ELMFormat.KWP;
				}
			}
		}
		return ELMFormat.Unknown;
	}

	public async ValueTask<bool> DecodeData(string data, OBDRequest request, string override_header = null)
	{
		TimeSpan timeStamp = stopwatch.Elapsed;
		_ = request.Command;
		if (request.ELMFormat == ELMFormat.Unknown)
		{
			if (request.BeforeCommands != null && request.BeforeCommands.Length != 0)
			{
				ELMFormat eLMFormatFromBeforeCommands = GetELMFormatFromBeforeCommands(request.BeforeCommands);
				if (eLMFormatFromBeforeCommands == ELMFormat.Unknown)
				{
					request.ELMFormat = CurrentELMFormat;
				}
				else
				{
					request.ELMFormat = eLMFormatFromBeforeCommands;
				}
			}
			else
			{
				request.ELMFormat = CurrentELMFormat;
			}
		}
		Tuple<bool, byte[]> tuple = request.ELMFormat switch
		{
			ELMFormat.CAN11bit => (!(request is OBDMultiRequest) || !SharedSettings.Current.CANOptimizeRequests) ? (await DecodeCAN11bit(data, request, timeStamp, override_header)) : (await DecodeCAN11bitOptimized(data, request as OBDMultiRequest, timeStamp, override_header)), 
			ELMFormat.CAN29bit => (!(request is OBDMultiRequest) || !SharedSettings.Current.CANOptimizeRequests) ? (await DecodeCAN29bit(data, request, timeStamp, override_header)) : (await DecodeCAN29bitOptimized(data, request as OBDMultiRequest, timeStamp, override_header)), 
			ELMFormat.Unknown => new Tuple<bool, byte[]>(item1: false, null), 
			_ => await DecodeKWP(data, request, timeStamp, override_header), 
		};
		if (tuple != null && tuple.Item1)
		{
			LastReadTimeStamp = timeStamp;
		}
		try
		{
			request.OnResponseDecoded(tuple.Item2, tuple.Item1, "");
		}
		catch (Exception)
		{
		}
		return tuple.Item1;
	}

	private bool ParseATRV(OBDRequest request, string data)
	{
		bool flag = false;
		try
		{
			int num = data.IndexOf('.');
			int num2 = data.IndexOf('V');
			byte[] bytes = new byte[3]
			{
				byte.Parse(data.Substring(0, num)),
				byte.Parse(data[num + 1].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
				0
			};
			if (num2 > num + 2)
			{
				bytes[2] = byte.Parse(data[num + 2].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
			}
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				try
				{
					request.PIDs[0].Decode(bytes, stopwatch.Elapsed, ECUHeaders[SelectedECU].Id);
				}
				catch
				{
				}
			});
			return true;
		}
		catch
		{
			return false;
		}
	}

	public async Task Disconnect(string message)
	{
		CurrentStatus = OBDDataReaderStatus.Disconnecting;
		DisconnectRequested = true;
		BadELM = false;
		try
		{
			await ClearRequestQueue();
			await Task.Delay(250);
			await Stop("Disconnect:" + message);
			await Task.Delay(500);
			if (Connection != null)
			{
				Connection?.Disconect();
				Connection = null;
			}
		}
		catch (Exception)
		{
		}
		CurrentStatus = OBDDataReaderStatus.Disconnected;
		try
		{
			SelectedECU = 0;
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				ECUHeaders.Clear();
			});
		}
		catch (Exception)
		{
		}
	}

	public async Task PerformAlternativePIDTest()
	{
		CurrentMode = OBDModes.Mode06;
		CurrentCarData.ShouldSetAsAvailable = true;
		foreach (PID liveDataPID in CurrentCarData.LiveDataPIDs)
		{
			if (!(liveDataPID is CalculatedPIDV2) && !(liveDataPID is SensorPID))
			{
				AddRequestToQueue(liveDataPID.Command);
			}
		}
		await WaitForCommandQueue();
		await Task.Delay(500);
		CurrentMode = OBDModes.Universal;
		CurrentCarData.ShouldSetAsAvailable = false;
	}

	public async Task ReadMode06(IProgress<double> progress)
	{
		CurrentMode = OBDModes.Mode06;
		await ClearRequestQueue();
		await MainThread.InvokeOnMainThreadAsync(() =>
		{
			CurrentCarData.Mode06TestCollection.Clear();
		});
		for (int num = 0; num < 255; num++)
		{
			if (num % 32 != 0)
			{
				string request = "06" + num.ToString("X2", CultureInfo.InvariantCulture);
				AddRequestToQueue(request);
			}
		}
		while (CommandQueue.Count > 0)
		{
			double p2 = 243 - CommandQueue.Count;
			if (p2 < 0.0)
			{
				p2 = 0.0;
			}
			if (p2 > 243.0)
			{
				p2 = 243.0;
			}
			p2 /= 243.0;
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				progress.Report(p2);
			});
			await Task.Delay(50);
		}
		await WaitForCommandQueue();
		CurrentMode = OBDModes.Universal;
	}

	public async Task ReadMode06(IProgress<double> progress, string[] pids)
	{
		CurrentMode = OBDModes.Mode06;
		await ClearRequestQueue();
		await MainThread.InvokeOnMainThreadAsync(() =>
		{
			CurrentCarData.Mode06TestCollection.Clear();
		});
		foreach (string request in pids)
		{
			AddRequestToQueue(request);
		}
		while (CommandQueue.Count > 0)
		{
			double p2 = pids.Length - CommandQueue.Count;
			if (p2 < 0.0)
			{
				p2 = 0.0;
			}
			if (p2 > (double)pids.Length)
			{
				p2 = pids.Length;
			}
			p2 /= pids.Length;
			MainThread.BeginInvokeOnMainThread(() =>
			{
				progress.Report(p2);
			});
			await Task.Delay(50);
		}
		await WaitForCommandQueue();
		CurrentMode = OBDModes.Universal;
	}

	public bool DecodeDTC_CAN11bitV2(string data, OBDRequest req, TimeSpan timeStamp)
	{
		if (ELMStatus.STNReceiveSegmentation && data != null && data.Contains("<DATA ERROR"))
		{
			if (req.CheckLength)
			{
				return false;
			}
			data = data[..data.IndexOf("<")];
		}
		string command = req.Command;
		bool result = false;
		string[] reply_lines = (from text in data.Replace(" ", string.Empty).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
			select text.Trim()).ToArray();
		foreach (string header in GetHeaders(req.ResponseMarker, reply_lines, req.ELMFormat))
		{
			var (_, data2) = DecodeCAN11bit(data, req, timeStamp, header).AsTask().Result;
			bool flag2 = CurrentCarData.DecodeDTC(command, req, header, data2, timeStamp);
			if (flag2)
			{
				result = true;
			}
			try
			{
				req.OnResponseDecoded(data2, flag2, header);
			}
			catch (Exception)
			{
			}
		}
		return result;
	}

	public bool DecodeDTC_CAN11bit(string data, OBDRequest req, TimeSpan timeStamp)
	{
		if (SharedSettings.Current.ShowExperimental)
		{
			return DecodeDTC_CAN11bitV2(data, req, timeStamp);
		}
		if (ELMStatus.STNReceiveSegmentation && data != null && data.Contains("<DATA ERROR"))
		{
			if (req.CheckLength)
			{
				return false;
			}
			data = data[..data.IndexOf("<")];
		}
		string command = req.Command;
		bool flag = false;
		string[] array = (from text4 in data.Replace(" ", string.Empty).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
			select text4.Trim()).ToArray();
		foreach (string header_filter in GetHeaders(req.ResponseMarker, array, req.ELMFormat))
		{
			try
			{
				string cmd_response = req.ResponseMarker;
				string[] array2 = array.Where((string data3) => !LineIsNegativeCAN11bitResponse(data3)).Where((string text4) =>
				{
					int num8 = text4.IndexOf(header_filter, StringComparison.Ordinal);
					return (num8 >= 0 && num8 <= 1) ? true : false;
				}).ToArray();
				string text = null;
				string input = null;
				int start_searching_response_from_position = 5;
				if (ELMStatus.STNReceiveSegmentation)
				{
					req.CheckLength = false;
					start_searching_response_from_position = 3;
				}
				if (array2 == null || array2.Length == 0)
				{
					continue;
				}
				int num = Array.FindIndex(array2, (string text4) => text4.Length > start_searching_response_from_position && text4.IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal) >= 0);
				if (num > 0)
				{
					array2 = array2.Skip(num).ToArray();
				}
				if (array2.Length == 1)
				{
					string text2 = array2.First();
					int num2 = text2.IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal);
					if (num2 >= 0)
					{
						text = text2.Substring(num2);
						text = PrepareResponseLine(text);
						input = ((num2 <= 5 || num2 - 4 != 49) ? text2.Substring(num2 - 2, 2) : text2.Substring(num2 - 3, 3));
					}
				}
				else if (array2.Length > 1)
				{
					num = Array.FindIndex(array2, (string text4) => text4.Length > start_searching_response_from_position && text4.IndexOf(cmd_response, 5, StringComparison.Ordinal) >= 0);
					if (num >= 0)
					{
						int num3 = array2[num].IndexOf(cmd_response, start_searching_response_from_position, StringComparison.Ordinal);
						if (num3 >= 0)
						{
							StringBuilder stringBuilder = new StringBuilder(array2.Length);
							int num4 = 0;
							for (int num5 = num; num5 < array2.Length; num5++)
							{
								string line;
								if (num5 == num)
								{
									num4++;
									line = array2[num5].Substring(num3);
									input = array2[num5].Substring(num3 - 3, 3);
								}
								else
								{
									string text3 = array2[num5];
									if (text3[num3 - 4] != '2' || text3[num3 - 3] != num4.ToString("X1")[0])
									{
										break;
									}
									line = text3.Substring(num3 - 2);
									num4++;
									if (num4 > 15)
									{
										num4 = 0;
									}
								}
								line = PrepareResponseLine(line);
								stringBuilder.Append(line);
							}
							text = stringBuilder.ToString();
						}
					}
				}
				if (text != null)
				{
					int num6 = BitHelpers.ConvertHexToInt(input);
					int num7 = num6 * 2;
					if (num6 > 0 && text.Length > num7 && !ELMStatus.STNReceiveSegmentation)
					{
						text = text.Substring(0, num6 * 2);
					}
					text = text.Substring(req.ResponseMarker.Length);
					if (text.Length % 2 != 0)
					{
						text = text.Substring(0, text.Length - 1);
					}
					byte[] data2 = BitHelpers.ConvertHexToBytesX(text);
					flag = CurrentCarData.DecodeDTC(command, req, header_filter, data2, timeStamp);
					try
					{
						req.OnResponseDecoded(data2, flag, header_filter);
					}
					catch (Exception)
					{
					}
				}
			}
			catch
			{
			}
		}
		return flag;
	}

	public bool DecodeDTC_CAN29bit(string data, OBDRequest req, TimeSpan timeStamp)
	{
		if (ELMStatus.STNReceiveSegmentation && data != null && data.Contains("<DATA ERROR"))
		{
			if (req.CheckLength)
			{
				return false;
			}
			data = data[..data.IndexOf("<")];
		}
		string command = req.Command;
		bool flag = false;
		string[] array = (from text3 in data.Replace(" ", string.Empty).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
			select text3.Trim()).ToArray();
		foreach (string header_filter in GetHeaders(req.ResponseMarker, array, req.ELMFormat))
		{
			try
			{
				string responseMarker = req.ResponseMarker;
				string[] array2 = (from text3 in array
					where text3.Length >= 12
					where text3.Substring(6, 2) == header_filter
					select text3).ToArray();
				for (int num = 0; num < array2.Length; num++)
				{
					if (array2[num].Length > 24)
					{
						array2[num] = array2[num].Substring(0, 24);
					}
				}
				string text = null;
				string input = null;
				if (array2 == null || array2.Length == 0)
				{
					continue;
				}
				int startIndex = 10;
				if (ELMStatus.STNReceiveSegmentation)
				{
					req.CheckLength = false;
					startIndex = 8;
				}
				if (array2.Length == 1)
				{
					string text2 = array2.First();
					int num2 = text2.IndexOf(responseMarker, startIndex, StringComparison.Ordinal);
					if (num2 >= 0)
					{
						text = text2.Substring(num2);
						text = PrepareResponseLine(text);
						input = text2.Substring(num2 - 2, 2);
					}
				}
				else if (array2.Length > 1)
				{
					int num3 = array2[0].IndexOf(responseMarker, startIndex, StringComparison.Ordinal);
					if (num3 >= 0)
					{
						StringBuilder stringBuilder = new StringBuilder(array2.Length);
						for (int num4 = 0; num4 < array2.Length; num4++)
						{
							string line;
							if (num4 == 0)
							{
								line = array2[num4].Substring(num3);
								input = array2[num4].Substring(num3 - 2, 2);
							}
							else
							{
								line = array2[num4].Substring(num3 - 2);
							}
							line = PrepareResponseLine(line);
							stringBuilder.Append(line);
						}
						text = stringBuilder.ToString();
					}
				}
				if (text != null)
				{
					int num5 = BitHelpers.ConvertHexToInt(input);
					int num6 = num5 * 2;
					if (num5 > 4 && text.Length > num6 && !ELMStatus.STNReceiveSegmentation)
					{
						text = text.Substring(0, num5 * 2);
					}
					text = text.Substring(req.ResponseMarker.Length);
					if (text.Length % 2 != 0)
					{
						text = text.Substring(0, text.Length - 1);
					}
					byte[] data2 = BitHelpers.ConvertHexToBytesX(text);
					flag = CurrentCarData.DecodeDTC(command, req, header_filter, data2, timeStamp);
					try
					{
						req.OnResponseDecoded(data2, flag, header_filter);
					}
					catch (Exception)
					{
					}
				}
			}
			catch
			{
			}
		}
		return flag;
	}

	public bool DecodeDTC_KWP(string data, OBDRequest request, TimeSpan timeStamp)
	{
		string command = request.Command;
		bool flag = false;
		string[] array = (from text6 in FilterHexAndNewLineOnly(data).Replace(" ", string.Empty).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries)
			select text6.Trim()).ToArray();
		if (array.Length > 4 && SharedSettings.Current.KWPConcatResponseLines)
		{
			StringBuilder stringBuilder = new StringBuilder(array.Length);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Length >= 2)
				{
					stringBuilder.Append(text);
				}
			}
			array = new string[1] { stringBuilder.ToString() };
		}
		foreach (string header_filter in GetHeaders(request.ResponseMarker, array, request.ELMFormat))
		{
			try
			{
				string text2 = request.ResponseMarker;
				data.Replace(" ", string.Empty);
				string[] array3 = array.Where((string text6) => text6.Length >= 6 && text6.Substring(4, 2) == header_filter).ToArray();
				if (array3 == null || array3.Length == 0)
				{
					continue;
				}
				if (SharedSettings.Current.DecodeMUT2Compatible && command.Length == 4 && !command.StartsWith("0", StringComparison.Ordinal) && command.StartsWith("A", StringComparison.Ordinal))
				{
					text2 = text2.Substring(0, 2);
				}
				string text3 = null;
				if (array3.Length > 1)
				{
					for (int num2 = 0; num2 < array3.Length; num2++)
					{
						string text4 = PrepareResponseLine(array3[num2]);
						int num3 = text4.IndexOf(text2, 6, StringComparison.Ordinal);
						if (num3 >= 0)
						{
							if (BitHelpers.GetCheckSummHex(text4.Substring(0, text4.Length - 2)) == text4.Substring(text4.Length - 2))
							{
								text4 = text4.Substring(0, text4.Length - 2);
							}
							array3[num2] = text4.Substring(num3 + text2.Length);
						}
					}
					StringBuilder stringBuilder2 = new StringBuilder(array3.Length);
					string[] array2 = array3;
					foreach (string value in array2)
					{
						stringBuilder2.Append(value);
					}
					text3 = stringBuilder2.ToString();
				}
				else
				{
					int num4 = array3[0].IndexOf(text2, 6, StringComparison.Ordinal);
					if (num4 > 0)
					{
						string text5 = array3[0];
						if (BitHelpers.GetCheckSummHex(text5.Substring(0, text5.Length - 2)) == text5.Substring(text5.Length - 2))
						{
							text5 = text5.Substring(0, text5.Length - 2);
						}
						text3 = text5.Substring(num4 + text2.Length);
						text3 = PrepareResponseLine(text3);
					}
				}
				if (text3 != null)
				{
					byte[] data2 = BitHelpers.ConvertHexToBytesX(text3);
					flag = CurrentCarData.DecodeDTC(command, request, header_filter, data2, timeStamp);
					try
					{
						request.OnResponseDecoded(data2, flag, header_filter);
					}
					catch (Exception)
					{
					}
				}
			}
			catch
			{
			}
		}
		return flag;
	}

	internal List<string> GetHeaders(string reply_marker, string[] reply_lines, ELMFormat elmFormat)
	{
		if (elmFormat == ELMFormat.Unknown)
		{
			elmFormat = CurrentELMFormat;
		}
		if (elmFormat == ELMFormat.KWP && reply_lines.Length > 4 && SharedSettings.Current.KWPConcatResponseLines)
		{
			StringBuilder stringBuilder = new StringBuilder(reply_lines.Length);
			string[] array = reply_lines;
			foreach (string text in array)
			{
				if (text.Length >= 2)
				{
					stringBuilder.Append(text);
				}
			}
			reply_lines = new string[1] { stringBuilder.ToString() };
		}
		string[] array2 = reply_lines.Where((string text5) => text5.Length > 3 && text5.Contains(reply_marker)).ToArray();
		if (array2.Length != 0)
		{
			List<string> list = new List<string>();
			string[] array = array2;
			foreach (string text2 in array)
			{
				try
				{
					int num2 = text2.IndexOf(reply_marker);
					string text3 = text2.Substring(0, num2);
					switch (elmFormat)
					{
					case ELMFormat.CAN11bit:
					{
						string text4 = text3.Substring(0, 3);
						text2.Substring(num2);
						if (text2.Length % 2 == 0 && text2[1] == '7')
						{
							text4 = text3.Substring(1, 3);
						}
						text3 = text4;
						break;
					}
					case ELMFormat.CAN29bit:
						text3 = ((num2 != 10 && num2 != 12 && (!ELMStatus.STNReceiveSegmentation || num2 != 8) && num2 != 10) ? "" : text3.Substring(6, 2));
						break;
					case ELMFormat.KWP:
						text3 = text3.Substring(4, 2);
						break;
					case ELMFormat.Unknown:
						return GetHeadersUnknownFormat(reply_marker, reply_lines);
					}
					if (!string.IsNullOrEmpty(text3))
					{
						list.Add(text3);
					}
				}
				catch (Exception)
				{
				}
			}
			if (list.Any((string text5) => text5.Length == 3) && list.Any((string text5) => text5.Length != 3))
			{
				list.RemoveAll((string text5) => text5.Length != 3);
			}
			list.Sort();
			return list;
		}
		return new List<string>();
	}

	public List<string> GetHeadersUnknownFormat(string reply_marker, string[] reply0100_lines)
	{
		string[] array = reply0100_lines.Where((string text4) => text4.Contains(reply_marker)).ToArray();
		List<string> list = new List<string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			int num2 = text.IndexOf(reply_marker);
			if (num2 > 0)
			{
				string text2 = text.Substring(0, num2);
				switch (text2.Length)
				{
				case 5:
					text2 = text2.Substring(0, 3);
					break;
				case 10:
				{
					int num3 = BitHelpers.ConvertHexToInt(text2.Substring(text2.Length - 2));
					string text3 = text.Substring(num2);
					text2 = ((num3 != text3.Length / 2) ? text2.Substring(text2.Length - 2) : text2.Substring(text2.Length - 4, 2));
					break;
				}
				default:
					text2 = text2.Substring(text2.Length - 2);
					break;
				}
				list.Add(text2);
			}
		}
		list.Sort();
		if (list.Any((string text4) => text4.Length == 3) && list.Any((string text4) => text4.Length != 3))
		{
			list.RemoveAll((string text4) => text4.Length != 3);
		}
		return list;
	}

	public bool DecodeDTC(string data, OBDRequest request)
	{
		if (request.DoNotDecode)
		{
			DTCReadingQueueProgress?.Invoke(this, CommandQueue.Count);
			return false;
		}
		TimeSpan elapsed = stopwatch.Elapsed;
		if (request.ELMFormat == ELMFormat.Unknown)
		{
			request.ELMFormat = CurrentELMFormat;
		}
		switch (request.Command)
		{
		case "1003":
		case "10C0":
		case "1090":
		case "20":
			DTCReadingQueueProgress?.Invoke(this, CommandQueue.Count);
			return true;
		default:
		{
			if ((data != null && data.Contains("NO DATA")) || data == null)
			{
				DTCReadingQueueProgress?.Invoke(this, CommandQueue.Count);
				return false;
			}
			data = data.TrimStart();
			if (request.ELMFormat == ELMFormat.CAN11bit && data.Length >= 7 && data[5] == '7' && (data[6] == 'F' || data[6] == 'f') && (data[9] != '7' || data[10] != '8') && (data[9] != '2' || data[10] != '1') && !data.Contains(request.ResponseMarker))
			{
				DTCReadingQueueProgress?.Invoke(this, CommandQueue.Count);
				return false;
			}
			bool flag = false;
			flag = request.ELMFormat switch
			{
				ELMFormat.CAN11bit => DecodeDTC_CAN11bit(data, request, elapsed), 
				ELMFormat.CAN29bit => DecodeDTC_CAN29bit(data, request, elapsed), 
				_ => DecodeDTC_KWP(data, request, elapsed), 
			};
			DTCReadingQueueProgress?.Invoke(this, CommandQueue.Count);
			return flag;
		}
		}
	}

	private bool LineIsNegativeCAN11bitResponse(string data)
	{
		if (CurrentELMFormat == ELMFormat.CAN11bit && data.Length >= 7 && data[5] == '7' && (data[6] == 'F' || data[6] == 'f'))
		{
			return true;
		}
		return false;
	}

	public async Task<bool> CheckSupportedPIDsV2()
	{
		OBDRequestQueueOptimizer.MainECUSupportedItems.Clear();
		foreach (PID liveDataPID in CurrentCarData.LiveDataPIDs)
		{
			if (!(liveDataPID is CustomPID) && !liveDataPID.Command.StartsWith("09"))
			{
				liveDataPID.IsAvailable = false;
			}
		}
		if (SharedSettings.Current.UseOBD2)
		{
			try
			{
				if (SharedSettings.Current.PerformSensorsScanByTesting)
				{
					await CheckSupportedPIDsScanTest();
				}
				else if (IsNissanConsult2Protocol)
				{
					if (CurrentProtocolNumber != 43)
					{
						await CheckSupportedPIDsClassicTestV2("2211{0}");
						await CheckSupportedPIDsClassicTestV2("2212{0}");
						await CheckSupportedPIDsClassicTestV2("2213{0}");
					}
					else
					{
						await CheckSupportedPIDsClassicTestV2("2211{0}", "7E0");
						await CheckSupportedPIDsClassicTestV2("2212{0}", "7E0");
						await CheckSupportedPIDsClassicTestV2("2213{0}", "7E0");
					}
					try
					{
						PID mafpid = CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID3) => pID3.Role == Roles.MAF && pID3.Command == "221209");
						if (mafpid != null && !mafpid.IsAvailable)
						{
							OBDRequest req = new OBDRequest(mafpid.Command, Repeat: false, mafpid);
							CurrentCarData.ShouldSetAsAvailable = true;
							await SendRequest(req);
							if (await DecodeData(await ReadData(), req))
							{
								mafpid.IsAvailable = true;
							}
						}
					}
					catch (Exception)
					{
					}
					finally
					{
						CurrentCarData.ShouldSetAsAvailable = false;
					}
				}
				else
				{
					string pid_template = SharedSettings.Current.Mode01Prefix + "{0}";
					if (SharedSettings.Current.DaihatsuKLine)
					{
						pid_template = "21{0}01";
					}
					await CheckSupportedPIDsClassicTestV2(pid_template);
					PIDWithFloatValueFormula.ResetScalingToDefaults();
					PID pID = CurrentCarData.LiveDataPIDs.First((PID pID3) => pID3.Id == 103);
					if (pID.IsAvailable)
					{
						OBDRequest req = new OBDRequest(pID.Command, Repeat: false, new List<PID> { pID });
						await SendString(pID.Command);
						await DecodeData(await ReadData(), req);
					}
					PID pID2 = CurrentCarData.LiveDataPIDs.First((PID pID3) => pID3.Id == 104);
					if (pID2.IsAvailable)
					{
						OBDRequest req = new OBDRequest(pID2.Command, Repeat: false, new List<PID> { pID2 });
						await SendString(pID2.Command);
						await DecodeData(await ReadData(), req);
					}
					if ((CurrentELMFormat == ELMFormat.CAN29bit || CurrentELMFormat == ELMFormat.CAN11bit) && (SharedSettings.Current.Mode01Prefix == "22F4" || SharedSettings.Current.OBDonUDS == OBDonUDSModes.TryAddOrReplace || SharedSettings.Current.OBDonUDS == OBDonUDSModes.PreferOBDonUDS))
					{
						string pid_template2 = "22F5{0}";
						await CheckSupportedPIDsClassicTestV2(pid_template2);
					}
					List<string> list = new List<string>
					{
						"65", "66", "67", "68", "69", "6A", "6B", "6C", "6D", "6E",
						"6F", "70", "71", "72", "73", "73", "74", "75", "76", "77",
						"78", "79", "7A", "7B", "7C", "7D", "7E", "7F", "81", "82",
						"83", "85", "86", "87", "89", "8A", "8B", "8C", "8F", "92",
						"93", "94", "95", "96", "97", "98", "99", "9A", "9B", "9C",
						"9F", "A1", "A3", "A4", "A5", "A7", "A8", "A9", "AB", "AC",
						"AD", "AE", "B1", "B3", "B4", "B5", "B6", "B7", "BB", "BC",
						"BD", "BE", "BF", "C0", "C1", "C2", "C3", "C5", "C6", "C9",
						"CA", "CB", "CC", "CD", "CE", "CF", "D0", "D2", "D5", "D7",
						"DC", "DE", "E1"
					};
					for (int num = 0; num < list.Count; num++)
					{
						list[num] = SharedSettings.Current.Mode01Prefix + list[num];
					}
					list.AddRange(new string[21]
					{
						"22F501", "22F502", "22F503", "22F504", "22F505", "22F506", "22F507", "22F508", "22F509", "22F50A",
						"22F50B", "22F50C", "22F50D", "22F50E", "22F50F", "22F510", "22F15B", "22F15C", "22F15E", "22F524",
						"22F525"
					});
					string[] second = (from pID3 in CurrentCarData.LiveDataPIDs
						where pID3.IsAvailable && (pID3 is IPIDFloatValue || pID3 is IPIDWithStringValue)
						select pID3.Command).ToArray();
					List<string> pidList = list.Intersect(second).ToList();
					await CheckPidsByTestings(pidList);
					if ((CurrentELMFormat == ELMFormat.CAN11bit || CurrentELMFormat == ELMFormat.CAN29bit) && (SharedSettings.Current.SelectedBrand == "Nissan" || SharedSettings.Current.SelectedBrand == "Infiniti") && SharedSettings.Current.AddNissanConsult3Pids)
					{
						string ecm_header = "7E0";
						if (CurrentELMFormat == ELMFormat.CAN29bit)
						{
							ecm_header = "DA15F1";
						}
						OBDRequest request = new OBDRequest("10C0", ecm_header, "", "", Repeat: false);
						OBDRequest req = new OBDRequest("1081", ecm_header, "", "", Repeat: false);
						if (SharedSettings.Current.NissanConsult3OpenCloseSession)
						{
							await SendRequest(request);
							await ReadData();
						}
						await CheckSupportedPIDsClassicTestV2("2211{0}", ecm_header);
						await CheckSupportedPIDsClassicTestV2("2212{0}", ecm_header);
						await CheckSupportedPIDsClassicTestV2("2213{0}", ecm_header);
						if (SharedSettings.Current.NissanConsult3OpenCloseSession)
						{
							await SendRequest(req);
							await ReadData();
						}
						try
						{
							PID mafpid = CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID3) => pID3.Role == Roles.MAF && pID3.Command == "221209");
							if (mafpid != null && !mafpid.IsAvailable)
							{
								List<OBDRequest> list2 = new List<OBDRequest>(1);
								LiveDataPIDModel.GetRequests(mafpid, list2);
								if (list2.Count > 0)
								{
									OBDRequest req2 = list2[0];
									CurrentCarData.ShouldSetAsAvailable = true;
									await SendRequest(req2);
									if (await DecodeData(await ReadData(), req2))
									{
										mafpid.IsAvailable = true;
									}
								}
							}
						}
						catch (Exception)
						{
						}
						finally
						{
							CurrentCarData.ShouldSetAsAvailable = false;
						}
					}
				}
				await Task.Delay(500);
				CurrentCarData.InitializeCalculatedPIDs();
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		CurrentCarData.InitializeCalculatedPIDs();
		return true;
	}

	public async Task CheckSupportedPIDsClassicTestV2(string pid_template, string requestHeader = "", string beforeCommands = "", string afterCommands = "")
	{
		int idx = 0;
		bool finished;
		do
		{
			string command = string.Format(pid_template, idx.ToString("X2"));
			PID_SupportedPids pid = new PID_SupportedPids(command, CurrentCarData.LiveDataPIDs, requestHeader);
			OBDRequest req = new OBDRequest(command, requestHeader, beforeCommands, afterCommands, Repeat: false, pid);
			await SendRequest(req);
			string data = await ReadData();
			string[] reply_lines = FilterHexAndNewLineOnly(data).Split(line_splitter, StringSplitOptions.RemoveEmptyEntries);
			List<string> headers = GetHeaders(req.ResponseMarker, reply_lines, ELMFormat.Unknown);
			finished = true;
			foreach (string item in headers)
			{
				await DecodeData(data, req, item);
				if (pid.Value[pid.Value.Length - 1])
				{
					finished = false;
				}
			}
			idx += 32;
		}
		while (!finished);
	}

	public async Task CheckSupportedPIDsScanTest()
	{
		CurrentMode = OBDModes.Mode06;
		try
		{
			foreach (PID liveDataPID in CurrentCarData.LiveDataPIDs)
			{
				if (!(liveDataPID is CalculatedPIDV2) && !(liveDataPID is SensorPID))
				{
					liveDataPID.IsAvailable = false;
				}
			}
			List<string> list = (from pID in CurrentCarData.LiveDataPIDs
				where !(pID is CalculatedPIDV2) && !(pID is SensorPID) && !(pID is PID_SupportedPids) && !string.IsNullOrEmpty(pID.Command) && !pID.Command.StartsWith("09")
				select pID.Command).Distinct().ToList();
			if ((IsNissanConsult2Protocol && CurrentProtocolNumber == 11) || (IsNissanConsult2Protocol && CurrentProtocolNumber == 43 && !SharedSettings.Current.UseOBD2))
			{
				list = list.Where((string text) => text.Length > 4).ToList();
			}
			CurrentCarData.ShouldSetAsAvailable = true;
			await CheckPidsByTestings(list);
		}
		catch (Exception)
		{
		}
		finally
		{
			await Task.Delay(500);
			CurrentMode = OBDModes.Universal;
			CurrentCarData.ShouldSetAsAvailable = false;
		}
	}

	private async Task CheckPidsByTestings(List<string> pidList)
	{
		foreach (string pid in pidList)
		{
			OBDRequest req = new OBDRequest(pid, Repeat: false);
			await SendRequest(req);
			await DecodeData(await ReadData(), req);
			foreach (PID pID in req.PIDs)
			{
				if (pID is IPIDFloatValue && double.IsNaN((pID as IPIDFloatValue).Value))
				{
					pID.IsAvailable = false;
					LiveDataPIDModel.RemovePid(pID);
				}
				else if (pID is IPIDWithStringValue && (pID as IPIDWithStringValue).Value == "n/a")
				{
					pID.IsAvailable = false;
					LiveDataPIDModel.RemovePid(pID);
				}
				if (pID.IsAvailable)
				{
					LiveDataPIDModel.AddPid(pID, checkIfAlreadyContains: true);
				}
			}
		}
	}

	public async Task ChangeECU()
	{
		await Stop("ChangeECU");
		if (!(await CheckSupportedPIDsV2()))
		{
			OnDisconnectDetected(DisconnectReason.ELMStuck);
			return;
		}
		LiveDataPIDModel.UpdatePIDCollection(this);
		Start("FromChangeECU");
	}

	private void Pingrequest_ResponseReceived(OBDRequest request, string data)
	{
		if (data != null && !string.IsNullOrEmpty(data) && request != null && request.ResponseMarker != null && data.IndexOf(request.ResponseMarker) >= 0)
		{
			LastSuccessfulPing = stopwatch.Elapsed;
		}
	}

	public async Task<bool> CheckECUConnectionWhileRunning(bool ForceSendHeader = false)
	{
		TimeSpan elapsed = stopwatch.Elapsed;
		if ((elapsed - LastSuccessfulPing).TotalSeconds < 3.0)
		{
			return true;
		}
		if ((elapsed - LastReadTimeStamp).TotalSeconds < 3.0)
		{
			return true;
		}
		OBDRequest checkECUCommand;
		if (SharedSettings.Current.UseDefaultInit)
		{
			checkECUCommand = ((!IsNissanConsult2Protocol) ? new OBDRequest(SharedSettings.Current.Mode01Prefix + "00", "", "", "", Repeat: false) : new OBDRequest("221201", "", "", "", Repeat: false));
		}
		else
		{
			checkECUCommand = ((!string.IsNullOrEmpty(SharedSettings.Current.DetectECUConnectionPID)) ? new OBDRequest(SharedSettings.Current.DetectECUConnectionPID, GetDefaultHeader(), Repeat: false) : GetDefaultPidRequest());
		}
		bool _decodeResult = false;
		checkECUCommand.ResponseReceived += (OBDRequest req, string data) =>
		{
			if (!string.IsNullOrEmpty(data) && !string.IsNullOrEmpty(req.ResponseMarker) && req.ResponseMarker.Length >= 2)
			{
				string value = req.ResponseMarker.Substring(0, 2);
				string[] array = FilterHexAndNewLineOnly(data).Split(line_splitter);
				foreach (string text in array)
				{
					if (text != null && text.Length >= 7 && text.IndexOf(value, 5) >= 0)
					{
						_decodeResult = true;
						break;
					}
				}
			}
		};
		checkECUCommand.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (!_decodeResult)
			{
				_decodeResult = decodeResult;
			}
		};
		await Task.Delay(200);
		if (ForceSendHeader)
		{
			ELM327_LastSentHeader = GetDefaultHeader();
		}
		App.OBDReader.ReplaceQueue(new List<OBDRequest>(1) { checkECUCommand });
		await WaitForCommandQueue();
		bool flag = _decodeResult;
		if (!flag && !ForceSendHeader)
		{
			flag = await CheckECUConnectionWhileRunning(ForceSendHeader: true);
		}
		return flag;
	}

	public byte[] LineToByte(string line)
	{
		_ = line.Length;
		StringBuilder stringBuilder = new StringBuilder(line.Length);
		foreach (char c2 in line)
		{
			if (c2 != ' ')
			{
				if ((c2 < '0' || c2 > '9') && (c2 < 'A' || c2 > 'F') && (c2 < 'a' || c2 > 'f'))
				{
					break;
				}
				stringBuilder.Append(c2);
			}
		}
		return BitHelpers.ConvertHexToBytesX(stringBuilder.ToString());
	}

	private void DecodeToCANFrames(string data)
	{
	}
}
