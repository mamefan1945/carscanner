using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Garage;
using CarScannerMaui.Navigation;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsGarage.xaml")]
public class SettingsGarage : ContentPage
{
	private ToolbarItem btnAdd;

	private bool btnApplyTapped;

	private volatile LoadStateEnum _loadState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ScrollView scrollView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout stack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApply;

	public GarageModel Model { get; set; }

	public SettingsGarage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 14);
		Model = new GarageModel();
		InitializeComponent();
		btnAdd = new ToolbarItem("", "toolbar_add.png", btnAdd_Tapped);
		ToolbarItems.Add(btnAdd);
	}

	private async void btnAdd_Tapped()
	{
		string carName = await DisplayPromptAsync(Translate.GetString("garagePage_CarName"), "", "OK", Translate.GetString("common_Cancel"), null, -1, null, Translate.GetString("garagePage_MY_CAR"));
		if (string.IsNullOrEmpty(carName))
		{
			return;
		}
		if (!IsNameUnique(carName, null))
		{
			await DisplayAlert(Translate.GetString("garagePage_WrongCarName"), Translate.GetString("garagePage_CarWithSameNameExists"), "OK");
			return;
		}
		string value = await DisplayPromptAsync(Translate.GetString("garagePage_CarYear"), "", "OK", Translate.GetString("common_Cancel"), null, -1, Keyboard.Numeric, DateTime.Now.Year.ToString());
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		if (int.TryParse(value, out var result))
		{
			activityFrame.IsVisible = true;
			await Model.AddNewCar(carName, result);
			activityFrame.IsVisible = false;
			IView view = stack.Children.LastOrDefault();
			if (view != null)
			{
				await scrollView.ScrollToAsync(view as Element, ScrollToPosition.MakeVisible, animated: true);
			}
		}
		else
		{
			await DisplayAlert(Translate.GetString("common_Error"), Translate.GetString("garagePage_WrongYearFormat"), "OK");
		}
	}

	private bool IsNameUnique(string name, MyCar currentCar)
	{
		if (Model.Cars.Where((MyCar myCar) => myCar != currentCar).Any((MyCar myCar) => myCar.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase)))
		{
			return false;
		}
		return true;
	}

	private async void btnApply_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnApply_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 66);
		if (btnApplyTapped)
		{
			return;
		}
		try
		{
			btnApplyTapped = true;
			if (Model.CurrentCar == null)
			{
				await DisplayAlert(Translate.GetString("common_Error"), "No car selected", "OK");
				return;
			}
			LifecycleLogger.Log($"SettingsGarage.btnApply_Tapped: selectedCarId={Model.CurrentCar.Id}, selectedCarName={Model.CurrentCar.Name}, currentSettingsCarId={SharedSettings.Current.CurrentCarId}", "btnApply_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 78, writeToLog: true);
			if (Model.CurrentCar.Id == SharedSettings.Current.CurrentCarId)
			{
				LifecycleLogger.Log("SettingsGarage.btnApply_Tapped: selected car already current, pop to root", "btnApply_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 84, writeToLog: true);
				await AppNavigation.GoToRootAsync();
				return;
			}
			activityFrame.IsVisible = true;
			stack.IsEnabled = false;
			await Task.Delay(50);
			var (flag2, text2) = await Model.ApplyToSettings(Model.CurrentCar);
			LifecycleLogger.Log($"SettingsGarage.btnApply_Tapped: ApplyToSettings result={flag2}, err={text2}, new SharedSettings.CurrentCarId={SharedSettings.Current.CurrentCarId}", "btnApply_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 97, writeToLog: true);
			if (!flag2)
			{
				await DisplayAlert(Translate.GetString("common_Error"), text2 ?? "", "OK");
				return;
			}
			await AppNavigation.GoToRootAsync();
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log(ex.ToString(), "btnApply_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 110, writeToLog: true);
			App.OBDReader?.DebugWrite($"\r\n[SettingsGarage->btnApplyTapped Exception: {ex}]");
			await DisplayAlert(Translate.GetString("common_Error"), ex.Message, "OK");
		}
		finally
		{
			stack.IsEnabled = true;
			await Task.Delay(500);
			btnApplyTapped = false;
			activityFrame.IsVisible = false;
		}
	}

	private async void SettingsCheckBox_LongPressed(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsCheckBox_LongPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 125);
		if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext }) || !(bindingContext is MyCar car))
		{
			return;
		}
		string act_del = Translate.GetString("common_Delete");
		string act_rename = Translate.GetString("common_Rename");
		string act_year = Translate.GetString("garagePage_ChangeYear");
		string text = await this.DisplayActionSheetCustom(new string[3] { act_rename, act_year, act_del });
		if (text == act_del)
		{
			if (car.Id == SharedSettings.Current.CurrentCarId)
			{
				await DisplayAlert(Translate.GetString("common_Error"), Translate.GetString("garagePage_CantDeleteCurrentCar"), "OK");
			}
			else if (await DisplayAlert(Translate.GetString("garagePage_DeleteCarTitle"), car.Name, "OK", Translate.GetString("common_Cancel")))
			{
				await Model.DeleteCar(car);
			}
		}
		else if (text == act_rename)
		{
			string text2 = await DisplayPromptAsync(Translate.GetString("garagePage_CarName"), "", "OK", Translate.GetString("common_Cancel"), null, -1, null, car.Name);
			if (!string.IsNullOrEmpty(text2))
			{
				if (!IsNameUnique(text2, null))
				{
					await DisplayAlert(Translate.GetString("garagePage_WrongCarName"), Translate.GetString("garagePage_CarWithSameNameExists"), "OK");
					return;
				}
				car.Name = text2;
				await Model.UpdateCarNameOrYear(car);
			}
		}
		else
		{
			if (!(text == act_year))
			{
				return;
			}
			string value = await DisplayPromptAsync(Translate.GetString("garagePage_CarYear"), "", "OK", Translate.GetString("common_Cancel"), null, -1, Keyboard.Numeric, DateTime.Now.Year.ToString());
			if (!string.IsNullOrEmpty(value))
			{
				if (int.TryParse(value, out var result))
				{
					car.Year = result;
					await Model.UpdateCarNameOrYear(car);
				}
				else
				{
					await DisplayAlert(Translate.GetString("common_Error"), Translate.GetString("garagePage_WrongYearFormat"), "OK");
				}
			}
		}
	}

	private void SettingsRadioItem_Tapped(object sender, EventArgs e)
	{
		if (!(sender is SettingsRadioItem settingsRadioItem))
		{
			return;
		}
		settingsRadioItem.IsSelected = true;
		Model.CurrentCar = settingsRadioItem.BindingContext as MyCar;
		if (Model.CurrentCar != null)
		{
			LifecycleLogger.Log($"SettingsGarage.SettingsRadioItem_Tapped: selected {Model.CurrentCar.Name} #{Model.CurrentCar.Id}", "SettingsRadioItem_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 187, writeToLog: true);
		}
		foreach (IView child in stack.Children)
		{
			if (child is SettingsRadioItem settingsRadioItem2 && settingsRadioItem2 != settingsRadioItem)
			{
				settingsRadioItem2.IsSelected = false;
			}
		}
	}

	private async void ContentPage_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 207);
		if (_loadState != LoadStateEnum.NotLoaded)
		{
			return;
		}
		_loadState = LoadStateEnum.Loading;
		activityFrame.IsVisible = true;
		await Task.Delay(100);
		try
		{
			await Model.Initialize();
			rootStack.BindingContext = Model;
			LifecycleLogger.Log($"SettingsGarage.ContentPage_Loaded: Cars.Count={Model.Cars.Count}, CurrentCar={((Model.CurrentCar == null) ? "null" : (Model.CurrentCar.Name + " #" + Model.CurrentCar.Id))}", "ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 218, writeToLog: true);
			foreach (IView child in stack.Children)
			{
				if (child is SettingsRadioItem { BindingContext: MyCar bindingContext } settingsRadioItem && Model.CurrentCar != null && bindingContext.Id == Model.CurrentCar.Id)
				{
					settingsRadioItem.IsSelected = true;
					LifecycleLogger.Log($"SettingsGarage.ContentPage_Loaded: selected UI item id={bindingContext.Id}, name={bindingContext.Name}", "ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 230, writeToLog: true);
					await scrollView.ScrollToAsync(settingsRadioItem, ScrollToPosition.MakeVisible, animated: false);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log(ex.ToString(), "ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsGarage.xaml.cs", 241, writeToLog: true);
		}
		finally
		{
			activityFrame.IsVisible = false;
		}
		_loadState = LoadStateEnum.LoadFinished;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("scrollView")]
	[MemberNotNull("rootStack")]
	[MemberNotNull("stack")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("btnApply")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		SettingsGarage settingsGarage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsGarage = this) ?? new NameScope());
		NameScope.SetNameScope(settingsGarage, nameScope);
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("scrollView", (object)scrollView);
		if (scrollView.StyleId == null)
		{
			scrollView.StyleId = "scrollView";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootStack", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "rootStack";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("stack", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "stack";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApply", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnApply";
		}
		this.scrollView = scrollView;
		rootStack = verticalStackLayout2;
		stack = verticalStackLayout;
		this.activityFrame = activityFrame;
		btnApply = settingsButton;
		translateExtension.Text = "main_btnGarage";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsGarage.SetBinding(Page.TitleProperty, binding);
		settingsGarage.Loaded += settingsGarage.ContentPage_Loaded;
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout2;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = settingsGarage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsGarage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 53)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "Cars";
		bindingExtension.TypedBinding = new TypedBinding<GarageModel, ObservableCollection<MyCar>>((GarageModel P_0) => (P_0 != null) ? (P_0.Cars, true) : default((ObservableCollection<MyCar>, bool)), null, new Tuple<Func<GarageModel, object>, string>[1]
		{
			new Tuple<Func<GarageModel, object>, string>((GarageModel P_0) => P_0, "Cars")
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
		verticalStackLayout.SetBinding(BindableLayout.ItemsSourceProperty, typedBinding);
		staticResourceExtension2.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = verticalStackLayout;
		array2[1] = verticalStackLayout2;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = settingsGarage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsGarage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 21)));
		object obj4 = staticResourceExtension5.ProvideValue(xamlServiceProvider2);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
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
		object[] array3 = new object[0 + 6];
		array3[0] = dataTemplate;
		array3[1] = verticalStackLayout;
		array3[2] = verticalStackLayout2;
		array3[3] = scrollView;
		array3[4] = grid;
		array3[5] = settingsGarage;
		object[] parentValues = array3;
		SettingsGarage root = settingsGarage;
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
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
			NameScope value = new NameScope();
			NameScope.SetNameScope(settingsRadioItem, value);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "Name";
			bindingExtension2.TypedBinding = new TypedBinding<MyCar, string>((MyCar P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<MyCar, object>, string>[1]
			{
				new Tuple<Func<MyCar, object>, string>((MyCar P_0) => P_0, "Name")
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
			settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, typedBinding2);
			settingsRadioItem.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 4.0));
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "Year";
			bindingExtension3.TypedBinding = new TypedBinding<MyCar, int>((MyCar P_0) => (P_0 != null) ? (P_0.Year, true) : default((int, bool)), null, new Tuple<Func<MyCar, object>, string>[1]
			{
				new Tuple<Func<MyCar, object>, string>((MyCar P_0) => P_0, "Year")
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
			settingsRadioItem.SetBinding(SettingsItemBase.DescriptionProperty, typedBinding3);
			settingsRadioItem.LongPressed += root.SettingsCheckBox_LongPressed;
			settingsRadioItem.Tapped += root.SettingsRadioItem_Tapped;
			return settingsRadioItem;
		};
		verticalStackLayout.SetValue(BindableLayout.ItemTemplateProperty, dataTemplate);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		scrollView.Content = verticalStackLayout2;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		grid.Children.Add(activityFrame);
		translateExtension2.Text = "common_Apply";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension3.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = settingsButton;
		array4[1] = grid;
		array4[2] = settingsGarage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsGarage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 13)));
		object obj6 = staticResourceExtension6.ProvideValue(xamlServiceProvider3);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton.Tapped += settingsGarage.btnApply_Tapped;
		grid.Children.Add(settingsButton);
		settingsGarage.SetValue(ContentPage.ContentProperty, grid);
	}
}
