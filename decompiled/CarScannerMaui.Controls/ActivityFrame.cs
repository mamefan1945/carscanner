using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CarScannerMaui.Common;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

[XamlFilePath("Controls\\ActivityFrame.xaml")]
public class ActivityFrame : ContentView
{
	public static readonly BindableProperty TextProperty = BindableProperty.Create("Text", typeof(string), typeof(ActivityFrame), PLEASE_WAIT_TEXT);

	public static readonly BindableProperty ButtonTextProperty = BindableProperty.Create("ButtonText", typeof(string), typeof(ActivityFrame), Translate.GetString("common_Skip"));

	public static readonly BindableProperty IsButtonVisibleProperty = BindableProperty.Create("IsButtonVisible", typeof(bool), typeof(ActivityFrame), false);

	public static readonly BindableProperty TextColorProperty = BindableProperty.Create("TextColor", typeof(Color), typeof(ActivityFrame), Colors.White);

	public static readonly BindableProperty TextFontSizeProperty = BindableProperty.Create("TextFontSize", typeof(double), typeof(ActivityFrame), 16.0);

	public static readonly BindableProperty TextFontAttributesProperty = BindableProperty.Create("TextFontAttributes", typeof(FontAttributes), typeof(ActivityFrame), FontAttributes.None);

	public static readonly BindableProperty ButtonColorProperty = BindableProperty.Create("ButtonColor", typeof(Color), typeof(ActivityFrame), Colors.Gray);

	public static readonly BindableProperty ButtonTextColorProperty = BindableProperty.Create("ButtonTextColor", typeof(Color), typeof(ActivityFrame), Colors.White);

	public static readonly BindableProperty OverlayBackgroundColorProperty = BindableProperty.Create("OverlayBackgroundColor", typeof(Color), typeof(ActivityFrame), new Color(0f, 0f, 0f, 0.5f));

	public static readonly BindableProperty FrameBackgroundColorProperty = BindableProperty.Create("FrameBackgroundColor", typeof(Color), typeof(ActivityFrame), Colors.Black.WithAlpha(0.8f));

	public static readonly BindableProperty FrameWidthProperty = BindableProperty.Create("FrameWidth", typeof(double), typeof(ActivityFrame), -1.0);

	public static readonly BindableProperty FrameHeightProperty = BindableProperty.Create("FrameHeight", typeof(double), typeof(ActivityFrame), -1.0);

	public static readonly BindableProperty TextHorizontalAlignmentProperty = BindableProperty.Create("TextHorizontalAlignment", typeof(TextAlignment), typeof(ActivityFrame), TextAlignment.Center);

