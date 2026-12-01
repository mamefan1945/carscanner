using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Maui.ColorPicker;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Converters;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.ItemEditor;

[XamlFilePath("Dashboard\\ItemEditor\\ColorPickerPage.xaml")]
public class ColorPickerPage : ContentPage, IQueryAttributable
{
	private bool pageLoaded;

	private bool _explicitCompletion;

	private readonly NavigationResultController<Color> _navigationResult = new NavigationResultController<Color>();

	private Color initialColor;

	private Color _SelectedColor;

	private List<Color> _ColorsList;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView collectionView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ColorPicker ColorPicker;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry hexEntry;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnCopy;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnPaste;

	public Color SelectedColor
	{
		get
		{
			return _SelectedColor;
		}
		set
		{
			if (_SelectedColor != value)
			{
				_SelectedColor = value;
				OnPropertyChanged("SelectedColor");
			}
		}
	}

	public List<Color> ColorsList => _ColorsList;

	public ColorPickerPage()
	{
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("dashboardColorSelector_SelectColor");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoaded)
		{
			pageLoaded = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\ColorPickerPage.xaml.cs", 51);
			InitializeComponent();
			CreateColors();
			collectionView.BindingContext = this;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		base.OnNavigatedFrom(args);
		if (!_explicitCompletion && SelectedColor != initialColor)
		{
			AddToRecent(SelectedColor);
		}
		_navigationResult.CompleteIfPending(SelectedColor);
	}

	private void CreateColors()
	{
		int num = 44;
		_ColorsList = new List<Color>(256 / num * 3 + 12);
		for (int num2 = 0; num2 <= 256; num2 += num)
		{
			for (int num3 = 0; num3 <= 256; num3 += num)
			{
				for (int num4 = 0; num4 <= 256; num4 += num)
				{
					float red = (float)num2 / 256f;
					float green = (float)num3 / 256f;
					float blue = (float)num4 / 256f;
					Color item = new Color(red, green, blue);
					_ColorsList.Add(item);
				}
			}
		}
		_ColorsList.Sort((Color cx, Color cy) => CompareColors(cx, cy));
		_ColorsList.Insert(0, Colors.Transparent);
		List<Color> first = LoadRecentColors();
		_ColorsList = first.Concat(_ColorsList).ToList();
	}

