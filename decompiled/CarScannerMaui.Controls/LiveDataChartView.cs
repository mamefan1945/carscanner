using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls.FastChart;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.Settings.SettingsPages;
using CarScannerMaui.ViewModels;
using CommunityToolkit.Maui.Behaviors;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;

namespace CarScannerMaui.Controls;

[XamlFilePath("Controls\\LiveDataChartView.xaml")]
public class LiveDataChartView : ContentView
{
	public static readonly BindableProperty SelectedPIDProperty = BindableProperty.Create("SelectedPID", typeof(IPID), typeof(LiveDataChartView), null, BindingMode.TwoWay, null, OnSelectedPIDChanged);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView Root;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid contentGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label TitleLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private FastLineChart fastChart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button actionButton;

	public IPID SelectedPID
	{
		get
		{
			return (IPID)GetValue(SelectedPIDProperty);
		}
		set
		{
			SetValue(SelectedPIDProperty, value);
		}
	}

	public ICommand ActionExecuteCommand { get; }

	public event EventHandler<LiveDataBaseModel> ActionPidExecuteRequested;

	public LiveDataChartView()
	{
		InitializeComponent();
		ActionExecuteCommand = new Command(OnActionPidExecuteRequested);
		BindingContextChanged += LiveDataChartView_BindingContextChanged;
	}

