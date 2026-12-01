using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.Settings.SettingsPages;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.ItemEditor;

[XamlFilePath("Dashboard\\ItemEditor\\SectionMultiDataSources.xaml")]
public class SectionMultiDataSources : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid addGrid;

	public SectionMultiDataSources()
	{
		InitializeComponent();
	}

	private async void addGrid_Tapped(object sender, TappedEventArgs e)
	{
		if (BindingContext == null)
		{
			return;
		}
		object bindingContext = BindingContext;
		if (!(bindingContext is DashboardItemViewModel dashVm))
		{
			return;
		}
		IPID iPID = null;
		switch (dashVm.ItemType)
		{
		case DashboardItemTypes.Chart:
		case DashboardItemTypes.Gauge:
		case DashboardItemTypes.LinearGauge:
		case DashboardItemTypes.MultiPidBarChart:
		case DashboardItemTypes.ColorIndicator:
		case DashboardItemTypes.List:
			iPID = await PIDSelector.SelectPIDAsync(null, (PID pID) => pID is IPIDFloatValue);
			break;
		case DashboardItemTypes.Action:
			iPID = await PIDSelector.SelectPIDAsync(null, (PID pID) => pID is CustomPID customPID && customPID.IsAction);
			break;
		case DashboardItemTypes.TextVertical:
		case DashboardItemTypes.TextHorizontal:
			iPID = await PIDSelector.SelectPIDAsync(null, (PID pID) => !(pID is CustomPID customPID) || !customPID.IsAction);
			break;
		}
		if (iPID == null)
		{
			return;
		}
		LiveDataChartModelV2 liveDataChartModelV = new LiveDataChartModelV2
		{
			SelectedPID = iPID
		};
		if (dashVm.ItemType == DashboardItemTypes.List)
		{
			switch (SharedSettings.Current.DashboardTheme)
			{
			case DashboardThemes.Dark:
			case DashboardThemes.CarScanner:
				liveDataChartModelV.ItemColor = Colors.White;
				break;
			case DashboardThemes.Light:
				liveDataChartModelV.ItemColor = Colors.Black;
				break;
			}
		}
		else
		{
			switch (SharedSettings.Current.DashboardTheme)
			{
			case DashboardThemes.Dark:
			case DashboardThemes.CarScanner:
				liveDataChartModelV.ItemColor = Colors.OrangeRed;
				break;
			case DashboardThemes.Light:
				liveDataChartModelV.ItemColor = Colors.DarkBlue;
				break;
			}
		}
		dashVm.LiveDataModels.Add(liveDataChartModelV);
	}

	private async void itemGrid_Tapped(object sender, TappedEventArgs e)
	{
		if (BindingContext == null)
		{
			return;
		}
		object bindingContext = BindingContext;
		if (!(bindingContext is DashboardItemViewModel dashVm) || sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext2 }) || !(bindingContext2 is LiveDataChartModelV2 liveDataModel))
		{
			return;
		}
		string act_del = Translate.GetString("common_Remove");
		string act_chooseSensor = App.LocalizationManager["pidSelector_SelectPid"];
		string act_choooseColor = App.LocalizationManager["DashboardItemEditor_ActSelectColor"];
		string act_sensorEditor = App.LocalizationManager["DashboardItemEditor_ChangeSensorProperties"];
		string destruction = null;
		List<string> list = new List<string>(4);
		list.Add(act_chooseSensor);
		list.Add(act_choooseColor);
		list.Add(act_sensorEditor);
		if (dashVm.LiveDataModels.Count > 1)
		{
			if (OperatingSystem.IsIOS())
			{
				destruction = act_del;
			}
			else
			{
				list.Add(act_del);
			}
		}
		string text = await App.GetCurrentPage().DisplayActionSheetCustom(Translate.GetString("common_SelectAction"), Translate.GetString("common_Cancel"), destruction, list.ToArray());
		if (text == act_del)
		{
			dashVm.LiveDataModels.Remove(liveDataModel);
		}
		else if (text == act_chooseSensor)
		{
			await SelectPID(dashVm, liveDataModel);
		}
		else if (text == act_choooseColor)
		{
			Color color = await ColorPickerPage.PickColorAsync(liveDataModel.ItemColor);
			if (color != null && color != liveDataModel.ItemColor)
			{
				liveDataModel.ItemColor = color;
			}
		}
		else if (text == act_sensorEditor)
		{
			if (liveDataModel.SelectedPID == null || liveDataModel.SelectedPID == PID.Empty || !(liveDataModel.SelectedPID is CustomPID customPID) || !CustomPIDViewModel.CurrentCustom.PidCollection.Contains(customPID))
			{
				await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsPidOverridePage, new SettingsPidOverrideNavigationArgs(liveDataModel.SelectedPID));
			}
			else
			{
				await AppNavigation.GoToAsync(AppRoutes.Settings.CustomPIDEditor, new CustomPidEditorNavigationArgs(customPID));
			}
		}
	}

	private static async Task SelectPID(DashboardItemViewModel dashVm, LiveDataChartModelV2 liveDataModel)
	{
		IPID iPID = null;
		switch (dashVm.ItemType)
		{
		case DashboardItemTypes.Chart:
		case DashboardItemTypes.Gauge:
		case DashboardItemTypes.LinearGauge:
		case DashboardItemTypes.MultiPidBarChart:
		case DashboardItemTypes.ColorIndicator:
		case DashboardItemTypes.List:
			iPID = await PIDSelector.SelectPIDAsync(liveDataModel.SelectedPID, (PID pID) => pID is IPIDFloatValue);
			break;
		case DashboardItemTypes.Action:
			iPID = await PIDSelector.SelectPIDAsync(liveDataModel.SelectedPID, (PID pID) => pID is CustomPID customPID && customPID.IsAction);
			break;
		case DashboardItemTypes.TextVertical:
		case DashboardItemTypes.TextHorizontal:
			iPID = await PIDSelector.SelectPIDAsync(liveDataModel.SelectedPID, (PID pID) => !(pID is CustomPID customPID) || !customPID.IsAction);
			break;
		}
		if (iPID == null)
		{
			return;
		}
		liveDataModel.SelectedPID = iPID;
		if (dashVm.LiveDataModels.Count == 1)
		{
			dashVm.CustomName = iPID.ShortName;
			dashVm.Minimum = iPID.Minimum;
			dashVm.Maximum = iPID.Maximum;
			double num = Math.Abs(iPID.Maximum - iPID.Minimum);
			if (dashVm.UseCustomInterval && dashVm.CustomInterval > num)
			{
				dashVm.UseCustomInterval = false;
			}
		}
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("addGrid")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Label label2 = new Label();
		Image image = new Image();
		Grid grid = new Grid();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		SectionMultiDataSources sectionMultiDataSources;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionMultiDataSources = this) ?? new NameScope());
		NameScope.SetNameScope(sectionMultiDataSources, nameScope);
		verticalStackLayout2.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("addGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "addGrid";
		}
		tapGestureRecognizer.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		image.transientNamescope = nameScope;
		addGrid = grid;
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = verticalStackLayout2;
		array[1] = sectionMultiDataSources;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionMultiDataSources));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 26)));
		object obj2 = staticResourceExtension8.ProvideValue(xamlServiceProvider);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = verticalStackLayout2;
		array2[2] = sectionMultiDataSources;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionMultiDataSources));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(11, 16)));
		object obj4 = staticResourceExtension9.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension.Text = "DashboardItemEditor_Sensor";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout2.Children.Add(label);
		bindingExtension.Path = "LiveDataModels";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, ObservableCollection<LiveDataChartModelV2>>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LiveDataModels, true) : default((ObservableCollection<LiveDataChartModelV2>, bool)), (DashboardItemViewModel P_0, ObservableCollection<LiveDataChartModelV2> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LiveDataModels = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LiveDataModels")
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
		verticalStackLayout.SetBinding(BindableLayout.ItemsSourceProperty, typedBinding);
		staticResourceExtension3.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = verticalStackLayout;
		array3[1] = verticalStackLayout2;
		array3[2] = sectionMultiDataSources;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionMultiDataSources));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(12, 84)));
		object obj6 = staticResourceExtension10.ProvideValue(xamlServiceProvider3);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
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
		NameScope _scope44 = nameScope;
		NameScope _scope45 = nameScope;
		NameScope _scope46 = nameScope;
		NameScope _scope47 = nameScope;
		object[] array4 = new object[0 + 4];
		array4[0] = dataTemplate;
		array4[1] = verticalStackLayout;
		array4[2] = verticalStackLayout2;
		array4[3] = sectionMultiDataSources;
		object[] parentValues = array4;
		SectionMultiDataSources root = sectionMultiDataSources;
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
			NameScope nameScope46 = _scope44;
			NameScope nameScope47 = _scope45;
			NameScope nameScope48 = _scope46;
			NameScope nameScope49 = _scope47;
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			TapGestureRecognizer tapGestureRecognizer2 = new TapGestureRecognizer();
			BindingExtension bindingExtension2 = new BindingExtension();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Label label4 = new Label();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			TranslateExtension translateExtension3 = new TranslateExtension();
			Label label5 = new Label();
			Grid grid2 = new Grid();
			NameScope nameScope50 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope50);
			tapGestureRecognizer2.transientNamescope = nameScope50;
			label3.transientNamescope = nameScope50;
			label4.transientNamescope = nameScope50;
			label5.transientNamescope = nameScope50;
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(20.0, 0.0, 10.0, 0.0));
			staticResourceExtension15.Key = "LightNavBarBackground";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "LightNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array9 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array9, 2, length);
			array9[0] = appThemeBindingExtension3;
			array9[1] = grid2;
			object obj11;
			xamlServiceProvider10.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope50, nameScope50, nameScope50, nameScope18, nameScope13, nameScope5, nameScope2 }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 25)));
			object light3 = staticResourceExtension21.ProvideValue(xamlServiceProvider10);
			appThemeBindingExtension3.Light = light3;
			staticResourceExtension16.Key = "DarkNavBarBackground";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "DarkNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array10 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array10, 2, length2);
			array10[0] = appThemeBindingExtension3;
			array10[1] = grid2;
			object obj12;
			xamlServiceProvider11.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope50, nameScope50, nameScope50, nameScope18, nameScope13, nameScope5, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj12);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj12);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 25)));
			object dark3 = staticResourceExtension22.ProvideValue(xamlServiceProvider11);
			appThemeBindingExtension3.Dark = dark3;
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 25)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider12);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 10.0);
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.RowSpacingProperty, 0.0);
			tapGestureRecognizer2.Tapped += root.itemGrid_Tapped;
			grid2.GestureRecognizers.Add(tapGestureRecognizer2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(Grid.ColumnProperty, 0);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			bindingExtension2.Path = "Name";
			bindingExtension2.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Name")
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
			label3.SetBinding(Label.TextProperty, typedBinding2);
			staticResourceExtension17.Key = "DarkAccentPrimary";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "DarkAccentPrimary"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array11 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array11, 3, length3);
			array11[0] = appThemeBindingExtension4;
			array11[1] = label3;
			array11[2] = grid2;
			object obj13;
			xamlServiceProvider13.Add(typeFromHandle10, obj13 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope50, nameScope50, nameScope50, nameScope50, nameScope18, nameScope13, nameScope5, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 29)));
			object dark4 = staticResourceExtension23.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension4.Dark = dark4;
			staticResourceExtension18.Key = "DarkAccentPrimary";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "DarkAccentPrimary"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array12 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array12, 3, length4);
			array12[0] = appThemeBindingExtension4;
			array12[1] = label3;
			array12[2] = grid2;
			object obj14;
			xamlServiceProvider14.Add(typeFromHandle11, obj14 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope50, nameScope50, nameScope50, nameScope50, nameScope18, nameScope13, nameScope5, nameScope2 }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 29)));
			object light4 = staticResourceExtension24.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension4.Light = light4;
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label3, Label.TextColorProperty));
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 29)));
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider15);
			label3.SetBinding(Label.TextColorProperty, binding6);
			label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label3);
			label4.SetValue(Grid.RowProperty, 0);
			label4.SetValue(Grid.ColumnProperty, 1);
			label4.SetValue(Label.FontSizeProperty, 40.0);
			label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			staticResourceExtension19.Key = "ColorSquare";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "ColorSquare"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length5;
			object[] array13 = new object[(length5 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array13, 2, length5);
			array13[0] = label4;
			array13[1] = grid2;
			object obj15;
			xamlServiceProvider16.Add(typeFromHandle12, obj15 = new SimpleValueTargetProvider(array13, Label.TextProperty, new NameScope[7] { nameScope50, nameScope50, nameScope50, nameScope18, nameScope13, nameScope5, nameScope2 }, root));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 29)));
			object obj16 = staticResourceExtension25.ProvideValue(xamlServiceProvider16);
			label4.SetValue(Label.TextProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "ItemColor";
			bindingExtension3.TypedBinding = new TypedBinding<LiveDataChartModelV2, Color>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ItemColor, true) : default((Color, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ItemColor")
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
			label4.SetBinding(Label.TextColorProperty, typedBinding3);
			label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label4);
			label5.SetValue(Grid.RowProperty, 1);
			label5.SetValue(Grid.ColumnProperty, 0);
			label5.SetValue(Grid.ColumnSpanProperty, 2);
			label5.SetValue(View.MarginProperty, new Thickness(0.0, -5.0, 0.0, 5.0));
			label5.SetValue(Label.PaddingProperty, new Thickness(0.0));
			staticResourceExtension20.Key = "SettingsLabelFooterInformationText";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "SettingsLabelFooterInformationText"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length6;
			object[] array14 = new object[(length6 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array14, 2, length6);
			array14[0] = label5;
			array14[1] = grid2;
			object obj17;
			xamlServiceProvider17.Add(typeFromHandle13, obj17 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[7] { nameScope50, nameScope50, nameScope50, nameScope18, nameScope13, nameScope5, nameScope2 }, root));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 29)));
			object obj18 = staticResourceExtension26.ProvideValue(xamlServiceProvider17);
			label5.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
			translateExtension3.Text = "DashboardItemEditor_TapToSelectSensorOrColor";
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
			label5.SetBinding(Label.TextProperty, binding7);
			grid2.Children.Add(label5);
			return grid2;
		};
		verticalStackLayout.SetValue(BindableLayout.ItemTemplateProperty, dataTemplate);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		grid.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(20.0, 10.0, 10.0, 10.0));
		staticResourceExtension4.Key = "LightNavBarBackground";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "LightNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = appThemeBindingExtension;
		array5[1] = grid;
		array5[2] = verticalStackLayout2;
		array5[3] = sectionMultiDataSources;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionMultiDataSources));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 13)));
		object light = staticResourceExtension11.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Light = light;
		staticResourceExtension5.Key = "DarkNavBarBackground";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "DarkNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension;
		array6[1] = grid;
		array6[2] = verticalStackLayout2;
		array6[3] = sectionMultiDataSources;
		object obj8;
		xamlServiceProvider5.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionMultiDataSources));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 13)));
		object dark = staticResourceExtension12.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 13)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		grid.SetBinding(VisualElement.BackgroundColorProperty, binding2);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid.SetValue(Grid.ColumnSpacingProperty, 10.0);
		tapGestureRecognizer.Tapped += sectionMultiDataSources.addGrid_Tapped;
		grid.GestureRecognizers.Add(tapGestureRecognizer);
		label2.SetValue(Grid.ColumnProperty, 0);
		label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		translateExtension2.Text = "DashboardItemEditor_AddNew";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding3);
		staticResourceExtension6.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = appThemeBindingExtension2;
		array7[1] = label2;
		array7[2] = grid;
		array7[3] = verticalStackLayout2;
		array7[4] = sectionMultiDataSources;
		object obj9;
		xamlServiceProvider7.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, sectionMultiDataSources));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 17)));
		object dark2 = staticResourceExtension13.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension7.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension2;
		array8[1] = label2;
		array8[2] = grid;
		array8[3] = verticalStackLayout2;
		array8[4] = sectionMultiDataSources;
		object obj10;
		xamlServiceProvider8.Add(typeFromHandle7, obj10 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, sectionMultiDataSources));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 17)));
		object light2 = staticResourceExtension14.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 17)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
		label2.SetBinding(Label.TextColorProperty, binding4);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label2);
		image.SetValue(Grid.ColumnProperty, 1);
		image.SetValue(VisualElement.HeightRequestProperty, 32.0);
		image.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		image.SetValue(Image.SourceProperty, ImageSource.FromFile("common_add_green.png"));
		image.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		image.SetValue(VisualElement.WidthRequestProperty, 32.0);
		grid.Children.Add(image);
		verticalStackLayout2.Children.Add(grid);
		sectionMultiDataSources.SetValue(ContentView.ContentProperty, verticalStackLayout2);
	}
}
