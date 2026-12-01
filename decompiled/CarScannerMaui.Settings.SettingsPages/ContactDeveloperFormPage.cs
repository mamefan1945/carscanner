using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\ContactDeveloperFormPage.xaml")]
public class ContactDeveloperFormPage : ContentPage, IQueryAttributable
{
	private string issueType;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEditor entryDescribeProblem;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEntry entryBrand;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEntry entryModel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryYear;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker pickerFuelType;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryEngineVolume;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEntry entryEngineModel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker pickerTransmission;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEditor entryOtherInfo;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public ContactDeveloperFormPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\ContactDeveloperFormPage.xaml.cs", 12);
		InitializeComponent();
		entryBrand.Value = SharedSettings.Current.SelectedBrand;
		pickerFuelType.Value = StaticLists.FuelTypesList[SharedSettings.Current.FuelTypeIdx];
		entryEngineVolume.Value = SharedSettings.Current.EngineDisplacement;
	}

	private async void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\ContactDeveloperFormPage.xaml.cs", 23);
		if (string.IsNullOrEmpty(entryDescribeProblem.Value) || string.IsNullOrEmpty(entryDescribeProblem.Value.Trim()))
		{
			await DisplayAlert(Translate.GetString("common_Error"), Translate.GetString("cdp_DescribeProblem"), "OK");
			return;
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(entryBrand.Value) && !string.IsNullOrEmpty(entryModel.Value))
		{
			flag = true;
		}
		int num;
		try
		{
			num = Convert.ToInt32(entryYear.Value);
		}
		catch (Exception)
		{
			num = 0;
		}
		if (num < 1996)
		{
			flag = false;
		}
		if (!flag)
		{
			await DisplayAlert(Translate.GetString("common_Error"), Translate.GetString("cdp_FIllCarDetails"), "OK");
			return;
		}
		string issue_type = "[Problem type: " + issueType + "]";
		string user_info = "[Problem description]\n" + entryDescribeProblem.Value + "\n";
		user_info = user_info + "\n[Car details:]\nBrand: " + entryBrand.Value + "\nModel: " + entryModel.Value + "\n" + $"Year: {entryYear.Value}\n" + $"Engine volume:{entryEngineVolume.Value}\n" + "Engine model:" + entryEngineModel.Value + "\nFuel type: " + pickerFuelType.Value.ToString() + "\n" + $"Transmission: {pickerTransmission.Value}\n" + "Other: " + entryOtherInfo.Value + "\n";
		string text = await SharedSettings.Current.GetSettingsReport();
		string message = issue_type + "\n" + user_info + "\n" + text;
		if (await DisplayAlert(Title, Translate.GetString("cdp_ShareMessage"), Translate.GetString("common_Yes"), Translate.GetString("common_No")))
		{
			try
			{
				await Clipboard.SetTextAsync("admin@carscanner.info");
			}
			catch (Exception)
			{
			}
		}
		if (!(await SendEmail(message)))
		{
			await ShareLog(message);
		}
	}

	private async Task<bool> ShareLog(string text)
	{
		try
		{
			await App.OBDReader.DebugWrite("\r\n[///**** CONTACT DEVELOPER REPORT:");
			await App.OBDReader.DebugWrite(text);
			await App.OBDReader.DebugWrite("\r\n[***/// END OF CONTACT DEVELOPER REPORT]");
		}
		catch (Exception)
		{
		}
		try
		{
			PCLDebugStream.CurrentInstance.Flush();
			PCLDebugStream.CurrentInstance.Close();
		}
		catch (Exception)
		{
		}
		try
		{
			await Share.RequestAsync(new ShareFileRequest(new ShareFile(PCLDebugStream.GetFilepath()))
			{
				PresentationSourceBounds = ((DeviceInfo.Platform == DevicePlatform.iOS && DeviceInfo.Idiom == DeviceIdiom.Tablet) ? new Rect(0.0, 20.0, 0.0, 0.0) : Rect.Zero)
			});
			return true;
		}
		catch (Exception ex3)
		{
			await DisplayAlert(Translate.GetString("common_Error"), ex3.Message, "OK");
			return false;
		}
	}

	private async Task<bool> SendEmail(string text)
	{
		try
		{
			EmailMessage emailMessage = new EmailMessage(" (" + PlatformHelper.AppMarketTag + ")", text, "admin@carscanner.info");
			emailMessage.BodyFormat = EmailBodyFormat.PlainText;
			emailMessage.Subject = "Car Scanner user feedback" + emailMessage.Subject;
			try
			{
				PCLDebugStream.CurrentInstance.Flush();
				PCLDebugStream.CurrentInstance.Close();
			}
			catch (Exception)
			{
			}
			string filepath = PCLDebugStream.GetFilepath();
			if (File.Exists(filepath))
			{
				emailMessage.Attachments.Add(new EmailAttachment(filepath));
			}
			await Email.ComposeAsync(emailMessage);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		ContactDeveloperFormNavigationArgs required = NavigationArgumentReader.GetRequired<ContactDeveloperFormNavigationArgs>(query);
		issueType = required.IssueType;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("entryDescribeProblem")]
	[MemberNotNull("entryBrand")]
	[MemberNotNull("entryModel")]
	[MemberNotNull("entryYear")]
	[MemberNotNull("pickerFuelType")]
	[MemberNotNull("entryEngineVolume")]
	[MemberNotNull("entryEngineModel")]
	[MemberNotNull("pickerTransmission")]
	[MemberNotNull("entryOtherInfo")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		FuelTypeConverter fuelTypeConverter = new FuelTypeConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SettingsLongTextEditor settingsLongTextEditor = new SettingsLongTextEditor();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsLongTextEntry settingsLongTextEntry2 = new SettingsLongTextEntry();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension7 = new TranslateExtension();
		List<EnumOption<FuelTypes>> fuelTypesList = StaticLists.FuelTypesList;
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SettingsLongTextEntry settingsLongTextEntry3 = new SettingsLongTextEntry();
		TranslateExtension translateExtension10 = new TranslateExtension();
		Type typeFromHandle = typeof(string);
		string text = "MT";
		string text2 = "AT";
		string text3 = "CVT";
		string text4 = "Robot (DSG, PDK, PowerShift, etc.)";
		string text5 = "Other";
		string[] value = new string[5] { text, text2, text3, text4, text5 };
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension11 = new TranslateExtension();
		SettingsLongTextEditor settingsLongTextEditor2 = new SettingsLongTextEditor();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension12 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		ContactDeveloperFormPage contactDeveloperFormPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(contactDeveloperFormPage = this) ?? new NameScope());
		NameScope.SetNameScope(contactDeveloperFormPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)contactDeveloperFormPage);
		if (contactDeveloperFormPage.StyleId == null)
		{
			contactDeveloperFormPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsLongTextEditor.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryDescribeProblem", (object)settingsLongTextEditor);
		if (settingsLongTextEditor.StyleId == null)
		{
			settingsLongTextEditor.StyleId = "entryDescribeProblem";
		}
		label.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryBrand", (object)settingsLongTextEntry);
		if (settingsLongTextEntry.StyleId == null)
		{
			settingsLongTextEntry.StyleId = "entryBrand";
		}
		settingsLongTextEntry2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryModel", (object)settingsLongTextEntry2);
		if (settingsLongTextEntry2.StyleId == null)
		{
			settingsLongTextEntry2.StyleId = "entryModel";
		}
		settingsNumericEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryYear", (object)settingsNumericEntry);
		if (settingsNumericEntry.StyleId == null)
		{
			settingsNumericEntry.StyleId = "entryYear";
		}
		settingsPicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerFuelType", (object)settingsPicker);
		if (settingsPicker.StyleId == null)
		{
			settingsPicker.StyleId = "pickerFuelType";
		}
		settingsNumericEntry2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryEngineVolume", (object)settingsNumericEntry2);
		if (settingsNumericEntry2.StyleId == null)
		{
			settingsNumericEntry2.StyleId = "entryEngineVolume";
		}
		settingsLongTextEntry3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryEngineModel", (object)settingsLongTextEntry3);
		if (settingsLongTextEntry3.StyleId == null)
		{
			settingsLongTextEntry3.StyleId = "entryEngineModel";
		}
		settingsPicker2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerTransmission", (object)settingsPicker2);
		if (settingsPicker2.StyleId == null)
		{
			settingsPicker2.StyleId = "pickerTransmission";
		}
		settingsLongTextEditor2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryOtherInfo", (object)settingsLongTextEditor2);
		if (settingsLongTextEditor2.StyleId == null)
		{
			settingsLongTextEditor2.StyleId = "entryOtherInfo";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnNext";
		}
		page = contactDeveloperFormPage;
		entryDescribeProblem = settingsLongTextEditor;
		entryBrand = settingsLongTextEntry;
		entryModel = settingsLongTextEntry2;
		entryYear = settingsNumericEntry;
		pickerFuelType = settingsPicker;
		entryEngineVolume = settingsNumericEntry2;
		entryEngineModel = settingsLongTextEntry3;
		pickerTransmission = settingsPicker2;
		entryOtherInfo = settingsLongTextEditor2;
		btnNext = settingsButton;
		translateExtension.Text = "settingsRoot_ContactDeveloper";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		contactDeveloperFormPage.SetBinding(Page.TitleProperty, binding);
		contactDeveloperFormPage.SetValue(BindableObject.BindingContextProperty, current);
		contactDeveloperFormPage.Resources.Add("FuelTypeConverter", fuelTypeConverter);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2;
		int num;
		object[] array = (array2 = new object[(num = 0) + 4]);
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = contactDeveloperFormPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle2, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, contactDeveloperFormPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 34)));
		object obj2 = staticResourceExtension5.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "cdp_DescribeProblem";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsLongTextEditor.SetBinding(SettingsVerticalItemBase.TitleProperty, binding2);
		verticalStackLayout.Children.Add(settingsLongTextEditor);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4;
		int num2;
		object[] array3 = (array4 = new object[(num2 = 0) + 5]);
		array3[0] = label;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = contactDeveloperFormPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, contactDeveloperFormPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 24)));
		object obj4 = staticResourceExtension6.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension3.Text = "cdp_EnterCarDetails";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout.Children.Add(label);
		translateExtension4.Text = "cdp_CarBrand";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry.SetBinding(SettingsVerticalItemBase.TitleProperty, binding4);
		verticalStackLayout.Children.Add(settingsLongTextEntry);
		translateExtension5.Text = "cdp_CarModel";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry2.SetBinding(SettingsVerticalItemBase.TitleProperty, binding5);
		verticalStackLayout.Children.Add(settingsLongTextEntry2);
		translateExtension6.Text = "cdp_CarYear";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding6);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1996", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(minimumProperty, result);
		settingsNumericEntry.SetValue(SettingsNumericEntry.ValueProperty, "2025");
		verticalStackLayout.Children.Add(settingsNumericEntry);
		translateExtension7.Text = "settingsFuel_VehicleFuel";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsPicker.SetValue(SettingsPicker.ItemDisplayPropertyProperty, "DisplayText");
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, fuelTypesList);
		bindingExtension.Mode = BindingMode.OneTime;
		staticResourceExtension3.Key = "FuelTypeConverter";
		bindingExtension.Converter = fuelTypeConverter;
		bindingExtension.Path = "FuelType";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), null, null);
		bindingExtension.TypedBinding.Mode = bindingExtension.Mode;
		bindingExtension.TypedBinding.Converter = bindingExtension.Converter;
		bindingExtension.TypedBinding.ConverterParameter = bindingExtension.ConverterParameter;
		bindingExtension.TypedBinding.StringFormat = bindingExtension.StringFormat;
		bindingExtension.TypedBinding.Source = bindingExtension.Source;
		bindingExtension.TypedBinding.UpdateSourceEventName = bindingExtension.UpdateSourceEventName;
		bindingExtension.TypedBinding.FallbackValue = bindingExtension.FallbackValue;
		bindingExtension.TypedBinding.TargetNullValue = bindingExtension.TargetNullValue;
		BindingBase typedBinding = bindingExtension.TypedBinding;
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsPicker);
		translateExtension8.Text = "settingsFuel_EngineDisplacement";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding8);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 1);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry2.SetValue(minimumProperty2, result2);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		translateExtension9.Text = "cdp_EngineModel";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry3.SetBinding(SettingsVerticalItemBase.TitleProperty, binding9);
		verticalStackLayout.Children.Add(settingsLongTextEntry3);
		translateExtension10.Text = "cdp_TransmissionType";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsPicker2.SetValue(SettingsPicker.ValueProperty, "");
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value);
		verticalStackLayout.Children.Add(settingsPicker2);
		translateExtension11.Text = "cdp_OtherInfo";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsLongTextEditor2.SetBinding(SettingsVerticalItemBase.TitleProperty, binding11);
		verticalStackLayout.Children.Add(settingsLongTextEditor2);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		translateExtension12.Text = "common_Next";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension4.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6;
		int num3;
		object[] array5 = (array6 = new object[(num3 = 0) + 3]);
		array5[0] = settingsButton;
		array5[1] = grid;
		array5[2] = contactDeveloperFormPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, contactDeveloperFormPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 13)));
		object obj6 = staticResourceExtension7.ProvideValue(xamlServiceProvider3);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton.Tapped += contactDeveloperFormPage.btnNext_Tapped;
		grid.Children.Add(settingsButton);
		contactDeveloperFormPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
