using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Controls;

[XamlFilePath("Controls\\LabelWithBorder.xaml")]
public class LabelWithBorder : ContentView
{
	public static readonly BindableProperty TextProperty = BindableProperty.Create("Text", typeof(string), typeof(LabelWithBorder), null, BindingMode.OneWay, null, TextPropertyChanged);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label label;

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public string Tag { get; set; } = "";

	public event EventHandler Tapped;

	public LabelWithBorder()
	{
		InitializeComponent();
		label.Text = Text;
	}

	private static void TextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((LabelWithBorder)bindable).label.Text = (string)newValue;
	}

	private void OnTapGestureRecognizerTapped(object sender, EventArgs args)
	{
		Tapped?.Invoke(this, args);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("label")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Label label = new Label();
		Frame frame = new Frame();
		LabelWithBorder labelWithBorder;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(labelWithBorder = this) ?? new NameScope());
		NameScope.SetNameScope(labelWithBorder, nameScope);
		frame.transientNamescope = nameScope;
		tapGestureRecognizer.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("label", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "label";
		}
		this.label = label;
		frame.SetValue(TemplatedView.PaddingProperty, new Thickness(5.0));
		staticResourceExtension.Key = "DarkInputBackground";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "DarkInputBackground"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = appThemeBindingExtension;
		array[1] = frame;
		array[2] = labelWithBorder;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, labelWithBorder));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(8, 9)));
		object dark = staticResourceExtension7.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightInputBackground";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "LightInputBackground"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = appThemeBindingExtension;
		array2[1] = frame;
		array2[2] = labelWithBorder;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, labelWithBorder));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(8, 9)));
		object light = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(frame, VisualElement.BackgroundColorProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(8, 9)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		frame.SetBinding(VisualElement.BackgroundColorProperty, binding);
		staticResourceExtension3.Key = "DarkInputBorder";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "DarkInputBorder"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = appThemeBindingExtension2;
		array3[1] = frame;
		array3[2] = labelWithBorder;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, labelWithBorder));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 9)));
		object dark2 = staticResourceExtension9.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension4.Key = "LightInputBorder";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "LightInputBorder"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = appThemeBindingExtension2;
		array4[1] = frame;
		array4[2] = labelWithBorder;
		object obj4;
		xamlServiceProvider5.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, labelWithBorder));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 9)));
		object light2 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(frame, Microsoft.Maui.Controls.Frame.BorderColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 9)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider6);
		frame.SetBinding(Microsoft.Maui.Controls.Frame.BorderColorProperty, binding2);
		frame.SetValue(Microsoft.Maui.Controls.Frame.HasShadowProperty, false);
		tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
		tapGestureRecognizer.Tapped += labelWithBorder.OnTapGestureRecognizerTapped;
		frame.GestureRecognizers.Add(tapGestureRecognizer);
		label.SetValue(VisualElement.InputTransparentProperty, true);
		staticResourceExtension5.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = appThemeBindingExtension3;
		array5[1] = label;
		array5[2] = frame;
		array5[3] = labelWithBorder;
		object obj5;
		xamlServiceProvider7.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, labelWithBorder));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 13)));
		object dark3 = staticResourceExtension11.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension6.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension3;
		array6[1] = label;
		array6[2] = frame;
		array6[3] = labelWithBorder;
		object obj6;
		xamlServiceProvider8.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, labelWithBorder));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 13)));
		object light3 = staticResourceExtension12.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 13)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider9);
		label.SetBinding(Label.TextColorProperty, binding3);
		frame.SetValue(ContentView.ContentProperty, label);
		labelWithBorder.SetValue(ContentView.ContentProperty, frame);
	}
}
