using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\ContactDeveloperAnswerPage.xaml")]
public class ContactDeveloperAnswerPage : ContentPage, IQueryAttributable
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lb;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public ContactDeveloperAnswerPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\ContactDeveloperAnswerPage.xaml.cs", 11);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\ContactDeveloperAnswerPage.xaml.cs", 18);
		ContactDeveloperAnswerNavigationArgs required = NavigationArgumentReader.GetRequired<ContactDeveloperAnswerNavigationArgs>(query);
		Title = required.Title;
		lb.FormattedText = required.Response;
		btnNext.IsVisible = required.ShowContactDeveloperButton;
	}

	private async void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\ContactDeveloperAnswerPage.xaml.cs", 27);
		await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperFormPage, new ContactDeveloperFormNavigationArgs(Title));
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("lb")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		Label label = new Label();
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ContactDeveloperAnswerPage contactDeveloperAnswerPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(contactDeveloperAnswerPage = this) ?? new NameScope());
		NameScope.SetNameScope(contactDeveloperAnswerPage, nameScope);
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lb", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lb";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnNext";
		}
		lb = label;
		btnNext = settingsButton;
		contactDeveloperAnswerPage.SetValue(Page.TitleProperty, "ContactDeveloperAnswerPage");
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = label;
		array[1] = verticalStackLayout;
		array[2] = scrollView;
		array[3] = contactDeveloperAnswerPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Label.PaddingProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, contactDeveloperAnswerPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 17)));
		object obj2 = staticResourceExtension3.ProvideValue(xamlServiceProvider);
		label.SetValue(Label.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Justify);
		label.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		verticalStackLayout.Children.Add(label);
		translateExtension.Text = "common_Next";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding);
		settingsButton.SetValue(Grid.RowProperty, 1);
		settingsButton.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension2.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = settingsButton;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = contactDeveloperAnswerPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, contactDeveloperAnswerPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 17)));
		object obj4 = staticResourceExtension4.ProvideValue(xamlServiceProvider2);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		settingsButton.Tapped += contactDeveloperAnswerPage.btnNext_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		scrollView.Content = verticalStackLayout;
		contactDeveloperAnswerPage.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
