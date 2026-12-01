using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\FreezeFramePage.xaml")]
public class FreezeFramePage : AutoAdjustableContentPage
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_43
	{
		internal object[] parentValues;

		internal FreezeFramePage root;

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
			RowDefinition rowDefinition = new RowDefinition();
			RowDefinition rowDefinition2 = new RowDefinition();
			RowDefinition rowDefinition3 = new RowDefinition();
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid = new Grid();
			Grid grid2 = new Grid();
			NameScope nameScope58 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope58);
			label.transientNamescope = nameScope58;
			label2.transientNamescope = nameScope58;
			formattedString.transientNamescope = nameScope58;
			span.transientNamescope = nameScope58;
			span2.transientNamescope = nameScope58;
			span3.transientNamescope = nameScope58;
			label3.transientNamescope = nameScope58;
			formattedString2.transientNamescope = nameScope58;
			span4.transientNamescope = nameScope58;
			span5.transientNamescope = nameScope58;
			grid.transientNamescope = nameScope58;
			rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
			rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
			rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
			label.SetValue(Grid.RowProperty, 0);
			staticResourceExtension.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array, 2, length);
			array[0] = label;
			array[1] = grid2;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Label.FontSizeProperty, new NameScope[6] { nameScope58, nameScope58, nameScope58, nameScope6, nameScope5, nameScope }, root));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 21)));
			object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
			label.SetValue(Label.FontSizeProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "Name";
			bindingExtension.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Name")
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
			grid2.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 1);
			staticResourceExtension2.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array2, 2, length2);
			array2[0] = label2;
			array2[1] = grid2;
			object obj3;
			xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, Label.FontSizeProperty, new NameScope[6] { nameScope58, nameScope58, nameScope58, nameScope6, nameScope5, nameScope }, root));
			xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 21)));
			object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
			label2.SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "Value";
			bindingExtension2.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Value, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Value")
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
			span.SetBinding(Span.TextProperty, typedBinding2);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "Units";
			bindingExtension3.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Units")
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
			span3.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid2.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension3.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length3;
			object[] array3 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array3, 2, length3);
			array3[0] = label3;
			array3[1] = grid2;
			object obj5;
			xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, Label.FontSizeProperty, new NameScope[6] { nameScope58, nameScope58, nameScope58, nameScope6, nameScope5, nameScope }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 21)));
			object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
			label3.SetValue(Label.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "ShowPing";
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
			xmlNamespaceResolver.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
			xmlNamespaceResolver.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
			xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_43).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider4);
			label3.SetBinding(VisualElement.IsVisibleProperty, binding);
			label3.SetValue(Label.TextColorProperty, Colors.Red);
			label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension5.Mode = BindingMode.OneWay;
			bindingExtension5.Path = "Ping";
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xmlNamespaceResolver2.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
			xmlNamespaceResolver2.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
			xmlNamespaceResolver2.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
			xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_43).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider5);
			span4.SetBinding(Span.TextProperty, binding2);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid2.Children.Add(label3);
			grid.SetValue(Grid.RowProperty, 2);
			grid.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension4.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length4;
			object[] array4 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array4, 3, length4);
			array4[0] = appThemeBindingExtension;
			array4[1] = grid;
			array4[2] = grid2;
			object obj7;
			xamlServiceProvider6.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope58, nameScope58, nameScope58, nameScope58, nameScope6, nameScope5, nameScope }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 21)));
			object dark = staticResourceExtension9.ProvideValue(xamlServiceProvider6);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension5.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length5;
			object[] array5 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array5, 3, length5);
			array5[0] = appThemeBindingExtension;
			array5[1] = grid;
			array5[2] = grid2;
			object obj8;
			xamlServiceProvider7.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope58, nameScope58, nameScope58, nameScope58, nameScope6, nameScope5, nameScope }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj8);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj8);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 21)));
			object light = staticResourceExtension10.ProvideValue(xamlServiceProvider7);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 21)));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
			grid.SetBinding(VisualElement.BackgroundColorProperty, binding3);
			grid.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid2.Children.Add(grid);
			return grid2;
		}
	}

	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_44
	{
		internal object[] parentValues;

		internal FreezeFramePage root;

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
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid = new Grid();
			Grid grid2 = new Grid();
			NameScope nameScope58 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope58);
			label.transientNamescope = nameScope58;
			label2.transientNamescope = nameScope58;
			formattedString.transientNamescope = nameScope58;
			span.transientNamescope = nameScope58;
			span2.transientNamescope = nameScope58;
			span3.transientNamescope = nameScope58;
			label3.transientNamescope = nameScope58;
			formattedString2.transientNamescope = nameScope58;
			span4.transientNamescope = nameScope58;
			span5.transientNamescope = nameScope58;
			grid.transientNamescope = nameScope58;
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 0);
			staticResourceExtension.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array, 2, length);
			array[0] = label;
			array[1] = grid2;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Label.FontSizeProperty, new NameScope[6] { nameScope58, nameScope58, nameScope58, nameScope9, nameScope5, nameScope }, root));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 21)));
			object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
			label.SetValue(Label.FontSizeProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "Name";
			bindingExtension.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Name")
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
			grid2.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension2.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array2, 2, length2);
			array2[0] = label2;
			array2[1] = grid2;
			object obj3;
			xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, Label.FontSizeProperty, new NameScope[6] { nameScope58, nameScope58, nameScope58, nameScope9, nameScope5, nameScope }, root));
			xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(81, 21)));
			object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
			label2.SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "Value";
			bindingExtension2.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Value, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Value")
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
			span.SetBinding(Span.TextProperty, typedBinding2);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "Units";
			bindingExtension3.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Units")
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
			span3.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid2.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 1);
			label3.SetValue(Grid.ColumnProperty, 1);
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension3.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length3;
			object[] array3 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array3, 2, length3);
			array3[0] = label3;
			array3[1] = grid2;
			object obj5;
			xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, Label.FontSizeProperty, new NameScope[6] { nameScope58, nameScope58, nameScope58, nameScope9, nameScope5, nameScope }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(96, 21)));
			object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
			label3.SetValue(Label.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "ShowPing";
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
			xmlNamespaceResolver.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
			xmlNamespaceResolver.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
			xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_44).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider4);
			label3.SetBinding(VisualElement.IsVisibleProperty, binding);
			label3.SetValue(Label.TextColorProperty, Colors.Red);
			label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension5.Mode = BindingMode.OneWay;
			bindingExtension5.Path = "Ping";
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xmlNamespaceResolver2.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
			xmlNamespaceResolver2.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
			xmlNamespaceResolver2.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
			xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_44).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider5);
			span4.SetBinding(Span.TextProperty, binding2);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid2.Children.Add(label3);
			grid.SetValue(Grid.RowProperty, 2);
			grid.SetValue(Grid.ColumnProperty, 0);
			grid.SetValue(Grid.ColumnSpanProperty, 2);
			grid.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension4.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length4;
			object[] array4 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array4, 3, length4);
			array4[0] = appThemeBindingExtension;
			array4[1] = grid;
			array4[2] = grid2;
			object obj7;
			xamlServiceProvider6.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope58, nameScope58, nameScope58, nameScope58, nameScope9, nameScope5, nameScope }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 21)));
			object dark = staticResourceExtension9.ProvideValue(xamlServiceProvider6);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension5.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length5;
			object[] array5 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array5, 3, length5);
			array5[0] = appThemeBindingExtension;
			array5[1] = grid;
			array5[2] = grid2;
			object obj8;
			xamlServiceProvider7.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope58, nameScope58, nameScope58, nameScope58, nameScope9, nameScope5, nameScope }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj8);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj8);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 21)));
			object light = staticResourceExtension10.ProvideValue(xamlServiceProvider7);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 21)));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
			grid.SetBinding(VisualElement.BackgroundColorProperty, binding3);
			grid.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid2.Children.Add(grid);
			return grid2;
		}
	}

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private bool isBusy;

	private ToolbarItem btnPrev;

	private ToolbarItem btnNext;

	private ToolbarItem tbCounter;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lvNotSupported;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public FreezeFrameViewModel Model { get; set; } = new FreezeFrameViewModel(App.OBDReader);

	public FreezeFramePage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FreezeFramePage.xaml.cs", 11);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnFreezeFrame");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FreezeFramePage.xaml.cs", 31);
			InitializeComponent();
			if (SharedSettings.Current.AdsProductPurchased)
			{
				ad.IsVisible = false;
			}
			else
			{
				ad.IsVisible = true;
			}
			BindingContext = Model;
			btnPrev = new ToolbarItem("<<", "", Prev_Clicked);
			btnNext = new ToolbarItem(">>", "", Next_Clicked);
			tbCounter = new ToolbarItem("#0", "", () =>
			{
			});
			ToolbarItems.Add(btnPrev);
			ToolbarItems.Add(tbCounter);
			ToolbarItems.Add(btnNext);
			wasLoaded = true;
			LoadFF(0);
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private void Next_Clicked()
	{
		LifecycleLogger.LogFire("Next_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FreezeFramePage.xaml.cs", 64);
		if (!isBusy)
		{
			LoadFF(Model.FreezeFrameNumber + 1);
		}
	}

	private void Prev_Clicked()
	{
		LifecycleLogger.LogFire("Prev_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FreezeFramePage.xaml.cs", 72);
		if (!isBusy)
		{
			int num = Model.FreezeFrameNumber - 1;
			if (num < 0)
			{
				num = 0;
			}
			LoadFF(num);
		}
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FreezeFramePage.xaml.cs", 88);
		return base.OnBackButtonPressed();
	}

	private async void LoadFF(int num)
	{
		LifecycleLogger.LogFire("LoadFF", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FreezeFramePage.xaml.cs", 94);
		activityFrame.IsVisible = true;
		lvNotSupported.IsVisible = false;
		isBusy = true;
		Model.FreezeFrameNumber = num;
		tbCounter.Text = num.ToString();
		await Model.GetFreezeFrame();
		if (Model.FFPIDS.Count == 0)
		{
			lvNotSupported.IsVisible = true;
		}
		activityFrame.IsVisible = false;
		isBusy = false;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cv")]
	[MemberNotNull("lvNotSupported")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		LiveDataListDataTemplateSelector liveDataListDataTemplateSelector = new LiveDataListDataTemplateSelector();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BindingExtension bindingExtension = new BindingExtension();
		CollectionView collectionView = new CollectionView();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Label label = new Label();
		ActivityFrame activityFrame = new ActivityFrame();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid = new Grid();
		FreezeFramePage freezeFramePage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(freezeFramePage = this) ?? new NameScope());
		NameScope.SetNameScope(freezeFramePage, nameScope);
		grid.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lvNotSupported", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lvNotSupported";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		cv = collectionView;
		lvNotSupported = label;
		this.activityFrame = activityFrame;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnFreezeFrame";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		freezeFramePage.SetBinding(Page.TitleProperty, binding);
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
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = freezeFramePage;
		object[] parentValues = array;
		FreezeFramePage root = freezeFramePage;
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
			RowDefinition rowDefinition = new RowDefinition();
			RowDefinition rowDefinition2 = new RowDefinition();
			RowDefinition rowDefinition3 = new RowDefinition();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label4 = new Label();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			Grid grid3 = new Grid();
			NameScope nameScope59 = new NameScope();
			NameScope.SetNameScope(grid3, nameScope59);
			label2.transientNamescope = nameScope59;
			label3.transientNamescope = nameScope59;
			formattedString.transientNamescope = nameScope59;
			span.transientNamescope = nameScope59;
			span2.transientNamescope = nameScope59;
			span3.transientNamescope = nameScope59;
			label4.transientNamescope = nameScope59;
			formattedString2.transientNamescope = nameScope59;
			span4.transientNamescope = nameScope59;
			span5.transientNamescope = nameScope59;
			grid2.transientNamescope = nameScope59;
			rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid3.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
			rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid3.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
			rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid3.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
			label2.SetValue(Grid.RowProperty, 0);
			staticResourceExtension15.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length;
			object[] array10 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array10, 2, length);
			array10[0] = label2;
			array10[1] = grid3;
			object obj9;
			xamlServiceProvider11.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array10, Label.FontSizeProperty, new NameScope[6] { nameScope59, nameScope59, nameScope59, nameScope7, nameScope6, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 21)));
			object obj10 = staticResourceExtension20.ProvideValue(xamlServiceProvider11);
			label2.SetValue(Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "Name";
			bindingExtension2.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Name")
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
			label2.SetBinding(Label.TextProperty, typedBinding);
			grid3.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 1);
			staticResourceExtension16.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length2;
			object[] array11 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array11, 2, length2);
			array11[0] = label3;
			array11[1] = grid3;
			object obj11;
			xamlServiceProvider12.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array11, Label.FontSizeProperty, new NameScope[6] { nameScope59, nameScope59, nameScope59, nameScope7, nameScope6, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 21)));
			object obj12 = staticResourceExtension21.ProvideValue(xamlServiceProvider12);
			label3.SetValue(Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "Value";
			bindingExtension3.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Value, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Value")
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
			span.SetBinding(Span.TextProperty, typedBinding2);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "Units";
			bindingExtension4.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Units")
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
			span3.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span3);
			label3.SetValue(Label.FormattedTextProperty, formattedString);
			grid3.Children.Add(label3);
			label4.SetValue(Grid.RowProperty, 0);
			label4.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension17.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length3;
			object[] array12 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array12, 2, length3);
			array12[0] = label4;
			array12[1] = grid3;
			object obj13;
			xamlServiceProvider13.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array12, Label.FontSizeProperty, new NameScope[6] { nameScope59, nameScope59, nameScope59, nameScope7, nameScope6, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 21)));
			object obj14 = staticResourceExtension22.ProvideValue(xamlServiceProvider13);
			label4.SetValue(Label.FontSizeProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(double)obj14) : obj14);
			label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label4.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension5.Mode = BindingMode.OneWay;
			bindingExtension5.Path = "ShowPing";
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xmlNamespaceResolver2.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
			xmlNamespaceResolver2.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
			xmlNamespaceResolver2.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
			xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider14.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_43).Assembly));
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider14);
			label4.SetBinding(VisualElement.IsVisibleProperty, binding6);
			label4.SetValue(Label.TextColorProperty, Colors.Red);
			label4.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension6.Mode = BindingMode.OneWay;
			bindingExtension6.Path = "Ping";
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xmlNamespaceResolver3.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
			xmlNamespaceResolver3.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
			xmlNamespaceResolver3.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
			xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider15.Add(typeFromHandle13, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_43).Assembly));
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider15);
			span4.SetBinding(Span.TextProperty, binding7);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label4.SetValue(Label.FormattedTextProperty, formattedString2);
			grid3.Children.Add(label4);
			grid2.SetValue(Grid.RowProperty, 2);
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension18.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length4;
			object[] array13 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array13, 3, length4);
			array13[0] = appThemeBindingExtension3;
			array13[1] = grid2;
			array13[2] = grid3;
			object obj15;
			xamlServiceProvider16.Add(typeFromHandle14, obj15 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope59, nameScope59, nameScope59, nameScope59, nameScope7, nameScope6, nameScope2 }, root));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 21)));
			object dark3 = staticResourceExtension23.ProvideValue(xamlServiceProvider16);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension19.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IProvideValueTarget);
			int length5;
			object[] array14 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array14, 3, length5);
			array14[0] = appThemeBindingExtension3;
			array14[1] = grid2;
			array14[2] = grid3;
			object obj16;
			xamlServiceProvider17.Add(typeFromHandle15, obj16 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope59, nameScope59, nameScope59, nameScope59, nameScope7, nameScope6, nameScope2 }, root));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 21)));
			object light3 = staticResourceExtension24.ProvideValue(xamlServiceProvider17);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
			xamlServiceProvider18.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 21)));
			BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider18);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding8);
			grid2.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid3.Children.Add(grid2);
			return grid3;
		};
		freezeFramePage.Resources.Add("mobileLightTemplate", dataTemplate);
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
		object[] array2 = new object[0 + 2];
		array2[0] = dataTemplate2;
		array2[1] = freezeFramePage;
		object[] parentValues2 = array2;
		FreezeFramePage root2 = freezeFramePage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope57;
			NameScope nameScope3 = _scope58;
			NameScope nameScope4 = _scope59;
			NameScope nameScope5 = _scope60;
			NameScope nameScope6 = _scope61;
			NameScope nameScope7 = _scope62;
			NameScope nameScope8 = _scope63;
			NameScope nameScope9 = _scope64;
			NameScope nameScope10 = _scope65;
			NameScope nameScope11 = _scope66;
			NameScope nameScope12 = _scope67;
			NameScope nameScope13 = _scope68;
			NameScope nameScope14 = _scope69;
			NameScope nameScope15 = _scope70;
			NameScope nameScope16 = _scope71;
			NameScope nameScope17 = _scope72;
			NameScope nameScope18 = _scope73;
			NameScope nameScope19 = _scope74;
			NameScope nameScope20 = _scope75;
			NameScope nameScope21 = _scope76;
			NameScope nameScope22 = _scope77;
			NameScope nameScope23 = _scope78;
			NameScope nameScope24 = _scope79;
			NameScope nameScope25 = _scope80;
			NameScope nameScope26 = _scope81;
			NameScope nameScope27 = _scope82;
			NameScope nameScope28 = _scope83;
			NameScope nameScope29 = _scope84;
			NameScope nameScope30 = _scope85;
			NameScope nameScope31 = _scope86;
			NameScope nameScope32 = _scope87;
			NameScope nameScope33 = _scope88;
			NameScope nameScope34 = _scope89;
			NameScope nameScope35 = _scope90;
			NameScope nameScope36 = _scope91;
			NameScope nameScope37 = _scope92;
			NameScope nameScope38 = _scope93;
			NameScope nameScope39 = _scope94;
			NameScope nameScope40 = _scope95;
			NameScope nameScope41 = _scope96;
			NameScope nameScope42 = _scope97;
			NameScope nameScope43 = _scope98;
			NameScope nameScope44 = _scope99;
			NameScope nameScope45 = _scope100;
			NameScope nameScope46 = _scope101;
			NameScope nameScope47 = _scope102;
			NameScope nameScope48 = _scope103;
			NameScope nameScope49 = _scope104;
			NameScope nameScope50 = _scope105;
			NameScope nameScope51 = _scope106;
			NameScope nameScope52 = _scope107;
			NameScope nameScope53 = _scope108;
			NameScope nameScope54 = _scope109;
			NameScope nameScope55 = _scope110;
			NameScope nameScope56 = _scope111;
			NameScope nameScope57 = _scope112;
			NameScope nameScope58 = _scope113;
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label4 = new Label();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			Grid grid3 = new Grid();
			NameScope nameScope59 = new NameScope();
			NameScope.SetNameScope(grid3, nameScope59);
			label2.transientNamescope = nameScope59;
			label3.transientNamescope = nameScope59;
			formattedString.transientNamescope = nameScope59;
			span.transientNamescope = nameScope59;
			span2.transientNamescope = nameScope59;
			span3.transientNamescope = nameScope59;
			label4.transientNamescope = nameScope59;
			formattedString2.transientNamescope = nameScope59;
			span4.transientNamescope = nameScope59;
			span5.transientNamescope = nameScope59;
			grid2.transientNamescope = nameScope59;
			grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 0);
			staticResourceExtension15.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length;
			object[] array10 = new object[(length = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array10, 2, length);
			array10[0] = label2;
			array10[1] = grid3;
			object obj9;
			xamlServiceProvider11.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array10, Label.FontSizeProperty, new NameScope[6] { nameScope59, nameScope59, nameScope59, nameScope10, nameScope6, nameScope2 }, root2));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 21)));
			object obj10 = staticResourceExtension20.ProvideValue(xamlServiceProvider11);
			label2.SetValue(Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "Name";
			bindingExtension2.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Name")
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
			label2.SetBinding(Label.TextProperty, typedBinding);
			grid3.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension16.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length2;
			object[] array11 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array11, 2, length2);
			array11[0] = label3;
			array11[1] = grid3;
			object obj11;
			xamlServiceProvider12.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array11, Label.FontSizeProperty, new NameScope[6] { nameScope59, nameScope59, nameScope59, nameScope10, nameScope6, nameScope2 }, root2));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(81, 21)));
			object obj12 = staticResourceExtension21.ProvideValue(xamlServiceProvider12);
			label3.SetValue(Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "Value";
			bindingExtension3.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Value, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Value")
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
			span.SetBinding(Span.TextProperty, typedBinding2);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "Units";
			bindingExtension4.TypedBinding = new TypedBinding<PIDAdapter, string>((PIDAdapter P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<PIDAdapter, object>, string>[1]
			{
				new Tuple<Func<PIDAdapter, object>, string>((PIDAdapter P_0) => P_0, "Units")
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
			span3.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span3);
			label3.SetValue(Label.FormattedTextProperty, formattedString);
			grid3.Children.Add(label3);
			label4.SetValue(Grid.RowProperty, 1);
			label4.SetValue(Grid.ColumnProperty, 1);
			label4.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension17.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length3;
			object[] array12 = new object[(length3 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array12, 2, length3);
			array12[0] = label4;
			array12[1] = grid3;
			object obj13;
			xamlServiceProvider13.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array12, Label.FontSizeProperty, new NameScope[6] { nameScope59, nameScope59, nameScope59, nameScope10, nameScope6, nameScope2 }, root2));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(96, 21)));
			object obj14 = staticResourceExtension22.ProvideValue(xamlServiceProvider13);
			label4.SetValue(Label.FontSizeProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(double)obj14) : obj14);
			label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label4.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension5.Mode = BindingMode.OneWay;
			bindingExtension5.Path = "ShowPing";
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xmlNamespaceResolver2.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
			xmlNamespaceResolver2.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
			xmlNamespaceResolver2.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
			xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider14.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_44).Assembly));
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider14);
			label4.SetBinding(VisualElement.IsVisibleProperty, binding6);
			label4.SetValue(Label.TextColorProperty, Colors.Red);
			label4.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension6.Mode = BindingMode.OneWay;
			bindingExtension6.Path = "Ping";
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xmlNamespaceResolver3.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
			xmlNamespaceResolver3.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
			xmlNamespaceResolver3.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
			xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider15.Add(typeFromHandle13, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_44).Assembly));
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider15);
			span4.SetBinding(Span.TextProperty, binding7);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label4.SetValue(Label.FormattedTextProperty, formattedString2);
			grid3.Children.Add(label4);
			grid2.SetValue(Grid.RowProperty, 2);
			grid2.SetValue(Grid.ColumnProperty, 0);
			grid2.SetValue(Grid.ColumnSpanProperty, 2);
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension18.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length4;
			object[] array13 = new object[(length4 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array13, 3, length4);
			array13[0] = appThemeBindingExtension3;
			array13[1] = grid2;
			array13[2] = grid3;
			object obj15;
			xamlServiceProvider16.Add(typeFromHandle14, obj15 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope59, nameScope59, nameScope59, nameScope59, nameScope10, nameScope6, nameScope2 }, root2));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 21)));
			object dark3 = staticResourceExtension23.ProvideValue(xamlServiceProvider16);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension19.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IProvideValueTarget);
			int length5;
			object[] array14 = new object[(length5 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array14, 3, length5);
			array14[0] = appThemeBindingExtension3;
			array14[1] = grid2;
			array14[2] = grid3;
			object obj16;
			xamlServiceProvider17.Add(typeFromHandle15, obj16 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope59, nameScope59, nameScope59, nameScope59, nameScope10, nameScope6, nameScope2 }, root2));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 21)));
			object light3 = staticResourceExtension24.ProvideValue(xamlServiceProvider17);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
			xamlServiceProvider18.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 21)));
			BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider18);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding8);
			grid2.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid3.Children.Add(grid2);
			return grid3;
		};
		freezeFramePage.Resources.Add("tabletLightTemplate", dataTemplate2);
		staticResourceExtension.Key = "mobileLightTemplate";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "mobileLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = liveDataListDataTemplateSelector;
		array3[1] = freezeFramePage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("MobileTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, freezeFramePage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 13)));
		object mobileTemplate = staticResourceExtension8.ProvideValue(xamlServiceProvider);
		liveDataListDataTemplateSelector.MobileTemplate = (DataTemplate)mobileTemplate;
		staticResourceExtension2.Key = "tabletLightTemplate";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "tabletLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 2];
		array4[0] = liveDataListDataTemplateSelector;
		array4[1] = freezeFramePage;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array4, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("TabletTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, freezeFramePage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 13)));
		object tabletTemplate = staticResourceExtension9.ProvideValue(xamlServiceProvider2);
		liveDataListDataTemplateSelector.TabletTemplate = (DataTemplate)tabletTemplate;
		freezeFramePage.Resources.Add("LightTemplateSelector", liveDataListDataTemplateSelector);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(Grid.RowProperty, 0);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		staticResourceExtension3.Key = "LightTemplateSelector";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "LightTemplateSelector"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = appThemeBindingExtension;
		array5[1] = collectionView;
		array5[2] = grid;
		array5[3] = freezeFramePage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, freezeFramePage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 13)));
		object dark = staticResourceExtension10.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension4.Key = "LightTemplateSelector";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "LightTemplateSelector"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension;
		array6[1] = collectionView;
		array6[2] = grid;
		array6[3] = freezeFramePage;
		object obj4;
		xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, freezeFramePage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 13)));
		object light = staticResourceExtension11.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(collectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 13)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		collectionView.SetBinding(ItemsView.ItemTemplateProperty, binding2);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "FFPIDS";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver.Add("dtcv2", "clr-namespace:CarScannerMaui.DTCv2");
		xmlNamespaceResolver.Add("ecuModels", "clr-namespace:CarScannerMaui.ECUModels");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider6.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver, typeof(FreezeFramePage).Assembly));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, binding3);
		grid.Children.Add(collectionView);
		label.SetValue(Grid.RowProperty, 0);
		staticResourceExtension5.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = label;
		array7[1] = grid;
		array7[2] = freezeFramePage;
		object obj5;
		xamlServiceProvider7.Add(typeFromHandle6, obj5 = new SimpleValueTargetProvider(array7, View.MarginProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, freezeFramePage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 13)));
		object obj6 = staticResourceExtension12.ProvideValue(xamlServiceProvider7);
		label.SetValue(View.MarginProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(Thickness)obj6) : obj6);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		translateExtension2.Text = "FreezeFramePage_NotSupported";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding4);
		staticResourceExtension6.Key = "DarkError";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 4];
		array8[0] = appThemeBindingExtension2;
		array8[1] = label;
		array8[2] = grid;
		array8[3] = freezeFramePage;
		object obj7;
		xamlServiceProvider8.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, freezeFramePage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(143, 13)));
		object dark2 = staticResourceExtension13.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension7.Key = "LightError";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 4];
		array9[0] = appThemeBindingExtension2;
		array9[1] = label;
		array9[2] = grid;
		array9[3] = freezeFramePage;
		object obj8;
		xamlServiceProvider9.Add(typeFromHandle8, obj8 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, freezeFramePage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(143, 13)));
		object light2 = staticResourceExtension14.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		xamlServiceProvider10.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(143, 13)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider10);
		label.SetBinding(Label.TextColorProperty, binding5);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Center);
		grid.Children.Add(label);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid.Children.Add(activityFrame);
		complexAdViewV.SetValue(Grid.RowProperty, 1);
		grid.Children.Add(complexAdViewV);
		freezeFramePage.SetValue(ContentPage.ContentProperty, grid);
	}
}
