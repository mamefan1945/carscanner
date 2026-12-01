using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.SpeedTest;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.DataRecorder;

[XamlFilePath("DataRecorder\\DataRecorderSpeedTestViewerPage.xaml")]
public class DataRecorderSpeedTestViewerPage : AutoAdjustableContentPage, IQueryAttributable
{
	private IEnumerable<ProxySpeedTest> tests;

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	public DataRecorderSpeedTestViewerPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderSpeedTestViewerPage.xaml.cs", 12);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderSpeedTestViewerPage.xaml.cs", 25);
		IDataRecordContainer required = NavigationArgumentReader.GetRequired<IDataRecordContainer>(query);
		Title = required.Title;
		tests = required.SpeedTests;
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderSpeedTestViewerPage.xaml.cs", 42);
			InitializeComponent();
			cv.ItemsSource = tests;
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cv")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		DataRecorderSpeedTestViewerPage dataRecorderSpeedTestViewerPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dataRecorderSpeedTestViewerPage = this) ?? new NameScope());
		NameScope.SetNameScope(dataRecorderSpeedTestViewerPage, nameScope);
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		cv = collectionView;
		translateExtension.Text = "main_btnSpeedTest";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dataRecorderSpeedTestViewerPage.SetBinding(Page.TitleProperty, binding);
		staticResourceExtension.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = collectionView;
		array[1] = dataRecorderSpeedTestViewerPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, View.MarginProperty, new NameScope[3] { nameScope, nameScope, nameScope }, dataRecorderSpeedTestViewerPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(20, 9)));
		object obj2 = staticResourceExtension2.ProvideValue(xamlServiceProvider);
		collectionView.SetValue(View.MarginProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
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
		object[] array2 = new object[0 + 3];
		array2[0] = dataTemplate;
		array2[1] = collectionView;
		array2[2] = dataRecorderSpeedTestViewerPage;
		object[] parentValues = array2;
		DataRecorderSpeedTestViewerPage root = dataRecorderSpeedTestViewerPage;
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
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid = new Grid();
			Grid grid2 = new Grid();
			NameScope nameScope13 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope13);
			label.transientNamescope = nameScope13;
			label2.transientNamescope = nameScope13;
			label3.transientNamescope = nameScope13;
			grid.transientNamescope = nameScope13;
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.RowSpacingProperty, 5.0);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 0);
			staticResourceExtension3.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length;
			object[] array3 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array3, 2, length);
			array3[0] = label;
			array3[1] = grid2;
			object obj3;
			xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array3, Label.FontSizeProperty, new NameScope[6] { nameScope13, nameScope13, nameScope13, nameScope11, nameScope6, nameScope2 }, root));
			xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 25)));
			object obj4 = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
			label.SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
			label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "Name";
			bindingExtension.TypedBinding = new TypedBinding<ProxySpeedTest, string>((ProxySpeedTest P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<ProxySpeedTest, object>, string>[1]
			{
				new Tuple<Func<ProxySpeedTest, object>, string>((ProxySpeedTest P_0) => P_0, "Name")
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
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension4.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length2;
			object[] array4 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array4, 2, length2);
			array4[0] = label2;
			array4[1] = grid2;
			object obj5;
			xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array4, Label.FontSizeProperty, new NameScope[6] { nameScope13, nameScope13, nameScope13, nameScope11, nameScope6, nameScope2 }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 25)));
			object obj6 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
			label2.SetValue(Label.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "Value";
			bindingExtension2.TypedBinding = new TypedBinding<ProxySpeedTest, string>((ProxySpeedTest P_0) => (P_0 != null) ? (P_0.Value, true) : default((string, bool)), null, new Tuple<Func<ProxySpeedTest, object>, string>[1]
			{
				new Tuple<Func<ProxySpeedTest, object>, string>((ProxySpeedTest P_0) => P_0, "Value")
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
			label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 1);
			label3.SetValue(Grid.ColumnProperty, 0);
			label3.SetValue(Grid.ColumnSpanProperty, 2);
			staticResourceExtension5.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length3;
			object[] array5 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array5, 2, length3);
			array5[0] = label3;
			array5[1] = grid2;
			object obj7;
			xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array5, Label.FontSizeProperty, new NameScope[6] { nameScope13, nameScope13, nameScope13, nameScope11, nameScope6, nameScope2 }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 25)));
			object obj8 = staticResourceExtension10.ProvideValue(xamlServiceProvider4);
			label3.SetValue(Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "Timestamp";
			bindingExtension3.TypedBinding = new TypedBinding<ProxySpeedTest, DateTime>((ProxySpeedTest P_0) => (P_0 != null) ? (P_0.Timestamp, true) : default((DateTime, bool)), null, new Tuple<Func<ProxySpeedTest, object>, string>[1]
			{
				new Tuple<Func<ProxySpeedTest, object>, string>((ProxySpeedTest P_0) => P_0, "Timestamp")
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
			label3.SetBinding(Label.TextProperty, typedBinding3);
			label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label3);
			grid.SetValue(Grid.RowProperty, 2);
			grid.SetValue(Grid.ColumnProperty, 0);
			grid.SetValue(Grid.ColumnSpanProperty, 2);
			staticResourceExtension6.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length4;
			object[] array6 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array6, 3, length4);
			array6[0] = appThemeBindingExtension;
			array6[1] = grid;
			array6[2] = grid2;
			object obj9;
			xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope13, nameScope13, nameScope13, nameScope13, nameScope11, nameScope6, nameScope2 }, root));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 25)));
			object dark = staticResourceExtension11.ProvideValue(xamlServiceProvider5);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension7.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length5;
			object[] array7 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array7, 3, length5);
			array7[0] = appThemeBindingExtension;
			array7[1] = grid;
			array7[2] = grid2;
			object obj10;
			xamlServiceProvider6.Add(typeFromHandle6, obj10 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope13, nameScope13, nameScope13, nameScope13, nameScope11, nameScope6, nameScope2 }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj10);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj10);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 25)));
			object light = staticResourceExtension12.ProvideValue(xamlServiceProvider6);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 25)));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider7);
			grid.SetBinding(VisualElement.BackgroundColorProperty, binding2);
			grid.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid2.Children.Add(grid);
			return grid2;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		dataRecorderSpeedTestViewerPage.SetValue(ContentPage.ContentProperty, collectionView);
	}
}
