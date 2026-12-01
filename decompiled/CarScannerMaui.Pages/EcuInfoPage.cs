using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.Controls;
using CarScannerMaui.DTCv2;
using CarScannerMaui.ECUModels;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\EcuInfoPage.xaml")]
public class EcuInfoPage : AutoAdjustableContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	public DTCv2Model Model;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridButtons;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnBack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnCheck;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnUncheck;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid layoutRoot;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridSetup;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cvECUs;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridAllOrSupportedSelector;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbDetected;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbAll;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridSetupButtons;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnReadInfo;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame2;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridResults;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cvDTCs;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout cvDTCsEmptyView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCancel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnExport;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public EcuInfoPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\EcuInfoPage.xaml.cs", 13);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnEcuIdents");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\EcuInfoPage.xaml.cs", 35);
			InitializeComponent();
			btnBack.ScaleX = ((!App.LocalizationManager.DefaultCulture.TextInfo.IsRightToLeft) ? 1 : (-1));
			if (SharedSettings.Current.AdsProductPurchased)
			{
				ad.IsVisible = false;
			}
			else
			{
				ad.IsVisible = true;
			}
			if (OperatingSystem.IsIOS())
			{
				IPlatformSpecificServiceIOS iOSService = PlatformHelper.IOSService;
				if (iOSService != null)
				{
					iOSService.PopGestureEnabled = false;
				}
			}
			LoadModel();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnNavigatingFrom(NavigatingFromEventArgs args)
	{
		if (OperatingSystem.IsIOS())
		{
			IPlatformSpecificServiceIOS iOSService = PlatformHelper.IOSService;
			if (iOSService != null)
			{
				iOSService.PopGestureEnabled = true;
			}
		}
		base.OnNavigatingFrom(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	public async Task LoadModel()
	{
		Model = new DTCv2Model();
		BindingContext = Model;
		await Model.Initialize();
		gridButtons.BindingContext = Model;
		btnReadInfo.IsEnabled = true;
	}

	private void ecuItem_Tapped(object sender, TappedEventArgs e)
	{
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: IECU bindingContext })
		{
			bindingContext.IsSelected = !bindingContext.IsSelected;
		}
		if (Model.ECUListToDisplay.Any((IECU iECU) => iECU.IsSelected))
		{
			btnReadInfo.IsEnabled = true;
		}
		else
		{
			btnReadInfo.IsEnabled = false;
		}
	}

	private async void LabelBadDTCTapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("LabelBadDTCTapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\EcuInfoPage.xaml.cs", 108);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/choosing-obdii-adapter/");
		}
		catch
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("gridButtons")]
	[MemberNotNull("btnBack")]
	[MemberNotNull("btnCheck")]
	[MemberNotNull("btnUncheck")]
	[MemberNotNull("layoutRoot")]
	[MemberNotNull("gridSetup")]
	[MemberNotNull("cvECUs")]
	[MemberNotNull("gridAllOrSupportedSelector")]
	[MemberNotNull("rbDetected")]
	[MemberNotNull("rbAll")]
	[MemberNotNull("gridSetupButtons")]
	[MemberNotNull("btnReadInfo")]
	[MemberNotNull("activityFrame2")]
	[MemberNotNull("gridResults")]
	[MemberNotNull("cvDTCs")]
	[MemberNotNull("cvDTCsEmptyView")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("btnCancel")]
	[MemberNotNull("btnExport")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		BackButtonBehavior backButtonBehavior = new BackButtonBehavior();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		Button button = new Button();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Label label = new Label();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		Button button2 = new Button();
		BindingExtension bindingExtension4 = new BindingExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		Button button3 = new Button();
		Grid grid = new Grid();
		BindingExtension bindingExtension6 = new BindingExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label3 = new Label();
		BindingExtension bindingExtension9 = new BindingExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		Grid grid2 = new Grid();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		ColumnDefinition columnDefinition = new ColumnDefinition();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid3 = new Grid();
		BindingExtension bindingExtension13 = new BindingExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid4 = new Grid();
		BindingExtension bindingExtension15 = new BindingExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		DataTemplate dataTemplate2 = new DataTemplate();
		CollectionView collectionView2 = new CollectionView();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label4 = new Label();
		BindingExtension bindingExtension18 = new BindingExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		Label label5 = new Label();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		BindingExtension bindingExtension19 = new BindingExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		ActivityFrame activityFrame2 = new ActivityFrame();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		Grid grid5 = new Grid();
		BindingExtension bindingExtension28 = new BindingExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer2 = new TapGestureRecognizer();
		Label label6 = new Label();
		StackLayout stackLayout = new StackLayout();
		Grid grid6 = new Grid();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid7 = new Grid();
		EcuInfoPage ecuInfoPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(ecuInfoPage = this) ?? new NameScope());
		NameScope.SetNameScope(ecuInfoPage, nameScope);
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridButtons", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "gridButtons";
		}
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBack", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnBack";
		}
		label.transientNamescope = nameScope;
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCheck", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnCheck";
		}
		button3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUncheck", (object)button3);
		if (button3.StyleId == null)
		{
			button3.StyleId = "btnUncheck";
		}
		grid7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("layoutRoot", (object)grid7);
		if (grid7.StyleId == null)
		{
			grid7.StyleId = "layoutRoot";
		}
		grid4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridSetup", (object)grid4);
		if (grid4.StyleId == null)
		{
			grid4.StyleId = "gridSetup";
		}
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cvECUs", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cvECUs";
		}
		verticalStackLayout.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		grid2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridAllOrSupportedSelector", (object)grid2);
		if (grid2.StyleId == null)
		{
			grid2.StyleId = "gridAllOrSupportedSelector";
		}
		settingsRadioItem.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbDetected", (object)settingsRadioItem);
		if (settingsRadioItem.StyleId == null)
		{
			settingsRadioItem.StyleId = "rbDetected";
		}
		settingsRadioItem2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbAll", (object)settingsRadioItem2);
		if (settingsRadioItem2.StyleId == null)
		{
			settingsRadioItem2.StyleId = "rbAll";
		}
		grid3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridSetupButtons", (object)grid3);
		if (grid3.StyleId == null)
		{
			grid3.StyleId = "gridSetupButtons";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnReadInfo", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnReadInfo";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame2", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame2";
		}
		grid6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridResults", (object)grid6);
		if (grid6.StyleId == null)
		{
			grid6.StyleId = "gridResults";
		}
		collectionView2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cvDTCs", (object)collectionView2);
		if (collectionView2.StyleId == null)
		{
			collectionView2.StyleId = "cvDTCs";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cvDTCsEmptyView", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "cvDTCsEmptyView";
		}
		label4.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		tapGestureRecognizer.transientNamescope = nameScope;
		activityFrame2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame2);
		if (activityFrame2.StyleId == null)
		{
			activityFrame2.StyleId = "activityFrame";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCancel", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnCancel";
		}
		grid5.transientNamescope = nameScope;
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnExport", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnExport";
		}
		stackLayout.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		tapGestureRecognizer2.transientNamescope = nameScope;
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		gridButtons = grid;
		btnBack = button;
		btnCheck = button2;
		btnUncheck = button3;
		layoutRoot = grid7;
		gridSetup = grid4;
		cvECUs = collectionView;
		gridAllOrSupportedSelector = grid2;
		rbDetected = settingsRadioItem;
		rbAll = settingsRadioItem2;
		gridSetupButtons = grid3;
		btnReadInfo = settingsButton;
		this.activityFrame2 = activityFrame;
		gridResults = grid6;
		cvDTCs = collectionView2;
		cvDTCsEmptyView = verticalStackLayout2;
		this.activityFrame = activityFrame2;
		btnCancel = settingsButton2;
		btnExport = settingsButton3;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnEcuIdents";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		ecuInfoPage.SetBinding(Page.TitleProperty, binding);
		ecuInfoPage.SetValue(NavigationPage.HasBackButtonProperty, false);
		ecuInfoPage.SetValue(NavigationPage.HasNavigationBarProperty, true);
		backButtonBehavior.SetValue(BackButtonBehavior.IsVisibleProperty, false);
		ecuInfoPage.SetValue(Shell.BackButtonBehaviorProperty, backButtonBehavior);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto)));
		button.SetValue(Grid.ColumnProperty, 0);
		button.SetValue(View.MarginProperty, new Thickness(0.0, 10.0, 10.0, 10.0));
		button.SetValue(Button.PaddingProperty, new Thickness(0.0, 10.0, 10.0, 10.0));
		bindingExtension.Path = "BackButtonCommand";
		bindingExtension.TypedBinding = new TypedBinding<DTCv2Model, Command>((DTCv2Model P_0) => (P_0 != null) ? (P_0.BackButtonCommand, true) : default((Command, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "BackButtonCommand")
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
		button.SetBinding(Button.CommandProperty, typedBinding);
		button.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		staticResourceExtension.Key = "BackNavigationButton";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "BackNavigationButton"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = button;
		array[1] = grid;
		array[2] = ecuInfoPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 17)));
		object obj2 = staticResourceExtension24.ProvideValue(xamlServiceProvider);
		button.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		button.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(button);
		label.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension2.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = grid;
		array2[2] = ecuInfoPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, Label.FontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 17)));
		object obj4 = staticResourceExtension25.ProvideValue(xamlServiceProvider2);
		label.SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = label;
		array3[1] = grid;
		array3[2] = ecuInfoPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 17)));
		object obj6 = staticResourceExtension26.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension2.Text = "main_btnEcuIdents";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		staticResourceExtension4.Key = "DarkNavBarText";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "DarkNavBarText"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = appThemeBindingExtension;
		array4[1] = label;
		array4[2] = grid;
		array4[3] = ecuInfoPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 17)));
		object dark = staticResourceExtension27.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension5.Key = "LightNavBarText";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "LightNavBarText"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = appThemeBindingExtension;
		array5[1] = label;
		array5[2] = grid;
		array5[3] = ecuInfoPage;
		object obj8;
		xamlServiceProvider5.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 17)));
		object light = staticResourceExtension28.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 17)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		label.SetBinding(Label.TextColorProperty, binding3);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label);
		button2.SetValue(Grid.ColumnProperty, 2);
		bindingExtension2.Path = "CheckAllCommand";
		bindingExtension2.TypedBinding = new TypedBinding<DTCv2Model, Command>((DTCv2Model P_0) => (P_0 != null) ? (P_0.CheckAllCommand, true) : default((Command, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "CheckAllCommand")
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
		button2.SetBinding(Button.CommandProperty, typedBinding2);
		button2.SetValue(Button.ImageSourceProperty, ImageSource.FromFile("toolbar_checked.png"));
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "IsSetup";
		bindingExtension3.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsSetup, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsSetup")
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
		button2.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
		staticResourceExtension6.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = button2;
		array6[1] = grid;
		array6[2] = ecuInfoPage;
		object obj9;
		xamlServiceProvider7.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 17)));
		object obj10 = staticResourceExtension29.ProvideValue(xamlServiceProvider7);
		button2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		grid.Children.Add(button2);
		button3.SetValue(Grid.ColumnProperty, 3);
		bindingExtension4.Path = "CheckNoneCommand";
		bindingExtension4.TypedBinding = new TypedBinding<DTCv2Model, Command>((DTCv2Model P_0) => (P_0 != null) ? (P_0.CheckNoneCommand, true) : default((Command, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "CheckNoneCommand")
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
		button3.SetBinding(Button.CommandProperty, typedBinding4);
		button3.SetValue(Button.ImageSourceProperty, ImageSource.FromFile("toolbar_unchecked.png"));
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "IsSetup";
		bindingExtension5.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsSetup, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsSetup")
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
		button3.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		staticResourceExtension7.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = button3;
		array7[1] = grid;
		array7[2] = ecuInfoPage;
		object obj11;
		xamlServiceProvider8.Add(typeFromHandle7, obj11 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 17)));
		object obj12 = staticResourceExtension30.ProvideValue(xamlServiceProvider8);
		button3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		grid.Children.Add(button3);
		ecuInfoPage.SetValue(Shell.TitleViewProperty, grid);
		grid7.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid7.SetValue(Grid.RowSpacingProperty, 4.0);
		grid4.SetValue(Grid.RowProperty, 0);
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "IsSetup";
		bindingExtension6.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsSetup, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsSetup")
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
		grid4.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		grid4.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(Grid.RowProperty, 1);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension7.Path = "ECUListToDisplay";
		bindingExtension7.TypedBinding = new TypedBinding<DTCv2Model, ObservableCollection<IECU>>((DTCv2Model P_0) => (P_0 != null) ? (P_0.ECUListToDisplay, true) : default((ObservableCollection<IECU>, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "ECUListToDisplay")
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
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding7);
		staticResourceExtension8.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = verticalStackLayout;
		array8[1] = collectionView;
		array8[2] = grid4;
		array8[3] = grid7;
		array8[4] = ecuInfoPage;
		object obj13;
		xamlServiceProvider9.Add(typeFromHandle8, obj13 = new SimpleValueTargetProvider(array8, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 42)));
		object obj14 = staticResourceExtension31.ProvideValue(xamlServiceProvider9);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(Thickness)obj14) : obj14);
		staticResourceExtension9.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = verticalStackLayout;
		array9[1] = collectionView;
		array9[2] = grid4;
		array9[3] = grid7;
		array9[4] = ecuInfoPage;
		object obj15;
		xamlServiceProvider10.Add(typeFromHandle9, obj15 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 81)));
		object obj16 = staticResourceExtension32.ProvideValue(xamlServiceProvider10);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		label2.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension10.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 6];
		array10[0] = label2;
		array10[1] = verticalStackLayout;
		array10[2] = collectionView;
		array10[3] = grid4;
		array10[4] = grid7;
		array10[5] = ecuInfoPage;
		object obj17;
		xamlServiceProvider11.Add(typeFromHandle10, obj17 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(79, 29)));
		object obj18 = staticResourceExtension33.ProvideValue(xamlServiceProvider11);
		label2.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension3.Text = "dtc_ChooseECULabel";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout.Children.Add(label2);
		label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension8.Mode = BindingMode.OneWay;
		staticResourceExtension11.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 7];
		array11[0] = bindingExtension8;
		array11[1] = label3;
		array11[2] = verticalStackLayout;
		array11[3] = collectionView;
		array11[4] = grid4;
		array11[5] = grid7;
		array11[6] = ecuInfoPage;
		object obj19;
		xamlServiceProvider12.Add(typeFromHandle11, obj19 = new SimpleValueTargetProvider(array11, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 29)));
		object converter = staticResourceExtension34.ProvideValue(xamlServiceProvider12);
		bindingExtension8.Converter = (IValueConverter)converter;
		bindingExtension8.Path = "DisplayAllOrDetectedSelector";
		bindingExtension8.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.DisplayAllOrDetectedSelector, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "DisplayAllOrDetectedSelector")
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
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		translateExtension4.Text = "dtc_ECUListHint";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label3);
		grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "DisplayAllOrDetectedSelector";
		bindingExtension9.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.DisplayAllOrDetectedSelector, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "DisplayAllOrDetectedSelector")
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
		grid2.SetBinding(VisualElement.IsVisibleProperty, typedBinding9);
		translateExtension5.Text = "dtc_FoundUnits";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsRadioItem.SetValue(Grid.ColumnProperty, 0);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "DisplayDetected";
		bindingExtension10.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.DisplayDetected, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DisplayDetected = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "DisplayDetected")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding10);
		staticResourceExtension12.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 7];
		array12[0] = settingsRadioItem;
		array12[1] = grid2;
		array12[2] = verticalStackLayout;
		array12[3] = collectionView;
		array12[4] = grid4;
		array12[5] = grid7;
		array12[6] = ecuInfoPage;
		object obj20;
		xamlServiceProvider13.Add(typeFromHandle12, obj20 = new SimpleValueTargetProvider(array12, SettingsRadioItem.ValueProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(94, 33)));
		object obj21 = staticResourceExtension35.ProvideValue(xamlServiceProvider13);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj21 == null || !typeof(BindingBase).IsAssignableFrom(obj21.GetType())) ? obj21 : obj21);
		grid2.Children.Add(settingsRadioItem);
		translateExtension6.Text = "dtc_AllUnits";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsRadioItem2.SetValue(Grid.ColumnProperty, 1);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "DisplayDetected";
		bindingExtension11.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.DisplayDetected, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DisplayDetected = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "DisplayDetected")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding11);
		staticResourceExtension13.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 7];
		array13[0] = settingsRadioItem2;
		array13[1] = grid2;
		array13[2] = verticalStackLayout;
		array13[3] = collectionView;
		array13[4] = grid4;
		array13[5] = grid7;
		array13[6] = ecuInfoPage;
		object obj22;
		xamlServiceProvider14.Add(typeFromHandle13, obj22 = new SimpleValueTargetProvider(array13, SettingsRadioItem.ValueProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(100, 33)));
		object obj23 = staticResourceExtension36.ProvideValue(xamlServiceProvider14);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj23 == null || !typeof(BindingBase).IsAssignableFrom(obj23.GetType())) ? obj23 : obj23);
		grid2.Children.Add(settingsRadioItem2);
		verticalStackLayout.Children.Add(grid2);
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
		NameScope _scope200 = nameScope;
		NameScope _scope201 = nameScope;
		NameScope _scope202 = nameScope;
		NameScope _scope203 = nameScope;
		NameScope _scope204 = nameScope;
		NameScope _scope205 = nameScope;
		NameScope _scope206 = nameScope;
		NameScope _scope207 = nameScope;
		NameScope _scope208 = nameScope;
		NameScope _scope209 = nameScope;
		NameScope _scope210 = nameScope;
		NameScope _scope211 = nameScope;
		NameScope _scope212 = nameScope;
		NameScope _scope213 = nameScope;
		NameScope _scope214 = nameScope;
		NameScope _scope215 = nameScope;
		NameScope _scope216 = nameScope;
		NameScope _scope217 = nameScope;
		NameScope _scope218 = nameScope;
		NameScope _scope219 = nameScope;
		NameScope _scope220 = nameScope;
		NameScope _scope221 = nameScope;
		NameScope _scope222 = nameScope;
		NameScope _scope223 = nameScope;
		NameScope _scope224 = nameScope;
		NameScope _scope225 = nameScope;
		NameScope _scope226 = nameScope;
		NameScope _scope227 = nameScope;
		NameScope _scope228 = nameScope;
		NameScope _scope229 = nameScope;
		NameScope _scope230 = nameScope;
		NameScope _scope231 = nameScope;
		NameScope _scope232 = nameScope;
		NameScope _scope233 = nameScope;
		NameScope _scope234 = nameScope;
		NameScope _scope235 = nameScope;
		NameScope _scope236 = nameScope;
		NameScope _scope237 = nameScope;
		NameScope _scope238 = nameScope;
		NameScope _scope239 = nameScope;
		NameScope _scope240 = nameScope;
		NameScope _scope241 = nameScope;
		NameScope _scope242 = nameScope;
		NameScope _scope243 = nameScope;
		NameScope _scope244 = nameScope;
		NameScope _scope245 = nameScope;
		NameScope _scope246 = nameScope;
		NameScope _scope247 = nameScope;
		NameScope _scope248 = nameScope;
		NameScope _scope249 = nameScope;
		NameScope _scope250 = nameScope;
		NameScope _scope251 = nameScope;
		NameScope _scope252 = nameScope;
		NameScope _scope253 = nameScope;
		NameScope _scope254 = nameScope;
		NameScope _scope255 = nameScope;
		NameScope _scope256 = nameScope;
		NameScope _scope257 = nameScope;
		NameScope _scope258 = nameScope;
		NameScope _scope259 = nameScope;
		NameScope _scope260 = nameScope;
		NameScope _scope261 = nameScope;
		NameScope _scope262 = nameScope;
		object[] array14 = new object[0 + 5];
		array14[0] = dataTemplate;
		array14[1] = collectionView;
		array14[2] = grid4;
		array14[3] = grid7;
		array14[4] = ecuInfoPage;
		object[] parentValues = array14;
		EcuInfoPage root = ecuInfoPage;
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
			NameScope nameScope191 = _scope189;
			NameScope nameScope192 = _scope190;
			NameScope nameScope193 = _scope191;
			NameScope nameScope194 = _scope192;
			NameScope nameScope195 = _scope193;
			NameScope nameScope196 = _scope194;
			NameScope nameScope197 = _scope195;
			NameScope nameScope198 = _scope196;
			NameScope nameScope199 = _scope197;
			NameScope nameScope200 = _scope198;
			NameScope nameScope201 = _scope199;
			NameScope nameScope202 = _scope200;
			NameScope nameScope203 = _scope201;
			NameScope nameScope204 = _scope202;
			NameScope nameScope205 = _scope203;
			NameScope nameScope206 = _scope204;
			NameScope nameScope207 = _scope205;
			NameScope nameScope208 = _scope206;
			NameScope nameScope209 = _scope207;
			NameScope nameScope210 = _scope208;
			NameScope nameScope211 = _scope209;
			NameScope nameScope212 = _scope210;
			NameScope nameScope213 = _scope211;
			NameScope nameScope214 = _scope212;
			NameScope nameScope215 = _scope213;
			NameScope nameScope216 = _scope214;
			NameScope nameScope217 = _scope215;
			NameScope nameScope218 = _scope216;
			NameScope nameScope219 = _scope217;
			NameScope nameScope220 = _scope218;
			NameScope nameScope221 = _scope219;
			NameScope nameScope222 = _scope220;
			NameScope nameScope223 = _scope221;
			NameScope nameScope224 = _scope222;
			NameScope nameScope225 = _scope223;
			NameScope nameScope226 = _scope224;
			NameScope nameScope227 = _scope225;
			NameScope nameScope228 = _scope226;
			NameScope nameScope229 = _scope227;
			NameScope nameScope230 = _scope228;
			NameScope nameScope231 = _scope229;
			NameScope nameScope232 = _scope230;
			NameScope nameScope233 = _scope231;
			NameScope nameScope234 = _scope232;
			NameScope nameScope235 = _scope233;
			NameScope nameScope236 = _scope234;
			NameScope nameScope237 = _scope235;
			NameScope nameScope238 = _scope236;
			NameScope nameScope239 = _scope237;
			NameScope nameScope240 = _scope238;
			NameScope nameScope241 = _scope239;
			NameScope nameScope242 = _scope240;
			NameScope nameScope243 = _scope241;
			NameScope nameScope244 = _scope242;
			NameScope nameScope245 = _scope243;
			NameScope nameScope246 = _scope244;
			NameScope nameScope247 = _scope245;
			NameScope nameScope248 = _scope246;
			NameScope nameScope249 = _scope247;
			NameScope nameScope250 = _scope248;
			NameScope nameScope251 = _scope249;
			NameScope nameScope252 = _scope250;
			NameScope nameScope253 = _scope251;
			NameScope nameScope254 = _scope252;
			NameScope nameScope255 = _scope253;
			NameScope nameScope256 = _scope254;
			NameScope nameScope257 = _scope255;
			NameScope nameScope258 = _scope256;
			NameScope nameScope259 = _scope257;
			NameScope nameScope260 = _scope258;
			NameScope nameScope261 = _scope259;
			NameScope nameScope262 = _scope260;
			NameScope nameScope263 = _scope261;
			NameScope nameScope264 = _scope262;
			StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension();
			TapGestureRecognizer tapGestureRecognizer3 = new TapGestureRecognizer();
			BindingExtension bindingExtension30 = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			BindingExtension bindingExtension31 = new BindingExtension();
			Label label7 = new Label();
			StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
			Grid grid8 = new Grid();
			Grid grid9 = new Grid();
			NameScope nameScope265 = new NameScope();
			NameScope.SetNameScope(grid9, nameScope265);
			tapGestureRecognizer3.transientNamescope = nameScope265;
			((INameScope)nameScope265).RegisterName("ecuItem", (object)tapGestureRecognizer3);
			if (tapGestureRecognizer3.StyleId == null)
			{
				tapGestureRecognizer3.StyleId = "ecuItem";
			}
			checkBox.transientNamescope = nameScope265;
			label7.transientNamescope = nameScope265;
			grid8.transientNamescope = nameScope265;
			staticResourceExtension47.Key = "PagePadding";
			StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
			{
				Key = "PagePadding"
			};
			XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
			Type? typeFromHandle24 = typeof(IProvideValueTarget);
			int length;
			object[] array26 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array26, 1, length);
			array26[0] = grid9;
			object obj38;
			xamlServiceProvider27.Add(typeFromHandle24, obj38 = new SimpleValueTargetProvider(array26, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[7] { nameScope265, nameScope265, nameScope126, nameScope74, nameScope67, nameScope63, nameScope2 }, root));
			xamlServiceProvider27.Add(typeof(IReferenceProvider), obj38);
			xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj38);
			xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 29)));
			object obj39 = staticResourceExtension50.ProvideValue(xamlServiceProvider27);
			grid9.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj39 == null || !typeof(BindingBase).IsAssignableFrom(obj39.GetType())) ? ((object)(Thickness)obj39) : obj39);
			grid9.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid9.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid9.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid9.SetValue(Grid.RowSpacingProperty, 4.0);
			tapGestureRecognizer3.Tapped += root.ecuItem_Tapped;
			grid9.GestureRecognizers.Add(tapGestureRecognizer3);
			checkBox.SetValue(Grid.RowProperty, 0);
			checkBox.SetValue(Grid.ColumnProperty, 0);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension30.Mode = BindingMode.OneWay;
			bindingExtension30.Path = "IsSelected";
			bindingExtension30.TypedBinding = new TypedBinding<IECU, bool>((IECU P_0) => (P_0 != null) ? (P_0.IsSelected, true) : default((bool, bool)), null, new Tuple<Func<IECU, object>, string>[1]
			{
				new Tuple<Func<IECU, object>, string>((IECU P_0) => P_0, "IsSelected")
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
			checkBox.SetBinding(CheckBox.IsCheckedProperty, typedBinding30);
			checkBox.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
			grid9.Children.Add(checkBox);
			label7.SetValue(Grid.RowProperty, 0);
			label7.SetValue(Grid.ColumnProperty, 1);
			bindingExtension31.Path = "Name";
			bindingExtension31.TypedBinding = new TypedBinding<IECU, string>((IECU P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (IECU P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Name = P_1;
				}
			}, new Tuple<Func<IECU, object>, string>[1]
			{
				new Tuple<Func<IECU, object>, string>((IECU P_0) => P_0, "Name")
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
			label7.SetBinding(Label.TextProperty, typedBinding31);
			label7.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid9.Children.Add(label7);
			grid8.SetValue(Grid.RowProperty, 1);
			grid8.SetValue(Grid.ColumnProperty, 0);
			grid8.SetValue(Grid.ColumnSpanProperty, 3);
			grid8.SetValue(View.MarginProperty, new Thickness(5.0));
			staticResourceExtension48.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IProvideValueTarget);
			int length2;
			object[] array27 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array27, 3, length2);
			array27[0] = appThemeBindingExtension4;
			array27[1] = grid8;
			array27[2] = grid9;
			object obj40;
			xamlServiceProvider28.Add(typeFromHandle25, obj40 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope265, nameScope265, nameScope265, nameScope265, nameScope126, nameScope74, nameScope67, nameScope63, nameScope2 }, root));
			xamlServiceProvider28.Add(typeof(IReferenceProvider), obj40);
			xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj40);
			xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(133, 33)));
			object dark4 = staticResourceExtension51.ProvideValue(xamlServiceProvider28);
			appThemeBindingExtension4.Dark = dark4;
			staticResourceExtension49.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length3;
			object[] array28 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array28, 3, length3);
			array28[0] = appThemeBindingExtension4;
			array28[1] = grid8;
			array28[2] = grid9;
			object obj41;
			xamlServiceProvider29.Add(typeFromHandle26, obj41 = new SimpleValueTargetProvider(array28, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope265, nameScope265, nameScope265, nameScope265, nameScope126, nameScope74, nameScope67, nameScope63, nameScope2 }, root));
			xamlServiceProvider29.Add(typeof(IReferenceProvider), obj41);
			xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj41);
			xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(133, 33)));
			object light4 = staticResourceExtension52.ProvideValue(xamlServiceProvider29);
			appThemeBindingExtension4.Light = light4;
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			xamlServiceProvider30.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid8, VisualElement.BackgroundColorProperty));
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(133, 33)));
			BindingBase binding16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider30);
			grid8.SetBinding(VisualElement.BackgroundColorProperty, binding16);
			grid8.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid9.Children.Add(grid8);
			return grid9;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid4.Children.Add(collectionView);
		grid3.SetValue(Grid.RowProperty, 2);
		grid3.SetValue(Grid.ColumnSpacingProperty, 5.0);
		columnDefinition.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
		((DefinitionCollection<ColumnDefinition>)grid3.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition);
		translateExtension7.Text = "dtc_btnRead";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsButton.SetValue(Grid.ColumnProperty, 0);
		bindingExtension12.Path = "ReadECUInfoCommand";
		bindingExtension12.TypedBinding = new TypedBinding<DTCv2Model, ICommand>((DTCv2Model P_0) => (P_0 != null) ? (P_0.ReadECUInfoCommand, true) : default((ICommand, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "ReadECUInfoCommand")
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
		settingsButton.SetBinding(SettingsItemBase.CommandProperty, typedBinding12);
		settingsButton.SetValue(VisualElement.IsEnabledProperty, false);
		staticResourceExtension14.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = settingsButton;
		array15[1] = grid3;
		array15[2] = grid4;
		array15[3] = grid7;
		array15[4] = ecuInfoPage;
		object obj24;
		xamlServiceProvider15.Add(typeFromHandle14, obj24 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 21)));
		object obj25 = staticResourceExtension37.ProvideValue(xamlServiceProvider15);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
		grid3.Children.Add(settingsButton);
		grid4.Children.Add(grid3);
		activityFrame.SetValue(Grid.RowProperty, 1);
		activityFrame.SetValue(View.MarginProperty, new Thickness(0.0));
		bindingExtension13.Path = "IsBusy";
		bindingExtension13.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsBusy, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsBusy = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsBusy")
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
		activityFrame.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		bindingExtension14.Path = "StatusText";
		bindingExtension14.TypedBinding = new TypedBinding<DTCv2Model, string>((DTCv2Model P_0) => (P_0 != null) ? (P_0.StatusText, true) : default((string, bool)), (DTCv2Model P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StatusText = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "StatusText")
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
		activityFrame.SetBinding(ActivityFrame.TextProperty, typedBinding14);
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid4.Children.Add(activityFrame);
		grid7.Children.Add(grid4);
		grid6.SetValue(Grid.RowProperty, 0);
		bindingExtension15.Mode = BindingMode.OneWay;
		bindingExtension15.Path = "IsResults";
		bindingExtension15.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsResults, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsResults")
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
		grid6.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		grid6.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		collectionView2.SetValue(Grid.RowProperty, 1);
		collectionView2.SetValue(GroupableItemsView.IsGroupedProperty, false);
		collectionView2.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension16.Path = "ECUListFound";
		bindingExtension16.TypedBinding = new TypedBinding<DTCv2Model, ObservableCollection<IECU>>((DTCv2Model P_0) => (P_0 != null) ? (P_0.ECUListFound, true) : default((ObservableCollection<IECU>, bool)), (DTCv2Model P_0, ObservableCollection<IECU> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ECUListFound = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "ECUListFound")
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
		collectionView2.SetBinding(ItemsView.ItemsSourceProperty, typedBinding16);
		NameScope _scope263 = nameScope;
		NameScope _scope264 = nameScope;
		NameScope _scope265 = nameScope;
		NameScope _scope266 = nameScope;
		NameScope _scope267 = nameScope;
		NameScope _scope268 = nameScope;
		NameScope _scope269 = nameScope;
		NameScope _scope270 = nameScope;
		NameScope _scope271 = nameScope;
		NameScope _scope272 = nameScope;
		NameScope _scope273 = nameScope;
		NameScope _scope274 = nameScope;
		NameScope _scope275 = nameScope;
		NameScope _scope276 = nameScope;
		NameScope _scope277 = nameScope;
		NameScope _scope278 = nameScope;
		NameScope _scope279 = nameScope;
		NameScope _scope280 = nameScope;
		NameScope _scope281 = nameScope;
		NameScope _scope282 = nameScope;
		NameScope _scope283 = nameScope;
		NameScope _scope284 = nameScope;
		NameScope _scope285 = nameScope;
		NameScope _scope286 = nameScope;
		NameScope _scope287 = nameScope;
		NameScope _scope288 = nameScope;
		NameScope _scope289 = nameScope;
		NameScope _scope290 = nameScope;
		NameScope _scope291 = nameScope;
		NameScope _scope292 = nameScope;
		NameScope _scope293 = nameScope;
		NameScope _scope294 = nameScope;
		NameScope _scope295 = nameScope;
		NameScope _scope296 = nameScope;
		NameScope _scope297 = nameScope;
		NameScope _scope298 = nameScope;
		NameScope _scope299 = nameScope;
		NameScope _scope300 = nameScope;
		NameScope _scope301 = nameScope;
		NameScope _scope302 = nameScope;
		NameScope _scope303 = nameScope;
		NameScope _scope304 = nameScope;
		NameScope _scope305 = nameScope;
		NameScope _scope306 = nameScope;
		NameScope _scope307 = nameScope;
		NameScope _scope308 = nameScope;
		NameScope _scope309 = nameScope;
		NameScope _scope310 = nameScope;
		NameScope _scope311 = nameScope;
		NameScope _scope312 = nameScope;
		NameScope _scope313 = nameScope;
		NameScope _scope314 = nameScope;
		NameScope _scope315 = nameScope;
		NameScope _scope316 = nameScope;
		NameScope _scope317 = nameScope;
		NameScope _scope318 = nameScope;
		NameScope _scope319 = nameScope;
		NameScope _scope320 = nameScope;
		NameScope _scope321 = nameScope;
		NameScope _scope322 = nameScope;
		NameScope _scope323 = nameScope;
		NameScope _scope324 = nameScope;
		NameScope _scope325 = nameScope;
		NameScope _scope326 = nameScope;
		NameScope _scope327 = nameScope;
		NameScope _scope328 = nameScope;
		NameScope _scope329 = nameScope;
		NameScope _scope330 = nameScope;
		NameScope _scope331 = nameScope;
		NameScope _scope332 = nameScope;
		NameScope _scope333 = nameScope;
		NameScope _scope334 = nameScope;
		NameScope _scope335 = nameScope;
		NameScope _scope336 = nameScope;
		NameScope _scope337 = nameScope;
		NameScope _scope338 = nameScope;
		NameScope _scope339 = nameScope;
		NameScope _scope340 = nameScope;
		NameScope _scope341 = nameScope;
		NameScope _scope342 = nameScope;
		NameScope _scope343 = nameScope;
		NameScope _scope344 = nameScope;
		NameScope _scope345 = nameScope;
		NameScope _scope346 = nameScope;
		NameScope _scope347 = nameScope;
		NameScope _scope348 = nameScope;
		NameScope _scope349 = nameScope;
		NameScope _scope350 = nameScope;
		NameScope _scope351 = nameScope;
		NameScope _scope352 = nameScope;
		NameScope _scope353 = nameScope;
		NameScope _scope354 = nameScope;
		NameScope _scope355 = nameScope;
		NameScope _scope356 = nameScope;
		NameScope _scope357 = nameScope;
		NameScope _scope358 = nameScope;
		NameScope _scope359 = nameScope;
		NameScope _scope360 = nameScope;
		NameScope _scope361 = nameScope;
		NameScope _scope362 = nameScope;
		NameScope _scope363 = nameScope;
		NameScope _scope364 = nameScope;
		NameScope _scope365 = nameScope;
		NameScope _scope366 = nameScope;
		NameScope _scope367 = nameScope;
		NameScope _scope368 = nameScope;
		NameScope _scope369 = nameScope;
		NameScope _scope370 = nameScope;
		NameScope _scope371 = nameScope;
		NameScope _scope372 = nameScope;
		NameScope _scope373 = nameScope;
		NameScope _scope374 = nameScope;
		NameScope _scope375 = nameScope;
		NameScope _scope376 = nameScope;
		NameScope _scope377 = nameScope;
		NameScope _scope378 = nameScope;
		NameScope _scope379 = nameScope;
		NameScope _scope380 = nameScope;
		NameScope _scope381 = nameScope;
		NameScope _scope382 = nameScope;
		NameScope _scope383 = nameScope;
		NameScope _scope384 = nameScope;
		NameScope _scope385 = nameScope;
		NameScope _scope386 = nameScope;
		NameScope _scope387 = nameScope;
		NameScope _scope388 = nameScope;
		NameScope _scope389 = nameScope;
		NameScope _scope390 = nameScope;
		NameScope _scope391 = nameScope;
		NameScope _scope392 = nameScope;
		NameScope _scope393 = nameScope;
		NameScope _scope394 = nameScope;
		NameScope _scope395 = nameScope;
		NameScope _scope396 = nameScope;
		NameScope _scope397 = nameScope;
		NameScope _scope398 = nameScope;
		NameScope _scope399 = nameScope;
		NameScope _scope400 = nameScope;
		NameScope _scope401 = nameScope;
		NameScope _scope402 = nameScope;
		NameScope _scope403 = nameScope;
		NameScope _scope404 = nameScope;
		NameScope _scope405 = nameScope;
		NameScope _scope406 = nameScope;
		NameScope _scope407 = nameScope;
		NameScope _scope408 = nameScope;
		NameScope _scope409 = nameScope;
		NameScope _scope410 = nameScope;
		NameScope _scope411 = nameScope;
		NameScope _scope412 = nameScope;
		NameScope _scope413 = nameScope;
		NameScope _scope414 = nameScope;
		NameScope _scope415 = nameScope;
		NameScope _scope416 = nameScope;
		NameScope _scope417 = nameScope;
		NameScope _scope418 = nameScope;
		NameScope _scope419 = nameScope;
		NameScope _scope420 = nameScope;
		NameScope _scope421 = nameScope;
		NameScope _scope422 = nameScope;
		NameScope _scope423 = nameScope;
		NameScope _scope424 = nameScope;
		NameScope _scope425 = nameScope;
		NameScope _scope426 = nameScope;
		NameScope _scope427 = nameScope;
		NameScope _scope428 = nameScope;
		NameScope _scope429 = nameScope;
		NameScope _scope430 = nameScope;
		NameScope _scope431 = nameScope;
		NameScope _scope432 = nameScope;
		NameScope _scope433 = nameScope;
		NameScope _scope434 = nameScope;
		NameScope _scope435 = nameScope;
		NameScope _scope436 = nameScope;
		NameScope _scope437 = nameScope;
		NameScope _scope438 = nameScope;
		NameScope _scope439 = nameScope;
		NameScope _scope440 = nameScope;
		NameScope _scope441 = nameScope;
		NameScope _scope442 = nameScope;
		NameScope _scope443 = nameScope;
		NameScope _scope444 = nameScope;
		NameScope _scope445 = nameScope;
		NameScope _scope446 = nameScope;
		NameScope _scope447 = nameScope;
		NameScope _scope448 = nameScope;
		NameScope _scope449 = nameScope;
		NameScope _scope450 = nameScope;
		NameScope _scope451 = nameScope;
		NameScope _scope452 = nameScope;
		NameScope _scope453 = nameScope;
		NameScope _scope454 = nameScope;
		NameScope _scope455 = nameScope;
		NameScope _scope456 = nameScope;
		NameScope _scope457 = nameScope;
		NameScope _scope458 = nameScope;
		NameScope _scope459 = nameScope;
		NameScope _scope460 = nameScope;
		NameScope _scope461 = nameScope;
		NameScope _scope462 = nameScope;
		NameScope _scope463 = nameScope;
		NameScope _scope464 = nameScope;
		NameScope _scope465 = nameScope;
		NameScope _scope466 = nameScope;
		NameScope _scope467 = nameScope;
		NameScope _scope468 = nameScope;
		NameScope _scope469 = nameScope;
		NameScope _scope470 = nameScope;
		NameScope _scope471 = nameScope;
		NameScope _scope472 = nameScope;
		NameScope _scope473 = nameScope;
		NameScope _scope474 = nameScope;
		NameScope _scope475 = nameScope;
		NameScope _scope476 = nameScope;
		NameScope _scope477 = nameScope;
		NameScope _scope478 = nameScope;
		NameScope _scope479 = nameScope;
		NameScope _scope480 = nameScope;
		NameScope _scope481 = nameScope;
		NameScope _scope482 = nameScope;
		NameScope _scope483 = nameScope;
		NameScope _scope484 = nameScope;
		NameScope _scope485 = nameScope;
		NameScope _scope486 = nameScope;
		NameScope _scope487 = nameScope;
		NameScope _scope488 = nameScope;
		NameScope _scope489 = nameScope;
		NameScope _scope490 = nameScope;
		NameScope _scope491 = nameScope;
		NameScope _scope492 = nameScope;
		NameScope _scope493 = nameScope;
		NameScope _scope494 = nameScope;
		NameScope _scope495 = nameScope;
		NameScope _scope496 = nameScope;
		NameScope _scope497 = nameScope;
		NameScope _scope498 = nameScope;
		NameScope _scope499 = nameScope;
		NameScope _scope500 = nameScope;
		NameScope _scope501 = nameScope;
		NameScope _scope502 = nameScope;
		NameScope _scope503 = nameScope;
		NameScope _scope504 = nameScope;
		NameScope _scope505 = nameScope;
		NameScope _scope506 = nameScope;
		NameScope _scope507 = nameScope;
		NameScope _scope508 = nameScope;
		NameScope _scope509 = nameScope;
		NameScope _scope510 = nameScope;
		NameScope _scope511 = nameScope;
		NameScope _scope512 = nameScope;
		NameScope _scope513 = nameScope;
		NameScope _scope514 = nameScope;
		NameScope _scope515 = nameScope;
		NameScope _scope516 = nameScope;
		NameScope _scope517 = nameScope;
		NameScope _scope518 = nameScope;
		NameScope _scope519 = nameScope;
		NameScope _scope520 = nameScope;
		NameScope _scope521 = nameScope;
		NameScope _scope522 = nameScope;
		NameScope _scope523 = nameScope;
		NameScope _scope524 = nameScope;
		NameScope _scope525 = nameScope;
		object[] array16 = new object[0 + 5];
		array16[0] = dataTemplate2;
		array16[1] = collectionView2;
		array16[2] = grid6;
		array16[3] = grid7;
		array16[4] = ecuInfoPage;
		object[] parentValues2 = array16;
		EcuInfoPage root2 = ecuInfoPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope263;
			NameScope nameScope3 = _scope264;
			NameScope nameScope4 = _scope265;
			NameScope nameScope5 = _scope266;
			NameScope nameScope6 = _scope267;
			NameScope nameScope7 = _scope268;
			NameScope nameScope8 = _scope269;
			NameScope nameScope9 = _scope270;
			NameScope nameScope10 = _scope271;
			NameScope nameScope11 = _scope272;
			NameScope nameScope12 = _scope273;
			NameScope nameScope13 = _scope274;
			NameScope nameScope14 = _scope275;
			NameScope nameScope15 = _scope276;
			NameScope nameScope16 = _scope277;
			NameScope nameScope17 = _scope278;
			NameScope nameScope18 = _scope279;
			NameScope nameScope19 = _scope280;
			NameScope nameScope20 = _scope281;
			NameScope nameScope21 = _scope282;
			NameScope nameScope22 = _scope283;
			NameScope nameScope23 = _scope284;
			NameScope nameScope24 = _scope285;
			NameScope nameScope25 = _scope286;
			NameScope nameScope26 = _scope287;
			NameScope nameScope27 = _scope288;
			NameScope nameScope28 = _scope289;
			NameScope nameScope29 = _scope290;
			NameScope nameScope30 = _scope291;
			NameScope nameScope31 = _scope292;
			NameScope nameScope32 = _scope293;
			NameScope nameScope33 = _scope294;
			NameScope nameScope34 = _scope295;
			NameScope nameScope35 = _scope296;
			NameScope nameScope36 = _scope297;
			NameScope nameScope37 = _scope298;
			NameScope nameScope38 = _scope299;
			NameScope nameScope39 = _scope300;
			NameScope nameScope40 = _scope301;
			NameScope nameScope41 = _scope302;
			NameScope nameScope42 = _scope303;
			NameScope nameScope43 = _scope304;
			NameScope nameScope44 = _scope305;
			NameScope nameScope45 = _scope306;
			NameScope nameScope46 = _scope307;
			NameScope nameScope47 = _scope308;
			NameScope nameScope48 = _scope309;
			NameScope nameScope49 = _scope310;
			NameScope nameScope50 = _scope311;
			NameScope nameScope51 = _scope312;
			NameScope nameScope52 = _scope313;
			NameScope nameScope53 = _scope314;
			NameScope nameScope54 = _scope315;
			NameScope nameScope55 = _scope316;
			NameScope nameScope56 = _scope317;
			NameScope nameScope57 = _scope318;
			NameScope nameScope58 = _scope319;
			NameScope nameScope59 = _scope320;
			NameScope nameScope60 = _scope321;
			NameScope nameScope61 = _scope322;
			NameScope nameScope62 = _scope323;
			NameScope nameScope63 = _scope324;
			NameScope nameScope64 = _scope325;
			NameScope nameScope65 = _scope326;
			NameScope nameScope66 = _scope327;
			NameScope nameScope67 = _scope328;
			NameScope nameScope68 = _scope329;
			NameScope nameScope69 = _scope330;
			NameScope nameScope70 = _scope331;
			NameScope nameScope71 = _scope332;
			NameScope nameScope72 = _scope333;
			NameScope nameScope73 = _scope334;
			NameScope nameScope74 = _scope335;
			NameScope nameScope75 = _scope336;
			NameScope nameScope76 = _scope337;
			NameScope nameScope77 = _scope338;
			NameScope nameScope78 = _scope339;
			NameScope nameScope79 = _scope340;
			NameScope nameScope80 = _scope341;
			NameScope nameScope81 = _scope342;
			NameScope nameScope82 = _scope343;
			NameScope nameScope83 = _scope344;
			NameScope nameScope84 = _scope345;
			NameScope nameScope85 = _scope346;
			NameScope nameScope86 = _scope347;
			NameScope nameScope87 = _scope348;
			NameScope nameScope88 = _scope349;
			NameScope nameScope89 = _scope350;
			NameScope nameScope90 = _scope351;
			NameScope nameScope91 = _scope352;
			NameScope nameScope92 = _scope353;
			NameScope nameScope93 = _scope354;
			NameScope nameScope94 = _scope355;
			NameScope nameScope95 = _scope356;
			NameScope nameScope96 = _scope357;
			NameScope nameScope97 = _scope358;
			NameScope nameScope98 = _scope359;
			NameScope nameScope99 = _scope360;
			NameScope nameScope100 = _scope361;
			NameScope nameScope101 = _scope362;
			NameScope nameScope102 = _scope363;
			NameScope nameScope103 = _scope364;
			NameScope nameScope104 = _scope365;
			NameScope nameScope105 = _scope366;
			NameScope nameScope106 = _scope367;
			NameScope nameScope107 = _scope368;
			NameScope nameScope108 = _scope369;
			NameScope nameScope109 = _scope370;
			NameScope nameScope110 = _scope371;
			NameScope nameScope111 = _scope372;
			NameScope nameScope112 = _scope373;
			NameScope nameScope113 = _scope374;
			NameScope nameScope114 = _scope375;
			NameScope nameScope115 = _scope376;
			NameScope nameScope116 = _scope377;
			NameScope nameScope117 = _scope378;
			NameScope nameScope118 = _scope379;
			NameScope nameScope119 = _scope380;
			NameScope nameScope120 = _scope381;
			NameScope nameScope121 = _scope382;
			NameScope nameScope122 = _scope383;
			NameScope nameScope123 = _scope384;
			NameScope nameScope124 = _scope385;
			NameScope nameScope125 = _scope386;
			NameScope nameScope126 = _scope387;
			NameScope nameScope127 = _scope388;
			NameScope nameScope128 = _scope389;
			NameScope nameScope129 = _scope390;
			NameScope nameScope130 = _scope391;
			NameScope nameScope131 = _scope392;
			NameScope nameScope132 = _scope393;
			NameScope nameScope133 = _scope394;
			NameScope nameScope134 = _scope395;
			NameScope nameScope135 = _scope396;
			NameScope nameScope136 = _scope397;
			NameScope nameScope137 = _scope398;
			NameScope nameScope138 = _scope399;
			NameScope nameScope139 = _scope400;
			NameScope nameScope140 = _scope401;
			NameScope nameScope141 = _scope402;
			NameScope nameScope142 = _scope403;
			NameScope nameScope143 = _scope404;
			NameScope nameScope144 = _scope405;
			NameScope nameScope145 = _scope406;
			NameScope nameScope146 = _scope407;
			NameScope nameScope147 = _scope408;
			NameScope nameScope148 = _scope409;
			NameScope nameScope149 = _scope410;
			NameScope nameScope150 = _scope411;
			NameScope nameScope151 = _scope412;
			NameScope nameScope152 = _scope413;
			NameScope nameScope153 = _scope414;
			NameScope nameScope154 = _scope415;
			NameScope nameScope155 = _scope416;
			NameScope nameScope156 = _scope417;
			NameScope nameScope157 = _scope418;
			NameScope nameScope158 = _scope419;
			NameScope nameScope159 = _scope420;
			NameScope nameScope160 = _scope421;
			NameScope nameScope161 = _scope422;
			NameScope nameScope162 = _scope423;
			NameScope nameScope163 = _scope424;
			NameScope nameScope164 = _scope425;
			NameScope nameScope165 = _scope426;
			NameScope nameScope166 = _scope427;
			NameScope nameScope167 = _scope428;
			NameScope nameScope168 = _scope429;
			NameScope nameScope169 = _scope430;
			NameScope nameScope170 = _scope431;
			NameScope nameScope171 = _scope432;
			NameScope nameScope172 = _scope433;
			NameScope nameScope173 = _scope434;
			NameScope nameScope174 = _scope435;
			NameScope nameScope175 = _scope436;
			NameScope nameScope176 = _scope437;
			NameScope nameScope177 = _scope438;
			NameScope nameScope178 = _scope439;
			NameScope nameScope179 = _scope440;
			NameScope nameScope180 = _scope441;
			NameScope nameScope181 = _scope442;
			NameScope nameScope182 = _scope443;
			NameScope nameScope183 = _scope444;
			NameScope nameScope184 = _scope445;
			NameScope nameScope185 = _scope446;
			NameScope nameScope186 = _scope447;
			NameScope nameScope187 = _scope448;
			NameScope nameScope188 = _scope449;
			NameScope nameScope189 = _scope450;
			NameScope nameScope190 = _scope451;
			NameScope nameScope191 = _scope452;
			NameScope nameScope192 = _scope453;
			NameScope nameScope193 = _scope454;
			NameScope nameScope194 = _scope455;
			NameScope nameScope195 = _scope456;
			NameScope nameScope196 = _scope457;
			NameScope nameScope197 = _scope458;
			NameScope nameScope198 = _scope459;
			NameScope nameScope199 = _scope460;
			NameScope nameScope200 = _scope461;
			NameScope nameScope201 = _scope462;
			NameScope nameScope202 = _scope463;
			NameScope nameScope203 = _scope464;
			NameScope nameScope204 = _scope465;
			NameScope nameScope205 = _scope466;
			NameScope nameScope206 = _scope467;
			NameScope nameScope207 = _scope468;
			NameScope nameScope208 = _scope469;
			NameScope nameScope209 = _scope470;
			NameScope nameScope210 = _scope471;
			NameScope nameScope211 = _scope472;
			NameScope nameScope212 = _scope473;
			NameScope nameScope213 = _scope474;
			NameScope nameScope214 = _scope475;
			NameScope nameScope215 = _scope476;
			NameScope nameScope216 = _scope477;
			NameScope nameScope217 = _scope478;
			NameScope nameScope218 = _scope479;
			NameScope nameScope219 = _scope480;
			NameScope nameScope220 = _scope481;
			NameScope nameScope221 = _scope482;
			NameScope nameScope222 = _scope483;
			NameScope nameScope223 = _scope484;
			NameScope nameScope224 = _scope485;
			NameScope nameScope225 = _scope486;
			NameScope nameScope226 = _scope487;
			NameScope nameScope227 = _scope488;
			NameScope nameScope228 = _scope489;
			NameScope nameScope229 = _scope490;
			NameScope nameScope230 = _scope491;
			NameScope nameScope231 = _scope492;
			NameScope nameScope232 = _scope493;
			NameScope nameScope233 = _scope494;
			NameScope nameScope234 = _scope495;
			NameScope nameScope235 = _scope496;
			NameScope nameScope236 = _scope497;
			NameScope nameScope237 = _scope498;
			NameScope nameScope238 = _scope499;
			NameScope nameScope239 = _scope500;
			NameScope nameScope240 = _scope501;
			NameScope nameScope241 = _scope502;
			NameScope nameScope242 = _scope503;
			NameScope nameScope243 = _scope504;
			NameScope nameScope244 = _scope505;
			NameScope nameScope245 = _scope506;
			NameScope nameScope246 = _scope507;
			NameScope nameScope247 = _scope508;
			NameScope nameScope248 = _scope509;
			NameScope nameScope249 = _scope510;
			NameScope nameScope250 = _scope511;
			NameScope nameScope251 = _scope512;
			NameScope nameScope252 = _scope513;
			NameScope nameScope253 = _scope514;
			NameScope nameScope254 = _scope515;
			NameScope nameScope255 = _scope516;
			NameScope nameScope256 = _scope517;
			NameScope nameScope257 = _scope518;
			NameScope nameScope258 = _scope519;
			NameScope nameScope259 = _scope520;
			NameScope nameScope260 = _scope521;
			NameScope nameScope261 = _scope522;
			NameScope nameScope262 = _scope523;
			NameScope nameScope263 = _scope524;
			NameScope nameScope264 = _scope525;
			StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
			StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension();
			BindingExtension bindingExtension30 = new BindingExtension();
			Label label7 = new Label();
			Grid grid8 = new Grid();
			StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension();
			BindingExtension bindingExtension31 = new BindingExtension();
			Label label8 = new Label();
			StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
			Grid grid9 = new Grid();
			VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
			NameScope nameScope265 = new NameScope();
			NameScope.SetNameScope(verticalStackLayout3, nameScope265);
			grid8.transientNamescope = nameScope265;
			label7.transientNamescope = nameScope265;
			label8.transientNamescope = nameScope265;
			grid9.transientNamescope = nameScope265;
			staticResourceExtension47.Key = "SettingsVerticalLayout";
			StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
			{
				Key = "SettingsVerticalLayout"
			};
			XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
			Type? typeFromHandle24 = typeof(IProvideValueTarget);
			int length;
			object[] array26 = new object[(length = parentValues2.Length) + 1];
			Array.Copy(parentValues2, 0, array26, 1, length);
			array26[0] = verticalStackLayout3;
			object obj38;
			xamlServiceProvider27.Add(typeFromHandle24, obj38 = new SimpleValueTargetProvider(array26, VisualElement.StyleProperty, new NameScope[7] { nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider27.Add(typeof(IReferenceProvider), obj38);
			xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj38);
			xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(179, 46)));
			object obj39 = staticResourceExtension56.ProvideValue(xamlServiceProvider27);
			verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj39 == null || !typeof(BindingBase).IsAssignableFrom(obj39.GetType())) ? obj39 : obj39);
			staticResourceExtension48.Key = "PagePadding";
			StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
			{
				Key = "PagePadding"
			};
			XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IProvideValueTarget);
			int length2;
			object[] array27 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array27, 2, length2);
			array27[0] = grid8;
			array27[1] = verticalStackLayout3;
			object obj40;
			xamlServiceProvider28.Add(typeFromHandle25, obj40 = new SimpleValueTargetProvider(array27, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[8] { nameScope265, nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider28.Add(typeof(IReferenceProvider), obj40);
			xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj40);
			xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(181, 33)));
			object obj41 = staticResourceExtension57.ProvideValue(xamlServiceProvider28);
			grid8.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj41 == null || !typeof(BindingBase).IsAssignableFrom(obj41.GetType())) ? ((object)(Thickness)obj41) : obj41);
			staticResourceExtension49.Key = "DarkSurface";
			StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
			{
				Key = "DarkSurface"
			};
			XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length3;
			object[] array28 = new object[(length3 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array28, 3, length3);
			array28[0] = appThemeBindingExtension4;
			array28[1] = grid8;
			array28[2] = verticalStackLayout3;
			object obj42;
			xamlServiceProvider29.Add(typeFromHandle26, obj42 = new SimpleValueTargetProvider(array28, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope265, nameScope265, nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider29.Add(typeof(IReferenceProvider), obj42);
			xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj42);
			xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(182, 33)));
			object dark4 = staticResourceExtension58.ProvideValue(xamlServiceProvider29);
			appThemeBindingExtension4.Dark = dark4;
			staticResourceExtension50.Key = "LightSurface";
			StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension
			{
				Key = "LightSurface"
			};
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			Type? typeFromHandle27 = typeof(IProvideValueTarget);
			int length4;
			object[] array29 = new object[(length4 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array29, 3, length4);
			array29[0] = appThemeBindingExtension4;
			array29[1] = grid8;
			array29[2] = verticalStackLayout3;
			object obj43;
			xamlServiceProvider30.Add(typeFromHandle27, obj43 = new SimpleValueTargetProvider(array29, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope265, nameScope265, nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider30.Add(typeof(IReferenceProvider), obj43);
			xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj43);
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(182, 33)));
			object light4 = staticResourceExtension59.ProvideValue(xamlServiceProvider30);
			appThemeBindingExtension4.Light = light4;
			XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
			xamlServiceProvider31.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid8, VisualElement.BackgroundProperty));
			xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(182, 33)));
			BindingBase binding16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider31);
			grid8.SetBinding(VisualElement.BackgroundProperty, binding16);
			grid8.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			label7.SetValue(Grid.RowProperty, 0);
			label7.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension51.Key = "HeaderFontSize";
			StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension
			{
				Key = "HeaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
			Type? typeFromHandle28 = typeof(IProvideValueTarget);
			int length5;
			object[] array30 = new object[(length5 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array30, 3, length5);
			array30[0] = label7;
			array30[1] = grid8;
			array30[2] = verticalStackLayout3;
			object obj44;
			xamlServiceProvider32.Add(typeFromHandle28, obj44 = new SimpleValueTargetProvider(array30, Label.FontSizeProperty, new NameScope[9] { nameScope265, nameScope265, nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider32.Add(typeof(IReferenceProvider), obj44);
			xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj44);
			xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(188, 37)));
			object obj45 = staticResourceExtension60.ProvideValue(xamlServiceProvider32);
			label7.SetValue(Label.FontSizeProperty, (obj45 == null || !typeof(BindingBase).IsAssignableFrom(obj45.GetType())) ? ((object)(double)obj45) : obj45);
			bindingExtension30.Path = "Name";
			bindingExtension30.TypedBinding = new TypedBinding<IECU, string>((IECU P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (IECU P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Name = P_1;
				}
			}, new Tuple<Func<IECU, object>, string>[1]
			{
				new Tuple<Func<IECU, object>, string>((IECU P_0) => P_0, "Name")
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
			label7.SetBinding(Label.TextProperty, typedBinding30);
			label7.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid8.Children.Add(label7);
			verticalStackLayout3.Children.Add(grid8);
			label8.SetValue(Grid.RowProperty, 1);
			staticResourceExtension52.Key = "HorizontalPagePadding";
			StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension
			{
				Key = "HorizontalPagePadding"
			};
			XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
			Type? typeFromHandle29 = typeof(IProvideValueTarget);
			int length6;
			object[] array31 = new object[(length6 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array31, 2, length6);
			array31[0] = label8;
			array31[1] = verticalStackLayout3;
			object obj46;
			xamlServiceProvider33.Add(typeFromHandle29, obj46 = new SimpleValueTargetProvider(array31, Label.PaddingProperty, new NameScope[8] { nameScope265, nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider33.Add(typeof(IReferenceProvider), obj46);
			xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj46);
			xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(194, 33)));
			object obj47 = staticResourceExtension61.ProvideValue(xamlServiceProvider33);
			label8.SetValue(Label.PaddingProperty, (obj47 == null || !typeof(BindingBase).IsAssignableFrom(obj47.GetType())) ? ((object)(Thickness)obj47) : obj47);
			bindingExtension31.Mode = BindingMode.OneWay;
			bindingExtension31.Path = "ECUInfo";
			bindingExtension31.TypedBinding = new TypedBinding<IECU, string>((IECU P_0) => (P_0 != null) ? (P_0.ECUInfo, true) : default((string, bool)), null, new Tuple<Func<IECU, object>, string>[1]
			{
				new Tuple<Func<IECU, object>, string>((IECU P_0) => P_0, "ECUInfo")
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
			label8.SetBinding(Label.TextProperty, typedBinding31);
			verticalStackLayout3.Children.Add(label8);
			grid9.SetValue(Grid.RowProperty, 2);
			staticResourceExtension53.Key = "HorizontalPagePadding";
			StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension
			{
				Key = "HorizontalPagePadding"
			};
			XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
			Type? typeFromHandle30 = typeof(IProvideValueTarget);
			int length7;
			object[] array32 = new object[(length7 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array32, 2, length7);
			array32[0] = grid9;
			array32[1] = verticalStackLayout3;
			object obj48;
			xamlServiceProvider34.Add(typeFromHandle30, obj48 = new SimpleValueTargetProvider(array32, View.MarginProperty, new NameScope[8] { nameScope265, nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider34.Add(typeof(IReferenceProvider), obj48);
			xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj48);
			xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(198, 33)));
			object obj49 = staticResourceExtension62.ProvideValue(xamlServiceProvider34);
			grid9.SetValue(View.MarginProperty, (obj49 == null || !typeof(BindingBase).IsAssignableFrom(obj49.GetType())) ? ((object)(Thickness)obj49) : obj49);
			staticResourceExtension54.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
			Type? typeFromHandle31 = typeof(IProvideValueTarget);
			int length8;
			object[] array33 = new object[(length8 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array33, 3, length8);
			array33[0] = appThemeBindingExtension5;
			array33[1] = grid9;
			array33[2] = verticalStackLayout3;
			object obj50;
			xamlServiceProvider35.Add(typeFromHandle31, obj50 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope265, nameScope265, nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider35.Add(typeof(IReferenceProvider), obj50);
			xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj50);
			xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(199, 33)));
			object dark5 = staticResourceExtension63.ProvideValue(xamlServiceProvider35);
			appThemeBindingExtension5.Dark = dark5;
			staticResourceExtension55.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
			Type? typeFromHandle32 = typeof(IProvideValueTarget);
			int length9;
			object[] array34 = new object[(length9 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array34, 3, length9);
			array34[0] = appThemeBindingExtension5;
			array34[1] = grid9;
			array34[2] = verticalStackLayout3;
			object obj51;
			xamlServiceProvider36.Add(typeFromHandle32, obj51 = new SimpleValueTargetProvider(array34, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope265, nameScope265, nameScope265, nameScope265, nameScope167, nameScope160, nameScope153, nameScope63, nameScope2 }, root2));
			xamlServiceProvider36.Add(typeof(IReferenceProvider), obj51);
			xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj51);
			xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(199, 33)));
			object light5 = staticResourceExtension64.ProvideValue(xamlServiceProvider36);
			appThemeBindingExtension5.Light = light5;
			XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
			xamlServiceProvider37.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid9, VisualElement.BackgroundColorProperty));
			xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(199, 33)));
			BindingBase binding17 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider37);
			grid9.SetBinding(VisualElement.BackgroundColorProperty, binding17);
			grid9.SetValue(VisualElement.HeightRequestProperty, 2.0);
			verticalStackLayout3.Children.Add(grid9);
			return verticalStackLayout3;
		};
		collectionView2.SetValue(ItemsView.ItemTemplateProperty, dataTemplate2);
		grid6.Children.Add(collectionView2);
		verticalStackLayout2.SetValue(Grid.RowProperty, 1);
		verticalStackLayout2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(4.0, 4.0));
		bindingExtension17.Mode = BindingMode.OneWay;
		staticResourceExtension15.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 5];
		array17[0] = bindingExtension17;
		array17[1] = verticalStackLayout2;
		array17[2] = grid6;
		array17[3] = grid7;
		array17[4] = ecuInfoPage;
		object obj26;
		xamlServiceProvider16.Add(typeFromHandle15, obj26 = new SimpleValueTargetProvider(array17, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(214, 17)));
		object converter2 = staticResourceExtension38.ProvideValue(xamlServiceProvider16);
		bindingExtension17.Converter = (IValueConverter)converter2;
		bindingExtension17.Path = "HasDTCToDisplay";
		bindingExtension17.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.HasDTCToDisplay, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "HasDTCToDisplay")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding17);
		label4.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		translateExtension8.Text = "ecuInfoPage_EmptyText";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding9);
		verticalStackLayout2.Children.Add(label4);
		label5.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
		bindingExtension18.Mode = BindingMode.OneWay;
		bindingExtension18.Path = "BadELMDetected";
		bindingExtension18.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.BadELMDetected, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "BadELMDetected")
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
		label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding18);
		translateExtension9.Text = "dtc_BadELMDetected";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding10);
		staticResourceExtension16.Key = "DarkError";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 6];
		array18[0] = appThemeBindingExtension2;
		array18[1] = label5;
		array18[2] = verticalStackLayout2;
		array18[3] = grid6;
		array18[4] = grid7;
		array18[5] = ecuInfoPage;
		object obj27;
		xamlServiceProvider17.Add(typeFromHandle16, obj27 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(221, 21)));
		object dark2 = staticResourceExtension39.ProvideValue(xamlServiceProvider17);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension17.Key = "LightError";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 6];
		array19[0] = appThemeBindingExtension2;
		array19[1] = label5;
		array19[2] = verticalStackLayout2;
		array19[3] = grid6;
		array19[4] = grid7;
		array19[5] = ecuInfoPage;
		object obj28;
		xamlServiceProvider18.Add(typeFromHandle17, obj28 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(221, 21)));
		object light2 = staticResourceExtension40.ProvideValue(xamlServiceProvider18);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		xamlServiceProvider19.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label5, Label.TextColorProperty));
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(221, 21)));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider19);
		label5.SetBinding(Label.TextColorProperty, binding11);
		tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
		tapGestureRecognizer.Tapped += ecuInfoPage.LabelBadDTCTapGestureRecognizer_Tapped;
		label5.GestureRecognizers.Add(tapGestureRecognizer);
		verticalStackLayout2.Children.Add(label5);
		grid6.Children.Add(verticalStackLayout2);
		activityFrame2.SetValue(Grid.RowProperty, 1);
		bindingExtension19.Path = "IsBusy";
		bindingExtension19.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsBusy, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsBusy = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsBusy")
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
		activityFrame2.SetBinding(VisualElement.IsVisibleProperty, typedBinding19);
		bindingExtension20.Path = "StatusText";
		bindingExtension20.TypedBinding = new TypedBinding<DTCv2Model, string>((DTCv2Model P_0) => (P_0 != null) ? (P_0.StatusText, true) : default((string, bool)), (DTCv2Model P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StatusText = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "StatusText")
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
		activityFrame2.SetBinding(ActivityFrame.TextProperty, typedBinding20);
		grid6.Children.Add(activityFrame2);
		translateExtension10.Text = "common_Cancel";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsButton2.SetValue(Grid.RowProperty, 3);
		bindingExtension21.Path = "CancelCommand";
		bindingExtension21.TypedBinding = new TypedBinding<DTCv2Model, Command>((DTCv2Model P_0) => (P_0 != null) ? (P_0.CancelCommand, true) : default((Command, bool)), (DTCv2Model P_0, Command P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CancelCommand = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "CancelCommand")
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
		settingsButton2.SetBinding(SettingsItemBase.CommandProperty, typedBinding21);
		bindingExtension22.Mode = BindingMode.OneWay;
		bindingExtension22.Path = "IsCancelButtonEnabled";
		bindingExtension22.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsCancelButtonEnabled, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsCancelButtonEnabled")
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
		settingsButton2.SetBinding(VisualElement.IsEnabledProperty, typedBinding22);
		bindingExtension23.Path = "IsBusy";
		bindingExtension23.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsBusy, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsBusy = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsBusy")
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
		settingsButton2.SetBinding(VisualElement.IsVisibleProperty, typedBinding23);
		staticResourceExtension18.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 4];
		array20[0] = settingsButton2;
		array20[1] = grid6;
		array20[2] = grid7;
		array20[3] = ecuInfoPage;
		object obj29;
		xamlServiceProvider20.Add(typeFromHandle18, obj29 = new SimpleValueTargetProvider(array20, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(241, 17)));
		object obj30 = staticResourceExtension41.ProvideValue(xamlServiceProvider20);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? obj30 : obj30);
		grid6.Children.Add(settingsButton2);
		grid5.SetValue(Grid.RowProperty, 3);
		staticResourceExtension19.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 5];
		array21[0] = bindingExtension24;
		array21[1] = grid5;
		array21[2] = grid6;
		array21[3] = grid7;
		array21[4] = ecuInfoPage;
		object obj31;
		xamlServiceProvider21.Add(typeFromHandle19, obj31 = new SimpleValueTargetProvider(array21, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(242, 32)));
		object converter3 = staticResourceExtension42.ProvideValue(xamlServiceProvider21);
		bindingExtension24.Converter = (IValueConverter)converter3;
		bindingExtension24.Path = "IsBusy";
		bindingExtension24.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsBusy, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsBusy = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsBusy")
		});
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding24 = bindingExtension24.TypedBinding;
		grid5.SetBinding(VisualElement.IsVisibleProperty, typedBinding24);
		translateExtension11.Text = "common_Export";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding13);
		settingsButton3.SetValue(Grid.RowProperty, 3);
		bindingExtension25.Path = "ShareECUInfoCommand";
		bindingExtension25.TypedBinding = new TypedBinding<DTCv2Model, ICommand>((DTCv2Model P_0) => (P_0 != null) ? (P_0.ShareECUInfoCommand, true) : default((ICommand, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "ShareECUInfoCommand")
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
		settingsButton3.SetBinding(SettingsItemBase.CommandProperty, typedBinding25);
		bindingExtension26.Mode = BindingMode.OneWay;
		bindingExtension26.Path = "IsCancelButtonEnabled";
		bindingExtension26.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsCancelButtonEnabled, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsCancelButtonEnabled")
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
		settingsButton3.SetBinding(VisualElement.IsEnabledProperty, typedBinding26);
		bindingExtension27.Mode = BindingMode.OneWay;
		bindingExtension27.Path = "HasDTCToDisplay";
		bindingExtension27.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.HasDTCToDisplay, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "HasDTCToDisplay")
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
		settingsButton3.SetBinding(VisualElement.IsVisibleProperty, typedBinding27);
		staticResourceExtension20.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 5];
		array22[0] = settingsButton3;
		array22[1] = grid5;
		array22[2] = grid6;
		array22[3] = grid7;
		array22[4] = ecuInfoPage;
		object obj32;
		xamlServiceProvider22.Add(typeFromHandle20, obj32 = new SimpleValueTargetProvider(array22, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(250, 21)));
		object obj33 = staticResourceExtension43.ProvideValue(xamlServiceProvider22);
		settingsButton3.SetValue(VisualElement.StyleProperty, (obj33 == null || !typeof(BindingBase).IsAssignableFrom(obj33.GetType())) ? obj33 : obj33);
		grid5.Children.Add(settingsButton3);
		grid6.Children.Add(grid5);
		stackLayout.SetValue(Grid.RowProperty, 4);
		bindingExtension28.Mode = BindingMode.OneWay;
		bindingExtension28.Path = "HasDTCToDisplay";
		bindingExtension28.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.HasDTCToDisplay, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "HasDTCToDisplay")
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
		stackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding28);
		stackLayout.SetValue(StackLayout.OrientationProperty, StackOrientation.Vertical);
		label6.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
		staticResourceExtension21.Key = "SubheaderFontSize";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "SubheaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 5];
		array23[0] = label6;
		array23[1] = stackLayout;
		array23[2] = grid6;
		array23[3] = grid7;
		array23[4] = ecuInfoPage;
		object obj34;
		xamlServiceProvider23.Add(typeFromHandle21, obj34 = new SimpleValueTargetProvider(array23, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(259, 21)));
		object obj35 = staticResourceExtension44.ProvideValue(xamlServiceProvider23);
		label6.SetValue(Label.FontSizeProperty, (obj35 == null || !typeof(BindingBase).IsAssignableFrom(obj35.GetType())) ? ((object)(double)obj35) : obj35);
		bindingExtension29.Mode = BindingMode.OneWay;
		bindingExtension29.Path = "BadELMDetected";
		bindingExtension29.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.BadELMDetected, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "BadELMDetected")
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
		label6.SetBinding(VisualElement.IsVisibleProperty, typedBinding29);
		translateExtension12.Text = "dtc_BadELMDetected";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding14);
		staticResourceExtension22.Key = "DarkError";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 6];
		array24[0] = appThemeBindingExtension3;
		array24[1] = label6;
		array24[2] = stackLayout;
		array24[3] = grid6;
		array24[4] = grid7;
		array24[5] = ecuInfoPage;
		object obj36;
		xamlServiceProvider24.Add(typeFromHandle22, obj36 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(262, 21)));
		object dark3 = staticResourceExtension45.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension23.Key = "LightError";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 6];
		array25[0] = appThemeBindingExtension3;
		array25[1] = label6;
		array25[2] = stackLayout;
		array25[3] = grid6;
		array25[4] = grid7;
		array25[5] = ecuInfoPage;
		object obj37;
		xamlServiceProvider25.Add(typeFromHandle23, obj37 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, ecuInfoPage));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(262, 21)));
		object light3 = staticResourceExtension46.ProvideValue(xamlServiceProvider25);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		xamlServiceProvider26.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label6, Label.TextColorProperty));
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(262, 21)));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider26);
		label6.SetBinding(Label.TextColorProperty, binding15);
		tapGestureRecognizer2.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
		tapGestureRecognizer2.Tapped += ecuInfoPage.LabelBadDTCTapGestureRecognizer_Tapped;
		label6.GestureRecognizers.Add(tapGestureRecognizer2);
		stackLayout.Children.Add(label6);
		grid6.Children.Add(stackLayout);
		grid7.Children.Add(grid6);
		complexAdViewV.SetValue(Grid.RowProperty, 1);
		grid7.Children.Add(complexAdViewV);
		ecuInfoPage.SetValue(ContentPage.ContentProperty, grid7);
	}
}
