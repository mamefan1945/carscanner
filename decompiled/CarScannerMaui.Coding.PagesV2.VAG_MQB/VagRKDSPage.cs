using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Coding.PagesV2.VAG_MQB;

[XamlFilePath("Coding\\PagesV2\\VAG_MQB\\VagRKDSPage.xaml")]
public class VagRKDSPage : ContentPage, IQueryAttributable
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_12
	{
		internal object[] parentValues;

		internal VagRKDSPage root;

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
			ColumnDefinition columnDefinition = new ColumnDefinition();
			ColumnDefinition columnDefinition2 = new ColumnDefinition();
			ColumnDefinition columnDefinition3 = new ColumnDefinition();
			RowDefinition rowDefinition = new RowDefinition();
			RowDefinition rowDefinition2 = new RowDefinition();
			RowDefinition rowDefinition3 = new RowDefinition();
			RowDefinition rowDefinition4 = new RowDefinition();
			RowDefinition rowDefinition5 = new RowDefinition();
			TranslateExtension translateExtension = new TranslateExtension();
			Label label = new Label();
			BindingExtension bindingExtension = new BindingExtension();
			Entry entry = new Entry();
			TranslateExtension translateExtension2 = new TranslateExtension();
			Label label2 = new Label();
			TranslateExtension translateExtension3 = new TranslateExtension();
			Label label3 = new Label();
			TranslateExtension translateExtension4 = new TranslateExtension();
			Label label4 = new Label();
			TranslateExtension translateExtension5 = new TranslateExtension();
			Label label5 = new Label();
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Picker picker = new Picker();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Picker picker2 = new Picker();
			TranslateExtension translateExtension6 = new TranslateExtension();
			Label label6 = new Label();
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Picker picker3 = new Picker();
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Picker picker4 = new Picker();
			ReferenceExtension referenceExtension = new ReferenceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			TranslateExtension translateExtension7 = new TranslateExtension();
			Label label7 = new Label();
			ReferenceExtension referenceExtension2 = new ReferenceExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			BindingExtension bindingExtension8 = new BindingExtension();
			Picker picker5 = new Picker();
			ReferenceExtension referenceExtension3 = new ReferenceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			BindingExtension bindingExtension10 = new BindingExtension();
			Picker picker6 = new Picker();
			Grid grid = new Grid();
			NameScope nameScope139 = new NameScope();
			NameScope.SetNameScope(grid, nameScope139);
			label.transientNamescope = nameScope139;
			entry.transientNamescope = nameScope139;
			label2.transientNamescope = nameScope139;
			label3.transientNamescope = nameScope139;
			label4.transientNamescope = nameScope139;
			label5.transientNamescope = nameScope139;
			picker.transientNamescope = nameScope139;
			picker2.transientNamescope = nameScope139;
			label6.transientNamescope = nameScope139;
			picker3.transientNamescope = nameScope139;
			picker4.transientNamescope = nameScope139;
			label7.transientNamescope = nameScope139;
			picker5.transientNamescope = nameScope139;
			picker6.transientNamescope = nameScope139;
			columnDefinition.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
			((DefinitionCollection<ColumnDefinition>)grid.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition);
			columnDefinition2.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
			((DefinitionCollection<ColumnDefinition>)grid.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition2);
			columnDefinition3.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
			((DefinitionCollection<ColumnDefinition>)grid.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition3);
			rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
			rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
			rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
			rowDefinition4.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition4);
			rowDefinition5.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition5);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 0);
			translateExtension.Text = "codingDB_VagRKDS_TiresetName";
			BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
			label.SetBinding(Label.TextProperty, binding);
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(label);
			entry.SetValue(Grid.RowProperty, 0);
			entry.SetValue(Grid.ColumnProperty, 1);
			entry.SetValue(Grid.ColumnSpanProperty, 2);
			bindingExtension.Mode = BindingMode.TwoWay;
			bindingExtension.Path = "Name";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			entry.SetBinding(Entry.TextProperty, binding2);
			entry.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(entry);
			label2.SetValue(Grid.RowProperty, 1);
			label2.SetValue(Grid.ColumnProperty, 0);
			translateExtension2.Text = "codingDB_VagRKDS_LoadType";
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
			label2.SetBinding(Label.TextProperty, binding3);
			label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 1);
			label3.SetValue(Grid.ColumnProperty, 1);
			translateExtension3.Text = "codingDB_VagRKDS_Front";
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
			label3.SetBinding(Label.TextProperty, binding4);
			label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(label3);
			label4.SetValue(Grid.RowProperty, 1);
			label4.SetValue(Grid.ColumnProperty, 2);
			translateExtension4.Text = "codingDB_VagRKDS_Rear";
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
			label4.SetBinding(Label.TextProperty, binding5);
			label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(label4);
			label5.SetValue(Grid.RowProperty, 2);
			label5.SetValue(Grid.ColumnProperty, 0);
			translateExtension5.Text = "codingDB_VagRKDS_FullLoad";
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
			label5.SetBinding(Label.TextProperty, binding6);
			label5.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(label5);
			picker.SetValue(Grid.RowProperty, 2);
			picker.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array, 2, length);
			array[0] = picker;
			array[1] = grid;
			object obj;
			xamlServiceProvider2.Add(typeFromHandle2, obj = new SimpleValueTargetProvider(array, Picker.ItemsSourceProperty, new NameScope[7] { nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider2.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(206, 29)));
			object obj2 = staticResourceExtension19.ProvideValue(xamlServiceProvider2);
			picker.SetValue(Picker.ItemsSourceProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
			bindingExtension2.Mode = BindingMode.TwoWay;
			staticResourceExtension2.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array2, 3, length2);
			array2[0] = bindingExtension2;
			array2[1] = picker;
			array2[2] = grid;
			object obj3;
			xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array2, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(207, 29)));
			object converter = staticResourceExtension20.ProvideValue(xamlServiceProvider3);
			bindingExtension2.Converter = (IValueConverter)converter;
			staticResourceExtension3.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length3;
			object[] array3 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array3, 3, length3);
			array3[0] = bindingExtension2;
			array3[1] = picker;
			array3[2] = grid;
			object obj4;
			xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array3, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(207, 29)));
			object converterParameter = staticResourceExtension21.ProvideValue(xamlServiceProvider4);
			bindingExtension2.ConverterParameter = converterParameter;
			bindingExtension2.Path = "FrontFull";
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider5);
			picker.SetBinding(Picker.SelectedIndexProperty, binding7);
			picker.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(picker);
			picker2.SetValue(Grid.RowProperty, 2);
			picker2.SetValue(Grid.ColumnProperty, 2);
			staticResourceExtension4.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length4;
			object[] array4 = new object[(length4 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array4, 2, length4);
			array4[0] = picker2;
			array4[1] = grid;
			object obj5;
			xamlServiceProvider6.Add(typeFromHandle6, obj5 = new SimpleValueTargetProvider(array4, Picker.ItemsSourceProperty, new NameScope[7] { nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(212, 29)));
			object obj6 = staticResourceExtension22.ProvideValue(xamlServiceProvider6);
			picker2.SetValue(Picker.ItemsSourceProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
			bindingExtension3.Mode = BindingMode.TwoWay;
			staticResourceExtension5.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length5;
			object[] array5 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array5, 3, length5);
			array5[0] = bindingExtension3;
			array5[1] = picker2;
			array5[2] = grid;
			object obj7;
			xamlServiceProvider7.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array5, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 29)));
			object converter2 = staticResourceExtension23.ProvideValue(xamlServiceProvider7);
			bindingExtension3.Converter = (IValueConverter)converter2;
			staticResourceExtension6.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length6;
			object[] array6 = new object[(length6 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array6, 3, length6);
			array6[0] = bindingExtension3;
			array6[1] = picker2;
			array6[2] = grid;
			object obj8;
			xamlServiceProvider8.Add(typeFromHandle8, obj8 = new SimpleValueTargetProvider(array6, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj8);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj8);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 29)));
			object converterParameter2 = staticResourceExtension24.ProvideValue(xamlServiceProvider8);
			bindingExtension3.ConverterParameter = converterParameter2;
			bindingExtension3.Path = "RearFull";
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver3.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider9.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider9);
			picker2.SetBinding(Picker.SelectedIndexProperty, binding8);
			picker2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(picker2);
			label6.SetValue(Grid.RowProperty, 3);
			label6.SetValue(Grid.ColumnProperty, 0);
			translateExtension6.Text = "codingDB_VagRKDS_PartialLoad";
			BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
			label6.SetBinding(Label.TextProperty, binding9);
			label6.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(label6);
			picker3.SetValue(Grid.RowProperty, 3);
			picker3.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension7.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length7;
			object[] array7 = new object[(length7 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array7, 2, length7);
			array7[0] = picker3;
			array7[1] = grid;
			object obj9;
			xamlServiceProvider10.Add(typeFromHandle10, obj9 = new SimpleValueTargetProvider(array7, Picker.ItemsSourceProperty, new NameScope[7] { nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(223, 29)));
			object obj10 = staticResourceExtension25.ProvideValue(xamlServiceProvider10);
			picker3.SetValue(Picker.ItemsSourceProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
			bindingExtension4.Mode = BindingMode.TwoWay;
			staticResourceExtension8.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length8;
			object[] array8 = new object[(length8 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array8, 3, length8);
			array8[0] = bindingExtension4;
			array8[1] = picker3;
			array8[2] = grid;
			object obj11;
			xamlServiceProvider11.Add(typeFromHandle11, obj11 = new SimpleValueTargetProvider(array8, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(224, 29)));
			object converter3 = staticResourceExtension26.ProvideValue(xamlServiceProvider11);
			bindingExtension4.Converter = (IValueConverter)converter3;
			staticResourceExtension9.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length9;
			object[] array9 = new object[(length9 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array9, 3, length9);
			array9[0] = bindingExtension4;
			array9[1] = picker3;
			array9[2] = grid;
			object obj12;
			xamlServiceProvider12.Add(typeFromHandle12, obj12 = new SimpleValueTargetProvider(array9, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj12);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj12);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(224, 29)));
			object converterParameter3 = staticResourceExtension27.ProvideValue(xamlServiceProvider12);
			bindingExtension4.ConverterParameter = converterParameter3;
			bindingExtension4.Path = "FrontPartial";
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
			xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver4.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver4.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver4.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver4.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider13.Add(typeFromHandle13, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding10 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider13);
			picker3.SetBinding(Picker.SelectedIndexProperty, binding10);
			picker3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(picker3);
			picker4.SetValue(Grid.RowProperty, 3);
			picker4.SetValue(Grid.ColumnProperty, 2);
			staticResourceExtension10.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length10;
			object[] array10 = new object[(length10 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array10, 2, length10);
			array10[0] = picker4;
			array10[1] = grid;
			object obj13;
			xamlServiceProvider14.Add(typeFromHandle14, obj13 = new SimpleValueTargetProvider(array10, Picker.ItemsSourceProperty, new NameScope[7] { nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(229, 29)));
			object obj14 = staticResourceExtension28.ProvideValue(xamlServiceProvider14);
			picker4.SetValue(Picker.ItemsSourceProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
			bindingExtension5.Mode = BindingMode.TwoWay;
			staticResourceExtension11.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IProvideValueTarget);
			int length11;
			object[] array11 = new object[(length11 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array11, 3, length11);
			array11[0] = bindingExtension5;
			array11[1] = picker4;
			array11[2] = grid;
			object obj15;
			xamlServiceProvider15.Add(typeFromHandle15, obj15 = new SimpleValueTargetProvider(array11, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(230, 29)));
			object converter4 = staticResourceExtension29.ProvideValue(xamlServiceProvider15);
			bindingExtension5.Converter = (IValueConverter)converter4;
			staticResourceExtension12.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle16 = typeof(IProvideValueTarget);
			int length12;
			object[] array12 = new object[(length12 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array12, 3, length12);
			array12[0] = bindingExtension5;
			array12[1] = picker4;
			array12[2] = grid;
			object obj16;
			xamlServiceProvider16.Add(typeFromHandle16, obj16 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(230, 29)));
			object converterParameter4 = staticResourceExtension30.ProvideValue(xamlServiceProvider16);
			bindingExtension5.ConverterParameter = converterParameter4;
			bindingExtension5.Path = "RearPartial";
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle17 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
			xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver5.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver5.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver5.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver5.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider17.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver5, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider17);
			picker4.SetBinding(Picker.SelectedIndexProperty, binding11);
			picker4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(picker4);
			label7.SetValue(Grid.RowProperty, 4);
			label7.SetValue(Grid.ColumnProperty, 0);
			referenceExtension.Name = "switchComfort";
			XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
			Type? typeFromHandle18 = typeof(IProvideValueTarget);
			int length13;
			object[] array13 = new object[(length13 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array13, 3, length13);
			array13[0] = bindingExtension6;
			array13[1] = label7;
			array13[2] = grid;
			object obj17;
			xamlServiceProvider18.Add(typeFromHandle18, obj17 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider18.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj17);
			object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider18);
			bindingExtension6.Source = source;
			bindingExtension6.Path = "IsToggled";
			XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
			Type? typeFromHandle19 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
			xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver6.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver6.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver6.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver6.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider19.Add(typeFromHandle19, new XamlTypeResolver(xmlNamespaceResolver6, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding12 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider19);
			label7.SetBinding(VisualElement.IsVisibleProperty, binding12);
			translateExtension7.Text = "codingDB_VagRKDS_ComfortLoad";
			BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
			label7.SetBinding(Label.TextProperty, binding13);
			label7.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(label7);
			picker5.SetValue(Grid.RowProperty, 4);
			picker5.SetValue(Grid.ColumnProperty, 1);
			referenceExtension2.Name = "switchComfort";
			XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
			Type? typeFromHandle20 = typeof(IProvideValueTarget);
			int length14;
			object[] array14 = new object[(length14 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array14, 3, length14);
			array14[0] = bindingExtension7;
			array14[1] = picker5;
			array14[2] = grid;
			object obj18;
			xamlServiceProvider20.Add(typeFromHandle20, obj18 = new SimpleValueTargetProvider(array14, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider20.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj18);
			object source2 = ((IMarkupExtension)referenceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider20);
			bindingExtension7.Source = source2;
			bindingExtension7.Path = "IsToggled";
			XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
			Type? typeFromHandle21 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
			xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver7.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver7.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver7.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver7.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver7.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider21.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver7, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding14 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider21);
			picker5.SetBinding(VisualElement.IsVisibleProperty, binding14);
			staticResourceExtension13.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
			Type? typeFromHandle22 = typeof(IProvideValueTarget);
			int length15;
			object[] array15 = new object[(length15 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array15, 2, length15);
			array15[0] = picker5;
			array15[1] = grid;
			object obj19;
			xamlServiceProvider22.Add(typeFromHandle22, obj19 = new SimpleValueTargetProvider(array15, Picker.ItemsSourceProperty, new NameScope[7] { nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider22.Add(typeof(IReferenceProvider), obj19);
			xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj19);
			xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(243, 29)));
			object obj20 = staticResourceExtension31.ProvideValue(xamlServiceProvider22);
			picker5.SetValue(Picker.ItemsSourceProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
			bindingExtension8.Mode = BindingMode.TwoWay;
			staticResourceExtension14.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
			Type? typeFromHandle23 = typeof(IProvideValueTarget);
			int length16;
			object[] array16 = new object[(length16 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array16, 3, length16);
			array16[0] = bindingExtension8;
			array16[1] = picker5;
			array16[2] = grid;
			object obj21;
			xamlServiceProvider23.Add(typeFromHandle23, obj21 = new SimpleValueTargetProvider(array16, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider23.Add(typeof(IReferenceProvider), obj21);
			xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj21);
			xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(244, 29)));
			object converter5 = staticResourceExtension32.ProvideValue(xamlServiceProvider23);
			bindingExtension8.Converter = (IValueConverter)converter5;
			staticResourceExtension15.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
			Type? typeFromHandle24 = typeof(IProvideValueTarget);
			int length17;
			object[] array17 = new object[(length17 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array17, 3, length17);
			array17[0] = bindingExtension8;
			array17[1] = picker5;
			array17[2] = grid;
			object obj22;
			xamlServiceProvider24.Add(typeFromHandle24, obj22 = new SimpleValueTargetProvider(array17, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider24.Add(typeof(IReferenceProvider), obj22);
			xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj22);
			xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(244, 29)));
			object converterParameter5 = staticResourceExtension33.ProvideValue(xamlServiceProvider24);
			bindingExtension8.ConverterParameter = converterParameter5;
			bindingExtension8.Path = "FrontComfort";
			XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
			xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver8.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver8.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver8.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver8.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver8.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver8.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver8.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider25.Add(typeFromHandle25, new XamlTypeResolver(xmlNamespaceResolver8, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding15 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider25);
			picker5.SetBinding(Picker.SelectedIndexProperty, binding15);
			picker5.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(picker5);
			picker6.SetValue(Grid.RowProperty, 4);
			picker6.SetValue(Grid.ColumnProperty, 2);
			referenceExtension3.Name = "switchComfort";
			XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length18;
			object[] array18 = new object[(length18 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array18, 3, length18);
			array18[0] = bindingExtension9;
			array18[1] = picker6;
			array18[2] = grid;
			object obj23;
			xamlServiceProvider26.Add(typeFromHandle26, obj23 = new SimpleValueTargetProvider(array18, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider26.Add(typeof(IReferenceProvider), obj23);
			xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj23);
			object source3 = ((IMarkupExtension)referenceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider26);
			bindingExtension9.Source = source3;
			bindingExtension9.Path = "IsToggled";
			XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
			Type? typeFromHandle27 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver9 = new XmlNamespaceResolver();
			xmlNamespaceResolver9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver9.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver9.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver9.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver9.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver9.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver9.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver9.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver9.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver9.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider27.Add(typeFromHandle27, new XamlTypeResolver(xmlNamespaceResolver9, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding16 = ((IMarkupExtension<BindingBase>)bindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider27);
			picker6.SetBinding(VisualElement.IsVisibleProperty, binding16);
			staticResourceExtension16.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
			Type? typeFromHandle28 = typeof(IProvideValueTarget);
			int length19;
			object[] array19 = new object[(length19 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array19, 2, length19);
			array19[0] = picker6;
			array19[1] = grid;
			object obj24;
			xamlServiceProvider28.Add(typeFromHandle28, obj24 = new SimpleValueTargetProvider(array19, Picker.ItemsSourceProperty, new NameScope[7] { nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider28.Add(typeof(IReferenceProvider), obj24);
			xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj24);
			xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(250, 29)));
			object obj25 = staticResourceExtension34.ProvideValue(xamlServiceProvider28);
			picker6.SetValue(Picker.ItemsSourceProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
			bindingExtension10.Mode = BindingMode.TwoWay;
			staticResourceExtension17.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
			Type? typeFromHandle29 = typeof(IProvideValueTarget);
			int length20;
			object[] array20 = new object[(length20 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array20, 3, length20);
			array20[0] = bindingExtension10;
			array20[1] = picker6;
			array20[2] = grid;
			object obj26;
			xamlServiceProvider29.Add(typeFromHandle29, obj26 = new SimpleValueTargetProvider(array20, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider29.Add(typeof(IReferenceProvider), obj26);
			xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj26);
			xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(251, 29)));
			object converter6 = staticResourceExtension35.ProvideValue(xamlServiceProvider29);
			bindingExtension10.Converter = (IValueConverter)converter6;
			staticResourceExtension18.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			Type? typeFromHandle30 = typeof(IProvideValueTarget);
			int length21;
			object[] array21 = new object[(length21 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array21, 3, length21);
			array21[0] = bindingExtension10;
			array21[1] = picker6;
			array21[2] = grid;
			object obj27;
			xamlServiceProvider30.Add(typeFromHandle30, obj27 = new SimpleValueTargetProvider(array21, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope139, nameScope139, nameScope139, nameScope139, nameScope134, nameScope27, nameScope25, nameScope }, root));
			xamlServiceProvider30.Add(typeof(IReferenceProvider), obj27);
			xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj27);
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(251, 29)));
			object converterParameter6 = staticResourceExtension36.ProvideValue(xamlServiceProvider30);
			bindingExtension10.ConverterParameter = converterParameter6;
			bindingExtension10.Path = "RearComfort";
			XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
			Type? typeFromHandle31 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver10 = new XmlNamespaceResolver();
			xmlNamespaceResolver10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver10.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver10.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver10.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver10.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver10.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver10.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver10.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver10.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver10.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider31.Add(typeFromHandle31, new XamlTypeResolver(xmlNamespaceResolver10, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding17 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider31);
			picker6.SetBinding(Picker.SelectedIndexProperty, binding17);
			picker6.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid.Children.Add(picker6);
			return grid;
		}
	}

	private bool first_appearing = true;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootStackLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryPassword;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSaveNewValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnPickODIS;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox switchIndividual;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox switchComfort;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	internal RKDSDatasetCoding Coding { get; private set; }

	public VagRKDSPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\VagRKDSPage.xaml.cs", 13);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\VagRKDSPage.xaml.cs", 21);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		Coding = (RKDSDatasetCoding)required;
		cv.BindingContext = Coding;
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\VagRKDSPage.xaml.cs", 32);
		if (first_appearing)
		{
			first_appearing = false;
			cv.IsEnabled = false;
			activityFrame.IsVisible = true;
			await Coding.UpdateCurrentState("");
			activityFrame.IsVisible = false;
			cv.IsEnabled = true;
		}
	}

	private async void BtnUpdateState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnUpdateState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\VagRKDSPage.xaml.cs", 48);
		UpdateState();
	}

	public async Task UpdateState()
	{
		LifecycleLogger.LogFire("UpdateState", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\VagRKDSPage.xaml.cs", 54);
		activityFrame.IsVisible = true;
		await Coding.UpdateCurrentState("");
		activityFrame.IsVisible = false;
	}

	private async void btnSaveState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSaveState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\VagRKDSPage.xaml.cs", 64);
		if (Coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", Translate.GetString("FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		if (SharedSettings.Current.CodingsCounter >= 3 && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", string.Format(Translate.GetString("coding_FreeCodingsFinished"), SharedSettings.Current.CodingsCounter, 3), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		activityFrame.IsVisible = true;
		cv.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				activityFrame.Text = text;
			});
		});
		CodingRequestResult codingRequestResult = await Coding.Execute(entryPassword.Value, "", "", progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
		}
		else
		{
			SharedSettings.Current.CodingsCounter++;
			await DisplayAlert(Coding.Name, Translate.GetString("coding_OperationFinished"), "OK");
		}
		activityFrame.IsVisible = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		cv.IsEnabled = true;
	}

	private async void btnPickODISXml_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPickODISXml_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\VagRKDSPage.xaml.cs", 112);
		if (Coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", Translate.GetString("FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		if (SharedSettings.Current.CodingsCounter >= 3 && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", string.Format(Translate.GetString("coding_FreeCodingsFinished"), SharedSettings.Current.CodingsCounter, 3), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		string text = await Coding.PickFileAsync();
		if (text == null)
		{
			return;
		}
		try
		{
			string text2 = Coding.ODISXmlToHex(text);
			if (text2 == null)
			{
				return;
			}
			activityFrame.IsVisible = true;
			cv.IsEnabled = false;
			Progress<string> progress = new Progress<string>((string text3) =>
			{
				MainThreadHelper.InvokeOnMainThread(() =>
				{
					activityFrame.Text = text3;
				});
			});
			CodingRequestResult codingRequestResult = await Coding.Execute(entryPassword.Value, text2, "", progress);
			if (codingRequestResult != CodingRequestResult.Success)
			{
				await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
			}
			else
			{
				SharedSettings.Current.CodingsCounter++;
				await DisplayAlert(Coding.Name, Translate.GetString("coding_OperationFinished"), "OK");
			}
			activityFrame.IsVisible = false;
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			cv.IsEnabled = true;
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("cv")]
	[MemberNotNull("rootStackLayout")]
	[MemberNotNull("entryPassword")]
	[MemberNotNull("btnSaveNewValue")]
	[MemberNotNull("btnPickODIS")]
	[MemberNotNull("switchIndividual")]
	[MemberNotNull("switchComfort")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter emptyStringToFalseConverter = new EmptyStringToFalseConverter();
		EmptyStringToTrueConverter emptyStringToTrueConverter = new EmptyStringToTrueConverter();
		VagCodingPlatformToTrueConverter value = new VagCodingPlatformToTrueConverter();
		IntToStringConverter intToStringConverter = new IntToStringConverter();
		DoubleToRKDSPressurePositionConverter value2 = new DoubleToRKDSPressurePositionConverter();
		Type typeFromHandle = typeof(string);
		string text = "--";
		string text2 = "0.5";
		string text3 = "0.6";
		string text4 = "0.7";
		string text5 = "0.8";
		string text6 = "0.9";
		string text7 = "1.0";
		string text8 = "1.1";
		string text9 = "1.2";
		string text10 = "1.3";
		string text11 = "1.4";
		string text12 = "1.5";
		string text13 = "1.6";
		string text14 = "1.7";
		string text15 = "1.8";
		string text16 = "1.9";
		string text17 = "2.0";
		string text18 = "2.1";
		string text19 = "2.2";
		string text20 = "2.3";
		string text21 = "2.4";
		string text22 = "2.5";
		string text23 = "2.6";
		string text24 = "2.7";
		string text25 = "2.8";
		string text26 = "2.9";
		string text27 = "3.0";
		string text28 = "3.1";
		string text29 = "3.2";
		string text30 = "3.3";
		string text31 = "3.4";
		string text32 = "3.5";
		string text33 = "3.6";
		string text34 = "3.7";
		string text35 = "3.8";
		string text36 = "3.9";
		string text37 = "4.0";
		string text38 = "4.1";
		string text39 = "4.2";
		string text40 = "4.3";
		string text41 = "4.4";
		string text42 = "4.5";
		string text43 = "4.6";
		string text44 = "4.7";
		string text45 = "4.8";
		string text46 = "4.9";
		string text47 = "5.0";
		string[] value3 = new string[47]
		{
			text, text2, text3, text4, text5, text6, text7, text8, text9, text10,
			text11, text12, text13, text14, text15, text16, text17, text18, text19, text20,
			text21, text22, text23, text24, text25, text26, text27, text28, text29, text30,
			text31, text32, text33, text34, text35, text36, text37, text38, text39, text40,
			text41, text42, text43, text44, text45, text46, text47
		};
		string value4 = "0.0";
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Span span = new Span();
		Span span2 = new Span();
		BindingExtension bindingExtension5 = new BindingExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label3 = new Label();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Span span4 = new Span();
		BindingExtension bindingExtension9 = new BindingExtension();
		Span span5 = new Span();
		FormattedString formattedString2 = new FormattedString();
		Label label4 = new Label();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension10 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		Type typeFromHandle2 = typeof(string);
		string text48 = "1";
		string text49 = "2";
		string text50 = "3";
		string text51 = "4";
		string text52 = "5";
		string text53 = "6";
		string text54 = "7";
		string text55 = "8";
		string text56 = "9";
		string text57 = "10";
		string[] value5 = new string[10] { text48, text49, text50, text51, text52, text53, text54, text55, text56, text57 };
		SettingsPicker settingsPicker = new SettingsPicker();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		VagRKDSPage vagRKDSPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(vagRKDSPage = this) ?? new NameScope());
		NameScope.SetNameScope(vagRKDSPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)vagRKDSPage);
		if (vagRKDSPage.StyleId == null)
		{
			vagRKDSPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootStackLayout", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "rootStackLayout";
		}
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryPassword", (object)settingsShortTextEntry);
		if (settingsShortTextEntry.StyleId == null)
		{
			settingsShortTextEntry.StyleId = "entryPassword";
		}
		label4.transientNamescope = nameScope;
		formattedString2.transientNamescope = nameScope;
		span4.transientNamescope = nameScope;
		span5.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSaveNewValue", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnSaveNewValue";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPickODIS", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnPickODIS";
		}
		settingsCheckBox.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("switchIndividual", (object)settingsCheckBox);
		if (settingsCheckBox.StyleId == null)
		{
			settingsCheckBox.StyleId = "switchIndividual";
		}
		settingsCheckBox2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("switchComfort", (object)settingsCheckBox2);
		if (settingsCheckBox2.StyleId == null)
		{
			settingsCheckBox2.StyleId = "switchComfort";
		}
		settingsPicker.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = vagRKDSPage;
		cv = collectionView;
		rootStackLayout = verticalStackLayout2;
		entryPassword = settingsShortTextEntry;
		btnSaveNewValue = settingsButton;
		btnPickODIS = settingsButton2;
		switchIndividual = settingsCheckBox;
		switchComfort = settingsCheckBox2;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		vagRKDSPage.SetBinding(Page.TitleProperty, binding);
		vagRKDSPage.Loaded += vagRKDSPage.page_Loaded;
		vagRKDSPage.Resources.Add("EmptyStringToFalseConverter", emptyStringToFalseConverter);
		vagRKDSPage.Resources.Add("EmptyStringToTrueConverter", emptyStringToTrueConverter);
		vagRKDSPage.Resources.Add("VagCodingPlatformToTrueConverter", value);
		vagRKDSPage.Resources.Add("IntToStringConverter", intToStringConverter);
		vagRKDSPage.Resources.Add("DoubleToRKDSPressurePositionConverter", value2);
		vagRKDSPage.Resources.Add("pressureValues", value3);
		vagRKDSPage.Resources.Add("doubleFormat", value4);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		collectionView.SetValue(Grid.RowProperty, 0);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension.Path = "Model.Tiresets";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(VagRKDSPage).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, binding2);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array2;
		int num;
		object[] array = (array2 = new object[(num = 0) + 4]);
		array[0] = verticalStackLayout2;
		array[1] = collectionView;
		array[2] = grid;
		array[3] = vagRKDSPage;
		object obj;
		xamlServiceProvider2.Add(typeFromHandle4, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, vagRKDSPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 63)));
		object obj2 = staticResourceExtension12.ProvideValue(xamlServiceProvider2);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array4;
		int num2;
		object[] array3 = (array4 = new object[(num2 = 0) + 5]);
		array3[0] = label;
		array3[1] = verticalStackLayout2;
		array3[2] = collectionView;
		array3[3] = grid;
		array3[4] = vagRKDSPage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle5, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, vagRKDSPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 25)));
		object obj4 = staticResourceExtension13.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension2.Path = "Name";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider4.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver2, typeof(VagRKDSPage).Assembly));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider4);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout2.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array6;
		int num3;
		object[] array5 = (array6 = new object[(num3 = 0) + 5]);
		array5[0] = label2;
		array5[1] = verticalStackLayout2;
		array5[2] = collectionView;
		array5[3] = grid;
		array5[4] = vagRKDSPage;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle7, obj5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, vagRKDSPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 28)));
		object obj6 = staticResourceExtension14.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension3.Path = "Description";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver3.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider6.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver3, typeof(VagRKDSPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider6);
		label2.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout2.Children.Add(label2);
		staticResourceExtension4.Key = "EmptyStringToFalseConverter";
		bindingExtension4.Converter = emptyStringToFalseConverter;
		bindingExtension4.Path = "InnerDescription";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver4.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver4.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider7.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver4, typeof(VagRKDSPage).Assembly));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider7);
		label3.SetBinding(VisualElement.IsVisibleProperty, binding5);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array8;
		int num4;
		object[] array7 = (array8 = new object[(num4 = 0) + 5]);
		array7[0] = label3;
		array7[1] = verticalStackLayout2;
		array7[2] = collectionView;
		array7[3] = grid;
		array7[4] = vagRKDSPage;
		object obj7;
		xamlServiceProvider8.Add(typeFromHandle10, obj7 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, vagRKDSPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 123)));
		object obj8 = staticResourceExtension15.ProvideValue(xamlServiceProvider8);
		label3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension2.Text = "common_Important";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding6);
		span.SetValue(Span.TextColorProperty, Colors.Red);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		bindingExtension5.Path = "InnerDescription";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver5.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver5.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider9.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver5, typeof(VagRKDSPage).Assembly));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider9);
		span3.SetBinding(Span.TextProperty, binding7);
		formattedString.Spans.Add(span3);
		label3.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout2.Children.Add(label3);
		bindingExtension6.Path = "PasswordVisible";
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver6.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver6.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver6.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider10.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver6, typeof(VagRKDSPage).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider10);
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, binding8);
		staticResourceExtension6.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array10;
		int num5;
		object[] array9 = (array10 = new object[(num5 = 0) + 5]);
		array9[0] = verticalStackLayout;
		array9[1] = verticalStackLayout2;
		array9[2] = collectionView;
		array9[3] = grid;
		array9[4] = vagRKDSPage;
		object obj9;
		xamlServiceProvider11.Add(typeFromHandle13, obj9 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, vagRKDSPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(99, 80)));
		object obj10 = staticResourceExtension16.ProvideValue(xamlServiceProvider11);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension3.Text = "coding_Password";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding9);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "Password";
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver7.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver7.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver7.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver7.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider12.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver7, typeof(VagRKDSPage).Assembly));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider12);
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, binding10);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		staticResourceExtension7.Key = "EmptyStringToFalseConverter";
		bindingExtension8.Converter = emptyStringToFalseConverter;
		bindingExtension8.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
		xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver8.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver8.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver8.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver8.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver8.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver8.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver8.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider13.Add(typeFromHandle15, new XamlTypeResolver(xmlNamespaceResolver8, typeof(VagRKDSPage).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider13);
		label4.SetBinding(VisualElement.IsVisibleProperty, binding11);
		staticResourceExtension8.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array12;
		int num6;
		object[] array11 = (array12 = new object[(num6 = 0) + 6]);
		array11[0] = label4;
		array11[1] = verticalStackLayout;
		array11[2] = verticalStackLayout2;
		array11[3] = collectionView;
		array11[4] = grid;
		array11[5] = vagRKDSPage;
		object obj11;
		xamlServiceProvider14.Add(typeFromHandle16, obj11 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, vagRKDSPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 123)));
		object obj12 = staticResourceExtension17.ProvideValue(xamlServiceProvider14);
		label4.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension4.Text = "coding_PasswordHint";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		span4.SetBinding(Span.TextProperty, binding12);
		formattedString2.Spans.Add(span4);
		bindingExtension9.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver9 = new XmlNamespaceResolver();
		xmlNamespaceResolver9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver9.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver9.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver9.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver9.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver9.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver9.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver9.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver9.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver9.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider15.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver9, typeof(VagRKDSPage).Assembly));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)bindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider15);
		span5.SetBinding(Span.TextProperty, binding13);
		formattedString2.Spans.Add(span5);
		label4.SetValue(Label.FormattedTextProperty, formattedString2);
		verticalStackLayout.Children.Add(label4);
		bindingExtension10.Mode = BindingMode.OneWay;
		staticResourceExtension9.Key = "EmptyStringToTrueConverter";
		bindingExtension10.Converter = emptyStringToTrueConverter;
		bindingExtension10.Path = "Password";
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver10 = new XmlNamespaceResolver();
		xmlNamespaceResolver10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver10.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver10.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver10.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver10.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver10.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver10.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver10.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver10.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver10.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider16.Add(typeFromHandle18, new XamlTypeResolver(xmlNamespaceResolver10, typeof(VagRKDSPage).Assembly));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider16);
		label5.SetBinding(VisualElement.IsVisibleProperty, binding14);
		staticResourceExtension10.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array14;
		int num7;
		object[] array13 = (array14 = new object[(num7 = 0) + 6]);
		array13[0] = label5;
		array13[1] = verticalStackLayout;
		array13[2] = verticalStackLayout2;
		array13[3] = collectionView;
		array13[4] = grid;
		array13[5] = vagRKDSPage;
		object obj13;
		xamlServiceProvider17.Add(typeFromHandle19, obj13 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, vagRKDSPage));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 29)));
		object obj14 = staticResourceExtension18.ProvideValue(xamlServiceProvider17);
		label5.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		translateExtension5.Text = "coding_PasswordNotRequired";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding15);
		verticalStackLayout.Children.Add(label5);
		translateExtension6.Text = "coding_Apply";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding16);
		settingsButton.Tapped += vagRKDSPage.btnSaveState_Clicked;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension7.Text = "codingDB_VagRKDS_WriteODISXml";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsButton2.Tapped += vagRKDSPage.btnPickODISXml_Clicked;
		verticalStackLayout.Children.Add(settingsButton2);
		translateExtension8.Text = "codingDB_VagRKDS_HasIndividualProfile";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding18);
		bindingExtension11.Path = "Model.IsIndividualVisible";
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver11 = new XmlNamespaceResolver();
		xmlNamespaceResolver11.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver11.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver11.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver11.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver11.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver11.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver11.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver11.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver11.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver11.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver11.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider18.Add(typeFromHandle20, new XamlTypeResolver(xmlNamespaceResolver11, typeof(VagRKDSPage).Assembly));
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)bindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider18);
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, binding19);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension9.Text = "codingDB_VagRKDS_HasComfortSet";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension12.Path = "Model.IsComfortVisible";
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver12 = new XmlNamespaceResolver();
		xmlNamespaceResolver12.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver12.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver12.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver12.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver12.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver12.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver12.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver12.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver12.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver12.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver12.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider19.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver12, typeof(VagRKDSPage).Assembly));
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider19);
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, binding21);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension10.Text = "codingDB_VagRKDS_TiresetsCount";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding22);
		bindingExtension13.Mode = BindingMode.TwoWay;
		staticResourceExtension11.Key = "IntToStringConverter";
		bindingExtension13.Converter = intToStringConverter;
		bindingExtension13.Path = "Model.TiresetsCount";
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver13 = new XmlNamespaceResolver();
		xmlNamespaceResolver13.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver13.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver13.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver13.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver13.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver13.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver13.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver13.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver13.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver13.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver13.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider20.Add(typeFromHandle22, new XamlTypeResolver(xmlNamespaceResolver13, typeof(VagRKDSPage).Assembly));
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)bindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider20);
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, binding23);
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value5);
		verticalStackLayout.Children.Add(settingsPicker);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, verticalStackLayout2);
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
		object[] array16;
		int num8;
		object[] array15 = (array16 = new object[(num8 = 0) + 4]);
		array15[0] = dataTemplate;
		array15[1] = collectionView;
		array15[2] = grid;
		array15[3] = vagRKDSPage;
		object[] parentValues = array15;
		VagRKDSPage root = vagRKDSPage;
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
			ColumnDefinition columnDefinition = new ColumnDefinition();
			ColumnDefinition columnDefinition2 = new ColumnDefinition();
			ColumnDefinition columnDefinition3 = new ColumnDefinition();
			RowDefinition rowDefinition = new RowDefinition();
			RowDefinition rowDefinition2 = new RowDefinition();
			RowDefinition rowDefinition3 = new RowDefinition();
			RowDefinition rowDefinition4 = new RowDefinition();
			RowDefinition rowDefinition5 = new RowDefinition();
			TranslateExtension translateExtension11 = new TranslateExtension();
			Label label6 = new Label();
			BindingExtension bindingExtension14 = new BindingExtension();
			Entry entry = new Entry();
			TranslateExtension translateExtension12 = new TranslateExtension();
			Label label7 = new Label();
			TranslateExtension translateExtension13 = new TranslateExtension();
			Label label8 = new Label();
			TranslateExtension translateExtension14 = new TranslateExtension();
			Label label9 = new Label();
			TranslateExtension translateExtension15 = new TranslateExtension();
			Label label10 = new Label();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
			BindingExtension bindingExtension15 = new BindingExtension();
			Picker picker = new Picker();
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
			BindingExtension bindingExtension16 = new BindingExtension();
			Picker picker2 = new Picker();
			TranslateExtension translateExtension16 = new TranslateExtension();
			Label label11 = new Label();
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
			BindingExtension bindingExtension17 = new BindingExtension();
			Picker picker3 = new Picker();
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
			BindingExtension bindingExtension18 = new BindingExtension();
			Picker picker4 = new Picker();
			ReferenceExtension referenceExtension = new ReferenceExtension();
			BindingExtension bindingExtension19 = new BindingExtension();
			TranslateExtension translateExtension17 = new TranslateExtension();
			Label label12 = new Label();
			ReferenceExtension referenceExtension2 = new ReferenceExtension();
			BindingExtension bindingExtension20 = new BindingExtension();
			StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension();
			BindingExtension bindingExtension21 = new BindingExtension();
			Picker picker5 = new Picker();
			ReferenceExtension referenceExtension3 = new ReferenceExtension();
			BindingExtension bindingExtension22 = new BindingExtension();
			StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension();
			BindingExtension bindingExtension23 = new BindingExtension();
			Picker picker6 = new Picker();
			Grid grid2 = new Grid();
			NameScope nameScope140 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope140);
			label6.transientNamescope = nameScope140;
			entry.transientNamescope = nameScope140;
			label7.transientNamescope = nameScope140;
			label8.transientNamescope = nameScope140;
			label9.transientNamescope = nameScope140;
			label10.transientNamescope = nameScope140;
			picker.transientNamescope = nameScope140;
			picker2.transientNamescope = nameScope140;
			label11.transientNamescope = nameScope140;
			picker3.transientNamescope = nameScope140;
			picker4.transientNamescope = nameScope140;
			label12.transientNamescope = nameScope140;
			picker5.transientNamescope = nameScope140;
			picker6.transientNamescope = nameScope140;
			columnDefinition.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
			((DefinitionCollection<ColumnDefinition>)grid2.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition);
			columnDefinition2.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
			((DefinitionCollection<ColumnDefinition>)grid2.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition2);
			columnDefinition3.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
			((DefinitionCollection<ColumnDefinition>)grid2.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition3);
			rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
			rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
			rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
			rowDefinition4.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition4);
			rowDefinition5.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition5);
			label6.SetValue(Grid.RowProperty, 0);
			label6.SetValue(Grid.ColumnProperty, 0);
			translateExtension11.Text = "codingDB_VagRKDS_TiresetName";
			BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
			label6.SetBinding(Label.TextProperty, binding24);
			label6.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label6);
			entry.SetValue(Grid.RowProperty, 0);
			entry.SetValue(Grid.ColumnProperty, 1);
			entry.SetValue(Grid.ColumnSpanProperty, 2);
			bindingExtension14.Mode = BindingMode.TwoWay;
			bindingExtension14.Path = "Name";
			XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
			Type? typeFromHandle23 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver14 = new XmlNamespaceResolver();
			xmlNamespaceResolver14.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver14.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver14.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver14.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver14.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver14.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver14.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver14.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver14.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver14.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver14.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider21.Add(typeFromHandle23, new XamlTypeResolver(xmlNamespaceResolver14, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding25 = ((IMarkupExtension<BindingBase>)bindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider21);
			entry.SetBinding(Entry.TextProperty, binding25);
			entry.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(entry);
			label7.SetValue(Grid.RowProperty, 1);
			label7.SetValue(Grid.ColumnProperty, 0);
			translateExtension12.Text = "codingDB_VagRKDS_LoadType";
			BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
			label7.SetBinding(Label.TextProperty, binding26);
			label7.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label7);
			label8.SetValue(Grid.RowProperty, 1);
			label8.SetValue(Grid.ColumnProperty, 1);
			translateExtension13.Text = "codingDB_VagRKDS_Front";
			BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
			label8.SetBinding(Label.TextProperty, binding27);
			label8.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label8);
			label9.SetValue(Grid.RowProperty, 1);
			label9.SetValue(Grid.ColumnProperty, 2);
			translateExtension14.Text = "codingDB_VagRKDS_Rear";
			BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
			label9.SetBinding(Label.TextProperty, binding28);
			label9.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label9);
			label10.SetValue(Grid.RowProperty, 2);
			label10.SetValue(Grid.ColumnProperty, 0);
			translateExtension15.Text = "codingDB_VagRKDS_FullLoad";
			BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
			label10.SetBinding(Label.TextProperty, binding29);
			label10.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label10);
			picker.SetValue(Grid.RowProperty, 2);
			picker.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension19.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
			Type? typeFromHandle24 = typeof(IProvideValueTarget);
			int length;
			object[] array17 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array17, 2, length);
			array17[0] = picker;
			array17[1] = grid2;
			object obj15;
			xamlServiceProvider22.Add(typeFromHandle24, obj15 = new SimpleValueTargetProvider(array17, Picker.ItemsSourceProperty, new NameScope[7] { nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider22.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(206, 29)));
			object obj16 = staticResourceExtension37.ProvideValue(xamlServiceProvider22);
			picker.SetValue(Picker.ItemsSourceProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
			bindingExtension15.Mode = BindingMode.TwoWay;
			staticResourceExtension20.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IProvideValueTarget);
			int length2;
			object[] array18 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array18, 3, length2);
			array18[0] = bindingExtension15;
			array18[1] = picker;
			array18[2] = grid2;
			object obj17;
			xamlServiceProvider23.Add(typeFromHandle25, obj17 = new SimpleValueTargetProvider(array18, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider23.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(207, 29)));
			object converter = staticResourceExtension38.ProvideValue(xamlServiceProvider23);
			bindingExtension15.Converter = (IValueConverter)converter;
			staticResourceExtension21.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length3;
			object[] array19 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array19, 3, length3);
			array19[0] = bindingExtension15;
			array19[1] = picker;
			array19[2] = grid2;
			object obj18;
			xamlServiceProvider24.Add(typeFromHandle26, obj18 = new SimpleValueTargetProvider(array19, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider24.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(207, 29)));
			object converterParameter = staticResourceExtension39.ProvideValue(xamlServiceProvider24);
			bindingExtension15.ConverterParameter = converterParameter;
			bindingExtension15.Path = "FrontFull";
			XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
			Type? typeFromHandle27 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver15 = new XmlNamespaceResolver();
			xmlNamespaceResolver15.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver15.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver15.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver15.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver15.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver15.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver15.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver15.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver15.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver15.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver15.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider25.Add(typeFromHandle27, new XamlTypeResolver(xmlNamespaceResolver15, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding30 = ((IMarkupExtension<BindingBase>)bindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider25);
			picker.SetBinding(Picker.SelectedIndexProperty, binding30);
			picker.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(picker);
			picker2.SetValue(Grid.RowProperty, 2);
			picker2.SetValue(Grid.ColumnProperty, 2);
			staticResourceExtension22.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
			Type? typeFromHandle28 = typeof(IProvideValueTarget);
			int length4;
			object[] array20 = new object[(length4 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array20, 2, length4);
			array20[0] = picker2;
			array20[1] = grid2;
			object obj19;
			xamlServiceProvider26.Add(typeFromHandle28, obj19 = new SimpleValueTargetProvider(array20, Picker.ItemsSourceProperty, new NameScope[7] { nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider26.Add(typeof(IReferenceProvider), obj19);
			xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj19);
			xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(212, 29)));
			object obj20 = staticResourceExtension40.ProvideValue(xamlServiceProvider26);
			picker2.SetValue(Picker.ItemsSourceProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
			bindingExtension16.Mode = BindingMode.TwoWay;
			staticResourceExtension23.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
			Type? typeFromHandle29 = typeof(IProvideValueTarget);
			int length5;
			object[] array21 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array21, 3, length5);
			array21[0] = bindingExtension16;
			array21[1] = picker2;
			array21[2] = grid2;
			object obj21;
			xamlServiceProvider27.Add(typeFromHandle29, obj21 = new SimpleValueTargetProvider(array21, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider27.Add(typeof(IReferenceProvider), obj21);
			xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj21);
			xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 29)));
			object converter2 = staticResourceExtension41.ProvideValue(xamlServiceProvider27);
			bindingExtension16.Converter = (IValueConverter)converter2;
			staticResourceExtension24.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
			Type? typeFromHandle30 = typeof(IProvideValueTarget);
			int length6;
			object[] array22 = new object[(length6 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array22, 3, length6);
			array22[0] = bindingExtension16;
			array22[1] = picker2;
			array22[2] = grid2;
			object obj22;
			xamlServiceProvider28.Add(typeFromHandle30, obj22 = new SimpleValueTargetProvider(array22, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider28.Add(typeof(IReferenceProvider), obj22);
			xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj22);
			xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 29)));
			object converterParameter2 = staticResourceExtension42.ProvideValue(xamlServiceProvider28);
			bindingExtension16.ConverterParameter = converterParameter2;
			bindingExtension16.Path = "RearFull";
			XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
			Type? typeFromHandle31 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver16 = new XmlNamespaceResolver();
			xmlNamespaceResolver16.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver16.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver16.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver16.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver16.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver16.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver16.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver16.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver16.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver16.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver16.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider29.Add(typeFromHandle31, new XamlTypeResolver(xmlNamespaceResolver16, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding31 = ((IMarkupExtension<BindingBase>)bindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider29);
			picker2.SetBinding(Picker.SelectedIndexProperty, binding31);
			picker2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(picker2);
			label11.SetValue(Grid.RowProperty, 3);
			label11.SetValue(Grid.ColumnProperty, 0);
			translateExtension16.Text = "codingDB_VagRKDS_PartialLoad";
			BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
			label11.SetBinding(Label.TextProperty, binding32);
			label11.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label11);
			picker3.SetValue(Grid.RowProperty, 3);
			picker3.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension25.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			Type? typeFromHandle32 = typeof(IProvideValueTarget);
			int length7;
			object[] array23 = new object[(length7 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array23, 2, length7);
			array23[0] = picker3;
			array23[1] = grid2;
			object obj23;
			xamlServiceProvider30.Add(typeFromHandle32, obj23 = new SimpleValueTargetProvider(array23, Picker.ItemsSourceProperty, new NameScope[7] { nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider30.Add(typeof(IReferenceProvider), obj23);
			xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj23);
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(223, 29)));
			object obj24 = staticResourceExtension43.ProvideValue(xamlServiceProvider30);
			picker3.SetValue(Picker.ItemsSourceProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
			bindingExtension17.Mode = BindingMode.TwoWay;
			staticResourceExtension26.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
			Type? typeFromHandle33 = typeof(IProvideValueTarget);
			int length8;
			object[] array24 = new object[(length8 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array24, 3, length8);
			array24[0] = bindingExtension17;
			array24[1] = picker3;
			array24[2] = grid2;
			object obj25;
			xamlServiceProvider31.Add(typeFromHandle33, obj25 = new SimpleValueTargetProvider(array24, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider31.Add(typeof(IReferenceProvider), obj25);
			xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj25);
			xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(224, 29)));
			object converter3 = staticResourceExtension44.ProvideValue(xamlServiceProvider31);
			bindingExtension17.Converter = (IValueConverter)converter3;
			staticResourceExtension27.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
			Type? typeFromHandle34 = typeof(IProvideValueTarget);
			int length9;
			object[] array25 = new object[(length9 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array25, 3, length9);
			array25[0] = bindingExtension17;
			array25[1] = picker3;
			array25[2] = grid2;
			object obj26;
			xamlServiceProvider32.Add(typeFromHandle34, obj26 = new SimpleValueTargetProvider(array25, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider32.Add(typeof(IReferenceProvider), obj26);
			xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj26);
			xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(224, 29)));
			object converterParameter3 = staticResourceExtension45.ProvideValue(xamlServiceProvider32);
			bindingExtension17.ConverterParameter = converterParameter3;
			bindingExtension17.Path = "FrontPartial";
			XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
			Type? typeFromHandle35 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver17 = new XmlNamespaceResolver();
			xmlNamespaceResolver17.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver17.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver17.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver17.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver17.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver17.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver17.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver17.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver17.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver17.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver17.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider33.Add(typeFromHandle35, new XamlTypeResolver(xmlNamespaceResolver17, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding33 = ((IMarkupExtension<BindingBase>)bindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider33);
			picker3.SetBinding(Picker.SelectedIndexProperty, binding33);
			picker3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(picker3);
			picker4.SetValue(Grid.RowProperty, 3);
			picker4.SetValue(Grid.ColumnProperty, 2);
			staticResourceExtension28.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
			Type? typeFromHandle36 = typeof(IProvideValueTarget);
			int length10;
			object[] array26 = new object[(length10 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array26, 2, length10);
			array26[0] = picker4;
			array26[1] = grid2;
			object obj27;
			xamlServiceProvider34.Add(typeFromHandle36, obj27 = new SimpleValueTargetProvider(array26, Picker.ItemsSourceProperty, new NameScope[7] { nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider34.Add(typeof(IReferenceProvider), obj27);
			xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj27);
			xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(229, 29)));
			object obj28 = staticResourceExtension46.ProvideValue(xamlServiceProvider34);
			picker4.SetValue(Picker.ItemsSourceProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
			bindingExtension18.Mode = BindingMode.TwoWay;
			staticResourceExtension29.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
			Type? typeFromHandle37 = typeof(IProvideValueTarget);
			int length11;
			object[] array27 = new object[(length11 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array27, 3, length11);
			array27[0] = bindingExtension18;
			array27[1] = picker4;
			array27[2] = grid2;
			object obj29;
			xamlServiceProvider35.Add(typeFromHandle37, obj29 = new SimpleValueTargetProvider(array27, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider35.Add(typeof(IReferenceProvider), obj29);
			xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj29);
			xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(230, 29)));
			object converter4 = staticResourceExtension47.ProvideValue(xamlServiceProvider35);
			bindingExtension18.Converter = (IValueConverter)converter4;
			staticResourceExtension30.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
			Type? typeFromHandle38 = typeof(IProvideValueTarget);
			int length12;
			object[] array28 = new object[(length12 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array28, 3, length12);
			array28[0] = bindingExtension18;
			array28[1] = picker4;
			array28[2] = grid2;
			object obj30;
			xamlServiceProvider36.Add(typeFromHandle38, obj30 = new SimpleValueTargetProvider(array28, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider36.Add(typeof(IReferenceProvider), obj30);
			xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj30);
			xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(230, 29)));
			object converterParameter4 = staticResourceExtension48.ProvideValue(xamlServiceProvider36);
			bindingExtension18.ConverterParameter = converterParameter4;
			bindingExtension18.Path = "RearPartial";
			XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
			Type? typeFromHandle39 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver18 = new XmlNamespaceResolver();
			xmlNamespaceResolver18.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver18.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver18.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver18.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver18.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver18.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver18.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver18.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver18.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver18.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver18.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider37.Add(typeFromHandle39, new XamlTypeResolver(xmlNamespaceResolver18, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding34 = ((IMarkupExtension<BindingBase>)bindingExtension18).ProvideValue((IServiceProvider)xamlServiceProvider37);
			picker4.SetBinding(Picker.SelectedIndexProperty, binding34);
			picker4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(picker4);
			label12.SetValue(Grid.RowProperty, 4);
			label12.SetValue(Grid.ColumnProperty, 0);
			referenceExtension.Name = "switchComfort";
			XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
			Type? typeFromHandle40 = typeof(IProvideValueTarget);
			int length13;
			object[] array29 = new object[(length13 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array29, 3, length13);
			array29[0] = bindingExtension19;
			array29[1] = label12;
			array29[2] = grid2;
			object obj31;
			xamlServiceProvider38.Add(typeFromHandle40, obj31 = new SimpleValueTargetProvider(array29, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider38.Add(typeof(IReferenceProvider), obj31);
			xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj31);
			object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider38);
			bindingExtension19.Source = source;
			bindingExtension19.Path = "IsToggled";
			XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
			Type? typeFromHandle41 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver19 = new XmlNamespaceResolver();
			xmlNamespaceResolver19.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver19.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver19.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver19.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver19.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver19.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver19.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver19.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver19.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver19.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver19.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider39.Add(typeFromHandle41, new XamlTypeResolver(xmlNamespaceResolver19, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding35 = ((IMarkupExtension<BindingBase>)bindingExtension19).ProvideValue((IServiceProvider)xamlServiceProvider39);
			label12.SetBinding(VisualElement.IsVisibleProperty, binding35);
			translateExtension17.Text = "codingDB_VagRKDS_ComfortLoad";
			BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
			label12.SetBinding(Label.TextProperty, binding36);
			label12.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label12);
			picker5.SetValue(Grid.RowProperty, 4);
			picker5.SetValue(Grid.ColumnProperty, 1);
			referenceExtension2.Name = "switchComfort";
			XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
			Type? typeFromHandle42 = typeof(IProvideValueTarget);
			int length14;
			object[] array30 = new object[(length14 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array30, 3, length14);
			array30[0] = bindingExtension20;
			array30[1] = picker5;
			array30[2] = grid2;
			object obj32;
			xamlServiceProvider40.Add(typeFromHandle42, obj32 = new SimpleValueTargetProvider(array30, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider40.Add(typeof(IReferenceProvider), obj32);
			xamlServiceProvider40.Add(typeof(IRootObjectProvider), obj32);
			object source2 = ((IMarkupExtension)referenceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider40);
			bindingExtension20.Source = source2;
			bindingExtension20.Path = "IsToggled";
			XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
			Type? typeFromHandle43 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver20 = new XmlNamespaceResolver();
			xmlNamespaceResolver20.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver20.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver20.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver20.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver20.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver20.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver20.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver20.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver20.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver20.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver20.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider41.Add(typeFromHandle43, new XamlTypeResolver(xmlNamespaceResolver20, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding37 = ((IMarkupExtension<BindingBase>)bindingExtension20).ProvideValue((IServiceProvider)xamlServiceProvider41);
			picker5.SetBinding(VisualElement.IsVisibleProperty, binding37);
			staticResourceExtension31.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
			Type? typeFromHandle44 = typeof(IProvideValueTarget);
			int length15;
			object[] array31 = new object[(length15 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array31, 2, length15);
			array31[0] = picker5;
			array31[1] = grid2;
			object obj33;
			xamlServiceProvider42.Add(typeFromHandle44, obj33 = new SimpleValueTargetProvider(array31, Picker.ItemsSourceProperty, new NameScope[7] { nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider42.Add(typeof(IReferenceProvider), obj33);
			xamlServiceProvider42.Add(typeof(IRootObjectProvider), obj33);
			xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(243, 29)));
			object obj34 = staticResourceExtension49.ProvideValue(xamlServiceProvider42);
			picker5.SetValue(Picker.ItemsSourceProperty, (obj34 == null || !typeof(BindingBase).IsAssignableFrom(obj34.GetType())) ? obj34 : obj34);
			bindingExtension21.Mode = BindingMode.TwoWay;
			staticResourceExtension32.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
			Type? typeFromHandle45 = typeof(IProvideValueTarget);
			int length16;
			object[] array32 = new object[(length16 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array32, 3, length16);
			array32[0] = bindingExtension21;
			array32[1] = picker5;
			array32[2] = grid2;
			object obj35;
			xamlServiceProvider43.Add(typeFromHandle45, obj35 = new SimpleValueTargetProvider(array32, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider43.Add(typeof(IReferenceProvider), obj35);
			xamlServiceProvider43.Add(typeof(IRootObjectProvider), obj35);
			xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(244, 29)));
			object converter5 = staticResourceExtension50.ProvideValue(xamlServiceProvider43);
			bindingExtension21.Converter = (IValueConverter)converter5;
			staticResourceExtension33.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
			Type? typeFromHandle46 = typeof(IProvideValueTarget);
			int length17;
			object[] array33 = new object[(length17 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array33, 3, length17);
			array33[0] = bindingExtension21;
			array33[1] = picker5;
			array33[2] = grid2;
			object obj36;
			xamlServiceProvider44.Add(typeFromHandle46, obj36 = new SimpleValueTargetProvider(array33, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider44.Add(typeof(IReferenceProvider), obj36);
			xamlServiceProvider44.Add(typeof(IRootObjectProvider), obj36);
			xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(244, 29)));
			object converterParameter5 = staticResourceExtension51.ProvideValue(xamlServiceProvider44);
			bindingExtension21.ConverterParameter = converterParameter5;
			bindingExtension21.Path = "FrontComfort";
			XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
			Type? typeFromHandle47 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver21 = new XmlNamespaceResolver();
			xmlNamespaceResolver21.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver21.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver21.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver21.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver21.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver21.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver21.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver21.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver21.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver21.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver21.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider45.Add(typeFromHandle47, new XamlTypeResolver(xmlNamespaceResolver21, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding38 = ((IMarkupExtension<BindingBase>)bindingExtension21).ProvideValue((IServiceProvider)xamlServiceProvider45);
			picker5.SetBinding(Picker.SelectedIndexProperty, binding38);
			picker5.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(picker5);
			picker6.SetValue(Grid.RowProperty, 4);
			picker6.SetValue(Grid.ColumnProperty, 2);
			referenceExtension3.Name = "switchComfort";
			XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
			Type? typeFromHandle48 = typeof(IProvideValueTarget);
			int length18;
			object[] array34 = new object[(length18 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array34, 3, length18);
			array34[0] = bindingExtension22;
			array34[1] = picker6;
			array34[2] = grid2;
			object obj37;
			xamlServiceProvider46.Add(typeFromHandle48, obj37 = new SimpleValueTargetProvider(array34, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider46.Add(typeof(IReferenceProvider), obj37);
			xamlServiceProvider46.Add(typeof(IRootObjectProvider), obj37);
			object source3 = ((IMarkupExtension)referenceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider46);
			bindingExtension22.Source = source3;
			bindingExtension22.Path = "IsToggled";
			XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
			Type? typeFromHandle49 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver22 = new XmlNamespaceResolver();
			xmlNamespaceResolver22.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver22.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver22.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver22.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver22.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver22.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver22.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver22.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver22.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver22.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver22.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider47.Add(typeFromHandle49, new XamlTypeResolver(xmlNamespaceResolver22, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding39 = ((IMarkupExtension<BindingBase>)bindingExtension22).ProvideValue((IServiceProvider)xamlServiceProvider47);
			picker6.SetBinding(VisualElement.IsVisibleProperty, binding39);
			staticResourceExtension34.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
			Type? typeFromHandle50 = typeof(IProvideValueTarget);
			int length19;
			object[] array35 = new object[(length19 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array35, 2, length19);
			array35[0] = picker6;
			array35[1] = grid2;
			object obj38;
			xamlServiceProvider48.Add(typeFromHandle50, obj38 = new SimpleValueTargetProvider(array35, Picker.ItemsSourceProperty, new NameScope[7] { nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider48.Add(typeof(IReferenceProvider), obj38);
			xamlServiceProvider48.Add(typeof(IRootObjectProvider), obj38);
			xamlServiceProvider48.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(250, 29)));
			object obj39 = staticResourceExtension52.ProvideValue(xamlServiceProvider48);
			picker6.SetValue(Picker.ItemsSourceProperty, (obj39 == null || !typeof(BindingBase).IsAssignableFrom(obj39.GetType())) ? obj39 : obj39);
			bindingExtension23.Mode = BindingMode.TwoWay;
			staticResourceExtension35.Key = "DoubleToRKDSPressurePositionConverter";
			StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
			{
				Key = "DoubleToRKDSPressurePositionConverter"
			};
			XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
			Type? typeFromHandle51 = typeof(IProvideValueTarget);
			int length20;
			object[] array36 = new object[(length20 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array36, 3, length20);
			array36[0] = bindingExtension23;
			array36[1] = picker6;
			array36[2] = grid2;
			object obj40;
			xamlServiceProvider49.Add(typeFromHandle51, obj40 = new SimpleValueTargetProvider(array36, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider49.Add(typeof(IReferenceProvider), obj40);
			xamlServiceProvider49.Add(typeof(IRootObjectProvider), obj40);
			xamlServiceProvider49.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(251, 29)));
			object converter6 = staticResourceExtension53.ProvideValue(xamlServiceProvider49);
			bindingExtension23.Converter = (IValueConverter)converter6;
			staticResourceExtension36.Key = "pressureValues";
			StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
			{
				Key = "pressureValues"
			};
			XamlServiceProvider xamlServiceProvider50 = new XamlServiceProvider();
			Type? typeFromHandle52 = typeof(IProvideValueTarget);
			int length21;
			object[] array37 = new object[(length21 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array37, 3, length21);
			array37[0] = bindingExtension23;
			array37[1] = picker6;
			array37[2] = grid2;
			object obj41;
			xamlServiceProvider50.Add(typeFromHandle52, obj41 = new SimpleValueTargetProvider(array37, typeof(BindingExtension).GetRuntimeProperty("ConverterParameter"), new NameScope[8] { nameScope140, nameScope140, nameScope140, nameScope140, nameScope135, nameScope28, nameScope26, nameScope2 }, root));
			xamlServiceProvider50.Add(typeof(IReferenceProvider), obj41);
			xamlServiceProvider50.Add(typeof(IRootObjectProvider), obj41);
			xamlServiceProvider50.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(251, 29)));
			object converterParameter6 = staticResourceExtension54.ProvideValue(xamlServiceProvider50);
			bindingExtension23.ConverterParameter = converterParameter6;
			bindingExtension23.Path = "RearComfort";
			XamlServiceProvider xamlServiceProvider51 = new XamlServiceProvider();
			Type? typeFromHandle53 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver23 = new XmlNamespaceResolver();
			xmlNamespaceResolver23.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver23.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver23.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver23.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver23.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver23.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver23.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver23.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver23.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver23.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver23.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider51.Add(typeFromHandle53, new XamlTypeResolver(xmlNamespaceResolver23, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase binding40 = ((IMarkupExtension<BindingBase>)bindingExtension23).ProvideValue((IServiceProvider)xamlServiceProvider51);
			picker6.SetBinding(Picker.SelectedIndexProperty, binding40);
			picker6.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(picker6);
			return grid2;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(collectionView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		vagRKDSPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
