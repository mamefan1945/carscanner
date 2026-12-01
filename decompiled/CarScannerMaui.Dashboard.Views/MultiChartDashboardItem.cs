using System;
using System.CodeDom.Compiler;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.ViewModels;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Converters;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.Views;

[XamlFilePath("Dashboard\\Views\\MultiChartDashboardItem.xaml")]
public class MultiChartDashboardItem : ContentView
{
	public MultiChartDashboardItem()
	{
		InitializeComponent();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		DashboardTitlePositionsTopOrInsideToTrueConverter value = new DashboardTitlePositionsTopOrInsideToTrueConverter();
		EnumValueToTrueConverter enumValueToTrueConverter = new EnumValueToTrueConverter();
		BindingExtension bindingExtension = new BindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		Label label = new Label();
		BindingExtension bindingExtension9 = new BindingExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		Label label2 = new Label();
		BindingExtension bindingExtension14 = new BindingExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		Label label3 = new Label();
		BindingExtension bindingExtension19 = new BindingExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		Label label4 = new Label();
		Grid grid = new Grid();
		BindingExtension bindingExtension24 = new BindingExtension();
		BarChart barChart = new BarChart();
		BindingExtension bindingExtension25 = new BindingExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		Label label5 = new Label();
		BindingExtension bindingExtension30 = new BindingExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		BindingExtension bindingExtension36 = new BindingExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		Label label6 = new Label();
		Grid grid2 = new Grid();
		MultiChartDashboardItem multiChartDashboardItem;
		NameScope value2 = (NameScope)(NameScope.GetNameScope(multiChartDashboardItem = this) ?? new NameScope());
		NameScope.SetNameScope(multiChartDashboardItem, value2);
		grid2.transientNamescope = value2;
		label.transientNamescope = value2;
		grid.transientNamescope = value2;
		label2.transientNamescope = value2;
		label3.transientNamescope = value2;
		label4.transientNamescope = value2;
		barChart.transientNamescope = value2;
		label5.transientNamescope = value2;
		label6.transientNamescope = value2;
		multiChartDashboardItem.SetValue(ContentView.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		multiChartDashboardItem.Resources.Add("DashboardTitlePositionsTopOrInsideToTrueConverter", value);
		multiChartDashboardItem.Resources.Add("EnumValueToTrueConverter", enumValueToTrueConverter);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		grid2.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		label.SetValue(Grid.RowProperty, 0);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "TitleFontAttributes";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontAttributes")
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
		label.SetBinding(Label.FontAttributesProperty, typedBinding);
		bindingExtension2.Mode = BindingMode.OneTime;
		bindingExtension2.Path = "FontAutoScalingDashboard";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
		bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
		bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
		bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
		bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
		bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
		bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
		bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
		BindingBase typedBinding2 = bindingExtension2.TypedBinding;
		label.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding2);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "TitleFontFamily";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontFamily")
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
		label.SetBinding(Label.FontFamilyProperty, typedBinding3);
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "TitleFontSize";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontSize")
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
		label.SetBinding(Label.FontSizeProperty, typedBinding4);
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "IsTitleVisibleOnTopOrInside";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsTitleVisibleOnTopOrInside, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsTitleVisibleOnTopOrInside")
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
		label.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		label.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "TitleMaxLines";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleMaxLines, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleMaxLines")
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
		label.SetBinding(Label.MaxLinesProperty, typedBinding6);
		bindingExtension7.Path = "Title";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Title")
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
		label.SetBinding(Label.TextProperty, typedBinding7);
		bindingExtension8.Path = "TitleTextColor";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleTextColor")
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
		label.SetBinding(Label.TextColorProperty, typedBinding8);
		grid2.Children.Add(label);
		grid.SetValue(Grid.RowProperty, 1);
		grid.SetValue(View.MarginProperty, new Thickness(0.0));
		grid.SetValue(VisualElement.InputTransparentProperty, true);
		grid.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension9.Mode = BindingMode.OneTime;
		bindingExtension9.Path = "FontAutoScalingDashboard";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
		bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
		bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
		bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
		bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
		bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
		bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
		bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
		BindingBase typedBinding9 = bindingExtension9.TypedBinding;
		label2.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding9);
		bindingExtension10.Path = "MinMaxAvgFontSize";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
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
		label2.SetBinding(Label.FontSizeProperty, typedBinding10);
		label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension11.Path = "ShowAvg";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowAvg, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowAvg = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowAvg")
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
		label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		label2.SetValue(Label.MaxLinesProperty, 1);
		bindingExtension12.Path = "AvgText";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.AvgText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "AvgText")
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
		label2.SetBinding(Label.TextProperty, typedBinding12);
		bindingExtension13.Path = "MinMaxAvgColor";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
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
		label2.SetBinding(Label.TextColorProperty, typedBinding13);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label2);
		label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension14.Mode = BindingMode.OneTime;
		bindingExtension14.Path = "FontAutoScalingDashboard";
		bindingExtension14.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
		bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
		bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
		bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
		bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
		bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
		bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
		bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension14.TypedBinding;
		label3.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding14);
		bindingExtension15.Path = "MinMaxAvgFontSize";
		bindingExtension15.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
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
		label3.SetBinding(Label.FontSizeProperty, typedBinding15);
		label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension16.Path = "ShowMinMax";
		bindingExtension16.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMinMax, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMax = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMinMax")
		});
		bindingExtension16.TypedBinding.Mode = bindingExtension16.Mode;
		bindingExtension16.TypedBinding.Converter = bindingExtension16.Converter;
		bindingExtension16.TypedBinding.ConverterParameter = bindingExtension16.ConverterParameter;
		bindingExtension16.TypedBinding.StringFormat = bindingExtension16.StringFormat;
		bindingExtension16.TypedBinding.Source = bindingExtension16.Source;
		bindingExtension16.TypedBinding.UpdateSourceEventName = bindingExtension16.UpdateSourceEventName;
		bindingExtension16.TypedBinding.FallbackValue = bindingExtension16.FallbackValue;
		bindingExtension16.TypedBinding.TargetNullValue = bindingExtension16.TargetNullValue;
		BindingBase typedBinding16 = bindingExtension16.TypedBinding;
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding16);
		label3.SetValue(Label.MaxLinesProperty, 1);
		bindingExtension17.Path = "MaxText";
		bindingExtension17.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MaxText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MaxText")
		});
		bindingExtension17.TypedBinding.Mode = bindingExtension17.Mode;
		bindingExtension17.TypedBinding.Converter = bindingExtension17.Converter;
		bindingExtension17.TypedBinding.ConverterParameter = bindingExtension17.ConverterParameter;
		bindingExtension17.TypedBinding.StringFormat = bindingExtension17.StringFormat;
		bindingExtension17.TypedBinding.Source = bindingExtension17.Source;
		bindingExtension17.TypedBinding.UpdateSourceEventName = bindingExtension17.UpdateSourceEventName;
		bindingExtension17.TypedBinding.FallbackValue = bindingExtension17.FallbackValue;
		bindingExtension17.TypedBinding.TargetNullValue = bindingExtension17.TargetNullValue;
		BindingBase typedBinding17 = bindingExtension17.TypedBinding;
		label3.SetBinding(Label.TextProperty, typedBinding17);
		bindingExtension18.Path = "MinMaxAvgColor";
		bindingExtension18.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension18.TypedBinding.Mode = bindingExtension18.Mode;
		bindingExtension18.TypedBinding.Converter = bindingExtension18.Converter;
		bindingExtension18.TypedBinding.ConverterParameter = bindingExtension18.ConverterParameter;
		bindingExtension18.TypedBinding.StringFormat = bindingExtension18.StringFormat;
		bindingExtension18.TypedBinding.Source = bindingExtension18.Source;
		bindingExtension18.TypedBinding.UpdateSourceEventName = bindingExtension18.UpdateSourceEventName;
		bindingExtension18.TypedBinding.FallbackValue = bindingExtension18.FallbackValue;
		bindingExtension18.TypedBinding.TargetNullValue = bindingExtension18.TargetNullValue;
		BindingBase typedBinding18 = bindingExtension18.TypedBinding;
		label3.SetBinding(Label.TextColorProperty, typedBinding18);
		label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label3);
		label4.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension19.Mode = BindingMode.OneTime;
		bindingExtension19.Path = "FontAutoScalingDashboard";
		bindingExtension19.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension19.TypedBinding;
		label4.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding19);
		bindingExtension20.Path = "MinMaxAvgFontSize";
		bindingExtension20.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension20.TypedBinding.Mode = bindingExtension20.Mode;
		bindingExtension20.TypedBinding.Converter = bindingExtension20.Converter;
		bindingExtension20.TypedBinding.ConverterParameter = bindingExtension20.ConverterParameter;
		bindingExtension20.TypedBinding.StringFormat = bindingExtension20.StringFormat;
		bindingExtension20.TypedBinding.Source = bindingExtension20.Source;
		bindingExtension20.TypedBinding.UpdateSourceEventName = bindingExtension20.UpdateSourceEventName;
		bindingExtension20.TypedBinding.FallbackValue = bindingExtension20.FallbackValue;
		bindingExtension20.TypedBinding.TargetNullValue = bindingExtension20.TargetNullValue;
		BindingBase typedBinding20 = bindingExtension20.TypedBinding;
		label4.SetBinding(Label.FontSizeProperty, typedBinding20);
		label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension21.Path = "ShowMinMax";
		bindingExtension21.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMinMax, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMax = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMinMax")
		});
		bindingExtension21.TypedBinding.Mode = bindingExtension21.Mode;
		bindingExtension21.TypedBinding.Converter = bindingExtension21.Converter;
		bindingExtension21.TypedBinding.ConverterParameter = bindingExtension21.ConverterParameter;
		bindingExtension21.TypedBinding.StringFormat = bindingExtension21.StringFormat;
		bindingExtension21.TypedBinding.Source = bindingExtension21.Source;
		bindingExtension21.TypedBinding.UpdateSourceEventName = bindingExtension21.UpdateSourceEventName;
		bindingExtension21.TypedBinding.FallbackValue = bindingExtension21.FallbackValue;
		bindingExtension21.TypedBinding.TargetNullValue = bindingExtension21.TargetNullValue;
		BindingBase typedBinding21 = bindingExtension21.TypedBinding;
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding21);
		label4.SetValue(Label.MaxLinesProperty, 1);
		bindingExtension22.Path = "MinText";
		bindingExtension22.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinText")
		});
		bindingExtension22.TypedBinding.Mode = bindingExtension22.Mode;
		bindingExtension22.TypedBinding.Converter = bindingExtension22.Converter;
		bindingExtension22.TypedBinding.ConverterParameter = bindingExtension22.ConverterParameter;
		bindingExtension22.TypedBinding.StringFormat = bindingExtension22.StringFormat;
		bindingExtension22.TypedBinding.Source = bindingExtension22.Source;
		bindingExtension22.TypedBinding.UpdateSourceEventName = bindingExtension22.UpdateSourceEventName;
		bindingExtension22.TypedBinding.FallbackValue = bindingExtension22.FallbackValue;
		bindingExtension22.TypedBinding.TargetNullValue = bindingExtension22.TargetNullValue;
		BindingBase typedBinding22 = bindingExtension22.TypedBinding;
		label4.SetBinding(Label.TextProperty, typedBinding22);
		bindingExtension23.Path = "MinMaxAvgColor";
		bindingExtension23.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension23.TypedBinding.Mode = bindingExtension23.Mode;
		bindingExtension23.TypedBinding.Converter = bindingExtension23.Converter;
		bindingExtension23.TypedBinding.ConverterParameter = bindingExtension23.ConverterParameter;
		bindingExtension23.TypedBinding.StringFormat = bindingExtension23.StringFormat;
		bindingExtension23.TypedBinding.Source = bindingExtension23.Source;
		bindingExtension23.TypedBinding.UpdateSourceEventName = bindingExtension23.UpdateSourceEventName;
		bindingExtension23.TypedBinding.FallbackValue = bindingExtension23.FallbackValue;
		bindingExtension23.TypedBinding.TargetNullValue = bindingExtension23.TargetNullValue;
		BindingBase typedBinding23 = bindingExtension23.TypedBinding;
		label4.SetBinding(Label.TextColorProperty, typedBinding23);
		label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label4);
		grid2.Children.Add(grid);
		barChart.SetValue(Grid.RowProperty, 2);
		bindingExtension24.TypedBinding = new TypedBinding<DashboardItemViewModel, DashboardItemViewModel>((DashboardItemViewModel P_0) => (P_0, true), null, null);
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding24 = bindingExtension24.TypedBinding;
		barChart.SetBinding(BarChart.ViewModelProperty, typedBinding24);
		grid2.Children.Add(barChart);
		label5.SetValue(Grid.RowProperty, 2);
		bindingExtension25.Mode = BindingMode.OneTime;
		bindingExtension25.Path = "FontAutoScalingDashboard";
		bindingExtension25.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding25 = bindingExtension25.TypedBinding;
		label5.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding25);
		bindingExtension26.Mode = BindingMode.OneWay;
		bindingExtension26.Path = "MinMaxAvgFontSize";
		bindingExtension26.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension26.TypedBinding.Mode = bindingExtension26.Mode;
		bindingExtension26.TypedBinding.Converter = bindingExtension26.Converter;
		bindingExtension26.TypedBinding.ConverterParameter = bindingExtension26.ConverterParameter;
		bindingExtension26.TypedBinding.StringFormat = bindingExtension26.StringFormat;
		bindingExtension26.TypedBinding.Source = bindingExtension26.Source;
		bindingExtension26.TypedBinding.UpdateSourceEventName = bindingExtension26.UpdateSourceEventName;
		bindingExtension26.TypedBinding.FallbackValue = bindingExtension26.FallbackValue;
		bindingExtension26.TypedBinding.TargetNullValue = bindingExtension26.TargetNullValue;
		BindingBase typedBinding26 = bindingExtension26.TypedBinding;
		label5.SetBinding(Label.FontSizeProperty, typedBinding26);
		label5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension27.Mode = BindingMode.OneWay;
		bindingExtension27.Path = "ShowPing";
		bindingExtension27.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowPing")
		});
		bindingExtension27.TypedBinding.Mode = bindingExtension27.Mode;
		bindingExtension27.TypedBinding.Converter = bindingExtension27.Converter;
		bindingExtension27.TypedBinding.ConverterParameter = bindingExtension27.ConverterParameter;
		bindingExtension27.TypedBinding.StringFormat = bindingExtension27.StringFormat;
		bindingExtension27.TypedBinding.Source = bindingExtension27.Source;
		bindingExtension27.TypedBinding.UpdateSourceEventName = bindingExtension27.UpdateSourceEventName;
		bindingExtension27.TypedBinding.FallbackValue = bindingExtension27.FallbackValue;
		bindingExtension27.TypedBinding.TargetNullValue = bindingExtension27.TargetNullValue;
		BindingBase typedBinding27 = bindingExtension27.TypedBinding;
		label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding27);
		bindingExtension28.StringFormat = "Ping: {0} ms";
		bindingExtension28.Mode = BindingMode.OneWay;
		bindingExtension28.Path = "FirstLiveDataModel.Ping";
		bindingExtension28.TypedBinding = new TypedBinding<DashboardItemViewModel, long>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataBaseModel)obj).Ping, true);
				}
			}
			return ((long, bool))default;
		}, null, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "Ping")
		});
		bindingExtension28.TypedBinding.Mode = bindingExtension28.Mode;
		bindingExtension28.TypedBinding.Converter = bindingExtension28.Converter;
		bindingExtension28.TypedBinding.ConverterParameter = bindingExtension28.ConverterParameter;
		bindingExtension28.TypedBinding.StringFormat = bindingExtension28.StringFormat;
		bindingExtension28.TypedBinding.Source = bindingExtension28.Source;
		bindingExtension28.TypedBinding.UpdateSourceEventName = bindingExtension28.UpdateSourceEventName;
		bindingExtension28.TypedBinding.FallbackValue = bindingExtension28.FallbackValue;
		bindingExtension28.TypedBinding.TargetNullValue = bindingExtension28.TargetNullValue;
		BindingBase typedBinding28 = bindingExtension28.TypedBinding;
		label5.SetBinding(Label.TextProperty, typedBinding28);
		bindingExtension29.Mode = BindingMode.OneWay;
		bindingExtension29.Path = "MinMaxAvgColor";
		bindingExtension29.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension29.TypedBinding.Mode = bindingExtension29.Mode;
		bindingExtension29.TypedBinding.Converter = bindingExtension29.Converter;
		bindingExtension29.TypedBinding.ConverterParameter = bindingExtension29.ConverterParameter;
		bindingExtension29.TypedBinding.StringFormat = bindingExtension29.StringFormat;
		bindingExtension29.TypedBinding.Source = bindingExtension29.Source;
		bindingExtension29.TypedBinding.UpdateSourceEventName = bindingExtension29.UpdateSourceEventName;
		bindingExtension29.TypedBinding.FallbackValue = bindingExtension29.FallbackValue;
		bindingExtension29.TypedBinding.TargetNullValue = bindingExtension29.TargetNullValue;
		BindingBase typedBinding29 = bindingExtension29.TypedBinding;
		label5.SetBinding(Label.TextColorProperty, typedBinding29);
		label5.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		grid2.Children.Add(label5);
		label6.SetValue(Grid.RowProperty, 3);
		bindingExtension30.Mode = BindingMode.OneWay;
		bindingExtension30.Path = "TitleFontAttributes";
		bindingExtension30.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontAttributes")
		});
		bindingExtension30.TypedBinding.Mode = bindingExtension30.Mode;
		bindingExtension30.TypedBinding.Converter = bindingExtension30.Converter;
		bindingExtension30.TypedBinding.ConverterParameter = bindingExtension30.ConverterParameter;
		bindingExtension30.TypedBinding.StringFormat = bindingExtension30.StringFormat;
		bindingExtension30.TypedBinding.Source = bindingExtension30.Source;
		bindingExtension30.TypedBinding.UpdateSourceEventName = bindingExtension30.UpdateSourceEventName;
		bindingExtension30.TypedBinding.FallbackValue = bindingExtension30.FallbackValue;
		bindingExtension30.TypedBinding.TargetNullValue = bindingExtension30.TargetNullValue;
		BindingBase typedBinding30 = bindingExtension30.TypedBinding;
		label6.SetBinding(Label.FontAttributesProperty, typedBinding30);
		bindingExtension31.Mode = BindingMode.OneTime;
		bindingExtension31.Path = "FontAutoScalingDashboard";
		bindingExtension31.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension31.TypedBinding.Mode = bindingExtension31.Mode;
		bindingExtension31.TypedBinding.Converter = bindingExtension31.Converter;
		bindingExtension31.TypedBinding.ConverterParameter = bindingExtension31.ConverterParameter;
		bindingExtension31.TypedBinding.StringFormat = bindingExtension31.StringFormat;
		bindingExtension31.TypedBinding.Source = bindingExtension31.Source;
		bindingExtension31.TypedBinding.UpdateSourceEventName = bindingExtension31.UpdateSourceEventName;
		bindingExtension31.TypedBinding.FallbackValue = bindingExtension31.FallbackValue;
		bindingExtension31.TypedBinding.TargetNullValue = bindingExtension31.TargetNullValue;
		BindingBase typedBinding31 = bindingExtension31.TypedBinding;
		label6.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding31);
		bindingExtension32.Mode = BindingMode.OneWay;
		bindingExtension32.Path = "TitleFontFamily";
		bindingExtension32.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontFamily")
		});
		bindingExtension32.TypedBinding.Mode = bindingExtension32.Mode;
		bindingExtension32.TypedBinding.Converter = bindingExtension32.Converter;
		bindingExtension32.TypedBinding.ConverterParameter = bindingExtension32.ConverterParameter;
		bindingExtension32.TypedBinding.StringFormat = bindingExtension32.StringFormat;
		bindingExtension32.TypedBinding.Source = bindingExtension32.Source;
		bindingExtension32.TypedBinding.UpdateSourceEventName = bindingExtension32.UpdateSourceEventName;
		bindingExtension32.TypedBinding.FallbackValue = bindingExtension32.FallbackValue;
		bindingExtension32.TypedBinding.TargetNullValue = bindingExtension32.TargetNullValue;
		BindingBase typedBinding32 = bindingExtension32.TypedBinding;
		label6.SetBinding(Label.FontFamilyProperty, typedBinding32);
		bindingExtension33.Path = "TitleFontSize";
		bindingExtension33.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontSize")
		});
		bindingExtension33.TypedBinding.Mode = bindingExtension33.Mode;
		bindingExtension33.TypedBinding.Converter = bindingExtension33.Converter;
		bindingExtension33.TypedBinding.ConverterParameter = bindingExtension33.ConverterParameter;
		bindingExtension33.TypedBinding.StringFormat = bindingExtension33.StringFormat;
		bindingExtension33.TypedBinding.Source = bindingExtension33.Source;
		bindingExtension33.TypedBinding.UpdateSourceEventName = bindingExtension33.UpdateSourceEventName;
		bindingExtension33.TypedBinding.FallbackValue = bindingExtension33.FallbackValue;
		bindingExtension33.TypedBinding.TargetNullValue = bindingExtension33.TargetNullValue;
		BindingBase typedBinding33 = bindingExtension33.TypedBinding;
		label6.SetBinding(Label.FontSizeProperty, typedBinding33);
		staticResourceExtension.Key = "EnumValueToTrueConverter";
		bindingExtension34.Converter = enumValueToTrueConverter;
		bindingExtension34.ConverterParameter = "2";
		bindingExtension34.Path = "DashboardItemTitlePosition";
		bindingExtension34.TypedBinding = new TypedBinding<DashboardItemViewModel, DashboardItemTitlePositions>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.DashboardItemTitlePosition, true) : default((DashboardItemTitlePositions, bool)), (DashboardItemViewModel P_0, DashboardItemTitlePositions P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardItemTitlePosition = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "DashboardItemTitlePosition")
		});
		bindingExtension34.TypedBinding.Mode = bindingExtension34.Mode;
		bindingExtension34.TypedBinding.Converter = bindingExtension34.Converter;
		bindingExtension34.TypedBinding.ConverterParameter = bindingExtension34.ConverterParameter;
		bindingExtension34.TypedBinding.StringFormat = bindingExtension34.StringFormat;
		bindingExtension34.TypedBinding.Source = bindingExtension34.Source;
		bindingExtension34.TypedBinding.UpdateSourceEventName = bindingExtension34.UpdateSourceEventName;
		bindingExtension34.TypedBinding.FallbackValue = bindingExtension34.FallbackValue;
		bindingExtension34.TypedBinding.TargetNullValue = bindingExtension34.TargetNullValue;
		BindingBase typedBinding34 = bindingExtension34.TypedBinding;
		label6.SetBinding(VisualElement.IsVisibleProperty, typedBinding34);
		label6.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		bindingExtension35.Mode = BindingMode.OneWay;
		bindingExtension35.Path = "TitleMaxLines";
		bindingExtension35.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleMaxLines, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleMaxLines")
		});
		bindingExtension35.TypedBinding.Mode = bindingExtension35.Mode;
		bindingExtension35.TypedBinding.Converter = bindingExtension35.Converter;
		bindingExtension35.TypedBinding.ConverterParameter = bindingExtension35.ConverterParameter;
		bindingExtension35.TypedBinding.StringFormat = bindingExtension35.StringFormat;
		bindingExtension35.TypedBinding.Source = bindingExtension35.Source;
		bindingExtension35.TypedBinding.UpdateSourceEventName = bindingExtension35.UpdateSourceEventName;
		bindingExtension35.TypedBinding.FallbackValue = bindingExtension35.FallbackValue;
		bindingExtension35.TypedBinding.TargetNullValue = bindingExtension35.TargetNullValue;
		BindingBase typedBinding35 = bindingExtension35.TypedBinding;
		label6.SetBinding(Label.MaxLinesProperty, typedBinding35);
		bindingExtension36.Path = "Title";
		bindingExtension36.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Title")
		});
		bindingExtension36.TypedBinding.Mode = bindingExtension36.Mode;
		bindingExtension36.TypedBinding.Converter = bindingExtension36.Converter;
		bindingExtension36.TypedBinding.ConverterParameter = bindingExtension36.ConverterParameter;
		bindingExtension36.TypedBinding.StringFormat = bindingExtension36.StringFormat;
		bindingExtension36.TypedBinding.Source = bindingExtension36.Source;
		bindingExtension36.TypedBinding.UpdateSourceEventName = bindingExtension36.UpdateSourceEventName;
		bindingExtension36.TypedBinding.FallbackValue = bindingExtension36.FallbackValue;
		bindingExtension36.TypedBinding.TargetNullValue = bindingExtension36.TargetNullValue;
		BindingBase typedBinding36 = bindingExtension36.TypedBinding;
		label6.SetBinding(Label.TextProperty, typedBinding36);
		bindingExtension37.Path = "TitleTextColor";
		bindingExtension37.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleTextColor")
		});
		bindingExtension37.TypedBinding.Mode = bindingExtension37.Mode;
		bindingExtension37.TypedBinding.Converter = bindingExtension37.Converter;
		bindingExtension37.TypedBinding.ConverterParameter = bindingExtension37.ConverterParameter;
		bindingExtension37.TypedBinding.StringFormat = bindingExtension37.StringFormat;
		bindingExtension37.TypedBinding.Source = bindingExtension37.Source;
		bindingExtension37.TypedBinding.UpdateSourceEventName = bindingExtension37.UpdateSourceEventName;
		bindingExtension37.TypedBinding.FallbackValue = bindingExtension37.FallbackValue;
		bindingExtension37.TypedBinding.TargetNullValue = bindingExtension37.TargetNullValue;
		BindingBase typedBinding37 = bindingExtension37.TypedBinding;
		label6.SetBinding(Label.TextColorProperty, typedBinding37);
		grid2.Children.Add(label6);
		multiChartDashboardItem.SetValue(ContentView.ContentProperty, grid2);
	}
}
