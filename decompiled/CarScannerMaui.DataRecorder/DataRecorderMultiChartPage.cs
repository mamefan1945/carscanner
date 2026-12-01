using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.PlatformAdapters;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Charts;

namespace CarScannerMaui.DataRecorder;

[XamlFilePath("DataRecorder\\DataRecorderMultiChartPage.xaml")]
public class DataRecorderMultiChartPage : AutoAdjustableContentPage, IQueryAttributable
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_25
	{
		internal object[] parentValues;

		internal DataRecorderMultiChartPage root;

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

		internal NameScope _scope143;

		internal NameScope _scope144;

		internal NameScope _scope145;

		internal NameScope _scope146;

		internal NameScope _scope147;

		internal NameScope _scope148;

		internal NameScope _scope149;

		internal NameScope _scope150;

		internal NameScope _scope151;

		internal NameScope _scope152;

		internal NameScope _scope153;

		internal NameScope _scope154;

		internal NameScope _scope155;

		internal NameScope _scope156;

		internal NameScope _scope157;

		internal NameScope _scope158;

		internal NameScope _scope159;

		internal NameScope _scope160;

		internal NameScope _scope161;

		internal NameScope _scope162;

		internal NameScope _scope163;

		internal NameScope _scope164;

		internal NameScope _scope165;

		internal NameScope _scope166;

		internal NameScope _scope167;

		internal NameScope _scope168;

		internal NameScope _scope169;

		internal NameScope _scope170;

		internal NameScope _scope171;

		internal NameScope _scope172;

		internal NameScope _scope173;

		internal NameScope _scope174;

		internal NameScope _scope175;

		internal NameScope _scope176;

		internal NameScope _scope177;

		internal NameScope _scope178;

		internal NameScope _scope179;

		internal NameScope _scope180;

		internal NameScope _scope181;

		internal NameScope _scope182;

		internal NameScope _scope183;

		internal NameScope _scope184;

		internal NameScope _scope185;

		internal NameScope _scope186;

		internal NameScope _scope187;

		internal NameScope _scope188;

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
			NameScope nameScope144 = _scope143;
			NameScope nameScope145 = _scope144;
			NameScope nameScope146 = _scope145;
			NameScope nameScope147 = _scope146;
			NameScope nameScope148 = _scope147;
			NameScope nameScope149 = _scope148;
			NameScope nameScope150 = _scope149;
			NameScope nameScope151 = _scope150;
			NameScope nameScope152 = _scope151;
			NameScope nameScope153 = _scope152;
			NameScope nameScope154 = _scope153;
			NameScope nameScope155 = _scope154;
			NameScope nameScope156 = _scope155;
			NameScope nameScope157 = _scope156;
			NameScope nameScope158 = _scope157;
			NameScope nameScope159 = _scope158;
			NameScope nameScope160 = _scope159;
			NameScope nameScope161 = _scope160;
			NameScope nameScope162 = _scope161;
			NameScope nameScope163 = _scope162;
			NameScope nameScope164 = _scope163;
			NameScope nameScope165 = _scope164;
			NameScope nameScope166 = _scope165;
			NameScope nameScope167 = _scope166;
			NameScope nameScope168 = _scope167;
			NameScope nameScope169 = _scope168;
			NameScope nameScope170 = _scope169;
			NameScope nameScope171 = _scope170;
			NameScope nameScope172 = _scope171;
			NameScope nameScope173 = _scope172;
			NameScope nameScope174 = _scope173;
			NameScope nameScope175 = _scope174;
			NameScope nameScope176 = _scope175;
			NameScope nameScope177 = _scope176;
			NameScope nameScope178 = _scope177;
			NameScope nameScope179 = _scope178;
			NameScope nameScope180 = _scope179;
			NameScope nameScope181 = _scope180;
			NameScope nameScope182 = _scope181;
			NameScope nameScope183 = _scope182;
			NameScope nameScope184 = _scope183;
			NameScope nameScope185 = _scope184;
			NameScope nameScope186 = _scope185;
			NameScope nameScope187 = _scope186;
			NameScope nameScope188 = _scope187;
			NameScope nameScope189 = _scope188;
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
			NameScope nameScope190 = new NameScope();
			NameScope.SetNameScope(border, nameScope190);
			label.transientNamescope = nameScope190;
			formattedString.transientNamescope = nameScope190;
			span.transientNamescope = nameScope190;
			span2.transientNamescope = nameScope190;
			span3.transientNamescope = nameScope190;
			border.SetValue(View.MarginProperty, new Thickness(0.0));
			border.SetValue(Border.PaddingProperty, new Thickness(0.0));
			bindingExtension.Path = "Series.Fill";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_25).Assembly));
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
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_25).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
			label.SetBinding(Label.TextProperty, binding2);
			label.SetValue(Label.TextColorProperty, Colors.White);
			bindingExtension3.Path = "Series.Label";
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_25).Assembly));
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
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver4.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver4.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_25).Assembly));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider4);
			span3.SetBinding(Span.TextProperty, binding4);
			formattedString.Spans.Add(span3);
			label.SetValue(Label.FormattedTextProperty, formattedString);
			border.SetValue(Border.ContentProperty, label);
			return border;
		}
	}

	private volatile bool pageLoadStarted;

	private volatile bool pageLoadFinished;

	private CancellationTokenSource _legendCts;

	private bool _isUnloading;

	private IDataRecordContainer Container;

	private ToolbarItem zoomModeButton;

	private ZoomMode _ZoomMode;

	private Queue<Color> chartColors = new Queue<Color>(new Color[25]
	{
		Color.FromArgb("#F44336"),
		Color.FromArgb("#2962FF"),
		Color.FromArgb("#43A047"),
		Color.FromArgb("#00ACC1"),
		Color.FromArgb("#6D4C41"),
		Color.FromArgb("#8E24AA"),
		Color.FromArgb("#FFB300"),
		Color.FromArgb("#C0CA33"),
		Color.FromArgb("#757575"),
		Color.FromArgb("#5E35B1"),
		Color.FromArgb("#3949AB"),
		Color.FromArgb("#1E88E5"),
		Color.FromArgb("#039BE5"),
		Color.FromArgb("#00897B"),
		Color.FromArgb("#7CB342"),
		Color.FromArgb("#FDD835"),
		Color.FromArgb("#FB8C00"),
		Color.FromArgb("#F4511E"),
		Color.FromArgb("#546E7A"),
		Color.FromArgb("#00C853"),
		Color.FromArgb("#AA00FF"),
		Color.FromArgb("#6200EA"),
		Color.FromArgb("#0091EA"),
		Color.FromArgb("#00B8D4"),
		Color.FromArgb("#D81B60")
	});

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SfCartesianChart chart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis leftAxis;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis rightAxis;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis xaxis;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ChartLegend legend;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ChartZoomPanBehavior zoomPanBehave;

	public ZoomMode ZoomMode
	{
		get
		{
			return _ZoomMode;
		}
		set
		{
			if (_ZoomMode != value)
			{
				_ZoomMode = value;
				OnPropertyChanged("ZoomMode");
			}
		}
	}

	public DataRecorderMultiChartPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMultiChartPage.xaml.cs", 15);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMultiChartPage.xaml.cs", 28);
		Container = NavigationArgumentReader.GetRequired<IDataRecordContainer>(query);
		Title = Container.Title;
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoadStarted)
		{
			pageLoadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMultiChartPage.xaml.cs", 42);
			if (OperatingSystem.IsIOS())
			{
				PlatformHelper.IOSService.PopGestureEnabled = false;
			}
			InitializeComponent();
			Title = Container.Title;
			zoomModeButton = new ToolbarItem("X", "", ChangeZoomMode);
			ToolbarItems.Add(zoomModeButton);
			ToolbarItems.Add(new ToolbarItem("", "toolbar_legend.png", () =>
			{
				if (!_isUnloading && chart?.Handler != null)
				{
					legend.IsVisible = !legend.IsVisible;
				}
			}));
			List<DataRecord> list = Container.Records.Where((DataRecord dataRecord) => dataRecord.IsSelected).ToList();
			if (list.Select((DataRecord dataRecord) => dataRecord.Units).Distinct().Count() == 2)
			{
				BuildInterfaceFor2Units(Container, list);
			}
			else
			{
				BuildInterfaceForManyUnits(Container, list);
			}
			pageLoadFinished = true;
			ContentPage_SizeChanged(this, EventArgs.Empty);
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		if (OperatingSystem.IsIOS())
		{
			PlatformHelper.IOSService.PopGestureEnabled = true;
		}
		base.OnNavigatedFrom(args);
	}

	private void ChangeZoomMode()
	{
		switch (ZoomMode)
		{
		case ZoomMode.X:
			ZoomMode = ZoomMode.Y;
			break;
		case ZoomMode.Y:
			ZoomMode = ZoomMode.XY;
			break;
		case ZoomMode.XY:
			ZoomMode = ZoomMode.X;
			break;
		}
		zoomModeButton.Text = ZoomMode.ToString();
		zoomPanBehave.ZoomMode = ZoomMode;
	}

	protected override void OnDisappearing()
	{
		LifecycleLogger.LogFire("OnDisappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMultiChartPage.xaml.cs", 118);
		_isUnloading = true;
		try
		{
			if (legend != null)
			{
				legend.ToggleSeriesVisibility = false;
			}
			if (chart != null)
			{
				chart.InputTransparent = true;
			}
			chart?.Series?.Clear();
			chart.ZoomPanBehavior = null;
			chart.TrackballBehavior = null;
			BindingContext = null;
		}
		catch
		{
		}
		base.OnDisappearing();
	}

	private void BuildInterfaceFor2Units(IDataRecordContainer Recorder, List<DataRecord> visibleCollection)
	{
		DataTemplate trackballLabelTemplate = (DataTemplate)Resources["trackballLabelTemplate"];
		UnitsHelper.Units[] array = visibleCollection.Select((DataRecord dataRecord) => dataRecord.Units).Distinct().ToArray();
		UnitsHelper.Units leftUnit = array[0];
		UnitsHelper.Units rightUnit = array[1];
		List<DataRecord> list = visibleCollection.Where((DataRecord dataRecord) => dataRecord.Units == leftUnit).ToList();
		visibleCollection.Where((DataRecord dataRecord) => dataRecord.Units == rightUnit).ToList();
		ChartAxisTitle chartAxisTitle = new ChartAxisTitle
		{
			Text = UnitsHelper.GetCaption(leftUnit),
			Margin = new Thickness(1.0, 0.0, 0.0, 0.0),
			FontAttributes = FontAttributes.Bold,
			FontSize = (double)Application.Current.Resources["NormalFontSize"]
		};
		chartAxisTitle.SetAppThemeColor(ChartLabelStyle.TextColorProperty, (Color)Application.Current.Resources["LightChartText"], (Color)Application.Current.Resources["DarkChartText"]);
		ChartAxisTitle chartAxisTitle2 = new ChartAxisTitle
		{
			Text = UnitsHelper.GetCaption(rightUnit),
			Margin = new Thickness(0.0, 0.0, 1.0, 0.0),
			FontAttributes = FontAttributes.Bold,
			FontSize = (double)Application.Current.Resources["NormalFontSize"]
		};
		chartAxisTitle2.SetAppThemeColor(ChartLabelStyle.TextColorProperty, (Color)Application.Current.Resources["LightChartText"], (Color)Application.Current.Resources["DarkChartText"]);
		leftAxis.Title = chartAxisTitle;
		rightAxis.Title = chartAxisTitle2;
		rightAxis.IsVisible = true;
		if (chart.Series == null)
		{
			chart.Series = new ChartSeriesCollection();
		}
		foreach (DataRecord item in visibleCollection)
		{
			FastLineSeries fastLineSeries = new FastLineSeries
			{
				EmptyPointMode = EmptyPointMode.Zero,
				ItemsSource = item.Elements,
				XBindingPath = "SecondsAdded",
				YBindingPath = "Value",
				Label = item.ShortNameWithUnits,
				IsVisibleOnLegend = true,
				Fill = new SolidColorBrush(chartColors.Dequeue())
			};
			if (list.Contains(item))
			{
				fastLineSeries.YAxisName = "leftAxis";
			}
			else
			{
				fastLineSeries.YAxisName = "rightAxis";
			}
			fastLineSeries.TrackballLabelTemplate = trackballLabelTemplate;
			chart.Series.Add(fastLineSeries);
		}
		xaxis.Minimum = Recorder.TimeStarted.TimeOfDay.TotalSeconds;
	}

	private void BuildInterfaceForManyUnits(IDataRecordContainer Recorder, List<DataRecord> visibleCollection)
	{
		DataTemplate trackballLabelTemplate = (DataTemplate)Resources["trackballLabelTemplate"];
		if (chart.Series == null)
		{
			chart.Series = new ChartSeriesCollection();
		}
		chart.YAxes.Remove(rightAxis);
		foreach (DataRecord item2 in visibleCollection)
		{
			LineSeries item = new LineSeries
			{
				ItemsSource = item2.Elements,
				XBindingPath = "SecondsAdded",
				YBindingPath = "Value",
				Label = item2.ShortNameWithUnits,
				IsVisibleOnLegend = true,
				Fill = new SolidColorBrush(chartColors.Dequeue()),
				TrackballLabelTemplate = trackballLabelTemplate
			};
			chart.Series.Add(item);
		}
		xaxis.Minimum = Recorder.TimeStarted.TimeOfDay.TotalSeconds;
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

	private async void ContentPage_SizeChanged(object sender, EventArgs e)
	{
	}

	private void legend_LegendItemCreated(object sender, LegendItemEventArgs e)
	{
		if (e != null && e.LegendItem != null)
		{
			e.LegendItem.DisableBrush = Colors.Gray;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("chart")]
	[MemberNotNull("leftAxis")]
	[MemberNotNull("rightAxis")]
	[MemberNotNull("xaxis")]
	[MemberNotNull("legend")]
	[MemberNotNull("zoomPanBehave")]
	private void InitializeComponent()
	{
		DataTemplate dataTemplate = new DataTemplate();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle2 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle2 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle3 = new ChartLineStyle();
		NumericalAxis numericalAxis = new NumericalAxis();
		double num = double.MaxValue;
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle2 = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle4 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension9 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle5 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension10 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle3 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension11 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle4 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension12 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle6 = new ChartLineStyle();
		NumericalAxis numericalAxis2 = new NumericalAxis();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension13 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle7 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension14 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle3 = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension15 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle8 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension16 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle9 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension17 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle5 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension18 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle6 = new ChartAxisTickStyle();
		NumericalAxis numericalAxis3 = new NumericalAxis();
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension19 = new AppThemeBindingExtension();
		ChartLegendLabelStyle chartLegendLabelStyle = new ChartLegendLabelStyle();
		ChartLegend chartLegend = new ChartLegend();
		ChartZoomPanBehavior chartZoomPanBehavior = new ChartZoomPanBehavior();
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension20 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle10 = new ChartLineStyle();
		ChartTrackballBehavior chartTrackballBehavior = new ChartTrackballBehavior();
		SfCartesianChart sfCartesianChart = new SfCartesianChart();
		DataRecorderMultiChartPage dataRecorderMultiChartPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dataRecorderMultiChartPage = this) ?? new NameScope());
		NameScope.SetNameScope(dataRecorderMultiChartPage, nameScope);
		sfCartesianChart.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chart", (object)sfCartesianChart);
		if (sfCartesianChart.StyleId == null)
		{
			sfCartesianChart.StyleId = "chart";
		}
		numericalAxis.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("leftAxis", (object)numericalAxis);
		if (numericalAxis.StyleId == null)
		{
			numericalAxis.StyleId = "leftAxis";
		}
		chartAxisLabelStyle.transientNamescope = nameScope;
		chartLineStyle.transientNamescope = nameScope;
		chartLineStyle2.transientNamescope = nameScope;
		chartAxisTickStyle.transientNamescope = nameScope;
		chartAxisTickStyle2.transientNamescope = nameScope;
		chartLineStyle3.transientNamescope = nameScope;
		numericalAxis2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rightAxis", (object)numericalAxis2);
		if (numericalAxis2.StyleId == null)
		{
			numericalAxis2.StyleId = "rightAxis";
		}
		chartAxisLabelStyle2.transientNamescope = nameScope;
		chartLineStyle4.transientNamescope = nameScope;
		chartLineStyle5.transientNamescope = nameScope;
		chartAxisTickStyle3.transientNamescope = nameScope;
		chartAxisTickStyle4.transientNamescope = nameScope;
		chartLineStyle6.transientNamescope = nameScope;
		numericalAxis3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("xaxis", (object)numericalAxis3);
		if (numericalAxis3.StyleId == null)
		{
			numericalAxis3.StyleId = "xaxis";
		}
		chartLineStyle7.transientNamescope = nameScope;
		chartAxisLabelStyle3.transientNamescope = nameScope;
		chartLineStyle8.transientNamescope = nameScope;
		chartLineStyle9.transientNamescope = nameScope;
		chartAxisTickStyle5.transientNamescope = nameScope;
		chartAxisTickStyle6.transientNamescope = nameScope;
		chartLegend.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("legend", (object)chartLegend);
		if (chartLegend.StyleId == null)
		{
			chartLegend.StyleId = "legend";
		}
		chartLegendLabelStyle.transientNamescope = nameScope;
		chartZoomPanBehavior.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("zoomPanBehave", (object)chartZoomPanBehavior);
		if (chartZoomPanBehavior.StyleId == null)
		{
			chartZoomPanBehavior.StyleId = "zoomPanBehave";
		}
		chartTrackballBehavior.transientNamescope = nameScope;
		chartLineStyle10.transientNamescope = nameScope;
		chart = sfCartesianChart;
		leftAxis = numericalAxis;
		rightAxis = numericalAxis2;
		xaxis = numericalAxis3;
		legend = chartLegend;
		zoomPanBehave = chartZoomPanBehavior;
		dataRecorderMultiChartPage.SizeChanged += dataRecorderMultiChartPage.ContentPage_SizeChanged;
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
		NameScope _scope143 = nameScope;
		NameScope _scope144 = nameScope;
		NameScope _scope145 = nameScope;
		NameScope _scope146 = nameScope;
		NameScope _scope147 = nameScope;
		NameScope _scope148 = nameScope;
		NameScope _scope149 = nameScope;
		NameScope _scope150 = nameScope;
		NameScope _scope151 = nameScope;
		NameScope _scope152 = nameScope;
		NameScope _scope153 = nameScope;
		NameScope _scope154 = nameScope;
		NameScope _scope155 = nameScope;
		NameScope _scope156 = nameScope;
		NameScope _scope157 = nameScope;
		NameScope _scope158 = nameScope;
		NameScope _scope159 = nameScope;
		NameScope _scope160 = nameScope;
		NameScope _scope161 = nameScope;
		NameScope _scope162 = nameScope;
		NameScope _scope163 = nameScope;
		NameScope _scope164 = nameScope;
		NameScope _scope165 = nameScope;
		NameScope _scope166 = nameScope;
		NameScope _scope167 = nameScope;
		NameScope _scope168 = nameScope;
		NameScope _scope169 = nameScope;
		NameScope _scope170 = nameScope;
		NameScope _scope171 = nameScope;
		NameScope _scope172 = nameScope;
		NameScope _scope173 = nameScope;
		NameScope _scope174 = nameScope;
		NameScope _scope175 = nameScope;
		NameScope _scope176 = nameScope;
		NameScope _scope177 = nameScope;
		NameScope _scope178 = nameScope;
		NameScope _scope179 = nameScope;
		NameScope _scope180 = nameScope;
		NameScope _scope181 = nameScope;
		NameScope _scope182 = nameScope;
		NameScope _scope183 = nameScope;
		NameScope _scope184 = nameScope;
		NameScope _scope185 = nameScope;
		NameScope _scope186 = nameScope;
		NameScope _scope187 = nameScope;
		NameScope _scope188 = nameScope;
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = dataRecorderMultiChartPage;
		object[] parentValues = array;
		DataRecorderMultiChartPage root = dataRecorderMultiChartPage;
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
			NameScope nameScope145 = _scope143;
			NameScope nameScope146 = _scope144;
			NameScope nameScope147 = _scope145;
			NameScope nameScope148 = _scope146;
			NameScope nameScope149 = _scope147;
			NameScope nameScope150 = _scope148;
			NameScope nameScope151 = _scope149;
			NameScope nameScope152 = _scope150;
			NameScope nameScope153 = _scope151;
			NameScope nameScope154 = _scope152;
			NameScope nameScope155 = _scope153;
			NameScope nameScope156 = _scope154;
			NameScope nameScope157 = _scope155;
			NameScope nameScope158 = _scope156;
			NameScope nameScope159 = _scope157;
			NameScope nameScope160 = _scope158;
			NameScope nameScope161 = _scope159;
			NameScope nameScope162 = _scope160;
			NameScope nameScope163 = _scope161;
			NameScope nameScope164 = _scope162;
			NameScope nameScope165 = _scope163;
			NameScope nameScope166 = _scope164;
			NameScope nameScope167 = _scope165;
			NameScope nameScope168 = _scope166;
			NameScope nameScope169 = _scope167;
			NameScope nameScope170 = _scope168;
			NameScope nameScope171 = _scope169;
			NameScope nameScope172 = _scope170;
			NameScope nameScope173 = _scope171;
			NameScope nameScope174 = _scope172;
			NameScope nameScope175 = _scope173;
			NameScope nameScope176 = _scope174;
			NameScope nameScope177 = _scope175;
			NameScope nameScope178 = _scope176;
			NameScope nameScope179 = _scope177;
			NameScope nameScope180 = _scope178;
			NameScope nameScope181 = _scope179;
			NameScope nameScope182 = _scope180;
			NameScope nameScope183 = _scope181;
			NameScope nameScope184 = _scope182;
			NameScope nameScope185 = _scope183;
			NameScope nameScope186 = _scope184;
			NameScope nameScope187 = _scope185;
			NameScope nameScope188 = _scope186;
			NameScope nameScope189 = _scope187;
			NameScope nameScope190 = _scope188;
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
			NameScope value = new NameScope();
			NameScope.SetNameScope(border, value);
			label.transientNamescope = value;
			formattedString.transientNamescope = value;
			span.transientNamescope = value;
			span2.transientNamescope = value;
			span3.transientNamescope = value;
			border.SetValue(View.MarginProperty, new Thickness(0.0));
			border.SetValue(Border.PaddingProperty, new Thickness(0.0));
			bindingExtension.Path = "Series.Fill";
			XamlServiceProvider xamlServiceProvider65 = new XamlServiceProvider();
			Type? typeFromHandle45 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider65.Add(typeFromHandle45, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_25).Assembly));
			BindingBase binding21 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider65);
			border.SetBinding(VisualElement.BackgroundProperty, binding21);
			label.SetValue(Label.FontSizeProperty, 12.0);
			label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension2.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider66 = new XamlServiceProvider();
			Type? typeFromHandle46 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider66.Add(typeFromHandle46, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_25).Assembly));
			BindingBase binding22 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider66);
			label.SetBinding(Label.TextProperty, binding22);
			label.SetValue(Label.TextColorProperty, Colors.White);
			bindingExtension3.Path = "Series.Label";
			XamlServiceProvider xamlServiceProvider67 = new XamlServiceProvider();
			Type? typeFromHandle47 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider67.Add(typeFromHandle47, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_25).Assembly));
			BindingBase binding23 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider67);
			span.SetBinding(Span.TextProperty, binding23);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, ": ");
			formattedString.Spans.Add(span2);
			bindingExtension4.StringFormat = "{0:0.####}";
			bindingExtension4.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider68 = new XamlServiceProvider();
			Type? typeFromHandle48 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
			xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver4.Add("recorder", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver4.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xamlServiceProvider68.Add(typeFromHandle48, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_25).Assembly));
			BindingBase binding24 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider68);
			span3.SetBinding(Span.TextProperty, binding24);
			formattedString.Spans.Add(span3);
			label.SetValue(Label.FormattedTextProperty, formattedString);
			border.SetValue(Border.ContentProperty, label);
			return border;
		};
		dataRecorderMultiChartPage.Resources.Add("trackballLabelTemplate", dataTemplate);
		sfCartesianChart.SetValue(View.MarginProperty, new Thickness(2.0));
		numericalAxis.SetValue(ChartAxis.NameProperty, "leftAxis");
		numericalAxis.SetValue(ChartAxis.EdgeLabelsDrawingModeProperty, EdgeLabelsDrawingMode.Center);
		numericalAxis.SetValue(ChartAxis.LabelsIntersectActionProperty, AxisLabelsIntersectAction.Wrap);
		numericalAxis.SetValue(NumericalAxis.RangePaddingProperty, NumericalPadding.None);
		staticResourceExtension.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = chartAxisLabelStyle;
		array2[1] = numericalAxis;
		array2[2] = sfCartesianChart;
		array2[3] = dataRecorderMultiChartPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array2, ChartLabelStyle.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 25)));
		object obj2 = staticResourceExtension45.ProvideValue(xamlServiceProvider);
		chartAxisLabelStyle.SetValue(ChartLabelStyle.FontSizeProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
		chartAxisLabelStyle.SetValue(ChartLabelStyle.LabelFormatProperty, "0.####");
		staticResourceExtension2.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = appThemeBindingExtension;
		array3[1] = chartAxisLabelStyle;
		array3[2] = numericalAxis;
		array3[3] = sfCartesianChart;
		array3[4] = dataRecorderMultiChartPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 25)));
		object dark = staticResourceExtension46.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension3.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = appThemeBindingExtension;
		array4[1] = chartAxisLabelStyle;
		array4[2] = numericalAxis;
		array4[3] = sfCartesianChart;
		array4[4] = dataRecorderMultiChartPage;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle3, obj4 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 25)));
		object light = staticResourceExtension47.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		xamlServiceProvider4.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 25)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		chartAxisLabelStyle.SetBinding(ChartLabelStyle.TextColorProperty, binding);
		numericalAxis.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle);
		staticResourceExtension4.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = appThemeBindingExtension2;
		array5[1] = chartLineStyle;
		array5[2] = numericalAxis;
		array5[3] = sfCartesianChart;
		array5[4] = dataRecorderMultiChartPage;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 45)));
		object dark2 = staticResourceExtension48.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension5.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = appThemeBindingExtension2;
		array6[1] = chartLineStyle;
		array6[2] = numericalAxis;
		array6[3] = sfCartesianChart;
		array6[4] = dataRecorderMultiChartPage;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 45)));
		object light2 = staticResourceExtension49.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle, ChartLineStyle.StrokeProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 45)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		chartLineStyle.SetBinding(ChartLineStyle.StrokeProperty, binding2);
		chartLineStyle.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle);
		staticResourceExtension6.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = appThemeBindingExtension3;
		array7[1] = chartLineStyle2;
		array7[2] = numericalAxis;
		array7[3] = sfCartesianChart;
		array7[4] = dataRecorderMultiChartPage;
		object obj7;
		xamlServiceProvider8.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(54, 45)));
		object dark3 = staticResourceExtension50.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension7.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension3;
		array8[1] = chartLineStyle2;
		array8[2] = numericalAxis;
		array8[3] = sfCartesianChart;
		array8[4] = dataRecorderMultiChartPage;
		object obj8;
		xamlServiceProvider9.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(54, 45)));
		object light3 = staticResourceExtension51.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		xamlServiceProvider10.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle2, ChartLineStyle.StrokeProperty));
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(54, 45)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider10);
		chartLineStyle2.SetBinding(ChartLineStyle.StrokeProperty, binding3);
		chartLineStyle2.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle2);
		staticResourceExtension8.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = appThemeBindingExtension4;
		array9[1] = chartAxisTickStyle;
		array9[2] = numericalAxis;
		array9[3] = sfCartesianChart;
		array9[4] = dataRecorderMultiChartPage;
		object obj9;
		xamlServiceProvider11.Add(typeFromHandle8, obj9 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 49)));
		object dark4 = staticResourceExtension52.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension9.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = appThemeBindingExtension4;
		array10[1] = chartAxisTickStyle;
		array10[2] = numericalAxis;
		array10[3] = sfCartesianChart;
		array10[4] = dataRecorderMultiChartPage;
		object obj10;
		xamlServiceProvider12.Add(typeFromHandle9, obj10 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 49)));
		object light4 = staticResourceExtension53.ProvideValue(xamlServiceProvider12);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		xamlServiceProvider13.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 49)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider13);
		chartAxisTickStyle.SetBinding(ChartAxisTickStyle.StrokeProperty, binding4);
		chartAxisTickStyle.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle);
		staticResourceExtension10.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = appThemeBindingExtension5;
		array11[1] = chartAxisTickStyle2;
		array11[2] = numericalAxis;
		array11[3] = sfCartesianChart;
		array11[4] = dataRecorderMultiChartPage;
		object obj11;
		xamlServiceProvider14.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(60, 49)));
		object dark5 = staticResourceExtension54.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension5.Dark = dark5;
		staticResourceExtension11.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 5];
		array12[0] = appThemeBindingExtension5;
		array12[1] = chartAxisTickStyle2;
		array12[2] = numericalAxis;
		array12[3] = sfCartesianChart;
		array12[4] = dataRecorderMultiChartPage;
		object obj12;
		xamlServiceProvider15.Add(typeFromHandle11, obj12 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(60, 49)));
		object light5 = staticResourceExtension55.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension5.Light = light5;
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		xamlServiceProvider16.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle2, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(60, 49)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider16);
		chartAxisTickStyle2.SetBinding(ChartAxisTickStyle.StrokeProperty, binding5);
		chartAxisTickStyle2.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle2);
		staticResourceExtension12.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 5];
		array13[0] = appThemeBindingExtension6;
		array13[1] = chartLineStyle3;
		array13[2] = numericalAxis;
		array13[3] = sfCartesianChart;
		array13[4] = dataRecorderMultiChartPage;
		object obj13;
		xamlServiceProvider17.Add(typeFromHandle12, obj13 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 45)));
		object dark6 = staticResourceExtension56.ProvideValue(xamlServiceProvider17);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension13.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = appThemeBindingExtension6;
		array14[1] = chartLineStyle3;
		array14[2] = numericalAxis;
		array14[3] = sfCartesianChart;
		array14[4] = dataRecorderMultiChartPage;
		object obj14;
		xamlServiceProvider18.Add(typeFromHandle13, obj14 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 45)));
		object light6 = staticResourceExtension57.ProvideValue(xamlServiceProvider18);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		xamlServiceProvider19.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle3, ChartLineStyle.StrokeProperty));
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 45)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider19);
		chartLineStyle3.SetBinding(ChartLineStyle.StrokeProperty, binding6);
		chartLineStyle3.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle3);
		sfCartesianChart.YAxes.Add(numericalAxis);
		numericalAxis2.SetValue(ChartAxis.NameProperty, "rightAxis");
		numericalAxis2.SetValue(ChartAxis.CrossesAtProperty, num);
		numericalAxis2.SetValue(ChartAxis.EdgeLabelsDrawingModeProperty, EdgeLabelsDrawingMode.Center);
		numericalAxis2.SetValue(ChartAxis.IsVisibleProperty, false);
		numericalAxis2.SetValue(ChartAxis.LabelsIntersectActionProperty, AxisLabelsIntersectAction.Wrap);
		numericalAxis2.SetValue(NumericalAxis.RangePaddingProperty, NumericalPadding.None);
		staticResourceExtension14.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 4];
		array15[0] = chartAxisLabelStyle2;
		array15[1] = numericalAxis2;
		array15[2] = sfCartesianChart;
		array15[3] = dataRecorderMultiChartPage;
		object obj15;
		xamlServiceProvider20.Add(typeFromHandle14, obj15 = new SimpleValueTargetProvider(array15, ChartLabelStyle.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 25)));
		object obj16 = staticResourceExtension58.ProvideValue(xamlServiceProvider20);
		chartAxisLabelStyle2.SetValue(ChartLabelStyle.FontSizeProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? ((object)(double)obj16) : obj16);
		chartAxisLabelStyle2.SetValue(ChartLabelStyle.LabelFormatProperty, "0.####");
		staticResourceExtension15.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 5];
		array16[0] = appThemeBindingExtension7;
		array16[1] = chartAxisLabelStyle2;
		array16[2] = numericalAxis2;
		array16[3] = sfCartesianChart;
		array16[4] = dataRecorderMultiChartPage;
		object obj17;
		xamlServiceProvider21.Add(typeFromHandle15, obj17 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 25)));
		object dark7 = staticResourceExtension59.ProvideValue(xamlServiceProvider21);
		appThemeBindingExtension7.Dark = dark7;
		staticResourceExtension16.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 5];
		array17[0] = appThemeBindingExtension7;
		array17[1] = chartAxisLabelStyle2;
		array17[2] = numericalAxis2;
		array17[3] = sfCartesianChart;
		array17[4] = dataRecorderMultiChartPage;
		object obj18;
		xamlServiceProvider22.Add(typeFromHandle16, obj18 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 25)));
		object light7 = staticResourceExtension60.ProvideValue(xamlServiceProvider22);
		appThemeBindingExtension7.Light = light7;
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		xamlServiceProvider23.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle2, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 25)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider23);
		chartAxisLabelStyle2.SetBinding(ChartLabelStyle.TextColorProperty, binding7);
		numericalAxis2.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle2);
		staticResourceExtension17.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 5];
		array18[0] = appThemeBindingExtension8;
		array18[1] = chartLineStyle4;
		array18[2] = numericalAxis2;
		array18[3] = sfCartesianChart;
		array18[4] = dataRecorderMultiChartPage;
		object obj19;
		xamlServiceProvider24.Add(typeFromHandle17, obj19 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(84, 45)));
		object dark8 = staticResourceExtension61.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension8.Dark = dark8;
		staticResourceExtension18.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 5];
		array19[0] = appThemeBindingExtension8;
		array19[1] = chartLineStyle4;
		array19[2] = numericalAxis2;
		array19[3] = sfCartesianChart;
		array19[4] = dataRecorderMultiChartPage;
		object obj20;
		xamlServiceProvider25.Add(typeFromHandle18, obj20 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(84, 45)));
		object light8 = staticResourceExtension62.ProvideValue(xamlServiceProvider25);
		appThemeBindingExtension8.Light = light8;
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		xamlServiceProvider26.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle4, ChartLineStyle.StrokeProperty));
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(84, 45)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider26);
		chartLineStyle4.SetBinding(ChartLineStyle.StrokeProperty, binding8);
		chartLineStyle4.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle4);
		staticResourceExtension19.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 5];
		array20[0] = appThemeBindingExtension9;
		array20[1] = chartLineStyle5;
		array20[2] = numericalAxis2;
		array20[3] = sfCartesianChart;
		array20[4] = dataRecorderMultiChartPage;
		object obj21;
		xamlServiceProvider27.Add(typeFromHandle19, obj21 = new SimpleValueTargetProvider(array20, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 45)));
		object dark9 = staticResourceExtension63.ProvideValue(xamlServiceProvider27);
		appThemeBindingExtension9.Dark = dark9;
		staticResourceExtension20.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 5];
		array21[0] = appThemeBindingExtension9;
		array21[1] = chartLineStyle5;
		array21[2] = numericalAxis2;
		array21[3] = sfCartesianChart;
		array21[4] = dataRecorderMultiChartPage;
		object obj22;
		xamlServiceProvider28.Add(typeFromHandle20, obj22 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 45)));
		object light9 = staticResourceExtension64.ProvideValue(xamlServiceProvider28);
		appThemeBindingExtension9.Light = light9;
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		xamlServiceProvider29.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle5, ChartLineStyle.StrokeProperty));
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 45)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider29);
		chartLineStyle5.SetBinding(ChartLineStyle.StrokeProperty, binding9);
		chartLineStyle5.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle5);
		staticResourceExtension21.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 5];
		array22[0] = appThemeBindingExtension10;
		array22[1] = chartAxisTickStyle3;
		array22[2] = numericalAxis2;
		array22[3] = sfCartesianChart;
		array22[4] = dataRecorderMultiChartPage;
		object obj23;
		xamlServiceProvider30.Add(typeFromHandle21, obj23 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 49)));
		object dark10 = staticResourceExtension65.ProvideValue(xamlServiceProvider30);
		appThemeBindingExtension10.Dark = dark10;
		staticResourceExtension22.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 5];
		array23[0] = appThemeBindingExtension10;
		array23[1] = chartAxisTickStyle3;
		array23[2] = numericalAxis2;
		array23[3] = sfCartesianChart;
		array23[4] = dataRecorderMultiChartPage;
		object obj24;
		xamlServiceProvider31.Add(typeFromHandle22, obj24 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 49)));
		object light10 = staticResourceExtension66.ProvideValue(xamlServiceProvider31);
		appThemeBindingExtension10.Light = light10;
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		xamlServiceProvider32.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle3, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 49)));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider32);
		chartAxisTickStyle3.SetBinding(ChartAxisTickStyle.StrokeProperty, binding10);
		chartAxisTickStyle3.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle3);
		staticResourceExtension23.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension67 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 5];
		array24[0] = appThemeBindingExtension11;
		array24[1] = chartAxisTickStyle4;
		array24[2] = numericalAxis2;
		array24[3] = sfCartesianChart;
		array24[4] = dataRecorderMultiChartPage;
		object obj25;
		xamlServiceProvider33.Add(typeFromHandle23, obj25 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 49)));
		object dark11 = staticResourceExtension67.ProvideValue(xamlServiceProvider33);
		appThemeBindingExtension11.Dark = dark11;
		staticResourceExtension24.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension68 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 5];
		array25[0] = appThemeBindingExtension11;
		array25[1] = chartAxisTickStyle4;
		array25[2] = numericalAxis2;
		array25[3] = sfCartesianChart;
		array25[4] = dataRecorderMultiChartPage;
		object obj26;
		xamlServiceProvider34.Add(typeFromHandle24, obj26 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider34.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 49)));
		object light11 = staticResourceExtension68.ProvideValue(xamlServiceProvider34);
		appThemeBindingExtension11.Light = light11;
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		xamlServiceProvider35.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle4, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 49)));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider35);
		chartAxisTickStyle4.SetBinding(ChartAxisTickStyle.StrokeProperty, binding11);
		chartAxisTickStyle4.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle4);
		staticResourceExtension25.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension69 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 5];
		array26[0] = appThemeBindingExtension12;
		array26[1] = chartLineStyle6;
		array26[2] = numericalAxis2;
		array26[3] = sfCartesianChart;
		array26[4] = dataRecorderMultiChartPage;
		object obj27;
		xamlServiceProvider36.Add(typeFromHandle25, obj27 = new SimpleValueTargetProvider(array26, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider36.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(96, 45)));
		object dark12 = staticResourceExtension69.ProvideValue(xamlServiceProvider36);
		appThemeBindingExtension12.Dark = dark12;
		staticResourceExtension26.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension70 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 5];
		array27[0] = appThemeBindingExtension12;
		array27[1] = chartLineStyle6;
		array27[2] = numericalAxis2;
		array27[3] = sfCartesianChart;
		array27[4] = dataRecorderMultiChartPage;
		object obj28;
		xamlServiceProvider37.Add(typeFromHandle26, obj28 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider37.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(96, 45)));
		object light12 = staticResourceExtension70.ProvideValue(xamlServiceProvider37);
		appThemeBindingExtension12.Light = light12;
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		xamlServiceProvider38.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle6, ChartLineStyle.StrokeProperty));
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(96, 45)));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider38);
		chartLineStyle6.SetBinding(ChartLineStyle.StrokeProperty, binding12);
		chartLineStyle6.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis2.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle6);
		sfCartesianChart.YAxes.Add(numericalAxis2);
		numericalAxis3.SetValue(ChartAxis.EnableAutoIntervalOnZoomingProperty, true);
		numericalAxis3.LabelCreated += dataRecorderMultiChartPage.NumericalAxis_LabelCreated;
		staticResourceExtension27.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension71 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 5];
		array28[0] = appThemeBindingExtension13;
		array28[1] = chartLineStyle7;
		array28[2] = numericalAxis3;
		array28[3] = sfCartesianChart;
		array28[4] = dataRecorderMultiChartPage;
		object obj29;
		xamlServiceProvider39.Add(typeFromHandle27, obj29 = new SimpleValueTargetProvider(array28, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider39.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider39.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 45)));
		object dark13 = staticResourceExtension71.ProvideValue(xamlServiceProvider39);
		appThemeBindingExtension13.Dark = dark13;
		staticResourceExtension28.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension72 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 5];
		array29[0] = appThemeBindingExtension13;
		array29[1] = chartLineStyle7;
		array29[2] = numericalAxis3;
		array29[3] = sfCartesianChart;
		array29[4] = dataRecorderMultiChartPage;
		object obj30;
		xamlServiceProvider40.Add(typeFromHandle28, obj30 = new SimpleValueTargetProvider(array29, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider40.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider40.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 45)));
		object light13 = staticResourceExtension72.ProvideValue(xamlServiceProvider40);
		appThemeBindingExtension13.Light = light13;
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		xamlServiceProvider41.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle7, ChartLineStyle.StrokeProperty));
		xamlServiceProvider41.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 45)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider41);
		chartLineStyle7.SetBinding(ChartLineStyle.StrokeProperty, binding13);
		chartLineStyle7.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis3.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle7);
		staticResourceExtension29.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension73 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 4];
		array30[0] = chartAxisLabelStyle3;
		array30[1] = numericalAxis3;
		array30[2] = sfCartesianChart;
		array30[3] = dataRecorderMultiChartPage;
		object obj31;
		xamlServiceProvider42.Add(typeFromHandle29, obj31 = new SimpleValueTargetProvider(array30, ChartLabelStyle.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider42.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider42.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(110, 50)));
		object obj32 = staticResourceExtension73.ProvideValue(xamlServiceProvider42);
		chartAxisLabelStyle3.SetValue(ChartLabelStyle.FontSizeProperty, (obj32 == null || !typeof(BindingBase).IsAssignableFrom(obj32.GetType())) ? ((object)(double)obj32) : obj32);
		staticResourceExtension30.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension74 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array31 = new object[0 + 5];
		array31[0] = appThemeBindingExtension14;
		array31[1] = chartAxisLabelStyle3;
		array31[2] = numericalAxis3;
		array31[3] = sfCartesianChart;
		array31[4] = dataRecorderMultiChartPage;
		object obj33;
		xamlServiceProvider43.Add(typeFromHandle30, obj33 = new SimpleValueTargetProvider(array31, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider43.Add(typeof(IReferenceProvider), obj33);
		xamlServiceProvider43.Add(typeof(IRootObjectProvider), obj33);
		xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(110, 91)));
		object dark14 = staticResourceExtension74.ProvideValue(xamlServiceProvider43);
		appThemeBindingExtension14.Dark = dark14;
		staticResourceExtension31.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension75 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array32 = new object[0 + 5];
		array32[0] = appThemeBindingExtension14;
		array32[1] = chartAxisLabelStyle3;
		array32[2] = numericalAxis3;
		array32[3] = sfCartesianChart;
		array32[4] = dataRecorderMultiChartPage;
		object obj34;
		xamlServiceProvider44.Add(typeFromHandle31, obj34 = new SimpleValueTargetProvider(array32, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider44.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider44.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(110, 91)));
		object light14 = staticResourceExtension75.ProvideValue(xamlServiceProvider44);
		appThemeBindingExtension14.Light = light14;
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		xamlServiceProvider45.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle3, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider45.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(110, 91)));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider45);
		chartAxisLabelStyle3.SetBinding(ChartLabelStyle.TextColorProperty, binding14);
		numericalAxis3.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle3);
		staticResourceExtension32.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension76 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array33 = new object[0 + 5];
		array33[0] = appThemeBindingExtension15;
		array33[1] = chartLineStyle8;
		array33[2] = numericalAxis3;
		array33[3] = sfCartesianChart;
		array33[4] = dataRecorderMultiChartPage;
		object obj35;
		xamlServiceProvider46.Add(typeFromHandle32, obj35 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider46.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider46.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider46.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 45)));
		object dark15 = staticResourceExtension76.ProvideValue(xamlServiceProvider46);
		appThemeBindingExtension15.Dark = dark15;
		staticResourceExtension33.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension77 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array34 = new object[0 + 5];
		array34[0] = appThemeBindingExtension15;
		array34[1] = chartLineStyle8;
		array34[2] = numericalAxis3;
		array34[3] = sfCartesianChart;
		array34[4] = dataRecorderMultiChartPage;
		object obj36;
		xamlServiceProvider47.Add(typeFromHandle33, obj36 = new SimpleValueTargetProvider(array34, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider47.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider47.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider47.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 45)));
		object light15 = staticResourceExtension77.ProvideValue(xamlServiceProvider47);
		appThemeBindingExtension15.Light = light15;
		XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
		xamlServiceProvider48.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle8, ChartLineStyle.StrokeProperty));
		xamlServiceProvider48.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 45)));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider48);
		chartLineStyle8.SetBinding(ChartLineStyle.StrokeProperty, binding15);
		chartLineStyle8.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis3.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle8);
		staticResourceExtension34.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension78 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array35 = new object[0 + 5];
		array35[0] = appThemeBindingExtension16;
		array35[1] = chartLineStyle9;
		array35[2] = numericalAxis3;
		array35[3] = sfCartesianChart;
		array35[4] = dataRecorderMultiChartPage;
		object obj37;
		xamlServiceProvider49.Add(typeFromHandle34, obj37 = new SimpleValueTargetProvider(array35, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider49.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider49.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider49.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 45)));
		object dark16 = staticResourceExtension78.ProvideValue(xamlServiceProvider49);
		appThemeBindingExtension16.Dark = dark16;
		staticResourceExtension35.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension79 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider50 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IProvideValueTarget);
		object[] array36 = new object[0 + 5];
		array36[0] = appThemeBindingExtension16;
		array36[1] = chartLineStyle9;
		array36[2] = numericalAxis3;
		array36[3] = sfCartesianChart;
		array36[4] = dataRecorderMultiChartPage;
		object obj38;
		xamlServiceProvider50.Add(typeFromHandle35, obj38 = new SimpleValueTargetProvider(array36, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider50.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider50.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider50.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 45)));
		object light16 = staticResourceExtension79.ProvideValue(xamlServiceProvider50);
		appThemeBindingExtension16.Light = light16;
		XamlServiceProvider xamlServiceProvider51 = new XamlServiceProvider();
		xamlServiceProvider51.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle9, ChartLineStyle.StrokeProperty));
		xamlServiceProvider51.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 45)));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider51);
		chartLineStyle9.SetBinding(ChartLineStyle.StrokeProperty, binding16);
		chartLineStyle9.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis3.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle9);
		staticResourceExtension36.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension80 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider52 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IProvideValueTarget);
		object[] array37 = new object[0 + 5];
		array37[0] = appThemeBindingExtension17;
		array37[1] = chartAxisTickStyle5;
		array37[2] = numericalAxis3;
		array37[3] = sfCartesianChart;
		array37[4] = dataRecorderMultiChartPage;
		object obj39;
		xamlServiceProvider52.Add(typeFromHandle36, obj39 = new SimpleValueTargetProvider(array37, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider52.Add(typeof(IReferenceProvider), obj39);
		xamlServiceProvider52.Add(typeof(IRootObjectProvider), obj39);
		xamlServiceProvider52.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 49)));
		object dark17 = staticResourceExtension80.ProvideValue(xamlServiceProvider52);
		appThemeBindingExtension17.Dark = dark17;
		staticResourceExtension37.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension81 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider53 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IProvideValueTarget);
		object[] array38 = new object[0 + 5];
		array38[0] = appThemeBindingExtension17;
		array38[1] = chartAxisTickStyle5;
		array38[2] = numericalAxis3;
		array38[3] = sfCartesianChart;
		array38[4] = dataRecorderMultiChartPage;
		object obj40;
		xamlServiceProvider53.Add(typeFromHandle37, obj40 = new SimpleValueTargetProvider(array38, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider53.Add(typeof(IReferenceProvider), obj40);
		xamlServiceProvider53.Add(typeof(IRootObjectProvider), obj40);
		xamlServiceProvider53.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 49)));
		object light17 = staticResourceExtension81.ProvideValue(xamlServiceProvider53);
		appThemeBindingExtension17.Light = light17;
		XamlServiceProvider xamlServiceProvider54 = new XamlServiceProvider();
		xamlServiceProvider54.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle5, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider54.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 49)));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider54);
		chartAxisTickStyle5.SetBinding(ChartAxisTickStyle.StrokeProperty, binding17);
		chartAxisTickStyle5.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis3.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle5);
		staticResourceExtension38.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension82 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider55 = new XamlServiceProvider();
		Type? typeFromHandle38 = typeof(IProvideValueTarget);
		object[] array39 = new object[0 + 5];
		array39[0] = appThemeBindingExtension18;
		array39[1] = chartAxisTickStyle6;
		array39[2] = numericalAxis3;
		array39[3] = sfCartesianChart;
		array39[4] = dataRecorderMultiChartPage;
		object obj41;
		xamlServiceProvider55.Add(typeFromHandle38, obj41 = new SimpleValueTargetProvider(array39, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider55.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider55.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider55.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(122, 49)));
		object dark18 = staticResourceExtension82.ProvideValue(xamlServiceProvider55);
		appThemeBindingExtension18.Dark = dark18;
		staticResourceExtension39.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension83 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider56 = new XamlServiceProvider();
		Type? typeFromHandle39 = typeof(IProvideValueTarget);
		object[] array40 = new object[0 + 5];
		array40[0] = appThemeBindingExtension18;
		array40[1] = chartAxisTickStyle6;
		array40[2] = numericalAxis3;
		array40[3] = sfCartesianChart;
		array40[4] = dataRecorderMultiChartPage;
		object obj42;
		xamlServiceProvider56.Add(typeFromHandle39, obj42 = new SimpleValueTargetProvider(array40, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider56.Add(typeof(IReferenceProvider), obj42);
		xamlServiceProvider56.Add(typeof(IRootObjectProvider), obj42);
		xamlServiceProvider56.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(122, 49)));
		object light18 = staticResourceExtension83.ProvideValue(xamlServiceProvider56);
		appThemeBindingExtension18.Light = light18;
		XamlServiceProvider xamlServiceProvider57 = new XamlServiceProvider();
		xamlServiceProvider57.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle6, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider57.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(122, 49)));
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension18).ProvideValue((IServiceProvider)xamlServiceProvider57);
		chartAxisTickStyle6.SetBinding(ChartAxisTickStyle.StrokeProperty, binding18);
		chartAxisTickStyle6.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis3.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle6);
		sfCartesianChart.XAxes.Add(numericalAxis3);
		chartLegend.LegendItemCreated += dataRecorderMultiChartPage.legend_LegendItemCreated;
		chartLegend.SetValue(ChartLegend.PlacementProperty, LegendPlacement.Bottom);
		chartLegend.SetValue(ChartLegend.ToggleSeriesVisibilityProperty, true);
		staticResourceExtension40.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension84 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider58 = new XamlServiceProvider();
		Type? typeFromHandle40 = typeof(IProvideValueTarget);
		object[] array41 = new object[0 + 4];
		array41[0] = chartLegendLabelStyle;
		array41[1] = chartLegend;
		array41[2] = sfCartesianChart;
		array41[3] = dataRecorderMultiChartPage;
		object obj43;
		xamlServiceProvider58.Add(typeFromHandle40, obj43 = new SimpleValueTargetProvider(array41, ChartLegendLabelStyle.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider58.Add(typeof(IReferenceProvider), obj43);
		xamlServiceProvider58.Add(typeof(IRootObjectProvider), obj43);
		xamlServiceProvider58.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(134, 52)));
		object obj44 = staticResourceExtension84.ProvideValue(xamlServiceProvider58);
		chartLegendLabelStyle.SetValue(ChartLegendLabelStyle.FontSizeProperty, (obj44 == null || !typeof(BindingBase).IsAssignableFrom(obj44.GetType())) ? ((object)(double)obj44) : obj44);
		staticResourceExtension41.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension85 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider59 = new XamlServiceProvider();
		Type? typeFromHandle41 = typeof(IProvideValueTarget);
		object[] array42 = new object[0 + 5];
		array42[0] = appThemeBindingExtension19;
		array42[1] = chartLegendLabelStyle;
		array42[2] = chartLegend;
		array42[3] = sfCartesianChart;
		array42[4] = dataRecorderMultiChartPage;
		object obj45;
		xamlServiceProvider59.Add(typeFromHandle41, obj45 = new SimpleValueTargetProvider(array42, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider59.Add(typeof(IReferenceProvider), obj45);
		xamlServiceProvider59.Add(typeof(IRootObjectProvider), obj45);
		xamlServiceProvider59.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(134, 95)));
		object dark19 = staticResourceExtension85.ProvideValue(xamlServiceProvider59);
		appThemeBindingExtension19.Dark = dark19;
		staticResourceExtension42.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension86 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider60 = new XamlServiceProvider();
		Type? typeFromHandle42 = typeof(IProvideValueTarget);
		object[] array43 = new object[0 + 5];
		array43[0] = appThemeBindingExtension19;
		array43[1] = chartLegendLabelStyle;
		array43[2] = chartLegend;
		array43[3] = sfCartesianChart;
		array43[4] = dataRecorderMultiChartPage;
		object obj46;
		xamlServiceProvider60.Add(typeFromHandle42, obj46 = new SimpleValueTargetProvider(array43, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider60.Add(typeof(IReferenceProvider), obj46);
		xamlServiceProvider60.Add(typeof(IRootObjectProvider), obj46);
		xamlServiceProvider60.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(134, 95)));
		object light19 = staticResourceExtension86.ProvideValue(xamlServiceProvider60);
		appThemeBindingExtension19.Light = light19;
		XamlServiceProvider xamlServiceProvider61 = new XamlServiceProvider();
		xamlServiceProvider61.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLegendLabelStyle, ChartLegendLabelStyle.TextColorProperty));
		xamlServiceProvider61.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(134, 95)));
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension19).ProvideValue((IServiceProvider)xamlServiceProvider61);
		chartLegendLabelStyle.SetBinding(ChartLegendLabelStyle.TextColorProperty, binding19);
		chartLegend.SetValue(ChartLegend.LabelStyleProperty, chartLegendLabelStyle);
		sfCartesianChart.SetValue(ChartBase.LegendProperty, chartLegend);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnableDirectionalZoomingProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnablePanningProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnablePinchZoomingProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.ZoomModeProperty, ZoomMode.X);
		sfCartesianChart.SetValue(SfCartesianChart.ZoomPanBehaviorProperty, chartZoomPanBehavior);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ActivationModeProperty, ChartTrackballActivationMode.LongPress);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.DisplayModeProperty, LabelDisplayMode.FloatAllPoints);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowLabelProperty, true);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowLineProperty, true);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowMarkersProperty, true);
		staticResourceExtension43.Key = "DarkChartLineSecondary";
		StaticResourceExtension staticResourceExtension87 = new StaticResourceExtension
		{
			Key = "DarkChartLineSecondary"
		};
		XamlServiceProvider xamlServiceProvider62 = new XamlServiceProvider();
		Type? typeFromHandle43 = typeof(IProvideValueTarget);
		object[] array44 = new object[0 + 5];
		array44[0] = appThemeBindingExtension20;
		array44[1] = chartLineStyle10;
		array44[2] = chartTrackballBehavior;
		array44[3] = sfCartesianChart;
		array44[4] = dataRecorderMultiChartPage;
		object obj47;
		xamlServiceProvider62.Add(typeFromHandle43, obj47 = new SimpleValueTargetProvider(array44, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider62.Add(typeof(IReferenceProvider), obj47);
		xamlServiceProvider62.Add(typeof(IRootObjectProvider), obj47);
		xamlServiceProvider62.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(155, 45)));
		object dark20 = staticResourceExtension87.ProvideValue(xamlServiceProvider62);
		appThemeBindingExtension20.Dark = dark20;
		staticResourceExtension44.Key = "LightChartLineSecondary";
		StaticResourceExtension staticResourceExtension88 = new StaticResourceExtension
		{
			Key = "LightChartLineSecondary"
		};
		XamlServiceProvider xamlServiceProvider63 = new XamlServiceProvider();
		Type? typeFromHandle44 = typeof(IProvideValueTarget);
		object[] array45 = new object[0 + 5];
		array45[0] = appThemeBindingExtension20;
		array45[1] = chartLineStyle10;
		array45[2] = chartTrackballBehavior;
		array45[3] = sfCartesianChart;
		array45[4] = dataRecorderMultiChartPage;
		object obj48;
		xamlServiceProvider63.Add(typeFromHandle44, obj48 = new SimpleValueTargetProvider(array45, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMultiChartPage));
		xamlServiceProvider63.Add(typeof(IReferenceProvider), obj48);
		xamlServiceProvider63.Add(typeof(IRootObjectProvider), obj48);
		xamlServiceProvider63.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(155, 45)));
		object light20 = staticResourceExtension88.ProvideValue(xamlServiceProvider63);
		appThemeBindingExtension20.Light = light20;
		XamlServiceProvider xamlServiceProvider64 = new XamlServiceProvider();
		xamlServiceProvider64.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle10, ChartLineStyle.StrokeProperty));
		xamlServiceProvider64.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(155, 45)));
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension20).ProvideValue((IServiceProvider)xamlServiceProvider64);
		chartLineStyle10.SetBinding(ChartLineStyle.StrokeProperty, binding20);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.LineStyleProperty, chartLineStyle10);
		sfCartesianChart.SetValue(SfCartesianChart.TrackballBehaviorProperty, chartTrackballBehavior);
		dataRecorderMultiChartPage.SetValue(ContentPage.ContentProperty, sfCartesianChart);
	}
}
