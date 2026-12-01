using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.ECUModels;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.DTCv2;

[XamlFilePath("DTCv2\\DTCv3Setup.xaml")]
public class DTCv3Setup : AutoAdjustableContentPage
{
	private bool _loadStarted;

	private bool _loadCompleted;

	private bool _leaving;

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
	private SettingsAction btnToOldStyle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridSetupButtons;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnReadDTC;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnClearDTC;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame2;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public DTCv2Model? Model { get; private set; }

	public DTCv3Setup()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv3Setup.xaml.cs", 25);
		Title = Translate.GetString("main_btnDtcErrors");
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (OperatingSystem.IsIOS())
		{
			IPlatformSpecificServiceIOS iOSService = PlatformHelper.IOSService;
			if (iOSService != null)
			{
				iOSService.PopGestureEnabled = false;
			}
		}
		if (!_loadStarted)
		{
			_loadStarted = true;
			InitializeComponent();
			btnBack.ScaleX = ((!App.LocalizationManager.DefaultCulture.TextInfo.IsRightToLeft) ? 1 : (-1));
			ad.IsVisible = !SharedSettings.Current.AdsProductPurchased;
			btnToOldStyle.IsVisible = App.OBDReader.CurrentELMFormat == ELMFormat.KWP || SharedSettings.Current.ShowExperimental;
			btnToOldStyle.IsEnabled = false;
			btnReadDTC.Command = new Command(async () =>
			{
				await StartResultsAsync(clear: false);
			});
			btnClearDTC.Command = new Command(async () =>
			{
				await StartResultsAsync(clear: true);
			});
			if (OperatingSystem.IsIOS())
			{
				cvECUs.ItemSizingStrategy = ItemSizingStrategy.MeasureFirstItem;
			}
			LoadModel();
		}
		else if (_loadCompleted)
		{
			UpdateStartButtons();
		}
		if (OperatingSystem.IsIOS())
		{
			IPlatformSpecificServiceIOS iOSService2 = PlatformHelper.IOSService;
			if (iOSService2 != null)
			{
				iOSService2.PopGestureEnabled = false;
			}
		}
		base.OnNavigatedTo(args);
	}

	public async Task LoadModel()
	{
		DTCv2Model model = new DTCv2Model();
		model.EnableV3Presentation();
		Model = model;
		try
		{
			await model.Initialize();
			if (_leaving || App.GetCurrentPage() != this)
			{
				model.Dispose();
				return;
			}
			BindingContext = model;
			gridButtons.BindingContext = model;
			_loadCompleted = true;
			UpdateStartButtons();
			btnToOldStyle.IsEnabled = true;
		}
		catch (Exception)
		{
			model.Dispose();
		}
	}

	private void UpdateStartButtons()
	{
		int num;
		if (_loadCompleted)
		{
			DTCv2Model? model = Model;
			if (model != null && !model.IsBusy)
			{
				num = ((Model.ECUListToDisplay?.Any((IECU iECU) => iECU.IsSelected) ?? false) ? 1 : 0);
				goto IL_0058;
			}
		}
		num = 0;
		goto IL_0058;
		IL_0058:
		bool isEnabled = (byte)num != 0;
		btnReadDTC.IsEnabled = isEnabled;
		btnClearDTC.IsEnabled = isEnabled;
	}

	private void ecuItem_Tapped(object sender, TappedEventArgs e)
	{
		if (sender is BindableObject { BindingContext: IECU bindingContext })
		{
			bindingContext.IsSelected = !bindingContext.IsSelected;
		}
		UpdateStartButtons();
	}

	private async Task StartResultsAsync(bool clear)
	{
		DTCv2Model model = Model;
		if (_leaving || !_loadCompleted || model == null || model.IsBusy)
		{
			return;
		}
		if (model.ECUListToDisplay?.Any((IECU iECU) => iECU.IsSelected) ?? false)
		{
			btnReadDTC.IsEnabled = false;
			btnClearDTC.IsEnabled = false;
			try
			{
				if ((!clear || await model.ConfirmV3ClearAsync()) && App.GetCurrentPage() == this)
				{
					await AppNavigation.GoToAsync(AppRoutes.DTC.DTCv3Results, new DTCv3ResultsNavigationArgs(model));
					if (App.GetCurrentPage() is DTCv3Results dTCv3Results)
					{
						await dTCv3Results.StartOperationAsync(clear);
					}
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
			finally
			{
				if (App.GetCurrentPage() == this)
				{
					UpdateStartButtons();
				}
			}
		}
		await DisplayAlert(Translate.GetString("dtc_NoECUSelected_Title"), Translate.GetString("dtc_NoECUSelected_Text"), "OK");
	}

	private async void btnBack_Clicked(object sender, EventArgs e)
	{
		await NavigateBackAsync();
	}

	protected override bool OnBackButtonPressed()
	{
		NavigateBackAsync();
		return true;
	}

	private async Task NavigateBackAsync()
	{
		if (_leaving || (Model?.IsBusy ?? false))
		{
			return;
		}
		_leaving = true;
		try
		{
			await AppNavigation.GoBackAsync();
			Model?.Dispose();
		}
		catch (Exception)
		{
			_leaving = false;
		}
	}

	private async void btnToOldStyle_Tapped(object sender, EventArgs e)
	{
		if (!_loadCompleted)
		{
			return;
		}
		LifecycleLogger.LogFire("btnToOldStyle_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv3Setup.xaml.cs", 219);
		btnToOldStyle.IsEnabled = false;
		try
		{
			await App.OBDReader.DebugWrite("\r\n[USER_SELECTED_OLD_STYLE_DTC]\r\n");
			await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardStartPage);
		}
		catch (Exception)
		{
		}
		finally
		{
			btnToOldStyle.IsEnabled = true;
		}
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

	private void rbDetected_Tapped(object sender, EventArgs e)
	{
	}

	private void rbAll_Tapped(object sender, EventArgs e)
	{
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
	[MemberNotNull("btnToOldStyle")]
	[MemberNotNull("gridSetupButtons")]
	[MemberNotNull("btnReadDTC")]
	[MemberNotNull("btnClearDTC")]
	[MemberNotNull("activityFrame2")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DTCStatusCollectionToStringConverter value = new DTCStatusCollectionToStringConverter();
		DTCDescriptionCollectionToStringConverter value2 = new DTCDescriptionCollectionToStringConverter();
		DTCCodeToStringConverter value3 = new DTCCodeToStringConverter();
		EmptyStringToFalseConverter value4 = new EmptyStringToFalseConverter();
		TrueToRedColorConverter value5 = new TrueToRedColorConverter();
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		BackButtonBehavior backButtonBehavior = new BackButtonBehavior();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		Button button = new Button();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Label label = new Label();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		Button button2 = new Button();
		BindingExtension bindingExtension2 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		Button button3 = new Button();
		Grid grid = new Grid();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label3 = new Label();
		BindingExtension bindingExtension5 = new BindingExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		Grid grid2 = new Grid();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		Label label4 = new Label();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SharedSettings current2 = SharedSettings.Current;
		TranslateExtension translateExtension10 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension11 = new TranslateExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		SettingsAction settingsAction = new SettingsAction();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		ColumnDefinition columnDefinition = new ColumnDefinition();
		ColumnDefinition columnDefinition2 = new ColumnDefinition();
		TranslateExtension translateExtension13 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension14 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		Grid grid3 = new Grid();
		BindingExtension bindingExtension12 = new BindingExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid4 = new Grid();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid5 = new Grid();
		DTCv3Setup dTCv3Setup;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dTCv3Setup = this) ?? new NameScope());
		NameScope.SetNameScope(dTCv3Setup, nameScope);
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
		grid5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("layoutRoot", (object)grid5);
		if (grid5.StyleId == null)
		{
			grid5.StyleId = "layoutRoot";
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
		verticalStackLayout2.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnToOldStyle", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnToOldStyle";
		}
		grid3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridSetupButtons", (object)grid3);
		if (grid3.StyleId == null)
		{
			grid3.StyleId = "gridSetupButtons";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnReadDTC", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnReadDTC";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnClearDTC", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnClearDTC";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame2", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame2";
		}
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
		layoutRoot = grid5;
		gridSetup = grid4;
		cvECUs = collectionView;
		gridAllOrSupportedSelector = grid2;
		rbDetected = settingsRadioItem;
		rbAll = settingsRadioItem2;
		btnToOldStyle = settingsAction;
		gridSetupButtons = grid3;
		btnReadDTC = settingsButton;
		btnClearDTC = settingsButton2;
		activityFrame2 = activityFrame;
		ad = complexAdViewV;
		dTCv3Setup.Resources = resourceDictionary;
		resourceDictionary.Add("DTCStatusCollectionToStringConverter", value);
		resourceDictionary.Add("DTCDescriptionCollectionToStringConverter", value2);
		resourceDictionary.Add("DTCCodeToStringConverter", value3);
		resourceDictionary.Add("EmptyStringToFalseConverter", value4);
		resourceDictionary.Add("TrueToRedColorConverter", value5);
		translateExtension.Text = "main_btnDtcErrors";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dTCv3Setup.SetBinding(Page.TitleProperty, binding);
		dTCv3Setup.Resources = resourceDictionary;
		backButtonBehavior.SetValue(BackButtonBehavior.IsVisibleProperty, false);
		dTCv3Setup.SetValue(Shell.BackButtonBehaviorProperty, backButtonBehavior);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto)));
		button.SetValue(Grid.ColumnProperty, 0);
		button.SetValue(View.MarginProperty, new Thickness(0.0, 10.0, 10.0, 10.0));
		button.SetValue(Button.PaddingProperty, new Thickness(0.0, 10.0, 10.0, 10.0));
		button.Clicked += dTCv3Setup.btnBack_Clicked;
		button.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		staticResourceExtension.Key = "BackNavigationButton";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "BackNavigationButton"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = button;
		array[1] = grid;
		array[2] = dTCv3Setup;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 17)));
		object obj2 = staticResourceExtension28.ProvideValue(xamlServiceProvider);
		button.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		button.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(button);
		label.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension2.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = grid;
		array2[2] = dTCv3Setup;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, Label.FontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 17)));
		object obj4 = staticResourceExtension29.ProvideValue(xamlServiceProvider2);
		label.SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = label;
		array3[1] = grid;
		array3[2] = dTCv3Setup;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 17)));
		object obj6 = staticResourceExtension30.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension2.Text = "main_btnDtcErrors";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		staticResourceExtension4.Key = "DarkNavBarText";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "DarkNavBarText"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = appThemeBindingExtension;
		array4[1] = label;
		array4[2] = grid;
		array4[3] = dTCv3Setup;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 17)));
		object dark = staticResourceExtension31.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension5.Key = "LightNavBarText";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "LightNavBarText"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = appThemeBindingExtension;
		array5[1] = label;
		array5[2] = grid;
		array5[3] = dTCv3Setup;
		object obj8;
		xamlServiceProvider5.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 17)));
		object light = staticResourceExtension32.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 17)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		label.SetBinding(Label.TextColorProperty, binding3);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label);
		button2.SetValue(Grid.ColumnProperty, 2);
		bindingExtension.Path = "CheckAllCommand";
		bindingExtension.TypedBinding = new TypedBinding<DTCv2Model, Command>((DTCv2Model P_0) => (P_0 != null) ? (P_0.CheckAllCommand, true) : default((Command, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "CheckAllCommand")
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
		button2.SetBinding(Button.CommandProperty, typedBinding);
		button2.SetValue(Button.ImageSourceProperty, ImageSource.FromFile("toolbar_checked.png"));
		staticResourceExtension6.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = button2;
		array6[1] = grid;
		array6[2] = dTCv3Setup;
		object obj9;
		xamlServiceProvider7.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 17)));
		object obj10 = staticResourceExtension33.ProvideValue(xamlServiceProvider7);
		button2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		grid.Children.Add(button2);
		button3.SetValue(Grid.ColumnProperty, 3);
		bindingExtension2.Path = "CheckNoneCommand";
		bindingExtension2.TypedBinding = new TypedBinding<DTCv2Model, Command>((DTCv2Model P_0) => (P_0 != null) ? (P_0.CheckNoneCommand, true) : default((Command, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "CheckNoneCommand")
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
		button3.SetBinding(Button.CommandProperty, typedBinding2);
		button3.SetValue(Button.ImageSourceProperty, ImageSource.FromFile("toolbar_unchecked.png"));
		staticResourceExtension7.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = button3;
		array7[1] = grid;
		array7[2] = dTCv3Setup;
		object obj11;
		xamlServiceProvider8.Add(typeFromHandle7, obj11 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(64, 17)));
		object obj12 = staticResourceExtension34.ProvideValue(xamlServiceProvider8);
		button3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		grid.Children.Add(button3);
		dTCv3Setup.SetValue(Shell.TitleViewProperty, grid);
		grid5.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid5.SetValue(Grid.RowSpacingProperty, 4.0);
		grid4.SetValue(Grid.RowProperty, 0);
		grid4.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(Grid.RowProperty, 1);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension3.Path = "ECUListToDisplay";
		bindingExtension3.TypedBinding = new TypedBinding<DTCv2Model, ObservableCollection<IECU>>((DTCv2Model P_0) => (P_0 != null) ? (P_0.ECUListToDisplay, true) : default((ObservableCollection<IECU>, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "ECUListToDisplay")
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
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding3);
		staticResourceExtension8.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = verticalStackLayout;
		array8[1] = collectionView;
		array8[2] = grid4;
		array8[3] = grid5;
		array8[4] = dTCv3Setup;
		object obj13;
		xamlServiceProvider9.Add(typeFromHandle8, obj13 = new SimpleValueTargetProvider(array8, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 42)));
		object obj14 = staticResourceExtension35.ProvideValue(xamlServiceProvider9);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(Thickness)obj14) : obj14);
		staticResourceExtension9.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = verticalStackLayout;
		array9[1] = collectionView;
		array9[2] = grid4;
		array9[3] = grid5;
		array9[4] = dTCv3Setup;
		object obj15;
		xamlServiceProvider10.Add(typeFromHandle9, obj15 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 81)));
		object obj16 = staticResourceExtension36.ProvideValue(xamlServiceProvider10);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		label2.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension10.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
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
		array10[4] = grid5;
		array10[5] = dTCv3Setup;
		object obj17;
		xamlServiceProvider11.Add(typeFromHandle10, obj17 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(85, 29)));
		object obj18 = staticResourceExtension37.ProvideValue(xamlServiceProvider11);
		label2.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension3.Text = "dtc_ChooseECULabel";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout.Children.Add(label2);
		label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension4.Mode = BindingMode.OneWay;
		staticResourceExtension11.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 7];
		array11[0] = bindingExtension4;
		array11[1] = label3;
		array11[2] = verticalStackLayout;
		array11[3] = collectionView;
		array11[4] = grid4;
		array11[5] = grid5;
		array11[6] = dTCv3Setup;
		object obj19;
		xamlServiceProvider12.Add(typeFromHandle11, obj19 = new SimpleValueTargetProvider(array11, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 29)));
		object converter = staticResourceExtension38.ProvideValue(xamlServiceProvider12);
		bindingExtension4.Converter = (IValueConverter)converter;
		bindingExtension4.Path = "DisplayAllOrDetectedSelector";
		bindingExtension4.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.DisplayAllOrDetectedSelector, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "DisplayAllOrDetectedSelector")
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
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
		translateExtension4.Text = "dtc_ECUListHint";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label3);
		grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid2.SetValue(Grid.ColumnSpacingProperty, 4.0);
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "DisplayAllOrDetectedSelector";
		bindingExtension5.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.DisplayAllOrDetectedSelector, true) : default((bool, bool)), null, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "DisplayAllOrDetectedSelector")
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
		grid2.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		translateExtension5.Text = "dtc_FoundUnits";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsRadioItem.SetValue(Grid.ColumnProperty, 0);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "DisplayDetected";
		bindingExtension6.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.DisplayDetected, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DisplayDetected = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "DisplayDetected")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding6);
		settingsRadioItem.Tapped += dTCv3Setup.rbDetected_Tapped;
		staticResourceExtension12.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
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
		array12[5] = grid5;
		array12[6] = dTCv3Setup;
		object obj20;
		xamlServiceProvider13.Add(typeFromHandle12, obj20 = new SimpleValueTargetProvider(array12, SettingsRadioItem.ValueProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 33)));
		object obj21 = staticResourceExtension39.ProvideValue(xamlServiceProvider13);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj21 == null || !typeof(BindingBase).IsAssignableFrom(obj21.GetType())) ? obj21 : obj21);
		grid2.Children.Add(settingsRadioItem);
		translateExtension6.Text = "dtc_AllUnits";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsRadioItem2.SetValue(Grid.ColumnProperty, 1);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "DisplayDetected";
		bindingExtension7.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.DisplayDetected, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DisplayDetected = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "DisplayDetected")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding7);
		settingsRadioItem2.Tapped += dTCv3Setup.rbAll_Tapped;
		staticResourceExtension13.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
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
		array13[5] = grid5;
		array13[6] = dTCv3Setup;
		object obj22;
		xamlServiceProvider14.Add(typeFromHandle13, obj22 = new SimpleValueTargetProvider(array13, SettingsRadioItem.ValueProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(109, 33)));
		object obj23 = staticResourceExtension40.ProvideValue(xamlServiceProvider14);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj23 == null || !typeof(BindingBase).IsAssignableFrom(obj23.GetType())) ? obj23 : obj23);
		grid2.Children.Add(settingsRadioItem2);
		verticalStackLayout.Children.Add(grid2);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, verticalStackLayout);
		staticResourceExtension14.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = verticalStackLayout2;
		array14[1] = collectionView;
		array14[2] = grid4;
		array14[3] = grid5;
		array14[4] = dTCv3Setup;
		object obj24;
		xamlServiceProvider15.Add(typeFromHandle14, obj24 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 42)));
		object obj25 = staticResourceExtension41.ProvideValue(xamlServiceProvider15);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
		staticResourceExtension15.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 7];
		array15[0] = appThemeBindingExtension2;
		array15[1] = label4;
		array15[2] = verticalStackLayout2;
		array15[3] = collectionView;
		array15[4] = grid4;
		array15[5] = grid5;
		array15[6] = dTCv3Setup;
		object obj26;
		xamlServiceProvider16.Add(typeFromHandle15, obj26 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 29)));
		object dark2 = staticResourceExtension42.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension16.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 7];
		array16[0] = appThemeBindingExtension2;
		array16[1] = label4;
		array16[2] = verticalStackLayout2;
		array16[3] = collectionView;
		array16[4] = grid4;
		array16[5] = grid5;
		array16[6] = dTCv3Setup;
		object obj27;
		xamlServiceProvider17.Add(typeFromHandle16, obj27 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 29)));
		object light2 = staticResourceExtension43.ProvideValue(xamlServiceProvider17);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		xamlServiceProvider18.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label4, VisualElement.BackgroundColorProperty));
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 29)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider18);
		label4.SetBinding(VisualElement.BackgroundColorProperty, binding8);
		staticResourceExtension17.Key = "EmptyStringToFalseConverter";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "EmptyStringToFalseConverter"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 7];
		array17[0] = bindingExtension8;
		array17[1] = label4;
		array17[2] = verticalStackLayout2;
		array17[3] = collectionView;
		array17[4] = grid4;
		array17[5] = grid5;
		array17[6] = dTCv3Setup;
		object obj28;
		xamlServiceProvider19.Add(typeFromHandle17, obj28 = new SimpleValueTargetProvider(array17, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(118, 29)));
		object converter2 = staticResourceExtension44.ProvideValue(xamlServiceProvider19);
		bindingExtension8.Converter = (IValueConverter)converter2;
		bindingExtension8.Path = "BrandSpecificHintSetup";
		bindingExtension8.TypedBinding = new TypedBinding<DTCv2Model, string>((DTCv2Model P_0) => (P_0 != null) ? (P_0.BrandSpecificHintSetup, true) : default((string, bool)), (DTCv2Model P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BrandSpecificHintSetup = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "BrandSpecificHintSetup")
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
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		staticResourceExtension18.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 6];
		array18[0] = label4;
		array18[1] = verticalStackLayout2;
		array18[2] = collectionView;
		array18[3] = grid4;
		array18[4] = grid5;
		array18[5] = dTCv3Setup;
		object obj29;
		xamlServiceProvider20.Add(typeFromHandle18, obj29 = new SimpleValueTargetProvider(array18, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 29)));
		object obj30 = staticResourceExtension45.ProvideValue(xamlServiceProvider20);
		label4.SetValue(VisualElement.StyleProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? obj30 : obj30);
		bindingExtension9.Path = "BrandSpecificHintSetup";
		bindingExtension9.TypedBinding = new TypedBinding<DTCv2Model, string>((DTCv2Model P_0) => (P_0 != null) ? (P_0.BrandSpecificHintSetup, true) : default((string, bool)), (DTCv2Model P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BrandSpecificHintSetup = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "BrandSpecificHintSetup")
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
		label4.SetBinding(Label.TextProperty, typedBinding9);
		verticalStackLayout2.Children.Add(label4);
		label5.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension19.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 6];
		array19[0] = label5;
		array19[1] = verticalStackLayout2;
		array19[2] = collectionView;
		array19[3] = grid4;
		array19[4] = grid5;
		array19[5] = dTCv3Setup;
		object obj31;
		xamlServiceProvider21.Add(typeFromHandle19, obj31 = new SimpleValueTargetProvider(array19, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 29)));
		object obj32 = staticResourceExtension46.ProvideValue(xamlServiceProvider21);
		label5.SetValue(VisualElement.StyleProperty, (obj32 == null || !typeof(BindingBase).IsAssignableFrom(obj32.GetType())) ? obj32 : obj32);
		translateExtension7.Text = "dtc_FilteringOptions";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding9);
		verticalStackLayout2.Children.Add(label5);
		translateExtension8.Text = "dtc_ShowArchiveDTC";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsCheckBox.SetValue(BindableObject.BindingContextProperty, current);
		bindingExtension10.Mode = BindingMode.TwoWay;
		staticResourceExtension20.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 7];
		array20[0] = bindingExtension10;
		array20[1] = settingsCheckBox;
		array20[2] = verticalStackLayout2;
		array20[3] = collectionView;
		array20[4] = grid4;
		array20[5] = grid5;
		array20[6] = dTCv3Setup;
		object obj33;
		xamlServiceProvider22.Add(typeFromHandle20, obj33 = new SimpleValueTargetProvider(array20, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj33);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj33);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(129, 29)));
		object converter3 = staticResourceExtension47.ProvideValue(xamlServiceProvider22);
		bindingExtension10.Converter = (IValueConverter)converter3;
		bindingExtension10.Path = "HideArchiveDTC";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideArchiveDTC, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideArchiveDTC = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideArchiveDTC")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding10);
		verticalStackLayout2.Children.Add(settingsCheckBox);
		translateExtension9.Text = "dtc_ShowDTCWithUncomplitedTests";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding11);
		settingsCheckBox2.SetValue(BindableObject.BindingContextProperty, current2);
		translateExtension10.Text = "dtc_ShowDTCWithUncomplitedTestsDescription";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.DescriptionProperty, binding12);
		staticResourceExtension21.Key = "DarkError";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 7];
		array21[0] = appThemeBindingExtension3;
		array21[1] = settingsCheckBox2;
		array21[2] = verticalStackLayout2;
		array21[3] = collectionView;
		array21[4] = grid4;
		array21[5] = grid5;
		array21[6] = dTCv3Setup;
		object obj34;
		xamlServiceProvider23.Add(typeFromHandle21, obj34 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(135, 29)));
		object dark3 = staticResourceExtension48.ProvideValue(xamlServiceProvider23);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension22.Key = "LightError";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 7];
		array22[0] = appThemeBindingExtension3;
		array22[1] = settingsCheckBox2;
		array22[2] = verticalStackLayout2;
		array22[3] = collectionView;
		array22[4] = grid4;
		array22[5] = grid5;
		array22[6] = dTCv3Setup;
		object obj35;
		xamlServiceProvider24.Add(typeFromHandle22, obj35 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(135, 29)));
		object light3 = staticResourceExtension49.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		xamlServiceProvider25.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsCheckBox2, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(135, 29)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider25);
		settingsCheckBox2.SetBinding(SettingsItemBase.DescriptionColorProperty, binding13);
		settingsCheckBox2.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension11.Mode = BindingMode.TwoWay;
		staticResourceExtension23.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 7];
		array23[0] = bindingExtension11;
		array23[1] = settingsCheckBox2;
		array23[2] = verticalStackLayout2;
		array23[3] = collectionView;
		array23[4] = grid4;
		array23[5] = grid5;
		array23[6] = dTCv3Setup;
		object obj36;
		xamlServiceProvider26.Add(typeFromHandle23, obj36 = new SimpleValueTargetProvider(array23, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(138, 29)));
		object converter4 = staticResourceExtension50.ProvideValue(xamlServiceProvider26);
		bindingExtension11.Converter = (IValueConverter)converter4;
		bindingExtension11.Path = "HideDTCWithUncomplitedTests";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideDTCWithUncomplitedTests, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideDTCWithUncomplitedTests = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideDTCWithUncomplitedTests")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding11);
		verticalStackLayout2.Children.Add(settingsCheckBox2);
		translateExtension11.Text = "dtc_UseOldStyle";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding14);
		settingsAction.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0));
		translateExtension12.Text = "dtc_oldStyle_NotRecommended";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.DescriptionProperty, binding15);
		staticResourceExtension24.Key = "DarkError";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 7];
		array24[0] = appThemeBindingExtension4;
		array24[1] = settingsAction;
		array24[2] = verticalStackLayout2;
		array24[3] = collectionView;
		array24[4] = grid4;
		array24[5] = grid5;
		array24[6] = dTCv3Setup;
		object obj37;
		xamlServiceProvider27.Add(typeFromHandle24, obj37 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 29)));
		object dark4 = staticResourceExtension51.ProvideValue(xamlServiceProvider27);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension25.Key = "LightError";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 7];
		array25[0] = appThemeBindingExtension4;
		array25[1] = settingsAction;
		array25[2] = verticalStackLayout2;
		array25[3] = collectionView;
		array25[4] = grid4;
		array25[5] = grid5;
		array25[6] = dTCv3Setup;
		object obj38;
		xamlServiceProvider28.Add(typeFromHandle25, obj38 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 29)));
		object light4 = staticResourceExtension52.ProvideValue(xamlServiceProvider28);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		xamlServiceProvider29.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsAction, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 29)));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider29);
		settingsAction.SetBinding(SettingsItemBase.DescriptionColorProperty, binding16);
		settingsAction.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		settingsAction.Tapped += dTCv3Setup.btnToOldStyle_Tapped;
		verticalStackLayout2.Children.Add(settingsAction);
		collectionView.SetValue(StructuredItemsView.FooterProperty, verticalStackLayout2);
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
		object[] array26 = new object[0 + 5];
		array26[0] = dataTemplate;
		array26[1] = collectionView;
		array26[2] = grid4;
		array26[3] = grid5;
		array26[4] = dTCv3Setup;
		object[] parentValues = array26;
		DTCv3Setup root = dTCv3Setup;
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
			StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			BindingExtension bindingExtension14 = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			BindingExtension bindingExtension15 = new BindingExtension();
			Label label6 = new Label();
			StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension();
			BindingExtension bindingExtension16 = new BindingExtension();
			StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
			Label label7 = new Label();
			StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
			Grid grid6 = new Grid();
			Grid grid7 = new Grid();
			NameScope nameScope232 = new NameScope();
			NameScope.SetNameScope(grid7, nameScope232);
			tapGestureRecognizer.transientNamescope = nameScope232;
			((INameScope)nameScope232).RegisterName("ecuItem", (object)tapGestureRecognizer);
			if (tapGestureRecognizer.StyleId == null)
			{
				tapGestureRecognizer.StyleId = "ecuItem";
			}
			checkBox.transientNamescope = nameScope232;
			label6.transientNamescope = nameScope232;
			label7.transientNamescope = nameScope232;
			grid6.transientNamescope = nameScope232;
			staticResourceExtension55.Key = "PagePadding";
			StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension
			{
				Key = "PagePadding"
			};
			XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
			Type? typeFromHandle28 = typeof(IProvideValueTarget);
			int length;
			object[] array29 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array29, 1, length);
			array29[0] = grid7;
			object obj43;
			xamlServiceProvider32.Add(typeFromHandle28, obj43 = new SimpleValueTargetProvider(array29, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[7] { nameScope232, nameScope232, nameScope192, nameScope72, nameScope68, nameScope64, nameScope2 }, root));
			xamlServiceProvider32.Add(typeof(IReferenceProvider), obj43);
			xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj43);
			xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(153, 29)));
			object obj44 = staticResourceExtension61.ProvideValue(xamlServiceProvider32);
			grid7.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj44 == null || !typeof(BindingBase).IsAssignableFrom(obj44.GetType())) ? ((object)(Thickness)obj44) : obj44);
			grid7.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid7.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid7.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid7.SetValue(Grid.RowSpacingProperty, 4.0);
			tapGestureRecognizer.Tapped += root.ecuItem_Tapped;
			grid7.GestureRecognizers.Add(tapGestureRecognizer);
			checkBox.SetValue(Grid.RowProperty, 0);
			checkBox.SetValue(Grid.ColumnProperty, 0);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension14.Mode = BindingMode.OneWay;
			bindingExtension14.Path = "IsSelected";
			bindingExtension14.TypedBinding = new TypedBinding<IECU, bool>((IECU P_0) => (P_0 != null) ? (P_0.IsSelected, true) : default((bool, bool)), null, new Tuple<Func<IECU, object>, string>[1]
			{
				new Tuple<Func<IECU, object>, string>((IECU P_0) => P_0, "IsSelected")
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
			checkBox.SetBinding(CheckBox.IsCheckedProperty, typedBinding14);
			checkBox.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
			grid7.Children.Add(checkBox);
			label6.SetValue(Grid.RowProperty, 0);
			label6.SetValue(Grid.ColumnProperty, 1);
			bindingExtension15.Path = "Name";
			bindingExtension15.TypedBinding = new TypedBinding<IECU, string>((IECU P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (IECU P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Name = P_1;
				}
			}, new Tuple<Func<IECU, object>, string>[1]
			{
				new Tuple<Func<IECU, object>, string>((IECU P_0) => P_0, "Name")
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
			label6.SetBinding(Label.TextProperty, typedBinding15);
			label6.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid7.Children.Add(label6);
			label7.SetValue(Grid.RowProperty, 0);
			label7.SetValue(Grid.ColumnProperty, 2);
			label7.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension56.Key = "TitleFontSize";
			StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension
			{
				Key = "TitleFontSize"
			};
			XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
			Type? typeFromHandle29 = typeof(IProvideValueTarget);
			int length2;
			object[] array30 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array30, 2, length2);
			array30[0] = label7;
			array30[1] = grid7;
			object obj45;
			xamlServiceProvider33.Add(typeFromHandle29, obj45 = new SimpleValueTargetProvider(array30, Label.FontSizeProperty, new NameScope[8] { nameScope232, nameScope232, nameScope232, nameScope192, nameScope72, nameScope68, nameScope64, nameScope2 }, root));
			xamlServiceProvider33.Add(typeof(IReferenceProvider), obj45);
			xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj45);
			xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(176, 33)));
			object obj46 = staticResourceExtension62.ProvideValue(xamlServiceProvider33);
			label7.SetValue(Label.FontSizeProperty, (obj46 == null || !typeof(BindingBase).IsAssignableFrom(obj46.GetType())) ? ((object)(double)obj46) : obj46);
			bindingExtension16.Mode = BindingMode.OneWay;
			bindingExtension16.Path = "Highlighted";
			bindingExtension16.TypedBinding = new TypedBinding<IECU, bool>((IECU P_0) => (P_0 != null) ? (P_0.Highlighted, true) : default((bool, bool)), null, new Tuple<Func<IECU, object>, string>[1]
			{
				new Tuple<Func<IECU, object>, string>((IECU P_0) => P_0, "Highlighted")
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
			label7.SetBinding(VisualElement.IsVisibleProperty, typedBinding16);
			label7.SetValue(Label.TextProperty, "!");
			staticResourceExtension57.Key = "DarkError";
			StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension
			{
				Key = "DarkError"
			};
			XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
			Type? typeFromHandle30 = typeof(IProvideValueTarget);
			int length3;
			object[] array31 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array31, 3, length3);
			array31[0] = appThemeBindingExtension5;
			array31[1] = label7;
			array31[2] = grid7;
			object obj47;
			xamlServiceProvider34.Add(typeFromHandle30, obj47 = new SimpleValueTargetProvider(array31, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope232, nameScope232, nameScope232, nameScope232, nameScope192, nameScope72, nameScope68, nameScope64, nameScope2 }, root));
			xamlServiceProvider34.Add(typeof(IReferenceProvider), obj47);
			xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj47);
			xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(179, 33)));
			object dark5 = staticResourceExtension63.ProvideValue(xamlServiceProvider34);
			appThemeBindingExtension5.Dark = dark5;
			staticResourceExtension58.Key = "LightError";
			StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension
			{
				Key = "LightError"
			};
			XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
			Type? typeFromHandle31 = typeof(IProvideValueTarget);
			int length4;
			object[] array32 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array32, 3, length4);
			array32[0] = appThemeBindingExtension5;
			array32[1] = label7;
			array32[2] = grid7;
			object obj48;
			xamlServiceProvider35.Add(typeFromHandle31, obj48 = new SimpleValueTargetProvider(array32, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope232, nameScope232, nameScope232, nameScope232, nameScope192, nameScope72, nameScope68, nameScope64, nameScope2 }, root));
			xamlServiceProvider35.Add(typeof(IReferenceProvider), obj48);
			xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj48);
			xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(179, 33)));
			object light5 = staticResourceExtension64.ProvideValue(xamlServiceProvider35);
			appThemeBindingExtension5.Light = light5;
			XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
			xamlServiceProvider36.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label7, Label.TextColorProperty));
			xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(179, 33)));
			BindingBase binding19 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider36);
			label7.SetBinding(Label.TextColorProperty, binding19);
			grid7.Children.Add(label7);
			grid6.SetValue(Grid.RowProperty, 1);
			grid6.SetValue(Grid.ColumnProperty, 0);
			grid6.SetValue(Grid.ColumnSpanProperty, 3);
			grid6.SetValue(View.MarginProperty, new Thickness(5.0));
			staticResourceExtension59.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
			Type? typeFromHandle32 = typeof(IProvideValueTarget);
			int length5;
			object[] array33 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array33, 3, length5);
			array33[0] = appThemeBindingExtension6;
			array33[1] = grid6;
			array33[2] = grid7;
			object obj49;
			xamlServiceProvider37.Add(typeFromHandle32, obj49 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope232, nameScope232, nameScope232, nameScope232, nameScope192, nameScope72, nameScope68, nameScope64, nameScope2 }, root));
			xamlServiceProvider37.Add(typeof(IReferenceProvider), obj49);
			xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj49);
			xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(186, 33)));
			object dark6 = staticResourceExtension65.ProvideValue(xamlServiceProvider37);
			appThemeBindingExtension6.Dark = dark6;
			staticResourceExtension60.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
			Type? typeFromHandle33 = typeof(IProvideValueTarget);
			int length6;
			object[] array34 = new object[(length6 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array34, 3, length6);
			array34[0] = appThemeBindingExtension6;
			array34[1] = grid6;
			array34[2] = grid7;
			object obj50;
			xamlServiceProvider38.Add(typeFromHandle33, obj50 = new SimpleValueTargetProvider(array34, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope232, nameScope232, nameScope232, nameScope232, nameScope192, nameScope72, nameScope68, nameScope64, nameScope2 }, root));
			xamlServiceProvider38.Add(typeof(IReferenceProvider), obj50);
			xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj50);
			xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(186, 33)));
			object light6 = staticResourceExtension66.ProvideValue(xamlServiceProvider38);
			appThemeBindingExtension6.Light = light6;
			XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
			xamlServiceProvider39.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid6, VisualElement.BackgroundColorProperty));
			xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(186, 33)));
			BindingBase binding20 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider39);
			grid6.SetBinding(VisualElement.BackgroundColorProperty, binding20);
			grid6.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid7.Children.Add(grid6);
			return grid7;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid4.Children.Add(collectionView);
		grid3.SetValue(Grid.RowProperty, 2);
		grid3.SetValue(Grid.ColumnSpacingProperty, 5.0);
		columnDefinition.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
		((DefinitionCollection<ColumnDefinition>)grid3.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition);
		columnDefinition2.SetValue(ColumnDefinition.WidthProperty, GridLength.Star);
		((DefinitionCollection<ColumnDefinition>)grid3.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition2);
		translateExtension13.Text = "dtc_btnRead";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsButton.SetValue(Grid.ColumnProperty, 0);
		settingsButton.SetValue(VisualElement.IsEnabledProperty, false);
		staticResourceExtension26.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 5];
		array27[0] = settingsButton;
		array27[1] = grid3;
		array27[2] = grid4;
		array27[3] = grid5;
		array27[4] = dTCv3Setup;
		object obj39;
		xamlServiceProvider30.Add(typeFromHandle26, obj39 = new SimpleValueTargetProvider(array27, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj39);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj39);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(206, 21)));
		object obj40 = staticResourceExtension53.ProvideValue(xamlServiceProvider30);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj40 == null || !typeof(BindingBase).IsAssignableFrom(obj40.GetType())) ? obj40 : obj40);
		grid3.Children.Add(settingsButton);
		translateExtension14.Text = "dtc_btnClear";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding18);
		settingsButton2.SetValue(Grid.ColumnProperty, 1);
		settingsButton2.SetValue(VisualElement.IsEnabledProperty, false);
		staticResourceExtension27.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 5];
		array28[0] = settingsButton2;
		array28[1] = grid3;
		array28[2] = grid4;
		array28[3] = grid5;
		array28[4] = dTCv3Setup;
		object obj41;
		xamlServiceProvider31.Add(typeFromHandle27, obj41 = new SimpleValueTargetProvider(array28, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCv3Setup));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(212, 21)));
		object obj42 = staticResourceExtension54.ProvideValue(xamlServiceProvider31);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj42 == null || !typeof(BindingBase).IsAssignableFrom(obj42.GetType())) ? obj42 : obj42);
		grid3.Children.Add(settingsButton2);
		grid4.Children.Add(grid3);
		activityFrame.SetValue(Grid.RowProperty, 1);
		activityFrame.SetValue(View.MarginProperty, new Thickness(0.0));
		activityFrame.SetValue(VisualElement.InputTransparentProperty, true);
		bindingExtension12.Path = "IsBusy";
		bindingExtension12.TypedBinding = new TypedBinding<DTCv2Model, bool>((DTCv2Model P_0) => (P_0 != null) ? (P_0.IsBusy, true) : default((bool, bool)), (DTCv2Model P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsBusy = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "IsBusy")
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
		activityFrame.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		bindingExtension13.Path = "StatusText";
		bindingExtension13.TypedBinding = new TypedBinding<DTCv2Model, string>((DTCv2Model P_0) => (P_0 != null) ? (P_0.StatusText, true) : default((string, bool)), (DTCv2Model P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StatusText = P_1;
			}
		}, new Tuple<Func<DTCv2Model, object>, string>[1]
		{
			new Tuple<Func<DTCv2Model, object>, string>((DTCv2Model P_0) => P_0, "StatusText")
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
		activityFrame.SetBinding(ActivityFrame.TextProperty, typedBinding13);
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid4.Children.Add(activityFrame);
		grid5.Children.Add(grid4);
		complexAdViewV.SetValue(Grid.RowProperty, 1);
		grid5.Children.Add(complexAdViewV);
		dTCv3Setup.SetValue(ContentPage.ContentProperty, grid5);
	}
}
