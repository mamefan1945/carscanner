using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Views;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;

namespace CarScannerMaui.Controls;

[XamlFilePath("Controls\\ActionSheetPopup.xaml")]
public class ActionSheetPopup : Popup<string>
{
	private string cancel;

	private bool btnTapped;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid rootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbTitle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout itemsStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCancel;

	public ActionSheetPopup(string title, string cancel, string destruction, params string[] buttons)
	{
		InitializeComponent();
		this.cancel = cancel;
		lbTitle.Text = title;
		if (cancel == null)
		{
			btnCancel.IsVisible = false;
		}
		else
		{
			btnCancel.Title = cancel;
			btnCancel.SetTitleLineBrakeMode(LineBreakMode.WordWrap);
		}
		foreach (string title2 in buttons)
		{
			SettingsButton settingsButton = new SettingsButton
			{
				Title = title2
			};
			settingsButton.SetTitleLineBrakeMode(LineBreakMode.WordWrap);
			settingsButton.Tapped += Btn_Tapped;
			itemsStack.Add(settingsButton);
		}
		if (destruction != null)
		{
			SettingsButton settingsButton2 = new SettingsButton
			{
				Title = destruction,
				Style = (Style)Application.Current.Resources["DisconnectSettingsButton"]
			};
			settingsButton2.Tapped += Btn_Tapped;
			settingsButton2.SetTitleLineBrakeMode(LineBreakMode.WordWrap);
			itemsStack.Add(settingsButton2);
		}
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		if (rootGrid != null)
		{
			DisplayInfo mainDisplayInfo = DeviceDisplay.Current.MainDisplayInfo;
			double num = mainDisplayInfo.Height / mainDisplayInfo.Density;
			if (height > num)
			{
				rootGrid.RowDefinitions[1] = new RowDefinition(GridLength.Star);
			}
		}
	}

	private async void Btn_Tapped(object? sender, EventArgs e)
	{
		if (btnTapped || !(sender is SettingsButton settingsButton))
		{
			return;
		}
		btnTapped = true;
		foreach (IView child in itemsStack.Children)
		{
			if (child is SettingsButton settingsButton2)
			{
				settingsButton2.Tapped -= Btn_Tapped;
			}
		}
		btnCancel.Tapped -= Btn_Tapped;
		await CloseAsync(settingsButton.Title);
	}

	public override Task CloseAsync(CancellationToken token = default(CancellationToken))
	{
		return base.CloseAsync(cancel);
	}

	public override Task CloseAsync(string result, CancellationToken token = default(CancellationToken))
	{
		return base.CloseAsync(result, token);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("rootGrid")]
	[MemberNotNull("lbTitle")]
	[MemberNotNull("itemsStack")]
	[MemberNotNull("btnCancel")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		ActionSheetPopup actionSheetPopup;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(actionSheetPopup = this) ?? new NameScope());
		NameScope.SetNameScope(actionSheetPopup, nameScope);
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "rootGrid";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbTitle", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lbTitle";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("itemsStack", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "itemsStack";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCancel", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnCancel";
		}
		rootGrid = grid;
		lbTitle = label;
		itemsStack = verticalStackLayout;
		btnCancel = settingsButton;
		staticResourceExtension.Key = "DarkSurface";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "DarkSurface"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = appThemeBindingExtension;
		array[1] = actionSheetPopup;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[3] { nameScope, nameScope, nameScope }, actionSheetPopup));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		object dark = staticResourceExtension5.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightSurface";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "LightSurface"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 2];
		array2[0] = appThemeBindingExtension;
		array2[1] = actionSheetPopup;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[3] { nameScope, nameScope, nameScope }, actionSheetPopup));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		object light = staticResourceExtension6.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(actionSheetPopup, VisualElement.BackgroundColorProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		actionSheetPopup.SetBinding(VisualElement.BackgroundColorProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		label.SetValue(Grid.RowProperty, 0);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label);
		scrollView.SetValue(Grid.RowProperty, 1);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension3.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = verticalStackLayout;
		array3[1] = scrollView;
		array3[2] = grid;
		array3[3] = actionSheetPopup;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, actionSheetPopup));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 54)));
		object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider4);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		translateExtension.Text = "common_Cancel";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsButton.SetValue(Grid.RowProperty, 2);
		staticResourceExtension4.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = settingsButton;
		array4[1] = grid;
		array4[2] = actionSheetPopup;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, actionSheetPopup));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 13)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider5);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton.Tapped += actionSheetPopup.Btn_Tapped;
		grid.Children.Add(settingsButton);
		actionSheetPopup.SetValue(ContentView.ContentProperty, grid);
	}
}
