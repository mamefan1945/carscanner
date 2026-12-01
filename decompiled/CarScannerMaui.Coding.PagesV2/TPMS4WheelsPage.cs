using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Coding.PagesV2;

[XamlFilePath("Coding\\PagesV2\\TPMS4WheelsPage.xaml")]
public class TPMS4WheelsPage : ContentPage, IQueryAttributable
{
	private bool first_appearing = true;

	private ICodingContainer coding;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootStackLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnUpdateState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryId1;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryId2;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryId3;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryId4;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryId5;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSaveNewValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public TPMS4WheelsPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\TPMS4WheelsPage.xaml.cs", 12);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\TPMS4WheelsPage.xaml.cs", 18);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		coding = required;
		BindingContext = coding;
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\TPMS4WheelsPage.xaml.cs", 29);
		if (first_appearing)
		{
			first_appearing = false;
			activityFrame.IsVisible = true;
			await coding.UpdateCurrentState("");
			activityFrame.IsVisible = false;
		}
	}

	public async Task UpdateState()
	{
		LifecycleLogger.LogFire("UpdateState", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\TPMS4WheelsPage.xaml.cs", 42);
		activityFrame.IsVisible = true;
		await coding.UpdateCurrentState("");
		activityFrame.IsVisible = false;
	}

	private async void BtnUpdateState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnUpdateState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\TPMS4WheelsPage.xaml.cs", 50);
		UpdateState();
	}

	private async void btnSaveState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSaveState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\TPMS4WheelsPage.xaml.cs", 58);
		if (coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", Translate.GetString("FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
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
		btnSaveNewValue.IsEnabled = false;
		btnUpdateState.IsEnabled = false;
		try
		{
			Progress<string> progress = new Progress<string>((string text) =>
			{
				MainThreadHelper.InvokeOnMainThread(() =>
				{
					activityFrame.Text = text;
				});
			});
			CodingRequestResult codingRequestResult = await coding.Execute("", "", "", progress);
			if (codingRequestResult != CodingRequestResult.Success)
			{
				await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
			}
			else
			{
				SharedSettings.Current.CodingsCounter++;
			}
			await coding.UpdateCurrentState("");
		}
		catch (ArgumentException ex)
		{
			await DisplayAlert(Translate.GetString("coding_Error"), ex.Message, "OK");
		}
		catch (Exception ex2)
		{
			_ = ex2;
			await DisplayAlert(Translate.GetString("coding_Error"), "An unexpected error occurred. Refresh the sensor IDs and check their state before retrying.", "OK");
		}
		finally
		{
			activityFrame.IsVisible = false;
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			btnSaveNewValue.IsEnabled = true;
			btnUpdateState.IsEnabled = true;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootStackLayout")]
	[MemberNotNull("btnUpdateState")]
	[MemberNotNull("entryId1")]
	[MemberNotNull("entryId2")]
	[MemberNotNull("entryId3")]
	[MemberNotNull("entryId4")]
	[MemberNotNull("entryId5")]
	[MemberNotNull("btnSaveNewValue")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter emptyStringToFalseConverter = new EmptyStringToFalseConverter();
		EmptyStringToTrueConverter value = new EmptyStringToTrueConverter();
		VagCodingPlatformToTrueConverter value2 = new VagCodingPlatformToTrueConverter();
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
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label4 = new Label();
		BindingExtension bindingExtension6 = new BindingExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		BindingExtension bindingExtension8 = new BindingExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry2 = new SettingsShortTextEntry();
		BindingExtension bindingExtension10 = new BindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry3 = new SettingsShortTextEntry();
		BindingExtension bindingExtension12 = new BindingExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry4 = new SettingsShortTextEntry();
		BindingExtension bindingExtension14 = new BindingExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry5 = new SettingsShortTextEntry();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		TPMS4WheelsPage tPMS4WheelsPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(tPMS4WheelsPage = this) ?? new NameScope());
		NameScope.SetNameScope(tPMS4WheelsPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)tPMS4WheelsPage);
		if (tPMS4WheelsPage.StyleId == null)
		{
			tPMS4WheelsPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootStackLayout", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "rootStackLayout";
		}
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUpdateState", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnUpdateState";
		}
		label4.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryId1", (object)settingsShortTextEntry);
		if (settingsShortTextEntry.StyleId == null)
		{
			settingsShortTextEntry.StyleId = "entryId1";
		}
		settingsShortTextEntry2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryId2", (object)settingsShortTextEntry2);
		if (settingsShortTextEntry2.StyleId == null)
		{
			settingsShortTextEntry2.StyleId = "entryId2";
		}
		settingsShortTextEntry3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryId3", (object)settingsShortTextEntry3);
		if (settingsShortTextEntry3.StyleId == null)
		{
			settingsShortTextEntry3.StyleId = "entryId3";
		}
		settingsShortTextEntry4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryId4", (object)settingsShortTextEntry4);
		if (settingsShortTextEntry4.StyleId == null)
		{
			settingsShortTextEntry4.StyleId = "entryId4";
		}
		settingsShortTextEntry5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryId5", (object)settingsShortTextEntry5);
		if (settingsShortTextEntry5.StyleId == null)
		{
			settingsShortTextEntry5.StyleId = "entryId5";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSaveNewValue", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnSaveNewValue";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = tPMS4WheelsPage;
		rootStackLayout = verticalStackLayout;
		btnUpdateState = settingsButton;
		entryId1 = settingsShortTextEntry;
		entryId2 = settingsShortTextEntry2;
		entryId3 = settingsShortTextEntry3;
		entryId4 = settingsShortTextEntry4;
		entryId5 = settingsShortTextEntry5;
		btnSaveNewValue = settingsButton2;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		tPMS4WheelsPage.SetBinding(Page.TitleProperty, binding);
		tPMS4WheelsPage.Loaded += tPMS4WheelsPage.page_Loaded;
		tPMS4WheelsPage.Resources.Add("EmptyStringToFalseConverter", emptyStringToFalseConverter);
		tPMS4WheelsPage.Resources.Add("EmptyStringToTrueConverter", value);
		tPMS4WheelsPage.Resources.Add("VagCodingPlatformToTrueConverter", value2);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = tPMS4WheelsPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, tPMS4WheelsPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 59)));
		object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = tPMS4WheelsPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tPMS4WheelsPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 21)));
		object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension.Path = "Name";
		bindingExtension.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Name = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "Name")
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
		label.SetBinding(Label.TextProperty, typedBinding);
		verticalStackLayout.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label2;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = tPMS4WheelsPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tPMS4WheelsPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 24)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension2.Path = "Description";
		bindingExtension2.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.Description, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Description = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "Description")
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
		label2.SetBinding(Label.TextProperty, typedBinding2);
		verticalStackLayout.Children.Add(label2);
		staticResourceExtension4.Key = "EmptyStringToFalseConverter";
		bindingExtension3.Converter = emptyStringToFalseConverter;
		bindingExtension3.Path = "InnerDescription";
		bindingExtension3.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.InnerDescription, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InnerDescription = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "InnerDescription")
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
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = label3;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = tPMS4WheelsPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tPMS4WheelsPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 119)));
		object obj8 = staticResourceExtension9.ProvideValue(xamlServiceProvider4);
		label3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension2.Text = "common_Important";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding2);
		span.SetValue(Span.TextColorProperty, Colors.Red);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		bindingExtension4.Path = "InnerDescription";
		bindingExtension4.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.InnerDescription, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InnerDescription = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "InnerDescription")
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
		span3.SetBinding(Span.TextProperty, typedBinding4);
		formattedString.Spans.Add(span3);
		label3.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout.Children.Add(label3);
		translateExtension3.Text = "common_Refresh";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding3);
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "HasCurrentState";
		bindingExtension5.TypedBinding = new TypedBinding<TPMSCodingBase, bool>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.HasCurrentState, true) : default((bool, bool)), null, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "HasCurrentState")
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
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		settingsButton.Tapped += tPMS4WheelsPage.BtnUpdateState_Clicked;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension4.Text = "coding_TypeNewValue";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout.Children.Add(label4);
		bindingExtension6.Path = "ID1Visible";
		bindingExtension6.TypedBinding = new TypedBinding<TPMSCodingBase, bool>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID1Visible, true) : default((bool, bool)), (TPMSCodingBase P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID1Visible = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID1Visible")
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
		settingsShortTextEntry.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "ID1";
		bindingExtension7.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID1, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID1 = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID1")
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
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		bindingExtension8.Path = "ID2Visible";
		bindingExtension8.TypedBinding = new TypedBinding<TPMSCodingBase, bool>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID2Visible, true) : default((bool, bool)), (TPMSCodingBase P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID2Visible = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID2Visible")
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
		settingsShortTextEntry2.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "ID2";
		bindingExtension9.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID2, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID2 = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID2")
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
		settingsShortTextEntry2.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding9);
		verticalStackLayout.Children.Add(settingsShortTextEntry2);
		bindingExtension10.Path = "ID3Visible";
		bindingExtension10.TypedBinding = new TypedBinding<TPMSCodingBase, bool>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID3Visible, true) : default((bool, bool)), (TPMSCodingBase P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID3Visible = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID3Visible")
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
		settingsShortTextEntry3.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "ID3";
		bindingExtension11.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID3, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID3 = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID3")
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
		settingsShortTextEntry3.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding11);
		verticalStackLayout.Children.Add(settingsShortTextEntry3);
		bindingExtension12.Path = "ID4Visible";
		bindingExtension12.TypedBinding = new TypedBinding<TPMSCodingBase, bool>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID4Visible, true) : default((bool, bool)), (TPMSCodingBase P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID4Visible = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID4Visible")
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
		settingsShortTextEntry4.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "ID4";
		bindingExtension13.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID4, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID4 = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID4")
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
		settingsShortTextEntry4.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding13);
		verticalStackLayout.Children.Add(settingsShortTextEntry4);
		bindingExtension14.Path = "ID5Visible";
		bindingExtension14.TypedBinding = new TypedBinding<TPMSCodingBase, bool>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID5Visible, true) : default((bool, bool)), (TPMSCodingBase P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID5Visible = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID5Visible")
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
		settingsShortTextEntry5.SetBinding(VisualElement.IsVisibleProperty, typedBinding14);
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "ID5";
		bindingExtension15.TypedBinding = new TypedBinding<TPMSCodingBase, string>((TPMSCodingBase P_0) => (P_0 != null) ? (P_0.ID5, true) : default((string, bool)), (TPMSCodingBase P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID5 = P_1;
			}
		}, new Tuple<Func<TPMSCodingBase, object>, string>[1]
		{
			new Tuple<Func<TPMSCodingBase, object>, string>((TPMSCodingBase P_0) => P_0, "ID5")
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
		settingsShortTextEntry5.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding15);
		verticalStackLayout.Children.Add(settingsShortTextEntry5);
		translateExtension5.Text = "coding_Apply";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsButton2.Tapped += tPMS4WheelsPage.btnSaveState_Clicked;
		verticalStackLayout.Children.Add(settingsButton2);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		tPMS4WheelsPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
