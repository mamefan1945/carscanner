using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Converters;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\WelcomePage_RusActivation.xaml")]
public class WelcomePage_RusActivation : ContentPage
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPerformRuKey2ActionAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public WelcomePage_RusActivation _003C_003E4__this;

		public RuKeyV2Action action;

		public string code;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private RuKeyV2Result _003Cresult_003E5__4;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<RuKeyV2Result> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			WelcomePage_RusActivation welcomePage_RusActivation = _003C_003E4__this;
			try
			{
				if ((uint)num <= 14u)
				{
					goto IL_0037;
				}
				string pendingRuKey2Key = welcomePage_RusActivation._pendingRuKey2Key;
				if (!welcomePage_RusActivation._ruKey2Busy && !string.IsNullOrEmpty(pendingRuKey2Key))
				{
					welcomePage_RusActivation.SetRuKey2Busy(busy: true);
					goto IL_0037;
				}
				goto end_IL_000e;
				IL_0037:
				try
				{
					TaskAwaiter awaiter;
					if ((uint)num > 13u)
					{
						if (num == 14)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0b65;
						}
						_003C_003E7__wrap2 = 0;
					}
					try
					{
						TaskAwaiter<RuKeyV2Result> awaiter2;
						RuKeyV2Result result;
						RuKeyV2Result result2;
						long? retryAfter;
						string text;
						switch (num)
						{
						default:
						{
							IPlatformSpecificServiceDroid droidService = PlatformHelper.DroidService;
							if (droidService == null)
							{
								awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", Translate.GetString("rus_ErrorConnectionFail"), "OK").GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_00fe;
							}
							awaiter2 = droidService.RuKeyActivatorV2_CheckAsync(pendingRuKey2Key, action, code).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_016e;
						}
						case 0:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_00fe;
						case 1:
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_016e;
						case 2:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0426;
						case 3:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0485;
						case 4:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_04f3;
						case 5:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0555;
						case 6:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_05f2;
						case 7:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_06b7;
						case 8:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0734;
						case 9:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_07b2;
						case 10:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0927;
						case 11:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_09aa;
						case 12:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0a2d;
						case 13:
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
								goto IL_0ac0;
							}
							IL_07b2:
							awaiter.GetResult();
							welcomePage_RusActivation.panelRuKey2Email.IsVisible = true;
							welcomePage_RusActivation.lblRuKey2Email.Text = WithServerMessage(_003Cresult_003E5__4, "Срок действия кода истёк. Можно запросить новый код.");
							welcomePage_RusActivation.entryRuKey2Code.IsVisible = false;
							welcomePage_RusActivation.btnRuKey2Confirm.IsVisible = false;
							welcomePage_RusActivation.btnRuKey2Retry.Text = "Запросить новый код";
							welcomePage_RusActivation.btnRuKey2Retry.IsVisible = true;
							break;
							IL_060f:
							awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", WithServerMessage(_003Cresult_003E5__4, "Неверный код. Осталось попыток: " + (_003Cresult_003E5__4.AttemptsLeft?.ToString() ?? "—")), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 7);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_06b7;
							IL_00fe:
							awaiter.GetResult();
							goto end_IL_0037;
							IL_06c3:
							awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", WithServerMessage(_003Cresult_003E5__4, "Превышено число попыток. Дождитесь истечения кода."), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 8);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0734;
							IL_0734:
							awaiter.GetResult();
							break;
							IL_016e:
							result = awaiter2.GetResult();
							_003Cresult_003E5__4 = result;
							switch (_003Cresult_003E5__4.Status)
							{
							case "VALID":
							case "ACTIVATED":
								break;
							case "KEY_ROTATED":
								goto IL_0561;
							case "EMAIL_REQUIRED":
								goto IL_05fe;
							case "INVALID_CONFIRMATION_CODE":
								goto IL_060f;
							case "EMAIL_CODE_LOCKED":
								goto IL_06c3;
							case "CONFIRMATION_EXPIRED":
								goto IL_0740;
							case "EMAIL_PENDING_OTHER_DEVICE":
								goto IL_0819;
							case "EMAIL_RATE_LIMITED":
								goto IL_082f;
							case "EMAIL_UNAVAILABLE":
								goto IL_089a;
							case "ACTIVATION_LIMIT_REACHED":
								goto IL_08b0;
							case "INVALID_KEY":
							case "EXPIRED":
								goto IL_0933;
							case "CONNECTION_ERROR":
								goto IL_09b6;
							default:
								goto IL_0a39;
							}
							welcomePage_RusActivation.panelRuKey2Email.IsVisible = false;
							awaiter = welcomePage_RusActivation.DisplayAlert("Успешно", WithServerMessage(_003Cresult_003E5__4, "Лицензия Car Scanner Rus Pro активирована. Осталось переносов: " + (_003Cresult_003E5__4.ActivationsLeft?.ToString() ?? "—")), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0426;
							IL_0a39:
							awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", WithServerMessage(_003Cresult_003E5__4, "Активация не выполнена (" + _003Cresult_003E5__4.Status + ")."), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 13);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0ac0;
							IL_06b7:
							awaiter.GetResult();
							break;
							IL_0ac0:
							awaiter.GetResult();
							break;
							IL_09b6:
							awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", WithServerMessage(_003Cresult_003E5__4, Translate.GetString("rus_ErrorConnectionFail")), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 12);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0a2d;
							IL_05fe:
							welcomePage_RusActivation.d(_003Cresult_003E5__4);
							break;
							IL_0a2d:
							awaiter.GetResult();
							break;
							IL_0933:
							awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", WithServerMessage(_003Cresult_003E5__4, Translate.GetString("rus_ErrorKeyNotValid")), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 11);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_09aa;
							IL_0561:
							welcomePage_RusActivation.panelRuKey2Email.IsVisible = false;
							awaiter = welcomePage_RusActivation.DisplayAlert("Новый ключ активации", string.IsNullOrWhiteSpace(_003Cresult_003E5__4.Message) ? "Для вашей лицензии выпущен новый ключ. Проверьте электронную почту, указанную при покупке." : _003Cresult_003E5__4.Message, "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 6);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_05f2;
							IL_09aa:
							awaiter.GetResult();
							break;
							IL_08b0:
							awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", WithServerMessage(_003Cresult_003E5__4, Translate.GetString("rus_ErrorKeyNoActivationsLeft")), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 10);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0927;
							IL_0555:
							awaiter.GetResult();
							break;
							IL_0927:
							awaiter.GetResult();
							break;
							IL_089a:
							welcomePage_RusActivation.e(_003Cresult_003E5__4, "Для ключа отсутствует действительный email. Обычный перенос доступен, если остались активации.");
							break;
							IL_082f:
							result2 = _003Cresult_003E5__4;
							retryAfter = _003Cresult_003E5__4.RetryAfter;
							if (retryAfter.HasValue)
							{
								long valueOrDefault = retryAfter.GetValueOrDefault();
								text = "Повторите после " + DateTimeOffset.FromUnixTimeSeconds(valueOrDefault).ToLocalTime().ToString("g");
							}
							else
							{
								text = "Повторите позднее.";
							}
							welcomePage_RusActivation.e(result2, "Достигнут лимит отправки писем. " + text);
							break;
							IL_0426:
							awaiter.GetResult();
							awaiter = Task.Delay(100).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0485;
							IL_04f3:
							awaiter.GetResult();
							awaiter = Task.Delay(1000).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0555;
							IL_0485:
							awaiter.GetResult();
							if (App.GetCurrentPage() != welcomePage_RusActivation)
							{
								break;
							}
							awaiter = AppNavigation.GoToAsync(AppRoutes.WelcomePages.WelcomePage_AdapterInfo).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_04f3;
							IL_0819:
							welcomePage_RusActivation.e(_003Cresult_003E5__4, "Код подтверждения уже запрошен для другого устройства. Попробуйте повторно после истечения срока его действия.");
							break;
							IL_0740:
							awaiter = welcomePage_RusActivation.DisplayAlert("Код недействителен", WithServerMessage(_003Cresult_003E5__4, "Срок действия кода истёк. Запросите новый код."), "OK").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 9);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_07b2;
							IL_05f2:
							awaiter.GetResult();
							break;
						}
						_003Cresult_003E5__4 = null;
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
						awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", Translate.GetString("rus_ErrorConnectionFail"), "OK").GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 14);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0b65;
					}
					goto IL_0b6c;
					IL_0b65:
					awaiter.GetResult();
					goto IL_0b6c;
					IL_0b6c:
					_003C_003E7__wrap1 = null;
					end_IL_0037:;
				}
				finally
				{
					if (num < 0)
					{
						welcomePage_RusActivation.SetRuKey2Busy(busy: false);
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
	private struct _003CStartActivationAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public WelcomePage_RusActivation _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			WelcomePage_RusActivation welcomePage_RusActivation = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				}
				if (!welcomePage_RusActivation._ruKey2Busy)
				{
					string text = NormalizeKey(welcomePage_RusActivation.entryKey.Value);
					if (text.Length != 27)
					{
						awaiter = welcomePage_RusActivation.DisplayAlert("Ошибка", "Введите полный 27-символьный ключ активации, а не код из письма.", "OK").GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00a3;
					}
					welcomePage_RusActivation._pendingRuKey2Key = text;
					welcomePage_RusActivation.panelRuKey2Email.IsVisible = false;
					awaiter = welcomePage_RusActivation.c(RuKeyV2Action.Activate).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0115;
				}
				goto end_IL_000e;
				IL_0115:
				awaiter.GetResult();
				goto end_IL_000e;
				IL_00a3:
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

	private string? _pendingRuKey2Key;

	private bool _ruKey2Busy;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEntry entryKey;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnActivate;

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
	private SettingsButton btnSkip;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public WelcomePage_RusActivation()
	{
		InitializeComponent();
	}

	private async void btnSkip_Tapped(object sender, EventArgs e)
	{
		if (_ruKey2Busy)
		{
			return;
		}
		btnSkip.IsEnabled = false;
		try
		{
			await AppNavigation.GoToAsync(AppRoutes.WelcomePages.WelcomePage_AdapterInfo);
			await Task.Delay(1000);
		}
		finally
		{
			btnSkip.IsEnabled = true;
		}
	}

	[BabelProtect]
	private static string a(string input)
	{
		StringBuilder stringBuilder = new StringBuilder(27);
		char value = default;
		int num4 = default;
		string text = default;
		while (true)
		{
			int num = al.ac(94);
			int num2 = -1;
			while (true)
			{
				num2 ^= 0x5C;
				while (true)
				{
					IL_003a:
					int num3 = al.ac(92);
					while (true)
					{
						switch (num3 ^ 0x5E)
						{
						case 89:
							break;
						default:
							goto IL_003a;
						case 87:
							goto IL_0045;
						case 88:
							goto IL_0060;
						}
						break;
						IL_0045:
						switch (num2)
						{
						case -93:
							break;
						default:
							goto IL_005b;
						case -95:
							goto end_IL_0014;
						case -94:
							goto IL_007e;
						}
						goto IL_000b;
						IL_007e:
						switch (num)
						{
						case -85:
							goto IL_00ae;
						case -84:
							goto IL_00c4;
						case -83:
							if (af.a(23088).IndexOf(value) >= 0)
							{
								goto IL_00e2;
							}
							goto IL_010a;
						case -82:
							goto IL_00eb;
						case -81:
							if (num4 != 0)
							{
								goto IL_00f9;
							}
							goto IL_010e;
						case -80:
							{
								stringBuilder.Append(value);
								goto IL_010a;
							}
							IL_010a:
							num4++;
							goto IL_010e;
							IL_010e:
							if (num4 >= text.Length)
							{
								return stringBuilder.ToString();
							}
							goto IL_00ae;
						}
						num2 = -3;
						break;
						IL_00f9:
						num = -32;
						goto IL_000b;
						IL_00eb:
						num4 = 0;
						num = -28;
						goto IL_000b;
						IL_00e2:
						num = -5;
						goto IL_000b;
						IL_00c4:
						text = input;
						num = -27;
						goto IL_000b;
						IL_00ae:
						value = text[num4];
						num = al.ac(83);
						goto IL_000b;
						IL_0060:
						num2 = af.c(71);
						num3 = 7;
						continue;
						IL_005b:
						num3 = 6;
						continue;
						IL_000b:
						num ^= 0x4B;
						goto IL_0060;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private static string NormalizeKey(string? key)
	{
		return a((key ?? string.Empty).Trim().ToUpperInvariant().Replace('O', '0'));
	}

	private async void btnActivate_Tapped(object sender, EventArgs e)
	{
		await b();
	}

	[AsyncStateMachine(typeof(_003CStartActivationAsync_003Ed__7))]
	[BabelProtect]
	private Task b()
	{
		_003CStartActivationAsync_003Ed__7 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = al.ac(77);
			int num2 = 56;
			while (true)
			{
				num2 ^= 0x58;
				while (true)
				{
					IL_0037:
					int num3 = af.d(86);
					while (true)
					{
						switch (num3 ^ 0x5C)
						{
						case 88:
							break;
						default:
							goto IL_0037;
						case 86:
							goto IL_0041;
						case 87:
							goto IL_005b;
						}
						break;
						IL_0041:
						switch (num2)
						{
						case 96:
							break;
						default:
							goto IL_0056;
						case 94:
							goto end_IL_0016;
						case 95:
							goto IL_0076;
						}
						goto IL_000f;
						IL_0076:
						switch (num)
						{
						case 88:
							goto IL_0098;
						case 89:
							goto IL_00a7;
						case 90:
							goto IL_00b6;
						case 91:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 6;
						break;
						IL_00b6:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = al.ac(82);
						goto IL_000f;
						IL_00a7:
						stateMachine._003C_003E1__state = -1;
						num = 7;
						goto IL_000f;
						IL_0098:
						stateMachine._003C_003E4__this = this;
						num = 4;
						goto IL_000f;
						IL_005b:
						num2 = af.c(55);
						num3 = 4;
						continue;
						IL_0056:
						num3 = 11;
						continue;
						IL_000f:
						num ^= 0x5D;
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

	private void SetRuKey2Busy(bool busy)
	{
		_ruKey2Busy = busy;
		activityFrame.IsVisible = busy;
		entryKey.IsEnabled = !busy;
		btnActivate.IsEnabled = !busy;
		btnSkip.IsEnabled = !busy;
		entryRuKey2Code.IsEnabled = !busy;
		btnRuKey2Confirm.IsEnabled = !busy;
		btnRuKey2Transfer.IsEnabled = !busy;
		btnRuKey2Retry.IsEnabled = !busy;
	}

	private static string WithServerMessage(RuKeyV2Result result, string fallback)
	{
		string text = result.Message?.Trim();
		if (string.IsNullOrWhiteSpace(text) || string.Equals(text, fallback, StringComparison.OrdinalIgnoreCase))
		{
			return fallback;
		}
		return fallback + "\n" + text;
	}

	[AsyncStateMachine(typeof(_003CPerformRuKey2ActionAsync_003Ed__10))]
	[BabelProtect]
	private Task c(RuKeyV2Action action, string? code = null)
	{
		_003CPerformRuKey2ActionAsync_003Ed__10 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		while (true)
		{
			int num = af.d(86);
			int num2 = 7;
			while (true)
			{
				num2 ^= 0x5A;
				while (true)
				{
					IL_003a:
					int num3 = al.ab(73);
					while (true)
					{
						switch (num3 ^ 0x5A)
						{
						case -90:
							break;
						default:
							goto IL_003a;
						case -92:
							goto IL_0044;
						case -91:
							goto IL_0051;
						}
						break;
						IL_0051:
						switch (num2)
						{
						case 93:
							break;
						default:
							goto IL_0066;
						case 91:
							goto IL_006d;
						case 92:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 89:
							goto IL_00a6;
						case 90:
							goto IL_00b6;
						case 91:
							goto IL_00c6;
						case 92:
							goto IL_00db;
						case 93:
							goto IL_00f0;
						case 94:
							return stateMachine._003C_003Et__builder.Task;
						}
						num2 = 6;
						break;
						IL_00f0:
						stateMachine.code = code;
						num = 15;
						goto IL_0012;
						IL_00db:
						stateMachine._003C_003E4__this = this;
						num = al.ab(75);
						goto IL_0012;
						IL_00c6:
						stateMachine._003C_003Et__builder.Start(ref stateMachine);
						num = 8;
						goto IL_0012;
						IL_00b6:
						stateMachine.action = action;
						num = 11;
						goto IL_0012;
						IL_00a6:
						stateMachine._003C_003E1__state = -1;
						num = 13;
						goto IL_0012;
						IL_0044:
						num2 = af.c(64);
						num3 = -4;
						continue;
						IL_0066:
						num3 = -2;
						continue;
						IL_0012:
						num ^= 0x56;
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
	private void d(RuKeyV2Result result)
	{
		panelRuKey2Email.IsVisible = true;
		string text = af.a(23058) + (((string.IsNullOrWhiteSpace(result.MaskedEmail) ? 1 : 0) != 0) ? af.a(23128) : result.MaskedEmail) + af.a(23464);
		long? codeExpiresAt = result.CodeExpiresAt;
		if (codeExpiresAt.HasValue && 0 == 0)
		{
			long valueOrDefault = codeExpiresAt.GetValueOrDefault();
			text = text + af.a(23466) + DateTimeOffset.FromUnixTimeSeconds(valueOrDefault).ToLocalTime().ToString(af.a(23437)) + af.a(23464);
		}
		lblRuKey2Email.Text = WithServerMessage(result, text);
		while (true)
		{
			int num = al.ac(92);
			int num2 = 3;
			while (true)
			{
				num2 ^= 0x61;
				while (true)
				{
					IL_00eb:
					int num3 = af.d(97);
					while (true)
					{
						switch (num3 ^ 0x61)
						{
						case -103:
							break;
						default:
							goto IL_00eb;
						case -105:
							goto IL_00f6;
						case -104:
							goto IL_0112;
						}
						break;
						IL_00f6:
						switch (num2)
						{
						case 98:
							break;
						default:
							goto IL_010c;
						case 96:
							goto end_IL_00c5;
						case 97:
							goto IL_0131;
						}
						goto IL_00bc;
						IL_0131:
						switch (num)
						{
						case 92:
							goto IL_0160;
						case 93:
							goto IL_0179;
						case 94:
							goto IL_0192;
						case 95:
							goto IL_01a7;
						case 96:
							goto IL_01c1;
						case 97:
							return;
						}
						num2 = 1;
						break;
						IL_01c1:
						btnRuKey2Confirm.IsVisible = true;
						num = 10;
						goto IL_00bc;
						IL_01a7:
						btnRuKey2Retry.IsVisible = false;
						num = af.d(103);
						goto IL_00bc;
						IL_0192:
						entryRuKey2Code.IsVisible = true;
						num = 11;
						goto IL_00bc;
						IL_0179:
						btnRuKey2Transfer.IsVisible = result.CanTransfer;
						num = 8;
						goto IL_00bc;
						IL_0160:
						entryRuKey2Code.Text = string.Empty;
						num = 55;
						goto IL_00bc;
						IL_0112:
						num2 = af.c(59);
						num3 = -8;
						continue;
						IL_010c:
						num3 = -7;
						continue;
						IL_00bc:
						num ^= 0x57;
						goto IL_0112;
					}
					break;
				}
				continue;
				end_IL_00c5:
				break;
			}
		}
	}

	[BabelProtect]
	private void e(RuKeyV2Result result, string message)
	{
		panelRuKey2Email.IsVisible = true;
		while (true)
		{
			int num = af.d(100);
			int num2 = 1;
			while (true)
			{
				num2 ^= 0x68;
				while (true)
				{
					IL_003a:
					int num3 = af.d(96);
					while (true)
					{
						switch (num3 ^ 0x5F)
						{
						case 100:
							break;
						default:
							goto IL_003a;
						case 98:
							goto IL_0044;
						case 99:
							goto IL_005e;
						}
						break;
						IL_0044:
						switch (num2)
						{
						case 105:
							break;
						default:
							goto IL_0059;
						case 103:
							goto IL_006d;
						case 104:
							goto end_IL_0019;
						}
						goto IL_0012;
						IL_006d:
						switch (num)
						{
						case 104:
							goto IL_00aa;
						case 105:
							goto IL_00be;
						case 106:
							goto IL_00db;
						case 107:
							goto IL_00ef;
						case 108:
							goto IL_0103;
						case 109:
							goto IL_011c;
						case 110:
							return;
						}
						num2 = 0;
						break;
						IL_011c:
						lblRuKey2Email.Text = WithServerMessage(result, message);
						num = 8;
						goto IL_0012;
						IL_0103:
						btnRuKey2Transfer.IsVisible = result.CanTransfer;
						num = 9;
						goto IL_0012;
						IL_00ef:
						btnRuKey2Retry.IsVisible = true;
						num = 14;
						goto IL_0012;
						IL_00db:
						btnRuKey2Confirm.IsVisible = false;
						num = 12;
						goto IL_0012;
						IL_00be:
						btnRuKey2Retry.Text = af.a(23439);
						num = 11;
						goto IL_0012;
						IL_00aa:
						entryRuKey2Code.IsVisible = false;
						num = 10;
						goto IL_0012;
						IL_005e:
						num2 = af.d(101);
						num3 = 59;
						continue;
						IL_0059:
						num3 = 60;
						continue;
						IL_0012:
						num ^= 0x60;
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

	private async Task<bool> CheckPendingKeyAsync()
	{
		if (_ruKey2Busy || string.IsNullOrEmpty(_pendingRuKey2Key))
		{
			return false;
		}
		if (NormalizeKey(entryKey.Value) == _pendingRuKey2Key)
		{
			return true;
		}
		panelRuKey2Email.IsVisible = false;
		_pendingRuKey2Key = null;
		await DisplayAlert("Ключ изменён", "Вы изменили ключ активации. Нажмите «Активировать», чтобы проверить новый ключ.", "OK");
		return false;
	}

	private async void btnRuKey2Confirm_Clicked(object sender, EventArgs e)
	{
		if (await CheckPendingKeyAsync())
		{
			string text = (entryRuKey2Code.Text ?? string.Empty).Trim();
			if (text.Length != 6 || !text.All((char c2) => c2 >= '0' && c2 <= '9'))
			{
				await DisplayAlert("Ошибка", "Введите шестизначный код подтверждения.", "OK");
			}
			else
			{
				await c(RuKeyV2Action.ActivateEmailConfirm, text);
			}
		}
	}

	private async void btnRuKey2Transfer_Clicked(object sender, EventArgs e)
	{
		if (await CheckPendingKeyAsync() && await DisplayAlert("Перенос лицензии", "Активировать на этом устройстве и потратить один доступный перенос?", "Использовать перенос", "Отмена"))
		{
			await c(RuKeyV2Action.ActivateTransfer);
		}
	}

	private async void btnRuKey2Retry_Clicked(object sender, EventArgs e)
	{
		await b();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("entryKey")]
	[MemberNotNull("btnActivate")]
	[MemberNotNull("panelRuKey2Email")]
	[MemberNotNull("lblRuKey2Email")]
	[MemberNotNull("entryRuKey2Code")]
	[MemberNotNull("btnRuKey2Confirm")]
	[MemberNotNull("btnRuKey2Transfer")]
	[MemberNotNull("btnRuKey2Retry")]
	[MemberNotNull("btnSkip")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		Label label = new Label();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Label label2 = new Label();
		Label label3 = new Label();
		Entry entry = new Entry();
		Button button = new Button();
		Button button2 = new Button();
		Button button3 = new Button();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		WelcomePage_RusActivation welcomePage_RusActivation;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(welcomePage_RusActivation = this) ?? new NameScope());
		NameScope.SetNameScope(welcomePage_RusActivation, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)welcomePage_RusActivation);
		if (welcomePage_RusActivation.StyleId == null)
		{
			welcomePage_RusActivation.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryKey", (object)settingsLongTextEntry);
		if (settingsLongTextEntry.StyleId == null)
		{
			settingsLongTextEntry.StyleId = "entryKey";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnActivate", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnActivate";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelRuKey2Email", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "panelRuKey2Email";
		}
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lblRuKey2Email", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "lblRuKey2Email";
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
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSkip", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnSkip";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = welcomePage_RusActivation;
		entryKey = settingsLongTextEntry;
		btnActivate = settingsButton;
		panelRuKey2Email = verticalStackLayout;
		lblRuKey2Email = label3;
		entryRuKey2Code = entry;
		btnRuKey2Confirm = button;
		btnRuKey2Transfer = button2;
		btnRuKey2Retry = button3;
		btnSkip = settingsButton2;
		this.activityFrame = activityFrame;
		welcomePage_RusActivation.SetValue(Page.TitleProperty, "Car Scanner Rus Pro");
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowSpacingProperty, 4.0);
		scrollView.SetValue(Grid.RowProperty, 0);
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = scrollView;
		array[1] = grid;
		array[2] = welcomePage_RusActivation;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, ScrollView.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_RusActivation));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 13)));
		object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		scrollView.SetValue(ScrollView.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		verticalStackLayout2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
		staticResourceExtension2.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = verticalStackLayout2;
		array2[1] = scrollView;
		array2[2] = grid;
		array2[3] = welcomePage_RusActivation;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_RusActivation));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(15, 48)));
		object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label;
		array3[1] = verticalStackLayout2;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = welcomePage_RusActivation;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_RusActivation));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 21)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		label.SetValue(Label.TextProperty, "Если у Вас есть ключ активации для Car Scanner Rus, Вы можете сразу ввести его тут, либо сделать это позже на экране покупки");
		verticalStackLayout2.Children.Add(label);
		settingsLongTextEntry.SetValue(SettingsVerticalItemBase.TitleProperty, "Введите Ваш ключ активации:");
		settingsLongTextEntry.SetValue(SettingsVerticalItemBase.DescriptionProperty, "Активируя ключ вы подтверждаете согласие с условиями лицензионного соглашения");
		settingsLongTextEntry.SetValue(SettingsLongTextEntry.EntryPlaceholderProperty, "ABCDEFGHIJKLMNOPQRSTUVWXYZ");
		settingsLongTextEntry.SetValue(SettingsLongTextEntry.ValueProperty, "");
		verticalStackLayout2.Children.Add(settingsLongTextEntry);
		translateExtension.Text = "rus_ActivateKey";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding);
		settingsButton.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		staticResourceExtension4.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = settingsButton;
		array4[1] = verticalStackLayout2;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = welcomePage_RusActivation;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_RusActivation));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 21)));
		object obj8 = staticResourceExtension9.ProvideValue(xamlServiceProvider4);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		settingsButton.Tapped += welcomePage_RusActivation.btnActivate_Tapped;
		verticalStackLayout2.Children.Add(settingsButton);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(15.0));
		verticalStackLayout.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		verticalStackLayout.SetValue(StackBase.SpacingProperty, 12.0);
		label2.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label2.SetValue(Label.FontSizeProperty, 18.0);
		label2.SetValue(Label.TextProperty, "Подтверждение лицензии");
		verticalStackLayout.Children.Add(label2);
		label3.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		verticalStackLayout.Children.Add(label3);
		entry.SetValue(Entry.KeyboardProperty, new KeyboardTypeConverter().ConvertFromInvariantString("Numeric"));
		entry.SetValue(InputView.MaxLengthProperty, 6);
		entry.SetValue(Entry.PlaceholderProperty, "Шестизначный код из письма");
		verticalStackLayout.Children.Add(entry);
		button.Clicked += welcomePage_RusActivation.btnRuKey2Confirm_Clicked;
		button.SetValue(Button.TextProperty, "Подтвердить код");
		verticalStackLayout.Children.Add(button);
		button2.Clicked += welcomePage_RusActivation.btnRuKey2Transfer_Clicked;
		button2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		button2.SetValue(Button.TextProperty, "Потратить перенос лицензии");
		verticalStackLayout.Children.Add(button2);
		button3.Clicked += welcomePage_RusActivation.btnRuKey2Retry_Clicked;
		button3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		button3.SetValue(Button.TextProperty, "Повторить проверку");
		verticalStackLayout.Children.Add(button3);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		scrollView.Content = verticalStackLayout2;
		grid.Children.Add(scrollView);
		settingsButton2.SetValue(Grid.RowProperty, 1);
		translateExtension2.Text = "common_Skip";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding2);
		staticResourceExtension5.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = settingsButton2;
		array5[1] = grid;
		array5[2] = welcomePage_RusActivation;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_RusActivation));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(74, 13)));
		object obj10 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		settingsButton2.Tapped += welcomePage_RusActivation.btnSkip_Tapped;
		grid.Children.Add(settingsButton2);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(activityFrame);
		welcomePage_RusActivation.SetValue(ContentPage.ContentProperty, grid);
	}
}
