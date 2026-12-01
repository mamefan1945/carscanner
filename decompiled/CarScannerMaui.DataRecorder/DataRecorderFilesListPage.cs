using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using MR.Gestures;

namespace CarScannerMaui.DataRecorder;

[XamlFilePath("DataRecorder\\DataRecorderFilesListPage.xaml")]
public class DataRecorderFilesListPage : AutoAdjustableContentPage
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_21
	{
		internal object[] parentValues;

		internal DataRecorderFilesListPage root;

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
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			ReferenceExtension referenceExtension = new ReferenceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Microsoft.Maui.Controls.CheckBox checkBox = new Microsoft.Maui.Controls.CheckBox();
			BindingExtension bindingExtension3 = new BindingExtension();
			Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Microsoft.Maui.Controls.Label label2 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			Microsoft.Maui.Controls.Label label3 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Grid grid = new Microsoft.Maui.Controls.Grid();
			MR.Gestures.Grid grid2 = new MR.Gestures.Grid();
			NameScope nameScope137 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope137);
			checkBox.transientNamescope = nameScope137;
			label.transientNamescope = nameScope137;
			label2.transientNamescope = nameScope137;
			label3.transientNamescope = nameScope137;
			grid.transientNamescope = nameScope137;
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0, 5.0));
			grid2.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
			grid2.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpacingProperty, 5.0);
			grid2.LongPressing += root.Item_LongPressing;
			staticResourceExtension.Key = "SettingsMinHeightRequest";
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
			{
				Key = "SettingsMinHeightRequest"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array, 1, length);
			array[0] = grid2;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.MinimumHeightRequestProperty, new NameScope[6] { nameScope137, nameScope137, nameScope75, nameScope16, nameScope13, nameScope }, root));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 25)));
			object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
			grid2.SetValue(VisualElement.MinimumHeightRequestProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
			grid2.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.Tapped += root.Item_Tapped;
			checkBox.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			checkBox.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "IsSelected";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
			xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver.Add("records", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_21).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
			checkBox.SetBinding(Microsoft.Maui.Controls.CheckBox.IsCheckedProperty, binding);
			referenceExtension.Name = "page";
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array2, 3, length2);
			array2[0] = bindingExtension2;
			array2[1] = checkBox;
			array2[2] = grid2;
			object obj3;
			xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array2, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope137, nameScope137, nameScope137, nameScope137, nameScope75, nameScope16, nameScope13, nameScope }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
			object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
			bindingExtension2.Source = source;
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "IsSelectionMode";
			bindingExtension2.TypedBinding = new TypedBinding<DataRecorderFilesListPage, bool>((DataRecorderFilesListPage P_0) => (P_0 != null) ? (P_0.IsSelectionMode, true) : default((bool, bool)), null, new Tuple<Func<DataRecorderFilesListPage, object>, string>[1]
			{
				new Tuple<Func<DataRecorderFilesListPage, object>, string>((DataRecorderFilesListPage P_0) => P_0, "IsSelectionMode")
			});
			bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
			bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
			bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
			bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
			bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
			bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
			bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
			bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
			BindingBase typedBinding = bindingExtension2.TypedBinding;
			checkBox.SetBinding(VisualElement.IsVisibleProperty, typedBinding);
			grid2.Children.Add(checkBox);
			label.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			label.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "NameWithSize";
			bindingExtension3.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.NameWithSize, true) : default((string, bool)), null, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "NameWithSize")
			});
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding2 = bindingExtension3.TypedBinding;
			label.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding2);
			grid2.Children.Add(label);
			label2.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			label2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			staticResourceExtension2.Key = "EmptyStringToFalseConverter";
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
			{
				Key = "EmptyStringToFalseConverter"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length3;
			object[] array3 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array3, 3, length3);
			array3[0] = bindingExtension4;
			array3[1] = label2;
			array3[2] = grid2;
			object obj4;
			xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array3, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope137, nameScope137, nameScope137, nameScope137, nameScope75, nameScope16, nameScope13, nameScope }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 29)));
			object converter = staticResourceExtension7.ProvideValue(xamlServiceProvider4);
			bindingExtension4.Converter = (IValueConverter)converter;
			bindingExtension4.Path = "CarName";
			bindingExtension4.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.CarName, true) : default((string, bool)), (FileToRecordProxy P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.CarName = P_1;
				}
			}, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "CarName")
			});
			bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
			bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
			bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
			bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
			bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
			bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
			bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
			bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
			BindingBase typedBinding3 = bindingExtension4.TypedBinding;
			label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
			bindingExtension5.Path = "CarName";
			bindingExtension5.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.CarName, true) : default((string, bool)), (FileToRecordProxy P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.CarName = P_1;
				}
			}, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "CarName")
			});
			bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
			bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
			bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
			bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
			bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
			bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
			bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
			bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
			BindingBase typedBinding4 = bindingExtension5.TypedBinding;
			label2.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding4);
			grid2.Children.Add(label2);
			label3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 2);
			label3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			staticResourceExtension3.Key = "EmptyStringToFalseConverter";
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
			{
				Key = "EmptyStringToFalseConverter"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length4;
			object[] array4 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array4, 3, length4);
			array4[0] = bindingExtension6;
			array4[1] = label3;
			array4[2] = grid2;
			object obj5;
			xamlServiceProvider5.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array4, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope137, nameScope137, nameScope137, nameScope137, nameScope75, nameScope16, nameScope13, nameScope }, root));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 29)));
			object converter2 = staticResourceExtension8.ProvideValue(xamlServiceProvider5);
			bindingExtension6.Converter = (IValueConverter)converter2;
			bindingExtension6.Path = "VIN";
			bindingExtension6.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.VIN, true) : default((string, bool)), (FileToRecordProxy P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.VIN = P_1;
				}
			}, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "VIN")
			});
			bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
			bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
			bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
			bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
			bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
			bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
			bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
			bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension6.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
			bindingExtension7.Path = "VIN";
			bindingExtension7.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.VIN, true) : default((string, bool)), (FileToRecordProxy P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.VIN = P_1;
				}
			}, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "VIN")
			});
			bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
			bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
			bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
			bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
			bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
			bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
			bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
			bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
			BindingBase typedBinding6 = bindingExtension7.TypedBinding;
			label3.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding6);
			grid2.Children.Add(label3);
			grid.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 3);
			grid.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			grid.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpanProperty, 2);
			grid.SetValue(View.MarginProperty, new Thickness(0.0, 2.0, 0.0, 2.0));
			staticResourceExtension4.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length5;
			object[] array5 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array5, 3, length5);
			array5[0] = appThemeBindingExtension;
			array5[1] = grid;
			array5[2] = grid2;
			object obj6;
			xamlServiceProvider6.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope137, nameScope137, nameScope137, nameScope137, nameScope75, nameScope16, nameScope13, nameScope }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 29)));
			object dark = staticResourceExtension9.ProvideValue(xamlServiceProvider6);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension5.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length6;
			object[] array6 = new object[(length6 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array6, 3, length6);
			array6[0] = appThemeBindingExtension;
			array6[1] = grid;
			array6[2] = grid2;
			object obj7;
			xamlServiceProvider7.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope137, nameScope137, nameScope137, nameScope137, nameScope75, nameScope16, nameScope13, nameScope }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 29)));
			object light = staticResourceExtension10.ProvideValue(xamlServiceProvider7);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 29)));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
			grid.SetBinding(VisualElement.BackgroundColorProperty, binding2);
			grid.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid2.Children.Add(grid);
			return grid2;
		}
	}

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private ToolbarItem toolbarCheck;

	private PermissionStatus _HasGPSAccess;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Grid rootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.VerticalStackLayout rootSettingsStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox cbGPSPermissionStatus;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnImport;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Grid gridMultiSelection;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Button btnExport;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Button btnAll;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Button btnDel;

	private RecorderedTracksViewModel Model { get; set; } = new RecorderedTracksViewModel();

	public bool IsSelectionMode
	{
		get
		{
			if (Model == null)
			{
				return false;
			}
			return Model.IsSelectionMode;
		}
		set
		{
			if (value == IsSelectionMode)
			{
				return;
			}
			LifecycleLogger.LogFire("IsSelectionMode", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 101);
			foreach (FileToRecordProxy recorderedTrack in Model.RecorderedTracks)
			{
				recorderedTrack.IsSelected = false;
			}
			Model.IsSelectionMode = value;
			if (IsSelectionMode)
			{
				toolbarCheck.IconImageSource = ImageSource.FromFile("toolbar_unchecked.png");
			}
			else
			{
				toolbarCheck.IconImageSource = ImageSource.FromFile("toolbar_checked.png");
			}
			OnPropertyChanged("IsSelectionMode");
		}
	}

	public bool RecordLocationDataProxy
	{
		get
		{
			return SharedSettings.Current.RecordLocationData;
		}
		set
		{
			if (value == SharedSettings.Current.RecordLocationData)
			{
				return;
			}
			if (value)
			{
				if (HasGPSPermission == PermissionStatus.Granted)
				{
					SharedSettings.Current.RecordLocationData = true;
					SharedSettings.Current.UseGPS = true;
				}
				else
				{
					AskForGPSPermission();
				}
			}
			else
			{
				SharedSettings.Current.RecordLocationData = false;
			}
			OnPropertyChanged("RecordLocationDataProxy");
		}
	}

	public PermissionStatus HasGPSPermission
	{
		get
		{
			return _HasGPSAccess;
		}
		set
		{
			_HasGPSAccess = value;
			OnPropertyChanged("HasGPSPermission");
		}
	}

	public DataRecorderFilesListPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 21);
		Content = new Microsoft.Maui.Controls.ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnRecords");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 45);
			InitializeComponent();
			toolbarCheck = new ToolbarItem("", "toolbar_checked.png", ToolbardCheck_Tapped);
			ToolbarItems.Add(toolbarCheck);
			Model.LoadListV2();
			cv.ItemsSource = Model.RecorderedTracks;
			activityFrame.IsVisible = false;
			wasLoaded = true;
			UpdateGPSState();
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		LifecycleLogger.LogFire("OnSizeAllocated", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 62);
		base.OnSizeAllocated(width, height);
		if (!wasLoaded)
		{
			return;
		}
		LifecycleLogger.LogFire("OnSizeAllocated", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 66);
		rootSettingsStack.InvalidateMeasure();
		rootSettingsStack.Layout(new Rect(0.0, 0.0, width, height));
		foreach (MR.Gestures.Grid item in cv.GetVisualTreeDescendants().OfType<MR.Gestures.Grid>())
		{
			item.InvalidateMeasure();
		}
	}

	private void ToolbardCheck_Tapped()
	{
		IsSelectionMode = !IsSelectionMode;
	}

	private async Task UpdateGPSState()
	{
		HasGPSPermission = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
	}

	private async Task AskForGPSPermission()
	{
		PermissionStatus permissionStatus = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
		if (permissionStatus == PermissionStatus.Granted)
		{
			HasGPSPermission = permissionStatus;
			RecordLocationDataProxy = true;
		}
		else
		{
			HasGPSPermission = permissionStatus;
			RecordLocationDataProxy = false;
		}
	}

	private void cv_Scrolled(object sender, ItemsViewScrolledEventArgs e)
	{
		for (int num = e.FirstVisibleItemIndex; num < e.LastVisibleItemIndex && num < Model.RecorderedTracks.Count; num++)
		{
			FileToRecordProxy fileToRecordProxy = Model.RecorderedTracks[num];
			if (fileToRecordProxy != null)
			{
				if (!fileToRecordProxy.SizeLoaded)
				{
					fileToRecordProxy.LoadSizeAndCreationTime();
				}
				if (!fileToRecordProxy.MetaLoaded)
				{
					fileToRecordProxy.LoadMeta();
				}
			}
		}
	}

	private async void Item_LongPressing(object sender, LongPressEventArgs e)
	{
		LifecycleLogger.LogFire("Item_LongPressing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 209);
		if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext }) || !(bindingContext is FileToRecordProxy file))
		{
			return;
		}
		string title = App.LocalizationManager["common_SelectAction"];
		string act_selectMany = App.LocalizationManager["DataRecorderFilesListPage_Act_SelectMany"];
		string act_delete = App.LocalizationManager["common_Delete"];
		string act_export = App.LocalizationManager["common_Export"];
		string act_rename = App.LocalizationManager["common_Rename"];
		string cancel = App.LocalizationManager["common_Cancel"];
		string text;
		if (OperatingSystem.IsIOS())
		{
			text = ((!IsSelectionMode) ? (await this.DisplayActionSheetCustom(title, cancel, act_delete, act_export, act_selectMany, act_rename)) : (await this.DisplayActionSheetCustom(title, cancel, act_selectMany, act_rename)));
		}
		else
		{
			text = ((!IsSelectionMode) ? (await this.DisplayActionSheetCustom(title, cancel, null, act_export, act_selectMany, act_rename, act_delete)) : (await this.DisplayActionSheetCustom(title, cancel, null, act_selectMany, act_rename)));
		}
		if (text == act_selectMany)
		{
			if (!IsSelectionMode)
			{
				IsSelectionMode = true;
			}
			file.IsSelected = true;
		}
		else if (text == act_delete)
		{
			if (IsSelectionMode)
			{
				switch (Enumerable.Count(Model.RecorderedTracks, (FileToRecordProxy fileToRecordProxy) => fileToRecordProxy.IsSelected))
				{
				case 0:
					return;
				case 1:
					await DeleteFile(file);
					break;
				default:
					await DeleteSelectedFiles();
					break;
				}
				IsSelectionMode = false;
			}
			else
			{
				await DeleteFile(file);
			}
		}
		else if (text == act_rename)
		{
			await Rename(file);
		}
		else if (text == act_export)
		{
			await ExportSingleFile(file);
		}
	}

	private async Task Rename(FileToRecordProxy file)
	{
		LifecycleLogger.LogFire("Rename", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 282);
		string text = await DisplayPromptAsync(App.LocalizationManager["DataRecorderFilesListPage_EnterNewName"], "", "OK", App.LocalizationManager["common_Cancel"], null, -1, null, file.Name);
		if (text == null || text == file.Name)
		{
			return;
		}
		try
		{
			string extension = Path.GetExtension(file.Path);
			string text2 = Path.Combine(Path.GetDirectoryName(file.Path), text + extension);
			File.Move(file.Path, text2, overwrite: true);
			file.UpdateFilePath(text2);
		}
		catch (Exception ex)
		{
			await DisplayAlert(App.LocalizationManager["common_Error"], ex.Message, "OK");
		}
	}

	private async Task DeleteSelectedFiles()
	{
		LifecycleLogger.LogFire("DeleteSelectedFiles", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 301);
		if (!(await DisplayAlert(App.LocalizationManager["DataRecorderFilesListPage_DeleteFilesTitle"], "", "OK", App.LocalizationManager["common_Cancel"])))
		{
			return;
		}
		foreach (FileToRecordProxy item in Model.RecorderedTracks.Where((FileToRecordProxy fileToRecordProxy) => fileToRecordProxy.IsSelected).ToList())
		{
			try
			{
				File.Delete(item.Path);
				Model.RecorderedTracks.Remove(item);
			}
			catch (Exception)
			{
			}
		}
		IsSelectionMode = false;
	}

	private async Task DeleteFile(FileToRecordProxy file)
	{
		LifecycleLogger.LogFire("DeleteFile", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 325);
		if (await DisplayAlert(App.LocalizationManager["DataRecorderFilesListPage_DeleteFileTitle"], string.Format(App.LocalizationManager["DataRecorderFilesListPage_DeleteFileText"], file.Name), "OK", App.LocalizationManager["common_Cancel"]))
		{
			try
			{
				File.Delete(file.Path);
				Model.RecorderedTracks.Remove(file);
			}
			catch (Exception)
			{
			}
		}
	}

	private async void Item_Tapped(object sender, TapEventArgs e)
	{
		LifecycleLogger.LogFire("Item_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 344);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: FileToRecordProxy bindingContext })
		{
			if (IsSelectionMode)
			{
				bindingContext.IsSelected = !bindingContext.IsSelected;
			}
			else
			{
				await OpenFile(bindingContext);
			}
		}
	}

	private async Task OpenFile(FileToRecordProxy fileproxy)
	{
		IDataRecordContainer recorder = null;
		activityFrame.IsVisible = true;
		cv.IsEnabled = false;
		string text = Path.GetExtension(fileproxy.Path).ToLowerInvariant();
		if (text == ".rec")
		{
			await Task.Run(() =>
			{
				recorder = RecorderedTracksViewModel.LoadRecorderFromFile(fileproxy.Path, SharedSettings.Current.RoundValuesInDataRecords);
			});
		}
		else
		{
			if (!(text == ".brc"))
			{
				await DisplayAlert("Error loading data record.", "Wrong extention", "OK");
				activityFrame.IsVisible = false;
				cv.IsEnabled = true;
				return;
			}
			await Task.Run(() =>
			{
				try
				{
					switch (BRCHelper.GetVersion(fileproxy.Path))
					{
					case BRCHelper.BRCType.V1:
						recorder = DataRecorder.LoadFromFile(fileproxy.Path, SharedSettings.Current.RoundValuesInDataRecords);
						break;
					case BRCHelper.BRCType.V2:
						recorder = DataRecordContainer.LoadFromFile(fileproxy.Path, readOnlyTitle: false, SharedSettings.Current.RoundValuesInDataRecords);
						break;
					}
				}
				catch (Exception)
				{
				}
			});
		}
		if (recorder != null)
		{
			DataRecorder.AdaptToNewUnits(recorder);
			DataRecordContainer.RemoveNaNs(recorder);
			recorder.AlignByTime(TimeSpan.FromMilliseconds(25L).TotalSeconds);
			activityFrame.IsVisible = false;
			cv.IsEnabled = true;
			await AppNavigation.GoToAsync(AppRoutes.DataRecorder.DataRecordItemsSelectorPage, recorder);
		}
		else
		{
			await DisplayAlertAsync("Error loading data record.", "Corruped data or file is locked.\nTry to restart Car Scanner if this file is in use right now", "OK");
			activityFrame.IsVisible = false;
			cv.IsEnabled = true;
		}
	}

	private void SettingsLabel_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsLabel_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 439);
		PermissionHelper.OpenPermissionsSettings();
	}

	private void btnAll_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnAll_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 445);
		foreach (FileToRecordProxy recorderedTrack in Model.RecorderedTracks)
		{
			recorderedTrack.IsSelected = true;
		}
	}

	private void btnExport_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnExport_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 454);
		ExportMultiple();
	}

	private async void btnDel_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnDel_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 460);
		await DeleteSelectedFiles();
	}

	private async Task ExportSingleFile(FileToRecordProxy fileproxy)
	{
		LifecycleLogger.LogFire("ExportSingleFile", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 467);
		try
		{
			string act_csv1 = Translate.GetString("DataRecorderFilesListPage_CSV1");
			string act_csv2 = Translate.GetString("DataRecorderFilesListPage_CSV2");
			string act_csv2_fill = Translate.GetString("DataRecorderFilesListPage_CSV2Fill");
			string act_brc = Translate.GetString("DataRecorderFilesListPage_BRC");
			string[] buttons = new string[4] { act_csv1, act_csv2, act_csv2_fill, act_brc };
			string format = await this.DisplayActionSheetCustom(App.LocalizationManager["DataRecorderFilesListPage_SelectExportFormat"], App.LocalizationManager["common_Cancel"], null, buttons);
			if (format == act_brc)
			{
				string path = fileproxy.Path;
				await ExportFileByPath(path);
			}
			else
			{
				if (!(format == act_csv1) && !(format == act_csv2) && !(format == act_csv2_fill))
				{
					return;
				}
				activityFrame.IsVisible = true;
				await Task.Delay(150);
				IDataRecordContainer recorder = null;
				string text = Path.GetExtension(fileproxy.Path).ToLowerInvariant();
				if (text == ".rec")
				{
					await Task.Run(() =>
					{
						recorder = RecorderedTracksViewModel.LoadRecorderFromFile(fileproxy.Path, SharedSettings.Current.RoundValuesInDataRecords);
					});
				}
				else
				{
					if (!(text == ".brc"))
					{
						await DisplayAlert("Error loading data record.", "Wrong extention", "OK");
						activityFrame.IsVisible = false;
						cv.IsEnabled = true;
						return;
					}
					await Task.Run(() =>
					{
						if (BRCHelper.GetVersion(fileproxy.Path) == BRCHelper.BRCType.V1)
						{
							recorder = DataRecorder.LoadFromFile(fileproxy.Path, SharedSettings.Current.RoundValuesInDataRecords);
						}
						else
						{
							recorder = DataRecordContainer.LoadFromFile(fileproxy.Path, readOnlyTitle: false, SharedSettings.Current.RoundValuesInDataRecords);
						}
					});
				}
				if (recorder == null)
				{
					await DisplayAlert("Error loading data record.", "Wrong extention", "OK");
					activityFrame.IsVisible = false;
					cv.IsEnabled = true;
					return;
				}
				string path2 = "";
				Progress<int> progress = new Progress<int>((int num) =>
				{
					MainThreadHelper.InvokeOnMainThread(() =>
					{
						activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + num + "%";
					});
				});
				CSVFormatVersion format_version = CSVFormatVersion.V2_Horizontal;
				if (format == act_csv1)
				{
					format_version = CSVFormatVersion.V1_Vertical;
				}
				if (format == act_csv2)
				{
					format_version = CSVFormatVersion.V2_Horizontal;
				}
				if (format == act_csv2_fill)
				{
					format_version = CSVFormatVersion.V3_HorizontalFillLastValue;
				}
				await Task.Run(() =>
				{
					path2 = Brc2CsvConverter.Convert(recorder, fileproxy.Name, progress, format_version);
				});
				await ExportFileByPath(path2);
				activityFrame.IsVisible = false;
				return;
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert(App.LocalizationManager["common_Error"], ex.Message, "OK");
		}
		finally
		{
			activityFrame.IsVisible = false;
			cv.IsEnabled = true;
		}
	}

	private async Task ExportMultiple()
	{
		List<FileToRecordProxy> selected = Model.RecorderedTracks.Where((FileToRecordProxy fileToRecordProxy) => fileToRecordProxy.IsSelected).ToList();
		if (selected.Count == 0)
		{
			return;
		}
		string act_csv1 = Translate.GetString("DataRecorderFilesListPage_CSV1");
		string act_csv2 = Translate.GetString("DataRecorderFilesListPage_CSV2");
		string act_csv2_fill = Translate.GetString("DataRecorderFilesListPage_CSV2Fill");
		string act_brc = Translate.GetString("DataRecorderFilesListPage_BRC");
		string[] buttons = new string[4] { act_csv1, act_csv2, act_csv2_fill, act_brc };
		string format = await this.DisplayActionSheetCustom(App.LocalizationManager["DataRecorderFilesListPage_SelectExportFormat"], App.LocalizationManager["common_Cancel"], null, buttons);
		if (format != act_csv1 && format != act_csv2 && format != act_csv2_fill && format != act_brc)
		{
			return;
		}
		CSVFormatVersion formatVersion = ((!(format == act_csv1)) ? ((!(format == act_csv2_fill)) ? CSVFormatVersion.V2_Horizontal : CSVFormatVersion.V3_HorizontalFillLastValue) : CSVFormatVersion.V1_Vertical);
		string outputPath = FileSystemHelper.GetCacheFilePath($"exported_records_{Guid.NewGuid():N}.zip");
		HashSet<string> usedEntryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int added = 0;
		int skipped = 0;
		int lastPercent = -1;
		bool zipCompleted = false;
		bool progressActive = true;
		IProgress<int> progress = new Progress<int>((int num) =>
		{
			if (progressActive)
			{
				num = Math.Clamp(num, 0, 100);
				if (num > lastPercent)
				{
					lastPercent = num;
					activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + num + "%";
				}
			}
		});
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n0%";
		activityFrame.IsVisible = true;
		cv.IsEnabled = false;
		btnExport.IsEnabled = false;
		try
		{
			using (FileStream output = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous))
			{
				using ZipArchive archive = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: false);
				for (int i2 = 0; i2 < selected.Count; i2++)
				{
					FileToRecordProxy fileproxy = selected[i2];
					string inputPath = null;
					bool temporaryCsv = false;
					bool entryStarted = false;
					try
					{
						if (format == act_brc)
						{
							inputPath = fileproxy.Path;
							goto IL_06f2;
						}
						IDataRecordContainer recorder;
						try
						{
							recorder = await Task.Run(() => LoadRecordForExport(fileproxy));
						}
						catch (Exception value)
						{
							LifecycleLogger.Log($"ExportMultiple: could not load {fileproxy.Path}: {value}", "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 638, writeToLog: true);
							skipped++;
							goto end_IL_03d7;
						}
						if (recorder == null)
						{
							LifecycleLogger.Log("ExportMultiple: unsupported or unreadable record: " + fileproxy.Path, "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 645, writeToLog: true);
							skipped++;
							continue;
						}
						int fileIndex = i2;
						IProgress<int> conversionProgress = new Progress<int>((int value6) =>
						{
							progress.Report((int)(((double)fileIndex + 0.8 * (double)Math.Clamp(value6, 0, 100) / 100.0) * 100.0 / (double)selected.Count));
						});
						try
						{
							inputPath = await Task.Run(() => Brc2CsvConverter.Convert(recorder, fileproxy.Name, conversionProgress, formatVersion));
							temporaryCsv = true;
						}
						catch (Exception value2)
						{
							LifecycleLogger.Log($"ExportMultiple: CSV conversion failed for {fileproxy.Path}: {value2}", "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 662, writeToLog: true);
							skipped++;
							goto end_IL_03d7;
						}
						goto IL_06f2;
						IL_06f2:
						if (string.IsNullOrEmpty(inputPath))
						{
							skipped++;
							goto end_IL_03d7;
						}
						FileStream input;
						try
						{
							input = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
						}
						catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
						{
							LifecycleLogger.Log($"ExportMultiple: could not open {inputPath}: {ex}", "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 683, writeToLog: true);
							skipped++;
							goto end_IL_03d7;
						}
						using (input)
						{
							string uniqueZipEntryName = GetUniqueZipEntryName(Path.GetFileName(inputPath), usedEntryNames);
							ZipArchiveEntry zipArchiveEntry = archive.CreateEntry(uniqueZipEntryName, CompressionLevel.Optimal);
							entryStarted = true;
							Stream entryStream = zipArchiveEntry.Open();
							try
							{
								int fileIndex2 = i2;
								double start = ((format == act_brc) ? 0.0 : 0.8);
								await Task.Run(async () =>
								{
									byte[] buffer = new byte[81920];
									long total = input.Length;
									long copied = 0L;
									while (true)
									{
										int num;
										int count = (num = await input.ReadAsync(buffer.AsMemory(0, buffer.Length)));
										if (num == 0)
										{
											break;
										}
										await entryStream.WriteAsync(buffer.AsMemory(0, count));
										copied += count;
										if (total > 0)
										{
											double num2 = Math.Min(1.0, (double)copied / (double)total);
											progress.Report((int)(((double)fileIndex2 + start + (1.0 - start) * num2) * 100.0 / (double)selected.Count));
										}
									}
								});
							}
							finally
							{
								if (entryStream != null)
								{
									((IDisposable)entryStream).Dispose();
								}
							}
							added++;
						}
						continue;
						end_IL_03d7:;
					}
					catch (Exception value3)
					{
						LifecycleLogger.Log($"ExportMultiple: ZIP entry failed for {fileproxy.Path}: {value3}", "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 722, writeToLog: true);
						if (entryStarted)
						{
							throw;
						}
						skipped++;
						continue;
					}
					finally
					{
						if (temporaryCsv && !string.IsNullOrEmpty(inputPath))
						{
							try
							{
								File.Delete(inputPath);
							}
							catch (Exception value4)
							{
								LifecycleLogger.Log($"ExportMultiple: could not remove temporary CSV {inputPath}: {value4}", "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 734, writeToLog: true);
							}
						}
						progress.Report(Math.Min(99, (int)(((double)i2 + 1.0) * 100.0 / (double)selected.Count)));
					}
				}
			}
			zipCompleted = true;
			if (added == 0)
			{
				await DisplayAlert(App.LocalizationManager["common_Error"], "No records could be exported.", "OK");
				return;
			}
			progress.Report(100);
			activityFrame.IsVisible = false;
			cv.IsEnabled = true;
			btnExport.IsEnabled = true;
			if (skipped > 0)
			{
				LifecycleLogger.Log($"ExportMultiple: added {added}, skipped {skipped} records", "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 756, writeToLog: true);
				await DisplayAlert(App.LocalizationManager["common_Error"], $"Exported {added} records; skipped {skipped} unavailable records.", "OK");
			}
			await ExportFileByPath(outputPath);
		}
		catch (Exception ex2)
		{
			LifecycleLogger.Log($"ExportMultiple: {ex2}", "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 764, writeToLog: true);
			await DisplayAlert(App.LocalizationManager["common_Error"], ex2.Message, "OK");
		}
		finally
		{
			progressActive = false;
			if (!zipCompleted || added == 0)
			{
				try
				{
					if (File.Exists(outputPath))
					{
						File.Delete(outputPath);
					}
				}
				catch (Exception value5)
				{
					LifecycleLogger.Log($"ExportMultiple: could not remove incomplete ZIP {outputPath}: {value5}", "ExportMultiple", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 775, writeToLog: true);
				}
			}
			activityFrame.IsVisible = false;
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			cv.IsEnabled = true;
			btnExport.IsEnabled = true;
		}
	}

	private static IDataRecordContainer LoadRecordForExport(FileToRecordProxy file)
	{
		string extension = Path.GetExtension(file.Path);
		if (extension.Equals(".rec", StringComparison.OrdinalIgnoreCase))
		{
			return RecorderedTracksViewModel.LoadRecorderFromFile(file.Path, SharedSettings.Current.RoundValuesInDataRecords);
		}
		if (extension.Equals(".brc", StringComparison.OrdinalIgnoreCase))
		{
			return BRCHelper.GetVersion(file.Path) switch
			{
				BRCHelper.BRCType.V1 => (IDataRecordContainer)DataRecorder.LoadFromFile(file.Path, SharedSettings.Current.RoundValuesInDataRecords), 
				BRCHelper.BRCType.V2 => DataRecordContainer.LoadFromFile(file.Path, readOnlyTitle: false, SharedSettings.Current.RoundValuesInDataRecords), 
				_ => null, 
			};
		}
		return null;
	}

	private static string GetUniqueZipEntryName(string originalName, HashSet<string> usedNames)
	{
		string fileName = Path.GetFileName(originalName);
		if (string.IsNullOrWhiteSpace(fileName))
		{
			throw new InvalidDataException("ZIP entry filename is empty.");
		}
		if (usedNames.Add(fileName))
		{
			return fileName;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		string extension = Path.GetExtension(fileName);
		int num = 1;
		string text;
		while (true)
		{
			text = $"{fileNameWithoutExtension} ({num}){extension}";
			if (usedNames.Add(text))
			{
				break;
			}
			num++;
		}
		return text;
	}

	private async Task ExportFileByPath(string outputPath)
	{
		if (!File.Exists(outputPath))
		{
			return;
		}
		if (OperatingSystem.IsAndroid())
		{
			string exportVariantSend = Translate.GetString("DataRecorderFilesListPage_ExportSend");
			string exportVariantFile = Translate.GetString("DataRecorderFilesListPage_ExportFile");
			string text = await this.DisplayActionSheetCustom(Translate.GetString("DataRecorderFilesListPage_ExportMode"), App.LocalizationManager["common_Cancel"], null, exportVariantFile, exportVariantSend);
			if (text == exportVariantSend)
			{
				await Email.ComposeAsync(new EmailMessage("Car Scanner records", "")
				{
					Attachments = 
					{
						new EmailAttachment(outputPath)
					}
				});
				return;
			}
			if (text != exportVariantFile)
			{
				return;
			}
		}
		Rect presentationSourceBounds = ((OperatingSystem.IsIOS() && DeviceInfo.Idiom == DeviceIdiom.Tablet) ? new Rect(0.0, 0.0, Math.Max(1.0, Width), Math.Max(1.0, Height)) : Rect.Zero);
		await Share.RequestAsync(new ShareFileRequest(new ShareFile(outputPath))
		{
			PresentationSourceBounds = presentationSourceBounds
		});
	}

	private async void btnImport_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnImport_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderFilesListPage.xaml.cs", 856);
		try
		{
			FileResult fileResult = await FilePicker.PickAsync();
			if (fileResult == null || !".brc".Equals(Path.GetExtension(fileResult.FileName), StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			using (FileStream outFileStream = File.Create(FileSystemHelper.GetLocalFilePath(fileResult.FileName)))
			{
				using Stream inFileStream = await fileResult.OpenReadAsync();
				await inFileStream.CopyToAsync(outFileStream);
			}
			cv.ItemsSource = null;
			await Task.Run(() =>
			{
				Model.LoadListV2();
			});
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				cv.ItemsSource = Model.RecorderedTracks;
				activityFrame.IsVisible = false;
			});
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootGrid")]
	[MemberNotNull("cv")]
	[MemberNotNull("rootSettingsStack")]
	[MemberNotNull("cbGPSPermissionStatus")]
	[MemberNotNull("btnImport")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("gridMultiSelection")]
	[MemberNotNull("btnExport")]
	[MemberNotNull("btnAll")]
	[MemberNotNull("btnDel")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter value = new EmptyStringToFalseConverter();
		PermissionStatusToColorConverter value2 = new PermissionStatusToColorConverter();
		PermissionStatusToStringConverter value3 = new PermissionStatusToStringConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension3 = new TranslateExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension4 = new TranslateExtension();
		ReferenceExtension referenceExtension2 = new ReferenceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SharedSettings current2 = SharedSettings.Current;
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		Microsoft.Maui.Controls.VerticalStackLayout verticalStackLayout = new Microsoft.Maui.Controls.VerticalStackLayout();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		ReferenceExtension referenceExtension3 = new ReferenceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Microsoft.Maui.Controls.Button button = new Microsoft.Maui.Controls.Button();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Microsoft.Maui.Controls.Button button2 = new Microsoft.Maui.Controls.Button();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Microsoft.Maui.Controls.Button button3 = new Microsoft.Maui.Controls.Button();
		Microsoft.Maui.Controls.Grid grid = new Microsoft.Maui.Controls.Grid();
		Microsoft.Maui.Controls.Grid grid2 = new Microsoft.Maui.Controls.Grid();
		DataRecorderFilesListPage dataRecorderFilesListPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dataRecorderFilesListPage = this) ?? new NameScope());
		NameScope.SetNameScope(dataRecorderFilesListPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)dataRecorderFilesListPage);
		if (dataRecorderFilesListPage.StyleId == null)
		{
			dataRecorderFilesListPage.StyleId = "page";
		}
		grid2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootGrid", (object)grid2);
		if (grid2.StyleId == null)
		{
			grid2.StyleId = "rootGrid";
		}
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootSettingsStack", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "rootSettingsStack";
		}
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cbGPSPermissionStatus", (object)settingsCheckBox2);
		if (settingsCheckBox2.StyleId == null)
		{
			settingsCheckBox2.StyleId = "cbGPSPermissionStatus";
		}
		settingsLabel.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnImport", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnImport";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridMultiSelection", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "gridMultiSelection";
		}
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnExport", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnExport";
		}
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAll", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnAll";
		}
		button3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDel", (object)button3);
		if (button3.StyleId == null)
		{
			button3.StyleId = "btnDel";
		}
		page = dataRecorderFilesListPage;
		rootGrid = grid2;
		cv = collectionView;
		rootSettingsStack = verticalStackLayout;
		cbGPSPermissionStatus = settingsCheckBox2;
		btnImport = settingsAction;
		this.activityFrame = activityFrame;
		gridMultiSelection = grid;
		btnExport = button;
		btnAll = button2;
		btnDel = button3;
		translateExtension.Text = "main_btnRecords";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dataRecorderFilesListPage.SetBinding(Page.TitleProperty, binding);
		dataRecorderFilesListPage.Resources.Add("EmptyStringToFalseConverter", value);
		dataRecorderFilesListPage.Resources.Add("PermissionStatusToColorConverter", value2);
		dataRecorderFilesListPage.Resources.Add("PermissionStatusToStringConverter", value3);
		grid2.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		collectionView.Scrolled += dataRecorderFilesListPage.cv_Scrolled;
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0, 0.0, 0.0));
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout;
		array[1] = collectionView;
		array[2] = grid2;
		array[3] = dataRecorderFilesListPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 21)));
		object obj2 = staticResourceExtension16.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "DataRecorderFilesListPage_RecordData";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsCheckBox.SetValue(BindableObject.BindingContextProperty, current);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "RecordData";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.RecordData, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.RecordData = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "RecordData")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension3.Text = "DataRecorderFilesListPage_RecordGPS";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = settingsCheckBox2;
		array2[1] = verticalStackLayout;
		array2[2] = collectionView;
		array2[3] = grid2;
		array2[4] = dataRecorderFilesListPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, BindableObject.BindingContextProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		object obj4 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		settingsCheckBox2.SetValue(BindableObject.BindingContextProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "RecordLocationDataProxy";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("records", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(DataRecorderFilesListPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider3);
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, binding4);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension4.Text = "settingsVehicleOptions_GPSPermissionStatus";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding5);
		referenceExtension2.Name = "page";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = settingsLabel;
		array3[1] = verticalStackLayout;
		array3[2] = collectionView;
		array3[3] = grid2;
		array3[4] = dataRecorderFilesListPage;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array3, BindableObject.BindingContextProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		object obj6 = ((IMarkupExtension)referenceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider4);
		settingsLabel.SetValue(BindableObject.BindingContextProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "RecordLocationDataProxy";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("records", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(DataRecorderFilesListPage).Assembly));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider5);
		settingsLabel.SetBinding(VisualElement.IsVisibleProperty, binding6);
		settingsLabel.Tapped += dataRecorderFilesListPage.SettingsLabel_Tapped;
		bindingExtension4.Mode = BindingMode.OneWay;
		staticResourceExtension2.Key = "PermissionStatusToColorConverter";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "PermissionStatusToColorConverter"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = bindingExtension4;
		array4[1] = settingsLabel;
		array4[2] = verticalStackLayout;
		array4[3] = collectionView;
		array4[4] = grid2;
		array4[5] = dataRecorderFilesListPage;
		object obj7;
		xamlServiceProvider6.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array4, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 25)));
		object converter = staticResourceExtension17.ProvideValue(xamlServiceProvider6);
		bindingExtension4.Converter = (IValueConverter)converter;
		bindingExtension4.Path = "HasGPSPermission";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
		xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver3.Add("records", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver3.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider7.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver3, typeof(DataRecorderFilesListPage).Assembly));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider7);
		settingsLabel.SetBinding(SettingsLabel.ValueFontColorProperty, binding7);
		bindingExtension5.Mode = BindingMode.OneWay;
		staticResourceExtension3.Key = "PermissionStatusToStringConverter";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "PermissionStatusToStringConverter"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = bindingExtension5;
		array5[1] = settingsLabel;
		array5[2] = verticalStackLayout;
		array5[3] = collectionView;
		array5[4] = grid2;
		array5[5] = dataRecorderFilesListPage;
		object obj8;
		xamlServiceProvider8.Add(typeFromHandle8, obj8 = new SimpleValueTargetProvider(array5, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 25)));
		object converter2 = staticResourceExtension18.ProvideValue(xamlServiceProvider8);
		bindingExtension5.Converter = (IValueConverter)converter2;
		bindingExtension5.Path = "HasGPSPermission";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
		xmlNamespaceResolver4.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver4.Add("records", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver4.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver4.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider9.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver4, typeof(DataRecorderFilesListPage).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider9);
		settingsLabel.SetBinding(SettingsLabel.ValueProperty, binding8);
		verticalStackLayout.Children.Add(settingsLabel);
		translateExtension5.Text = "DataRecorderFilesListPage_RoundValuesInDataRecords";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsCheckBox3.SetValue(BindableObject.BindingContextProperty, current2);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "RoundValuesInDataRecords";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.RoundValuesInDataRecords, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.RoundValuesInDataRecords = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "RoundValuesInDataRecords")
		});
		bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
		bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
		bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
		bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
		bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
		bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
		bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
		bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
		BindingBase typedBinding2 = bindingExtension6.TypedBinding;
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding2);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension6.Text = "common_Import";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsAction.Tapped += dataRecorderFilesListPage.btnImport_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, verticalStackLayout);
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
		object[] array6 = new object[0 + 4];
		array6[0] = dataTemplate;
		array6[1] = collectionView;
		array6[2] = grid2;
		array6[3] = dataRecorderFilesListPage;
		object[] parentValues = array6;
		DataRecorderFilesListPage root = dataRecorderFilesListPage;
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
			StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
			BindingExtension bindingExtension8 = new BindingExtension();
			ReferenceExtension referenceExtension4 = new ReferenceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Microsoft.Maui.Controls.CheckBox checkBox = new Microsoft.Maui.Controls.CheckBox();
			BindingExtension bindingExtension10 = new BindingExtension();
			Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension();
			BindingExtension bindingExtension11 = new BindingExtension();
			BindingExtension bindingExtension12 = new BindingExtension();
			Microsoft.Maui.Controls.Label label2 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension();
			BindingExtension bindingExtension13 = new BindingExtension();
			BindingExtension bindingExtension14 = new BindingExtension();
			Microsoft.Maui.Controls.Label label3 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Grid grid3 = new Microsoft.Maui.Controls.Grid();
			MR.Gestures.Grid grid4 = new MR.Gestures.Grid();
			NameScope nameScope138 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope138);
			checkBox.transientNamescope = nameScope138;
			label.transientNamescope = nameScope138;
			label2.transientNamescope = nameScope138;
			label3.transientNamescope = nameScope138;
			grid3.transientNamescope = nameScope138;
			grid4.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0, 5.0));
			grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
			grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpacingProperty, 5.0);
			grid4.LongPressing += root.Item_LongPressing;
			staticResourceExtension31.Key = "SettingsMinHeightRequest";
			StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
			{
				Key = "SettingsMinHeightRequest"
			};
			XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
			Type? typeFromHandle24 = typeof(IProvideValueTarget);
			int length;
			object[] array20 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array20, 1, length);
			array20[0] = grid4;
			object obj28;
			xamlServiceProvider27.Add(typeFromHandle24, obj28 = new SimpleValueTargetProvider(array20, VisualElement.MinimumHeightRequestProperty, new NameScope[6] { nameScope138, nameScope138, nameScope76, nameScope17, nameScope14, nameScope2 }, root));
			xamlServiceProvider27.Add(typeof(IReferenceProvider), obj28);
			xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj28);
			xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 25)));
			object obj29 = staticResourceExtension36.ProvideValue(xamlServiceProvider27);
			grid4.SetValue(VisualElement.MinimumHeightRequestProperty, (obj29 == null || !typeof(BindingBase).IsAssignableFrom(obj29.GetType())) ? ((object)(double)obj29) : obj29);
			grid4.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid4.Tapped += root.Item_Tapped;
			checkBox.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			checkBox.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension8.Mode = BindingMode.OneWay;
			bindingExtension8.Path = "IsSelected";
			XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
			xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver6.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
			xmlNamespaceResolver6.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver6.Add("records", "clr-namespace:CarScannerMaui.DataRecorder");
			xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver6.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver6.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
			xamlServiceProvider28.Add(typeFromHandle25, new XamlTypeResolver(xmlNamespaceResolver6, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_21).Assembly));
			BindingBase binding18 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider28);
			checkBox.SetBinding(Microsoft.Maui.Controls.CheckBox.IsCheckedProperty, binding18);
			referenceExtension4.Name = "page";
			XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length2;
			object[] array21 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array21, 3, length2);
			array21[0] = bindingExtension9;
			array21[1] = checkBox;
			array21[2] = grid4;
			object obj30;
			xamlServiceProvider29.Add(typeFromHandle26, obj30 = new SimpleValueTargetProvider(array21, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope138, nameScope138, nameScope138, nameScope138, nameScope76, nameScope17, nameScope14, nameScope2 }, root));
			xamlServiceProvider29.Add(typeof(IReferenceProvider), obj30);
			xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj30);
			object source2 = ((IMarkupExtension)referenceExtension4).ProvideValue((IServiceProvider)xamlServiceProvider29);
			bindingExtension9.Source = source2;
			bindingExtension9.Mode = BindingMode.OneWay;
			bindingExtension9.Path = "IsSelectionMode";
			bindingExtension9.TypedBinding = new TypedBinding<DataRecorderFilesListPage, bool>((DataRecorderFilesListPage P_0) => (P_0 != null) ? (P_0.IsSelectionMode, true) : default((bool, bool)), null, new Tuple<Func<DataRecorderFilesListPage, object>, string>[1]
			{
				new Tuple<Func<DataRecorderFilesListPage, object>, string>((DataRecorderFilesListPage P_0) => P_0, "IsSelectionMode")
			});
			bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
			bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
			bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
			bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
			bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
			bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
			bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
			bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
			BindingBase typedBinding3 = bindingExtension9.TypedBinding;
			checkBox.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
			grid4.Children.Add(checkBox);
			label.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			label.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			bindingExtension10.Mode = BindingMode.OneWay;
			bindingExtension10.Path = "NameWithSize";
			bindingExtension10.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.NameWithSize, true) : default((string, bool)), null, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "NameWithSize")
			});
			bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
			bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
			bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
			bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
			bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
			bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
			bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
			bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
			BindingBase typedBinding4 = bindingExtension10.TypedBinding;
			label.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding4);
			grid4.Children.Add(label);
			label2.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			label2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			staticResourceExtension32.Key = "EmptyStringToFalseConverter";
			StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
			{
				Key = "EmptyStringToFalseConverter"
			};
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			Type? typeFromHandle27 = typeof(IProvideValueTarget);
			int length3;
			object[] array22 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array22, 3, length3);
			array22[0] = bindingExtension11;
			array22[1] = label2;
			array22[2] = grid4;
			object obj31;
			xamlServiceProvider30.Add(typeFromHandle27, obj31 = new SimpleValueTargetProvider(array22, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope138, nameScope138, nameScope138, nameScope138, nameScope76, nameScope17, nameScope14, nameScope2 }, root));
			xamlServiceProvider30.Add(typeof(IReferenceProvider), obj31);
			xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj31);
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 29)));
			object converter3 = staticResourceExtension37.ProvideValue(xamlServiceProvider30);
			bindingExtension11.Converter = (IValueConverter)converter3;
			bindingExtension11.Path = "CarName";
			bindingExtension11.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.CarName, true) : default((string, bool)), (FileToRecordProxy P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.CarName = P_1;
				}
			}, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "CarName")
			});
			bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
			bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
			bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
			bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
			bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
			bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
			bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
			bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension11.TypedBinding;
			label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
			bindingExtension12.Path = "CarName";
			bindingExtension12.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.CarName, true) : default((string, bool)), (FileToRecordProxy P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.CarName = P_1;
				}
			}, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "CarName")
			});
			bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
			bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
			bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
			bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
			bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
			bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
			bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
			bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
			BindingBase typedBinding6 = bindingExtension12.TypedBinding;
			label2.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding6);
			grid4.Children.Add(label2);
			label3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 2);
			label3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			staticResourceExtension33.Key = "EmptyStringToFalseConverter";
			StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
			{
				Key = "EmptyStringToFalseConverter"
			};
			XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
			Type? typeFromHandle28 = typeof(IProvideValueTarget);
			int length4;
			object[] array23 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array23, 3, length4);
			array23[0] = bindingExtension13;
			array23[1] = label3;
			array23[2] = grid4;
			object obj32;
			xamlServiceProvider31.Add(typeFromHandle28, obj32 = new SimpleValueTargetProvider(array23, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope138, nameScope138, nameScope138, nameScope138, nameScope76, nameScope17, nameScope14, nameScope2 }, root));
			xamlServiceProvider31.Add(typeof(IReferenceProvider), obj32);
			xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj32);
			xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 29)));
			object converter4 = staticResourceExtension38.ProvideValue(xamlServiceProvider31);
			bindingExtension13.Converter = (IValueConverter)converter4;
			bindingExtension13.Path = "VIN";
			bindingExtension13.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.VIN, true) : default((string, bool)), (FileToRecordProxy P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.VIN = P_1;
				}
			}, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "VIN")
			});
			bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
			bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
			bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
			bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
			bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
			bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
			bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
			bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
			BindingBase typedBinding7 = bindingExtension13.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
			bindingExtension14.Path = "VIN";
			bindingExtension14.TypedBinding = new TypedBinding<FileToRecordProxy, string>((FileToRecordProxy P_0) => (P_0 != null) ? (P_0.VIN, true) : default((string, bool)), (FileToRecordProxy P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.VIN = P_1;
				}
			}, new Tuple<Func<FileToRecordProxy, object>, string>[1]
			{
				new Tuple<Func<FileToRecordProxy, object>, string>((FileToRecordProxy P_0) => P_0, "VIN")
			});
			bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
			bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
			bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
			bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
			bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
			bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
			bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
			bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
			BindingBase typedBinding8 = bindingExtension14.TypedBinding;
			label3.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding8);
			grid4.Children.Add(label3);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 3);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpanProperty, 2);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 2.0, 0.0, 2.0));
			staticResourceExtension34.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
			Type? typeFromHandle29 = typeof(IProvideValueTarget);
			int length5;
			object[] array24 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array24, 3, length5);
			array24[0] = appThemeBindingExtension4;
			array24[1] = grid3;
			array24[2] = grid4;
			object obj33;
			xamlServiceProvider32.Add(typeFromHandle29, obj33 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope138, nameScope138, nameScope138, nameScope138, nameScope76, nameScope17, nameScope14, nameScope2 }, root));
			xamlServiceProvider32.Add(typeof(IReferenceProvider), obj33);
			xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj33);
			xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 29)));
			object dark4 = staticResourceExtension39.ProvideValue(xamlServiceProvider32);
			appThemeBindingExtension4.Dark = dark4;
			staticResourceExtension35.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
			Type? typeFromHandle30 = typeof(IProvideValueTarget);
			int length6;
			object[] array25 = new object[(length6 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array25, 3, length6);
			array25[0] = appThemeBindingExtension4;
			array25[1] = grid3;
			array25[2] = grid4;
			object obj34;
			xamlServiceProvider33.Add(typeFromHandle30, obj34 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope138, nameScope138, nameScope138, nameScope138, nameScope76, nameScope17, nameScope14, nameScope2 }, root));
			xamlServiceProvider33.Add(typeof(IReferenceProvider), obj34);
			xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj34);
			xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 29)));
			object light4 = staticResourceExtension40.ProvideValue(xamlServiceProvider33);
			appThemeBindingExtension4.Light = light4;
			XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
			xamlServiceProvider34.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 29)));
			BindingBase binding19 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider34);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding19);
			grid3.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid4.Children.Add(grid3);
			return grid4;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid2.Children.Add(collectionView);
		activityFrame.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid2.Children.Add(activityFrame);
		grid.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
		grid.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpacingProperty, 5.0);
		referenceExtension3.Name = "page";
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = bindingExtension7;
		array7[1] = grid;
		array7[2] = grid2;
		array7[3] = dataRecorderFilesListPage;
		object obj9;
		xamlServiceProvider10.Add(typeFromHandle10, obj9 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
		object source = ((IMarkupExtension)referenceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider10);
		bindingExtension7.Source = source;
		bindingExtension7.Path = "IsSelectionMode";
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
		xmlNamespaceResolver5.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver5.Add("records", "clr-namespace:CarScannerMaui.DataRecorder");
		xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver5.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver5.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider11.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver5, typeof(DataRecorderFilesListPage).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider11);
		grid.SetBinding(VisualElement.IsVisibleProperty, binding11);
		button.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
		button.Clicked += dataRecorderFilesListPage.btnExport_Clicked;
		staticResourceExtension4.Key = "SettingsMinHeightRequest";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsMinHeightRequest"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 4];
		array8[0] = button;
		array8[1] = grid;
		array8[2] = grid2;
		array8[3] = dataRecorderFilesListPage;
		object obj10;
		xamlServiceProvider12.Add(typeFromHandle12, obj10 = new SimpleValueTargetProvider(array8, VisualElement.MinimumHeightRequestProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(128, 17)));
		object obj11 = staticResourceExtension19.ProvideValue(xamlServiceProvider12);
		button.SetValue(VisualElement.MinimumHeightRequestProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? ((object)(double)obj11) : obj11);
		staticResourceExtension5.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 4];
		array9[0] = button;
		array9[1] = grid;
		array9[2] = grid2;
		array9[3] = dataRecorderFilesListPage;
		object obj12;
		xamlServiceProvider13.Add(typeFromHandle13, obj12 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(129, 17)));
		object obj13 = staticResourceExtension20.ProvideValue(xamlServiceProvider13);
		button.SetValue(VisualElement.StyleProperty, (obj13 == null || !typeof(BindingBase).IsAssignableFrom(obj13.GetType())) ? obj13 : obj13);
		translateExtension7.Text = "common_Export";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		button.SetBinding(Microsoft.Maui.Controls.Button.TextProperty, binding12);
		staticResourceExtension6.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = appThemeBindingExtension;
		array10[1] = button;
		array10[2] = grid;
		array10[3] = grid2;
		array10[4] = dataRecorderFilesListPage;
		object obj14;
		xamlServiceProvider14.Add(typeFromHandle14, obj14 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		object dark = staticResourceExtension21.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension7.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = appThemeBindingExtension;
		array11[1] = button;
		array11[2] = grid;
		array11[3] = grid2;
		array11[4] = dataRecorderFilesListPage;
		object obj15;
		xamlServiceProvider15.Add(typeFromHandle15, obj15 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		object light = staticResourceExtension22.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		xamlServiceProvider16.Add(typeof(IProvideValueTarget), new ValueTargetProvider(button, Microsoft.Maui.Controls.Button.TextColorProperty));
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider16);
		button.SetBinding(Microsoft.Maui.Controls.Button.TextColorProperty, binding13);
		grid.Children.Add(button);
		button2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
		button2.Clicked += dataRecorderFilesListPage.btnAll_Clicked;
		staticResourceExtension8.Key = "SettingsMinHeightRequest";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsMinHeightRequest"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 4];
		array12[0] = button2;
		array12[1] = grid;
		array12[2] = grid2;
		array12[3] = dataRecorderFilesListPage;
		object obj16;
		xamlServiceProvider17.Add(typeFromHandle16, obj16 = new SimpleValueTargetProvider(array12, VisualElement.MinimumHeightRequestProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(138, 17)));
		object obj17 = staticResourceExtension23.ProvideValue(xamlServiceProvider17);
		button2.SetValue(VisualElement.MinimumHeightRequestProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? ((object)(double)obj17) : obj17);
		staticResourceExtension9.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 4];
		array13[0] = button2;
		array13[1] = grid;
		array13[2] = grid2;
		array13[3] = dataRecorderFilesListPage;
		object obj18;
		xamlServiceProvider18.Add(typeFromHandle17, obj18 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(139, 17)));
		object obj19 = staticResourceExtension24.ProvideValue(xamlServiceProvider18);
		button2.SetValue(VisualElement.StyleProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? obj19 : obj19);
		translateExtension8.Text = "DataRecorderFilesListPage_SelectAll";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		button2.SetBinding(Microsoft.Maui.Controls.Button.TextProperty, binding14);
		staticResourceExtension10.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = appThemeBindingExtension2;
		array14[1] = button2;
		array14[2] = grid;
		array14[3] = grid2;
		array14[4] = dataRecorderFilesListPage;
		object obj20;
		xamlServiceProvider19.Add(typeFromHandle18, obj20 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(141, 17)));
		object dark2 = staticResourceExtension25.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension11.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = appThemeBindingExtension2;
		array15[1] = button2;
		array15[2] = grid;
		array15[3] = grid2;
		array15[4] = dataRecorderFilesListPage;
		object obj21;
		xamlServiceProvider20.Add(typeFromHandle19, obj21 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(141, 17)));
		object light2 = staticResourceExtension26.ProvideValue(xamlServiceProvider20);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		xamlServiceProvider21.Add(typeof(IProvideValueTarget), new ValueTargetProvider(button2, Microsoft.Maui.Controls.Button.TextColorProperty));
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(141, 17)));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider21);
		button2.SetBinding(Microsoft.Maui.Controls.Button.TextColorProperty, binding15);
		grid.Children.Add(button2);
		button3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 2);
		button3.Clicked += dataRecorderFilesListPage.btnDel_Clicked;
		staticResourceExtension12.Key = "SettingsMinHeightRequest";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "SettingsMinHeightRequest"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 4];
		array16[0] = button3;
		array16[1] = grid;
		array16[2] = grid2;
		array16[3] = dataRecorderFilesListPage;
		object obj22;
		xamlServiceProvider22.Add(typeFromHandle20, obj22 = new SimpleValueTargetProvider(array16, VisualElement.MinimumHeightRequestProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(147, 17)));
		object obj23 = staticResourceExtension27.ProvideValue(xamlServiceProvider22);
		button3.SetValue(VisualElement.MinimumHeightRequestProperty, (obj23 == null || !typeof(BindingBase).IsAssignableFrom(obj23.GetType())) ? ((object)(double)obj23) : obj23);
		staticResourceExtension13.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 4];
		array17[0] = button3;
		array17[1] = grid;
		array17[2] = grid2;
		array17[3] = dataRecorderFilesListPage;
		object obj24;
		xamlServiceProvider23.Add(typeFromHandle21, obj24 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(148, 17)));
		object obj25 = staticResourceExtension28.ProvideValue(xamlServiceProvider23);
		button3.SetValue(VisualElement.StyleProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
		translateExtension9.Text = "common_Delete";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		button3.SetBinding(Microsoft.Maui.Controls.Button.TextProperty, binding16);
		staticResourceExtension14.Key = "DarkError";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 5];
		array18[0] = appThemeBindingExtension3;
		array18[1] = button3;
		array18[2] = grid;
		array18[3] = grid2;
		array18[4] = dataRecorderFilesListPage;
		object obj26;
		xamlServiceProvider24.Add(typeFromHandle22, obj26 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 17)));
		object dark3 = staticResourceExtension29.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension15.Key = "LightError";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 5];
		array19[0] = appThemeBindingExtension3;
		array19[1] = button3;
		array19[2] = grid;
		array19[3] = grid2;
		array19[4] = dataRecorderFilesListPage;
		object obj27;
		xamlServiceProvider25.Add(typeFromHandle23, obj27 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderFilesListPage));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 17)));
		object light3 = staticResourceExtension30.ProvideValue(xamlServiceProvider25);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		xamlServiceProvider26.Add(typeof(IProvideValueTarget), new ValueTargetProvider(button3, Microsoft.Maui.Controls.Button.TextColorProperty));
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 17)));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider26);
		button3.SetBinding(Microsoft.Maui.Controls.Button.TextColorProperty, binding17);
		grid.Children.Add(button3);
		grid2.Children.Add(grid);
		dataRecorderFilesListPage.SetValue(Microsoft.Maui.Controls.ContentPage.ContentProperty, grid2);
	}
}
