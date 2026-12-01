using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CarScannerMaui.Controls;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.SpeedTest;
using CarScannerMaui.ViewModels;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using MR.Gestures;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\SpeedTestPage.xaml")]
public class SpeedTestPage : AutoAdjustableContentPage
{
	private bool popupOpened;

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public SpeedTestPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 19);
		if (!SpeedTestViewModel.Instance.WasLoaded)
		{
			SpeedTestViewModel.Instance.LoadFromFile();
		}
		Content = new Microsoft.Maui.Controls.ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnSpeedTest");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded)
		{
			if (loadStarted)
			{
				return;
			}
			loadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 48);
			InitializeComponent();
			if (SharedSettings.Current.AdsProductPurchased)
			{
				ad.IsVisible = false;
			}
			else
			{
				ad.IsVisible = true;
			}
			ToolbarItems.Add(new ToolbarItem("", "toolbar_add.png", async () =>
			{
				LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 61);
				if (popupOpened)
				{
					return;
				}
				popupOpened = true;
				try
				{
					SpeedTestAdderControl speedTestAdderControl = new SpeedTestAdderControl();
					double num = Math.Min(Width, Height);
					speedTestAdderControl.WidthRequest = num * 0.8;
					await this.ShowPopupAsync(speedTestAdderControl, new PopupOptions
					{
						CanBeDismissedByTappingOutsideOfPopup = false,
						PageOverlayColor = Colors.Black.WithAlpha(0.75f),
						Shape = null
					});
				}
				catch (Exception)
				{
				}
				finally
				{
					popupOpened = false;
				}
			}));
			ToolbarItems.Add(new ToolbarItem("", "toolbar_refresh.png", () =>
			{
				foreach (ISpeedTest item in SpeedTestViewModel.Instance.TestCollection)
				{
					item.Cancel();
					item.Start();
				}
			}));
			Init();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private void Init()
	{
		LifecycleLogger.LogFire("Init", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 113);
		if (!SpeedTestViewModel.Instance.IsStarted)
		{
			SpeedTestViewModel.Instance.Start();
		}
		MainAppRequestProducer.Delegate = UpdateRequests;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private void UpdateRequests(List<OBDRequest> requests)
	{
		IPIDFloatValue speedPID = SpeedTestViewModel.Instance.SpeedPID;
		if (speedPID != null)
		{
			LiveDataPIDModel.GetRequests(speedPID, requests);
		}
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		base.OnNavigatedFrom(args);
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 138);
		MainAppRequestProducer.Delegate = null;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
		return base.OnBackButtonPressed();
	}

	private async void Grid_LongPressing(object sender, LongPressEventArgs e)
	{
		LifecycleLogger.LogFire("Grid_LongPressing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 146);
		if (sender != null && sender is BindableObject { BindingContext: not null } bindableObject)
		{
			ISpeedTest speedTest = (ISpeedTest)bindableObject.BindingContext;
			string act_delete = App.LocalizationManager["common_Delete"];
			string cancel = App.LocalizationManager["common_Cancel"];
			string title = App.LocalizationManager["common_SelectAction"];
			string text = null;
			if (OperatingSystem.IsAndroid())
			{
				text = await this.DisplayActionSheetCustom(title, cancel, null, act_delete);
			}
			else if (OperatingSystem.IsIOS())
			{
				text = await this.DisplayActionSheetCustom(title, cancel, act_delete);
			}
			if (text == act_delete)
			{
				SpeedTestViewModel.Instance.TestCollection.Remove(speedTest);
				SpeedTestViewModel.Instance.SaveToFile();
			}
		}
	}

	private void IconTintButton_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("IconTintButton_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 175);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: ISpeedTest bindingContext })
		{
			bindingContext.Cancel();
			bindingContext.Start();
		}
	}

	private void Grid_SizeChanged(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("Grid_SizeChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 185);
		(sender as MR.Gestures.Grid).InvalidateMeasure();
	}

	private void cv_SizeChanged(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("cv_SizeChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestPage.xaml.cs", 191);
		cv.InvalidateMeasure();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cv")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		SpeedTestViewModel instance = SpeedTestViewModel.Instance;
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		Microsoft.Maui.Controls.Label label2 = new Microsoft.Maui.Controls.Label();
		Microsoft.Maui.Controls.Grid grid = new Microsoft.Maui.Controls.Grid();
		BindingExtension bindingExtension2 = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Microsoft.Maui.Controls.Grid grid2 = new Microsoft.Maui.Controls.Grid();
		SpeedTestPage speedTestPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(speedTestPage = this) ?? new NameScope());
		NameScope.SetNameScope(speedTestPage, nameScope);
		grid2.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		cv = collectionView;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnSpeedTest";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		speedTestPage.SetBinding(Page.TitleProperty, binding);
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = speedTestPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Page.PaddingProperty, new NameScope[2] { nameScope, nameScope }, speedTestPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 5)));
		object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		speedTestPage.SetValue(Page.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		speedTestPage.SetValue(BindableObject.BindingContextProperty, instance);
		grid2.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
		grid.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		label.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
		staticResourceExtension2.Key = "TitleFontSize";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "TitleFontSize"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = label;
		array2[1] = grid;
		array2[2] = grid2;
		array2[3] = speedTestPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, speedTestPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 17)));
		object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		label.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		staticResourceExtension3.Key = "HeaderLabelStyle";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "HeaderLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = label;
		array3[1] = grid;
		array3[2] = grid2;
		array3[3] = speedTestPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, speedTestPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 17)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension2.Text = "PID_010D_Short";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding2);
		grid.Children.Add(label);
		label2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
		label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		staticResourceExtension4.Key = "TitleFontSize";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "TitleFontSize"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = label2;
		array4[1] = grid;
		array4[2] = grid2;
		array4[3] = speedTestPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, speedTestPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 17)));
		object obj8 = staticResourceExtension9.ProvideValue(xamlServiceProvider4);
		label2.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
		label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		staticResourceExtension5.Key = "HeaderLabelStyle";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "HeaderLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = label2;
		array5[1] = grid;
		array5[2] = grid2;
		array5[3] = speedTestPage;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, speedTestPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		object obj10 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "SpeedWithUnits";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("speedTest", "clr-namespace:CarScannerMaui.SpeedTest");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider6.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver, typeof(SpeedTestPage).Assembly));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		label2.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding3);
		grid.Children.Add(label2);
		grid2.Children.Add(grid);
		collectionView.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "TestCollection";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver2.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("speedTest", "clr-namespace:CarScannerMaui.SpeedTest");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider7.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SpeedTestPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, binding4);
		collectionView.SizeChanged += speedTestPage.cv_SizeChanged;
		NameScope _scope0 = nameScope;
		NameScope _scope1 = nameScope;
		NameScope _scope2 = nameScope;
		NameScope _scope3 = nameScope;
		NameScope _scope4 = nameScope;
		NameScope _scope5 = nameScope;
		NameScope _scope6 = nameScope;
		NameScope _scope7 = nameScope;
		NameScope _scope8 = nameScope;
		NameScope _scope9 = nameScope;
		NameScope _scope10 = nameScope;
		NameScope _scope11 = nameScope;
		NameScope _scope12 = nameScope;
		NameScope _scope13 = nameScope;
		NameScope _scope14 = nameScope;
		NameScope _scope15 = nameScope;
		NameScope _scope16 = nameScope;
		NameScope _scope17 = nameScope;
		NameScope _scope18 = nameScope;
		NameScope _scope19 = nameScope;
		NameScope _scope20 = nameScope;
		NameScope _scope21 = nameScope;
		NameScope _scope22 = nameScope;
		NameScope _scope23 = nameScope;
		NameScope _scope24 = nameScope;
		NameScope _scope25 = nameScope;
		NameScope _scope26 = nameScope;
		NameScope _scope27 = nameScope;
		NameScope _scope28 = nameScope;
		NameScope _scope29 = nameScope;
		NameScope _scope30 = nameScope;
		NameScope _scope31 = nameScope;
		NameScope _scope32 = nameScope;
		NameScope _scope33 = nameScope;
		NameScope _scope34 = nameScope;
		NameScope _scope35 = nameScope;
		NameScope _scope36 = nameScope;
		NameScope _scope37 = nameScope;
		NameScope _scope38 = nameScope;
		NameScope _scope39 = nameScope;
		NameScope _scope40 = nameScope;
		NameScope _scope41 = nameScope;
		NameScope _scope42 = nameScope;
		NameScope _scope43 = nameScope;
		object[] array6 = new object[0 + 4];
		array6[0] = dataTemplate;
		array6[1] = collectionView;
		array6[2] = grid2;
		array6[3] = speedTestPage;
		object[] parentValues = array6;
		SpeedTestPage root = speedTestPage;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope0;
			NameScope nameScope3 = _scope1;
			NameScope nameScope4 = _scope2;
			NameScope nameScope5 = _scope3;
			NameScope nameScope6 = _scope4;
			NameScope nameScope7 = _scope5;
			NameScope nameScope8 = _scope6;
			NameScope nameScope9 = _scope7;
			NameScope nameScope10 = _scope8;
			NameScope nameScope11 = _scope9;
			NameScope nameScope12 = _scope10;
			NameScope nameScope13 = _scope11;
			NameScope nameScope14 = _scope12;
			NameScope nameScope15 = _scope13;
			NameScope nameScope16 = _scope14;
			NameScope nameScope17 = _scope15;
			NameScope nameScope18 = _scope16;
			NameScope nameScope19 = _scope17;
			NameScope nameScope20 = _scope18;
			NameScope nameScope21 = _scope19;
			NameScope nameScope22 = _scope20;
			NameScope nameScope23 = _scope21;
			NameScope nameScope24 = _scope22;
			NameScope nameScope25 = _scope23;
			NameScope nameScope26 = _scope24;
			NameScope nameScope27 = _scope25;
			NameScope nameScope28 = _scope26;
			NameScope nameScope29 = _scope27;
			NameScope nameScope30 = _scope28;
			NameScope nameScope31 = _scope29;
			NameScope nameScope32 = _scope30;
			NameScope nameScope33 = _scope31;
			NameScope nameScope34 = _scope32;
			NameScope nameScope35 = _scope33;
			NameScope nameScope36 = _scope34;
			NameScope nameScope37 = _scope35;
			NameScope nameScope38 = _scope36;
			NameScope nameScope39 = _scope37;
			NameScope nameScope40 = _scope38;
			NameScope nameScope41 = _scope39;
			NameScope nameScope42 = _scope40;
			NameScope nameScope43 = _scope41;
			NameScope nameScope44 = _scope42;
			NameScope nameScope45 = _scope43;
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Microsoft.Maui.Controls.Label label3 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Microsoft.Maui.Controls.Label label4 = new Microsoft.Maui.Controls.Label();
			IconTintButton iconTintButton = new IconTintButton();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Grid grid3 = new Microsoft.Maui.Controls.Grid();
			MR.Gestures.Grid grid4 = new MR.Gestures.Grid();
			NameScope nameScope46 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope46);
			label3.transientNamescope = nameScope46;
			label4.transientNamescope = nameScope46;
			iconTintButton.transientNamescope = nameScope46;
			grid3.transientNamescope = nameScope46;
			grid4.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(5.0, 5.0, 0.0, 5.0));
			grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto)));
			grid4.LongPressing += root.Grid_LongPressing;
			grid4.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid4.SetValue(Microsoft.Maui.Controls.Grid.RowSpacingProperty, 5.0);
			grid4.SizeChanged += root.Grid_SizeChanged;
			label3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			staticResourceExtension11.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array7 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array7, 2, length);
			array7[0] = label3;
			array7[1] = grid4;
			object obj11;
			xamlServiceProvider8.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array7, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[7] { nameScope46, nameScope46, nameScope46, nameScope41, nameScope34, nameScope9, nameScope2 }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 29)));
			object obj12 = staticResourceExtension15.ProvideValue(xamlServiceProvider8);
			label3.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "Name";
			bindingExtension3.TypedBinding = new TypedBinding<ISpeedTest, string>((ISpeedTest P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<ISpeedTest, object>, string>[1]
			{
				new Tuple<Func<ISpeedTest, object>, string>((ISpeedTest P_0) => P_0, "Name")
			});
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding = bindingExtension3.TypedBinding;
			label3.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding);
			label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid4.Children.Add(label3);
			label4.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label4.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			staticResourceExtension12.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array8 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array8, 2, length2);
			array8[0] = label4;
			array8[1] = grid4;
			object obj13;
			xamlServiceProvider9.Add(typeFromHandle9, obj13 = new SimpleValueTargetProvider(array8, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[7] { nameScope46, nameScope46, nameScope46, nameScope41, nameScope34, nameScope9, nameScope2 }, root));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 29)));
			object obj14 = staticResourceExtension16.ProvideValue(xamlServiceProvider9);
			label4.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(double)obj14) : obj14);
			label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label4.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "Value";
			bindingExtension4.TypedBinding = new TypedBinding<ISpeedTest, string>((ISpeedTest P_0) => (P_0 != null) ? (P_0.Value, true) : default((string, bool)), null, new Tuple<Func<ISpeedTest, object>, string>[1]
			{
				new Tuple<Func<ISpeedTest, object>, string>((ISpeedTest P_0) => P_0, "Value")
			});
			bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
			bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
			bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
			bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
			bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
			bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
			bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
			bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
			BindingBase typedBinding2 = bindingExtension4.TypedBinding;
			label4.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding2);
			label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid4.Children.Add(label4);
			iconTintButton.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			iconTintButton.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 2);
			iconTintButton.SetValue(IconTintButton.PaddingProperty, new Thickness(5.0, 0.0, 0.0, 0.0));
			iconTintButton.SetValue(IconTintButton.EnabledTintColorProperty, new Color(59f / 255f, 130f / 255f, 246f / 255f, 1f));
			iconTintButton.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			iconTintButton.SetValue(IconTintButton.IconHeightProperty, 25.0);
			iconTintButton.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("toolbar_refresh.png"));
			iconTintButton.SetValue(IconTintButton.IconWidthProperty, 25.0);
			iconTintButton.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
			iconTintButton.Tapped += root.IconTintButton_Tapped;
			iconTintButton.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid4.Children.Add(iconTintButton);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpanProperty, 3);
			staticResourceExtension13.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array9 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array9, 3, length3);
			array9[0] = appThemeBindingExtension;
			array9[1] = grid3;
			array9[2] = grid4;
			object obj15;
			xamlServiceProvider10.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope46, nameScope46, nameScope46, nameScope46, nameScope41, nameScope34, nameScope9, nameScope2 }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 29)));
			object dark = staticResourceExtension17.ProvideValue(xamlServiceProvider10);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension14.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array10 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array10, 3, length4);
			array10[0] = appThemeBindingExtension;
			array10[1] = grid3;
			array10[2] = grid4;
			object obj16;
			xamlServiceProvider11.Add(typeFromHandle11, obj16 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope46, nameScope46, nameScope46, nameScope46, nameScope41, nameScope34, nameScope9, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 29)));
			object light = staticResourceExtension18.ProvideValue(xamlServiceProvider11);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 29)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider12);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid3.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid4.Children.Add(grid3);
			return grid4;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid2.Children.Add(collectionView);
		complexAdViewV.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 2);
		grid2.Children.Add(complexAdViewV);
		speedTestPage.SetValue(Microsoft.Maui.Controls.ContentPage.ContentProperty, grid2);
	}
}
