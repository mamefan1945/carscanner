using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\CrashPage.xaml")]
public class CrashPage : AutoAdjustableContentPage
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Editor editor;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnCopy;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnSend;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnSkip;

	public CrashPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CrashPage.xaml.cs", 13);
		InitializeComponent();
		Title = App.AppTitle;
		editor.Text = SharedSettings.Current.LastException;
	}

	private async void btnCopy_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCopy_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CrashPage.xaml.cs", 24);
		try
		{
			await Clipboard.SetTextAsync(SharedSettings.Current.LastException);
		}
		catch
		{
		}
	}

	private async void btnSend_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSend_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CrashPage.xaml.cs", 34);
		btnSend.IsEnabled = false;
		btnSkip.IsEnabled = false;
		string log = SharedSettings.Current.LastException;
		SharedSettings.Current.LastException = "";
		await AppNavigation.SetRootPageAsync(new SimpleMainPage());
		await Task.Delay(1000);
		btnSend.IsEnabled = true;
		btnSkip.IsEnabled = true;
		bool email_sent = false;
		try
		{
			await Email.ComposeAsync($"Car Scanner Crash Report ({App.Version}/{PlatformHelper.AppMarketTag})", log, "admin@carscanner.info");
			email_sent = true;
		}
		catch (Exception)
		{
		}
		if (email_sent)
		{
			return;
		}
		if (await DisplayAlert(btnSend.Text, Translate.GetString("cdp_ShareMessage"), Translate.GetString("common_Yes"), Translate.GetString("common_No")))
		{
			try
			{
				await Clipboard.SetTextAsync("admin@carscanner.info");
			}
			catch
			{
			}
		}
		try
		{
			await Share.RequestAsync(log);
		}
		catch
		{
		}
	}

	private async void btnSkip_Clicked(object sender, EventArgs e)
	{
		btnSend.IsEnabled = false;
		btnSkip.IsEnabled = false;
		SharedSettings.Current.LastException = "";
		await AppNavigation.SetRootPageAsync(new SimpleMainPage());
		await Task.Delay(1000);
		btnSend.IsEnabled = true;
		btnSkip.IsEnabled = true;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("editor")]
	[MemberNotNull("btnCopy")]
	[MemberNotNull("btnSend")]
	[MemberNotNull("btnSkip")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label2 = new Label();
		Label label3 = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label4 = new Label();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Editor editor = new Editor();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Button button = new Button();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Button button2 = new Button();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Button button3 = new Button();
		Grid grid = new Grid();
		CrashPage crashPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(crashPage = this) ?? new NameScope());
		NameScope.SetNameScope(crashPage, nameScope);
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		editor.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("editor", (object)editor);
		if (editor.StyleId == null)
		{
			editor.StyleId = "editor";
		}
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCopy", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnCopy";
		}
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSend", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnSend";
		}
		button3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSkip", (object)button3);
		if (button3.StyleId == null)
		{
			button3.StyleId = "btnSkip";
		}
		this.editor = editor;
		btnCopy = button;
		btnSend = button2;
		btnSkip = button3;
		staticResourceExtension.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = grid;
		array[1] = crashPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[3] { nameScope, nameScope, nameScope }, crashPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(9, 9)));
		object obj2 = staticResourceExtension9.ProvideValue(xamlServiceProvider);
		grid.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowSpacingProperty, 10.0);
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		verticalStackLayout.SetValue(StackBase.SpacingProperty, 5.0);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		translateExtension.Text = "debug_Crashed";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout.Children.Add(label);
		label2.SetValue(Grid.RowProperty, 1);
		translateExtension2.Text = "debug_Text";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label2);
		label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label3.SetValue(Label.TextProperty, "admin@carscanner.info");
		verticalStackLayout.Children.Add(label3);
		translateExtension3.Text = "debug_DebugInfo";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout.Children.Add(label4);
		staticResourceExtension2.Key = "DarkInputBackground";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "DarkInputBackground"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 6];
		array2[0] = appThemeBindingExtension;
		array2[1] = editor;
		array2[2] = verticalStackLayout;
		array2[3] = scrollView;
		array2[4] = grid;
		array2[5] = crashPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, crashPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 21)));
		object dark = staticResourceExtension10.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension3.Key = "LightInputBackground";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "LightInputBackground"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = appThemeBindingExtension;
		array3[1] = editor;
		array3[2] = verticalStackLayout;
		array3[3] = scrollView;
		array3[4] = grid;
		array3[5] = crashPage;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle3, obj4 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, crashPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 21)));
		object light = staticResourceExtension11.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		xamlServiceProvider4.Add(typeof(IProvideValueTarget), new ValueTargetProvider(editor, VisualElement.BackgroundColorProperty));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 21)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		editor.SetBinding(VisualElement.BackgroundColorProperty, binding4);
		editor.SetValue(VisualElement.HeightRequestProperty, 200.0);
		staticResourceExtension4.Key = "DarkInputText";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "DarkInputText"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = appThemeBindingExtension2;
		array4[1] = editor;
		array4[2] = verticalStackLayout;
		array4[3] = scrollView;
		array4[4] = grid;
		array4[5] = crashPage;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, crashPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 21)));
		object dark2 = staticResourceExtension12.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension5.Key = "LightInputText";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "LightInputText"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = appThemeBindingExtension2;
		array5[1] = editor;
		array5[2] = verticalStackLayout;
		array5[3] = scrollView;
		array5[4] = grid;
		array5[5] = crashPage;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, crashPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 21)));
		object light2 = staticResourceExtension13.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(editor, Editor.TextColorProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 21)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		editor.SetBinding(Editor.TextColorProperty, binding5);
		verticalStackLayout.Children.Add(editor);
		button.Clicked += crashPage.btnCopy_Clicked;
		staticResourceExtension6.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = button;
		array6[1] = verticalStackLayout;
		array6[2] = scrollView;
		array6[3] = grid;
		array6[4] = crashPage;
		object obj7;
		xamlServiceProvider8.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, crashPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(36, 21)));
		object obj8 = staticResourceExtension14.ProvideValue(xamlServiceProvider8);
		button.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension4.Text = "common_Copy";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		button.SetBinding(Button.TextProperty, binding6);
		verticalStackLayout.Children.Add(button);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		button2.SetValue(Grid.RowProperty, 1);
		button2.SetValue(Grid.ColumnProperty, 1);
		button2.Clicked += crashPage.btnSend_Clicked;
		staticResourceExtension7.Key = "ConnectButtonStyle";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "ConnectButtonStyle"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = button2;
		array7[1] = grid;
		array7[2] = crashPage;
		object obj9;
		xamlServiceProvider9.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, crashPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 13)));
		object obj10 = staticResourceExtension15.ProvideValue(xamlServiceProvider9);
		button2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension5.Text = "debug_btnSend";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		button2.SetBinding(Button.TextProperty, binding7);
		button2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid.Children.Add(button2);
		button3.SetValue(Grid.RowProperty, 2);
		button3.Clicked += crashPage.btnSkip_Clicked;
		staticResourceExtension8.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 3];
		array8[0] = button3;
		array8[1] = grid;
		array8[2] = crashPage;
		object obj11;
		xamlServiceProvider10.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, crashPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 13)));
		object obj12 = staticResourceExtension16.ProvideValue(xamlServiceProvider10);
		button3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension6.Text = "common_Skip";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		button3.SetBinding(Button.TextProperty, binding8);
		grid.Children.Add(button3);
		crashPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
