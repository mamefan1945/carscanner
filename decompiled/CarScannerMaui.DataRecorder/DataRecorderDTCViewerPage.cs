using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.DTC;
using CarScannerMaui.DTCv2;
using CarScannerMaui.Navigation;
using CarScannerMaui.Settings;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.DataRecorder;

[XamlFilePath("DataRecorder\\DataRecorderDTCViewerPage.xaml")]
public class DataRecorderDTCViewerPage : AutoAdjustableContentPage, IQueryAttributable
{
	private bool filterPopupOpened;

	private List<DTCItemV2> allDTCs;

	private List<DTCItemV2> displayedDTCs;

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private IDataRecordContainer container;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cvDTCs;

	public DataRecorderDTCViewerPage()
	{
		displayedDTCs = new List<DTCItemV2>();
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderDTCViewerPage.xaml.cs", 17);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderDTCViewerPage.xaml.cs", 35);
		container = NavigationArgumentReader.GetRequired<IDataRecordContainer>(query);
		Title = container.Title;
		allDTCs = container.DTCs;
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderDTCViewerPage.xaml.cs", 50);
			InitializeComponent();
			ToolbarItem item = new ToolbarItem("", "toolbar_filter.png", async () =>
			{
				LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderDTCViewerPage.xaml.cs", 55);
				if (!filterPopupOpened)
				{
					filterPopupOpened = true;
					try
					{
						DTCFilterOptionsPopup dTCFilterOptionsPopup = new DTCFilterOptionsPopup();
						double num = Math.Min(Width, Height);
						dTCFilterOptionsPopup.WidthRequest = num * 0.8;
						await this.ShowPopupAsync(dTCFilterOptionsPopup, new PopupOptions
						{
							CanBeDismissedByTappingOutsideOfPopup = false,
							Shape = null,
							PageOverlayColor = Colors.Black.WithAlpha(0.75f)
						});
						FilterDTCs();
					}
					catch (Exception)
					{
					}
					finally
					{
						await Task.Delay(750);
						filterPopupOpened = false;
					}
				}
			});
			ToolbarItem item2 = new ToolbarItem("", "toolbar_export.png", ToolbarExport_Tapped);
			ToolbarItems.Add(item);
			ToolbarItems.Add(item2);
			new DTCListModel(allDTCs);
			FilterDTCs();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private void FilterDTCs()
	{
		try
		{
			IEnumerable<DTCItemV2> source = allDTCs.Where((DTCItemV2 dTCItemV) => dTCItemV != null);
			if (SharedSettings.Current.HideArchiveDTC)
			{
				source = source.Where((DTCItemV2 dTCItemV) => !dTCItemV.IsArchive);
			}
			if (SharedSettings.Current.HideDTCWithUncomplitedTests)
			{
				source = source.Where((DTCItemV2 dTCItemV) => !dTCItemV.OnlyTestNotComplitedDTC);
			}
			displayedDTCs = source.ToList();
			cvDTCs.ItemsSource = displayedDTCs;
		}
		catch (Exception)
		{
		}
	}