	public static readonly BindableProperty IndicatorColorProperty = BindableProperty.Create("IndicatorColor", typeof(Color), typeof(ActivityFrame), Colors.White);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView Root;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Border OverlayBorder;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityIndicator OverlayIndicator;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label OverlayLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button OverlayButton;

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				SetValue(TextProperty, value);
			});
		}
	}

	public string ButtonText
	{
		get
		{
			return (string)GetValue(ButtonTextProperty);
		}
		set
		{
			SetValue(ButtonTextProperty, value);
		}
	}

	public bool IsButtonVisible
	{
		get
		{
			return (bool)GetValue(IsButtonVisibleProperty);
		}
		set
		{
			SetValue(IsButtonVisibleProperty, value);
		}
	}

	public Color TextColor
	{
		get
		{
			return (Color)GetValue(TextColorProperty);
		}
		set
		{
			SetValue(TextColorProperty, value);
		}
	}

	public double TextFontSize
	{
		get
		{
			return (double)GetValue(TextFontSizeProperty);
		}
		set
		{
			SetValue(TextFontSizeProperty, value);
		}
	}

	public FontAttributes TextFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(TextFontAttributesProperty);
		}
		set
		{
			SetValue(TextFontAttributesProperty, value);
		}
	}

	public Color ButtonColor
	{
		get
		{
			return (Color)GetValue(ButtonColorProperty);
		}
		set
		{
			SetValue(ButtonColorProperty, value);
		}
	}

	public Color ButtonTextColor
	{
		get
		{
			return (Color)GetValue(ButtonTextColorProperty);
		}
		set
		{
			SetValue(ButtonTextColorProperty, value);
		}
	}

	public Color OverlayBackgroundColor
	{
		get
		{
			return (Color)GetValue(OverlayBackgroundColorProperty);
		}
		set
		{
			SetValue(OverlayBackgroundColorProperty, value);
		}
	}

	public Color FrameBackgroundColor
	{
		get
		{
			return (Color)GetValue(FrameBackgroundColorProperty);
		}
		set
		{
			SetValue(FrameBackgroundColorProperty, value);
		}
	}

	public double FrameWidth
	{
		get
		{
			return (double)GetValue(FrameWidthProperty);
		}
		set
		{
			SetValue(FrameWidthProperty, value);
		}
	}

	public double FrameHeight
	{
		get
		{
			return (double)GetValue(FrameHeightProperty);
		}
		set
		{
			SetValue(FrameHeightProperty, value);
		}
	}

	public TextAlignment TextHorizontalAlignment
	{
		get
		{
			return (TextAlignment)GetValue(TextHorizontalAlignmentProperty);
		}
		set
		{
			SetValue(TextHorizontalAlignmentProperty, value);
		}
	}

	public Color IndicatorColor
	{
		get
		{
			return (Color)GetValue(IndicatorColorProperty);
		}
		set
		{
			SetValue(IndicatorColorProperty, value);
		}
	}

	public static string PLEASE_WAIT_TEXT => Translate.GetString("common_PleaseWait");

	public event EventHandler? ButtonTapped;

	public ActivityFrame()
	{
		InitializeComponent();
		BackgroundColor = OverlayBackgroundColor;
	}

	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);
		if (propertyName == FrameWidthProperty.PropertyName || propertyName == FrameHeightProperty.PropertyName)
		{
			OverlayBorder.WidthRequest = ((FrameWidth > 0.0) ? FrameWidth : (-1.0));
			OverlayBorder.HeightRequest = ((FrameHeight > 0.0) ? FrameHeight : (-1.0));
		}
		if (propertyName == TextProperty.PropertyName || propertyName == IsButtonVisibleProperty.PropertyName)
		{
			InvalidateMeasure();
		}
	}

	private void OnButtonClicked(object sender, EventArgs e)
	{
		ButtonTapped?.Invoke(this, EventArgs.Empty);
	}

	internal void ResetTextToDefault()
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			Text = PLEASE_WAIT_TEXT;
		});
	}

	internal void ResetButtonTextToDefault()
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			ButtonText = Translate.GetString("common_Skip");
		});
	}

	internal void ClearButtonHandlers()
	{
		try
		{
			ButtonTapped = null;
		}
		catch
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("Root")]
	[MemberNotNull("OverlayBorder")]
	[MemberNotNull("OverlayIndicator")]
	[MemberNotNull("OverlayLabel")]
	[MemberNotNull("OverlayButton")]
	private void InitializeComponent()
	{
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		RowDefinition rowDefinition = new RowDefinition();
		RowDefinition rowDefinition2 = new RowDefinition();
		RowDefinition rowDefinition3 = new RowDefinition();
		ReferenceExtension referenceExtension2 = new ReferenceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		ActivityIndicator activityIndicator = new ActivityIndicator();
		ReferenceExtension referenceExtension3 = new ReferenceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		ReferenceExtension referenceExtension4 = new ReferenceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		ReferenceExtension referenceExtension5 = new ReferenceExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		ReferenceExtension referenceExtension6 = new ReferenceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		ReferenceExtension referenceExtension7 = new ReferenceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		Label label = new Label();
		ReferenceExtension referenceExtension8 = new ReferenceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		ReferenceExtension referenceExtension9 = new ReferenceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		ReferenceExtension referenceExtension10 = new ReferenceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		ReferenceExtension referenceExtension11 = new ReferenceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		Button button = new Button();
		Grid grid = new Grid();
		Border border = new Border();
		ActivityFrame activityFrame;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(activityFrame = this) ?? new NameScope());
		NameScope.SetNameScope(activityFrame, nameScope);
		((INameScope)nameScope).RegisterName("Root", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "Root";
		}
		border.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("OverlayBorder", (object)border);
		if (border.StyleId == null)
		{
			border.StyleId = "OverlayBorder";
		}
		grid.transientNamescope = nameScope;
		activityIndicator.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("OverlayIndicator", (object)activityIndicator);
		if (activityIndicator.StyleId == null)
		{
			activityIndicator.StyleId = "OverlayIndicator";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("OverlayLabel", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "OverlayLabel";
		}
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("OverlayButton", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "OverlayButton";
		}
		Root = activityFrame;
		OverlayBorder = border;
		OverlayIndicator = activityIndicator;
		OverlayLabel = label;
		OverlayButton = button;
		activityFrame.SetValue(View.MarginProperty, new Thickness(20.0));
		border.SetValue(Border.PaddingProperty, new Thickness(15.0));
		referenceExtension.Name = "Root";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = bindingExtension;
		array[1] = border;
		array[2] = activityFrame;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		bindingExtension.Source = source;
		bindingExtension.Path = "FrameBackgroundColor";
		bindingExtension.TypedBinding = new TypedBinding<ActivityFrame, Color>((ActivityFrame P_0) => (P_0 != null) ? (P_0.FrameBackgroundColor, true) : default((Color, bool)), (ActivityFrame P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FrameBackgroundColor = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "FrameBackgroundColor")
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
		border.SetBinding(VisualElement.BackgroundColorProperty, typedBinding);
		border.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		border.SetValue(Border.StrokeShapeProperty, new RoundRectangle());
		border.SetValue(Border.StrokeThicknessProperty, 0.0);
		border.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.SetValue(Grid.RowSpacingProperty, 5.0);
		rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
		rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
		rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
		activityIndicator.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityIndicator.SetValue(ActivityIndicator.IsRunningProperty, true);
		activityIndicator.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		referenceExtension2.Name = "Root";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = bindingExtension2;
		array2[1] = activityIndicator;
		array2[2] = grid;
		array2[3] = border;
		array2[4] = activityFrame;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)referenceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		bindingExtension2.Source = source2;
		bindingExtension2.Path = "IndicatorColor";
		bindingExtension2.TypedBinding = new TypedBinding<ActivityFrame, Color>((ActivityFrame P_0) => (P_0 != null) ? (P_0.IndicatorColor, true) : default((Color, bool)), (ActivityFrame P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IndicatorColor = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "IndicatorColor")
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
		activityIndicator.SetBinding(ActivityIndicator.ColorProperty, typedBinding2);
		grid.Children.Add(activityIndicator);
		label.SetValue(Grid.RowProperty, 1);
		referenceExtension3.Name = "Root";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = bindingExtension3;
		array3[1] = label;
		array3[2] = grid;
		array3[3] = border;
		array3[4] = activityFrame;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		object source3 = ((IMarkupExtension)referenceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider3);
		bindingExtension3.Source = source3;
		bindingExtension3.Path = "TextFontAttributes";
		bindingExtension3.TypedBinding = new TypedBinding<ActivityFrame, FontAttributes>((ActivityFrame P_0) => (P_0 != null) ? (P_0.TextFontAttributes, true) : default((FontAttributes, bool)), (ActivityFrame P_0, FontAttributes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TextFontAttributes = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "TextFontAttributes")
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
		label.SetBinding(Label.FontAttributesProperty, typedBinding3);
		referenceExtension4.Name = "Root";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = bindingExtension4;
		array4[1] = label;
		array4[2] = grid;
		array4[3] = border;
		array4[4] = activityFrame;
		object obj4;
		xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array4, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
		object source4 = ((IMarkupExtension)referenceExtension4).ProvideValue((IServiceProvider)xamlServiceProvider4);
		bindingExtension4.Source = source4;
		bindingExtension4.Path = "TextFontSize";
		bindingExtension4.TypedBinding = new TypedBinding<ActivityFrame, double>((ActivityFrame P_0) => (P_0 != null) ? (P_0.TextFontSize, true) : default((double, bool)), (ActivityFrame P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TextFontSize = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "TextFontSize")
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
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		referenceExtension5.Name = "Root";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = bindingExtension5;
		array5[1] = label;
		array5[2] = grid;
		array5[3] = border;
		array5[4] = activityFrame;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array5, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		object source5 = ((IMarkupExtension)referenceExtension5).ProvideValue((IServiceProvider)xamlServiceProvider5);
		bindingExtension5.Source = source5;
		bindingExtension5.Path = "TextHorizontalAlignment";
		bindingExtension5.TypedBinding = new TypedBinding<ActivityFrame, TextAlignment>((ActivityFrame P_0) => (P_0 != null) ? (P_0.TextHorizontalAlignment, true) : default((TextAlignment, bool)), (ActivityFrame P_0, TextAlignment P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TextHorizontalAlignment = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "TextHorizontalAlignment")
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
		label.SetBinding(Label.HorizontalTextAlignmentProperty, typedBinding5);
		label.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		referenceExtension6.Name = "Root";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = bindingExtension6;
		array6[1] = label;
		array6[2] = grid;
		array6[3] = border;
		array6[4] = activityFrame;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array6, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		object source6 = ((IMarkupExtension)referenceExtension6).ProvideValue((IServiceProvider)xamlServiceProvider6);
		bindingExtension6.Source = source6;
		bindingExtension6.Path = "Text";
		bindingExtension6.TypedBinding = new TypedBinding<ActivityFrame, string>((ActivityFrame P_0) => (P_0 != null) ? (P_0.Text, true) : default((string, bool)), (ActivityFrame P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Text = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "Text")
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
		label.SetBinding(Label.TextProperty, typedBinding6);
		referenceExtension7.Name = "Root";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = bindingExtension7;
		array7[1] = label;
		array7[2] = grid;
		array7[3] = border;
		array7[4] = activityFrame;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		object source7 = ((IMarkupExtension)referenceExtension7).ProvideValue((IServiceProvider)xamlServiceProvider7);
		bindingExtension7.Source = source7;
		bindingExtension7.Path = "TextColor";
		bindingExtension7.TypedBinding = new TypedBinding<ActivityFrame, Color>((ActivityFrame P_0) => (P_0 != null) ? (P_0.TextColor, true) : default((Color, bool)), (ActivityFrame P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TextColor = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "TextColor")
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
		label.SetBinding(Label.TextColorProperty, typedBinding7);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label);
		button.SetValue(Grid.RowProperty, 2);
		button.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
		referenceExtension8.Name = "Root";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = bindingExtension8;
		array8[1] = button;
		array8[2] = grid;
		array8[3] = border;
		array8[4] = activityFrame;
		object obj8;
		xamlServiceProvider8.Add(typeFromHandle8, obj8 = new SimpleValueTargetProvider(array8, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj8);
		object source8 = ((IMarkupExtension)referenceExtension8).ProvideValue((IServiceProvider)xamlServiceProvider8);
		bindingExtension8.Source = source8;
		bindingExtension8.Path = "ButtonColor";
		bindingExtension8.TypedBinding = new TypedBinding<ActivityFrame, Color>((ActivityFrame P_0) => (P_0 != null) ? (P_0.ButtonColor, true) : default((Color, bool)), (ActivityFrame P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ButtonColor = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "ButtonColor")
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
		button.SetBinding(VisualElement.BackgroundColorProperty, typedBinding8);
		button.Clicked += activityFrame.OnButtonClicked;
		button.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		referenceExtension9.Name = "Root";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = bindingExtension9;
		array9[1] = button;
		array9[2] = grid;
		array9[3] = border;
		array9[4] = activityFrame;
		object obj9;
		xamlServiceProvider9.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array9, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj9);
		object source9 = ((IMarkupExtension)referenceExtension9).ProvideValue((IServiceProvider)xamlServiceProvider9);
		bindingExtension9.Source = source9;
		bindingExtension9.Path = "IsButtonVisible";
		bindingExtension9.TypedBinding = new TypedBinding<ActivityFrame, bool>((ActivityFrame P_0) => (P_0 != null) ? (P_0.IsButtonVisible, true) : default((bool, bool)), (ActivityFrame P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsButtonVisible = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "IsButtonVisible")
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
		button.SetBinding(VisualElement.IsVisibleProperty, typedBinding9);
		referenceExtension10.Name = "Root";
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = bindingExtension10;
		array10[1] = button;
		array10[2] = grid;
		array10[3] = border;
		array10[4] = activityFrame;
		object obj10;
		xamlServiceProvider10.Add(typeFromHandle10, obj10 = new SimpleValueTargetProvider(array10, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj10);
		object source10 = ((IMarkupExtension)referenceExtension10).ProvideValue((IServiceProvider)xamlServiceProvider10);
		bindingExtension10.Source = source10;
		bindingExtension10.Path = "ButtonText";
		bindingExtension10.TypedBinding = new TypedBinding<ActivityFrame, string>((ActivityFrame P_0) => (P_0 != null) ? (P_0.ButtonText, true) : default((string, bool)), (ActivityFrame P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ButtonText = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "ButtonText")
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
		button.SetBinding(Button.TextProperty, typedBinding10);
		referenceExtension11.Name = "Root";
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = bindingExtension11;
		array11[1] = button;
		array11[2] = grid;
		array11[3] = border;
		array11[4] = activityFrame;
		object obj11;
		xamlServiceProvider11.Add(typeFromHandle11, obj11 = new SimpleValueTargetProvider(array11, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, activityFrame));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
		object source11 = ((IMarkupExtension)referenceExtension11).ProvideValue((IServiceProvider)xamlServiceProvider11);
		bindingExtension11.Source = source11;
		bindingExtension11.Path = "ButtonTextColor";
		bindingExtension11.TypedBinding = new TypedBinding<ActivityFrame, Color>((ActivityFrame P_0) => (P_0 != null) ? (P_0.ButtonTextColor, true) : default((Color, bool)), (ActivityFrame P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ButtonTextColor = P_1;
			}
		}, new Tuple<Func<ActivityFrame, object>, string>[1]
		{
			new Tuple<Func<ActivityFrame, object>, string>((ActivityFrame P_0) => P_0, "ButtonTextColor")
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
		button.SetBinding(Button.TextColorProperty, typedBinding11);
		grid.Children.Add(button);
		border.SetValue(Border.ContentProperty, grid);
		activityFrame.SetValue(ContentView.ContentProperty, border);
	}
}
