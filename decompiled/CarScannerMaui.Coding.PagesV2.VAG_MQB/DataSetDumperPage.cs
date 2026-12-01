using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.Coding.PagesV2.VAG_MQB;

[XamlFilePath("Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml")]
public class DataSetDumperPage : ContentPage, IQueryAttributable
{
	private MQBParametrizeBase coding;

	private bool first_appearing = true;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootStackLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryPassword;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelDebug;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker unitPicker;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnUpdateState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnExport;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnImport;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Entry entryValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSaveNewValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public DataSetDumperPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 14);
		InitializeComponent();
		SetPickerItems();
		panelDebug.IsVisible = SharedSettings.Current.DeveloperMode;
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 23);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		coding = (MQBParametrizeBase)required;
		BindingContext = coding;
		try
		{
			if (string.IsNullOrEmpty(coding.RequestHeader) && coding.RequestHeader.Length == 3)
			{
				string unitIdFromRequestHeader = VagUnitHelper.GetUnitIdFromRequestHeader(coding.RequestHeader);
				unitPicker.Value = unitIdFromRequestHeader;
			}
		}
		catch (Exception)
		{
		}
	}

	private void SetPickerItems()
	{
		int[] source = new int[57]
		{
			1, 2, 3, 4, 5, 6, 8, 9, 14, 16,
			17, 19, 20, 21, 22, 23, 24, 25, 27, 32,
			33, 34, 35, 37, 38, 40, 50, 52, 54, 55,
			60, 61, 66, 68, 71, 82, 85, 87, 81, 83,
			95, 101, 105, 108, 109, 111, 113, 117, 118, 119,
			127, 148, 149, 165, 187, 188, 183
		};
		unitPicker.ItemsSource = source.Select((int num) => num.ToString("X2")).ToArray();
		unitPicker.Value = "5F";
	}

	private void unitPicker_SelectedIndexChanged(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("unitPicker_SelectedIndexChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 55);
		string text = (string)unitPicker.SelectedItem;
		if (!string.IsNullOrEmpty(text) && coding != null)
		{
			string requestHeaderForMQBUnit = VagUnitHelper.GetRequestHeaderForMQBUnit(text);
			string responseHeaderForMQBUnit = VagUnitHelper.GetResponseHeaderForMQBUnit(text);
			coding.RequestHeader = requestHeaderForMQBUnit;
			coding.ResponseHeader = responseHeaderForMQBUnit;
		}
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 70);
		if (!first_appearing)
		{
			return;
		}
		first_appearing = false;
		activityFrame.IsVisible = true;
		entryValue.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + text;
			});
		});
		await coding.UpdateCurrentState("", progress);
		activityFrame.IsVisible = false;
		entryValue.IsEnabled = true;
	}

	public async Task UpdateState()
	{
		LifecycleLogger.LogFire("UpdateState", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 88);
		activityFrame.IsVisible = true;
		entryValue.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + text;
			});
		});
		await coding.UpdateCurrentState(coding.Password, progress);
		activityFrame.IsVisible = false;
		entryValue.IsEnabled = true;
	}

	private async void BtnUpdateState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnUpdateState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 104);
		UpdateState();
	}

	private async void btnSaveState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSaveState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 110);
		string text = entryValue.Text;
		text = text.Replace("0x", "").Replace("0X", "").Replace(",", "")
			.Replace(" ", "")
			.Trim();
		try
		{
			BitHelpers.ConvertHexToBytesX(text);
		}
		catch (Exception ex)
		{
			_ = ex;
			await DisplayAlert(Translate.GetString("coding_WrongInputFormatTitle"), Translate.GetString("coding_WrongInputFormatText") + "\n010203AABBCCDDEEFF", "OK");
			return;
		}
		byte[] originalData = null;
		try
		{
			originalData = BitHelpers.ConvertHexToBytesX(coding.CurrentState);
		}
		catch (Exception)
		{
		}
		if (coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", Translate.GetString("common_FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		if (SharedSettings.Current.CodingsCounter >= 3 && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", string.Format(Translate.GetString("coding_FreeCodingsFinished"), SharedSettings.Current.CodingsCounter, 3), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		activityFrame.IsVisible = true;
		entryValue.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text2) =>
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				activityFrame.Text = text2;
			});
		});
		CodingRequestResult codingRequestResult = await coding.Execute(entryPassword.Value, text, coding.CurrentState, progress, originalData);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
		}
		else
		{
			SharedSettings.Current.CodingsCounter++;
		}
		await coding.UpdateCurrentState(coding.Password, progress);
		activityFrame.IsVisible = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		entryValue.IsEnabled = true;
	}

	private async void btnExport_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnExport_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 182);
		if (!string.IsNullOrEmpty(coding.CurrentState))
		{
			try
			{
				await Share.RequestAsync(coding.CurrentState);
			}
			catch (Exception)
			{
			}
		}
	}

	private async void btnImport_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnImport_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\DataSetDumperPage.xaml.cs", 199);
		try
		{
			FileResult fileResult = await FilePicker.PickAsync();
			if (fileResult == null)
			{
				return;
			}
			using Stream stream = await fileResult.OpenReadAsync();
			using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			string text = streamReader.ReadToEnd();
			entryValue.Text = text;
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootStackLayout")]
	[MemberNotNull("entryPassword")]
	[MemberNotNull("panelDebug")]
	[MemberNotNull("unitPicker")]
	[MemberNotNull("btnUpdateState")]
	[MemberNotNull("labelState")]
	[MemberNotNull("btnExport")]
	[MemberNotNull("btnImport")]
	[MemberNotNull("entryValue")]
	[MemberNotNull("btnSaveNewValue")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter emptyStringToFalseConverter = new EmptyStringToFalseConverter();
		EmptyStringToTrueConverter emptyStringToTrueConverter = new EmptyStringToTrueConverter();
		VagCodingPlatformToTrueConverter vagCodingPlatformToTrueConverter = new VagCodingPlatformToTrueConverter();
		IntToHexConverter intToHexConverter = new IntToHexConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Span span = new Span();
		Span span2 = new Span();
		BindingExtension bindingExtension4 = new BindingExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label3 = new Label();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Span span4 = new Span();
		BindingExtension bindingExtension8 = new BindingExtension();
		Span span5 = new Span();
		FormattedString formattedString2 = new FormattedString();
		Label label4 = new Label();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label5 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		SettingsPicker settingsPicker = new SettingsPicker();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry2 = new SettingsShortTextEntry();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Span span6 = new Span();
		Span span7 = new Span();
		BindingExtension bindingExtension15 = new BindingExtension();
		Span span8 = new Span();
		FormattedString formattedString3 = new FormattedString();
		Label label6 = new Label();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		SettingsButton settingsButton3 = new SettingsButton();
		BindingExtension bindingExtension16 = new BindingExtension();
		Entry entry = new Entry();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		Label label7 = new Label();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		TranslateExtension translateExtension10 = new TranslateExtension();
		Label label8 = new Label();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		DataSetDumperPage dataSetDumperPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dataSetDumperPage = this) ?? new NameScope());
		NameScope.SetNameScope(dataSetDumperPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)dataSetDumperPage);
		if (dataSetDumperPage.StyleId == null)
		{
			dataSetDumperPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootStackLayout", (object)verticalStackLayout3);
		if (verticalStackLayout3.StyleId == null)
		{
			verticalStackLayout3.StyleId = "rootStackLayout";
		}
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryPassword", (object)settingsShortTextEntry);
		if (settingsShortTextEntry.StyleId == null)
		{
			settingsShortTextEntry.StyleId = "entryPassword";
		}
		label4.transientNamescope = nameScope;
		formattedString2.transientNamescope = nameScope;
		span4.transientNamescope = nameScope;
		span5.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelDebug", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "panelDebug";
		}
		settingsNumericEntry.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("unitPicker", (object)settingsPicker);
		if (settingsPicker.StyleId == null)
		{
			settingsPicker.StyleId = "unitPicker";
		}
		settingsShortTextEntry2.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUpdateState", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnUpdateState";
		}
		label6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelState", (object)label6);
		if (label6.StyleId == null)
		{
			label6.StyleId = "labelState";
		}
		formattedString3.transientNamescope = nameScope;
		span6.transientNamescope = nameScope;
		span7.transientNamescope = nameScope;
		span8.transientNamescope = nameScope;
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnExport", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnExport";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnImport", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnImport";
		}
		entry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryValue", (object)entry);
		if (entry.StyleId == null)
		{
			entry.StyleId = "entryValue";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSaveNewValue", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnSaveNewValue";
		}
		label7.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = dataSetDumperPage;
		rootStackLayout = verticalStackLayout3;
		entryPassword = settingsShortTextEntry;
		panelDebug = verticalStackLayout2;
		unitPicker = settingsPicker;
		btnUpdateState = settingsButton;
		labelState = label6;
		btnExport = settingsButton2;
		btnImport = settingsButton3;
		entryValue = entry;
		btnSaveNewValue = settingsButton4;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dataSetDumperPage.SetBinding(Page.TitleProperty, binding);
		dataSetDumperPage.Loaded += dataSetDumperPage.page_Loaded;
		dataSetDumperPage.Resources.Add("EmptyStringToFalseConverter", emptyStringToFalseConverter);
		dataSetDumperPage.Resources.Add("EmptyStringToTrueConverter", emptyStringToTrueConverter);
		dataSetDumperPage.Resources.Add("VagCodingPlatformToTrueConverter", vagCodingPlatformToTrueConverter);
		dataSetDumperPage.Resources.Add("IntToHexConverter", intToHexConverter);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout3;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = dataSetDumperPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 59)));
		object obj2 = staticResourceExtension16.ProvideValue(xamlServiceProvider);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout3;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = dataSetDumperPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 21)));
		object obj4 = staticResourceExtension17.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension.Path = "Name";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(DataSetDumperPage).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout3.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label2;
		array3[1] = verticalStackLayout3;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = dataSetDumperPage;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 24)));
		object obj6 = staticResourceExtension18.ProvideValue(xamlServiceProvider4);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension2.Path = "Description";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(DataSetDumperPage).Assembly));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider5);
		label2.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout3.Children.Add(label2);
		staticResourceExtension4.Key = "EmptyStringToFalseConverter";
		bindingExtension3.Converter = emptyStringToFalseConverter;
		bindingExtension3.Path = "InnerDescription";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver3.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider6.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(DataSetDumperPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider6);
		label3.SetBinding(VisualElement.IsVisibleProperty, binding4);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = label3;
		array4[1] = verticalStackLayout3;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = dataSetDumperPage;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 119)));
		object obj8 = staticResourceExtension19.ProvideValue(xamlServiceProvider7);
		label3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension2.Text = "common_Important";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding5);
		span.SetValue(Span.TextColorProperty, Colors.Red);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		bindingExtension4.Path = "InnerDescription";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver4.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver4.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider8.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(DataSetDumperPage).Assembly));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider8);
		span3.SetBinding(Span.TextProperty, binding6);
		formattedString.Spans.Add(span3);
		label3.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout3.Children.Add(label3);
		bindingExtension5.Path = "PasswordVisible";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver5.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver5.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider9.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver5, typeof(DataSetDumperPage).Assembly));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider9);
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, binding7);
		staticResourceExtension6.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = verticalStackLayout;
		array5[1] = verticalStackLayout3;
		array5[2] = scrollView;
		array5[3] = grid;
		array5[4] = dataSetDumperPage;
		object obj9;
		xamlServiceProvider10.Add(typeFromHandle10, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 76)));
		object obj10 = staticResourceExtension20.ProvideValue(xamlServiceProvider10);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension3.Text = "coding_Password";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding8);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "Password";
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver6.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver6.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver6.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider11.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver6, typeof(DataSetDumperPage).Assembly));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider11);
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, binding9);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		staticResourceExtension7.Key = "EmptyStringToFalseConverter";
		bindingExtension7.Converter = emptyStringToFalseConverter;
		bindingExtension7.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver7.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver7.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver7.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver7.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider12.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver7, typeof(DataSetDumperPage).Assembly));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider12);
		label4.SetBinding(VisualElement.IsVisibleProperty, binding10);
		staticResourceExtension8.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = label4;
		array6[1] = verticalStackLayout;
		array6[2] = verticalStackLayout3;
		array6[3] = scrollView;
		array6[4] = grid;
		array6[5] = dataSetDumperPage;
		object obj11;
		xamlServiceProvider13.Add(typeFromHandle13, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 119)));
		object obj12 = staticResourceExtension21.ProvideValue(xamlServiceProvider13);
		label4.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension4.Text = "coding_PasswordHint";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		span4.SetBinding(Span.TextProperty, binding11);
		formattedString2.Spans.Add(span4);
		bindingExtension8.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
		xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver8.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver8.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver8.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver8.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver8.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver8.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver8.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider14.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver8, typeof(DataSetDumperPage).Assembly));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider14);
		span5.SetBinding(Span.TextProperty, binding12);
		formattedString2.Spans.Add(span5);
		label4.SetValue(Label.FormattedTextProperty, formattedString2);
		verticalStackLayout.Children.Add(label4);
		bindingExtension9.Mode = BindingMode.OneWay;
		staticResourceExtension9.Key = "EmptyStringToTrueConverter";
		bindingExtension9.Converter = emptyStringToTrueConverter;
		bindingExtension9.Path = "Password";
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver9 = new XmlNamespaceResolver();
		xmlNamespaceResolver9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver9.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver9.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver9.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver9.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver9.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver9.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver9.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver9.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver9.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider15.Add(typeFromHandle15, new XamlTypeResolver(xmlNamespaceResolver9, typeof(DataSetDumperPage).Assembly));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)bindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label5.SetBinding(VisualElement.IsVisibleProperty, binding13);
		staticResourceExtension10.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = label5;
		array7[1] = verticalStackLayout;
		array7[2] = verticalStackLayout3;
		array7[3] = scrollView;
		array7[4] = grid;
		array7[5] = dataSetDumperPage;
		object obj13;
		xamlServiceProvider16.Add(typeFromHandle16, obj13 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 25)));
		object obj14 = staticResourceExtension22.ProvideValue(xamlServiceProvider16);
		label5.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		translateExtension5.Text = "coding_PasswordNotRequired";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding14);
		verticalStackLayout.Children.Add(label5);
		verticalStackLayout3.Children.Add(verticalStackLayout);
		staticResourceExtension11.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = verticalStackLayout2;
		array8[1] = verticalStackLayout3;
		array8[2] = scrollView;
		array8[3] = grid;
		array8[4] = dataSetDumperPage;
		object obj15;
		xamlServiceProvider17.Add(typeFromHandle17, obj15 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(60, 58)));
		object obj16 = staticResourceExtension23.ProvideValue(xamlServiceProvider17);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		settingsNumericEntry.SetValue(SettingsEntryItemBase.TitleProperty, "Address format length bytes:");
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(minimumProperty, result);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "AddressFormatLength";
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver10 = new XmlNamespaceResolver();
		xmlNamespaceResolver10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver10.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver10.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver10.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver10.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver10.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver10.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver10.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver10.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver10.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider18.Add(typeFromHandle18, new XamlTypeResolver(xmlNamespaceResolver10, typeof(DataSetDumperPage).Assembly));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider18);
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, binding15);
		verticalStackLayout2.Children.Add(settingsNumericEntry);
		settingsNumericEntry2.SetValue(SettingsEntryItemBase.TitleProperty, "Data length format bytes:");
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry2.SetValue(minimumProperty2, result2);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "DataLengthFormatLength";
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver11 = new XmlNamespaceResolver();
		xmlNamespaceResolver11.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver11.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver11.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver11.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver11.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver11.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver11.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver11.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver11.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver11.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver11.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider19.Add(typeFromHandle19, new XamlTypeResolver(xmlNamespaceResolver11, typeof(DataSetDumperPage).Assembly));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)bindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider19);
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, binding16);
		verticalStackLayout2.Children.Add(settingsNumericEntry2);
		verticalStackLayout3.Children.Add(verticalStackLayout2);
		settingsPicker.SetValue(SettingsItemBase.TitleProperty, "Unit:");
		settingsPicker.SelectedIndexChanged += dataSetDumperPage.unitPicker_SelectedIndexChanged;
		verticalStackLayout3.Children.Add(settingsPicker);
		settingsShortTextEntry2.SetValue(SettingsEntryItemBase.TitleProperty, "Address (HEX):");
		bindingExtension12.Mode = BindingMode.TwoWay;
		staticResourceExtension12.Key = "IntToHexConverter";
		bindingExtension12.Converter = intToHexConverter;
		bindingExtension12.Path = "Address";
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver12 = new XmlNamespaceResolver();
		xmlNamespaceResolver12.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver12.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver12.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver12.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver12.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver12.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver12.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver12.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver12.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver12.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver12.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider20.Add(typeFromHandle20, new XamlTypeResolver(xmlNamespaceResolver12, typeof(DataSetDumperPage).Assembly));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider20);
		settingsShortTextEntry2.SetBinding(SettingsShortTextEntry.ValueProperty, binding17);
		verticalStackLayout3.Children.Add(settingsShortTextEntry2);
		settingsNumericEntry3.SetValue(SettingsEntryItemBase.TitleProperty, "Data length bytes:");
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry3.SetValue(minimumProperty3, result3);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "DataLength";
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver13 = new XmlNamespaceResolver();
		xmlNamespaceResolver13.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver13.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver13.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver13.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver13.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver13.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver13.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver13.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver13.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver13.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver13.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider21.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver13, typeof(DataSetDumperPage).Assembly));
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)bindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider21);
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, binding18);
		verticalStackLayout3.Children.Add(settingsNumericEntry3);
		translateExtension6.Text = "common_Refresh";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding19);
		bindingExtension14.Mode = BindingMode.OneWay;
		bindingExtension14.Path = "HasCurrentState";
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver14 = new XmlNamespaceResolver();
		xmlNamespaceResolver14.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver14.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver14.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver14.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver14.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver14.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver14.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver14.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver14.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver14.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver14.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider22.Add(typeFromHandle22, new XamlTypeResolver(xmlNamespaceResolver14, typeof(DataSetDumperPage).Assembly));
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)bindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider22);
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, binding20);
		settingsButton.Tapped += dataSetDumperPage.BtnUpdateState_Clicked;
		verticalStackLayout3.Children.Add(settingsButton);
		label6.SetValue(Label.LineBreakModeProperty, LineBreakMode.MiddleTruncation);
		label6.SetValue(Label.MaxLinesProperty, 2);
		translateExtension7.Text = "coding_CurrentState";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		span6.SetBinding(Span.TextProperty, binding21);
		formattedString3.Spans.Add(span6);
		span7.SetValue(Span.TextProperty, " ");
		formattedString3.Spans.Add(span7);
		span8.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension15.Mode = BindingMode.OneWay;
		bindingExtension15.Path = "CurrentState";
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver15 = new XmlNamespaceResolver();
		xmlNamespaceResolver15.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver15.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver15.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver15.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver15.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver15.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver15.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver15.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver15.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver15.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver15.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider23.Add(typeFromHandle23, new XamlTypeResolver(xmlNamespaceResolver15, typeof(DataSetDumperPage).Assembly));
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)bindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider23);
		span8.SetBinding(Span.TextProperty, binding22);
		formattedString3.Spans.Add(span8);
		label6.SetValue(Label.FormattedTextProperty, formattedString3);
		verticalStackLayout3.Children.Add(label6);
		translateExtension8.Text = "common_Export";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding23);
		settingsButton2.Tapped += dataSetDumperPage.btnExport_Clicked;
		verticalStackLayout3.Children.Add(settingsButton2);
		settingsButton3.SetValue(SettingsItemBase.TitleProperty, "Import");
		settingsButton3.Tapped += dataSetDumperPage.btnImport_Clicked;
		verticalStackLayout3.Children.Add(settingsButton3);
		bindingExtension16.Mode = BindingMode.OneWay;
		bindingExtension16.Path = "CurrentState";
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver16 = new XmlNamespaceResolver();
		xmlNamespaceResolver16.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver16.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver16.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver16.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver16.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver16.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver16.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver16.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver16.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver16.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver16.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider24.Add(typeFromHandle24, new XamlTypeResolver(xmlNamespaceResolver16, typeof(DataSetDumperPage).Assembly));
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)bindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider24);
		entry.SetBinding(Entry.TextProperty, binding24);
		verticalStackLayout3.Children.Add(entry);
		settingsButton4.SetValue(SettingsItemBase.TitleProperty, "Write");
		bindingExtension17.Mode = BindingMode.OneWay;
		bindingExtension17.Path = "HasCurrentState";
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver17 = new XmlNamespaceResolver();
		xmlNamespaceResolver17.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver17.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver17.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver17.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver17.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver17.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver17.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver17.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver17.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver17.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver17.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider25.Add(typeFromHandle25, new XamlTypeResolver(xmlNamespaceResolver17, typeof(DataSetDumperPage).Assembly));
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)bindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider25);
		settingsButton4.SetBinding(VisualElement.IsVisibleProperty, binding25);
		settingsButton4.Tapped += dataSetDumperPage.btnSaveState_Clicked;
		verticalStackLayout3.Children.Add(settingsButton4);
		label7.SetValue(BindableObject.BindingContextProperty, current);
		staticResourceExtension13.Key = "VagCodingPlatformToTrueConverter";
		bindingExtension18.Converter = vagCodingPlatformToTrueConverter;
		bindingExtension18.Path = "CodingLastPlatformSelected";
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver18 = new XmlNamespaceResolver();
		xmlNamespaceResolver18.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver18.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver18.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver18.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver18.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver18.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver18.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver18.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver18.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver18.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver18.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider26.Add(typeFromHandle26, new XamlTypeResolver(xmlNamespaceResolver18, typeof(DataSetDumperPage).Assembly));
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)bindingExtension18).ProvideValue((IServiceProvider)xamlServiceProvider26);
		label7.SetBinding(VisualElement.IsVisibleProperty, binding26);
		staticResourceExtension14.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = label7;
		array9[1] = verticalStackLayout3;
		array9[2] = scrollView;
		array9[3] = grid;
		array9[4] = dataSetDumperPage;
		object obj17;
		xamlServiceProvider27.Add(typeFromHandle27, obj17 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(122, 21)));
		object obj18 = staticResourceExtension24.ProvideValue(xamlServiceProvider27);
		label7.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension9.Text = "coding_VagOpenHoodWarning";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding27);
		verticalStackLayout3.Children.Add(label7);
		staticResourceExtension15.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = label8;
		array10[1] = verticalStackLayout3;
		array10[2] = scrollView;
		array10[3] = grid;
		array10[4] = dataSetDumperPage;
		object obj19;
		xamlServiceProvider28.Add(typeFromHandle28, obj19 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataSetDumperPage));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 24)));
		object obj20 = staticResourceExtension25.ProvideValue(xamlServiceProvider28);
		label8.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		translateExtension10.Text = "coding_UseHistory";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		label8.SetBinding(Label.TextProperty, binding28);
		verticalStackLayout3.Children.Add(label8);
		scrollView.Content = verticalStackLayout3;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		dataSetDumperPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
