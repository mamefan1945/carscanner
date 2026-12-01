using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.ABRP;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.VWTP20;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\CustomPIDEditor.xaml")]
public class CustomPIDEditor : ContentPagePlus, IQueryAttributable
{
	private Action<CustomPID> CallbackAction;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPagePlus page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ScrollView scrollView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton BtnInsertPidInFormula_Clicked;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelByteSet;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelBitValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelVagGroup;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry vagUnitEntry;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry vagGroupEntry;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry vagItemInGroupEntry;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyVagGroup;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker pickerRole;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnUnitsOverride;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker pickerAbrpRole;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnTestPid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbTestResult;

	public CustomPID PID { get; set; }

	public CustomPIDEditor()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\CustomPIDEditor.xaml.cs", 18);
		InitializeComponent();
		Array values = Enum.GetValues(typeof(Roles));
		pickerRole.ItemsSource = values;
		Array values2 = Enum.GetValues(typeof(ABRPRoles));
		pickerAbrpRole.ItemsSource = values2;
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\CustomPIDEditor.xaml.cs", 30);
		CustomPIDViewModel.CurrentCustom.Save();
		CallbackAction?.Invoke(PID);
		return base.OnBackButtonPressed();
	}

	private async void BtnInsertPidInFormula_Clicked_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnInsertPidInFormula_Clicked_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\CustomPIDEditor.xaml.cs", 40);
		IPID iPID = await PIDSelector.SelectPIDAsync(null, (PID pID) => pID is IPIDFloatValue);
		if (iPID != null)
		{
			string cancel = Translate.GetString("common_Cancel");
			string byName = "{" + iPID.Name + "}";
			string byID = "PID(" + iPID.Id + ")";
			string text = await this.DisplayActionSheetCustom("Insert PID by ID or by name:", cancel, null, byName, byID);
			if (text == byName)
			{
				PID.Formula += byName;
			}
			else if (text == byID)
			{
				PID.Formula += byID;
			}
		}
	}

	private async void btnUnitsOverride_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnUnitsOverride_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\CustomPIDEditor.xaml.cs", 61);
		(sender as View).IsEnabled = false;
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsPidOverridePage, new SettingsPidOverrideNavigationArgs(PID));
		(sender as View).IsEnabled = true;
	}

	private async void btnTestPid_Tapped(object sender, EventArgs e)
	{
		lbTestResult.FormattedText = new FormattedString();
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected || App.OBDSimulator.IsActive)
		{
			return;
		}
		LiveDataBaseModel model = new LiveDataBaseModel();
		model.SelectedPID = PID;
		model.PropertyChanged += Model_PropertyChanged;
		try
		{
			_ = 1;
			try
			{
				List<OBDRequest> list = new List<OBDRequest>();
				LiveDataPIDModel.GetRequests(PID, list);
				if (list.Count == 0)
				{
					goto end_IL_009f;
				}
				OBDRequest oBDRequest = list.FirstOrDefault((OBDRequest oBDRequest2) => oBDRequest2.Command == PID.Command && oBDRequest2.Header == PID.Header);
				if (oBDRequest != null)
				{
					oBDRequest.ResponseReceived += MainRequest_ResponseReceived;
					oBDRequest.ResponseDecoded += MainRequest_ResponseDecoded;
				}
				foreach (OBDRequest item in list)
				{
					item.Repeat = false;
					App.OBDReader.AddRequestToQueue(item);
				}
				await App.OBDReader.WaitForCommandQueue();
				await Task.Delay(500);
				goto end_IL_008d;
				end_IL_009f:;
			}
			catch
			{
				goto end_IL_008d;
			}
			end_IL_008d:;
		}
		finally
		{
			model.PropertyChanged -= Model_PropertyChanged;
			model.Unsubscribe();
			try
			{
				await scrollView.ScrollToAsync(0.0, rootStack.Height, animated: false);
			}
			catch (Exception)
			{
			}
		}
	}

	private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (sender == null)
		{
			return;
		}
		LiveDataBaseModel model = sender as LiveDataBaseModel;
		if (model == null || !(e.PropertyName == "FloatValue"))
		{
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			try
			{
				lbTestResult.FormattedText.Spans.Add(new Span
				{
					Text = "Calculation result = ",
					FontAttributes = FontAttributes.Bold
				});
				lbTestResult.FormattedText.Spans.Add(new Span
				{
					Text = model.FloatValue + " " + model.Units + "\n"
				});
			}
			catch (Exception)
			{
			}
		});
	}

	private void MainRequest_ResponseReceived(OBDRequest request, string data)
	{
		request.ResponseReceived -= MainRequest_ResponseReceived;
		MainThread.BeginInvokeOnMainThread(() =>
		{
			try
			{
				lbTestResult.FormattedText.Spans.Add(new Span
				{
					Text = "ELM:\n",
					FontAttributes = FontAttributes.Bold
				});
				lbTestResult.FormattedText.Spans.Add(new Span
				{
					Text = data.Replace('\r', '\n') + "\n"
				});
			}
			catch (Exception)
			{
			}
		});
	}

	private void MainRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		request.ResponseDecoded -= MainRequest_ResponseDecoded;
		if (data == null || data.Length == 0)
		{
			return;
		}
		StringBuilder sb;
		if (PID.Type == CustomPIDType.Formula)
		{
			sb = new StringBuilder(data.Length * 4);
			for (int num = 0; num < data.Length; num++)
			{
				string value = CustomPID.DICT_LETTERS[num];
				byte b2 = data[num];
				sb.Append(value);
				sb.Append(":");
				sb.Append(b2.ToString("X2"));
				sb.Append("\n");
			}
		}
		else
		{
			sb = new StringBuilder(data.Length * 4);
			for (int num2 = 0; num2 < data.Length; num2++)
			{
				byte b3 = data[num2];
				sb.Append(num2.ToString());
				sb.Append(":");
				sb.Append(b3.ToString("X2"));
				sb.Append("\n");
			}
		}
		if (sb == null || sb.Length <= 0)
		{
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			try
			{
				lbTestResult.FormattedText.Spans.Add(new Span
				{
					Text = "Data for calculation:\n",
					FontAttributes = FontAttributes.Bold
				});
				lbTestResult.FormattedText.Spans.Add(new Span
				{
					Text = sb.ToString() + "\n"
				});
			}
			catch (Exception)
			{
			}
		});
	}

	private void btnApplyVagGroup_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnApplyVagGroup_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\CustomPIDEditor.xaml.cs", 210);
		try
		{
			int num = Convert.ToInt32(vagGroupEntry.Value);
			string text = vagUnitEntry.Value;
			if (text.Length < 2)
			{
				text = "0" + text;
			}
			text = text.ToUpperInvariant();
			int num2 = Convert.ToInt32(vagItemInGroupEntry.Value);
			if (num > 0 && num <= 255 && num2 >= 1 && num2 <= 4)
			{
				PID.Command = "VWTP:" + VWTPManager.UnitToCANAddress(text) + ":21" + num.ToString("X2");
				PID.StartByteId = num2 - 1;
				PID.BeforeCommand = "ATCAF0;ATV1;ATSP6;ATCM000";
				PID.AfterCommand = "ATSPDEF;ATCAF1;ATV0";
				PID.Header = "000";
			}
		}
		catch (Exception)
		{
		}
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		CustomPidEditorNavigationArgs required = NavigationArgumentReader.GetRequired<CustomPidEditorNavigationArgs>(query);
		PID = required.Pid;
		BindingContext = PID;
		CallbackAction = required.Callback;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("scrollView")]
	[MemberNotNull("rootStack")]
	[MemberNotNull("BtnInsertPidInFormula_Clicked")]
	[MemberNotNull("panelByteSet")]
	[MemberNotNull("panelBitValue")]
	[MemberNotNull("panelVagGroup")]
	[MemberNotNull("vagUnitEntry")]
	[MemberNotNull("vagGroupEntry")]
	[MemberNotNull("vagItemInGroupEntry")]
	[MemberNotNull("btnApplyVagGroup")]
	[MemberNotNull("pickerRole")]
	[MemberNotNull("btnUnitsOverride")]
	[MemberNotNull("pickerAbrpRole")]
	[MemberNotNull("btnTestPid")]
	[MemberNotNull("lbTestResult")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		UnitsToIntConverter value = new UnitsToIntConverter();
		BoolToNegativeConverter value2 = new BoolToNegativeConverter();
		DoubleToStringConverter value3 = new DoubleToStringConverter();
		SkipCyclesIntToPriorityStringConverter value4 = new SkipCyclesIntToPriorityStringConverter();
		CustomPIDTypeFormulaToTrue value5 = new CustomPIDTypeFormulaToTrue();
		EnumToIntConverter value6 = new EnumToIntConverter();
		EnumValueToTrueConverter value7 = new EnumValueToTrueConverter();
		EnumValueToFalseConverter value8 = new EnumValueToFalseConverter();
		UnitsToStringInvariantConverter value9 = new UnitsToStringInvariantConverter();
		UnitsToStringConverter value10 = new UnitsToStringConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry2 = new SettingsLongTextEntry();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry2 = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		CustomPIDType customPIDType = CustomPIDType.Formula;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		CustomPIDType customPIDType2 = CustomPIDType.ByteSet;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		CustomPIDType customPIDType3 = CustomPIDType.BitValue;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		CustomPIDType customPIDType4 = CustomPIDType.Action;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		CustomPIDType customPIDType5 = CustomPIDType.VWTPGroupItem;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry3 = new SettingsLongTextEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension13 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Label label2 = new Label();
		BindingExtension bindingExtension14 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		TranslateExtension translateExtension14 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension15 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension17 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension18 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry6 = new SettingsNumericEntry();
		TranslateExtension translateExtension24 = new TranslateExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry7 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry3 = new SettingsShortTextEntry();
		TranslateExtension translateExtension26 = new TranslateExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry8 = new SettingsNumericEntry();
		TranslateExtension translateExtension27 = new TranslateExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry9 = new SettingsNumericEntry();
		TranslateExtension translateExtension28 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		VerticalStackLayout verticalStackLayout5 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		TranslateExtension translateExtension29 = new TranslateExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry10 = new SettingsNumericEntry();
		TranslateExtension translateExtension30 = new TranslateExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry11 = new SettingsNumericEntry();
		TranslateExtension translateExtension31 = new TranslateExtension();
		List<string> units = StaticLists.Units;
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension32 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		Type typeFromHandle = typeof(string);
		string text = "1/1";
		string text2 = "1/2";
		string text3 = "1/3";
		string text4 = "1/4";
		string text5 = "1/5";
		string text6 = "1/6";
		string text7 = "1/7";
		string text8 = "1/8";
		string text9 = "1/9";
		string text10 = "1/10";
		string text11 = "1/15";
		string text12 = "1/20";
		string text13 = "1/25";
		string text14 = "1/50";
		string text15 = "1/75";
		string text16 = "1/100";
		string text17 = "1/150";
		string text18 = "1/200";
		string text19 = "1/250";
		string text20 = "1/300";
		string text21 = "1/400";
		string text22 = "1/500";
		string text23 = "1/750";
		string text24 = "1/1000";
		string[] value11 = new string[24]
		{
			text, text2, text3, text4, text5, text6, text7, text8, text9, text10,
			text11, text12, text13, text14, text15, text16, text17, text18, text19, text20,
			text21, text22, text23, text24
		};
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension33 = new TranslateExtension();
		TranslateExtension translateExtension34 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		SettingsPicker settingsPicker3 = new SettingsPicker();
		VerticalStackLayout verticalStackLayout6 = new VerticalStackLayout();
		TranslateExtension translateExtension35 = new TranslateExtension();
		BindingExtension bindingExtension36 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry4 = new SettingsLongTextEntry();
		TranslateExtension translateExtension36 = new TranslateExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry5 = new SettingsLongTextEntry();
		TranslateExtension translateExtension37 = new TranslateExtension();
		BindingExtension bindingExtension38 = new BindingExtension();
		SettingsLongTextEditor settingsLongTextEditor = new SettingsLongTextEditor();
		TranslateExtension translateExtension38 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		TranslateExtension translateExtension39 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		SettingsPicker settingsPicker4 = new SettingsPicker();
		TranslateExtension translateExtension40 = new TranslateExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		Label label4 = new Label();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout7 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		CustomPIDEditor customPIDEditor;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(customPIDEditor = this) ?? new NameScope());
		NameScope.SetNameScope(customPIDEditor, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)customPIDEditor);
		if (customPIDEditor.StyleId == null)
		{
			customPIDEditor.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("scrollView", (object)scrollView);
		if (scrollView.StyleId == null)
		{
			scrollView.StyleId = "scrollView";
		}
		verticalStackLayout7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootStack", (object)verticalStackLayout7);
		if (verticalStackLayout7.StyleId == null)
		{
			verticalStackLayout7.StyleId = "rootStack";
		}
		settingsLongTextEntry.transientNamescope = nameScope;
		settingsLongTextEntry2.transientNamescope = nameScope;
		verticalStackLayout5.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		settingsShortTextEntry2.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsLongTextEntry3.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("BtnInsertPidInFormula_Clicked", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "BtnInsertPidInFormula_Clicked";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelByteSet", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "panelByteSet";
		}
		settingsNumericEntry.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelBitValue", (object)verticalStackLayout3);
		if (verticalStackLayout3.StyleId == null)
		{
			verticalStackLayout3.StyleId = "panelBitValue";
		}
		settingsNumericEntry6.transientNamescope = nameScope;
		settingsNumericEntry7.transientNamescope = nameScope;
		verticalStackLayout4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelVagGroup", (object)verticalStackLayout4);
		if (verticalStackLayout4.StyleId == null)
		{
			verticalStackLayout4.StyleId = "panelVagGroup";
		}
		settingsShortTextEntry3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("vagUnitEntry", (object)settingsShortTextEntry3);
		if (settingsShortTextEntry3.StyleId == null)
		{
			settingsShortTextEntry3.StyleId = "vagUnitEntry";
		}
		settingsNumericEntry8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("vagGroupEntry", (object)settingsNumericEntry8);
		if (settingsNumericEntry8.StyleId == null)
		{
			settingsNumericEntry8.StyleId = "vagGroupEntry";
		}
		settingsNumericEntry9.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("vagItemInGroupEntry", (object)settingsNumericEntry9);
		if (settingsNumericEntry9.StyleId == null)
		{
			settingsNumericEntry9.StyleId = "vagItemInGroupEntry";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyVagGroup", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnApplyVagGroup";
		}
		verticalStackLayout6.transientNamescope = nameScope;
		settingsNumericEntry10.transientNamescope = nameScope;
		settingsNumericEntry11.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsPicker3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerRole", (object)settingsPicker3);
		if (settingsPicker3.StyleId == null)
		{
			settingsPicker3.StyleId = "pickerRole";
		}
		settingsLongTextEntry4.transientNamescope = nameScope;
		settingsLongTextEntry5.transientNamescope = nameScope;
		settingsLongTextEditor.transientNamescope = nameScope;
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUnitsOverride", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnUnitsOverride";
		}
		settingsPicker4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerAbrpRole", (object)settingsPicker4);
		if (settingsPicker4.StyleId == null)
		{
			settingsPicker4.StyleId = "pickerAbrpRole";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnTestPid", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnTestPid";
		}
		label4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbTestResult", (object)label4);
		if (label4.StyleId == null)
		{
			label4.StyleId = "lbTestResult";
		}
		boxView.transientNamescope = nameScope;
		page = customPIDEditor;
		this.scrollView = scrollView;
		rootStack = verticalStackLayout7;
		BtnInsertPidInFormula_Clicked = settingsButton;
		panelByteSet = verticalStackLayout2;
		panelBitValue = verticalStackLayout3;
		panelVagGroup = verticalStackLayout4;
		vagUnitEntry = settingsShortTextEntry3;
		vagGroupEntry = settingsNumericEntry8;
		vagItemInGroupEntry = settingsNumericEntry9;
		btnApplyVagGroup = settingsButton2;
		pickerRole = settingsPicker3;
		btnUnitsOverride = settingsAction;
		pickerAbrpRole = settingsPicker4;
		btnTestPid = settingsButton3;
		lbTestResult = label4;
		translateExtension.Text = "PidEditor_Title";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		customPIDEditor.SetBinding(Page.TitleProperty, binding);
		customPIDEditor.Resources.Add("UnitsToIntConverter", value);
		customPIDEditor.Resources.Add("BoolToNegativeConverter", value2);
		customPIDEditor.Resources.Add("DoubleToStringConverter", value3);
		customPIDEditor.Resources.Add("SkipCyclesIntToPriorityStringConverter", value4);
		customPIDEditor.Resources.Add("CustomPIDTypeFormulaToTrue", value5);
		customPIDEditor.Resources.Add("EnumToIntConverter", value6);
		customPIDEditor.Resources.Add("EnumValueToTrueConverter", value7);
		customPIDEditor.Resources.Add("EnumValueToFalseConverter", value8);
		customPIDEditor.Resources.Add("UnitsToStringInvariantConverter", value9);
		customPIDEditor.Resources.Add("UnitsToStringConverter", value10);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2;
		int num;
		object[] array = (array2 = new object[(num = 0) + 3]);
		array[0] = verticalStackLayout7;
		array[1] = scrollView;
		array[2] = customPIDEditor;
		object obj;
		xamlServiceProvider.Add(typeFromHandle2, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 49)));
		object obj2 = staticResourceExtension32.ProvideValue(xamlServiceProvider);
		verticalStackLayout7.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "PidEditor_Name";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry.SetBinding(SettingsVerticalItemBase.TitleProperty, binding2);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "Name";
		bindingExtension.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Name = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Name")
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
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding);
		verticalStackLayout7.Children.Add(settingsLongTextEntry);
		translateExtension3.Text = "PidEditor_ShortName";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry2.SetBinding(SettingsVerticalItemBase.TitleProperty, binding3);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "ShortName";
		bindingExtension2.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.ShortName, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShortName = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "ShortName")
		});
		bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
		bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
		bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
		bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
		bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
		bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
		bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
		bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
		BindingBase typedBinding2 = bindingExtension2.TypedBinding;
		settingsLongTextEntry2.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding2);
		verticalStackLayout7.Children.Add(settingsLongTextEntry2);
		bindingExtension3.Mode = BindingMode.OneWay;
		staticResourceExtension2.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4;
		int num2;
		object[] array3 = (array4 = new object[(num2 = 0) + 5]);
		array3[0] = bindingExtension3;
		array3[1] = verticalStackLayout5;
		array3[2] = verticalStackLayout7;
		array3[3] = scrollView;
		array3[4] = customPIDEditor;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 34)));
		object converter = staticResourceExtension33.ProvideValue(xamlServiceProvider2);
		bindingExtension3.Converter = (IValueConverter)converter;
		bindingExtension3.Path = "IsFormulaHidden";
		bindingExtension3.TypedBinding = new TypedBinding<CustomPID, bool>((CustomPID P_0) => (P_0 != null) ? (P_0.IsFormulaHidden, true) : default((bool, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "IsFormulaHidden")
		});
		bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
		bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
		bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
		bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
		bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
		bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
		bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
		bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
		BindingBase typedBinding3 = bindingExtension3.TypedBinding;
		verticalStackLayout5.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
		staticResourceExtension3.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6;
		int num3;
		object[] array5 = (array6 = new object[(num3 = 0) + 4]);
		array5[0] = verticalStackLayout5;
		array5[1] = verticalStackLayout7;
		array5[2] = scrollView;
		array5[3] = customPIDEditor;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 137)));
		object obj5 = staticResourceExtension34.ProvideValue(xamlServiceProvider3);
		verticalStackLayout5.SetValue(VisualElement.StyleProperty, (obj5 == null || !typeof(BindingBase).IsAssignableFrom(obj5.GetType())) ? obj5 : obj5);
		translateExtension4.Text = "PidEditor_Command";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding4);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "Command";
		bindingExtension4.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Command, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Command = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Command")
		});
		bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
		bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
		bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
		bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
		bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
		bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
		bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
		bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
		BindingBase typedBinding4 = bindingExtension4.TypedBinding;
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding4);
		verticalStackLayout5.Children.Add(settingsShortTextEntry);
		translateExtension5.Text = "PidEditor_Header";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding5);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "Header";
		bindingExtension5.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Header, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Header = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Header")
		});
		bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
		bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
		bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
		bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
		bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
		bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
		bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
		bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
		BindingBase typedBinding5 = bindingExtension5.TypedBinding;
		settingsShortTextEntry2.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding5);
		verticalStackLayout5.Children.Add(settingsShortTextEntry2);
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array8;
		int num4;
		object[] array7 = (array8 = new object[(num4 = 0) + 5]);
		array7[0] = label;
		array7[1] = verticalStackLayout5;
		array7[2] = verticalStackLayout7;
		array7[3] = scrollView;
		array7[4] = customPIDEditor;
		object obj6;
		xamlServiceProvider4.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 24)));
		object obj7 = staticResourceExtension35.ProvideValue(xamlServiceProvider4);
		label.SetValue(VisualElement.StyleProperty, (obj7 == null || !typeof(BindingBase).IsAssignableFrom(obj7.GetType())) ? obj7 : obj7);
		translateExtension6.Text = "PidEditor_CustomPIDEditor_DecodeType";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding6);
		verticalStackLayout5.Children.Add(label);
		translateExtension7.Text = "PidEditor_DecodeScheme_Formula";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding7);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "Type";
		bindingExtension6.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), (CustomPID P_0, CustomPIDType P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Type = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
		bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
		bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
		bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
		bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
		bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
		bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
		bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
		BindingBase typedBinding6 = bindingExtension6.TypedBinding;
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding6);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, customPIDType);
		verticalStackLayout5.Children.Add(settingsRadioItem);
		translateExtension8.Text = "PidEditor_ByteSet";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding8);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "Type";
		bindingExtension7.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), (CustomPID P_0, CustomPIDType P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Type = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
		bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
		bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
		bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
		bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
		bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
		bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
		bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
		BindingBase typedBinding7 = bindingExtension7.TypedBinding;
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding7);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, customPIDType2);
		verticalStackLayout5.Children.Add(settingsRadioItem2);
		translateExtension9.Text = "PidEditor_DecodeScheme_Bit";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "Type";
		bindingExtension8.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), (CustomPID P_0, CustomPIDType P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Type = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension8.TypedBinding.Mode = bindingExtension8.Mode;
		bindingExtension8.TypedBinding.Converter = bindingExtension8.Converter;
		bindingExtension8.TypedBinding.ConverterParameter = bindingExtension8.ConverterParameter;
		bindingExtension8.TypedBinding.StringFormat = bindingExtension8.StringFormat;
		bindingExtension8.TypedBinding.Source = bindingExtension8.Source;
		bindingExtension8.TypedBinding.UpdateSourceEventName = bindingExtension8.UpdateSourceEventName;
		bindingExtension8.TypedBinding.FallbackValue = bindingExtension8.FallbackValue;
		bindingExtension8.TypedBinding.TargetNullValue = bindingExtension8.TargetNullValue;
		BindingBase typedBinding8 = bindingExtension8.TypedBinding;
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding8);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, customPIDType3);
		verticalStackLayout5.Children.Add(settingsRadioItem3);
		translateExtension10.Text = "PidEditor_IsAction";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "Type";
		bindingExtension9.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), (CustomPID P_0, CustomPIDType P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Type = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
		bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
		bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
		bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
		bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
		bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
		bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
		bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
		BindingBase typedBinding9 = bindingExtension9.TypedBinding;
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding9);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, customPIDType4);
		verticalStackLayout5.Children.Add(settingsRadioItem4);
		translateExtension11.Text = "PidEditor_VWTPType";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "Type";
		bindingExtension10.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), (CustomPID P_0, CustomPIDType P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Type = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
		bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
		bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
		bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
		bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
		bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
		bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
		bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
		BindingBase typedBinding10 = bindingExtension10.TypedBinding;
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding10);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, customPIDType5);
		verticalStackLayout5.Children.Add(settingsRadioItem5);
		bindingExtension11.Path = "Type";
		bindingExtension11.Mode = BindingMode.OneWay;
		staticResourceExtension5.Key = "EnumValueToTrueConverter";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "EnumValueToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array10;
		int num5;
		object[] array9 = (array10 = new object[(num5 = 0) + 6]);
		array9[0] = bindingExtension11;
		array9[1] = verticalStackLayout;
		array9[2] = verticalStackLayout5;
		array9[3] = verticalStackLayout7;
		array9[4] = scrollView;
		array9[5] = customPIDEditor;
		object obj8;
		xamlServiceProvider5.Add(typeFromHandle6, obj8 = new SimpleValueTargetProvider(array9, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 38)));
		object converter2 = staticResourceExtension36.ProvideValue(xamlServiceProvider5);
		bindingExtension11.Converter = (IValueConverter)converter2;
		bindingExtension11.ConverterParameter = "0";
		bindingExtension11.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
		bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
		bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
		bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
		bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
		bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
		bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
		bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
		BindingBase typedBinding11 = bindingExtension11.TypedBinding;
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		staticResourceExtension6.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array12;
		int num6;
		object[] array11 = (array12 = new object[(num6 = 0) + 5]);
		array11[0] = verticalStackLayout;
		array11[1] = verticalStackLayout5;
		array11[2] = verticalStackLayout7;
		array11[3] = scrollView;
		array11[4] = customPIDEditor;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 158)));
		object obj10 = staticResourceExtension37.ProvideValue(xamlServiceProvider6);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension12.Text = "PidEditor_Formula";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry3.SetBinding(SettingsVerticalItemBase.TitleProperty, binding12);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "Formula";
		bindingExtension12.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Formula, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Formula = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Formula")
		});
		bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
		bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
		bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
		bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
		bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
		bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
		bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
		bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
		BindingBase typedBinding12 = bindingExtension12.TypedBinding;
		settingsLongTextEntry3.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding12);
		verticalStackLayout.Children.Add(settingsLongTextEntry3);
		bindingExtension13.Mode = BindingMode.OneWay;
		staticResourceExtension7.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array14;
		int num7;
		object[] array13 = (array14 = new object[(num7 = 0) + 7]);
		array13[0] = bindingExtension13;
		array13[1] = label2;
		array13[2] = verticalStackLayout;
		array13[3] = verticalStackLayout5;
		array13[4] = verticalStackLayout7;
		array13[5] = scrollView;
		array13[6] = customPIDEditor;
		object obj11;
		xamlServiceProvider7.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 25)));
		object converter3 = staticResourceExtension38.ProvideValue(xamlServiceProvider7);
		bindingExtension13.Converter = (IValueConverter)converter3;
		bindingExtension13.Path = "IsFormulaCorrect";
		bindingExtension13.TypedBinding = new TypedBinding<CustomPID, bool>((CustomPID P_0) => (P_0 != null) ? (P_0.IsFormulaCorrect, true) : default((bool, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "IsFormulaCorrect")
		});
		bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
		bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
		bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
		bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
		bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
		bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
		bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
		bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
		BindingBase typedBinding13 = bindingExtension13.TypedBinding;
		label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		staticResourceExtension8.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array16;
		int num8;
		object[] array15 = (array16 = new object[(num8 = 0) + 6]);
		array15[0] = label2;
		array15[1] = verticalStackLayout;
		array15[2] = verticalStackLayout5;
		array15[3] = verticalStackLayout7;
		array15[4] = scrollView;
		array15[5] = customPIDEditor;
		object obj12;
		xamlServiceProvider8.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(66, 25)));
		object obj13 = staticResourceExtension39.ProvideValue(xamlServiceProvider8);
		label2.SetValue(VisualElement.StyleProperty, (obj13 == null || !typeof(BindingBase).IsAssignableFrom(obj13.GetType())) ? obj13 : obj13);
		translateExtension13.Text = "PidEditor_Error";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding13);
		staticResourceExtension9.Key = "DarkError";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array18;
		int num9;
		object[] array17 = (array18 = new object[(num9 = 0) + 7]);
		array17[0] = appThemeBindingExtension;
		array17[1] = label2;
		array17[2] = verticalStackLayout;
		array17[3] = verticalStackLayout5;
		array17[4] = verticalStackLayout7;
		array17[5] = scrollView;
		array17[6] = customPIDEditor;
		object obj14;
		xamlServiceProvider9.Add(typeFromHandle10, obj14 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 25)));
		object dark = staticResourceExtension40.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension10.Key = "LightError";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array20;
		int num10;
		object[] array19 = (array20 = new object[(num10 = 0) + 7]);
		array19[0] = appThemeBindingExtension;
		array19[1] = label2;
		array19[2] = verticalStackLayout;
		array19[3] = verticalStackLayout5;
		array19[4] = verticalStackLayout7;
		array19[5] = scrollView;
		array19[6] = customPIDEditor;
		object obj15;
		xamlServiceProvider10.Add(typeFromHandle11, obj15 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 25)));
		object light = staticResourceExtension41.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 25)));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider11);
		label2.SetBinding(Label.TextColorProperty, binding14);
		verticalStackLayout.Children.Add(label2);
		bindingExtension14.Mode = BindingMode.OneWay;
		bindingExtension14.Path = "IsFormulaCorrect";
		bindingExtension14.TypedBinding = new TypedBinding<CustomPID, bool>((CustomPID P_0) => (P_0 != null) ? (P_0.IsFormulaCorrect, true) : default((bool, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "IsFormulaCorrect")
		});
		bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
		bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
		bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
		bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
		bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
		bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
		bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
		bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension14.TypedBinding;
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding14);
		staticResourceExtension11.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array22;
		int num11;
		object[] array21 = (array22 = new object[(num11 = 0) + 6]);
		array21[0] = label3;
		array21[1] = verticalStackLayout;
		array21[2] = verticalStackLayout5;
		array21[3] = verticalStackLayout7;
		array21[4] = scrollView;
		array21[5] = customPIDEditor;
		object obj16;
		xamlServiceProvider12.Add(typeFromHandle12, obj16 = new SimpleValueTargetProvider(array21, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(73, 25)));
		object obj17 = staticResourceExtension42.ProvideValue(xamlServiceProvider12);
		label3.SetValue(VisualElement.StyleProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? obj17 : obj17);
		translateExtension14.Text = "PidEditor_OK";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding15);
		staticResourceExtension12.Key = "DarkSuccess";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "DarkSuccess"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array24;
		int num12;
		object[] array23 = (array24 = new object[(num12 = 0) + 7]);
		array23[0] = appThemeBindingExtension2;
		array23[1] = label3;
		array23[2] = verticalStackLayout;
		array23[3] = verticalStackLayout5;
		array23[4] = verticalStackLayout7;
		array23[5] = scrollView;
		array23[6] = customPIDEditor;
		object obj18;
		xamlServiceProvider13.Add(typeFromHandle13, obj18 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 25)));
		object dark2 = staticResourceExtension43.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension13.Key = "LightSuccess";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "LightSuccess"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array26;
		int num13;
		object[] array25 = (array26 = new object[(num13 = 0) + 7]);
		array25[0] = appThemeBindingExtension2;
		array25[1] = label3;
		array25[2] = verticalStackLayout;
		array25[3] = verticalStackLayout5;
		array25[4] = verticalStackLayout7;
		array25[5] = scrollView;
		array25[6] = customPIDEditor;
		object obj19;
		xamlServiceProvider14.Add(typeFromHandle14, obj19 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 25)));
		object light2 = staticResourceExtension44.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label3, Label.TextColorProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 25)));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label3.SetBinding(Label.TextColorProperty, binding16);
		verticalStackLayout.Children.Add(label3);
		translateExtension15.Text = "PidEditor_InsertPid";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsButton.Tapped += customPIDEditor.BtnInsertPidInFormula_Clicked_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		verticalStackLayout5.Children.Add(verticalStackLayout);
		bindingExtension15.Path = "Type";
		bindingExtension15.Mode = BindingMode.OneWay;
		staticResourceExtension14.Key = "EnumValueToTrueConverter";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "EnumValueToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array28;
		int num14;
		object[] array27 = (array28 = new object[(num14 = 0) + 6]);
		array27[0] = bindingExtension15;
		array27[1] = verticalStackLayout2;
		array27[2] = verticalStackLayout5;
		array27[3] = verticalStackLayout7;
		array27[4] = scrollView;
		array27[5] = customPIDEditor;
		object obj20;
		xamlServiceProvider16.Add(typeFromHandle15, obj20 = new SimpleValueTargetProvider(array27, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(85, 21)));
		object converter4 = staticResourceExtension45.ProvideValue(xamlServiceProvider16);
		bindingExtension15.Converter = (IValueConverter)converter4;
		bindingExtension15.ConverterParameter = "1";
		bindingExtension15.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension15.TypedBinding.Mode = bindingExtension15.Mode;
		bindingExtension15.TypedBinding.Converter = bindingExtension15.Converter;
		bindingExtension15.TypedBinding.ConverterParameter = bindingExtension15.ConverterParameter;
		bindingExtension15.TypedBinding.StringFormat = bindingExtension15.StringFormat;
		bindingExtension15.TypedBinding.Source = bindingExtension15.Source;
		bindingExtension15.TypedBinding.UpdateSourceEventName = bindingExtension15.UpdateSourceEventName;
		bindingExtension15.TypedBinding.FallbackValue = bindingExtension15.FallbackValue;
		bindingExtension15.TypedBinding.TargetNullValue = bindingExtension15.TargetNullValue;
		BindingBase typedBinding15 = bindingExtension15.TypedBinding;
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		staticResourceExtension15.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array30;
		int num15;
		object[] array29 = (array30 = new object[(num15 = 0) + 5]);
		array29[0] = verticalStackLayout2;
		array29[1] = verticalStackLayout5;
		array29[2] = verticalStackLayout7;
		array29[3] = scrollView;
		array29[4] = customPIDEditor;
		object obj21;
		xamlServiceProvider17.Add(typeFromHandle16, obj21 = new SimpleValueTargetProvider(array29, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 21)));
		object obj22 = staticResourceExtension46.ProvideValue(xamlServiceProvider17);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		translateExtension16.Text = "PidEditor_Byte";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding18);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(minimumProperty, result);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "StartByteId";
		bindingExtension16.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.StartByteId, true) : default((int, bool)), (CustomPID P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StartByteId = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "StartByteId")
		});
		bindingExtension16.TypedBinding.Mode = bindingExtension16.Mode;
		bindingExtension16.TypedBinding.Converter = bindingExtension16.Converter;
		bindingExtension16.TypedBinding.ConverterParameter = bindingExtension16.ConverterParameter;
		bindingExtension16.TypedBinding.StringFormat = bindingExtension16.StringFormat;
		bindingExtension16.TypedBinding.Source = bindingExtension16.Source;
		bindingExtension16.TypedBinding.UpdateSourceEventName = bindingExtension16.UpdateSourceEventName;
		bindingExtension16.TypedBinding.FallbackValue = bindingExtension16.FallbackValue;
		bindingExtension16.TypedBinding.TargetNullValue = bindingExtension16.TargetNullValue;
		BindingBase typedBinding16 = bindingExtension16.TypedBinding;
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding16);
		verticalStackLayout2.Children.Add(settingsNumericEntry);
		translateExtension17.Text = "PidEditor_DataLength";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding19);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("4", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry2.SetValue(maximumProperty, result2);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry2.SetValue(minimumProperty2, result3);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "DataLength";
		bindingExtension17.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.DataLength, true) : default((int, bool)), (CustomPID P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DataLength = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "DataLength")
		});
		bindingExtension17.TypedBinding.Mode = bindingExtension17.Mode;
		bindingExtension17.TypedBinding.Converter = bindingExtension17.Converter;
		bindingExtension17.TypedBinding.ConverterParameter = bindingExtension17.ConverterParameter;
		bindingExtension17.TypedBinding.StringFormat = bindingExtension17.StringFormat;
		bindingExtension17.TypedBinding.Source = bindingExtension17.Source;
		bindingExtension17.TypedBinding.UpdateSourceEventName = bindingExtension17.UpdateSourceEventName;
		bindingExtension17.TypedBinding.FallbackValue = bindingExtension17.FallbackValue;
		bindingExtension17.TypedBinding.TargetNullValue = bindingExtension17.TargetNullValue;
		BindingBase typedBinding17 = bindingExtension17.TypedBinding;
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding17);
		verticalStackLayout2.Children.Add(settingsNumericEntry2);
		translateExtension18.Text = "PidEditor_ReversedByteOrder";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "ReversedByteSet";
		bindingExtension18.TypedBinding = new TypedBinding<CustomPID, bool>((CustomPID P_0) => (P_0 != null) ? (P_0.ReversedByteSet, true) : default((bool, bool)), (CustomPID P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ReversedByteSet = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "ReversedByteSet")
		});
		bindingExtension18.TypedBinding.Mode = bindingExtension18.Mode;
		bindingExtension18.TypedBinding.Converter = bindingExtension18.Converter;
		bindingExtension18.TypedBinding.ConverterParameter = bindingExtension18.ConverterParameter;
		bindingExtension18.TypedBinding.StringFormat = bindingExtension18.StringFormat;
		bindingExtension18.TypedBinding.Source = bindingExtension18.Source;
		bindingExtension18.TypedBinding.UpdateSourceEventName = bindingExtension18.UpdateSourceEventName;
		bindingExtension18.TypedBinding.FallbackValue = bindingExtension18.FallbackValue;
		bindingExtension18.TypedBinding.TargetNullValue = bindingExtension18.TargetNullValue;
		BindingBase typedBinding18 = bindingExtension18.TypedBinding;
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding18);
		verticalStackLayout2.Children.Add(settingsCheckBox);
		translateExtension19.Text = "PidEditor_IsSigned";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding21);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "IsSigned";
		bindingExtension19.TypedBinding = new TypedBinding<CustomPID, bool>((CustomPID P_0) => (P_0 != null) ? (P_0.IsSigned, true) : default((bool, bool)), (CustomPID P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsSigned = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "IsSigned")
		});
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension19.TypedBinding;
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding19);
		verticalStackLayout2.Children.Add(settingsCheckBox2);
		translateExtension20.Text = "PidEditor_Multiplier";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding22);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "Multiplier";
		bindingExtension20.TypedBinding = new TypedBinding<CustomPID, double>((CustomPID P_0) => (P_0 != null) ? (P_0.Multiplier, true) : default((double, bool)), (CustomPID P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Multiplier = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Multiplier")
		});
		bindingExtension20.TypedBinding.Mode = bindingExtension20.Mode;
		bindingExtension20.TypedBinding.Converter = bindingExtension20.Converter;
		bindingExtension20.TypedBinding.ConverterParameter = bindingExtension20.ConverterParameter;
		bindingExtension20.TypedBinding.StringFormat = bindingExtension20.StringFormat;
		bindingExtension20.TypedBinding.Source = bindingExtension20.Source;
		bindingExtension20.TypedBinding.UpdateSourceEventName = bindingExtension20.UpdateSourceEventName;
		bindingExtension20.TypedBinding.FallbackValue = bindingExtension20.FallbackValue;
		bindingExtension20.TypedBinding.TargetNullValue = bindingExtension20.TargetNullValue;
		BindingBase typedBinding20 = bindingExtension20.TypedBinding;
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding20);
		verticalStackLayout2.Children.Add(settingsNumericEntry3);
		translateExtension21.Text = "PidEditor_Divider";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding23);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "Divider";
		bindingExtension21.TypedBinding = new TypedBinding<CustomPID, double>((CustomPID P_0) => (P_0 != null) ? (P_0.Divider, true) : default((double, bool)), (CustomPID P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Divider = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Divider")
		});
		bindingExtension21.TypedBinding.Mode = bindingExtension21.Mode;
		bindingExtension21.TypedBinding.Converter = bindingExtension21.Converter;
		bindingExtension21.TypedBinding.ConverterParameter = bindingExtension21.ConverterParameter;
		bindingExtension21.TypedBinding.StringFormat = bindingExtension21.StringFormat;
		bindingExtension21.TypedBinding.Source = bindingExtension21.Source;
		bindingExtension21.TypedBinding.UpdateSourceEventName = bindingExtension21.UpdateSourceEventName;
		bindingExtension21.TypedBinding.FallbackValue = bindingExtension21.FallbackValue;
		bindingExtension21.TypedBinding.TargetNullValue = bindingExtension21.TargetNullValue;
		BindingBase typedBinding21 = bindingExtension21.TypedBinding;
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding21);
		verticalStackLayout2.Children.Add(settingsNumericEntry4);
		translateExtension22.Text = "PidEditor_Offset";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsNumericEntry5.SetBinding(SettingsEntryItemBase.TitleProperty, binding24);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "Offset";
		bindingExtension22.TypedBinding = new TypedBinding<CustomPID, double>((CustomPID P_0) => (P_0 != null) ? (P_0.Offset, true) : default((double, bool)), (CustomPID P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Offset = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Offset")
		});
		bindingExtension22.TypedBinding.Mode = bindingExtension22.Mode;
		bindingExtension22.TypedBinding.Converter = bindingExtension22.Converter;
		bindingExtension22.TypedBinding.ConverterParameter = bindingExtension22.ConverterParameter;
		bindingExtension22.TypedBinding.StringFormat = bindingExtension22.StringFormat;
		bindingExtension22.TypedBinding.Source = bindingExtension22.Source;
		bindingExtension22.TypedBinding.UpdateSourceEventName = bindingExtension22.UpdateSourceEventName;
		bindingExtension22.TypedBinding.FallbackValue = bindingExtension22.FallbackValue;
		bindingExtension22.TypedBinding.TargetNullValue = bindingExtension22.TargetNullValue;
		BindingBase typedBinding22 = bindingExtension22.TypedBinding;
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding22);
		verticalStackLayout2.Children.Add(settingsNumericEntry5);
		verticalStackLayout5.Children.Add(verticalStackLayout2);
		bindingExtension23.Path = "Type";
		bindingExtension23.Mode = BindingMode.OneWay;
		staticResourceExtension16.Key = "EnumValueToTrueConverter";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "EnumValueToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array32;
		int num16;
		object[] array31 = (array32 = new object[(num16 = 0) + 6]);
		array31[0] = bindingExtension23;
		array31[1] = verticalStackLayout3;
		array31[2] = verticalStackLayout5;
		array31[3] = verticalStackLayout7;
		array31[4] = scrollView;
		array31[5] = customPIDEditor;
		object obj23;
		xamlServiceProvider18.Add(typeFromHandle17, obj23 = new SimpleValueTargetProvider(array31, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 21)));
		object converter5 = staticResourceExtension47.ProvideValue(xamlServiceProvider18);
		bindingExtension23.Converter = (IValueConverter)converter5;
		bindingExtension23.ConverterParameter = "2";
		bindingExtension23.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension23.TypedBinding.Mode = bindingExtension23.Mode;
		bindingExtension23.TypedBinding.Converter = bindingExtension23.Converter;
		bindingExtension23.TypedBinding.ConverterParameter = bindingExtension23.ConverterParameter;
		bindingExtension23.TypedBinding.StringFormat = bindingExtension23.StringFormat;
		bindingExtension23.TypedBinding.Source = bindingExtension23.Source;
		bindingExtension23.TypedBinding.UpdateSourceEventName = bindingExtension23.UpdateSourceEventName;
		bindingExtension23.TypedBinding.FallbackValue = bindingExtension23.FallbackValue;
		bindingExtension23.TypedBinding.TargetNullValue = bindingExtension23.TargetNullValue;
		BindingBase typedBinding23 = bindingExtension23.TypedBinding;
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding23);
		staticResourceExtension17.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array34;
		int num17;
		object[] array33 = (array34 = new object[(num17 = 0) + 5]);
		array33[0] = verticalStackLayout3;
		array33[1] = verticalStackLayout5;
		array33[2] = verticalStackLayout7;
		array33[3] = scrollView;
		array33[4] = customPIDEditor;
		object obj24;
		xamlServiceProvider19.Add(typeFromHandle18, obj24 = new SimpleValueTargetProvider(array33, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 21)));
		object obj25 = staticResourceExtension48.ProvideValue(xamlServiceProvider19);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
		translateExtension23.Text = "PidEditor_Byte";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsNumericEntry6.SetBinding(SettingsEntryItemBase.TitleProperty, binding25);
		settingsNumericEntry6.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericEntry6.SetValue(minimumProperty3, result4);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "StartByteId";
		bindingExtension24.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.StartByteId, true) : default((int, bool)), (CustomPID P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StartByteId = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "StartByteId")
		});
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding24 = bindingExtension24.TypedBinding;
		settingsNumericEntry6.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding24);
		verticalStackLayout3.Children.Add(settingsNumericEntry6);
		translateExtension24.Text = "PidEditor_Bit";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsNumericEntry7.SetBinding(SettingsEntryItemBase.TitleProperty, binding26);
		settingsNumericEntry7.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("7", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericEntry7.SetValue(maximumProperty2, result5);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericEntry7.SetValue(minimumProperty4, result6);
		bindingExtension25.Mode = BindingMode.TwoWay;
		bindingExtension25.Path = "Bit";
		bindingExtension25.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.Bit, true) : default((int, bool)), (CustomPID P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Bit = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Bit")
		});
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding25 = bindingExtension25.TypedBinding;
		settingsNumericEntry7.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding25);
		verticalStackLayout3.Children.Add(settingsNumericEntry7);
		verticalStackLayout5.Children.Add(verticalStackLayout3);
		bindingExtension26.Path = "Type";
		bindingExtension26.Mode = BindingMode.OneWay;
		staticResourceExtension18.Key = "EnumValueToTrueConverter";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "EnumValueToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array36;
		int num18;
		object[] array35 = (array36 = new object[(num18 = 0) + 6]);
		array35[0] = bindingExtension26;
		array35[1] = verticalStackLayout4;
		array35[2] = verticalStackLayout5;
		array35[3] = verticalStackLayout7;
		array35[4] = scrollView;
		array35[5] = customPIDEditor;
		object obj26;
		xamlServiceProvider20.Add(typeFromHandle19, obj26 = new SimpleValueTargetProvider(array35, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 21)));
		object converter6 = staticResourceExtension49.ProvideValue(xamlServiceProvider20);
		bindingExtension26.Converter = (IValueConverter)converter6;
		bindingExtension26.ConverterParameter = "5";
		bindingExtension26.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension26.TypedBinding.Mode = bindingExtension26.Mode;
		bindingExtension26.TypedBinding.Converter = bindingExtension26.Converter;
		bindingExtension26.TypedBinding.ConverterParameter = bindingExtension26.ConverterParameter;
		bindingExtension26.TypedBinding.StringFormat = bindingExtension26.StringFormat;
		bindingExtension26.TypedBinding.Source = bindingExtension26.Source;
		bindingExtension26.TypedBinding.UpdateSourceEventName = bindingExtension26.UpdateSourceEventName;
		bindingExtension26.TypedBinding.FallbackValue = bindingExtension26.FallbackValue;
		bindingExtension26.TypedBinding.TargetNullValue = bindingExtension26.TargetNullValue;
		BindingBase typedBinding26 = bindingExtension26.TypedBinding;
		verticalStackLayout4.SetBinding(VisualElement.IsVisibleProperty, typedBinding26);
		staticResourceExtension19.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array38;
		int num19;
		object[] array37 = (array38 = new object[(num19 = 0) + 5]);
		array37[0] = verticalStackLayout4;
		array37[1] = verticalStackLayout5;
		array37[2] = verticalStackLayout7;
		array37[3] = scrollView;
		array37[4] = customPIDEditor;
		object obj27;
		xamlServiceProvider21.Add(typeFromHandle20, obj27 = new SimpleValueTargetProvider(array37, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(125, 21)));
		object obj28 = staticResourceExtension50.ProvideValue(xamlServiceProvider21);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		translateExtension25.Text = "PidEditor_VagUnit";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding27);
		bindingExtension27.Mode = BindingMode.TwoWay;
		bindingExtension27.Path = "VagUnit";
		bindingExtension27.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.VagUnit, true) : default((string, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "VagUnit")
		});
		bindingExtension27.TypedBinding.Mode = bindingExtension27.Mode;
		bindingExtension27.TypedBinding.Converter = bindingExtension27.Converter;
		bindingExtension27.TypedBinding.ConverterParameter = bindingExtension27.ConverterParameter;
		bindingExtension27.TypedBinding.StringFormat = bindingExtension27.StringFormat;
		bindingExtension27.TypedBinding.Source = bindingExtension27.Source;
		bindingExtension27.TypedBinding.UpdateSourceEventName = bindingExtension27.UpdateSourceEventName;
		bindingExtension27.TypedBinding.FallbackValue = bindingExtension27.FallbackValue;
		bindingExtension27.TypedBinding.TargetNullValue = bindingExtension27.TargetNullValue;
		BindingBase typedBinding27 = bindingExtension27.TypedBinding;
		settingsShortTextEntry3.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding27);
		verticalStackLayout4.Children.Add(settingsShortTextEntry3);
		translateExtension26.Text = "PidEditor_VagGroup";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		settingsNumericEntry8.SetBinding(SettingsEntryItemBase.TitleProperty, binding28);
		settingsNumericEntry8.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("999", NumberStyles.Number, CultureInfo.InvariantCulture, out var result7);
		settingsNumericEntry8.SetValue(maximumProperty3, result7);
		BindableProperty minimumProperty5 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result8);
		settingsNumericEntry8.SetValue(minimumProperty5, result8);
		bindingExtension28.Mode = BindingMode.TwoWay;
		bindingExtension28.Path = "VagGroup";
		bindingExtension28.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.VagGroup, true) : default((string, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "VagGroup")
		});
		bindingExtension28.TypedBinding.Mode = bindingExtension28.Mode;
		bindingExtension28.TypedBinding.Converter = bindingExtension28.Converter;
		bindingExtension28.TypedBinding.ConverterParameter = bindingExtension28.ConverterParameter;
		bindingExtension28.TypedBinding.StringFormat = bindingExtension28.StringFormat;
		bindingExtension28.TypedBinding.Source = bindingExtension28.Source;
		bindingExtension28.TypedBinding.UpdateSourceEventName = bindingExtension28.UpdateSourceEventName;
		bindingExtension28.TypedBinding.FallbackValue = bindingExtension28.FallbackValue;
		bindingExtension28.TypedBinding.TargetNullValue = bindingExtension28.TargetNullValue;
		BindingBase typedBinding28 = bindingExtension28.TypedBinding;
		settingsNumericEntry8.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding28);
		verticalStackLayout4.Children.Add(settingsNumericEntry8);
		translateExtension27.Text = "PidEditor_VagItemInGroup";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsNumericEntry9.SetBinding(SettingsEntryItemBase.TitleProperty, binding29);
		settingsNumericEntry9.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty4 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("4", NumberStyles.Number, CultureInfo.InvariantCulture, out var result9);
		settingsNumericEntry9.SetValue(maximumProperty4, result9);
		BindableProperty minimumProperty6 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result10);
		settingsNumericEntry9.SetValue(minimumProperty6, result10);
		bindingExtension29.Mode = BindingMode.TwoWay;
		bindingExtension29.Path = "VagItemInGroup";
		bindingExtension29.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.VagItemInGroup, true) : default((string, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "VagItemInGroup")
		});
		bindingExtension29.TypedBinding.Mode = bindingExtension29.Mode;
		bindingExtension29.TypedBinding.Converter = bindingExtension29.Converter;
		bindingExtension29.TypedBinding.ConverterParameter = bindingExtension29.ConverterParameter;
		bindingExtension29.TypedBinding.StringFormat = bindingExtension29.StringFormat;
		bindingExtension29.TypedBinding.Source = bindingExtension29.Source;
		bindingExtension29.TypedBinding.UpdateSourceEventName = bindingExtension29.UpdateSourceEventName;
		bindingExtension29.TypedBinding.FallbackValue = bindingExtension29.FallbackValue;
		bindingExtension29.TypedBinding.TargetNullValue = bindingExtension29.TargetNullValue;
		BindingBase typedBinding29 = bindingExtension29.TypedBinding;
		settingsNumericEntry9.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding29);
		verticalStackLayout4.Children.Add(settingsNumericEntry9);
		translateExtension28.Text = "common_Apply";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding30);
		settingsButton2.Tapped += customPIDEditor.btnApplyVagGroup_Tapped;
		verticalStackLayout4.Children.Add(settingsButton2);
		verticalStackLayout5.Children.Add(verticalStackLayout4);
		verticalStackLayout7.Children.Add(verticalStackLayout5);
		bindingExtension30.Path = "Type";
		bindingExtension30.Mode = BindingMode.OneWay;
		staticResourceExtension20.Key = "EnumValueToFalseConverter";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "EnumValueToFalseConverter"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array40;
		int num20;
		object[] array39 = (array40 = new object[(num20 = 0) + 5]);
		array39[0] = bindingExtension30;
		array39[1] = verticalStackLayout6;
		array39[2] = verticalStackLayout7;
		array39[3] = scrollView;
		array39[4] = customPIDEditor;
		object obj29;
		xamlServiceProvider22.Add(typeFromHandle21, obj29 = new SimpleValueTargetProvider(array39, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(153, 34)));
		object converter7 = staticResourceExtension51.ProvideValue(xamlServiceProvider22);
		bindingExtension30.Converter = (IValueConverter)converter7;
		bindingExtension30.ConverterParameter = "3";
		bindingExtension30.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
		});
		bindingExtension30.TypedBinding.Mode = bindingExtension30.Mode;
		bindingExtension30.TypedBinding.Converter = bindingExtension30.Converter;
		bindingExtension30.TypedBinding.ConverterParameter = bindingExtension30.ConverterParameter;
		bindingExtension30.TypedBinding.StringFormat = bindingExtension30.StringFormat;
		bindingExtension30.TypedBinding.Source = bindingExtension30.Source;
		bindingExtension30.TypedBinding.UpdateSourceEventName = bindingExtension30.UpdateSourceEventName;
		bindingExtension30.TypedBinding.FallbackValue = bindingExtension30.FallbackValue;
		bindingExtension30.TypedBinding.TargetNullValue = bindingExtension30.TargetNullValue;
		BindingBase typedBinding30 = bindingExtension30.TypedBinding;
		verticalStackLayout6.SetBinding(VisualElement.IsVisibleProperty, typedBinding30);
		staticResourceExtension21.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array42;
		int num21;
		object[] array41 = (array42 = new object[(num21 = 0) + 4]);
		array41[0] = verticalStackLayout6;
		array41[1] = verticalStackLayout7;
		array41[2] = scrollView;
		array41[3] = customPIDEditor;
		object obj30;
		xamlServiceProvider23.Add(typeFromHandle22, obj30 = new SimpleValueTargetProvider(array41, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(153, 155)));
		object obj31 = staticResourceExtension52.ProvideValue(xamlServiceProvider23);
		verticalStackLayout6.SetValue(VisualElement.StyleProperty, (obj31 == null || !typeof(BindingBase).IsAssignableFrom(obj31.GetType())) ? obj31 : obj31);
		translateExtension29.Text = "PidEditor_Minimum";
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
		settingsNumericEntry10.SetBinding(SettingsEntryItemBase.TitleProperty, binding31);
		bindingExtension31.Mode = BindingMode.TwoWay;
		bindingExtension31.Path = "Minimum";
		bindingExtension31.TypedBinding = new TypedBinding<CustomPID, double>((CustomPID P_0) => (P_0 != null) ? (P_0.Minimum, true) : default((double, bool)), (CustomPID P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Minimum = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Minimum")
		});
		bindingExtension31.TypedBinding.Mode = bindingExtension31.Mode;
		bindingExtension31.TypedBinding.Converter = bindingExtension31.Converter;
		bindingExtension31.TypedBinding.ConverterParameter = bindingExtension31.ConverterParameter;
		bindingExtension31.TypedBinding.StringFormat = bindingExtension31.StringFormat;
		bindingExtension31.TypedBinding.Source = bindingExtension31.Source;
		bindingExtension31.TypedBinding.UpdateSourceEventName = bindingExtension31.UpdateSourceEventName;
		bindingExtension31.TypedBinding.FallbackValue = bindingExtension31.FallbackValue;
		bindingExtension31.TypedBinding.TargetNullValue = bindingExtension31.TargetNullValue;
		BindingBase typedBinding31 = bindingExtension31.TypedBinding;
		settingsNumericEntry10.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding31);
		verticalStackLayout6.Children.Add(settingsNumericEntry10);
		translateExtension30.Text = "PidEditor_Maximum";
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension30).ProvideValue((IServiceProvider)null);
		settingsNumericEntry11.SetBinding(SettingsEntryItemBase.TitleProperty, binding32);
		bindingExtension32.Mode = BindingMode.TwoWay;
		bindingExtension32.Path = "Maximum";
		bindingExtension32.TypedBinding = new TypedBinding<CustomPID, double>((CustomPID P_0) => (P_0 != null) ? (P_0.Maximum, true) : default((double, bool)), (CustomPID P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Maximum = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Maximum")
		});
		bindingExtension32.TypedBinding.Mode = bindingExtension32.Mode;
		bindingExtension32.TypedBinding.Converter = bindingExtension32.Converter;
		bindingExtension32.TypedBinding.ConverterParameter = bindingExtension32.ConverterParameter;
		bindingExtension32.TypedBinding.StringFormat = bindingExtension32.StringFormat;
		bindingExtension32.TypedBinding.Source = bindingExtension32.Source;
		bindingExtension32.TypedBinding.UpdateSourceEventName = bindingExtension32.UpdateSourceEventName;
		bindingExtension32.TypedBinding.FallbackValue = bindingExtension32.FallbackValue;
		bindingExtension32.TypedBinding.TargetNullValue = bindingExtension32.TargetNullValue;
		BindingBase typedBinding32 = bindingExtension32.TypedBinding;
		settingsNumericEntry11.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding32);
		verticalStackLayout6.Children.Add(settingsNumericEntry11);
		translateExtension31.Text = "PidEditor_Units";
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)translateExtension31).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding33);
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, units);
		bindingExtension33.Mode = BindingMode.TwoWay;
		staticResourceExtension22.Key = "UnitsToIntConverter";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "UnitsToIntConverter"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array44;
		int num22;
		object[] array43 = (array44 = new object[(num22 = 0) + 6]);
		array43[0] = bindingExtension33;
		array43[1] = settingsPicker;
		array43[2] = verticalStackLayout6;
		array43[3] = verticalStackLayout7;
		array43[4] = scrollView;
		array43[5] = customPIDEditor;
		object obj32;
		xamlServiceProvider24.Add(typeFromHandle23, obj32 = new SimpleValueTargetProvider(array43, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(159, 21)));
		object converter8 = staticResourceExtension53.ProvideValue(xamlServiceProvider24);
		bindingExtension33.Converter = (IValueConverter)converter8;
		bindingExtension33.Path = "Units";
		bindingExtension33.TypedBinding = new TypedBinding<CustomPID, UnitsHelper.Units>((CustomPID P_0) => (P_0 != null) ? (P_0.Units, true) : default((UnitsHelper.Units, bool)), (CustomPID P_0, UnitsHelper.Units P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Units = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Units")
		});
		bindingExtension33.TypedBinding.Mode = bindingExtension33.Mode;
		bindingExtension33.TypedBinding.Converter = bindingExtension33.Converter;
		bindingExtension33.TypedBinding.ConverterParameter = bindingExtension33.ConverterParameter;
		bindingExtension33.TypedBinding.StringFormat = bindingExtension33.StringFormat;
		bindingExtension33.TypedBinding.Source = bindingExtension33.Source;
		bindingExtension33.TypedBinding.UpdateSourceEventName = bindingExtension33.UpdateSourceEventName;
		bindingExtension33.TypedBinding.FallbackValue = bindingExtension33.FallbackValue;
		bindingExtension33.TypedBinding.TargetNullValue = bindingExtension33.TargetNullValue;
		BindingBase typedBinding33 = bindingExtension33.TypedBinding;
		settingsPicker.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding33);
		verticalStackLayout6.Children.Add(settingsPicker);
		translateExtension32.Text = "PidEditor_Priority";
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)translateExtension32).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding34);
		bindingExtension34.Mode = BindingMode.TwoWay;
		staticResourceExtension23.Key = "SkipCyclesIntToPriorityStringConverter";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "SkipCyclesIntToPriorityStringConverter"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array46;
		int num23;
		object[] array45 = (array46 = new object[(num23 = 0) + 6]);
		array45[0] = bindingExtension34;
		array45[1] = settingsPicker2;
		array45[2] = verticalStackLayout6;
		array45[3] = verticalStackLayout7;
		array45[4] = scrollView;
		array45[5] = customPIDEditor;
		object obj33;
		xamlServiceProvider25.Add(typeFromHandle24, obj33 = new SimpleValueTargetProvider(array45, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj33);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj33);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(160, 96)));
		object converter9 = staticResourceExtension54.ProvideValue(xamlServiceProvider25);
		bindingExtension34.Converter = (IValueConverter)converter9;
		bindingExtension34.Path = "SkipCycles";
		bindingExtension34.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.SkipCycles, true) : default((int, bool)), (CustomPID P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SkipCycles = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "SkipCycles")
		});
		bindingExtension34.TypedBinding.Mode = bindingExtension34.Mode;
		bindingExtension34.TypedBinding.Converter = bindingExtension34.Converter;
		bindingExtension34.TypedBinding.ConverterParameter = bindingExtension34.ConverterParameter;
		bindingExtension34.TypedBinding.StringFormat = bindingExtension34.StringFormat;
		bindingExtension34.TypedBinding.Source = bindingExtension34.Source;
		bindingExtension34.TypedBinding.UpdateSourceEventName = bindingExtension34.UpdateSourceEventName;
		bindingExtension34.TypedBinding.FallbackValue = bindingExtension34.FallbackValue;
		bindingExtension34.TypedBinding.TargetNullValue = bindingExtension34.TargetNullValue;
		BindingBase typedBinding34 = bindingExtension34.TypedBinding;
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding34);
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value11);
		verticalStackLayout6.Children.Add(settingsPicker2);
		translateExtension33.Text = "PidEditor_OverrideRole";
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)translateExtension33).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.TitleProperty, binding35);
		translateExtension34.Text = "PidEditor_DontTouchRoles";
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension34).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.DescriptionProperty, binding36);
		staticResourceExtension24.Key = "DarkError";
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array48;
		int num24;
		object[] array47 = (array48 = new object[(num24 = 0) + 6]);
		array47[0] = appThemeBindingExtension3;
		array47[1] = settingsPicker3;
		array47[2] = verticalStackLayout6;
		array47[3] = verticalStackLayout7;
		array47[4] = scrollView;
		array47[5] = customPIDEditor;
		object obj34;
		xamlServiceProvider26.Add(typeFromHandle25, obj34 = new SimpleValueTargetProvider(array47, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(194, 21)));
		object dark3 = staticResourceExtension55.ProvideValue(xamlServiceProvider26);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension25.Key = "LightError";
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array50;
		int num25;
		object[] array49 = (array50 = new object[(num25 = 0) + 6]);
		array49[0] = appThemeBindingExtension3;
		array49[1] = settingsPicker3;
		array49[2] = verticalStackLayout6;
		array49[3] = verticalStackLayout7;
		array49[4] = scrollView;
		array49[5] = customPIDEditor;
		object obj35;
		xamlServiceProvider27.Add(typeFromHandle26, obj35 = new SimpleValueTargetProvider(array49, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(194, 21)));
		object light3 = staticResourceExtension56.ProvideValue(xamlServiceProvider27);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		xamlServiceProvider28.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsPicker3, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(194, 21)));
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider28);
		settingsPicker3.SetBinding(SettingsItemBase.DescriptionColorProperty, binding37);
		settingsPicker3.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension35.Mode = BindingMode.TwoWay;
		staticResourceExtension26.Key = "EnumToIntConverter";
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
		{
			Key = "EnumToIntConverter"
		};
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array52;
		int num26;
		object[] array51 = (array52 = new object[(num26 = 0) + 6]);
		array51[0] = bindingExtension35;
		array51[1] = settingsPicker3;
		array51[2] = verticalStackLayout6;
		array51[3] = verticalStackLayout7;
		array51[4] = scrollView;
		array51[5] = customPIDEditor;
		object obj36;
		xamlServiceProvider29.Add(typeFromHandle27, obj36 = new SimpleValueTargetProvider(array51, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider29.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(197, 21)));
		object converter10 = staticResourceExtension57.ProvideValue(xamlServiceProvider29);
		bindingExtension35.Converter = (IValueConverter)converter10;
		bindingExtension35.Path = "Role";
		bindingExtension35.TypedBinding = new TypedBinding<CustomPID, Roles>((CustomPID P_0) => (P_0 != null) ? (P_0.Role, true) : default((Roles, bool)), (CustomPID P_0, Roles P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Role = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Role")
		});
		bindingExtension35.TypedBinding.Mode = bindingExtension35.Mode;
		bindingExtension35.TypedBinding.Converter = bindingExtension35.Converter;
		bindingExtension35.TypedBinding.ConverterParameter = bindingExtension35.ConverterParameter;
		bindingExtension35.TypedBinding.StringFormat = bindingExtension35.StringFormat;
		bindingExtension35.TypedBinding.Source = bindingExtension35.Source;
		bindingExtension35.TypedBinding.UpdateSourceEventName = bindingExtension35.UpdateSourceEventName;
		bindingExtension35.TypedBinding.FallbackValue = bindingExtension35.FallbackValue;
		bindingExtension35.TypedBinding.TargetNullValue = bindingExtension35.TargetNullValue;
		BindingBase typedBinding35 = bindingExtension35.TypedBinding;
		settingsPicker3.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding35);
		verticalStackLayout6.Children.Add(settingsPicker3);
		verticalStackLayout7.Children.Add(verticalStackLayout6);
		translateExtension35.Text = "PidEditor_BeforeCommands";
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)translateExtension35).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry4.SetBinding(SettingsVerticalItemBase.TitleProperty, binding38);
		bindingExtension36.Mode = BindingMode.TwoWay;
		bindingExtension36.Path = "BeforeCommand";
		bindingExtension36.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.BeforeCommand, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BeforeCommand = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "BeforeCommand")
		});
		bindingExtension36.TypedBinding.Mode = bindingExtension36.Mode;
		bindingExtension36.TypedBinding.Converter = bindingExtension36.Converter;
		bindingExtension36.TypedBinding.ConverterParameter = bindingExtension36.ConverterParameter;
		bindingExtension36.TypedBinding.StringFormat = bindingExtension36.StringFormat;
		bindingExtension36.TypedBinding.Source = bindingExtension36.Source;
		bindingExtension36.TypedBinding.UpdateSourceEventName = bindingExtension36.UpdateSourceEventName;
		bindingExtension36.TypedBinding.FallbackValue = bindingExtension36.FallbackValue;
		bindingExtension36.TypedBinding.TargetNullValue = bindingExtension36.TargetNullValue;
		BindingBase typedBinding36 = bindingExtension36.TypedBinding;
		settingsLongTextEntry4.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding36);
		verticalStackLayout7.Children.Add(settingsLongTextEntry4);
		translateExtension36.Text = "PidEditor_AfterCommands";
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)translateExtension36).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry5.SetBinding(SettingsVerticalItemBase.TitleProperty, binding39);
		bindingExtension37.Mode = BindingMode.TwoWay;
		bindingExtension37.Path = "AfterCommand";
		bindingExtension37.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.AfterCommand, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AfterCommand = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "AfterCommand")
		});
		bindingExtension37.TypedBinding.Mode = bindingExtension37.Mode;
		bindingExtension37.TypedBinding.Converter = bindingExtension37.Converter;
		bindingExtension37.TypedBinding.ConverterParameter = bindingExtension37.ConverterParameter;
		bindingExtension37.TypedBinding.StringFormat = bindingExtension37.StringFormat;
		bindingExtension37.TypedBinding.Source = bindingExtension37.Source;
		bindingExtension37.TypedBinding.UpdateSourceEventName = bindingExtension37.UpdateSourceEventName;
		bindingExtension37.TypedBinding.FallbackValue = bindingExtension37.FallbackValue;
		bindingExtension37.TypedBinding.TargetNullValue = bindingExtension37.TargetNullValue;
		BindingBase typedBinding37 = bindingExtension37.TypedBinding;
		settingsLongTextEntry5.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding37);
		verticalStackLayout7.Children.Add(settingsLongTextEntry5);
		translateExtension37.Text = "PidEditor_ValueToTextConversion";
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)translateExtension37).ProvideValue((IServiceProvider)null);
		settingsLongTextEditor.SetBinding(SettingsVerticalItemBase.TitleProperty, binding40);
		bindingExtension38.Mode = BindingMode.TwoWay;
		bindingExtension38.Path = "TextValueVariants";
		bindingExtension38.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.TextValueVariants, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TextValueVariants = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "TextValueVariants")
		});
		bindingExtension38.TypedBinding.Mode = bindingExtension38.Mode;
		bindingExtension38.TypedBinding.Converter = bindingExtension38.Converter;
		bindingExtension38.TypedBinding.ConverterParameter = bindingExtension38.ConverterParameter;
		bindingExtension38.TypedBinding.StringFormat = bindingExtension38.StringFormat;
		bindingExtension38.TypedBinding.Source = bindingExtension38.Source;
		bindingExtension38.TypedBinding.UpdateSourceEventName = bindingExtension38.UpdateSourceEventName;
		bindingExtension38.TypedBinding.FallbackValue = bindingExtension38.FallbackValue;
		bindingExtension38.TypedBinding.TargetNullValue = bindingExtension38.TargetNullValue;
		BindingBase typedBinding38 = bindingExtension38.TypedBinding;
		settingsLongTextEditor.SetBinding(SettingsLongTextEditor.ValueProperty, typedBinding38);
		verticalStackLayout7.Children.Add(settingsLongTextEditor);
		translateExtension38.Text = "PidEditor_UnitsOverride";
		BindingBase binding41 = ((IMarkupExtension<BindingBase>)translateExtension38).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding41);
		settingsAction.Tapped += customPIDEditor.btnUnitsOverride_Tapped;
		verticalStackLayout7.Children.Add(settingsAction);
		translateExtension39.Text = "PidEditor_OverrideAbrpRole";
		BindingBase binding42 = ((IMarkupExtension<BindingBase>)translateExtension39).ProvideValue((IServiceProvider)null);
		settingsPicker4.SetBinding(SettingsItemBase.TitleProperty, binding42);
		staticResourceExtension27.Key = "DarkError";
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array54;
		int num27;
		object[] array53 = (array54 = new object[(num27 = 0) + 5]);
		array53[0] = appThemeBindingExtension4;
		array53[1] = settingsPicker4;
		array53[2] = verticalStackLayout7;
		array53[3] = scrollView;
		array53[4] = customPIDEditor;
		object obj37;
		xamlServiceProvider30.Add(typeFromHandle28, obj37 = new SimpleValueTargetProvider(array53, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 17)));
		object dark4 = staticResourceExtension58.ProvideValue(xamlServiceProvider30);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension28.Key = "LightError";
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array56;
		int num28;
		object[] array55 = (array56 = new object[(num28 = 0) + 5]);
		array55[0] = appThemeBindingExtension4;
		array55[1] = settingsPicker4;
		array55[2] = verticalStackLayout7;
		array55[3] = scrollView;
		array55[4] = customPIDEditor;
		object obj38;
		xamlServiceProvider31.Add(typeFromHandle29, obj38 = new SimpleValueTargetProvider(array55, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 17)));
		object light4 = staticResourceExtension59.ProvideValue(xamlServiceProvider31);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		xamlServiceProvider32.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsPicker4, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 17)));
		BindingBase binding43 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider32);
		settingsPicker4.SetBinding(SettingsItemBase.DescriptionColorProperty, binding43);
		settingsPicker4.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension39.Mode = BindingMode.TwoWay;
		staticResourceExtension29.Key = "EnumToIntConverter";
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension
		{
			Key = "EnumToIntConverter"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array58;
		int num29;
		object[] array57 = (array58 = new object[(num29 = 0) + 5]);
		array57[0] = bindingExtension39;
		array57[1] = settingsPicker4;
		array57[2] = verticalStackLayout7;
		array57[3] = scrollView;
		array57[4] = customPIDEditor;
		object obj39;
		xamlServiceProvider33.Add(typeFromHandle30, obj39 = new SimpleValueTargetProvider(array57, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj39);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj39);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(216, 17)));
		object converter11 = staticResourceExtension60.ProvideValue(xamlServiceProvider33);
		bindingExtension39.Converter = (IValueConverter)converter11;
		bindingExtension39.Path = "ABRPRole";
		bindingExtension39.TypedBinding = new TypedBinding<CustomPID, ABRPRoles>((CustomPID P_0) => (P_0 != null) ? (P_0.ABRPRole, true) : default((ABRPRoles, bool)), (CustomPID P_0, ABRPRoles P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ABRPRole = P_1;
			}
		}, new Tuple<Func<CustomPID, object>, string>[1]
		{
			new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "ABRPRole")
		});
		bindingExtension39.TypedBinding.Mode = bindingExtension39.Mode;
		bindingExtension39.TypedBinding.Converter = bindingExtension39.Converter;
		bindingExtension39.TypedBinding.ConverterParameter = bindingExtension39.ConverterParameter;
		bindingExtension39.TypedBinding.StringFormat = bindingExtension39.StringFormat;
		bindingExtension39.TypedBinding.Source = bindingExtension39.Source;
		bindingExtension39.TypedBinding.UpdateSourceEventName = bindingExtension39.UpdateSourceEventName;
		bindingExtension39.TypedBinding.FallbackValue = bindingExtension39.FallbackValue;
		bindingExtension39.TypedBinding.TargetNullValue = bindingExtension39.TargetNullValue;
		BindingBase typedBinding39 = bindingExtension39.TypedBinding;
		settingsPicker4.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding39);
		verticalStackLayout7.Children.Add(settingsPicker4);
		translateExtension40.Text = "PidEditor_Test";
		BindingBase binding44 = ((IMarkupExtension<BindingBase>)translateExtension40).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding44);
		settingsButton3.Tapped += customPIDEditor.btnTestPid_Tapped;
		verticalStackLayout7.Children.Add(settingsButton3);
		verticalStackLayout7.Children.Add(label4);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		xamlServiceProvider34.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(225, 17)));
		object obj40 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider34);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj40 == null || !typeof(BindingBase).IsAssignableFrom(obj40.GetType())) ? ((object)(bool)obj40) : obj40);
		staticResourceExtension30.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array60;
		int num30;
		object[] array59 = (array60 = new object[(num30 = 0) + 5]);
		array59[0] = appThemeBindingExtension5;
		array59[1] = boxView;
		array59[2] = verticalStackLayout7;
		array59[3] = scrollView;
		array59[4] = customPIDEditor;
		object obj41;
		xamlServiceProvider35.Add(typeFromHandle31, obj41 = new SimpleValueTargetProvider(array59, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider35.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(228, 17)));
		object light5 = staticResourceExtension61.ProvideValue(xamlServiceProvider35);
		appThemeBindingExtension5.Light = light5;
		staticResourceExtension31.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array62;
		int num31;
		object[] array61 = (array62 = new object[(num31 = 0) + 5]);
		array61[0] = appThemeBindingExtension5;
		array61[1] = boxView;
		array61[2] = verticalStackLayout7;
		array61[3] = scrollView;
		array61[4] = customPIDEditor;
		object obj42;
		xamlServiceProvider36.Add(typeFromHandle32, obj42 = new SimpleValueTargetProvider(array61, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customPIDEditor));
		xamlServiceProvider36.Add(typeof(IReferenceProvider), obj42);
		xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj42);
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(228, 17)));
		object dark5 = staticResourceExtension62.ProvideValue(xamlServiceProvider36);
		appThemeBindingExtension5.Dark = dark5;
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		xamlServiceProvider37.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(228, 17)));
		BindingBase binding45 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider37);
		boxView.SetBinding(BoxView.ColorProperty, binding45);
		verticalStackLayout7.Children.Add(boxView);
		scrollView.Content = verticalStackLayout7;
		customPIDEditor.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
