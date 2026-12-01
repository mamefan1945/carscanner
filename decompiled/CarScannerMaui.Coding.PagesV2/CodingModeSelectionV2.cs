using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Coding.PagesV2;

[XamlFilePath("Coding\\PagesV2\\CodingModeSelectionV2.xaml")]
public class CodingModeSelectionV2 : ContentPagePlus
{
	private bool warningShowed;

	private CodingListModel codingModel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPagePlus page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbNotSupportedYet;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnBackup;

	public CodingModeSelectionV2()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingModeSelectionV2.xaml.cs", 13);
		InitializeComponent();
		if ((SharedSettings.Current.SelectedBrand == "Lada" || SharedSettings.Current.SelectedBrand == "Лада" || SharedSettings.Current.SelectedBrand == "VAZ" || SharedSettings.Current.SelectedBrand == "ВАЗ") && (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName.ToUpperInvariant() == "RU" || Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName.ToUpperInvariant() == "RU"))
		{
			lbNotSupportedYet.Text = "Кодирование не поддерживается Вашим автомобилем, либо Ваш адаптер не поддерживает кодирование.\nПоддерживаемые автомобили ВАЗ/Лада: Vesta и X-Ray (в части блоков Renault). Все остальные модели ВАЗ/Лада не поддерживаются для кодирования.\nДля кодирования на Vesta/X-Ray нужен адаптер с реальной поддержкой всех команд ELM327 версии 1.3a или выше\nPS. Пожалуйста, не надо присылать мне скриншоты из ELM327 Identifier. Это совершенно бесполезное приложение, которое производители плохих адаптеров давно научились обходить. А если вы мне не верите - занимайтесь кодированием через ELM Identifier, флаг вам в руки :)";
		}
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingModeSelectionV2.xaml.cs", 33);
		CarPlayManager.Instance?.HideNonDismissableAlert();
		return base.OnBackButtonPressed();
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingModeSelectionV2.xaml.cs", 39);
		CarPlayManager.Instance?.DisplayNonDismissableAlert(Translate.GetString("carPlay_NotAvailableInCoding"));
		if (warningShowed)
		{
			return;
		}
		warningShowed = true;
		codingModel = new CodingListModel();
		BindingContext = codingModel;
		if (!(await DisplayAlert(Translate.GetString("common_WARNING"), Translate.GetString("coding_WarningText") + "\n" + codingModel.WarningSpecific, Translate.GetString("common_Agree"), Translate.GetString("common_Cancel"))))
		{
			await AppNavigation.GoBackAsync();
		}
		else if (codingModel.IsPlatformSelectorVisible)
		{
			if (string.IsNullOrEmpty(SharedSettings.Current.CodingLastPlatformSelected))
			{
				ValueItemWithTranslation valueItemWithTranslation = codingModel.Platforms.FirstOrDefault();
				if (valueItemWithTranslation != null)
				{
					SharedSettings.Current.CodingLastPlatformSelected = valueItemWithTranslation.Value;
					codingModel.CurrentPlatform = valueItemWithTranslation;
					activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
					activityFrame.IsVisible = true;
					await codingModel.LoadEasyCodingCollection(BuildProgress());
					activityFrame.IsVisible = false;
				}
				await SelectPlatform();
			}
			else
			{
				ValueItemWithTranslation valueItemWithTranslation2 = codingModel.Platforms.FirstOrDefault((ValueItemWithTranslation valueItemWithTranslation3) => valueItemWithTranslation3.Value == SharedSettings.Current.CodingLastPlatformSelected);
				if (valueItemWithTranslation2 != null)
				{
					codingModel.CurrentPlatform = valueItemWithTranslation2;
				}
				activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
				activityFrame.IsVisible = true;
				await codingModel.LoadEasyCodingCollection(BuildProgress());
				activityFrame.IsVisible = false;
			}
		}
		else
		{
			activityFrame.IsVisible = true;
			await codingModel.LoadEasyCodingCollection(BuildProgress());
			if (codingModel.Groups.Count == 0)
			{
				lbNotSupportedYet.IsVisible = true;
				cv.IsVisible = false;
			}
			activityFrame.IsVisible = false;
		}
	}

	private async Task SelectPlatform()
	{
		LifecycleLogger.LogFire("SelectPlatform", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingModeSelectionV2.xaml.cs", 104);
		TaskCompletionSource tcs = new TaskCompletionSource();
		ItemWithValueSelectorPageNavigationArgs argument = new ItemWithValueSelectorPageNavigationArgs(Translate.GetString("coding_vag_choose_platform"), codingModel.Platforms, null, (ValueItemWithTranslation selected_item) =>
		{
			SharedSettings.Current.CodingLastPlatformSelected = selected_item.Value;
			codingModel.CurrentPlatform = selected_item;
			tcs.TrySetResult();
		});
		await AppNavigation.GoToAsync(AppRoutes.Coding.ItemWithValueSelectorPage, argument);
		IsEnabled = true;
		await tcs.Task;
		IsEnabled = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		activityFrame.IsVisible = true;
		await codingModel.LoadEasyCodingCollection(BuildProgress());
		cv.BindingContext = codingModel;
		activityFrame.IsVisible = false;
		IsEnabled = true;
	}

	private IProgress<string> BuildProgress()
	{
		return new Progress<string>((string str) =>
		{
			MainThread.InvokeOnMainThreadAsync(() =>
			{
				activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + str;
			});
		});
	}

	private async void platformSelector_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("platformSelector_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingModeSelectionV2.xaml.cs", 142);
		await SelectPlatform();
	}

	private async void groupItem_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("groupItem_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingModeSelectionV2.xaml.cs", 148);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: CodingGroupCollection bindingContext })
		{
			codingModel.SetGroup(bindingContext.Group);
			await AppNavigation.GoToAsync(AppRoutes.Coding.CodingListPageV2, new CodingListPageV2NavigationArgs(codingModel, bindingContext.Name));
		}
	}

	private async void btnBackup_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnBackup_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingModeSelectionV2.xaml.cs", 158);
		await AppNavigation.GoToAsync(AppRoutes.Coding.CodingBackupPage);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("cv")]
	[MemberNotNull("lbNotSupportedYet")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("btnBackup")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		LabelWithBorder labelWithBorder = new LabelWithBorder();
		BindingExtension bindingExtension3 = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Label label = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label2 = new Label();
		BindingExtension bindingExtension4 = new BindingExtension();
		Label label3 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		CollectionView collectionView = new CollectionView();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label4 = new Label();
		ActivityFrame activityFrame = new ActivityFrame();
		TranslateExtension translateExtension5 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		CodingModeSelectionV2 codingModeSelectionV;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(codingModeSelectionV = this) ?? new NameScope());
		NameScope.SetNameScope(codingModeSelectionV, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)codingModeSelectionV);
		if (codingModeSelectionV.StyleId == null)
		{
			codingModeSelectionV.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		labelWithBorder.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbNotSupportedYet", (object)label4);
		if (label4.StyleId == null)
		{
			label4.StyleId = "lbNotSupportedYet";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBackup", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnBackup";
		}
		page = codingModeSelectionV;
		cv = collectionView;
		lbNotSupportedYet = label4;
		this.activityFrame = activityFrame;
		btnBackup = settingsButton;
		translateExtension.Text = "main_btnCoding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		codingModeSelectionV.SetBinding(Page.TitleProperty, binding);
		codingModeSelectionV.Loaded += codingModeSelectionV.page_Loaded;
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		labelWithBorder.SetValue(Grid.RowProperty, 0);
		labelWithBorder.SetValue(View.MarginProperty, new Thickness(10.0, 2.0));
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "IsPlatformSelectorVisible";
		bindingExtension.TypedBinding = new TypedBinding<CodingListModel, bool>((CodingListModel P_0) => (P_0 != null) ? (P_0.IsPlatformSelectorVisible, true) : default((bool, bool)), null, new Tuple<Func<CodingListModel, object>, string>[1]
		{
			new Tuple<Func<CodingListModel, object>, string>((CodingListModel P_0) => P_0, "IsPlatformSelectorVisible")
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
		labelWithBorder.SetBinding(VisualElement.IsVisibleProperty, typedBinding);
		labelWithBorder.Tapped += codingModeSelectionV.platformSelector_Tapped;
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "CurrentPlatform.Title";
		bindingExtension2.TypedBinding = new TypedBinding<CodingListModel, string>((CodingListModel P_0) =>
		{
			object obj5 = P_0;
			if (obj5 != null)
			{
				obj5 = ((CodingListModel)obj5).CurrentPlatform;
				if (obj5 != null)
				{
					return (((ValueItemWithTranslation)obj5).Title, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<CodingListModel, object>, string>[2]
		{
			new Tuple<Func<CodingListModel, object>, string>((CodingListModel P_0) => P_0, "CurrentPlatform"),
			new Tuple<Func<CodingListModel, object>, string>((CodingListModel P_0) => P_0.CurrentPlatform, "Title")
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
		labelWithBorder.SetBinding(LabelWithBorder.TextProperty, typedBinding2);
		grid.Children.Add(labelWithBorder);
		collectionView.SetValue(Grid.RowProperty, 1);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "Groups";
		bindingExtension3.TypedBinding = new TypedBinding<CodingListModel, ObservableCollection<CodingGroupCollection>>((CodingListModel P_0) => (P_0 != null) ? (P_0.Groups, true) : default((ObservableCollection<CodingGroupCollection>, bool)), null, new Tuple<Func<CodingListModel, object>, string>[1]
		{
			new Tuple<Func<CodingListModel, object>, string>((CodingListModel P_0) => P_0, "Groups")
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
		object[] array = new object[0 + 4];
		array[0] = dataTemplate;
		array[1] = collectionView;
		array[2] = grid;
		array[3] = codingModeSelectionV;
		object[] parentValues = array;
		CodingModeSelectionV2 root = codingModeSelectionV;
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
			BindingExtension bindingExtension5 = new BindingExtension();
			SettingsAction settingsAction = new SettingsAction();
			NameScope value = new NameScope();
			NameScope.SetNameScope(settingsAction, value);
			bindingExtension5.Path = "Name";
			bindingExtension5.TypedBinding = new TypedBinding<CodingGroupCollection, string>((CodingGroupCollection P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<CodingGroupCollection, object>, string>[1]
			{
				new Tuple<Func<CodingGroupCollection, object>, string>((CodingGroupCollection P_0) => P_0, "Name")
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
			settingsAction.SetBinding(SettingsItemBase.TitleProperty, typedBinding5);
			settingsAction.SetValue(View.MarginProperty, new Thickness(0.0, 2.0));
			settingsAction.Tapped += root.groupItem_Tapped;
			return settingsAction;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		translateExtension2.Text = "common_WARNING";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		staticResourceExtension.Key = "DarkError";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 6];
		array2[0] = appThemeBindingExtension;
		array2[1] = label;
		array2[2] = verticalStackLayout;
		array2[3] = collectionView;
		array2[4] = grid;
		array2[5] = codingModeSelectionV;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingModeSelectionV));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 25)));
		object dark = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightError";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = appThemeBindingExtension;
		array3[1] = label;
		array3[2] = verticalStackLayout;
		array3[3] = collectionView;
		array3[4] = grid;
		array3[5] = codingModeSelectionV;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingModeSelectionV));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 25)));
		object light = staticResourceExtension5.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 25)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		label.SetBinding(Label.TextColorProperty, binding3);
		verticalStackLayout.Children.Add(label);
		label2.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
		translateExtension3.Text = "coding_WarningText";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout.Children.Add(label2);
		label3.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "WarningSpecific";
		bindingExtension4.TypedBinding = new TypedBinding<CodingListModel, string>((CodingListModel P_0) => (P_0 != null) ? (P_0.WarningSpecific, true) : default((string, bool)), null, new Tuple<Func<CodingListModel, object>, string>[1]
		{
			new Tuple<Func<CodingListModel, object>, string>((CodingListModel P_0) => P_0, "WarningSpecific")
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
		label3.SetBinding(Label.TextProperty, typedBinding4);
		verticalStackLayout.Children.Add(label3);
		collectionView.SetValue(StructuredItemsView.FooterProperty, verticalStackLayout);
		grid.Children.Add(collectionView);
		label4.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("false"));
		translateExtension4.Text = "coding_CarNotSupported";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding5);
		grid.Children.Add(label4);
		activityFrame.SetValue(Grid.RowProperty, 1);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		translateExtension5.Text = "coding_History";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsButton.SetValue(Grid.RowProperty, 2);
		staticResourceExtension3.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = settingsButton;
		array4[1] = grid;
		array4[2] = codingModeSelectionV;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, codingModeSelectionV));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 13)));
		object obj4 = staticResourceExtension6.ProvideValue(xamlServiceProvider4);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		settingsButton.Tapped += codingModeSelectionV.btnBackup_Tapped;
		grid.Children.Add(settingsButton);
		codingModeSelectionV.SetValue(ContentPage.ContentProperty, grid);
	}
}