	private async void ToolbarExport_Tapped()
	{
		try
		{
			await Share.RequestAsync(ReportGenerator.CreateReport(allDTCs));
		}
		catch
		{
		}
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private void dtcItem_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("dtcItem_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderDTCViewerPage.xaml.cs", 136);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: DTCItemV2 bindingContext })
		{
			DTCWorker.GoogleForDTC(bindingContext.Code);
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cvDTCs")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DTCStatusCollectionToStringConverter value = new DTCStatusCollectionToStringConverter();
		DTCDescriptionCollectionToStringConverter value2 = new DTCDescriptionCollectionToStringConverter();
		DTCCodeToStringConverter value3 = new DTCCodeToStringConverter();
		EmptyStringToFalseConverter value4 = new EmptyStringToFalseConverter();
		TrueToRedColorConverter value5 = new TrueToRedColorConverter();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		Grid grid = new Grid();
		DataRecorderDTCViewerPage dataRecorderDTCViewerPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dataRecorderDTCViewerPage = this) ?? new NameScope());
		NameScope.SetNameScope(dataRecorderDTCViewerPage, nameScope);
		grid.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cvDTCs", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cvDTCs";
		}
		cvDTCs = collectionView;
		translateExtension.Text = "main_btnDtcErrors";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dataRecorderDTCViewerPage.SetBinding(Page.TitleProperty, binding);
		dataRecorderDTCViewerPage.Resources.Add("DTCStatusCollectionToStringConverter", value);
		dataRecorderDTCViewerPage.Resources.Add("DTCDescriptionCollectionToStringConverter", value2);
		dataRecorderDTCViewerPage.Resources.Add("DTCCodeToStringConverter", value3);
		dataRecorderDTCViewerPage.Resources.Add("EmptyStringToFalseConverter", value4);
		dataRecorderDTCViewerPage.Resources.Add("TrueToRedColorConverter", value5);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		collectionView.SetValue(Grid.RowProperty, 0);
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
		object[] array = new object[0 + 4];
		array[0] = dataTemplate;
		array[1] = collectionView;
		array[2] = grid;
		array[3] = dataRecorderDTCViewerPage;
		object[] parentValues = array;
		DataRecorderDTCViewerPage root = dataRecorderDTCViewerPage;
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
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			Grid grid2 = new Grid();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label2 = new Label();
			BindingExtension bindingExtension3 = new BindingExtension();
			TranslateExtension translateExtension2 = new TranslateExtension();
			Label label3 = new Label();
			HorizontalStackLayout horizontalStackLayout = new HorizontalStackLayout();
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Label label4 = new Label();
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			Label label5 = new Label();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			BindingExtension bindingExtension8 = new BindingExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Label label6 = new Label();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			TranslateExtension translateExtension3 = new TranslateExtension();
			Label label7 = new Label();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			Grid grid3 = new Grid();
			VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
			NameScope nameScope25 = new NameScope();
			NameScope.SetNameScope(verticalStackLayout, nameScope25);
			tapGestureRecognizer.transientNamescope = nameScope25;
			((INameScope)nameScope25).RegisterName("dtcItem", (object)tapGestureRecognizer);
			if (tapGestureRecognizer.StyleId == null)
			{
				tapGestureRecognizer.StyleId = "dtcItem";
			}
			grid2.transientNamescope = nameScope25;
			label.transientNamescope = nameScope25;
			horizontalStackLayout.transientNamescope = nameScope25;
			label2.transientNamescope = nameScope25;
			((INameScope)nameScope25).RegisterName("labelCode", (object)label2);
			if (label2.StyleId == null)
			{
				label2.StyleId = "labelCode";
			}
			label3.transientNamescope = nameScope25;
			label4.transientNamescope = nameScope25;
			label5.transientNamescope = nameScope25;
			label6.transientNamescope = nameScope25;
			label7.transientNamescope = nameScope25;
			grid3.transientNamescope = nameScope25;
			tapGestureRecognizer.Tapped += root.dtcItem_Tapped;
			verticalStackLayout.GestureRecognizers.Add(tapGestureRecognizer);
			staticResourceExtension.Key = "DarkSurface";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "DarkSurface"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array2 = new object[(length = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array2, 3, length);
			array2[0] = appThemeBindingExtension;
			array2[1] = grid2;
			array2[2] = verticalStackLayout;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 31)));
			object dark = staticResourceExtension18.ProvideValue(xamlServiceProvider);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension2.Key = "LightSurface";
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
			{
				Key = "LightSurface"
			};
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length2;
			object[] array3 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array3, 3, length2);
			array3[0] = appThemeBindingExtension;
			array3[1] = grid2;
			array3[2] = verticalStackLayout;
			object obj2;
			xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
			xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
			xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 31)));
			object light = staticResourceExtension19.ProvideValue(xamlServiceProvider2);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundProperty));
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 31)));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
			grid2.SetBinding(VisualElement.BackgroundProperty, binding2);
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star)));
			label.SetValue(Grid.ColumnProperty, 0);
			staticResourceExtension3.Key = "PagePadding";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "PagePadding"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length3;
			object[] array4 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array4, 3, length3);
			array4[0] = label;
			array4[1] = grid2;
			array4[2] = verticalStackLayout;
			object obj3;
			xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array4, Label.PaddingProperty, new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 33)));
			object obj4 = staticResourceExtension20.ProvideValue(xamlServiceProvider4);
			label.SetValue(Label.PaddingProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(Thickness)obj4) : obj4);
			label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension4.Key = "HeaderFontSize";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "HeaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length4;
			object[] array5 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array5, 3, length4);
			array5[0] = label;
			array5[1] = grid2;
			array5[2] = verticalStackLayout;
			object obj5;
			xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array5, Label.FontSizeProperty, new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 33)));
			object obj6 = staticResourceExtension21.ProvideValue(xamlServiceProvider5);
			label.SetValue(Label.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
			bindingExtension.Path = "ECU";
			bindingExtension.TypedBinding = new TypedBinding<DTCItemV2, string>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.ECU, true) : default((string, bool)), (DTCItemV2 P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.ECU = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "ECU")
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
			verticalStackLayout.Children.Add(grid2);
			staticResourceExtension5.Key = "HorizontalPagePadding";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "HorizontalPagePadding"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length5;
			object[] array6 = new object[(length5 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array6, 2, length5);
			array6[0] = horizontalStackLayout;
			array6[1] = verticalStackLayout;
			object obj7;
			xamlServiceProvider6.Add(typeFromHandle5, obj7 = new SimpleValueTargetProvider(array6, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[7] { nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 48)));
			object obj8 = staticResourceExtension22.ProvideValue(xamlServiceProvider6);
			horizontalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(Thickness)obj8) : obj8);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension6.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length6;
			object[] array7 = new object[(length6 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array7, 3, length6);
			array7[0] = label2;
			array7[1] = horizontalStackLayout;
			array7[2] = verticalStackLayout;
			object obj9;
			xamlServiceProvider7.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array7, Label.FontSizeProperty, new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 33)));
			object obj10 = staticResourceExtension23.ProvideValue(xamlServiceProvider7);
			label2.SetValue(Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			staticResourceExtension7.Key = "DTCCodeToStringConverter";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "DTCCodeToStringConverter"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length7;
			object[] array8 = new object[(length7 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array8, 4, length7);
			array8[0] = bindingExtension2;
			array8[1] = label2;
			array8[2] = horizontalStackLayout;
			array8[3] = verticalStackLayout;
			object obj11;
			xamlServiceProvider8.Add(typeFromHandle7, obj11 = new SimpleValueTargetProvider(array8, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(54, 33)));
			object converter = staticResourceExtension24.ProvideValue(xamlServiceProvider8);
			bindingExtension2.Converter = (IValueConverter)converter;
			bindingExtension2.Path = "Code";
			bindingExtension2.TypedBinding = new TypedBinding<DTCItemV2, string>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.Code, true) : default((string, bool)), (DTCItemV2 P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Code = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "Code")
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
			horizontalStackLayout.Children.Add(label2);
			label3.SetValue(View.MarginProperty, new Thickness(5.0, 0.0, 0.0, 0.0));
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			bindingExtension3.Path = "IsArchive";
			bindingExtension3.TypedBinding = new TypedBinding<DTCItemV2, bool>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.IsArchive, true) : default((bool, bool)), (DTCItemV2 P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.IsArchive = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "IsArchive")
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
			translateExtension2.Text = "dtc_Archive";
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
			label3.SetBinding(Label.TextProperty, binding3);
			label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Center);
			horizontalStackLayout.Children.Add(label3);
			verticalStackLayout.Children.Add(horizontalStackLayout);
			staticResourceExtension8.Key = "HorizontalPagePadding";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "HorizontalPagePadding"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length8;
			object[] array9 = new object[(length8 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array9, 2, length8);
			array9[0] = label4;
			array9[1] = verticalStackLayout;
			object obj12;
			xamlServiceProvider9.Add(typeFromHandle8, obj12 = new SimpleValueTargetProvider(array9, Label.PaddingProperty, new NameScope[7] { nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj12);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj12);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(64, 29)));
			object obj13 = staticResourceExtension25.ProvideValue(xamlServiceProvider9);
			label4.SetValue(Label.PaddingProperty, (obj13 == null || !typeof(BindingBase).IsAssignableFrom(obj13.GetType())) ? ((object)(Thickness)obj13) : obj13);
			staticResourceExtension9.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length9;
			object[] array10 = new object[(length9 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array10, 2, length9);
			array10[0] = label4;
			array10[1] = verticalStackLayout;
			object obj14;
			xamlServiceProvider10.Add(typeFromHandle9, obj14 = new SimpleValueTargetProvider(array10, Label.FontSizeProperty, new NameScope[7] { nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 29)));
			object obj15 = staticResourceExtension26.ProvideValue(xamlServiceProvider10);
			label4.SetValue(Label.FontSizeProperty, (obj15 == null || !typeof(BindingBase).IsAssignableFrom(obj15.GetType())) ? ((object)(double)obj15) : obj15);
			staticResourceExtension10.Key = "DTCDescriptionCollectionToStringConverter";
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
			{
				Key = "DTCDescriptionCollectionToStringConverter"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length10;
			object[] array11 = new object[(length10 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array11, 3, length10);
			array11[0] = bindingExtension4;
			array11[1] = label4;
			array11[2] = verticalStackLayout;
			object obj16;
			xamlServiceProvider11.Add(typeFromHandle10, obj16 = new SimpleValueTargetProvider(array11, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(66, 29)));
			object converter2 = staticResourceExtension27.ProvideValue(xamlServiceProvider11);
			bindingExtension4.Converter = (IValueConverter)converter2;
			bindingExtension4.Path = "Descriptions";
			bindingExtension4.TypedBinding = new TypedBinding<DTCItemV2, ObservableCollection<BrandAndDescription>>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.Descriptions, true) : default((ObservableCollection<BrandAndDescription>, bool)), (DTCItemV2 P_0, ObservableCollection<BrandAndDescription> P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Descriptions = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "Descriptions")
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
			label4.SetBinding(Label.FormattedTextProperty, typedBinding4);
			bindingExtension5.Path = "DescriptionsVisible";
			bindingExtension5.TypedBinding = new TypedBinding<DTCItemV2, bool>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.DescriptionsVisible, true) : default((bool, bool)), null, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "DescriptionsVisible")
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
			label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
			label4.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			verticalStackLayout.Children.Add(label4);
			staticResourceExtension11.Key = "HorizontalPagePadding";
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
			{
				Key = "HorizontalPagePadding"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length11;
			object[] array12 = new object[(length11 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array12, 2, length11);
			array12[0] = label5;
			array12[1] = verticalStackLayout;
			object obj17;
			xamlServiceProvider12.Add(typeFromHandle11, obj17 = new SimpleValueTargetProvider(array12, Label.PaddingProperty, new NameScope[7] { nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 29)));
			object obj18 = staticResourceExtension28.ProvideValue(xamlServiceProvider12);
			label5.SetValue(Label.PaddingProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? ((object)(Thickness)obj18) : obj18);
			staticResourceExtension12.Key = "DTCStatusCollectionToStringConverter";
			StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
			{
				Key = "DTCStatusCollectionToStringConverter"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length12;
			object[] array13 = new object[(length12 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array13, 3, length12);
			array13[0] = bindingExtension6;
			array13[1] = label5;
			array13[2] = verticalStackLayout;
			object obj19;
			xamlServiceProvider13.Add(typeFromHandle12, obj19 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj19);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj19);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(72, 29)));
			object converter3 = staticResourceExtension29.ProvideValue(xamlServiceProvider13);
			bindingExtension6.Converter = (IValueConverter)converter3;
			bindingExtension6.Path = "Statuses";
			bindingExtension6.TypedBinding = new TypedBinding<DTCItemV2, List<DTCStatusHelper.DTCStatus>>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.Statuses, true) : default((List<DTCStatusHelper.DTCStatus>, bool)), (DTCItemV2 P_0, List<DTCStatusHelper.DTCStatus> P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Statuses = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "Statuses")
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
			label5.SetBinding(Label.FormattedTextProperty, typedBinding6);
			bindingExtension7.Path = "StatusVisible";
			bindingExtension7.TypedBinding = new TypedBinding<DTCItemV2, bool>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.StatusVisible, true) : default((bool, bool)), null, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "StatusVisible")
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
			label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
			label5.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			verticalStackLayout.Children.Add(label5);
			staticResourceExtension13.Key = "HorizontalPagePadding";
			StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
			{
				Key = "HorizontalPagePadding"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length13;
			object[] array14 = new object[(length13 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array14, 2, length13);
			array14[0] = label6;
			array14[1] = verticalStackLayout;
			object obj20;
			xamlServiceProvider14.Add(typeFromHandle13, obj20 = new SimpleValueTargetProvider(array14, Label.PaddingProperty, new NameScope[7] { nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj20);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj20);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 29)));
			object obj21 = staticResourceExtension30.ProvideValue(xamlServiceProvider14);
			label6.SetValue(Label.PaddingProperty, (obj21 == null || !typeof(BindingBase).IsAssignableFrom(obj21.GetType())) ? ((object)(Thickness)obj21) : obj21);
			label6.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
			bindingExtension8.Mode = BindingMode.OneWay;
			staticResourceExtension14.Key = "EmptyStringToFalseConverter";
			StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
			{
				Key = "EmptyStringToFalseConverter"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length14;
			object[] array15 = new object[(length14 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array15, 3, length14);
			array15[0] = bindingExtension8;
			array15[1] = label6;
			array15[2] = verticalStackLayout;
			object obj22;
			xamlServiceProvider15.Add(typeFromHandle14, obj22 = new SimpleValueTargetProvider(array15, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj22);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj22);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 29)));
			object converter4 = staticResourceExtension31.ProvideValue(xamlServiceProvider15);
			bindingExtension8.Converter = (IValueConverter)converter4;
			bindingExtension8.Path = "Payload";
			bindingExtension8.TypedBinding = new TypedBinding<DTCItemV2, string>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.Payload, true) : default((string, bool)), null, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "Payload")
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
			label6.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
			label6.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension9.Mode = BindingMode.OneWay;
			bindingExtension9.Path = "Payload";
			bindingExtension9.TypedBinding = new TypedBinding<DTCItemV2, string>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.Payload, true) : default((string, bool)), null, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "Payload")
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
			label6.SetBinding(Label.TextProperty, typedBinding9);
			verticalStackLayout.Children.Add(label6);
			staticResourceExtension15.Key = "HorizontalPagePadding";
			StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
			{
				Key = "HorizontalPagePadding"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IProvideValueTarget);
			int length15;
			object[] array16 = new object[(length15 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array16, 2, length15);
			array16[0] = label7;
			array16[1] = verticalStackLayout;
			object obj23;
			xamlServiceProvider16.Add(typeFromHandle15, obj23 = new SimpleValueTargetProvider(array16, Label.PaddingProperty, new NameScope[7] { nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj23);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj23);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 29)));
			object obj24 = staticResourceExtension32.ProvideValue(xamlServiceProvider16);
			label7.SetValue(Label.PaddingProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? ((object)(Thickness)obj24) : obj24);
			label7.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
			label7.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			translateExtension3.Text = "dtc_TapToGetDescription";
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
			label7.SetBinding(Label.TextProperty, binding4);
			verticalStackLayout.Children.Add(label7);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 3.0));
			staticResourceExtension16.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle16 = typeof(IProvideValueTarget);
			int length16;
			object[] array17 = new object[(length16 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array17, 3, length16);
			array17[0] = appThemeBindingExtension2;
			array17[1] = grid3;
			array17[2] = verticalStackLayout;
			object obj25;
			xamlServiceProvider17.Add(typeFromHandle16, obj25 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj25);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj25);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 29)));
			object dark2 = staticResourceExtension33.ProvideValue(xamlServiceProvider17);
			appThemeBindingExtension2.Dark = dark2;
			staticResourceExtension17.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
			Type? typeFromHandle17 = typeof(IProvideValueTarget);
			int length17;
			object[] array18 = new object[(length17 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array18, 3, length17);
			array18[0] = appThemeBindingExtension2;
			array18[1] = grid3;
			array18[2] = verticalStackLayout;
			object obj26;
			xamlServiceProvider18.Add(typeFromHandle17, obj26 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope19, nameScope17, nameScope2 }, root));
			xamlServiceProvider18.Add(typeof(IReferenceProvider), obj26);
			xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj26);
			xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 29)));
			object light2 = staticResourceExtension34.ProvideValue(xamlServiceProvider18);
			appThemeBindingExtension2.Light = light2;
			XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
			xamlServiceProvider19.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 29)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider19);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid3.SetValue(VisualElement.HeightRequestProperty, 2.0);
			verticalStackLayout.Children.Add(grid3);
			return verticalStackLayout;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(collectionView);
		dataRecorderDTCViewerPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