	private List<Color> LoadRecentColors()
	{
		string recentColors = SharedSettings.Current.RecentColors;
		if (string.IsNullOrEmpty(recentColors))
		{
			return new List<Color>
			{
				Colors.Black,
				Colors.White,
				Colors.Red,
				Colors.Green,
				Colors.Blue,
				Colors.Yellow,
				Colors.Purple,
				Colors.Cyan,
				Colors.Brown,
				Colors.DarkRed,
				Colors.DarkBlue,
				Colors.DarkGreen,
				Colors.Orange,
				Colors.Gray,
				Colors.LimeGreen,
				Colors.Indigo
			};
		}
		List<Color> list = new List<Color>(20);
		try
		{
			string[] array = recentColors.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string colorAsArgbHex in array)
			{
				try
				{
					Color item = Color.FromHex(colorAsArgbHex);
					list.Add(item);
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private void AddToRecent(Color color)
	{
		List<Color> list = LoadRecentColors();
		int num = list.IndexOf(color);
		if (num >= 0)
		{
			list.RemoveAt(num);
		}
		list.Insert(0, color);
		if (list.Count > 16)
		{
			list = list.Take(16).ToList();
		}
		StringBuilder stringBuilder = new StringBuilder(list.Count * 2);
		foreach (Color item in list)
		{
			stringBuilder.Append(item.ToHex());
			stringBuilder.Append(';');
		}
		SharedSettings.Current.RecentColors = stringBuilder.ToString();
	}

	private static int CompareColors(Color cx, Color cy)
	{
		double num = cx.GetSaturation();
		double num2 = cy.GetSaturation();
		double num3 = cx.GetHue();
		double num4 = cy.GetHue();
		double brightness = GetBrightness(cx);
		double brightness2 = GetBrightness(cy);
		if (num3 < num4)
		{
			return -1;
		}
		if (num3 > num4)
		{
			return 1;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		if (brightness < brightness2)
		{
			return -1;
		}
		if (brightness > brightness2)
		{
			return 1;
		}
		return 0;
	}

	private static double GetBrightness(Color c)
	{
		double num = (double)c.Red / 255.0;
		double num2 = (double)c.Green / 255.0;
		double num3 = (double)c.Blue / 255.0;
		double num4 = num;
		double num5 = num;
		if (num2 > num4)
		{
			num4 = num2;
		}
		if (num3 > num4)
		{
			num4 = num3;
		}
		if (num2 < num5)
		{
			num5 = num2;
		}
		if (num3 < num5)
		{
			num5 = num3;
		}
		return (num4 + num5) / 2.0;
	}

	private async void borderTapGesture_Tapped(object sender, TappedEventArgs e)
	{
		if (sender is BindableObject { BindingContext: Color bindingContext })
		{
			SelectedColor = bindingContext;
			AddToRecent(SelectedColor);
			_explicitCompletion = true;
			await _navigationResult.CompleteAndGoBackAsync(SelectedColor);
		}
	}

	public static async Task<Color> PickColorAsync(Color initialColor)
	{
		NavigationResultSource<Color> resultSource = new NavigationResultSource<Color>();
		ColorPickerPageNavigationArgs args = new ColorPickerPageNavigationArgs(initialColor, resultSource);
		await SafeNavigationService.RunAsync(() => AppNavigation.GoToAsync(AppRoutes.Dashboard.ColorPickerPage, args));
		return await resultSource.Task;
	}

	private async void btnCopy_Clicked(object sender, EventArgs e)
	{
		await Clipboard.SetTextAsync(SelectedColor.ToHex(includeAlpha: true));
	}

	private async void btnPaste_Clicked(object sender, EventArgs e)
	{
		string colorAsArgbHex = await Clipboard.GetTextAsync();
		try
		{
			Color selectedColor = Color.FromHex(colorAsArgbHex);
			SelectedColor = selectedColor;
		}
		catch (Exception)
		{
		}
	}

	private async void btnCancel_Clicked(object sender, EventArgs e)
	{
		SelectedColor = initialColor;
		_explicitCompletion = true;
		await _navigationResult.CompleteAndGoBackAsync(SelectedColor);
	}

	private async void btnApply_Clicked(object sender, EventArgs e)
	{
		AddToRecent(SelectedColor);
		_explicitCompletion = true;
		await _navigationResult.CompleteAndGoBackAsync(SelectedColor);
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		ColorPickerPageNavigationArgs required = NavigationArgumentReader.GetRequired<ColorPickerPageNavigationArgs>(query);
		initialColor = required.InitialColor;
		SelectedColor = required.InitialColor;
		_navigationResult.Initialize(required.ResultSource);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("collectionView")]
	[MemberNotNull("ColorPicker")]
	[MemberNotNull("hexEntry")]
	[MemberNotNull("btnCopy")]
	[MemberNotNull("btnPaste")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		ColorToHexStringConverter colorToHexStringConverter = new ColorToHexStringConverter();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		ColorPickerTemplateSelector colorPickerTemplateSelector = new ColorPickerTemplateSelector();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		ColorPicker colorPicker = new ColorPicker();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Border border = new Border();
		Grid grid = new Grid();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Button button = new Button();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Button button2 = new Button();
		Grid grid2 = new Grid();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		GridItemsLayout gridItemsLayout = new GridItemsLayout(ItemsLayoutOrientation.Vertical);
		CollectionView collectionView = new CollectionView();
		Grid grid3 = new Grid();
		ColorPickerPage colorPickerPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(colorPickerPage = this) ?? new NameScope());
		NameScope.SetNameScope(colorPickerPage, nameScope);
		grid3.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("collectionView", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "collectionView";
		}
		verticalStackLayout.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		colorPicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ColorPicker", (object)colorPicker);
		if (colorPicker.StyleId == null)
		{
			colorPicker.StyleId = "ColorPicker";
		}
		border.transientNamescope = nameScope;
		grid2.transientNamescope = nameScope;
		customEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("hexEntry", (object)customEntry);
		if (customEntry.StyleId == null)
		{
			customEntry.StyleId = "hexEntry";
		}
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCopy", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnCopy";
		}
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPaste", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnPaste";
		}
		this.collectionView = collectionView;
		ColorPicker = colorPicker;
		hexEntry = customEntry;
		btnCopy = button;
		btnPaste = button2;
		translateExtension.Text = "dashboardColorSelector_SelectColor";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		colorPickerPage.SetBinding(Page.TitleProperty, binding);
		colorPickerPage.Resources.Add("ColorToHexStringConverter", colorToHexStringConverter);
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
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = colorPickerPage;
		object[] parentValues = array;
		ColorPickerPage root = colorPickerPage;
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
			BindingExtension bindingExtension5 = new BindingExtension();
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			Border border2 = new Border();
			NameScope nameScope102 = new NameScope();
			NameScope.SetNameScope(border2, nameScope102);
			tapGestureRecognizer.transientNamescope = nameScope102;
			border2.SetValue(Border.PaddingProperty, new Thickness(1.0));
			bindingExtension5.Mode = BindingMode.OneTime;
			bindingExtension5.Path = ".";
			bindingExtension5.TypedBinding = new TypedBinding<Color, Color>((Color P_0) => (P_0, true), null, null);
			bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
			bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
			bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
			bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
			bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
			bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
			bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
			bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension5.TypedBinding;
			border2.SetBinding(VisualElement.BackgroundColorProperty, typedBinding5);
			border2.SetValue(VisualElement.HeightRequestProperty, 50.0);
			staticResourceExtension23.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length;
			object[] array13 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array13, 2, length);
			array13[0] = appThemeBindingExtension4;
			array13[1] = border2;
			object obj13;
			xamlServiceProvider14.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope102, nameScope102, nameScope102, nameScope9, nameScope6, nameScope2 }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 17)));
			object dark4 = staticResourceExtension25.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension4.Dark = dark4;
			staticResourceExtension24.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length2;
			object[] array14 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array14, 2, length2);
			array14[0] = appThemeBindingExtension4;
			array14[1] = border2;
			object obj14;
			xamlServiceProvider15.Add(typeFromHandle12, obj14 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope102, nameScope102, nameScope102, nameScope9, nameScope6, nameScope2 }, root));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 17)));
			object light4 = staticResourceExtension26.ProvideValue(xamlServiceProvider15);
			appThemeBindingExtension4.Light = light4;
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			xamlServiceProvider16.Add(typeof(IProvideValueTarget), new ValueTargetProvider(border2, Border.StrokeProperty));
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 17)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider16);
			border2.SetBinding(Border.StrokeProperty, binding5);
			tapGestureRecognizer.Tapped += root.borderTapGesture_Tapped;
			border2.GestureRecognizers.Add(tapGestureRecognizer);
			return border2;
		};
		colorPickerPage.Resources.Add("ColorTemplate", dataTemplate);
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
		NameScope _scope189 = nameScope;
		NameScope _scope190 = nameScope;
		NameScope _scope191 = nameScope;
		NameScope _scope192 = nameScope;
		NameScope _scope193 = nameScope;
		NameScope _scope194 = nameScope;
		NameScope _scope195 = nameScope;
		NameScope _scope196 = nameScope;
		NameScope _scope197 = nameScope;
		NameScope _scope198 = nameScope;
		NameScope _scope199 = nameScope;
		object[] array2 = new object[0 + 2];
		array2[0] = dataTemplate2;
		array2[1] = colorPickerPage;
		object[] parentValues2 = array2;
		ColorPickerPage root2 = colorPickerPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope100;
			NameScope nameScope3 = _scope101;
			NameScope nameScope4 = _scope102;
			NameScope nameScope5 = _scope103;
			NameScope nameScope6 = _scope104;
			NameScope nameScope7 = _scope105;
			NameScope nameScope8 = _scope106;
			NameScope nameScope9 = _scope107;
			NameScope nameScope10 = _scope108;
			NameScope nameScope11 = _scope109;
			NameScope nameScope12 = _scope110;
			NameScope nameScope13 = _scope111;
			NameScope nameScope14 = _scope112;
			NameScope nameScope15 = _scope113;
			NameScope nameScope16 = _scope114;
			NameScope nameScope17 = _scope115;
			NameScope nameScope18 = _scope116;
			NameScope nameScope19 = _scope117;
			NameScope nameScope20 = _scope118;
			NameScope nameScope21 = _scope119;
			NameScope nameScope22 = _scope120;
			NameScope nameScope23 = _scope121;
			NameScope nameScope24 = _scope122;
			NameScope nameScope25 = _scope123;
			NameScope nameScope26 = _scope124;
			NameScope nameScope27 = _scope125;
			NameScope nameScope28 = _scope126;
			NameScope nameScope29 = _scope127;
			NameScope nameScope30 = _scope128;
			NameScope nameScope31 = _scope129;
			NameScope nameScope32 = _scope130;
			NameScope nameScope33 = _scope131;
			NameScope nameScope34 = _scope132;
			NameScope nameScope35 = _scope133;
			NameScope nameScope36 = _scope134;
			NameScope nameScope37 = _scope135;
			NameScope nameScope38 = _scope136;
			NameScope nameScope39 = _scope137;
			NameScope nameScope40 = _scope138;
			NameScope nameScope41 = _scope139;
			NameScope nameScope42 = _scope140;
			NameScope nameScope43 = _scope141;
			NameScope nameScope44 = _scope142;
			NameScope nameScope45 = _scope143;
			NameScope nameScope46 = _scope144;
			NameScope nameScope47 = _scope145;
			NameScope nameScope48 = _scope146;
			NameScope nameScope49 = _scope147;
			NameScope nameScope50 = _scope148;
			NameScope nameScope51 = _scope149;
			NameScope nameScope52 = _scope150;
			NameScope nameScope53 = _scope151;
			NameScope nameScope54 = _scope152;
			NameScope nameScope55 = _scope153;
			NameScope nameScope56 = _scope154;
			NameScope nameScope57 = _scope155;
			NameScope nameScope58 = _scope156;
			NameScope nameScope59 = _scope157;
			NameScope nameScope60 = _scope158;
			NameScope nameScope61 = _scope159;
			NameScope nameScope62 = _scope160;
			NameScope nameScope63 = _scope161;
			NameScope nameScope64 = _scope162;
			NameScope nameScope65 = _scope163;
			NameScope nameScope66 = _scope164;
			NameScope nameScope67 = _scope165;
			NameScope nameScope68 = _scope166;
			NameScope nameScope69 = _scope167;
			NameScope nameScope70 = _scope168;
			NameScope nameScope71 = _scope169;
			NameScope nameScope72 = _scope170;
			NameScope nameScope73 = _scope171;
			NameScope nameScope74 = _scope172;
			NameScope nameScope75 = _scope173;
			NameScope nameScope76 = _scope174;
			NameScope nameScope77 = _scope175;
			NameScope nameScope78 = _scope176;
			NameScope nameScope79 = _scope177;
			NameScope nameScope80 = _scope178;
			NameScope nameScope81 = _scope179;
			NameScope nameScope82 = _scope180;
			NameScope nameScope83 = _scope181;
			NameScope nameScope84 = _scope182;
			NameScope nameScope85 = _scope183;
			NameScope nameScope86 = _scope184;
			NameScope nameScope87 = _scope185;
			NameScope nameScope88 = _scope186;
			NameScope nameScope89 = _scope187;
			NameScope nameScope90 = _scope188;
			NameScope nameScope91 = _scope189;
			NameScope nameScope92 = _scope190;
			NameScope nameScope93 = _scope191;
			NameScope nameScope94 = _scope192;
			NameScope nameScope95 = _scope193;
			NameScope nameScope96 = _scope194;
			NameScope nameScope97 = _scope195;
			NameScope nameScope98 = _scope196;
			NameScope nameScope99 = _scope197;
			NameScope nameScope100 = _scope198;
			NameScope nameScope101 = _scope199;
			BindingExtension bindingExtension5 = new BindingExtension();
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			Image image = new Image();
			Border border2 = new Border();
			NameScope nameScope102 = new NameScope();
			NameScope.SetNameScope(border2, nameScope102);
			tapGestureRecognizer.transientNamescope = nameScope102;
			image.transientNamescope = nameScope102;
			border2.SetValue(Border.PaddingProperty, new Thickness(1.0));
			bindingExtension5.Mode = BindingMode.OneTime;
			bindingExtension5.Path = ".";
			bindingExtension5.TypedBinding = new TypedBinding<Color, Color>((Color P_0) => (P_0, true), null, null);
			bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
			bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
			bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
			bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
			bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
			bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
			bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
			bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension5.TypedBinding;
			border2.SetBinding(VisualElement.BackgroundColorProperty, typedBinding5);
			border2.SetValue(VisualElement.HeightRequestProperty, 50.0);
			staticResourceExtension23.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length;
			object[] array13 = new object[(length = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array13, 2, length);
			array13[0] = appThemeBindingExtension4;
			array13[1] = border2;
			object obj13;
			xamlServiceProvider14.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope102, nameScope102, nameScope102, nameScope12, nameScope6, nameScope2 }, root2));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(35, 17)));
			object dark4 = staticResourceExtension25.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension4.Dark = dark4;
			staticResourceExtension24.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length2;
			object[] array14 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array14, 2, length2);
			array14[0] = appThemeBindingExtension4;
			array14[1] = border2;
			object obj14;
			xamlServiceProvider15.Add(typeFromHandle12, obj14 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope102, nameScope102, nameScope102, nameScope12, nameScope6, nameScope2 }, root2));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(35, 17)));
			object light4 = staticResourceExtension26.ProvideValue(xamlServiceProvider15);
			appThemeBindingExtension4.Light = light4;
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			xamlServiceProvider16.Add(typeof(IProvideValueTarget), new ValueTargetProvider(border2, Border.StrokeProperty));
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(35, 17)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider16);
			border2.SetBinding(Border.StrokeProperty, binding5);
			tapGestureRecognizer.Tapped += root2.borderTapGesture_Tapped;
			border2.GestureRecognizers.Add(tapGestureRecognizer);
			image.SetValue(Image.AspectProperty, Aspect.Fill);
			image.SetValue(VisualElement.InputTransparentProperty, true);
			image.SetValue(Image.SourceProperty, ImageSource.FromFile("transparent.png"));
			border2.SetValue(Border.ContentProperty, image);
			return border2;
		};
		colorPickerPage.Resources.Add("TransparentTemplate", dataTemplate2);
		staticResourceExtension.Key = "ColorTemplate";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "ColorTemplate"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = colorPickerTemplateSelector;
		array3[1] = colorPickerPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, typeof(ColorPickerTemplateSelector).GetRuntimeProperty("ColorTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 13)));
		object colorTemplate = staticResourceExtension13.ProvideValue(xamlServiceProvider);
		colorPickerTemplateSelector.ColorTemplate = (DataTemplate)colorTemplate;
		staticResourceExtension2.Key = "TransparentTemplate";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "TransparentTemplate"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 2];
		array4[0] = colorPickerTemplateSelector;
		array4[1] = colorPickerPage;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array4, typeof(ColorPickerTemplateSelector).GetRuntimeProperty("TransparentTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 13)));
		object transparentTemplate = staticResourceExtension14.ProvideValue(xamlServiceProvider2);
		colorPickerTemplateSelector.TransparentTemplate = (DataTemplate)transparentTemplate;
		colorPickerPage.Resources.Add("ColorPickerTemplateSelector", colorPickerTemplateSelector);
		grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		staticResourceExtension3.Key = "ColorPickerTemplateSelector";
		collectionView.SetValue(ItemsView.ItemTemplateProperty, colorPickerTemplateSelector);
		bindingExtension.Path = "ColorsList";
		bindingExtension.TypedBinding = new TypedBinding<ColorPickerPage, List<Color>>((ColorPickerPage P_0) => (P_0 != null) ? (P_0.ColorsList, true) : default((List<Color>, bool)), null, new Tuple<Func<ColorPickerPage, object>, string>[1]
		{
			new Tuple<Func<ColorPickerPage, object>, string>((ColorPickerPage P_0) => P_0, "ColorsList")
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
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding);
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(new GridLength(0.8, GridUnitType.Star)), new ColumnDefinition(new GridLength(0.2, GridUnitType.Star))));
		grid.SetValue(VisualElement.HeightRequestProperty, 200.0);
		colorPicker.SetValue(Grid.ColumnProperty, 0);
		colorPicker.SetValue(ColorPicker.ColorFlowDirectionProperty, ColorFlowDirection.Horizontal);
		colorPicker.SetValue(ColorPicker.ColorSpectrumStyleProperty, ColorSpectrumStyle.TintToHueToShadeStyle);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "SelectedColor";
		bindingExtension2.TypedBinding = new TypedBinding<ColorPickerPage, Color>((ColorPickerPage P_0) => (P_0 != null) ? (P_0.SelectedColor, true) : default((Color, bool)), (ColorPickerPage P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SelectedColor = P_1;
			}
		}, new Tuple<Func<ColorPickerPage, object>, string>[1]
		{
			new Tuple<Func<ColorPickerPage, object>, string>((ColorPickerPage P_0) => P_0, "SelectedColor")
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
		colorPicker.SetBinding(ColorPicker.PickedColorProperty, typedBinding2);
		colorPicker.SetValue(ColorPicker.PointerRingBorderUnitsProperty, 0.3);
		colorPicker.SetValue(ColorPicker.PointerRingDiameterUnitsProperty, 0.7);
		colorPicker.SetValue(ColorPicker.TouchActionTypeProperty, TouchActionType.OnTouchUp);
		colorPicker.SetValue(View.VerticalOptionsProperty, LayoutOptions.Fill);
		grid.Children.Add(colorPicker);
		border.SetValue(Grid.ColumnProperty, 1);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "SelectedColor";
		bindingExtension3.TypedBinding = new TypedBinding<ColorPickerPage, Color>((ColorPickerPage P_0) => (P_0 != null) ? (P_0.SelectedColor, true) : default((Color, bool)), null, new Tuple<Func<ColorPickerPage, object>, string>[1]
		{
			new Tuple<Func<ColorPickerPage, object>, string>((ColorPickerPage P_0) => P_0, "SelectedColor")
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
		border.SetBinding(VisualElement.BackgroundColorProperty, typedBinding3);
		border.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		staticResourceExtension4.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 7];
		array5[0] = appThemeBindingExtension;
		array5[1] = border;
		array5[2] = grid;
		array5[3] = verticalStackLayout;
		array5[4] = collectionView;
		array5[5] = grid3;
		array5[6] = colorPickerPage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 29)));
		object dark = staticResourceExtension15.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension5.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 7];
		array6[0] = appThemeBindingExtension;
		array6[1] = border;
		array6[2] = grid;
		array6[3] = verticalStackLayout;
		array6[4] = collectionView;
		array6[5] = grid3;
		array6[6] = colorPickerPage;
		object obj4;
		xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 29)));
		object light = staticResourceExtension16.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(border, Border.StrokeProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 29)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		border.SetBinding(Border.StrokeProperty, binding2);
		border.SetValue(View.VerticalOptionsProperty, LayoutOptions.Fill);
		grid.Children.Add(border);
		verticalStackLayout.Children.Add(grid);
		grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto)));
		grid2.SetValue(Grid.ColumnSpacingProperty, 5.0);
		customEntry.SetValue(Grid.ColumnProperty, 0);
		customEntry.SetValue(InputView.IsSpellCheckEnabledProperty, false);
		customEntry.SetValue(Entry.IsTextPredictionEnabledProperty, false);
		customEntry.SetValue(Entry.KeyboardProperty, new KeyboardTypeConverter().ConvertFromInvariantString("Chat"));
		customEntry.SetValue(InputView.MaxLengthProperty, 8);
		bindingExtension4.Mode = BindingMode.TwoWay;
		staticResourceExtension6.Key = "ColorToHexStringConverter";
		bindingExtension4.Converter = colorToHexStringConverter;
		bindingExtension4.Path = "SelectedColor";
		bindingExtension4.TypedBinding = new TypedBinding<ColorPickerPage, Color>((ColorPickerPage P_0) => (P_0 != null) ? (P_0.SelectedColor, true) : default((Color, bool)), (ColorPickerPage P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SelectedColor = P_1;
			}
		}, new Tuple<Func<ColorPickerPage, object>, string>[1]
		{
			new Tuple<Func<ColorPickerPage, object>, string>((ColorPickerPage P_0) => P_0, "SelectedColor")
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
		customEntry.SetBinding(Entry.TextProperty, typedBinding4);
		customEntry.SetValue(InputView.TextTransformProperty, TextTransform.Uppercase);
		grid2.Children.Add(customEntry);
		button.SetValue(Grid.ColumnProperty, 1);
		button.Clicked += colorPickerPage.btnCopy_Clicked;
		staticResourceExtension7.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = button;
		array7[1] = grid2;
		array7[2] = verticalStackLayout;
		array7[3] = collectionView;
		array7[4] = grid3;
		array7[5] = colorPickerPage;
		object obj5;
		xamlServiceProvider6.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 29)));
		object obj6 = staticResourceExtension17.ProvideValue(xamlServiceProvider6);
		button.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		button.SetValue(Button.TextProperty, "Copy");
		staticResourceExtension8.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 7];
		array8[0] = appThemeBindingExtension2;
		array8[1] = button;
		array8[2] = grid2;
		array8[3] = verticalStackLayout;
		array8[4] = collectionView;
		array8[5] = grid3;
		array8[6] = colorPickerPage;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(99, 29)));
		object dark2 = staticResourceExtension18.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension9.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 7];
		array9[0] = appThemeBindingExtension2;
		array9[1] = button;
		array9[2] = grid2;
		array9[3] = verticalStackLayout;
		array9[4] = collectionView;
		array9[5] = grid3;
		array9[6] = colorPickerPage;
		object obj8;
		xamlServiceProvider8.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(99, 29)));
		object light2 = staticResourceExtension19.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(button, Button.TextColorProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(99, 29)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
		button.SetBinding(Button.TextColorProperty, binding3);
		grid2.Children.Add(button);
		button2.SetValue(Grid.ColumnProperty, 2);
		button2.Clicked += colorPickerPage.btnPaste_Clicked;
		staticResourceExtension10.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 6];
		array10[0] = button2;
		array10[1] = grid2;
		array10[2] = verticalStackLayout;
		array10[3] = collectionView;
		array10[4] = grid3;
		array10[5] = colorPickerPage;
		object obj9;
		xamlServiceProvider10.Add(typeFromHandle8, obj9 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 29)));
		object obj10 = staticResourceExtension20.ProvideValue(xamlServiceProvider10);
		button2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		button2.SetValue(Button.TextProperty, "Paste");
		staticResourceExtension11.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 7];
		array11[0] = appThemeBindingExtension3;
		array11[1] = button2;
		array11[2] = grid2;
		array11[3] = verticalStackLayout;
		array11[4] = collectionView;
		array11[5] = grid3;
		array11[6] = colorPickerPage;
		object obj11;
		xamlServiceProvider11.Add(typeFromHandle9, obj11 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 29)));
		object dark3 = staticResourceExtension21.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension12.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 7];
		array12[0] = appThemeBindingExtension3;
		array12[1] = button2;
		array12[2] = grid2;
		array12[3] = verticalStackLayout;
		array12[4] = collectionView;
		array12[5] = grid3;
		array12[6] = colorPickerPage;
		object obj12;
		xamlServiceProvider12.Add(typeFromHandle10, obj12 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, colorPickerPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 29)));
		object light3 = staticResourceExtension22.ProvideValue(xamlServiceProvider12);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		xamlServiceProvider13.Add(typeof(IProvideValueTarget), new ValueTargetProvider(button2, Button.TextColorProperty));
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 29)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider13);
		button2.SetBinding(Button.TextColorProperty, binding4);
		grid2.Children.Add(button2);
		verticalStackLayout.Children.Add(grid2);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, verticalStackLayout);
		gridItemsLayout.SetValue(GridItemsLayout.SpanProperty, 5);
		collectionView.SetValue(StructuredItemsView.ItemsLayoutProperty, gridItemsLayout);
		grid3.Children.Add(collectionView);
		colorPickerPage.SetValue(ContentPage.ContentProperty, grid3);
	}
}