	private static void OnSelectedPIDChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is LiveDataChartView { BindingContext: LiveDataChartModelV2 bindingContext })
		{
			bindingContext.SelectedPID = newValue as IPID;
		}
	}

	private void LiveDataChartView_BindingContextChanged(object sender, EventArgs e)
	{
		if (BindingContext is LiveDataChartModelV2 liveDataChartModelV && liveDataChartModelV.SelectedPID != SelectedPID)
		{
			SelectedPID = liveDataChartModelV.SelectedPID;
		}
	}

	private void OnActionPidExecuteRequested()
	{
		if (BindingContext is LiveDataBaseModel liveDataBaseModel)
		{
			ActionPidExecuteRequested?.Invoke(this, liveDataBaseModel);
		}
	}

	private async void ImageTapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		Page page = App.GetCurrentPage();
		if (page == null || BindingContext == null)
		{
			return;
		}
		object bindingContext = BindingContext;
		LiveDataChartModelV2 model = bindingContext as LiveDataChartModelV2;
		if (model == null || model.SelectedPID == null || !(sender is View v2))
		{
			return;
		}
		IsEnabled = false;
		if (SharedSettings.Current.UIAnimations)
		{
			try
			{
				await v2.ScaleTo(0.95, 100u).TimeoutAfter(TimeSpan.FromMilliseconds(150L));
				await v2.ScaleTo(1.0, 100u).TimeoutAfter(TimeSpan.FromMilliseconds(150L));
			}
			catch (Exception)
			{
				v2.Scale = 1.0;
			}
		}
		string s_toggleMinMax = Translate.GetString("LiveDataChart_ToggleMinMax");
		string s_toggleAvg = Translate.GetString("LiveDataChart_ToggleAvg");
		string s_togglePing = Translate.GetString("LiveDataChart_TogglePing");
		string s_MinMaxAvgAllValues = Translate.GetString("LiveDataChart_MinMaxAvgFromAllValues");
		string s_MinMaxAvgVisibleValues = Translate.GetString("LiveDataChart_MinMaxAvgFromVisibleValues");
		string s_sensorProperties = Translate.GetString("DashboardItemEditor_ChangeSensorProperties");
		string s_valueFormat = Translate.GetString("DashboardItemEditor_ValueFormat") + " " + model.DoubleFormat;
		List<string> list = new List<string>(5);
		list.Add(s_sensorProperties);
		if (model.IsFloatPID)
		{
			list.Add(s_valueFormat);
			list.Add(s_toggleMinMax);
			list.Add(s_toggleAvg);
			if (model.ShowMinMax || model.ShowAvg)
			{
				if (model.SetMinMaxAvgOnlyVisibleArea)
				{
					list.Add(s_MinMaxAvgAllValues);
				}
				else
				{
					list.Add(s_MinMaxAvgVisibleValues);
				}
			}
		}
		list.Add(s_togglePing);
		string text = await page.DisplayActionSheetCustom(list.ToArray());
		if (text == s_toggleMinMax)
		{
			model.ShowMinMax = !model.ShowMinMax;
		}
		else if (text == s_toggleAvg)
		{
			model.ShowAvg = !model.ShowAvg;
		}
		else if (text == s_togglePing)
		{
			model.ShowPing = !model.ShowPing;
		}
		else if (text == s_MinMaxAvgAllValues)
		{
			model.SetMinMaxAvgOnlyVisibleArea = false;
		}
		else if (text == s_MinMaxAvgVisibleValues)
		{
			model.SetMinMaxAvgOnlyVisibleArea = true;
		}
		else if (text == s_sensorProperties)
		{
			if (!(model.SelectedPID is CustomPID customPID) || !CustomPIDViewModel.CurrentCustom.PidCollection.Contains(customPID))
			{
				await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsPidOverridePage, new SettingsPidOverrideNavigationArgs(model.SelectedPID, (IPID pid2) =>
				{
					model.SelectedPID = null;
					model.SelectedPID = pid2;
				}));
			}
			else
			{
				await AppNavigation.GoToAsync(AppRoutes.Settings.CustomPIDEditor, new CustomPidEditorNavigationArgs(customPID, (CustomPID cpid2) =>
				{
					model.SelectedPID = null;
					model.SelectedPID = cpid2;
				}));
			}
		}
		else if (text == s_valueFormat)
		{
			string item = await page.DisplayActionSheetCustom(StaticLists.DoubleFormats.ToArray());
			int num = StaticLists.DoubleFormats.IndexOf(item);
			if (num >= 0)
			{
				model.DoubleFormatIdx = num;
			}
		}
		IsEnabled = true;
	}

	private async void TitleTapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("TitleTapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Controls\\LiveDataChartView.xaml.cs", 201);
		IsEnabled = false;
		if (BindingContext != null)
		{
			object bindingContext = BindingContext;
			if (bindingContext is LiveDataBaseModel vm)
			{
				if (sender is View v2 && SharedSettings.Current.UIAnimations)
				{
					try
					{
						await v2.ScaleTo(0.95, 100u).TimeoutAfter(TimeSpan.FromMilliseconds(150L));
						await v2.ScaleTo(1.0, 100u).TimeoutAfter(TimeSpan.FromMilliseconds(150L));
					}
					catch (Exception)
					{
						v2.Scale = 1.0;
					}
				}
				IPID preselected = vm.SelectedPID;
				IPID iPID = await PIDSelector.SelectPIDAsync(preselected);
				if (iPID != null && iPID != preselected)
				{
					vm.SelectedPID = iPID;
				}
				OBDRequestProducerStatic.UpdateOBDReaderRequests();
			}
		}
		await Task.Delay(700);
		IsEnabled = true;
	}

	internal void UnsubscribeAndClear()
	{
		fastChart.UnsubscribeAndClear();
	}

	private void actionButton_Clicked(object sender, EventArgs e)
	{
		if (BindingContext != null && BindingContext is LiveDataBaseModel { IsAction: not false, Action: { } action })
		{
			action.Execute(null);
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("Root")]
	[MemberNotNull("contentGrid")]
	[MemberNotNull("TitleLabel")]
	[MemberNotNull("fastChart")]
	[MemberNotNull("actionButton")]
	private void InitializeComponent()
	{
		EmptyStringToFalseConverter value = new EmptyStringToFalseConverter();
		BoolToNegativeConverter boolToNegativeConverter = new BoolToNegativeConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Label label = new Label();
		Border border = new Border();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		Label label3 = new Label();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		IconTintColorBehavior iconTintColorBehavior = new IconTintColorBehavior();
		TapGestureRecognizer tapGestureRecognizer2 = new TapGestureRecognizer();
		Image image = new Image();
		HorizontalStackLayout horizontalStackLayout = new HorizontalStackLayout();
		Grid grid = new Grid();
		BindingExtension bindingExtension6 = new BindingExtension();
		SharedSettings current = SharedSettings.Current;
		BindingExtension bindingExtension7 = new BindingExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension9 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		FastLineChart fastLineChart = new FastLineChart();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		Label label4 = new Label();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Button button = new Button();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension10 = new AppThemeBindingExtension();
		Label label5 = new Label();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension11 = new AppThemeBindingExtension();
		Label label6 = new Label();
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension12 = new AppThemeBindingExtension();
		Label label7 = new Label();
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension13 = new AppThemeBindingExtension();
		Label label8 = new Label();
		Grid grid2 = new Grid();
		Grid grid3 = new Grid();
		LiveDataChartView liveDataChartView;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(liveDataChartView = this) ?? new NameScope());
		NameScope.SetNameScope(liveDataChartView, nameScope);
		((INameScope)nameScope).RegisterName("Root", (object)liveDataChartView);
		if (liveDataChartView.StyleId == null)
		{
			liveDataChartView.StyleId = "Root";
		}
		grid3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("contentGrid", (object)grid3);
		if (grid3.StyleId == null)
		{
			grid3.StyleId = "contentGrid";
		}
		grid.transientNamescope = nameScope;
		border.transientNamescope = nameScope;
		tapGestureRecognizer.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("TitleLabel", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "TitleLabel";
		}
		horizontalStackLayout.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		image.transientNamescope = nameScope;
		tapGestureRecognizer2.transientNamescope = nameScope;
		fastLineChart.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("fastChart", (object)fastLineChart);
		if (fastLineChart.StyleId == null)
		{
			fastLineChart.StyleId = "fastChart";
		}
		label4.transientNamescope = nameScope;
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("actionButton", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "actionButton";
		}
		label5.transientNamescope = nameScope;
		grid2.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		Root = liveDataChartView;
		contentGrid = grid3;
		TitleLabel = label;
		fastChart = fastLineChart;
		actionButton = button;
		liveDataChartView.Resources.Add("EmptyStringToFalseConverter", value);
		liveDataChartView.Resources.Add("BoolToNegativeConverter", boolToNegativeConverter);
		grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star)));
		grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowProperty, 0);
		grid.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(2.0, 3.0));
		grid.SetValue(VisualElement.BackgroundColorProperty, Colors.Transparent);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		border.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = appThemeBindingExtension;
		array[1] = border;
		array[2] = grid;
		array[3] = grid3;
		array[4] = liveDataChartView;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 17)));
		object dark = staticResourceExtension37.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = appThemeBindingExtension;
		array2[1] = border;
		array2[2] = grid;
		array2[3] = grid3;
		array2[4] = liveDataChartView;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 17)));
		object light = staticResourceExtension38.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(border, VisualElement.BackgroundColorProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 17)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		border.SetBinding(VisualElement.BackgroundColorProperty, binding);
		border.SetValue(View.HorizontalOptionsProperty, LayoutOptions.FillAndExpand);
		tapGestureRecognizer.Tapped += liveDataChartView.TitleTapGestureRecognizer_Tapped;
		border.GestureRecognizers.Add(tapGestureRecognizer);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension3.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label;
		array3[1] = border;
		array3[2] = grid;
		array3[3] = grid3;
		array3[4] = liveDataChartView;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 21)));
		object obj4 = staticResourceExtension39.ProvideValue(xamlServiceProvider4);
		label.SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		label.SetValue(Label.MaxLinesProperty, 2);
		bindingExtension.Path = "ShortName";
		bindingExtension.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ShortName, true) : default((string, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ShortName")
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
		staticResourceExtension4.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = appThemeBindingExtension2;
		array4[1] = label;
		array4[2] = border;
		array4[3] = grid;
		array4[4] = grid3;
		array4[5] = liveDataChartView;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
		object dark2 = staticResourceExtension40.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension5.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = appThemeBindingExtension2;
		array5[1] = label;
		array5[2] = border;
		array5[3] = grid;
		array5[4] = grid3;
		array5[5] = liveDataChartView;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
		object light2 = staticResourceExtension41.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		label.SetBinding(Label.TextColorProperty, binding2);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		border.SetValue(Border.ContentProperty, label);
		grid.Children.Add(border);
		horizontalStackLayout.SetValue(Grid.ColumnProperty, 1);
		horizontalStackLayout.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		horizontalStackLayout.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		horizontalStackLayout.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		label2.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension6.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = label2;
		array6[1] = horizontalStackLayout;
		array6[2] = grid;
		array6[3] = grid3;
		array6[4] = liveDataChartView;
		object obj7;
		xamlServiceProvider8.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array6, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 21)));
		object obj8 = staticResourceExtension42.ProvideValue(xamlServiceProvider8);
		label2.SetValue(Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
		bindingExtension2.Path = "IsFloatPID";
		bindingExtension2.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.IsFloatPID, true) : default((bool, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "IsFloatPID")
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
		label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding2);
		bindingExtension3.Path = "TextValue";
		bindingExtension3.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.TextValue, true) : default((string, bool)), (LiveDataChartModelV2 P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TextValue = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "TextValue")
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
		label2.SetBinding(Label.TextProperty, typedBinding3);
		staticResourceExtension7.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = appThemeBindingExtension3;
		array7[1] = label2;
		array7[2] = horizontalStackLayout;
		array7[3] = grid;
		array7[4] = grid3;
		array7[5] = liveDataChartView;
		object obj9;
		xamlServiceProvider9.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(61, 21)));
		object dark3 = staticResourceExtension43.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension8.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 6];
		array8[0] = appThemeBindingExtension3;
		array8[1] = label2;
		array8[2] = horizontalStackLayout;
		array8[3] = grid;
		array8[4] = grid3;
		array8[5] = liveDataChartView;
		object obj10;
		xamlServiceProvider10.Add(typeFromHandle8, obj10 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(61, 21)));
		object light3 = staticResourceExtension44.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(61, 21)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider11);
		label2.SetBinding(Label.TextColorProperty, binding3);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout.Children.Add(label2);
		label3.SetValue(View.MarginProperty, new Thickness(4.0, 0.0, 0.0, 0.0));
		label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension9.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = label3;
		array9[1] = horizontalStackLayout;
		array9[2] = grid;
		array9[3] = grid3;
		array9[4] = liveDataChartView;
		object obj11;
		xamlServiceProvider12.Add(typeFromHandle9, obj11 = new SimpleValueTargetProvider(array9, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 21)));
		object obj12 = staticResourceExtension45.ProvideValue(xamlServiceProvider12);
		label3.SetValue(Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
		bindingExtension4.Path = "IsFloatPID";
		bindingExtension4.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.IsFloatPID, true) : default((bool, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "IsFloatPID")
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
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
		bindingExtension5.Path = "Units";
		bindingExtension5.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), (LiveDataChartModelV2 P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Units = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Units")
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
		label3.SetBinding(Label.TextProperty, typedBinding5);
		staticResourceExtension10.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 6];
		array10[0] = appThemeBindingExtension4;
		array10[1] = label3;
		array10[2] = horizontalStackLayout;
		array10[3] = grid;
		array10[4] = grid3;
		array10[5] = liveDataChartView;
		object obj13;
		xamlServiceProvider13.Add(typeFromHandle10, obj13 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 21)));
		object dark4 = staticResourceExtension46.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension11.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 6];
		array11[0] = appThemeBindingExtension4;
		array11[1] = label3;
		array11[2] = horizontalStackLayout;
		array11[3] = grid;
		array11[4] = grid3;
		array11[5] = liveDataChartView;
		object obj14;
		xamlServiceProvider14.Add(typeFromHandle11, obj14 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 21)));
		object light4 = staticResourceExtension47.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label3, Label.TextColorProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 21)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label3.SetBinding(Label.TextColorProperty, binding4);
		label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout.Children.Add(label3);
		image.SetValue(Grid.ColumnProperty, 2);
		image.SetValue(View.MarginProperty, new Thickness(4.0, 0.0, 4.0, 0.0));
		image.SetValue(VisualElement.HeightRequestProperty, 24.0);
		image.SetValue(Image.SourceProperty, ImageSource.FromFile("main_settings.png"));
		image.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		image.SetValue(VisualElement.WidthRequestProperty, 24.0);
		staticResourceExtension12.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 7];
		array12[0] = appThemeBindingExtension5;
		array12[1] = iconTintColorBehavior;
		array12[2] = image;
		array12[3] = horizontalStackLayout;
		array12[4] = grid;
		array12[5] = grid3;
		array12[6] = liveDataChartView;
		object obj15;
		xamlServiceProvider16.Add(typeFromHandle12, obj15 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 56)));
		object light5 = staticResourceExtension48.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension5.Light = light5;
		staticResourceExtension13.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 7];
		array13[0] = appThemeBindingExtension5;
		array13[1] = iconTintColorBehavior;
		array13[2] = image;
		array13[3] = horizontalStackLayout;
		array13[4] = grid;
		array13[5] = grid3;
		array13[6] = liveDataChartView;
		object obj16;
		xamlServiceProvider17.Add(typeFromHandle13, obj16 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 56)));
		object dark5 = staticResourceExtension49.ProvideValue(xamlServiceProvider17);
		appThemeBindingExtension5.Dark = dark5;
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		xamlServiceProvider18.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintColorBehavior, IconTintColorBehavior.TintColorProperty));
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 56)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider18);
		iconTintColorBehavior.SetBinding(IconTintColorBehavior.TintColorProperty, binding5);
		((ICollection<Behavior>)image.GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)iconTintColorBehavior);
		tapGestureRecognizer2.Tapped += liveDataChartView.ImageTapGestureRecognizer_Tapped;
		image.GestureRecognizers.Add(tapGestureRecognizer2);
		horizontalStackLayout.Children.Add(image);
		grid.Children.Add(horizontalStackLayout);
		grid3.Children.Add(grid);
		fastLineChart.SetValue(Grid.RowProperty, 1);
		fastLineChart.SetValue(AbsoluteLayout.LayoutBoundsProperty, new Rect(0.0, 0.0, 1.0, 1.0));
		fastLineChart.SetValue(AbsoluteLayout.LayoutFlagsProperty, AbsoluteLayoutFlags.All);
		fastLineChart.SetValue(FastLineChart.AdditionalYAxisGridLineThicknessProperty, 2.0);
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "DoubleFormat";
		bindingExtension6.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.DoubleFormat, true) : default((string, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "DoubleFormat")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisLabelFormatProperty, typedBinding6);
		fastLineChart.SetValue(FastLineChart.AdditionalYAxisLineThicknessProperty, 2.0);
		fastLineChart.SetValue(FastLineChart.AdditionalYAxisVisibilityProperty, false);
		fastLineChart.SetValue(FastLineChart.ChartLineWidthProperty, 2.0);
		bindingExtension7.Source = current;
		bindingExtension7.Path = "ChartDisplayStyle";
		bindingExtension7.Mode = BindingMode.OneWay;
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("fastChart", "clr-namespace:CarScannerMaui.Controls.FastChart");
		xmlNamespaceResolver.Add("shset", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider19.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver, typeof(LiveDataChartView).Assembly));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider19);
		fastLineChart.SetBinding(FastLineChart.ChartTypeProperty, binding6);
		bindingExtension8.Mode = BindingMode.OneWay;
		bindingExtension8.Path = "LiveDataShowTime";
		bindingExtension8.TypedBinding = new TypedBinding<LiveDataChartModelV2, int>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.LiveDataShowTime, true) : default((int, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "LiveDataShowTime")
		});
		bindingExtension8.TypedBinding.Mode = bindingExtension8.Mode;
		bindingExtension8.TypedBinding.Converter = bindingExtension8.Converter;
		bindingExtension8.TypedBinding.ConverterParameter = bindingExtension8.ConverterParameter;
		bindingExtension8.TypedBinding.StringFormat = bindingExtension8.StringFormat;
		bindingExtension8.TypedBinding.Source = bindingExtension8.Source;
		bindingExtension8.TypedBinding.UpdateSourceEventName = bindingExtension8.UpdateSourceEventName;
		bindingExtension8.TypedBinding.FallbackValue = bindingExtension8.FallbackValue;
		bindingExtension8.TypedBinding.TargetNullValue = bindingExtension8.TargetNullValue;
		BindingBase typedBinding7 = bindingExtension8.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.DisplayedTimeRangeSecondsProperty, typedBinding7);
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "IsFloatPID";
		bindingExtension9.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.IsFloatPID, true) : default((bool, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "IsFloatPID")
		});
		bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
		bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
		bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
		bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
		bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
		bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
		bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
		bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
		BindingBase typedBinding8 = bindingExtension9.TypedBinding;
		fastLineChart.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		bindingExtension10.Path = "ChartLines";
		bindingExtension10.TypedBinding = new TypedBinding<LiveDataChartModelV2, ObservableCollection<ChartLineSource>>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ChartLines, true) : default((ObservableCollection<ChartLineSource>, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ChartLines")
		});
		bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
		bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
		bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
		bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
		bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
		bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
		bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
		bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
		BindingBase typedBinding9 = bindingExtension10.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.LinesProperty, typedBinding9);
		staticResourceExtension14.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 4];
		array14[0] = appThemeBindingExtension6;
		array14[1] = fastLineChart;
		array14[2] = grid3;
		array14[3] = liveDataChartView;
		object obj17;
		xamlServiceProvider20.Add(typeFromHandle15, obj17 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 13)));
		object dark6 = staticResourceExtension50.ProvideValue(xamlServiceProvider20);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension15.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 4];
		array15[0] = appThemeBindingExtension6;
		array15[1] = fastLineChart;
		array15[2] = grid3;
		array15[3] = liveDataChartView;
		object obj18;
		xamlServiceProvider21.Add(typeFromHandle16, obj18 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 13)));
		object light6 = staticResourceExtension51.ProvideValue(xamlServiceProvider21);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		xamlServiceProvider22.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.MainYAxisGridLineColorProperty));
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 13)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider22);
		fastLineChart.SetBinding(FastLineChart.MainYAxisGridLineColorProperty, binding7);
		fastLineChart.SetValue(FastLineChart.MainYAxisGridLineThicknessProperty, 2.0);
		staticResourceExtension16.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 4];
		array16[0] = appThemeBindingExtension7;
		array16[1] = fastLineChart;
		array16[2] = grid3;
		array16[3] = liveDataChartView;
		object obj19;
		xamlServiceProvider23.Add(typeFromHandle17, obj19 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(109, 13)));
		object dark7 = staticResourceExtension52.ProvideValue(xamlServiceProvider23);
		appThemeBindingExtension7.Dark = dark7;
		staticResourceExtension17.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 4];
		array17[0] = appThemeBindingExtension7;
		array17[1] = fastLineChart;
		array17[2] = grid3;
		array17[3] = liveDataChartView;
		object obj20;
		xamlServiceProvider24.Add(typeFromHandle18, obj20 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(109, 13)));
		object light7 = staticResourceExtension53.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension7.Light = light7;
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		xamlServiceProvider25.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.MainYAxisLabelColorProperty));
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(109, 13)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider25);
		fastLineChart.SetBinding(FastLineChart.MainYAxisLabelColorProperty, binding8);
		staticResourceExtension18.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 3];
		array18[0] = fastLineChart;
		array18[1] = grid3;
		array18[2] = liveDataChartView;
		object obj21;
		xamlServiceProvider26.Add(typeFromHandle19, obj21 = new SimpleValueTargetProvider(array18, FastLineChart.MainYAxisLabelFontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(111, 13)));
		object obj22 = staticResourceExtension54.ProvideValue(xamlServiceProvider26);
		fastLineChart.SetValue(FastLineChart.MainYAxisLabelFontSizeProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? ((object)(double)obj22) : obj22);
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "DoubleFormat";
		bindingExtension11.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.DoubleFormat, true) : default((string, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "DoubleFormat")
		});
		bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
		bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
		bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
		bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
		bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
		bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
		bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
		bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
		BindingBase typedBinding10 = bindingExtension11.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.MainYAxisLabelFormatProperty, typedBinding10);
		fastLineChart.SetValue(FastLineChart.MainYAxisLineThicknessProperty, 2.0);
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "Maximum";
		bindingExtension12.TypedBinding = new TypedBinding<LiveDataChartModelV2, double>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Maximum, true) : default((double, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Maximum")
		});
		bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
		bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
		bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
		bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
		bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
		bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
		bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
		bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
		BindingBase typedBinding11 = bindingExtension12.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.MainYAxisManualMaxProperty, typedBinding11);
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "Minimum";
		bindingExtension13.TypedBinding = new TypedBinding<LiveDataChartModelV2, double>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Minimum, true) : default((double, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Minimum")
		});
		bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
		bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
		bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
		bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
		bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
		bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
		bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
		bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
		BindingBase typedBinding12 = bindingExtension13.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.MainYAxisManualMinProperty, typedBinding12);
		staticResourceExtension19.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 4];
		array19[0] = appThemeBindingExtension8;
		array19[1] = fastLineChart;
		array19[2] = grid3;
		array19[3] = liveDataChartView;
		object obj23;
		xamlServiceProvider27.Add(typeFromHandle20, obj23 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 13)));
		object dark8 = staticResourceExtension55.ProvideValue(xamlServiceProvider27);
		appThemeBindingExtension8.Dark = dark8;
		staticResourceExtension20.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 4];
		array20[0] = appThemeBindingExtension8;
		array20[1] = fastLineChart;
		array20[2] = grid3;
		array20[3] = liveDataChartView;
		object obj24;
		xamlServiceProvider28.Add(typeFromHandle21, obj24 = new SimpleValueTargetProvider(array20, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 13)));
		object light8 = staticResourceExtension56.ProvideValue(xamlServiceProvider28);
		appThemeBindingExtension8.Light = light8;
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		xamlServiceProvider29.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.XAxisGridLineColorProperty));
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 13)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider29);
		fastLineChart.SetBinding(FastLineChart.XAxisGridLineColorProperty, binding9);
		fastLineChart.SetValue(FastLineChart.XAxisGridLineThicknessProperty, 2.0);
		staticResourceExtension21.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 4];
		array21[0] = appThemeBindingExtension9;
		array21[1] = fastLineChart;
		array21[2] = grid3;
		array21[3] = liveDataChartView;
		object obj25;
		xamlServiceProvider30.Add(typeFromHandle22, obj25 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 13)));
		object dark9 = staticResourceExtension57.ProvideValue(xamlServiceProvider30);
		appThemeBindingExtension9.Dark = dark9;
		staticResourceExtension22.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 4];
		array22[0] = appThemeBindingExtension9;
		array22[1] = fastLineChart;
		array22[2] = grid3;
		array22[3] = liveDataChartView;
		object obj26;
		xamlServiceProvider31.Add(typeFromHandle23, obj26 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 13)));
		object light9 = staticResourceExtension58.ProvideValue(xamlServiceProvider31);
		appThemeBindingExtension9.Light = light9;
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		xamlServiceProvider32.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.XAxisLabelColorProperty));
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 13)));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider32);
		fastLineChart.SetBinding(FastLineChart.XAxisLabelColorProperty, binding10);
		staticResourceExtension23.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 3];
		array23[0] = fastLineChart;
		array23[1] = grid3;
		array23[2] = liveDataChartView;
		object obj27;
		xamlServiceProvider33.Add(typeFromHandle24, obj27 = new SimpleValueTargetProvider(array23, FastLineChart.XAxisLabelFontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(121, 13)));
		object obj28 = staticResourceExtension59.ProvideValue(xamlServiceProvider33);
		fastLineChart.SetValue(FastLineChart.XAxisLabelFontSizeProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? ((object)(double)obj28) : obj28);
		fastLineChart.SetValue(FastLineChart.XAxisLineThicknessProperty, 2.0);
		grid3.Children.Add(fastLineChart);
		label4.SetValue(Grid.RowProperty, 1);
		label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		staticResourceExtension24.Key = "BoolToNegativeConverter";
		bindingExtension14.Converter = boolToNegativeConverter;
		bindingExtension14.Path = "IsFloatPID";
		bindingExtension14.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.IsFloatPID, true) : default((bool, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "IsFloatPID")
		});
		bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
		bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
		bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
		bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
		bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
		bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
		bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
		bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
		BindingBase typedBinding13 = bindingExtension14.TypedBinding;
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		bindingExtension15.Path = "TextValue";
		bindingExtension15.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.TextValue, true) : default((string, bool)), (LiveDataChartModelV2 P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TextValue = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "TextValue")
		});
		bindingExtension15.TypedBinding.Mode = bindingExtension15.Mode;
		bindingExtension15.TypedBinding.Converter = bindingExtension15.Converter;
		bindingExtension15.TypedBinding.ConverterParameter = bindingExtension15.ConverterParameter;
		bindingExtension15.TypedBinding.StringFormat = bindingExtension15.StringFormat;
		bindingExtension15.TypedBinding.Source = bindingExtension15.Source;
		bindingExtension15.TypedBinding.UpdateSourceEventName = bindingExtension15.UpdateSourceEventName;
		bindingExtension15.TypedBinding.FallbackValue = bindingExtension15.FallbackValue;
		bindingExtension15.TypedBinding.TargetNullValue = bindingExtension15.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension15.TypedBinding;
		label4.SetBinding(Label.TextProperty, typedBinding14);
		label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid3.Children.Add(label4);
		button.SetValue(Grid.RowProperty, 1);
		button.SetValue(View.MarginProperty, new Thickness(12.0, 0.0, 12.0, 12.0));
		button.Clicked += liveDataChartView.actionButton_Clicked;
		referenceExtension.Name = "Root";
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 4];
		array24[0] = bindingExtension16;
		array24[1] = button;
		array24[2] = grid3;
		array24[3] = liveDataChartView;
		object obj29;
		xamlServiceProvider34.Add(typeFromHandle25, obj29 = new SimpleValueTargetProvider(array24, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider34.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj29);
		object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider34);
		bindingExtension16.Source = source;
		bindingExtension16.Path = "ActionExecuteCommand";
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("fastChart", "clr-namespace:CarScannerMaui.Controls.FastChart");
		xmlNamespaceResolver2.Add("shset", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider35.Add(typeFromHandle26, new XamlTypeResolver(xmlNamespaceResolver2, typeof(LiveDataChartView).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider35);
		button.SetBinding(Button.CommandProperty, binding11);
		button.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension17.Path = "IsAction";
		bindingExtension17.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.IsAction, true) : default((bool, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "IsAction")
		});
		bindingExtension17.TypedBinding.Mode = bindingExtension17.Mode;
		bindingExtension17.TypedBinding.Converter = bindingExtension17.Converter;
		bindingExtension17.TypedBinding.ConverterParameter = bindingExtension17.ConverterParameter;
		bindingExtension17.TypedBinding.StringFormat = bindingExtension17.StringFormat;
		bindingExtension17.TypedBinding.Source = bindingExtension17.Source;
		bindingExtension17.TypedBinding.UpdateSourceEventName = bindingExtension17.UpdateSourceEventName;
		bindingExtension17.TypedBinding.FallbackValue = bindingExtension17.FallbackValue;
		bindingExtension17.TypedBinding.TargetNullValue = bindingExtension17.TargetNullValue;
		BindingBase typedBinding15 = bindingExtension17.TypedBinding;
		button.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		translateExtension.Text = "pid_ActionExecute";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		button.SetBinding(Button.TextProperty, binding12);
		button.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid3.Children.Add(button);
		label5.SetValue(Grid.RowProperty, 1);
		label5.SetValue(View.MarginProperty, new Thickness(20.0, 0.0, 0.0, 20.0));
		label5.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension25.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 3];
		array25[0] = label5;
		array25[1] = grid3;
		array25[2] = liveDataChartView;
		object obj30;
		xamlServiceProvider36.Add(typeFromHandle27, obj30 = new SimpleValueTargetProvider(array25, Label.FontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider36.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(146, 13)));
		object obj31 = staticResourceExtension60.ProvideValue(xamlServiceProvider36);
		label5.SetValue(Label.FontSizeProperty, (obj31 == null || !typeof(BindingBase).IsAssignableFrom(obj31.GetType())) ? ((object)(double)obj31) : obj31);
		label5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension18.Path = "ShowPing";
		bindingExtension18.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), (LiveDataChartModelV2 P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowPing = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ShowPing")
		});
		bindingExtension18.TypedBinding.Mode = bindingExtension18.Mode;
		bindingExtension18.TypedBinding.Converter = bindingExtension18.Converter;
		bindingExtension18.TypedBinding.ConverterParameter = bindingExtension18.ConverterParameter;
		bindingExtension18.TypedBinding.StringFormat = bindingExtension18.StringFormat;
		bindingExtension18.TypedBinding.Source = bindingExtension18.Source;
		bindingExtension18.TypedBinding.UpdateSourceEventName = bindingExtension18.UpdateSourceEventName;
		bindingExtension18.TypedBinding.FallbackValue = bindingExtension18.FallbackValue;
		bindingExtension18.TypedBinding.TargetNullValue = bindingExtension18.TargetNullValue;
		BindingBase typedBinding16 = bindingExtension18.TypedBinding;
		label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding16);
		bindingExtension19.StringFormat = "Ping: {0} ms";
		bindingExtension19.Path = "Ping";
		bindingExtension19.TypedBinding = new TypedBinding<LiveDataChartModelV2, long>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Ping, true) : default((long, bool)), (LiveDataChartModelV2 P_0, long P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Ping = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Ping")
		});
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding17 = bindingExtension19.TypedBinding;
		label5.SetBinding(Label.TextProperty, typedBinding17);
		staticResourceExtension26.Key = "DarkError";
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 4];
		array26[0] = appThemeBindingExtension10;
		array26[1] = label5;
		array26[2] = grid3;
		array26[3] = liveDataChartView;
		object obj32;
		xamlServiceProvider37.Add(typeFromHandle28, obj32 = new SimpleValueTargetProvider(array26, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider37.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
		object dark10 = staticResourceExtension61.ProvideValue(xamlServiceProvider37);
		appThemeBindingExtension10.Dark = dark10;
		staticResourceExtension27.Key = "LightError";
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 4];
		array27[0] = appThemeBindingExtension10;
		array27[1] = label5;
		array27[2] = grid3;
		array27[3] = liveDataChartView;
		object obj33;
		xamlServiceProvider38.Add(typeFromHandle29, obj33 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider38.Add(typeof(IReferenceProvider), obj33);
		xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj33);
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
		object light10 = staticResourceExtension62.ProvideValue(xamlServiceProvider38);
		appThemeBindingExtension10.Light = light10;
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		xamlServiceProvider39.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label5, Label.TextColorProperty));
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider39);
		label5.SetBinding(Label.TextColorProperty, binding13);
		label5.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		grid3.Children.Add(label5);
		grid2.SetValue(Grid.RowProperty, 2);
		grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		label6.SetValue(Grid.ColumnProperty, 0);
		label6.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		label6.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension28.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 4];
		array28[0] = label6;
		array28[1] = grid2;
		array28[2] = grid3;
		array28[3] = liveDataChartView;
		object obj34;
		xamlServiceProvider40.Add(typeFromHandle30, obj34 = new SimpleValueTargetProvider(array28, Label.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider40.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider40.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(161, 17)));
		object obj35 = staticResourceExtension63.ProvideValue(xamlServiceProvider40);
		label6.SetValue(Label.FontSizeProperty, (obj35 == null || !typeof(BindingBase).IsAssignableFrom(obj35.GetType())) ? ((object)(double)obj35) : obj35);
		label6.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension20.Path = "ShowMinMax";
		bindingExtension20.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ShowMinMax, true) : default((bool, bool)), (LiveDataChartModelV2 P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMax = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ShowMinMax")
		});
		bindingExtension20.TypedBinding.Mode = bindingExtension20.Mode;
		bindingExtension20.TypedBinding.Converter = bindingExtension20.Converter;
		bindingExtension20.TypedBinding.ConverterParameter = bindingExtension20.ConverterParameter;
		bindingExtension20.TypedBinding.StringFormat = bindingExtension20.StringFormat;
		bindingExtension20.TypedBinding.Source = bindingExtension20.Source;
		bindingExtension20.TypedBinding.UpdateSourceEventName = bindingExtension20.UpdateSourceEventName;
		bindingExtension20.TypedBinding.FallbackValue = bindingExtension20.FallbackValue;
		bindingExtension20.TypedBinding.TargetNullValue = bindingExtension20.TargetNullValue;
		BindingBase typedBinding18 = bindingExtension20.TypedBinding;
		label6.SetBinding(VisualElement.IsVisibleProperty, typedBinding18);
		bindingExtension21.StringFormat = "Min: {0:F2}";
		bindingExtension21.Path = "Minimum";
		bindingExtension21.TypedBinding = new TypedBinding<LiveDataChartModelV2, double>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Minimum, true) : default((double, bool)), (LiveDataChartModelV2 P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Minimum = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Minimum")
		});
		bindingExtension21.TypedBinding.Mode = bindingExtension21.Mode;
		bindingExtension21.TypedBinding.Converter = bindingExtension21.Converter;
		bindingExtension21.TypedBinding.ConverterParameter = bindingExtension21.ConverterParameter;
		bindingExtension21.TypedBinding.StringFormat = bindingExtension21.StringFormat;
		bindingExtension21.TypedBinding.Source = bindingExtension21.Source;
		bindingExtension21.TypedBinding.UpdateSourceEventName = bindingExtension21.UpdateSourceEventName;
		bindingExtension21.TypedBinding.FallbackValue = bindingExtension21.FallbackValue;
		bindingExtension21.TypedBinding.TargetNullValue = bindingExtension21.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension21.TypedBinding;
		label6.SetBinding(Label.TextProperty, typedBinding19);
		staticResourceExtension29.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 5];
		array29[0] = appThemeBindingExtension11;
		array29[1] = label6;
		array29[2] = grid2;
		array29[3] = grid3;
		array29[4] = liveDataChartView;
		object obj36;
		xamlServiceProvider41.Add(typeFromHandle31, obj36 = new SimpleValueTargetProvider(array29, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider41.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider41.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider41.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(165, 17)));
		object dark11 = staticResourceExtension64.ProvideValue(xamlServiceProvider41);
		appThemeBindingExtension11.Dark = dark11;
		staticResourceExtension30.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 5];
		array30[0] = appThemeBindingExtension11;
		array30[1] = label6;
		array30[2] = grid2;
		array30[3] = grid3;
		array30[4] = liveDataChartView;
		object obj37;
		xamlServiceProvider42.Add(typeFromHandle32, obj37 = new SimpleValueTargetProvider(array30, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider42.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider42.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(165, 17)));
		object light11 = staticResourceExtension65.ProvideValue(xamlServiceProvider42);
		appThemeBindingExtension11.Light = light11;
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		xamlServiceProvider43.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label6, Label.TextColorProperty));
		xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(165, 17)));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider43);
		label6.SetBinding(Label.TextColorProperty, binding14);
		grid2.Children.Add(label6);
		label7.SetValue(Grid.ColumnProperty, 1);
		label7.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		label7.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension31.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array31 = new object[0 + 4];
		array31[0] = label7;
		array31[1] = grid2;
		array31[2] = grid3;
		array31[3] = liveDataChartView;
		object obj38;
		xamlServiceProvider44.Add(typeFromHandle33, obj38 = new SimpleValueTargetProvider(array31, Label.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider44.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider44.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(171, 17)));
		object obj39 = staticResourceExtension66.ProvideValue(xamlServiceProvider44);
		label7.SetValue(Label.FontSizeProperty, (obj39 == null || !typeof(BindingBase).IsAssignableFrom(obj39.GetType())) ? ((object)(double)obj39) : obj39);
		label7.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension22.Path = "ShowAvg";
		bindingExtension22.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ShowAvg, true) : default((bool, bool)), (LiveDataChartModelV2 P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowAvg = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ShowAvg")
		});
		bindingExtension22.TypedBinding.Mode = bindingExtension22.Mode;
		bindingExtension22.TypedBinding.Converter = bindingExtension22.Converter;
		bindingExtension22.TypedBinding.ConverterParameter = bindingExtension22.ConverterParameter;
		bindingExtension22.TypedBinding.StringFormat = bindingExtension22.StringFormat;
		bindingExtension22.TypedBinding.Source = bindingExtension22.Source;
		bindingExtension22.TypedBinding.UpdateSourceEventName = bindingExtension22.UpdateSourceEventName;
		bindingExtension22.TypedBinding.FallbackValue = bindingExtension22.FallbackValue;
		bindingExtension22.TypedBinding.TargetNullValue = bindingExtension22.TargetNullValue;
		BindingBase typedBinding20 = bindingExtension22.TypedBinding;
		label7.SetBinding(VisualElement.IsVisibleProperty, typedBinding20);
		bindingExtension23.StringFormat = "Avg: {0:F2}";
		bindingExtension23.Path = "Average";
		bindingExtension23.TypedBinding = new TypedBinding<LiveDataChartModelV2, double>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Average, true) : default((double, bool)), (LiveDataChartModelV2 P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Average = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Average")
		});
		bindingExtension23.TypedBinding.Mode = bindingExtension23.Mode;
		bindingExtension23.TypedBinding.Converter = bindingExtension23.Converter;
		bindingExtension23.TypedBinding.ConverterParameter = bindingExtension23.ConverterParameter;
		bindingExtension23.TypedBinding.StringFormat = bindingExtension23.StringFormat;
		bindingExtension23.TypedBinding.Source = bindingExtension23.Source;
		bindingExtension23.TypedBinding.UpdateSourceEventName = bindingExtension23.UpdateSourceEventName;
		bindingExtension23.TypedBinding.FallbackValue = bindingExtension23.FallbackValue;
		bindingExtension23.TypedBinding.TargetNullValue = bindingExtension23.TargetNullValue;
		BindingBase typedBinding21 = bindingExtension23.TypedBinding;
		label7.SetBinding(Label.TextProperty, typedBinding21);
		staticResourceExtension32.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension67 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array32 = new object[0 + 5];
		array32[0] = appThemeBindingExtension12;
		array32[1] = label7;
		array32[2] = grid2;
		array32[3] = grid3;
		array32[4] = liveDataChartView;
		object obj40;
		xamlServiceProvider45.Add(typeFromHandle34, obj40 = new SimpleValueTargetProvider(array32, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider45.Add(typeof(IReferenceProvider), obj40);
		xamlServiceProvider45.Add(typeof(IRootObjectProvider), obj40);
		xamlServiceProvider45.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 17)));
		object dark12 = staticResourceExtension67.ProvideValue(xamlServiceProvider45);
		appThemeBindingExtension12.Dark = dark12;
		staticResourceExtension33.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension68 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IProvideValueTarget);
		object[] array33 = new object[0 + 5];
		array33[0] = appThemeBindingExtension12;
		array33[1] = label7;
		array33[2] = grid2;
		array33[3] = grid3;
		array33[4] = liveDataChartView;
		object obj41;
		xamlServiceProvider46.Add(typeFromHandle35, obj41 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider46.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider46.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider46.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 17)));
		object light12 = staticResourceExtension68.ProvideValue(xamlServiceProvider46);
		appThemeBindingExtension12.Light = light12;
		XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
		xamlServiceProvider47.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label7, Label.TextColorProperty));
		xamlServiceProvider47.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 17)));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider47);
		label7.SetBinding(Label.TextColorProperty, binding15);
		grid2.Children.Add(label7);
		label8.SetValue(Grid.ColumnProperty, 2);
		label8.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		label8.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension34.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension69 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IProvideValueTarget);
		object[] array34 = new object[0 + 4];
		array34[0] = label8;
		array34[1] = grid2;
		array34[2] = grid3;
		array34[3] = liveDataChartView;
		object obj42;
		xamlServiceProvider48.Add(typeFromHandle36, obj42 = new SimpleValueTargetProvider(array34, Label.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider48.Add(typeof(IReferenceProvider), obj42);
		xamlServiceProvider48.Add(typeof(IRootObjectProvider), obj42);
		xamlServiceProvider48.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(181, 17)));
		object obj43 = staticResourceExtension69.ProvideValue(xamlServiceProvider48);
		label8.SetValue(Label.FontSizeProperty, (obj43 == null || !typeof(BindingBase).IsAssignableFrom(obj43.GetType())) ? ((object)(double)obj43) : obj43);
		label8.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension24.Path = "ShowMinMax";
		bindingExtension24.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ShowMinMax, true) : default((bool, bool)), (LiveDataChartModelV2 P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMax = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ShowMinMax")
		});
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding22 = bindingExtension24.TypedBinding;
		label8.SetBinding(VisualElement.IsVisibleProperty, typedBinding22);
		bindingExtension25.StringFormat = "Max: {0:F2}";
		bindingExtension25.Path = "Maximum";
		bindingExtension25.TypedBinding = new TypedBinding<LiveDataChartModelV2, double>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Maximum, true) : default((double, bool)), (LiveDataChartModelV2 P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Maximum = P_1;
			}
		}, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
		{
			new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Maximum")
		});
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding23 = bindingExtension25.TypedBinding;
		label8.SetBinding(Label.TextProperty, typedBinding23);
		staticResourceExtension35.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension70 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IProvideValueTarget);
		object[] array35 = new object[0 + 5];
		array35[0] = appThemeBindingExtension13;
		array35[1] = label8;
		array35[2] = grid2;
		array35[3] = grid3;
		array35[4] = liveDataChartView;
		object obj44;
		xamlServiceProvider49.Add(typeFromHandle37, obj44 = new SimpleValueTargetProvider(array35, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider49.Add(typeof(IReferenceProvider), obj44);
		xamlServiceProvider49.Add(typeof(IRootObjectProvider), obj44);
		xamlServiceProvider49.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 17)));
		object dark13 = staticResourceExtension70.ProvideValue(xamlServiceProvider49);
		appThemeBindingExtension13.Dark = dark13;
		staticResourceExtension36.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension71 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider50 = new XamlServiceProvider();
		Type? typeFromHandle38 = typeof(IProvideValueTarget);
		object[] array36 = new object[0 + 5];
		array36[0] = appThemeBindingExtension13;
		array36[1] = label8;
		array36[2] = grid2;
		array36[3] = grid3;
		array36[4] = liveDataChartView;
		object obj45;
		xamlServiceProvider50.Add(typeFromHandle38, obj45 = new SimpleValueTargetProvider(array36, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, liveDataChartView));
		xamlServiceProvider50.Add(typeof(IReferenceProvider), obj45);
		xamlServiceProvider50.Add(typeof(IRootObjectProvider), obj45);
		xamlServiceProvider50.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 17)));
		object light13 = staticResourceExtension71.ProvideValue(xamlServiceProvider50);
		appThemeBindingExtension13.Light = light13;
		XamlServiceProvider xamlServiceProvider51 = new XamlServiceProvider();
		xamlServiceProvider51.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label8, Label.TextColorProperty));
		xamlServiceProvider51.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 17)));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider51);
		label8.SetBinding(Label.TextColorProperty, binding16);
		grid2.Children.Add(label8);
		grid3.Children.Add(grid2);
		liveDataChartView.SetValue(ContentView.ContentProperty, grid3);
	}
}
