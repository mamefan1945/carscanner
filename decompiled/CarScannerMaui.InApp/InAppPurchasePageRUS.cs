using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using CommunityToolkit.Maui.Behaviors;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Converters;
using Newtonsoft.Json;

namespace CarScannerMaui.InApp;

[XamlFilePath("InApp\\InAppPurchasePageRUS.xaml")]
public class InAppPurchasePageRUS : ContentPagePlus
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CActivateKeyV2Async_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public InAppPurchasePageRUS _003C_003E4__this;

		private TaskAwaiter<string> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			InAppPurchasePageRUS inAppPurchasePageRUS = _003C_003E4__this;
			try
			{
				TaskAwaiter<string> awaiter2;
				TaskAwaiter awaiter;
				string result;
				switch (num)
				{
				default:
					awaiter2 = inAppPurchasePageRUS.DisplayPromptAsync(Translate.GetString("rus_RestoreKeyTitle"), "", "OK", "Отмена").GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012d:
					awaiter.GetResult();
					goto end_IL_000e;
					IL_0095:
					result = awaiter2.GetResult();
					if (result != null)
					{
						result = result.ToUpperInvariant().Replace('O', '0');
						result = inAppPurchasePageRUS.e(result);
						if (result.Length != 27)
						{
							awaiter = inAppPurchasePageRUS.DisplayAlert("Ошибка", "Введите полный 27-символьный ключ активации, а не код из письма.", "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_012d;
						}
						inAppPurchasePageRUS._pendingRuKey2Key = result;
						inAppPurchasePageRUS.panelRuKey2Email.IsVisible = false;
						awaiter = inAppPurchasePageRUS.b(RuKeyV2Action.Activate).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPerformRuKey2ActionAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public InAppPurchasePageRUS _003C_003E4__this;

		public RuKeyV2Action action;

		public string code;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private TaskAwaiter<RuKeyV2Result> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			InAppPurchasePageRUS inAppPurchasePageRUS = _003C_003E4__this;
			try
			{
				if ((uint)num <= 11u)
				{
					goto IL_0035;
				}
				if (!inAppPurchasePageRUS._ruKey2Busy && !string.IsNullOrEmpty(inAppPurchasePageRUS._pendingRuKey2Key))
				{
					inAppPurchasePageRUS._ruKey2Busy = true;
					goto IL_0035;
				}
				goto end_IL_000e;
				IL_0035:
				try
				{
					TaskAwaiter awaiter;
					if ((uint)num > 10u)
					{
						if (num == 11)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0952;
						}
						_003C_003E7__wrap2 = 0;
					}
					try
					{
						TaskAwaiter<RuKeyV2Result> awaiter2;
						RuKeyV2Result result;
						switch (num)
						{
						default:
							awaiter2 = (PlatformHelper.DroidService?.RuKeyActivatorV2_CheckAsync(inAppPurchasePageRUS._pendingRuKey2Key, action, code)).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_00ed;
						case 0:
							awaiter2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_00ed;
						case 1:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0387;
						case 2:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_03f0;
						case 3:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0483;
						case 4:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0533;
						case 5:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_05a5;
						case 6:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0617;
						case 7:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0745;
						case 8:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_07bc;
						case 9:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0834;
						case 10:
							{
								awaiter = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
								break;
							}
							IL_053f:
							awaiter = inAppPurchasePageRUS.DisplayAlert("Ошибка", "Превышено число попыток. Дождитесь истечения кода.", "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_05a5;
							IL_03f0:
							awaiter.GetResult();
							goto end_IL_004a;
							IL_0617:
							awaiter.GetResult();
							inAppPurchasePageRUS.entryRuKey2Code.IsVisible = false;
							inAppPurchasePageRUS.btnRuKey2Confirm.IsVisible = false;
							inAppPurchasePageRUS.btnRuKey2Retry.Text = "Запросить новый код";
							inAppPurchasePageRUS.btnRuKey2Retry.IsVisible = true;
							goto end_IL_004a;
							IL_05a5:
							awaiter.GetResult();
							goto end_IL_004a;
							IL_00ed:
							result = awaiter2.GetResult();
							switch (result.Status)
							{
							case "VALID":
							case "ACTIVATED":
								break;
							case "KEY_ROTATED":
								goto IL_03fc;
							case "EMAIL_REQUIRED":
								inAppPurchasePageRUS.c(result);
								goto end_IL_004a;
							case "INVALID_CONFIRMATION_CODE":
								goto IL_049b;
							case "EMAIL_CODE_LOCKED":
								goto IL_053f;
							case "CONFIRMATION_EXPIRED":
								goto IL_05b1;
							case "EMAIL_PENDING_OTHER_DEVICE":
								inAppPurchasePageRUS.d(result, "Код подтверждения уже запрошен для другого устройства. Попробуйте повторно после истечения срока его действия.");
								goto end_IL_004a;
							case "EMAIL_RATE_LIMITED":
							{
								long? retryAfter = result.RetryAfter;
								string text;
								if (retryAfter.HasValue)
								{
									long valueOrDefault = retryAfter.GetValueOrDefault();
									text = "Повторите после " + DateTimeOffset.FromUnixTimeSeconds(valueOrDefault).ToLocalTime().ToString("g");
								}
								else
								{
									text = "Повторите позднее.";
								}
								inAppPurchasePageRUS.d(result, "Достигнут лимит отправки писем. " + text);
								goto end_IL_004a;
							}
							case "EMAIL_UNAVAILABLE":
								inAppPurchasePageRUS.d(result, "Для ключа отсутствует действительный email. Обычный перенос доступен, если остались активации.");
								goto end_IL_004a;
							case "ACTIVATION_LIMIT_REACHED":
								goto IL_06da;
							case "INVALID_KEY":
							case "EXPIRED":
								goto IL_0751;
							case "CONNECTION_ERROR":
								goto IL_07c8;
							default:
								goto IL_083d;
							}
							inAppPurchasePageRUS.panelRuKey2Email.IsVisible = false;
							awaiter = inAppPurchasePageRUS.DisplayAlert("Успешно", "Лицензия Car Scanner Rus Pro активирована. Осталось переносов: " + (result.ActivationsLeft?.ToString() ?? "—"), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0387;
							IL_083d:
							awaiter = inAppPurchasePageRUS.DisplayAlert("Ошибка", "Активация не выполнена (" + result.Status + ").", "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 10);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							break;
							IL_0533:
							awaiter.GetResult();
							goto end_IL_004a;
							IL_07c8:
							awaiter = inAppPurchasePageRUS.DisplayAlert("Ошибка", Translate.GetString("rus_ErrorConnectionFail"), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 9);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0834;
							IL_03fc:
							inAppPurchasePageRUS.panelRuKey2Email.IsVisible = false;
							awaiter = inAppPurchasePageRUS.DisplayAlert("Новый ключ активации", string.IsNullOrWhiteSpace(result.Message) ? "Для вашей лицензии выпущен новый ключ. Проверьте электронную почту, указанную при покупке." : result.Message, "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0483;
							IL_0834:
							awaiter.GetResult();
							goto end_IL_004a;
							IL_0751:
							awaiter = inAppPurchasePageRUS.DisplayAlert("Ошибка", Translate.GetString("rus_ErrorKeyNotValid"), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 8);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_07bc;
							IL_0483:
							awaiter.GetResult();
							goto end_IL_004a;
							IL_07bc:
							awaiter.GetResult();
							goto end_IL_004a;
							IL_06da:
							awaiter = inAppPurchasePageRUS.DisplayAlert("Ошибка", Translate.GetString("rus_ErrorKeyNoActivationsLeft"), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 7);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0745;
							IL_0387:
							awaiter.GetResult();
							if (App.GetCurrentPage() == inAppPurchasePageRUS)
							{
								awaiter = AppNavigation.GoBackAsync().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_03f0;
							}
							goto end_IL_004a;
							IL_0745:
							awaiter.GetResult();
							goto end_IL_004a;
							IL_05b1:
							awaiter = inAppPurchasePageRUS.DisplayAlert("Код недействителен", "Срок действия кода истёк. Запросите новый код.", "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 6);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0617;
							IL_049b:
							awaiter = inAppPurchasePageRUS.DisplayAlert("Ошибка", "Неверный код. Осталось попыток: " + (result.AttemptsLeft?.ToString() ?? "—"), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0533;
						}
						awaiter.GetResult();
						end_IL_004a:;
					}
					catch (Exception ex)
					{
						_003C_003E7__wrap1 = ex;
						_003C_003E7__wrap2 = 1;
					}
					int num2 = _003C_003E7__wrap2;
					if (num2 == 1)
					{
						_ = (Exception)_003C_003E7__wrap1;
						awaiter = inAppPurchasePageRUS.DisplayAlert("Ошибка", Translate.GetString("rus_ErrorConnectionFail"), "OK").GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 11);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0952;
					}
					goto IL_0959;
					IL_0952:
					awaiter.GetResult();
					goto IL_0959;
					IL_0959:
					_003C_003E7__wrap1 = null;
				}
				finally
				{
					if (num < 0)
					{
						inAppPurchasePageRUS._ruKey2Busy = false;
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

	private string? _pendingRuKey2Key;

	private bool _ruKey2Busy;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout contentStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbPurchaseDetailsShort;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label eulaLinkLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private TapGestureRecognizer eulaLabelTapped;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox EulaSwitch;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnRestore;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelRuKey2Email;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lblRuKey2Email;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Entry entryRuKey2Code;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnRuKey2Confirm;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnRuKey2Transfer;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnRuKey2Retry;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelNewStylePurchaseButtons;

	[AsyncStateMachine(typeof(_003CActivateKeyV2Async_003Ed__2))]
	[BabelProtect]
	private Task a()
	{
		_003CActivateKeyV2Async_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = ah.z(113);
			int num2 = -4;
			while (true)
			{
				num2 ^= 0x6C;
				while (true)
				{
					IL_003a:
					int num3 = af.d(91);
					while (true)
					{
						switch (num3 ^ 0x77)
						{
						case 117:
							break;
						default:
							goto IL_003a;
						case 115:
							goto IL_0044;
						case 116:
							goto IL_005d;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case -112:
							break;
						default:
							goto IL_0059;
						case -114:
							goto IL_006b;
						case -113:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006b:
						switch (num)
						{
						case -113:
							goto IL_009b;
						case -112:
							goto IL_00b1;
						case -111:
							goto IL_00c6;
						case -110:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = -29;
						break;
						IL_00c6:
						stateMachine._003C_003E4__this = this;
						num = -31;
						goto IL_0012;
						IL_00b1:
						stateMachine._003C_003E1__state = -1;
						num = af.c(71);
						goto IL_0012;
						IL_009b:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -29;
						goto IL_0012;
						IL_005d:
						num2 = ah.z(107);
						num3 = 2;
						continue;
						IL_0059:
						num3 = 3;
						continue;
						IL_0012:
						num ^= 0x71;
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

	[AsyncStateMachine(typeof(_003CPerformRuKey2ActionAsync_003Ed__3))]
	[BabelProtect]
	private Task b(RuKeyV2Action action, string? code = null)
	{
		_003CPerformRuKey2ActionAsync_003Ed__3 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.d(88);
			int num2 = 8;
			while (true)
			{
				num2 ^= 0x77;
				while (true)
				{
					IL_003a:
					int num3 = al.ab(74);
					while (true)
					{
						switch (num3 ^ 0x77)
						{
						case 118:
							break;
						default:
							goto IL_003a;
						case 116:
							goto IL_0044;
						case 117:
							goto IL_0050;
						}
						break;
						IL_0050:
						switch (num2)
						{
						case 127:
							break;
						default:
							goto IL_0065;
						case 125:
							goto IL_006b;
						case 126:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006b:
						switch (num)
						{
						case -115:
							goto IL_00a5;
						case -114:
							goto IL_00ba;
						case -113:
							goto IL_00ca;
						case -112:
							goto IL_00da;
						case -111:
							goto IL_00f0;
						case -110:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 9;
						break;
						IL_00f0:
						stateMachine._003C_003E1__state = -1;
						num = -22;
						goto IL_0012;
						IL_00da:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = -24;
						goto IL_0012;
						IL_00ca:
						stateMachine.action = action;
						num = -9;
						goto IL_0012;
						IL_00ba:
						stateMachine._003C_003E4__this = this;
						num = -11;
						goto IL_0012;
						IL_00a5:
						stateMachine.code = code;
						num = af.e(117);
						goto IL_0012;
						IL_0044:
						num2 = af.d(86);
						num3 = 1;
						continue;
						IL_0065:
						num3 = 3;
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

	[BabelProtect]
	private void c(RuKeyV2Result result)
	{
		panelRuKey2Email.IsVisible = true;
		lblRuKey2Email.Text = af.a(23523) + (((string.IsNullOrWhiteSpace(result.MaskedEmail) ? 1 : 0) != 0) ? af.a(23337) : result.MaskedEmail) + af.a(23417);
		long? codeExpiresAt = result.CodeExpiresAt;
		if (codeExpiresAt.HasValue && 0 == 0)
		{
			long valueOrDefault = codeExpiresAt.GetValueOrDefault();
			Label label = lblRuKey2Email;
			label.Text = label.Text + af.a(23420) + DateTimeOffset.FromUnixTimeSeconds(valueOrDefault).ToLocalTime().ToString(af.a(23370)) + af.a(23417);
		}
		entryRuKey2Code.IsVisible = true;
		while (true)
		{
			int num = af.d(89);
			int num2 = -4;
			while (true)
			{
				num2 ^= 0x77;
				while (true)
				{
					IL_00ff:
					int num3 = af.d(105);
					while (true)
					{
						switch (num3 ^ 0x77)
						{
						case -117:
							break;
						default:
							goto IL_00ff;
						case -119:
							goto IL_010a;
						case -118:
							goto IL_0119;
						}
						break;
						IL_0119:
						switch (num2)
						{
						case -117:
							break;
						default:
							goto IL_012f;
						case -119:
							goto IL_0137;
						case -118:
							goto end_IL_00d9;
						}
						goto IL_00d2;
						IL_0137:
						switch (num)
						{
						case 116:
							goto IL_0173;
						case 117:
							goto IL_018c;
						case 118:
							goto IL_01a0;
						case 119:
							goto IL_01b7;
						case 120:
							return;
						}
						num2 = -3;
						break;
						IL_01b7:
						btnRuKey2Transfer.IsVisible = result.CanTransfer;
						num = 9;
						goto IL_00d2;
						IL_01a0:
						entryRuKey2Code.Text = string.Empty;
						num = 5;
						goto IL_00d2;
						IL_018c:
						btnRuKey2Confirm.IsVisible = true;
						num = 10;
						goto IL_00d2;
						IL_0173:
						btnRuKey2Retry.IsVisible = false;
						num = af.e(119);
						goto IL_00d2;
						IL_010a:
						num2 = af.c(71);
						num3 = -4;
						continue;
						IL_012f:
						num3 = -2;
						continue;
						IL_00d2:
						num ^= 0x7D;
						goto IL_010a;
					}
					break;
				}
				continue;
				end_IL_00d9:
				break;
			}
		}
	}

	[BabelProtect]
	private void d(RuKeyV2Result result, string message)
	{
		panelRuKey2Email.IsVisible = true;
		while (true)
		{
			int num = af.c(64);
			int num2 = -10;
			while (true)
			{
				num2 ^= 0x78;
				while (true)
				{
					IL_0037:
					int num3 = af.d(105);
					while (true)
					{
						switch (num3 ^ 0x79)
						{
						case -123:
							break;
						default:
							goto IL_0037;
						case -125:
							goto IL_0041;
						case -124:
							goto IL_004e;
						}
						break;
						IL_004e:
						switch (num2)
						{
						case -114:
							break;
						default:
							goto IL_0063;
						case -116:
							goto end_IL_0016;
						case -115:
							goto IL_0077;
						}
						goto IL_000f;
						IL_0077:
						switch (num)
						{
						case 122:
							goto IL_00a5;
						case 123:
							goto IL_00b8;
						case 124:
							goto IL_00d0;
						case 125:
							goto IL_00e3;
						case 126:
							goto IL_00f6;
						case 127:
							return;
						}
						num2 = -12;
						break;
						IL_00f6:
						entryRuKey2Code.IsVisible = false;
						num = af.c(59);
						goto IL_000f;
						IL_00e3:
						lblRuKey2Email.Text = message;
						num = 2;
						goto IL_000f;
						IL_00d0:
						btnRuKey2Confirm.IsVisible = false;
						num = 7;
						goto IL_000f;
						IL_00b8:
						btnRuKey2Transfer.IsVisible = result.CanTransfer;
						num = 6;
						goto IL_000f;
						IL_00a5:
						btnRuKey2Retry.IsVisible = true;
						num = 3;
						goto IL_000f;
						IL_0041:
						num2 = af.d(104);
						num3 = -4;
						continue;
						IL_0063:
						num3 = -6;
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

	private async void btnRuKey2Confirm_Clicked(object sender, EventArgs e)
	{
		string text = (entryRuKey2Code.Text ?? "").Trim();
		if (text.Length != 6 || !text.All((char c2) => c2 >= '0' && c2 <= '9'))
		{
			await DisplayAlert("Ошибка", "Введите шестизначный код подтверждения.", "OK");
		}
		else
		{
			await b(RuKeyV2Action.ActivateEmailConfirm, text);
		}
	}

	private async void btnRuKey2Transfer_Clicked(object sender, EventArgs e)
	{
		if (await DisplayAlert("Перенос лицензии", "Активировать на этом устройстве и потратить один доступный перенос?", "Использовать перенос", "Отмена"))
		{
			await b(RuKeyV2Action.ActivateTransfer);
		}
	}

	private async void btnRuKey2Retry_Clicked(object sender, EventArgs e)
	{
		await b(RuKeyV2Action.Activate);
	}

	public InAppPurchasePageRUS()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageRUS.xaml.cs", 13);
		InitializeComponent();
		LoadProducts();
	}

	private void ContentPage_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageRUS.xaml.cs", 20);
	}

	private async Task LoadProducts()
	{
		LifecycleLogger.LogFire("LoadProducts", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageRUS.xaml.cs", 25);
		await Task.Run(async () =>
		{
			try
			{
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
					panelNewStylePurchaseButtons.Children.Clear();
					for (int num = 0; num < prices.Length; num++)
					{
						string arg = prices[num];
						string title = string.Format(purchaseBtnLabel, arg);
						SettingsButton settingsButton = new SettingsButton
						{
							Style = (EulaSwitch.Value ? ((Style)Application.Current.Resources["ApplySettingsButton"]) : ((Style)Application.Current.Resources["DisabledSettingsButton"])),
							ClassId = (num + 1).ToString(),
							Title = title,
							IsEnabled = EulaSwitch.Value
						};
						settingsButton.Tapped += btnPurchase_Clicked;
						panelNewStylePurchaseButtons.Children.Add(settingsButton);
					}
					lbPurchaseDetailsShort.Text = purchaseDetailsShort;
				});
			}
			catch (Exception)
			{
				MainThread.BeginInvokeOnMainThread(async () =>
				{
					await DisplayAlert("Ошибка!", Translate.GetString("rus_ErrorConnectionFail"), "OK");
					if (App.GetCurrentPage() == this)
					{
						await AppNavigation.GoBackAsync();
					}
				});
			}
		});
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageRUS.xaml.cs", 79);
		return base.OnBackButtonPressed();
	}

	private async void eulaLabelTapped_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("eulaLabelTapped_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageRUS.xaml.cs", 85);
		try
		{
			await Launcher.OpenAsync("https://ru.carscanner.info/eula/");
		}
		catch
		{
		}
	}

	private void EulaSwitch_CheckedChanged(object sender, CheckedChangedEventArgs e)
	{
		foreach (IView child in panelNewStylePurchaseButtons.Children)
		{
			if (child is View view)
			{
				if (!EulaSwitch.Value)
				{
					view.Style = (Style)Application.Current.Resources["DisabledSettingsButton"];
				}
				else
				{
					view.Style = (Style)Application.Current.Resources["ApplySettingsButton"];
				}
				view.IsEnabled = EulaSwitch.Value;
			}
		}
		if (!EulaSwitch.Value)
		{
			btnRestore.Style = (Style)Application.Current.Resources["DisabledSettingsButton"];
		}
		else
		{
			btnRestore.Style = (Style)Application.Current.Resources["ApplySettingsButton"];
		}
	}

	[BabelStringEncryption]
	private async void btnPurchase_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPurchase_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\InAppPurchasePageRUS.xaml.cs", 122);
		SettingsButton btn = (SettingsButton)sender;
		btn.IsEnabled = false;
		string price_level = btn.ClassId;
		string email = await DisplayPromptAsync(Translate.GetString("rus_PurchaseRequestTitle"), Translate.GetString("rus_PurchaseRequestText"), "OK", "Отмена", null, -1, Keyboard.Email);
		if (email != null)
		{
			email = email.Trim();
			if (!IsValidEmail(email))
			{
				await DisplayAlert("Ошибка!", Translate.GetString("rus_WrongEmailFormatText"), "OK");
			}
			else if (await DisplayAlert(Translate.GetString("rus_ConfirmEmailTitle"), string.Format(Translate.GetString("rus_ConfirmEmailText"), email), "Да", "Нет"))
			{
				string text = "client_email=" + email + "&price_level=" + price_level;
				text = "https://ru.carscanner.info/purchase/?action=purchasev2&" + text;
				try
				{
					await Launcher.OpenAsync(text);
				}
				catch
				{
				}
			}
		}
		btn.IsEnabled = true;
	}

	private bool IsValidEmail(string email)
	{
		string text = email.Trim();
		if (text.EndsWith("."))
		{
			return false;
		}
		try
		{
			return new MailAddress(email).Address == text;
		}
		catch
		{
			return false;
		}
	}

	[BabelProtect]
	private string e(string input)
	{
		string text = af.a(22760);
		char value = default;
		int num4 = default;
		StringBuilder stringBuilder = default;
		string text2 = default;
		while (true)
		{
			int num = af.d(88);
			int num2 = 11;
			while (true)
			{
				num2 ^= 0x7D;
				while (true)
				{
					IL_003d:
					int num3 = af.e(118);
					while (true)
					{
						switch (num3 ^ 0x77)
						{
						case -121:
							break;
						default:
							goto IL_003d;
						case -123:
							goto IL_0048;
						case -122:
							goto IL_0064;
						}
						break;
						IL_0048:
						switch (num2)
						{
						case 118:
							break;
						default:
							goto IL_005e;
						case 116:
							goto end_IL_0017;
						case 117:
							goto IL_0084;
						}
						goto IL_000e;
						IL_0084:
						switch (num)
						{
						case -117:
							goto IL_00b8;
						case -116:
							goto IL_00c3;
						case -115:
							goto IL_00d4;
						case -114:
							if (text.IndexOf(value) >= 0)
							{
								goto IL_00f1;
							}
							goto IL_011f;
						case -113:
							goto IL_00ff;
						case -112:
							if (num4 != 0)
							{
								goto IL_010d;
							}
							goto IL_0123;
						case -111:
							{
								stringBuilder.Append(value);
								goto IL_011f;
							}
							IL_011f:
							num4++;
							goto IL_0123;
							IL_0123:
							if (num4 >= text2.Length)
							{
								return stringBuilder.ToString();
							}
							goto IL_00d4;
						}
						num2 = 9;
						break;
						IL_010d:
						num = -11;
						goto IL_000e;
						IL_00ff:
						text2 = input;
						num = -13;
						goto IL_000e;
						IL_00f1:
						num = af.e(123);
						goto IL_000e;
						IL_00d4:
						value = text2[num4];
						num = -10;
						goto IL_000e;
						IL_00c3:
						stringBuilder = new StringBuilder(25);
						num = -9;
						goto IL_000e;
						IL_00b8:
						num4 = 0;
						num = -24;
						goto IL_000e;
						IL_0064:
						num2 = af.d(89);
						num3 = -16;
						continue;
						IL_005e:
						num3 = -15;
						continue;
						IL_000e:
						num ^= 0x78;
						goto IL_0064;
					}
					break;
				}
				continue;
				end_IL_0017:
				break;
			}
		}
	}

	private async void btnRestore_Clicked(object sender, EventArgs e)
	{
		await a();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("contentStack")]
	[MemberNotNull("lbPurchaseDetailsShort")]
	[MemberNotNull("eulaLinkLabel")]
	[MemberNotNull("eulaLabelTapped")]
	[MemberNotNull("EulaSwitch")]
	[MemberNotNull("btnRestore")]
	[MemberNotNull("panelRuKey2Email")]
	[MemberNotNull("lblRuKey2Email")]
	[MemberNotNull("entryRuKey2Code")]
	[MemberNotNull("btnRuKey2Confirm")]
	[MemberNotNull("btnRuKey2Transfer")]
	[MemberNotNull("btnRuKey2Retry")]
	[MemberNotNull("panelNewStylePurchaseButtons")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		IconTintColorBehavior iconTintColorBehavior = new IconTintColorBehavior();
		Image image = new Image();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		Label label3 = new Label();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension2 = new TranslateExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Label label4 = new Label();
		Label label5 = new Label();
		Entry entry = new Entry();
		Button button = new Button();
		Button button2 = new Button();
		Button button3 = new Button();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Span span = new Span();
		Span span2 = new Span();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label6 = new Label();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		InAppPurchasePageRUS inAppPurchasePageRUS;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(inAppPurchasePageRUS = this) ?? new NameScope());
		NameScope.SetNameScope(inAppPurchasePageRUS, nameScope);
		scrollView.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("contentStack", (object)verticalStackLayout3);
		if (verticalStackLayout3.StyleId == null)
		{
			verticalStackLayout3.StyleId = "contentStack";
		}
		image.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbPurchaseDetailsShort", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "lbPurchaseDetailsShort";
		}
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("eulaLinkLabel", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "eulaLinkLabel";
		}
		tapGestureRecognizer.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("eulaLabelTapped", (object)tapGestureRecognizer);
		if (tapGestureRecognizer.StyleId == null)
		{
			tapGestureRecognizer.StyleId = "eulaLabelTapped";
		}
		settingsCheckBox.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("EulaSwitch", (object)settingsCheckBox);
		if (settingsCheckBox.StyleId == null)
		{
			settingsCheckBox.StyleId = "EulaSwitch";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRestore", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnRestore";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelRuKey2Email", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "panelRuKey2Email";
		}
		label4.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lblRuKey2Email", (object)label5);
		if (label5.StyleId == null)
		{
			label5.StyleId = "lblRuKey2Email";
		}
		entry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryRuKey2Code", (object)entry);
		if (entry.StyleId == null)
		{
			entry.StyleId = "entryRuKey2Code";
		}
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRuKey2Confirm", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnRuKey2Confirm";
		}
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRuKey2Transfer", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnRuKey2Transfer";
		}
		button3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRuKey2Retry", (object)button3);
		if (button3.StyleId == null)
		{
			button3.StyleId = "btnRuKey2Retry";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelNewStylePurchaseButtons", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "panelNewStylePurchaseButtons";
		}
		label6.transientNamescope = nameScope;
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		contentStack = verticalStackLayout3;
		lbPurchaseDetailsShort = label2;
		eulaLinkLabel = label3;
		eulaLabelTapped = tapGestureRecognizer;
		EulaSwitch = settingsCheckBox;
		btnRestore = settingsButton;
		panelRuKey2Email = verticalStackLayout;
		lblRuKey2Email = label5;
		entryRuKey2Code = entry;
		btnRuKey2Confirm = button;
		btnRuKey2Transfer = button2;
		btnRuKey2Retry = button3;
		panelNewStylePurchaseButtons = verticalStackLayout2;
		inAppPurchasePageRUS.SetValue(Page.TitleProperty, "Car Scanner Rus Pro");
		inAppPurchasePageRUS.Loaded += inAppPurchasePageRUS.ContentPage_Loaded;
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		verticalStackLayout3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = verticalStackLayout3;
		array[1] = scrollView;
		array[2] = inAppPurchasePageRUS;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(18, 13)));
		object obj2 = staticResourceExtension12.ProvideValue(xamlServiceProvider);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		image.SetValue(Grid.RowProperty, 0);
		staticResourceExtension2.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = image;
		array2[1] = verticalStackLayout3;
		array2[2] = scrollView;
		array2[3] = inAppPurchasePageRUS;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, View.MarginProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 17)));
		object obj4 = staticResourceExtension13.ProvideValue(xamlServiceProvider2);
		image.SetValue(View.MarginProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(Thickness)obj4) : obj4);
		image.SetValue(Image.AspectProperty, Aspect.AspectFit);
		image.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		image.SetValue(Image.SourceProperty, ImageSource.FromFile("logo200.png"));
		image.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		appThemeBindingExtension.Dark = "White";
		appThemeBindingExtension.Light = "Black";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintColorBehavior, IconTintColorBehavior.TintColorProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 52)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		iconTintColorBehavior.SetBinding(IconTintColorBehavior.TintColorProperty, binding);
		((ICollection<Behavior>)image.GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)iconTintColorBehavior);
		verticalStackLayout3.Children.Add(image);
		label.SetValue(Grid.RowProperty, 1);
		staticResourceExtension3.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = label;
		array3[1] = verticalStackLayout3;
		array3[2] = scrollView;
		array3[3] = inAppPurchasePageRUS;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, Label.PaddingProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 17)));
		object obj6 = staticResourceExtension14.ProvideValue(xamlServiceProvider4);
		label.SetValue(Label.PaddingProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(Thickness)obj6) : obj6);
		label.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		translateExtension.Text = "inapp_CarScannerProAdvantages";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout3.Children.Add(label);
		staticResourceExtension4.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = label2;
		array4[1] = verticalStackLayout3;
		array4[2] = scrollView;
		array4[3] = inAppPurchasePageRUS;
		object obj7;
		xamlServiceProvider5.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, Label.PaddingProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 17)));
		object obj8 = staticResourceExtension15.ProvideValue(xamlServiceProvider5);
		label2.SetValue(Label.PaddingProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(Thickness)obj8) : obj8);
		label2.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		verticalStackLayout3.Children.Add(label2);
		label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label3.SetValue(Label.TextProperty, "Лицензионное соглашение");
		staticResourceExtension5.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = appThemeBindingExtension2;
		array5[1] = label3;
		array5[2] = verticalStackLayout3;
		array5[3] = scrollView;
		array5[4] = inAppPurchasePageRUS;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(44, 17)));
		object dark = staticResourceExtension16.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Dark = dark;
		staticResourceExtension6.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = appThemeBindingExtension2;
		array6[1] = label3;
		array6[2] = verticalStackLayout3;
		array6[3] = scrollView;
		array6[4] = inAppPurchasePageRUS;
		object obj10;
		xamlServiceProvider7.Add(typeFromHandle6, obj10 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(44, 17)));
		object light = staticResourceExtension17.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Light = light;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label3, Label.TextColorProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(44, 17)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider8);
		label3.SetBinding(Label.TextColorProperty, binding3);
		label3.SetValue(Label.TextDecorationsProperty, TextDecorations.Underline);
		tapGestureRecognizer.Tapped += inAppPurchasePageRUS.eulaLabelTapped_Tapped;
		label3.GestureRecognizers.Add(tapGestureRecognizer);
		verticalStackLayout3.Children.Add(label3);
		settingsCheckBox.SetValue(SettingsItemBase.TitleProperty, "Условия лицензионного соглашения прочитаны. Оплата является подтверждением принятия условий лицензионного соглашения");
		settingsCheckBox.CheckedChanged += inAppPurchasePageRUS.EulaSwitch_CheckedChanged;
		settingsCheckBox.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		settingsCheckBox.SetValue(SettingsCheckBox.ValueProperty, false);
		verticalStackLayout3.Children.Add(settingsCheckBox);
		translateExtension2.Text = "rus_ActivateKey";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding4);
		referenceExtension.Name = "EulaSwitch";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = bindingExtension;
		array7[1] = settingsButton;
		array7[2] = verticalStackLayout3;
		array7[3] = scrollView;
		array7[4] = inAppPurchasePageRUS;
		object obj11;
		xamlServiceProvider9.Add(typeFromHandle7, obj11 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj11);
		object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider9);
		bindingExtension.Source = source;
		bindingExtension.Path = "Value";
		bindingExtension.Mode = BindingMode.OneWay;
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider10.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver, typeof(InAppPurchasePageRUS).Assembly));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider10);
		settingsButton.SetBinding(VisualElement.IsEnabledProperty, binding5);
		settingsButton.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		staticResourceExtension7.Key = "DisabledSettingsButton";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "DisabledSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 4];
		array8[0] = settingsButton;
		array8[1] = verticalStackLayout3;
		array8[2] = scrollView;
		array8[3] = inAppPurchasePageRUS;
		object obj12;
		xamlServiceProvider11.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 17)));
		object obj13 = staticResourceExtension18.ProvideValue(xamlServiceProvider11);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj13 == null || !typeof(BindingBase).IsAssignableFrom(obj13.GetType())) ? obj13 : obj13);
		settingsButton.Tapped += inAppPurchasePageRUS.btnRestore_Clicked;
		verticalStackLayout3.Children.Add(settingsButton);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(15.0));
		verticalStackLayout.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		verticalStackLayout.SetValue(StackBase.SpacingProperty, 12.0);
		label4.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label4.SetValue(Label.FontSizeProperty, 18.0);
		label4.SetValue(Label.TextProperty, "Восстановление лицензии");
		verticalStackLayout.Children.Add(label4);
		label5.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		verticalStackLayout.Children.Add(label5);
		entry.SetValue(Entry.KeyboardProperty, new KeyboardTypeConverter().ConvertFromInvariantString("Numeric"));
		entry.SetValue(InputView.MaxLengthProperty, 6);
		entry.SetValue(Entry.PlaceholderProperty, "Шестизначный код из письма");
		verticalStackLayout.Children.Add(entry);
		button.Clicked += inAppPurchasePageRUS.btnRuKey2Confirm_Clicked;
		button.SetValue(Button.TextProperty, "Подтвердить код");
		verticalStackLayout.Children.Add(button);
		button2.Clicked += inAppPurchasePageRUS.btnRuKey2Transfer_Clicked;
		button2.SetValue(Button.TextProperty, "Потратить перенос лицензии");
		verticalStackLayout.Children.Add(button2);
		button3.Clicked += inAppPurchasePageRUS.btnRuKey2Retry_Clicked;
		button3.SetValue(Button.TextProperty, "Повторить проверку");
		verticalStackLayout.Children.Add(button3);
		verticalStackLayout3.Children.Add(verticalStackLayout);
		staticResourceExtension8.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 4];
		array9[0] = verticalStackLayout2;
		array9[1] = verticalStackLayout3;
		array9[2] = scrollView;
		array9[3] = inAppPurchasePageRUS;
		object obj14;
		xamlServiceProvider12.Add(typeFromHandle10, obj14 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(94, 72)));
		object obj15 = staticResourceExtension19.ProvideValue(xamlServiceProvider12);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj15 == null || !typeof(BindingBase).IsAssignableFrom(obj15.GetType())) ? obj15 : obj15);
		verticalStackLayout3.Children.Add(verticalStackLayout2);
		staticResourceExtension9.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 4];
		array10[0] = label6;
		array10[1] = verticalStackLayout3;
		array10[2] = scrollView;
		array10[3] = inAppPurchasePageRUS;
		object obj16;
		xamlServiceProvider13.Add(typeFromHandle11, obj16 = new SimpleValueTargetProvider(array10, Label.PaddingProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 20)));
		object obj17 = staticResourceExtension20.ProvideValue(xamlServiceProvider13);
		label6.SetValue(Label.PaddingProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? ((object)(Thickness)obj17) : obj17);
		span.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
		span.SetValue(Span.TextProperty, "ВАЖНО!");
		staticResourceExtension10.Key = "DarkError";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 7];
		array11[0] = appThemeBindingExtension3;
		array11[1] = span;
		array11[2] = formattedString;
		array11[3] = label6;
		array11[4] = verticalStackLayout3;
		array11[5] = scrollView;
		array11[6] = inAppPurchasePageRUS;
		object obj18;
		xamlServiceProvider14.Add(typeFromHandle12, obj18 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(101, 29)));
		object dark2 = staticResourceExtension21.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension3.Dark = dark2;
		staticResourceExtension11.Key = "LightError";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 7];
		array12[0] = appThemeBindingExtension3;
		array12[1] = span;
		array12[2] = formattedString;
		array12[3] = label6;
		array12[4] = verticalStackLayout3;
		array12[5] = scrollView;
		array12[6] = inAppPurchasePageRUS;
		object obj19;
		xamlServiceProvider15.Add(typeFromHandle13, obj19 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, inAppPurchasePageRUS));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(101, 29)));
		object light2 = staticResourceExtension22.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension3.Light = light2;
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		xamlServiceProvider16.Add(typeof(IProvideValueTarget), new ValueTargetProvider(span, Span.TextColorProperty));
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(101, 29)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider16);
		span.SetBinding(Span.TextColorProperty, binding6);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ЕСЛИ ВЫ НЕ ПОЛУЧИЛИ КЛЮЧ В ТЕЧЕНИЕ 15 МИНУТ ПОСЛЕ ОПЛАТЫ:");
		formattedString.Spans.Add(span2);
		span3.SetValue(Span.TextProperty, "1) Проверьте папку «Спам» или «Нежелательная почта» в вашем почтовом ящике, в 99% случаев письмо с ключом и инструкцией по активации именно там.\n2) Если Вам так и не поступило письмо с ключом активации, просто напишите мне на адрес электронной почты admin@carscanner.info с той почты, которую вы указали при покупке.");
		formattedString.Spans.Add(span3);
		label6.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout3.Children.Add(label6);
		scrollView.Content = verticalStackLayout3;
		inAppPurchasePageRUS.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
