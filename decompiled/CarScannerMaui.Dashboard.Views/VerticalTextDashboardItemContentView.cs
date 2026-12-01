using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.ViewModels;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Converters;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.Views;

[XamlFilePath("Dashboard\\Views\\VerticalTextDashboardItemContentView.xaml")]
public class VerticalTextDashboardItemContentView : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbTitle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbUnits;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbValue;

	public VerticalTextDashboardItemContentView()
	{
		InitializeComponent();
		_ = lbTitle.FontFamily;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("lbTitle")]
	[MemberNotNull("lbUnits")]
	[MemberNotNull("lbValue")]
	private void InitializeComponent()
	{
		EnumValueToTrueConverter value = new EnumValueToTrueConverter();
		DashboardTitlePositionsTopOrInsideToTrueConverter value2 = new DashboardTitlePositionsTopOrInsideToTrueConverter();
		BoolTrueTo1OrNullConverter boolTrueTo1OrNullConverter = new BoolTrueTo1OrNullConverter();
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
		BindingExtension bindingExtension14 = new BindingExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		Label label2 = new Label();
		BindingExtension bindingExtension16 = new BindingExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		Label label3 = new Label();
		BindingExtension bindingExtension24 = new BindingExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		Label label4 = new Label();
		BindingExtension bindingExtension29 = new BindingExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		BindingExtension bindingExtension36 = new BindingExtension();
		Label label5 = new Label();
		BindingExtension bindingExtension37 = new BindingExtension();
		BindingExtension bindingExtension38 = new BindingExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		BindingExtension bindingExtension40 = new BindingExtension();
		BindingExtension bindingExtension41 = new BindingExtension();
		Label label6 = new Label();
		BindingExtension bindingExtension42 = new BindingExtension();
		BindingExtension bindingExtension43 = new BindingExtension();
		BindingExtension bindingExtension44 = new BindingExtension();
		BindingExtension bindingExtension45 = new BindingExtension();
		BindingExtension bindingExtension46 = new BindingExtension();
		Label label7 = new Label();
		BindingExtension bindingExtension47 = new BindingExtension();
		BindingExtension bindingExtension48 = new BindingExtension();
		BindingExtension bindingExtension49 = new BindingExtension();
		BindingExtension bindingExtension50 = new BindingExtension();
		BindingExtension bindingExtension51 = new BindingExtension();
		Label label8 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		Grid grid = new Grid();
		VerticalTextDashboardItemContentView verticalTextDashboardItemContentView;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(verticalTextDashboardItemContentView = this) ?? new NameScope());
		NameScope.SetNameScope(verticalTextDashboardItemContentView, nameScope);
		grid.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbTitle", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lbTitle";
		}
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbUnits", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "lbUnits";
		}
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbValue", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "lbValue";
		}
		label4.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		lbTitle = label;
		lbUnits = label2;
		lbValue = label3;
		verticalTextDashboardItemContentView.SetValue(ContentView.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		verticalTextDashboardItemContentView.Resources.Add("EnumValueToTrueConverter", value);
		verticalTextDashboardItemContentView.Resources.Add("DashboardTitlePositionsTopOrInsideToTrueConverter", value2);
		verticalTextDashboardItemContentView.Resources.Add("BoolTrueTo1OrNullConverter", boolTrueTo1OrNullConverter);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowSpacingProperty, 0.0);
		grid.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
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
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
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
		bindingExtension7.Mode = BindingMode.OneWay;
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
		bindingExtension8.Mode = BindingMode.OneWay;
		bindingExtension8.Path = "TitleTextColor";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleTextColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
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
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid.Children.Add(label);
		label2.SetValue(Grid.RowProperty, 0);
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "UnitsFontAttributes";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontAttributes")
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
		label2.SetBinding(Label.FontAttributesProperty, typedBinding9);
		bindingExtension10.Mode = BindingMode.OneTime;
		bindingExtension10.Path = "FontAutoScalingDashboard";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
		bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
		bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
		bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
		bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
		bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
		bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
		bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
		BindingBase typedBinding10 = bindingExtension10.TypedBinding;
		label2.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding10);
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "UnitsFontFamily";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontFamily")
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
		label2.SetBinding(Label.FontFamilyProperty, typedBinding11);
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "UnitsFontSize";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontSize")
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
		label2.SetBinding(Label.FontSizeProperty, typedBinding12);
		label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "IsUnitsVisible";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsUnitsVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsUnitsVisible")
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
		label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		bindingExtension14.Mode = BindingMode.OneWay;
		bindingExtension14.Path = "FirstLiveDataModel.Units";
		bindingExtension14.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataChartModelV2)obj).Units, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "Units")
		});
		bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
		bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
		bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
		bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
		bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
		bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
		bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
		bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension14.TypedBinding;
		label2.SetBinding(Label.TextProperty, typedBinding14);
		bindingExtension15.Mode = BindingMode.OneWay;
		bindingExtension15.Path = "UnitsTextColor";
		bindingExtension15.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsTextColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsTextColor")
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
		label2.SetBinding(Label.TextColorProperty, typedBinding15);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		grid.Children.Add(label2);
		label3.SetValue(Grid.RowProperty, 0);
		label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension16.Mode = BindingMode.OneWay;
		bindingExtension16.Path = "ValueFontAttributes";
		bindingExtension16.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontAttributes")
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
		label3.SetBinding(Label.FontAttributesProperty, typedBinding16);
		bindingExtension17.Mode = BindingMode.OneTime;
		bindingExtension17.Path = "FontAutoScalingDashboard";
		bindingExtension17.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension17.TypedBinding.Mode = bindingExtension17.Mode;
		bindingExtension17.TypedBinding.Converter = bindingExtension17.Converter;
		bindingExtension17.TypedBinding.ConverterParameter = bindingExtension17.ConverterParameter;
		bindingExtension17.TypedBinding.StringFormat = bindingExtension17.StringFormat;
		bindingExtension17.TypedBinding.Source = bindingExtension17.Source;
		bindingExtension17.TypedBinding.UpdateSourceEventName = bindingExtension17.UpdateSourceEventName;
		bindingExtension17.TypedBinding.FallbackValue = bindingExtension17.FallbackValue;
		bindingExtension17.TypedBinding.TargetNullValue = bindingExtension17.TargetNullValue;
		BindingBase typedBinding17 = bindingExtension17.TypedBinding;
		label3.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding17);
		bindingExtension18.Mode = BindingMode.OneWay;
		bindingExtension18.Path = "ValueFontFamily";
		bindingExtension18.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontFamily")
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
		label3.SetBinding(Label.FontFamilyProperty, typedBinding18);
		bindingExtension19.Mode = BindingMode.OneWay;
		bindingExtension19.Path = "ValueFontSize";
		bindingExtension19.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontSize")
		});
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension19.TypedBinding;
		label3.SetBinding(Label.FontSizeProperty, typedBinding19);
		label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		bindingExtension20.Mode = BindingMode.OneWay;
		bindingExtension20.Path = "IsValueVisible";
		bindingExtension20.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsValueVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsValueVisible")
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
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding20);
		staticResourceExtension.Key = "BoolTrueTo1OrNullConverter";
		bindingExtension21.Converter = boolTrueTo1OrNullConverter;
		bindingExtension21.Path = "FirstLiveDataModel.IsFloatPID";
		bindingExtension21.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataBaseModel)obj).IsFloatPID, true);
				}
			}
			return ((bool, bool))default;
		}, null, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "IsFloatPID")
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
		label3.SetBinding(Label.MaxLinesProperty, typedBinding21);
		bindingExtension22.Mode = BindingMode.OneWay;
		bindingExtension22.Path = "FirstLiveDataModel.TextValue";
		bindingExtension22.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataBaseModel)obj).TextValue, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "TextValue")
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
		label3.SetBinding(Label.TextProperty, typedBinding22);
		bindingExtension23.Mode = BindingMode.OneWay;
		bindingExtension23.Path = "ValueColor";
		bindingExtension23.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueColor")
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
		label3.SetBinding(Label.TextColorProperty, typedBinding23);
		label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label3);
		label4.SetValue(Grid.RowProperty, 0);
		label4.SetValue(Grid.ColumnProperty, 0);
		bindingExtension24.Mode = BindingMode.OneTime;
		bindingExtension24.Path = "FontAutoScalingDashboard";
		bindingExtension24.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding24 = bindingExtension24.TypedBinding;
		label4.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding24);
		bindingExtension25.Mode = BindingMode.OneWay;
		bindingExtension25.Path = "MinMaxAvgFontSize";
		bindingExtension25.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding25 = bindingExtension25.TypedBinding;
		label4.SetBinding(Label.FontSizeProperty, typedBinding25);
		label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension26.Mode = BindingMode.OneWay;
		bindingExtension26.Path = "ShowPing";
		bindingExtension26.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowPing")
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
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding26);
		bindingExtension27.StringFormat = "Ping: {0} ms";
		bindingExtension27.Mode = BindingMode.OneWay;
		bindingExtension27.Path = "FirstLiveDataModel.Ping";
		bindingExtension27.TypedBinding = new TypedBinding<DashboardItemViewModel, long>((DashboardItemViewModel P_0) =>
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
		bindingExtension27.TypedBinding.Mode = bindingExtension27.Mode;
		bindingExtension27.TypedBinding.Converter = bindingExtension27.Converter;
		bindingExtension27.TypedBinding.ConverterParameter = bindingExtension27.ConverterParameter;
		bindingExtension27.TypedBinding.StringFormat = bindingExtension27.StringFormat;
		bindingExtension27.TypedBinding.Source = bindingExtension27.Source;
		bindingExtension27.TypedBinding.UpdateSourceEventName = bindingExtension27.UpdateSourceEventName;
		bindingExtension27.TypedBinding.FallbackValue = bindingExtension27.FallbackValue;
		bindingExtension27.TypedBinding.TargetNullValue = bindingExtension27.TargetNullValue;
		BindingBase typedBinding27 = bindingExtension27.TypedBinding;
		label4.SetBinding(Label.TextProperty, typedBinding27);
		bindingExtension28.Mode = BindingMode.OneWay;
		bindingExtension28.Path = "MinMaxAvgColor";
		bindingExtension28.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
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
		label4.SetBinding(Label.TextColorProperty, typedBinding28);
		label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		grid.Children.Add(label4);
		label5.SetValue(Grid.RowProperty, 1);
		bindingExtension29.Mode = BindingMode.OneWay;
		bindingExtension29.Path = "TitleFontAttributes";
		bindingExtension29.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontAttributes")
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
		label5.SetBinding(Label.FontAttributesProperty, typedBinding29);
		bindingExtension30.Mode = BindingMode.OneTime;
		bindingExtension30.Path = "FontAutoScalingDashboard";
		bindingExtension30.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension30.TypedBinding.Mode = bindingExtension30.Mode;
		bindingExtension30.TypedBinding.Converter = bindingExtension30.Converter;
		bindingExtension30.TypedBinding.ConverterParameter = bindingExtension30.ConverterParameter;
		bindingExtension30.TypedBinding.StringFormat = bindingExtension30.StringFormat;
		bindingExtension30.TypedBinding.Source = bindingExtension30.Source;
		bindingExtension30.TypedBinding.UpdateSourceEventName = bindingExtension30.UpdateSourceEventName;
		bindingExtension30.TypedBinding.FallbackValue = bindingExtension30.FallbackValue;
		bindingExtension30.TypedBinding.TargetNullValue = bindingExtension30.TargetNullValue;
		BindingBase typedBinding30 = bindingExtension30.TypedBinding;
		label5.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding30);
		bindingExtension31.Mode = BindingMode.OneWay;
		bindingExtension31.Path = "TitleFontFamily";
		bindingExtension31.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontFamily")
		});
		bindingExtension31.TypedBinding.Mode = bindingExtension31.Mode;
		bindingExtension31.TypedBinding.Converter = bindingExtension31.Converter;
		bindingExtension31.TypedBinding.ConverterParameter = bindingExtension31.ConverterParameter;
		bindingExtension31.TypedBinding.StringFormat = bindingExtension31.StringFormat;
		bindingExtension31.TypedBinding.Source = bindingExtension31.Source;
		bindingExtension31.TypedBinding.UpdateSourceEventName = bindingExtension31.UpdateSourceEventName;
		bindingExtension31.TypedBinding.FallbackValue = bindingExtension31.FallbackValue;
		bindingExtension31.TypedBinding.TargetNullValue = bindingExtension31.TargetNullValue;
		BindingBase typedBinding31 = bindingExtension31.TypedBinding;
		label5.SetBinding(Label.FontFamilyProperty, typedBinding31);
		bindingExtension32.Mode = BindingMode.OneWay;
		bindingExtension32.Path = "TitleFontSize";
		bindingExtension32.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontSize")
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
		label5.SetBinding(Label.FontSizeProperty, typedBinding32);
		label5.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		bindingExtension33.Mode = BindingMode.OneWay;
		bindingExtension33.Path = "IsTitleVisibleBottom";
		bindingExtension33.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsTitleVisibleBottom, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsTitleVisibleBottom")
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
		label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding33);
		label5.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		bindingExtension34.Mode = BindingMode.OneWay;
		bindingExtension34.Path = "TitleMaxLines";
		bindingExtension34.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleMaxLines, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleMaxLines")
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
		label5.SetBinding(Label.MaxLinesProperty, typedBinding34);
		bindingExtension35.Mode = BindingMode.OneWay;
		bindingExtension35.Path = "Title";
		bindingExtension35.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Title")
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
		label5.SetBinding(Label.TextProperty, typedBinding35);
		bindingExtension36.Mode = BindingMode.OneWay;
		bindingExtension36.Path = "TitleTextColor";
		bindingExtension36.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleTextColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleTextColor")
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
		label5.SetBinding(Label.TextColorProperty, typedBinding36);
		label5.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid.Children.Add(label5);
		verticalStackLayout.SetValue(Grid.RowProperty, 0);
		verticalStackLayout.SetValue(VisualElement.InputTransparentProperty, true);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		verticalStackLayout.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		bindingExtension37.Mode = BindingMode.OneTime;
		bindingExtension37.Path = "FontAutoScalingDashboard";
		bindingExtension37.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension37.TypedBinding.Mode = bindingExtension37.Mode;
		bindingExtension37.TypedBinding.Converter = bindingExtension37.Converter;
		bindingExtension37.TypedBinding.ConverterParameter = bindingExtension37.ConverterParameter;
		bindingExtension37.TypedBinding.StringFormat = bindingExtension37.StringFormat;
		bindingExtension37.TypedBinding.Source = bindingExtension37.Source;
		bindingExtension37.TypedBinding.UpdateSourceEventName = bindingExtension37.UpdateSourceEventName;
		bindingExtension37.TypedBinding.FallbackValue = bindingExtension37.FallbackValue;
		bindingExtension37.TypedBinding.TargetNullValue = bindingExtension37.TargetNullValue;
		BindingBase typedBinding37 = bindingExtension37.TypedBinding;
		label6.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding37);
		bindingExtension38.Mode = BindingMode.OneWay;
		bindingExtension38.Path = "MinMaxAvgFontSize";
		bindingExtension38.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension38.TypedBinding.Mode = bindingExtension38.Mode;
		bindingExtension38.TypedBinding.Converter = bindingExtension38.Converter;
		bindingExtension38.TypedBinding.ConverterParameter = bindingExtension38.ConverterParameter;
		bindingExtension38.TypedBinding.StringFormat = bindingExtension38.StringFormat;
		bindingExtension38.TypedBinding.Source = bindingExtension38.Source;
		bindingExtension38.TypedBinding.UpdateSourceEventName = bindingExtension38.UpdateSourceEventName;
		bindingExtension38.TypedBinding.FallbackValue = bindingExtension38.FallbackValue;
		bindingExtension38.TypedBinding.TargetNullValue = bindingExtension38.TargetNullValue;
		BindingBase typedBinding38 = bindingExtension38.TypedBinding;
		label6.SetBinding(Label.FontSizeProperty, typedBinding38);
		label6.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension39.Mode = BindingMode.OneWay;
		bindingExtension39.Path = "ShowMinMax";
		bindingExtension39.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMinMax, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMinMax")
		});
		bindingExtension39.TypedBinding.Mode = bindingExtension39.Mode;
		bindingExtension39.TypedBinding.Converter = bindingExtension39.Converter;
		bindingExtension39.TypedBinding.ConverterParameter = bindingExtension39.ConverterParameter;
		bindingExtension39.TypedBinding.StringFormat = bindingExtension39.StringFormat;
		bindingExtension39.TypedBinding.Source = bindingExtension39.Source;
		bindingExtension39.TypedBinding.UpdateSourceEventName = bindingExtension39.UpdateSourceEventName;
		bindingExtension39.TypedBinding.FallbackValue = bindingExtension39.FallbackValue;
		bindingExtension39.TypedBinding.TargetNullValue = bindingExtension39.TargetNullValue;
		BindingBase typedBinding39 = bindingExtension39.TypedBinding;
		label6.SetBinding(VisualElement.IsVisibleProperty, typedBinding39);
		label6.SetValue(Label.MaxLinesProperty, 2);
		bindingExtension40.Mode = BindingMode.OneWay;
		bindingExtension40.Path = "MaxText";
		bindingExtension40.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MaxText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MaxText")
		});
		bindingExtension40.TypedBinding.Mode = bindingExtension40.Mode;
		bindingExtension40.TypedBinding.Converter = bindingExtension40.Converter;
		bindingExtension40.TypedBinding.ConverterParameter = bindingExtension40.ConverterParameter;
		bindingExtension40.TypedBinding.StringFormat = bindingExtension40.StringFormat;
		bindingExtension40.TypedBinding.Source = bindingExtension40.Source;
		bindingExtension40.TypedBinding.UpdateSourceEventName = bindingExtension40.UpdateSourceEventName;
		bindingExtension40.TypedBinding.FallbackValue = bindingExtension40.FallbackValue;
		bindingExtension40.TypedBinding.TargetNullValue = bindingExtension40.TargetNullValue;
		BindingBase typedBinding40 = bindingExtension40.TypedBinding;
		label6.SetBinding(Label.TextProperty, typedBinding40);
		bindingExtension41.Mode = BindingMode.OneWay;
		bindingExtension41.Path = "MinMaxAvgColor";
		bindingExtension41.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension41.TypedBinding.Mode = bindingExtension41.Mode;
		bindingExtension41.TypedBinding.Converter = bindingExtension41.Converter;
		bindingExtension41.TypedBinding.ConverterParameter = bindingExtension41.ConverterParameter;
		bindingExtension41.TypedBinding.StringFormat = bindingExtension41.StringFormat;
		bindingExtension41.TypedBinding.Source = bindingExtension41.Source;
		bindingExtension41.TypedBinding.UpdateSourceEventName = bindingExtension41.UpdateSourceEventName;
		bindingExtension41.TypedBinding.FallbackValue = bindingExtension41.FallbackValue;
		bindingExtension41.TypedBinding.TargetNullValue = bindingExtension41.TargetNullValue;
		BindingBase typedBinding41 = bindingExtension41.TypedBinding;
		label6.SetBinding(Label.TextColorProperty, typedBinding41);
		verticalStackLayout.Children.Add(label6);
		bindingExtension42.Mode = BindingMode.OneTime;
		bindingExtension42.Path = "FontAutoScalingDashboard";
		bindingExtension42.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension42.TypedBinding.Mode = bindingExtension42.Mode;
		bindingExtension42.TypedBinding.Converter = bindingExtension42.Converter;
		bindingExtension42.TypedBinding.ConverterParameter = bindingExtension42.ConverterParameter;
		bindingExtension42.TypedBinding.StringFormat = bindingExtension42.StringFormat;
		bindingExtension42.TypedBinding.Source = bindingExtension42.Source;
		bindingExtension42.TypedBinding.UpdateSourceEventName = bindingExtension42.UpdateSourceEventName;
		bindingExtension42.TypedBinding.FallbackValue = bindingExtension42.FallbackValue;
		bindingExtension42.TypedBinding.TargetNullValue = bindingExtension42.TargetNullValue;
		BindingBase typedBinding42 = bindingExtension42.TypedBinding;
		label7.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding42);
		bindingExtension43.Mode = BindingMode.OneWay;
		bindingExtension43.Path = "MinMaxAvgFontSize";
		bindingExtension43.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension43.TypedBinding.Mode = bindingExtension43.Mode;
		bindingExtension43.TypedBinding.Converter = bindingExtension43.Converter;
		bindingExtension43.TypedBinding.ConverterParameter = bindingExtension43.ConverterParameter;
		bindingExtension43.TypedBinding.StringFormat = bindingExtension43.StringFormat;
		bindingExtension43.TypedBinding.Source = bindingExtension43.Source;
		bindingExtension43.TypedBinding.UpdateSourceEventName = bindingExtension43.UpdateSourceEventName;
		bindingExtension43.TypedBinding.FallbackValue = bindingExtension43.FallbackValue;
		bindingExtension43.TypedBinding.TargetNullValue = bindingExtension43.TargetNullValue;
		BindingBase typedBinding43 = bindingExtension43.TypedBinding;
		label7.SetBinding(Label.FontSizeProperty, typedBinding43);
		label7.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension44.Mode = BindingMode.OneWay;
		bindingExtension44.Path = "ShowAvg";
		bindingExtension44.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowAvg, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowAvg")
		});
		bindingExtension44.TypedBinding.Mode = bindingExtension44.Mode;
		bindingExtension44.TypedBinding.Converter = bindingExtension44.Converter;
		bindingExtension44.TypedBinding.ConverterParameter = bindingExtension44.ConverterParameter;
		bindingExtension44.TypedBinding.StringFormat = bindingExtension44.StringFormat;
		bindingExtension44.TypedBinding.Source = bindingExtension44.Source;
		bindingExtension44.TypedBinding.UpdateSourceEventName = bindingExtension44.UpdateSourceEventName;
		bindingExtension44.TypedBinding.FallbackValue = bindingExtension44.FallbackValue;
		bindingExtension44.TypedBinding.TargetNullValue = bindingExtension44.TargetNullValue;
		BindingBase typedBinding44 = bindingExtension44.TypedBinding;
		label7.SetBinding(VisualElement.IsVisibleProperty, typedBinding44);
		label7.SetValue(Label.MaxLinesProperty, 2);
		bindingExtension45.Mode = BindingMode.OneWay;
		bindingExtension45.Path = "AvgText";
		bindingExtension45.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.AvgText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "AvgText")
		});
		bindingExtension45.TypedBinding.Mode = bindingExtension45.Mode;
		bindingExtension45.TypedBinding.Converter = bindingExtension45.Converter;
		bindingExtension45.TypedBinding.ConverterParameter = bindingExtension45.ConverterParameter;
		bindingExtension45.TypedBinding.StringFormat = bindingExtension45.StringFormat;
		bindingExtension45.TypedBinding.Source = bindingExtension45.Source;
		bindingExtension45.TypedBinding.UpdateSourceEventName = bindingExtension45.UpdateSourceEventName;
		bindingExtension45.TypedBinding.FallbackValue = bindingExtension45.FallbackValue;
		bindingExtension45.TypedBinding.TargetNullValue = bindingExtension45.TargetNullValue;
		BindingBase typedBinding45 = bindingExtension45.TypedBinding;
		label7.SetBinding(Label.TextProperty, typedBinding45);
		bindingExtension46.Mode = BindingMode.OneWay;
		bindingExtension46.Path = "MinMaxAvgColor";
		bindingExtension46.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension46.TypedBinding.Mode = bindingExtension46.Mode;
		bindingExtension46.TypedBinding.Converter = bindingExtension46.Converter;
		bindingExtension46.TypedBinding.ConverterParameter = bindingExtension46.ConverterParameter;
		bindingExtension46.TypedBinding.StringFormat = bindingExtension46.StringFormat;
		bindingExtension46.TypedBinding.Source = bindingExtension46.Source;
		bindingExtension46.TypedBinding.UpdateSourceEventName = bindingExtension46.UpdateSourceEventName;
		bindingExtension46.TypedBinding.FallbackValue = bindingExtension46.FallbackValue;
		bindingExtension46.TypedBinding.TargetNullValue = bindingExtension46.TargetNullValue;
		BindingBase typedBinding46 = bindingExtension46.TypedBinding;
		label7.SetBinding(Label.TextColorProperty, typedBinding46);
		verticalStackLayout.Children.Add(label7);
		bindingExtension47.Mode = BindingMode.OneTime;
		bindingExtension47.Path = "FontAutoScalingDashboard";
		bindingExtension47.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension47.TypedBinding.Mode = bindingExtension47.Mode;
		bindingExtension47.TypedBinding.Converter = bindingExtension47.Converter;
		bindingExtension47.TypedBinding.ConverterParameter = bindingExtension47.ConverterParameter;
		bindingExtension47.TypedBinding.StringFormat = bindingExtension47.StringFormat;
		bindingExtension47.TypedBinding.Source = bindingExtension47.Source;
		bindingExtension47.TypedBinding.UpdateSourceEventName = bindingExtension47.UpdateSourceEventName;
		bindingExtension47.TypedBinding.FallbackValue = bindingExtension47.FallbackValue;
		bindingExtension47.TypedBinding.TargetNullValue = bindingExtension47.TargetNullValue;
		BindingBase typedBinding47 = bindingExtension47.TypedBinding;
		label8.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding47);
		bindingExtension48.Path = "MinMaxAvgFontSize";
		bindingExtension48.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension48.TypedBinding.Mode = bindingExtension48.Mode;
		bindingExtension48.TypedBinding.Converter = bindingExtension48.Converter;
		bindingExtension48.TypedBinding.ConverterParameter = bindingExtension48.ConverterParameter;
		bindingExtension48.TypedBinding.StringFormat = bindingExtension48.StringFormat;
		bindingExtension48.TypedBinding.Source = bindingExtension48.Source;
		bindingExtension48.TypedBinding.UpdateSourceEventName = bindingExtension48.UpdateSourceEventName;
		bindingExtension48.TypedBinding.FallbackValue = bindingExtension48.FallbackValue;
		bindingExtension48.TypedBinding.TargetNullValue = bindingExtension48.TargetNullValue;
		BindingBase typedBinding48 = bindingExtension48.TypedBinding;
		label8.SetBinding(Label.FontSizeProperty, typedBinding48);
		label8.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension49.Path = "ShowMinMax";
		bindingExtension49.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMinMax, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMax = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMinMax")
		});
		bindingExtension49.TypedBinding.Mode = bindingExtension49.Mode;
		bindingExtension49.TypedBinding.Converter = bindingExtension49.Converter;
		bindingExtension49.TypedBinding.ConverterParameter = bindingExtension49.ConverterParameter;
		bindingExtension49.TypedBinding.StringFormat = bindingExtension49.StringFormat;
		bindingExtension49.TypedBinding.Source = bindingExtension49.Source;
		bindingExtension49.TypedBinding.UpdateSourceEventName = bindingExtension49.UpdateSourceEventName;
		bindingExtension49.TypedBinding.FallbackValue = bindingExtension49.FallbackValue;
		bindingExtension49.TypedBinding.TargetNullValue = bindingExtension49.TargetNullValue;
		BindingBase typedBinding49 = bindingExtension49.TypedBinding;
		label8.SetBinding(VisualElement.IsVisibleProperty, typedBinding49);
		label8.SetValue(Label.MaxLinesProperty, 2);
		bindingExtension50.Path = "MinText";
		bindingExtension50.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinText")
		});
		bindingExtension50.TypedBinding.Mode = bindingExtension50.Mode;
		bindingExtension50.TypedBinding.Converter = bindingExtension50.Converter;
		bindingExtension50.TypedBinding.ConverterParameter = bindingExtension50.ConverterParameter;
		bindingExtension50.TypedBinding.StringFormat = bindingExtension50.StringFormat;
		bindingExtension50.TypedBinding.Source = bindingExtension50.Source;
		bindingExtension50.TypedBinding.UpdateSourceEventName = bindingExtension50.UpdateSourceEventName;
		bindingExtension50.TypedBinding.FallbackValue = bindingExtension50.FallbackValue;
		bindingExtension50.TypedBinding.TargetNullValue = bindingExtension50.TargetNullValue;
		BindingBase typedBinding50 = bindingExtension50.TypedBinding;
		label8.SetBinding(Label.TextProperty, typedBinding50);
		bindingExtension51.Path = "MinMaxAvgColor";
		bindingExtension51.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension51.TypedBinding.Mode = bindingExtension51.Mode;
		bindingExtension51.TypedBinding.Converter = bindingExtension51.Converter;
		bindingExtension51.TypedBinding.ConverterParameter = bindingExtension51.ConverterParameter;
		bindingExtension51.TypedBinding.StringFormat = bindingExtension51.StringFormat;
		bindingExtension51.TypedBinding.Source = bindingExtension51.Source;
		bindingExtension51.TypedBinding.UpdateSourceEventName = bindingExtension51.UpdateSourceEventName;
		bindingExtension51.TypedBinding.FallbackValue = bindingExtension51.FallbackValue;
		bindingExtension51.TypedBinding.TargetNullValue = bindingExtension51.TargetNullValue;
		BindingBase typedBinding51 = bindingExtension51.TypedBinding;
		label8.SetBinding(Label.TextColorProperty, typedBinding51);
		verticalStackLayout.Children.Add(label8);
		grid.Children.Add(verticalStackLayout);
		verticalTextDashboardItemContentView.SetValue(ContentView.ContentProperty, grid);
	}
}
