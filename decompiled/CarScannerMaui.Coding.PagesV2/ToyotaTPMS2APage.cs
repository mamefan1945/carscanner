using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB.Toyota;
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

[XamlFilePath("Coding\\PagesV2\\ToyotaTPMS2APage.xaml")]
public class ToyotaTPMS2APage : ContentPage, IQueryAttributable
{
	private bool first_appearing = true;

	private ToyotaTPMS2ACoding coding;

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
	private SettingsButton btnSaveNewValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public ToyotaTPMS2APage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ToyotaTPMS2APage.xaml.cs", 13);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ToyotaTPMS2APage.xaml.cs", 21);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		coding = (ToyotaTPMS2ACoding)required;
		BindingContext = coding;
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ToyotaTPMS2APage.xaml.cs", 30);
		if (first_appearing)
		{
			first_appearing = false;
			activityFrame.IsVisible = true;
			entryId1.IsEnabled = false;
			entryId2.IsEnabled = false;
			entryId3.IsEnabled = false;
			entryId4.IsEnabled = false;
			await coding.UpdateCurrentState("");
			activityFrame.IsVisible = false;
			entryId1.IsEnabled = true;
			entryId2.IsEnabled = true;
			entryId3.IsEnabled = true;
			entryId4.IsEnabled = true;
		}
	}

	public async Task UpdateState()
	{
		LifecycleLogger.LogFire("UpdateState", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ToyotaTPMS2APage.xaml.cs", 51);
		activityFrame.IsVisible = true;
		entryId1.IsEnabled = false;
		entryId2.IsEnabled = false;
		entryId3.IsEnabled = false;
		entryId4.IsEnabled = false;
		await coding.UpdateCurrentState("");
		activityFrame.IsVisible = false;
		entryId1.IsEnabled = true;
		entryId2.IsEnabled = true;
		entryId3.IsEnabled = true;
		entryId4.IsEnabled = true;
	}

	private async void BtnUpdateState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnUpdateState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ToyotaTPMS2APage.xaml.cs", 67);
		UpdateState();
	}

	private async void btnSaveState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSaveState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ToyotaTPMS2APage.xaml.cs", 75);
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
		try
		{
			if (string.IsNullOrEmpty(entryId1.Value) || string.IsNullOrEmpty(entryId2.Value) || string.IsNullOrEmpty(entryId3.Value) || string.IsNullOrEmpty(entryId4.Value))
			{
				throw new ArgumentException();
			}
			BitHelpers.ConvertHexToBytesX(entryId1.Value);
			BitHelpers.ConvertHexToBytesX(entryId2.Value);
			BitHelpers.ConvertHexToBytesX(entryId3.Value);
			BitHelpers.ConvertHexToBytesX(entryId4.Value);
		}
		catch (ArgumentException ex)
		{
			_ = ex;
			await DisplayAlert("Error!", "All sensors ID must be filled!", "OK");
			return;
		}
		catch (Exception ex2)
		{
			_ = ex2;
			await DisplayAlert("Error!", "Wrong sensor ID!\nCorrect sensor ID contains 7 characters: [0-9], [A-F], [a-f]\nExample: 123AF9B", "OK");
			return;
		}
		activityFrame.IsVisible = true;
		entryId1.IsEnabled = false;
		entryId2.IsEnabled = false;
		entryId3.IsEnabled = false;
		entryId4.IsEnabled = false;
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
		activityFrame.IsVisible = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		entryId1.IsEnabled = true;
		entryId2.IsEnabled = true;
		entryId3.IsEnabled = true;
		entryId4.IsEnabled = true;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootStackLayout")]
	[MemberNotNull("btnUpdateState")]
	[MemberNotNull("entryId1")]
	[MemberNotNull("entryId2")]
	[MemberNotNull("entryId3")]
	[MemberNotNull("entryId4")]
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
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		ToyotaTPMS2APage toyotaTPMS2APage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(toyotaTPMS2APage = this) ?? new NameScope());
		NameScope.SetNameScope(toyotaTPMS2APage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)toyotaTPMS2APage);
		if (toyotaTPMS2APage.StyleId == null)
		{
			toyotaTPMS2APage.StyleId = "page";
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
		page = toyotaTPMS2APage;
		rootStackLayout = verticalStackLayout;
		btnUpdateState = settingsButton;
		entryId1 = settingsShortTextEntry;
		entryId2 = settingsShortTextEntry2;
		entryId3 = settingsShortTextEntry3;
		entryId4 = settingsShortTextEntry4;
		btnSaveNewValue = settingsButton2;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		toyotaTPMS2APage.SetBinding(Page.TitleProperty, binding);
		toyotaTPMS2APage.Loaded += toyotaTPMS2APage.page_Loaded;
		toyotaTPMS2APage.Resources.Add("EmptyStringToFalseConverter", emptyStringToFalseConverter);
		toyotaTPMS2APage.Resources.Add("EmptyStringToTrueConverter", value);
		toyotaTPMS2APage.Resources.Add("VagCodingPlatformToTrueConverter", value2);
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
		array[3] = toyotaTPMS2APage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, toyotaTPMS2APage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 59)));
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
		array2[4] = toyotaTPMS2APage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, toyotaTPMS2APage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 21)));
		object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension.Path = "Name";
		bindingExtension.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, string>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (ToyotaTPMS2ACoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Name = P_1;
			}
		}, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "Name")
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
		array3[4] = toyotaTPMS2APage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, toyotaTPMS2APage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 24)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension2.Path = "Description";
		bindingExtension2.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, string>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.Description, true) : default((string, bool)), (ToyotaTPMS2ACoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Description = P_1;
			}
		}, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "Description")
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
		bindingExtension3.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, string>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.InnerDescription, true) : default((string, bool)), (ToyotaTPMS2ACoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InnerDescription = P_1;
			}
		}, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "InnerDescription")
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
		array4[4] = toyotaTPMS2APage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, toyotaTPMS2APage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 119)));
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
		bindingExtension4.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, string>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.InnerDescription, true) : default((string, bool)), (ToyotaTPMS2ACoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InnerDescription = P_1;
			}
		}, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "InnerDescription")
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
		bindingExtension5.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, bool>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.HasCurrentState, true) : default((bool, bool)), null, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "HasCurrentState")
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
		settingsButton.Tapped += toyotaTPMS2APage.BtnUpdateState_Clicked;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension4.Text = "coding_TypeNewValue";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout.Children.Add(label4);
		bindingExtension6.Path = "ID1Visible";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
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
		xmlNamespaceResolver.Add("toyota", "clr-namespace:CarScannerMaui.Coding.DB.Toyota");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver, typeof(ToyotaTPMS2APage).Assembly));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider5);
		settingsShortTextEntry.SetBinding(VisualElement.IsVisibleProperty, binding5);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "ID1";
		bindingExtension7.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, string>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.ID1, true) : default((string, bool)), (ToyotaTPMS2ACoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID1 = P_1;
			}
		}, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "ID1")
		});
		bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
		bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
		bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
		bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
		bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
		bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
		bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
		bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
		BindingBase typedBinding6 = bindingExtension7.TypedBinding;
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		bindingExtension8.Path = "ID1Visible";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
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
		xmlNamespaceResolver2.Add("toyota", "clr-namespace:CarScannerMaui.Coding.DB.Toyota");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider6.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver2, typeof(ToyotaTPMS2APage).Assembly));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider6);
		settingsShortTextEntry2.SetBinding(VisualElement.IsVisibleProperty, binding6);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "ID2";
		bindingExtension9.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, string>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.ID2, true) : default((string, bool)), (ToyotaTPMS2ACoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID2 = P_1;
			}
		}, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "ID2")
		});
		bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
		bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
		bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
		bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
		bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
		bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
		bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
		bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
		BindingBase typedBinding7 = bindingExtension9.TypedBinding;
		settingsShortTextEntry2.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsShortTextEntry2);
		bindingExtension10.Path = "ID1Visible";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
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
		xmlNamespaceResolver3.Add("toyota", "clr-namespace:CarScannerMaui.Coding.DB.Toyota");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider7.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver3, typeof(ToyotaTPMS2APage).Assembly));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider7);
		settingsShortTextEntry3.SetBinding(VisualElement.IsVisibleProperty, binding7);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "ID3";
		bindingExtension11.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, string>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.ID3, true) : default((string, bool)), (ToyotaTPMS2ACoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID3 = P_1;
			}
		}, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "ID3")
		});
		bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
		bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
		bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
		bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
		bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
		bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
		bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
		bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
		BindingBase typedBinding8 = bindingExtension11.TypedBinding;
		settingsShortTextEntry3.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsShortTextEntry3);
		bindingExtension12.Path = "ID1Visible";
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
		xmlNamespaceResolver4.Add("toyota", "clr-namespace:CarScannerMaui.Coding.DB.Toyota");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider8.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(ToyotaTPMS2APage).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider8);
		settingsShortTextEntry4.SetBinding(VisualElement.IsVisibleProperty, binding8);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "ID4";
		bindingExtension13.TypedBinding = new TypedBinding<ToyotaTPMS2ACoding, string>((ToyotaTPMS2ACoding P_0) => (P_0 != null) ? (P_0.ID4, true) : default((string, bool)), (ToyotaTPMS2ACoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ID4 = P_1;
			}
		}, new Tuple<Func<ToyotaTPMS2ACoding, object>, string>[1]
		{
			new Tuple<Func<ToyotaTPMS2ACoding, object>, string>((ToyotaTPMS2ACoding P_0) => P_0, "ID4")
		});
		bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
		bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
		bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
		bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
		bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
		bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
		bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
		bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
		BindingBase typedBinding9 = bindingExtension13.TypedBinding;
		settingsShortTextEntry4.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding9);
		verticalStackLayout.Children.Add(settingsShortTextEntry4);
		translateExtension5.Text = "coding_Apply";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsButton2.Tapped += toyotaTPMS2APage.btnSaveState_Clicked;
		verticalStackLayout.Children.Add(settingsButton2);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		toyotaTPMS2APage.SetValue(ContentPage.ContentProperty, grid);
	}
}
