using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.Toolkit.Charts;

namespace CarScannerMaui.DataRecorder;

[XamlFilePath("DataRecorder\\SeparateChartControl.xaml")]
public class SeparateChartControl : ContentView
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_28
	{
		internal object[] parentValues;

		internal SeparateChartControl root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal NameScope _scope24;

		internal NameScope _scope25;

		internal NameScope _scope26;

		internal NameScope _scope27;

		internal NameScope _scope28;

		internal NameScope _scope29;

		internal NameScope _scope30;

		internal NameScope _scope31;

		internal NameScope _scope32;

		internal NameScope _scope33;

		internal NameScope _scope34;

		internal NameScope _scope35;

		internal NameScope _scope36;

		internal NameScope _scope37;

		internal NameScope _scope38;

		internal NameScope _scope39;

		internal NameScope _scope40;

		internal NameScope _scope41;

		internal NameScope _scope42;

		internal NameScope _scope43;

		internal NameScope _scope44;

		internal NameScope _scope45;

		internal NameScope _scope46;

		internal NameScope _scope47;

		internal NameScope _scope48;

		internal NameScope _scope49;

		internal NameScope _scope50;

		internal NameScope _scope51;

		internal NameScope _scope52;

		internal NameScope _scope53;

		internal NameScope _scope54;

		internal NameScope _scope55;

		internal NameScope _scope56;

		internal NameScope _scope57;

		internal NameScope _scope58;

		internal NameScope _scope59;

		internal NameScope _scope60;

		internal NameScope _scope61;

		internal NameScope _scope62;

		internal NameScope _scope63;

		internal NameScope _scope64;

		internal NameScope _scope65;

		internal NameScope _scope66;

		internal NameScope _scope67;

		internal NameScope _scope68;

		internal NameScope _scope69;

		internal NameScope _scope70;

		internal NameScope _scope71;

		internal NameScope _scope72;

		internal NameScope _scope73;

		internal NameScope _scope74;

		internal NameScope _scope75;

		internal NameScope _scope76;

		internal NameScope _scope77;

		internal NameScope _scope78;

		internal NameScope _scope79;

		internal NameScope _scope80;

		internal NameScope _scope81;

		internal NameScope _scope82;

		internal NameScope _scope83;

		internal NameScope _scope84;

		internal NameScope _scope85;

		internal NameScope _scope86;

		internal NameScope _scope87;

		internal NameScope _scope88;

		internal NameScope _scope89;

		internal NameScope _scope90;

		internal NameScope _scope91;

		internal NameScope _scope92;

		internal NameScope _scope93;

		internal NameScope _scope94;

		internal NameScope _scope95;

		internal NameScope _scope96;

		internal NameScope _scope97;

		internal NameScope _scope98;

		internal NameScope _scope99;

		internal NameScope _scope100;

		internal NameScope _scope101;

		internal NameScope _scope102;

		internal NameScope _scope103;

		internal NameScope _scope104;

		internal NameScope _scope105;

		internal NameScope _scope106;

		internal NameScope _scope107;

		internal NameScope _scope108;

		internal NameScope _scope109;

		internal NameScope _scope110;

		internal NameScope _scope111;

		internal NameScope _scope112;

		internal NameScope _scope113;

		internal NameScope _scope114;

		internal NameScope _scope115;

		internal NameScope _scope116;

		internal NameScope _scope117;

		internal NameScope _scope118;

		internal NameScope _scope119;

		internal NameScope _scope120;

		internal NameScope _scope121;

		internal NameScope _scope122;

		internal NameScope _scope123;

		internal NameScope _scope124;

		internal NameScope _scope125;

		internal NameScope _scope126;

		internal NameScope _scope127;

		internal NameScope _scope128;

		internal NameScope _scope129;

		internal NameScope _scope130;

		internal NameScope _scope131;

		internal NameScope _scope132;

		internal NameScope _scope133;

		internal NameScope _scope134;

		internal NameScope _scope135;

		internal NameScope _scope136;

		internal NameScope _scope137;

		internal NameScope _scope138;

		internal NameScope _scope139;

		internal NameScope _scope140;

		internal NameScope _scope141;

		internal NameScope _scope142;

		internal object LoadDataTemplate()
		{
			NameScope nameScope = _scope0;
			NameScope nameScope2 = _scope1;
			NameScope nameScope3 = _scope2;
			NameScope nameScope4 = _scope3;
			NameScope nameScope5 = _scope4;
			NameScope nameScope6 = _scope5;
			NameScope nameScope7 = _scope6;
			NameScope nameScope8 = _scope7;
			NameScope nameScope9 = _scope8;
			NameScope nameScope10 = _scope9;
			NameScope nameScope11 = _scope10;
			NameScope nameScope12 = _scope11;
			NameScope nameScope13 = _scope12;
			NameScope nameScope14 = _scope13;
			NameScope nameScope15 = _scope14;
			NameScope nameScope16 = _scope15;
			NameScope nameScope17 = _scope16;
			NameScope nameScope18 = _scope17;
			NameScope nameScope19 = _scope18;
			NameScope nameScope20 = _scope19;
			NameScope nameScope21 = _scope20;
			NameScope nameScope22 = _scope21;
			NameScope nameScope23 = _scope22;
			NameScope nameScope24 = _scope23;
			NameScope nameScope25 = _scope24;
			NameScope nameScope26 = _scope25;
			NameScope nameScope27 = _scope26;
			NameScope nameScope28 = _scope27;
			NameScope nameScope29 = _scope28;
			NameScope nameScope30 = _scope29;
			NameScope nameScope31 = _scope30;
			NameScope nameScope32 = _scope31;
			NameScope nameScope33 = _scope32;
			NameScope nameScope34 = _scope33;
			NameScope nameScope35 = _scope34;
			NameScope nameScope36 = _scope35;
			NameScope nameScope37 = _scope36;
			NameScope nameScope38 = _scope37;
			NameScope nameScope39 = _scope38;
			NameScope nameScope40 = _scope39;
			NameScope nameScope41 = _scope40;
			NameScope nameScope42 = _scope41;
			NameScope nameScope43 = _scope42;
			NameScope nameScope44 = _scope43;
			NameScope nameScope45 = _scope44;
			NameScope nameScope46 = _scope45;
			NameScope nameScope47 = _scope46;
			NameScope nameScope48 = _scope47;
			NameScope nameScope49 = _scope48;
			NameScope nameScope50 = _scope49;
			NameScope nameScope51 = _scope50;
			NameScope nameScope52 = _scope51;
			NameScope nameScope53 = _scope52;
			NameScope nameScope54 = _scope53;
			NameScope nameScope55 = _scope54;
			NameScope nameScope56 = _scope55;
			NameScope nameScope57 = _scope56;
			NameScope nameScope58 = _scope57;
			NameScope nameScope59 = _scope58;
			NameScope nameScope60 = _scope59;
			NameScope nameScope61 = _scope60;
			NameScope nameScope62 = _scope61;
			NameScope nameScope63 = _scope62;
			NameScope nameScope64 = _scope63;
			NameScope nameScope65 = _scope64;
			NameScope nameScope66 = _scope65;
			NameScope nameScope67 = _scope66;
			NameScope nameScope68 = _scope67;
			NameScope nameScope69 = _scope68;
			NameScope nameScope70 = _scope69;
			NameScope nameScope71 = _scope70;
			NameScope nameScope72 = _scope71;
			NameScope nameScope73 = _scope72;
			NameScope nameScope74 = _scope73;
			NameScope nameScope75 = _scope74;
			NameScope nameScope76 = _scope75;
			NameScope nameScope77 = _scope76;
			NameScope nameScope78 = _scope77;
			NameScope nameScope79 = _scope78;
			NameScope nameScope80 = _scope79;
			NameScope nameScope81 = _scope80;
			NameScope nameScope82 = _scope81;
			NameScope nameScope83 = _scope82;
			NameScope nameScope84 = _scope83;
			NameScope nameScope85 = _scope84;
			NameScope nameScope86 = _scope85;
			NameScope nameScope87 = _scope86;
			NameScope nameScope88 = _scope87;
			NameScope nameScope89 = _scope88;
			NameScope nameScope90 = _scope89;
			NameScope nameScope91 = _scope90;
			NameScope nameScope92 = _scope91;
			NameScope nameScope93 = _scope92;
			NameScope nameScope94 = _scope93;
			NameScope nameScope95 = _scope94;
			NameScope nameScope96 = _scope95;
			NameScope nameScope97 = _scope96;
			NameScope nameScope98 = _scope97;
			NameScope nameScope99 = _scope98;
			NameScope nameScope100 = _scope99;
			NameScope nameScope101 = _scope100;
			NameScope nameScope102 = _scope101;
			NameScope nameScope103 = _scope102;
			NameScope nameScope104 = _scope103;
			NameScope nameScope105 = _scope104;
			NameScope nameScope106 = _scope105;
			NameScope nameScope107 = _scope106;
			NameScope nameScope108 = _scope107;
			NameScope nameScope109 = _scope108;
			NameScope nameScope110 = _scope109;
			NameScope nameScope111 = _scope110;
			NameScope nameScope112 = _scope111;
			NameScope nameScope113 = _scope112;
			NameScope nameScope114 = _scope113;
			NameScope nameScope115 = _scope114;
			NameScope nameScope116 = _scope115;
			NameScope nameScope117 = _scope116;
			NameScope nameScope118 = _scope117;
			NameScope nameScope119 = _scope118;
			NameScope nameScope120 = _scope119;
			NameScope nameScope121 = _scope120;
			NameScope nameScope122 = _scope121;
			NameScope nameScope123 = _scope122;
			NameScope nameScope124 = _scope123;
			NameScope nameScope125 = _scope124;
			NameScope nameScope126 = _scope125;
			NameScope nameScope127 = _scope126;
			NameScope nameScope128 = _scope127;
			NameScope nameScope129 = _scope128;
			NameScope nameScope130 = _scope129;
			NameScope nameScope131 = _scope130;
			NameScope nameScope132 = _scope131;
			NameScope nameScope133 = _scope132;
			NameScope nameScope134 = _scope133;
			NameScope nameScope135 = _scope134;
			NameScope nameScope136 = _scope135;
			NameScope nameScope137 = _scope136;
			NameScope nameScope138 = _scope137;
			NameScope nameScope139 = _scope138;
			NameScope nameScope140 = _scope139;
			NameScope nameScope141 = _scope140;
			NameScope nameScope142 = _scope141;
			NameScope nameScope143 = _scope142;
			BindingExtension bindingExtension = new BindingExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label = new Label();
			Border border = new Border();
			NameScope nameScope144 = new NameScope();
			NameScope.SetNameScope(border, nameScope144);
			label.transientNamescope = nameScope144;
			formattedString.transientNamescope = nameScope144;
			span.transientNamescope = nameScope144;
			span2.transientNamescope = nameScope144;
			span3.transientNamescope = nameScope144;
			border.SetValue(View.MarginProperty, new Thickness(0.0));
			border.SetValue(Border.PaddingProperty, new Thickness(0.0));
			bindingExtension.Path = "Series.Fill";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_28).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			border.SetBinding(VisualElement.BackgroundProperty, binding);
			label.SetValue(Label.FontSizeProperty, 12.0);
			label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension2.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_28).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
			label.SetBinding(Label.TextProperty, binding2);
			label.SetValue(Label.TextColorProperty, Colors.White);
			bindingExtension3.Path = "Series.Label";
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_28).Assembly));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider3);
			span.SetBinding(Span.TextProperty, binding3);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, ": ");
			formattedString.Spans.Add(span2);
			bindingExtension4.StringFormat = "{0:0.####}";
			bindingExtension4.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
			xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver4.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver4.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver4.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_28).Assembly));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider4);
			span3.SetBinding(Span.TextProperty, binding4);
			formattedString.Spans.Add(span3);
			label.SetValue(Label.FormattedTextProperty, formattedString);
			border.SetValue(Border.ContentProperty, label);
			return border;
		}
	}

	private ulong last_task;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis xaxis;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ChartZoomPanBehavior zoomPanBehave;

	public event VisibleRangeUpdated VisibleRangeUpdated;

	public SeparateChartControl(double time_started_seconds, double time_finished_seconds)
	{
		InitializeComponent();
		xaxis.Minimum = time_started_seconds;
		xaxis.Maximum = time_finished_seconds;
	}

	public void SetMinMax(double minimum, double maximum)
	{
		zoomPanBehave.ZoomByRange(xaxis, minimum, maximum);
	}

	private async void SfCartesianChart_Scroll(object sender, ChartScrollEventArgs e)
	{
		if (e.Axis == xaxis)
		{
			ulong temp = ++last_task;
			await Task.Delay(500);
			if (last_task == temp)
			{
				VisibleRangeUpdated?.Invoke(this, xaxis.VisibleMinimum, xaxis.VisibleMaximum);
			}
		}
	}

	public void SetZoomBehave(ZoomMode zm)
	{
		zoomPanBehave.ZoomMode = zm;
	}

	private async void SfCartesianChart_ZoomEnd(object sender, ChartZoomEventArgs e)
	{
		if (e.Axis == xaxis)
		{
			ulong temp = ++last_task;
			await Task.Delay(500);
			if (last_task == temp)
			{
				VisibleRangeUpdated?.Invoke(this, xaxis.VisibleMinimum, xaxis.VisibleMaximum);
			}
		}
	}

	private void NumericalAxis_LabelCreated(object sender, ChartAxisLabelEventArgs e)
	{
		if (sender is NumericalAxis numericalAxis && double.TryParse(e.Label, out var result))
		{
			double num = numericalAxis.VisibleMaximum - numericalAxis.VisibleMinimum;
			string text;
			if (num > 300.0)
			{
				text = "hh\\:mm";
			}
			else if (num <= 300.0 && num > 60.0)
			{
				text = "hh\\:mm\\:ss";
			}
			else
			{
				text = ((!(num > 2.0) || !(num <= 60.0)) ? "ss\\.fff" : "mm\\:ss\\.ff");
			}
			string label = TimeSpan.FromSeconds(result).ToString(text);
			e.Label = label;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("xaxis")]
	[MemberNotNull("zoomPanBehave")]
	private void InitializeComponent()
	{
		DataTemplate dataTemplate = new DataTemplate();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle2 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle2 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle3 = new ChartLineStyle();
		NumericalAxis numericalAxis = new NumericalAxis();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle4 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle2 = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension9 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle5 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension10 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle6 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension11 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle3 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension12 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle4 = new ChartAxisTickStyle();
		NumericalAxis numericalAxis2 = new NumericalAxis();
		ChartZoomPanBehavior chartZoomPanBehavior = new ChartZoomPanBehavior();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension13 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle7 = new ChartLineStyle();
		ChartTrackballBehavior chartTrackballBehavior = new ChartTrackballBehavior();
		ChartTooltipBehavior chartTooltipBehavior = new ChartTooltipBehavior();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		DataPointSelectionBehavior dataPointSelectionBehavior = new DataPointSelectionBehavior();
		FastLineSeries fastLineSeries = new FastLineSeries();
		SfCartesianChart sfCartesianChart = new SfCartesianChart();
		Grid grid = new Grid();
		SeparateChartControl separateChartControl;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(separateChartControl = this) ?? new NameScope());
		NameScope.SetNameScope(separateChartControl, nameScope);
		grid.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		sfCartesianChart.transientNamescope = nameScope;
		numericalAxis.transientNamescope = nameScope;
		chartAxisLabelStyle.transientNamescope = nameScope;
		chartLineStyle.transientNamescope = nameScope;
		chartLineStyle2.transientNamescope = nameScope;
		chartAxisTickStyle.transientNamescope = nameScope;
		chartAxisTickStyle2.transientNamescope = nameScope;
		chartLineStyle3.transientNamescope = nameScope;
		numericalAxis2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("xaxis", (object)numericalAxis2);
		if (numericalAxis2.StyleId == null)
		{
			numericalAxis2.StyleId = "xaxis";
		}
		chartLineStyle4.transientNamescope = nameScope;
		chartAxisLabelStyle2.transientNamescope = nameScope;
		chartLineStyle5.transientNamescope = nameScope;
		chartLineStyle6.transientNamescope = nameScope;
		chartAxisTickStyle3.transientNamescope = nameScope;
		chartAxisTickStyle4.transientNamescope = nameScope;
		chartZoomPanBehavior.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("zoomPanBehave", (object)chartZoomPanBehavior);
		if (chartZoomPanBehavior.StyleId == null)
		{
			chartZoomPanBehavior.StyleId = "zoomPanBehave";
		}
		chartTrackballBehavior.transientNamescope = nameScope;
		chartLineStyle7.transientNamescope = nameScope;
		chartTooltipBehavior.transientNamescope = nameScope;
		fastLineSeries.transientNamescope = nameScope;
		dataPointSelectionBehavior.transientNamescope = nameScope;
		xaxis = numericalAxis2;
		zoomPanBehave = chartZoomPanBehavior;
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
		NameScope _scope48 = nameScope;
		NameScope _scope49 = nameScope;
		NameScope _scope50 = nameScope;
		NameScope _scope51 = nameScope;
		NameScope _scope52 = nameScope;
		NameScope _scope53 = nameScope;
		NameScope _scope54 = nameScope;
		NameScope _scope55 = nameScope;
		NameScope _scope56 = nameScope;
		NameScope _scope57 = nameScope;
		NameScope _scope58 = nameScope;
		NameScope _scope59 = nameScope;
		NameScope _scope60 = nameScope;
		NameScope _scope61 = nameScope;
		NameScope _scope62 = nameScope;
		NameScope _scope63 = nameScope;
		NameScope _scope64 = nameScope;
		NameScope _scope65 = nameScope;
		NameScope _scope66 = nameScope;
		NameScope _scope67 = nameScope;
		NameScope _scope68 = nameScope;
		NameScope _scope69 = nameScope;
		NameScope _scope70 = nameScope;
		NameScope _scope71 = nameScope;
		NameScope _scope72 = nameScope;
		NameScope _scope73 = nameScope;
		NameScope _scope74 = nameScope;
		NameScope _scope75 = nameScope;
		NameScope _scope76 = nameScope;
		NameScope _scope77 = nameScope;
		NameScope _scope78 = nameScope;
		NameScope _scope79 = nameScope;
		NameScope _scope80 = nameScope;
		NameScope _scope81 = nameScope;
		NameScope _scope82 = nameScope;
		NameScope _scope83 = nameScope;
		NameScope _scope84 = nameScope;
		NameScope _scope85 = nameScope;
		NameScope _scope86 = nameScope;
		NameScope _scope87 = nameScope;
		NameScope _scope88 = nameScope;
		NameScope _scope89 = nameScope;
		NameScope _scope90 = nameScope;
		NameScope _scope91 = nameScope;
		NameScope _scope92 = nameScope;
		NameScope _scope93 = nameScope;
		NameScope _scope94 = nameScope;
		NameScope _scope95 = nameScope;
		NameScope _scope96 = nameScope;
		NameScope _scope97 = nameScope;
		NameScope _scope98 = nameScope;
		NameScope _scope99 = nameScope;
		NameScope _scope100 = nameScope;
		NameScope _scope101 = nameScope;
		NameScope _scope102 = nameScope;
		NameScope _scope103 = nameScope;
		NameScope _scope104 = nameScope;
		NameScope _scope105 = nameScope;
		NameScope _scope106 = nameScope;
		NameScope _scope107 = nameScope;
		NameScope _scope108 = nameScope;
		NameScope _scope109 = nameScope;
		NameScope _scope110 = nameScope;
		NameScope _scope111 = nameScope;
		NameScope _scope112 = nameScope;
		NameScope _scope113 = nameScope;
		NameScope _scope114 = nameScope;
		NameScope _scope115 = nameScope;
		NameScope _scope116 = nameScope;
		NameScope _scope117 = nameScope;
		NameScope _scope118 = nameScope;
		NameScope _scope119 = nameScope;
		NameScope _scope120 = nameScope;
		NameScope _scope121 = nameScope;
		NameScope _scope122 = nameScope;
		NameScope _scope123 = nameScope;
		NameScope _scope124 = nameScope;
		NameScope _scope125 = nameScope;
		NameScope _scope126 = nameScope;
		NameScope _scope127 = nameScope;
		NameScope _scope128 = nameScope;
		NameScope _scope129 = nameScope;
		NameScope _scope130 = nameScope;
		NameScope _scope131 = nameScope;
		NameScope _scope132 = nameScope;
		NameScope _scope133 = nameScope;
		NameScope _scope134 = nameScope;
		NameScope _scope135 = nameScope;
		NameScope _scope136 = nameScope;
		NameScope _scope137 = nameScope;
		NameScope _scope138 = nameScope;
		NameScope _scope139 = nameScope;
		NameScope _scope140 = nameScope;
		NameScope _scope141 = nameScope;
		NameScope _scope142 = nameScope;
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = separateChartControl;
		object[] parentValues = array;
		SeparateChartControl root = separateChartControl;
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
			NameScope nameScope50 = _scope48;
			NameScope nameScope51 = _scope49;
			NameScope nameScope52 = _scope50;
			NameScope nameScope53 = _scope51;
			NameScope nameScope54 = _scope52;
			NameScope nameScope55 = _scope53;
			NameScope nameScope56 = _scope54;
			NameScope nameScope57 = _scope55;
			NameScope nameScope58 = _scope56;
			NameScope nameScope59 = _scope57;
			NameScope nameScope60 = _scope58;
			NameScope nameScope61 = _scope59;
			NameScope nameScope62 = _scope60;
			NameScope nameScope63 = _scope61;
			NameScope nameScope64 = _scope62;
			NameScope nameScope65 = _scope63;
			NameScope nameScope66 = _scope64;
			NameScope nameScope67 = _scope65;
			NameScope nameScope68 = _scope66;
			NameScope nameScope69 = _scope67;
			NameScope nameScope70 = _scope68;
			NameScope nameScope71 = _scope69;
			NameScope nameScope72 = _scope70;
			NameScope nameScope73 = _scope71;
			NameScope nameScope74 = _scope72;
			NameScope nameScope75 = _scope73;
			NameScope nameScope76 = _scope74;
			NameScope nameScope77 = _scope75;
			NameScope nameScope78 = _scope76;
			NameScope nameScope79 = _scope77;
			NameScope nameScope80 = _scope78;
			NameScope nameScope81 = _scope79;
			NameScope nameScope82 = _scope80;
			NameScope nameScope83 = _scope81;
			NameScope nameScope84 = _scope82;
			NameScope nameScope85 = _scope83;
			NameScope nameScope86 = _scope84;
			NameScope nameScope87 = _scope85;
			NameScope nameScope88 = _scope86;
			NameScope nameScope89 = _scope87;
			NameScope nameScope90 = _scope88;
			NameScope nameScope91 = _scope89;
			NameScope nameScope92 = _scope90;
			NameScope nameScope93 = _scope91;
			NameScope nameScope94 = _scope92;
			NameScope nameScope95 = _scope93;
			NameScope nameScope96 = _scope94;
			NameScope nameScope97 = _scope95;
			NameScope nameScope98 = _scope96;
			NameScope nameScope99 = _scope97;
			NameScope nameScope100 = _scope98;
			NameScope nameScope101 = _scope99;
			NameScope nameScope102 = _scope100;
			NameScope nameScope103 = _scope101;
			NameScope nameScope104 = _scope102;
			NameScope nameScope105 = _scope103;
			NameScope nameScope106 = _scope104;
			NameScope nameScope107 = _scope105;
			NameScope nameScope108 = _scope106;
			NameScope nameScope109 = _scope107;
			NameScope nameScope110 = _scope108;
			NameScope nameScope111 = _scope109;
			NameScope nameScope112 = _scope110;
			NameScope nameScope113 = _scope111;
			NameScope nameScope114 = _scope112;
			NameScope nameScope115 = _scope113;
			NameScope nameScope116 = _scope114;
			NameScope nameScope117 = _scope115;
			NameScope nameScope118 = _scope116;
			NameScope nameScope119 = _scope117;
			NameScope nameScope120 = _scope118;
			NameScope nameScope121 = _scope119;
			NameScope nameScope122 = _scope120;
			NameScope nameScope123 = _scope121;
			NameScope nameScope124 = _scope122;
			NameScope nameScope125 = _scope123;
			NameScope nameScope126 = _scope124;
			NameScope nameScope127 = _scope125;
			NameScope nameScope128 = _scope126;
			NameScope nameScope129 = _scope127;
			NameScope nameScope130 = _scope128;
			NameScope nameScope131 = _scope129;
			NameScope nameScope132 = _scope130;
			NameScope nameScope133 = _scope131;
			NameScope nameScope134 = _scope132;
			NameScope nameScope135 = _scope133;
			NameScope nameScope136 = _scope134;
			NameScope nameScope137 = _scope135;
			NameScope nameScope138 = _scope136;
			NameScope nameScope139 = _scope137;
			NameScope nameScope140 = _scope138;
			NameScope nameScope141 = _scope139;
			NameScope nameScope142 = _scope140;
			NameScope nameScope143 = _scope141;
			NameScope nameScope144 = _scope142;
			BindingExtension bindingExtension5 = new BindingExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension8 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			Border border = new Border();
			NameScope value = new NameScope();
			NameScope.SetNameScope(border, value);
			label2.transientNamescope = value;
			formattedString.transientNamescope = value;
			span.transientNamescope = value;
			span2.transientNamescope = value;
			span3.transientNamescope = value;
			border.SetValue(View.MarginProperty, new Thickness(0.0));
			border.SetValue(Border.PaddingProperty, new Thickness(0.0));
			bindingExtension5.Path = "Series.Fill";
			XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
			Type? typeFromHandle34 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
			xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver5.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
			xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver5.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver5.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider47.Add(typeFromHandle34, new XamlTypeResolver(xmlNamespaceResolver5, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_28).Assembly));
			BindingBase binding18 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider47);
			border.SetBinding(VisualElement.BackgroundProperty, binding18);
			label2.SetValue(Label.FontSizeProperty, 12.0);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension6.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
			Type? typeFromHandle35 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
			xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver6.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
			xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver6.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver6.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider48.Add(typeFromHandle35, new XamlTypeResolver(xmlNamespaceResolver6, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_28).Assembly));
			BindingBase binding19 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider48);
			label2.SetBinding(Label.TextProperty, binding19);
			label2.SetValue(Label.TextColorProperty, Colors.White);
			bindingExtension7.Path = "Series.Label";
			XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
			Type? typeFromHandle36 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
			xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver7.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
			xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver7.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver7.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver7.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider49.Add(typeFromHandle36, new XamlTypeResolver(xmlNamespaceResolver7, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_28).Assembly));
			BindingBase binding20 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider49);
			span.SetBinding(Span.TextProperty, binding20);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, ": ");
			formattedString.Spans.Add(span2);
			bindingExtension8.StringFormat = "{0:0.####}";
			bindingExtension8.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider50 = new XamlServiceProvider();
			Type? typeFromHandle37 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
			xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver8.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
			xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver8.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver8.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver8.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider50.Add(typeFromHandle37, new XamlTypeResolver(xmlNamespaceResolver8, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_28).Assembly));
			BindingBase binding21 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider50);
			span3.SetBinding(Span.TextProperty, binding21);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			border.SetValue(Border.ContentProperty, label2);
			return border;
		};
		separateChartControl.Resources.Add("trackballLabelTemplate", dataTemplate);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)));
		label.SetValue(Grid.RowProperty, 0);
		staticResourceExtension.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = grid;
		array2[2] = separateChartControl;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 13)));
		object obj2 = staticResourceExtension31.ProvideValue(xamlServiceProvider);
		label.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		bindingExtension.Path = "NameWithUnits";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
		xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(SeparateChartControl).Assembly));
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		label.SetBinding(Label.TextProperty, binding);
		grid.Children.Add(label);
		sfCartesianChart.SetValue(Grid.RowProperty, 1);
		sfCartesianChart.Scroll += separateChartControl.SfCartesianChart_Scroll;
		sfCartesianChart.ZoomEnd += separateChartControl.SfCartesianChart_ZoomEnd;
		numericalAxis.SetValue(ChartAxis.EdgeLabelsDrawingModeProperty, EdgeLabelsDrawingMode.Center);
		numericalAxis.SetValue(ChartAxis.LabelsIntersectActionProperty, AxisLabelsIntersectAction.Wrap);
		numericalAxis.SetValue(NumericalAxis.RangePaddingProperty, NumericalPadding.None);
		staticResourceExtension2.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = chartAxisLabelStyle;
		array3[1] = numericalAxis;
		array3[2] = sfCartesianChart;
		array3[3] = grid;
		array3[4] = separateChartControl;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, ChartLabelStyle.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 29)));
		object obj4 = staticResourceExtension32.ProvideValue(xamlServiceProvider3);
		chartAxisLabelStyle.SetValue(ChartLabelStyle.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		chartAxisLabelStyle.SetValue(ChartLabelStyle.LabelFormatProperty, "0.####");
		staticResourceExtension3.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = appThemeBindingExtension;
		array4[1] = chartAxisLabelStyle;
		array4[2] = numericalAxis;
		array4[3] = sfCartesianChart;
		array4[4] = grid;
		array4[5] = separateChartControl;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(52, 29)));
		object dark = staticResourceExtension33.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension4.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = appThemeBindingExtension;
		array5[1] = chartAxisLabelStyle;
		array5[2] = numericalAxis;
		array5[3] = sfCartesianChart;
		array5[4] = grid;
		array5[5] = separateChartControl;
		object obj6;
		xamlServiceProvider5.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(52, 29)));
		object light = staticResourceExtension34.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(52, 29)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		chartAxisLabelStyle.SetBinding(ChartLabelStyle.TextColorProperty, binding2);
		numericalAxis.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle);
		staticResourceExtension5.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = appThemeBindingExtension2;
		array6[1] = chartLineStyle;
		array6[2] = numericalAxis;
		array6[3] = sfCartesianChart;
		array6[4] = grid;
		array6[5] = separateChartControl;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 49)));
		object dark2 = staticResourceExtension35.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension6.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = appThemeBindingExtension2;
		array7[1] = chartLineStyle;
		array7[2] = numericalAxis;
		array7[3] = sfCartesianChart;
		array7[4] = grid;
		array7[5] = separateChartControl;
		object obj8;
		xamlServiceProvider8.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 49)));
		object light2 = staticResourceExtension36.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle, ChartLineStyle.StrokeProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 49)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
		chartLineStyle.SetBinding(ChartLineStyle.StrokeProperty, binding3);
		chartLineStyle.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle);
		staticResourceExtension7.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 6];
		array8[0] = appThemeBindingExtension3;
		array8[1] = chartLineStyle2;
		array8[2] = numericalAxis;
		array8[3] = sfCartesianChart;
		array8[4] = grid;
		array8[5] = separateChartControl;
		object obj9;
		xamlServiceProvider10.Add(typeFromHandle8, obj9 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 49)));
		object dark3 = staticResourceExtension37.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension8.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = appThemeBindingExtension3;
		array9[1] = chartLineStyle2;
		array9[2] = numericalAxis;
		array9[3] = sfCartesianChart;
		array9[4] = grid;
		array9[5] = separateChartControl;
		object obj10;
		xamlServiceProvider11.Add(typeFromHandle9, obj10 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 49)));
		object light3 = staticResourceExtension38.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle2, ChartLineStyle.StrokeProperty));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 49)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider12);
		chartLineStyle2.SetBinding(ChartLineStyle.StrokeProperty, binding4);
		chartLineStyle2.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle2);
		staticResourceExtension9.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 6];
		array10[0] = appThemeBindingExtension4;
		array10[1] = chartAxisTickStyle;
		array10[2] = numericalAxis;
		array10[3] = sfCartesianChart;
		array10[4] = grid;
		array10[5] = separateChartControl;
		object obj11;
		xamlServiceProvider13.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 53)));
		object dark4 = staticResourceExtension39.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension10.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 6];
		array11[0] = appThemeBindingExtension4;
		array11[1] = chartAxisTickStyle;
		array11[2] = numericalAxis;
		array11[3] = sfCartesianChart;
		array11[4] = grid;
		array11[5] = separateChartControl;
		object obj12;
		xamlServiceProvider14.Add(typeFromHandle11, obj12 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 53)));
		object light4 = staticResourceExtension40.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 53)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider15);
		chartAxisTickStyle.SetBinding(ChartAxisTickStyle.StrokeProperty, binding5);
		chartAxisTickStyle.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle);
		staticResourceExtension11.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 6];
		array12[0] = appThemeBindingExtension5;
		array12[1] = chartAxisTickStyle2;
		array12[2] = numericalAxis;
		array12[3] = sfCartesianChart;
		array12[4] = grid;
		array12[5] = separateChartControl;
		object obj13;
		xamlServiceProvider16.Add(typeFromHandle12, obj13 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 53)));
		object dark5 = staticResourceExtension41.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension5.Dark = dark5;
		staticResourceExtension12.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 6];
		array13[0] = appThemeBindingExtension5;
		array13[1] = chartAxisTickStyle2;
		array13[2] = numericalAxis;
		array13[3] = sfCartesianChart;
		array13[4] = grid;
		array13[5] = separateChartControl;
		object obj14;
		xamlServiceProvider17.Add(typeFromHandle13, obj14 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 53)));
		object light5 = staticResourceExtension42.ProvideValue(xamlServiceProvider17);
		appThemeBindingExtension5.Light = light5;
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		xamlServiceProvider18.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle2, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 53)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider18);
		chartAxisTickStyle2.SetBinding(ChartAxisTickStyle.StrokeProperty, binding6);
		chartAxisTickStyle2.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle2);
		staticResourceExtension13.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 6];
		array14[0] = appThemeBindingExtension6;
		array14[1] = chartLineStyle3;
		array14[2] = numericalAxis;
		array14[3] = sfCartesianChart;
		array14[4] = grid;
		array14[5] = separateChartControl;
		object obj15;
		xamlServiceProvider19.Add(typeFromHandle14, obj15 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 49)));
		object dark6 = staticResourceExtension43.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension14.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 6];
		array15[0] = appThemeBindingExtension6;
		array15[1] = chartLineStyle3;
		array15[2] = numericalAxis;
		array15[3] = sfCartesianChart;
		array15[4] = grid;
		array15[5] = separateChartControl;
		object obj16;
		xamlServiceProvider20.Add(typeFromHandle15, obj16 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 49)));
		object light6 = staticResourceExtension44.ProvideValue(xamlServiceProvider20);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		xamlServiceProvider21.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle3, ChartLineStyle.StrokeProperty));
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 49)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider21);
		chartLineStyle3.SetBinding(ChartLineStyle.StrokeProperty, binding7);
		chartLineStyle3.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle3);
		sfCartesianChart.YAxes.Add(numericalAxis);
		numericalAxis2.SetValue(ChartAxis.EnableAutoIntervalOnZoomingProperty, true);
		numericalAxis2.LabelCreated += separateChartControl.NumericalAxis_LabelCreated;
		staticResourceExtension15.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 6];
		array16[0] = appThemeBindingExtension7;
		array16[1] = chartLineStyle4;
		array16[2] = numericalAxis2;
		array16[3] = sfCartesianChart;
		array16[4] = grid;
		array16[5] = separateChartControl;
		object obj17;
		xamlServiceProvider22.Add(typeFromHandle16, obj17 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 49)));
		object dark7 = staticResourceExtension45.ProvideValue(xamlServiceProvider22);
		appThemeBindingExtension7.Dark = dark7;
		staticResourceExtension16.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 6];
		array17[0] = appThemeBindingExtension7;
		array17[1] = chartLineStyle4;
		array17[2] = numericalAxis2;
		array17[3] = sfCartesianChart;
		array17[4] = grid;
		array17[5] = separateChartControl;
		object obj18;
		xamlServiceProvider23.Add(typeFromHandle17, obj18 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 49)));
		object light7 = staticResourceExtension46.ProvideValue(xamlServiceProvider23);
		appThemeBindingExtension7.Light = light7;
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		xamlServiceProvider24.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle4, ChartLineStyle.StrokeProperty));
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 49)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider24);
		chartLineStyle4.SetBinding(ChartLineStyle.StrokeProperty, binding8);
		chartLineStyle4.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis2.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle4);
		staticResourceExtension17.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 5];
		array18[0] = chartAxisLabelStyle2;
		array18[1] = numericalAxis2;
		array18[2] = sfCartesianChart;
		array18[3] = grid;
		array18[4] = separateChartControl;
		object obj19;
		xamlServiceProvider25.Add(typeFromHandle18, obj19 = new SimpleValueTargetProvider(array18, ChartLabelStyle.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(81, 54)));
		object obj20 = staticResourceExtension47.ProvideValue(xamlServiceProvider25);
		chartAxisLabelStyle2.SetValue(ChartLabelStyle.FontSizeProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? ((object)(double)obj20) : obj20);
		staticResourceExtension18.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 6];
		array19[0] = appThemeBindingExtension8;
		array19[1] = chartAxisLabelStyle2;
		array19[2] = numericalAxis2;
		array19[3] = sfCartesianChart;
		array19[4] = grid;
		array19[5] = separateChartControl;
		object obj21;
		xamlServiceProvider26.Add(typeFromHandle19, obj21 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(81, 95)));
		object dark8 = staticResourceExtension48.ProvideValue(xamlServiceProvider26);
		appThemeBindingExtension8.Dark = dark8;
		staticResourceExtension19.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 6];
		array20[0] = appThemeBindingExtension8;
		array20[1] = chartAxisLabelStyle2;
		array20[2] = numericalAxis2;
		array20[3] = sfCartesianChart;
		array20[4] = grid;
		array20[5] = separateChartControl;
		object obj22;
		xamlServiceProvider27.Add(typeFromHandle20, obj22 = new SimpleValueTargetProvider(array20, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(81, 95)));
		object light8 = staticResourceExtension49.ProvideValue(xamlServiceProvider27);
		appThemeBindingExtension8.Light = light8;
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		xamlServiceProvider28.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle2, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(81, 95)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider28);
		chartAxisLabelStyle2.SetBinding(ChartLabelStyle.TextColorProperty, binding9);
		numericalAxis2.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle2);
		staticResourceExtension20.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 6];
		array21[0] = appThemeBindingExtension9;
		array21[1] = chartLineStyle5;
		array21[2] = numericalAxis2;
		array21[3] = sfCartesianChart;
		array21[4] = grid;
		array21[5] = separateChartControl;
		object obj23;
		xamlServiceProvider29.Add(typeFromHandle21, obj23 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider29.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(84, 49)));
		object dark9 = staticResourceExtension50.ProvideValue(xamlServiceProvider29);
		appThemeBindingExtension9.Dark = dark9;
		staticResourceExtension21.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 6];
		array22[0] = appThemeBindingExtension9;
		array22[1] = chartLineStyle5;
		array22[2] = numericalAxis2;
		array22[3] = sfCartesianChart;
		array22[4] = grid;
		array22[5] = separateChartControl;
		object obj24;
		xamlServiceProvider30.Add(typeFromHandle22, obj24 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(84, 49)));
		object light9 = staticResourceExtension51.ProvideValue(xamlServiceProvider30);
		appThemeBindingExtension9.Light = light9;
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		xamlServiceProvider31.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle5, ChartLineStyle.StrokeProperty));
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(84, 49)));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider31);
		chartLineStyle5.SetBinding(ChartLineStyle.StrokeProperty, binding10);
		chartLineStyle5.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle5);
		staticResourceExtension22.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 6];
		array23[0] = appThemeBindingExtension10;
		array23[1] = chartLineStyle6;
		array23[2] = numericalAxis2;
		array23[3] = sfCartesianChart;
		array23[4] = grid;
		array23[5] = separateChartControl;
		object obj25;
		xamlServiceProvider32.Add(typeFromHandle23, obj25 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider32.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 49)));
		object dark10 = staticResourceExtension52.ProvideValue(xamlServiceProvider32);
		appThemeBindingExtension10.Dark = dark10;
		staticResourceExtension23.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 6];
		array24[0] = appThemeBindingExtension10;
		array24[1] = chartLineStyle6;
		array24[2] = numericalAxis2;
		array24[3] = sfCartesianChart;
		array24[4] = grid;
		array24[5] = separateChartControl;
		object obj26;
		xamlServiceProvider33.Add(typeFromHandle24, obj26 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 49)));
		object light10 = staticResourceExtension53.ProvideValue(xamlServiceProvider33);
		appThemeBindingExtension10.Light = light10;
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		xamlServiceProvider34.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle6, ChartLineStyle.StrokeProperty));
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 49)));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider34);
		chartLineStyle6.SetBinding(ChartLineStyle.StrokeProperty, binding11);
		chartLineStyle6.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle6);
		staticResourceExtension24.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 6];
		array25[0] = appThemeBindingExtension11;
		array25[1] = chartAxisTickStyle3;
		array25[2] = numericalAxis2;
		array25[3] = sfCartesianChart;
		array25[4] = grid;
		array25[5] = separateChartControl;
		object obj27;
		xamlServiceProvider35.Add(typeFromHandle25, obj27 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider35.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 53)));
		object dark11 = staticResourceExtension54.ProvideValue(xamlServiceProvider35);
		appThemeBindingExtension11.Dark = dark11;
		staticResourceExtension25.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 6];
		array26[0] = appThemeBindingExtension11;
		array26[1] = chartAxisTickStyle3;
		array26[2] = numericalAxis2;
		array26[3] = sfCartesianChart;
		array26[4] = grid;
		array26[5] = separateChartControl;
		object obj28;
		xamlServiceProvider36.Add(typeFromHandle26, obj28 = new SimpleValueTargetProvider(array26, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider36.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 53)));
		object light11 = staticResourceExtension55.ProvideValue(xamlServiceProvider36);
		appThemeBindingExtension11.Light = light11;
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		xamlServiceProvider37.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle3, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 53)));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider37);
		chartAxisTickStyle3.SetBinding(ChartAxisTickStyle.StrokeProperty, binding12);
		chartAxisTickStyle3.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle3);
		staticResourceExtension26.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 6];
		array27[0] = appThemeBindingExtension12;
		array27[1] = chartAxisTickStyle4;
		array27[2] = numericalAxis2;
		array27[3] = sfCartesianChart;
		array27[4] = grid;
		array27[5] = separateChartControl;
		object obj29;
		xamlServiceProvider38.Add(typeFromHandle27, obj29 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider38.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 53)));
		object dark12 = staticResourceExtension56.ProvideValue(xamlServiceProvider38);
		appThemeBindingExtension12.Dark = dark12;
		staticResourceExtension27.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 6];
		array28[0] = appThemeBindingExtension12;
		array28[1] = chartAxisTickStyle4;
		array28[2] = numericalAxis2;
		array28[3] = sfCartesianChart;
		array28[4] = grid;
		array28[5] = separateChartControl;
		object obj30;
		xamlServiceProvider39.Add(typeFromHandle28, obj30 = new SimpleValueTargetProvider(array28, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider39.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider39.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 53)));
		object light12 = staticResourceExtension57.ProvideValue(xamlServiceProvider39);
		appThemeBindingExtension12.Light = light12;
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		xamlServiceProvider40.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle4, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 53)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider40);
		chartAxisTickStyle4.SetBinding(ChartAxisTickStyle.StrokeProperty, binding13);
		chartAxisTickStyle4.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle4);
		sfCartesianChart.XAxes.Add(numericalAxis2);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnableDirectionalZoomingProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnablePanningProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnablePinchZoomingProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.ZoomModeProperty, ZoomMode.X);
		sfCartesianChart.SetValue(SfCartesianChart.ZoomPanBehaviorProperty, chartZoomPanBehavior);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ActivationModeProperty, ChartTrackballActivationMode.LongPress);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.DisplayModeProperty, LabelDisplayMode.NearestPoint);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowLabelProperty, true);
		staticResourceExtension28.Key = "DarkChartLineSecondary";
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
		{
			Key = "DarkChartLineSecondary"
		};
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 6];
		array29[0] = appThemeBindingExtension13;
		array29[1] = chartLineStyle7;
		array29[2] = chartTrackballBehavior;
		array29[3] = sfCartesianChart;
		array29[4] = grid;
		array29[5] = separateChartControl;
		object obj31;
		xamlServiceProvider41.Add(typeFromHandle29, obj31 = new SimpleValueTargetProvider(array29, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider41.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider41.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider41.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(125, 49)));
		object dark13 = staticResourceExtension58.ProvideValue(xamlServiceProvider41);
		appThemeBindingExtension13.Dark = dark13;
		staticResourceExtension29.Key = "LightChartLineSecondary";
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension
		{
			Key = "LightChartLineSecondary"
		};
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 6];
		array30[0] = appThemeBindingExtension13;
		array30[1] = chartLineStyle7;
		array30[2] = chartTrackballBehavior;
		array30[3] = sfCartesianChart;
		array30[4] = grid;
		array30[5] = separateChartControl;
		object obj32;
		xamlServiceProvider42.Add(typeFromHandle30, obj32 = new SimpleValueTargetProvider(array30, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, separateChartControl));
		xamlServiceProvider42.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider42.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(125, 49)));
		object light13 = staticResourceExtension59.ProvideValue(xamlServiceProvider42);
		appThemeBindingExtension13.Light = light13;
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		xamlServiceProvider43.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle7, ChartLineStyle.StrokeProperty));
		xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(125, 49)));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider43);
		chartLineStyle7.SetBinding(ChartLineStyle.StrokeProperty, binding14);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.LineStyleProperty, chartLineStyle7);
		sfCartesianChart.SetValue(SfCartesianChart.TrackballBehaviorProperty, chartTrackballBehavior);
		sfCartesianChart.SetValue(ChartBase.TooltipBehaviorProperty, chartTooltipBehavior);
		fastLineSeries.SetValue(CartesianSeries.EmptyPointModeProperty, EmptyPointMode.Zero);
		fastLineSeries.SetValue(ChartSeries.EnableTooltipProperty, true);
		bindingExtension2.Path = "Elements";
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
		xamlServiceProvider44.Add(typeFromHandle31, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SeparateChartControl).Assembly));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider44);
		fastLineSeries.SetBinding(ChartSeries.ItemsSourceProperty, binding15);
		bindingExtension3.Path = "ShortName";
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
		xamlServiceProvider45.Add(typeFromHandle32, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SeparateChartControl).Assembly));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider45);
		fastLineSeries.SetBinding(CartesianSeries.LabelProperty, binding16);
		bindingExtension4.Path = "Brushes";
		XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("chart", "clr-namespace:CarScannerMaui.Controls.FastChart");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver4.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
		xamlServiceProvider46.Add(typeFromHandle33, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SeparateChartControl).Assembly));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider46);
		fastLineSeries.SetBinding(ChartSeries.PaletteBrushesProperty, binding17);
		staticResourceExtension30.Key = "trackballLabelTemplate";
		fastLineSeries.SetValue(CartesianSeries.TrackballLabelTemplateProperty, dataTemplate);
		fastLineSeries.SetValue(ChartSeries.XBindingPathProperty, "SecondsAdded");
		fastLineSeries.SetValue(XYDataSeries.YBindingPathProperty, "Value");
		dataPointSelectionBehavior.SetValue(ChartSelectionBehavior.SelectionBrushProperty, new SolidColorBrush(new Color(49f / 255f, 74f / 255f, 110f / 255f, 1f)));
		fastLineSeries.SetValue(ChartSeries.SelectionBehaviorProperty, dataPointSelectionBehavior);
		((Collection<ChartSeries>)sfCartesianChart.GetValue(SfCartesianChart.SeriesProperty)).Add((ChartSeries)fastLineSeries);
		grid.Children.Add(sfCartesianChart);
		separateChartControl.SetValue(ContentView.ContentProperty, grid);
	}
}
