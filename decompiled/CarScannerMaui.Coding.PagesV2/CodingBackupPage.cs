using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Coding.PagesV2;

[XamlFilePath("Coding\\PagesV2\\CodingBackupPage.xaml")]
public class CodingBackupPage : ContentPage
{
	private bool loaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry searchBar;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelOptions;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox swSkipItemsWithTheSameData;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox swShowHidden;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnShowLog;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Editor logEditor;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnRestore;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnShowHide;

	public CodingBackupModel Model { get; } = new CodingBackupModel();

	public CodingBackupPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingBackupPage.xaml.cs", 10);
		InitializeComponent();
		ToolbarItem item = new ToolbarItem("", "toolbar_settings.png", () =>
		{
			panelOptions.IsVisible = !panelOptions.IsVisible;
		});
		ToolbarItems.Add(new ToolbarItem("", "toolbar_checked.png", () =>
		{
			foreach (CodingLogItem visibleItem in Model.VisibleItems)
			{
				visibleItem.Selected = true;
			}
			UpdateRestoreButton();
		}));
		ToolbarItems.Add(new ToolbarItem("", "toolbar_unchecked.png", () =>
		{
			foreach (CodingLogItem visibleItem2 in Model.VisibleItems)
			{
				visibleItem2.Selected = false;
			}
			UpdateRestoreButton();
		}));
		ToolbarItems.Add(item);
	}

	private void btnShowLog_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnShowLog_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingBackupPage.xaml.cs", 43);
		logEditor.IsVisible = !logEditor.IsVisible;
	}

	private async void btnShowHide_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnShowHide_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingBackupPage.xaml.cs", 50);
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		activityFrame.IsVisible = true;
		cv.IsEnabled = false;
		btnRestore.IsEnabled = false;
		btnShowHide.IsEnabled = false;
		foreach (CodingLogItem item in Model.VisibleItems.Where((CodingLogItem codingLogItem) => codingLogItem.Selected))
		{
			item.IsVisible = !item.IsVisible;
			item.Selected = false;
		}
		await Task.Run(() =>
		{
			CodingLogItem.SaveLogItems(Model.RawItems);
		});
		await Model.Load();
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		activityFrame.IsVisible = false;
		cv.IsEnabled = true;
		btnRestore.IsEnabled = true;
		btnShowHide.IsEnabled = true;
	}

	private async void ContentPage_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingBackupPage.xaml.cs", 73);
		if (!loaded)
		{
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			activityFrame.IsVisible = true;
			await Model.Load();
			BindingContext = Model;
			activityFrame.IsVisible = false;
			loaded = true;
		}
	}

	private void item_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("item_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingBackupPage.xaml.cs", 87);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: CodingLogItem bindingContext })
		{
			bindingContext.Selected = !bindingContext.Selected;
			UpdateRestoreButton();
		}
	}

	private void UpdateRestoreButton()
	{
		LifecycleLogger.LogFire("UpdateRestoreButton", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingBackupPage.xaml.cs", 97);
		if (Model.VisibleItems.Any((CodingLogItem codingLogItem) => codingLogItem.Selected))
		{
			btnRestore.IsEnabled = true;
			btnShowHide.IsEnabled = true;
		}
		else
		{
			btnRestore.IsEnabled = false;
			btnShowHide.IsEnabled = false;
		}
	}

	private async void btnRestore_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnRestore_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingBackupPage.xaml.cs", 112);
		bool skipWithTheSameData = swSkipItemsWithTheSameData.Value;
		activityFrame.IsVisible = true;
		btnRestore.IsEnabled = false;
		cv.IsEnabled = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		CodingLogItem[] selected = (from codingLogItem2 in Model.VisibleItems
			where codingLogItem2.Selected
			orderby codingLogItem2.Timestamp descending
			select codingLogItem2).ToArray();
		for (int i2 = 0; i2 < selected.Length; i2++)
		{
			CodingLogItem codingBackupItem = selected[i2];
			string step_string = string.Format(Translate.GetString("coding_progress_step"), i2 + 1, selected.Length);
			step_string = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + step_string + "\n" + codingBackupItem.Title;
			ICodingContainer container = codingBackupItem.Type switch
			{
				CodingLogItem.CodingTypes.KWP2000 => codingBackupItem.ToKWP2000Coding(), 
				CodingLogItem.CodingTypes.TOYOTA => codingBackupItem.ToToyotaCoding(), 
				CodingLogItem.CodingTypes.UDS => codingBackupItem.ToUDSCoding(), 
				CodingLogItem.CodingTypes.HyundaiKiaUDS => codingBackupItem.ToHyundaiKiaUDSCoding(), 
				CodingLogItem.CodingTypes.CustomizableCodingTemplate => codingBackupItem.ToCustomizableCodingTemplate(), 
				CodingLogItem.CodingTypes.MQBParametrizeBase => codingBackupItem.ToMQBParametrizeBase(), 
				CodingLogItem.CodingTypes.MQBCustomizableMode22Coding => codingBackupItem.ToMQBCustomizableMode22Coding(), 
				_ => codingBackupItem.ToMQBAdaptationTemplate(), 
			};
			Progress<string> progress = new Progress<string>((string text) =>
			{
				MainThreadHelper.InvokeOnMainThread(() =>
				{
					activityFrame.Text = step_string + "\n" + text;
				});
			});
			CodingRequestResult restore_result = await container.Execute(container.Password, codingBackupItem.OldData, Translate.GetString("coding_Restored") + "/" + codingBackupItem.Date, progress, null, skipWithTheSameData);
			string value = "OK";
			if (restore_result != CodingRequestResult.Success)
			{
				value = "FAIL [" + restore_result.ToString() + "]";
			}
			logEditor.Text += $"[{DateTimeNowHelper.NowSafe.TimeOfDay.ToString()}] {codingBackupItem.Title}: {value}\n";
			await App.OBDReader.DebugWrite($"\r\n[Restore: {codingBackupItem.Title} result={restore_result}]\n");
			if (restore_result == CodingRequestResult.Success)
			{
				await Task.Delay(3500);
				if (codingBackupItem.Type == CodingLogItem.CodingTypes.MQB || codingBackupItem.Type == CodingLogItem.CodingTypes.MQBParametrizeBase)
				{
					if (await container.UpdateCurrentState("") == CodingRequestResult.Success)
					{
						if (container.CurrentState == codingBackupItem.OldData)
						{
							codingBackupItem.Selected = false;
							logEditor.Text = logEditor.Text + "[" + DateTimeNowHelper.NowSafe.TimeOfDay.ToString() + "] Data verification: OK\n";
						}
						else
						{
							logEditor.Text = logEditor.Text + "[" + DateTimeNowHelper.NowSafe.TimeOfDay.ToString() + "] Data verification: ERROR [DATA MISMATCH]\n";
							await DisplayAlert(Translate.GetString("coding_Error"), container.Name + ":\nRestored, but data verification failed!\nTry again!", "OK");
						}
					}
					else
					{
						logEditor.Text = logEditor.Text + "[" + DateTimeNowHelper.NowSafe.TimeOfDay.ToString() + "] Data verification: ERROR READING\n";
						await DisplayAlert(Translate.GetString("coding_Error"), container.Name + ":\nRestored, but can't verify data!\nTry again!", "OK");
					}
				}
				else if (codingBackupItem.Type == CodingLogItem.CodingTypes.MQBParametrizeBase)
				{
					await Task.Delay(15000);
					if (await container.UpdateCurrentState(codingBackupItem.Password) == CodingRequestResult.Success)
					{
						if (container.CurrentState == codingBackupItem.OldData)
						{
							codingBackupItem.Selected = false;
							logEditor.Text = logEditor.Text + "[" + DateTimeNowHelper.NowSafe.TimeOfDay.ToString() + "] Data verification: OK\n";
						}
						else
						{
							logEditor.Text = logEditor.Text + "[" + DateTimeNowHelper.NowSafe.TimeOfDay.ToString() + "] Data verification: ERROR [DATA MISMATCH]\n";
							await DisplayAlert(Translate.GetString("coding_Error"), container.Name + ":\nRestored, but data verification failed!\nTry again!", "OK");
						}
					}
					else
					{
						logEditor.Text = logEditor.Text + "[" + DateTimeNowHelper.NowSafe.TimeOfDay.ToString() + "] Data verification: ERROR READING\n";
						await DisplayAlert(Translate.GetString("coding_Error"), container.Name + ":\nRestored, but can't verify data!\nTry again!", "OK");
					}
				}
				else
				{
					codingBackupItem.Selected = false;
				}
			}
			else
			{
				await DisplayAlert(Translate.GetString("coding_Error"), container.Name + ":\n" + MQBAdaptationTemplate.CodingRequestResultToString(restore_result), "OK");
			}
		}
		List<long> reselectAfterReloading = (from codingLogItem2 in Model.VisibleItems
			where codingLogItem2.Selected
			select codingLogItem2.Timestamp).ToList();
		await Model.Load();
		foreach (long timestamp in reselectAfterReloading)
		{
			CodingLogItem codingLogItem = Model.RawItems.FirstOrDefault((CodingLogItem codingLogItem2) => codingLogItem2.Timestamp == timestamp);
			if (codingLogItem != null)
			{
				codingLogItem.Selected = true;
			}
		}
		btnRestore.IsEnabled = true;
		cv.IsEnabled = true;
		activityFrame.IsVisible = false;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("searchBar")]
	[MemberNotNull("panelOptions")]
	[MemberNotNull("swSkipItemsWithTheSameData")]
	[MemberNotNull("swShowHidden")]
	[MemberNotNull("btnShowLog")]
	[MemberNotNull("cv")]
	[MemberNotNull("logEditor")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("btnRestore")]
	[MemberNotNull("btnShowHide")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		VagCodingPlatformToTrueConverter value = new VagCodingPlatformToTrueConverter();
		BoolConverterAlwaysTrueOnIOS value2 = new BoolConverterAlwaysTrueOnIOS();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		BindingExtension bindingExtension3 = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		Editor editor = new Editor();
		ActivityFrame activityFrame = new ActivityFrame();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		Grid grid = new Grid();
		Grid grid2 = new Grid();
		CodingBackupPage codingBackupPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(codingBackupPage = this) ?? new NameScope());
		NameScope.SetNameScope(codingBackupPage, nameScope);
		grid2.transientNamescope = nameScope;
		customEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("searchBar", (object)customEntry);
		if (customEntry.StyleId == null)
		{
			customEntry.StyleId = "searchBar";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelOptions", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "panelOptions";
		}
		settingsCheckBox.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("swSkipItemsWithTheSameData", (object)settingsCheckBox);
		if (settingsCheckBox.StyleId == null)
		{
			settingsCheckBox.StyleId = "swSkipItemsWithTheSameData";
		}
		settingsCheckBox2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("swShowHidden", (object)settingsCheckBox2);
		if (settingsCheckBox2.StyleId == null)
		{
			settingsCheckBox2.StyleId = "swShowHidden";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnShowLog", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnShowLog";
		}
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		editor.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("logEditor", (object)editor);
		if (editor.StyleId == null)
		{
			editor.StyleId = "logEditor";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		grid.transientNamescope = nameScope;
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRestore", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnRestore";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnShowHide", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnShowHide";
		}
		searchBar = customEntry;
		panelOptions = verticalStackLayout;
		swSkipItemsWithTheSameData = settingsCheckBox;
		swShowHidden = settingsCheckBox2;
		btnShowLog = settingsButton;
		cv = collectionView;
		logEditor = editor;
		this.activityFrame = activityFrame;
		btnRestore = settingsButton2;
		btnShowHide = settingsButton3;
		translateExtension.Text = "coding_History";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		codingBackupPage.SetBinding(Page.TitleProperty, binding);
		codingBackupPage.Loaded += codingBackupPage.ContentPage_Loaded;
		codingBackupPage.Resources.Add("VagCodingPlatformToTrueConverter", value);
		codingBackupPage.Resources.Add("BoolConverterAlwaysTrueOnIOS", value2);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		customEntry.SetValue(Grid.RowProperty, 0);
		staticResourceExtension.Key = "DarkInputBackground";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "DarkInputBackground"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = appThemeBindingExtension;
		array[1] = customEntry;
		array[2] = grid2;
		array[3] = codingBackupPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, codingBackupPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 13)));
		object dark = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightInputBackground";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "LightInputBackground"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = appThemeBindingExtension;
		array2[1] = customEntry;
		array2[2] = grid2;
		array2[3] = codingBackupPage;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, codingBackupPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 13)));
		object light = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(customEntry, VisualElement.BackgroundColorProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 13)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		customEntry.SetBinding(VisualElement.BackgroundColorProperty, binding2);
		customEntry.SetValue(InputView.IsSpellCheckEnabledProperty, false);
		customEntry.SetValue(Entry.IsTextPredictionEnabledProperty, false);
		customEntry.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		customEntry.SetValue(Entry.PlaceholderProperty, "\ud83d\udd0e");
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "Filter";
		bindingExtension.TypedBinding = new TypedBinding<CodingBackupModel, string>((CodingBackupModel P_0) => (P_0 != null) ? (P_0.Filter, true) : default((string, bool)), (CodingBackupModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Filter = P_1;
			}
		}, new Tuple<Func<CodingBackupModel, object>, string>[1]
		{
			new Tuple<Func<CodingBackupModel, object>, string>((CodingBackupModel P_0) => P_0, "Filter")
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
		customEntry.SetBinding(Entry.TextProperty, typedBinding);
		staticResourceExtension3.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = appThemeBindingExtension2;
		array3[1] = customEntry;
		array3[2] = grid2;
		array3[3] = codingBackupPage;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, codingBackupPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 13)));
		object dark2 = staticResourceExtension8.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension4.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = appThemeBindingExtension2;
		array4[1] = customEntry;
		array4[2] = grid2;
		array4[3] = codingBackupPage;
		object obj4;
		xamlServiceProvider5.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, codingBackupPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 13)));
		object light2 = staticResourceExtension9.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(customEntry, Entry.TextColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 13)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider6);
		customEntry.SetBinding(Entry.TextColorProperty, binding3);
		grid2.Children.Add(customEntry);
		verticalStackLayout.SetValue(Grid.RowProperty, 1);
		verticalStackLayout.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension5.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = verticalStackLayout;
		array5[1] = grid2;
		array5[2] = codingBackupPage;
		object obj5;
		xamlServiceProvider7.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, codingBackupPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 13)));
		object obj6 = staticResourceExtension10.ProvideValue(xamlServiceProvider7);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension2.Text = "coding_SkipItemsWithTheSameData";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsCheckBox.SetValue(SettingsCheckBox.ValueProperty, true);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension3.Text = "coding_BackupShowHidden";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "ShowHidden";
		bindingExtension2.TypedBinding = new TypedBinding<CodingBackupModel, bool>((CodingBackupModel P_0) => (P_0 != null) ? (P_0.ShowHidden, true) : default((bool, bool)), (CodingBackupModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowHidden = P_1;
			}
		}, new Tuple<Func<CodingBackupModel, object>, string>[1]
		{
			new Tuple<Func<CodingBackupModel, object>, string>((CodingBackupModel P_0) => P_0, "ShowHidden")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding2);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension4.Text = "coding_RestoreLog";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsButton.Tapped += codingBackupPage.btnShowLog_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		grid2.Children.Add(verticalStackLayout);
		collectionView.SetValue(Grid.RowProperty, 2);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension3.Path = "VisibleItems";
		bindingExtension3.TypedBinding = new TypedBinding<CodingBackupModel, SmartCollection<CodingLogItem>>((CodingBackupModel P_0) => (P_0 != null) ? (P_0.VisibleItems, true) : default((SmartCollection<CodingLogItem>, bool)), (CodingBackupModel P_0, SmartCollection<CodingLogItem> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VisibleItems = P_1;
			}
		}, new Tuple<Func<CodingBackupModel, object>, string>[1]
		{
			new Tuple<Func<CodingBackupModel, object>, string>((CodingBackupModel P_0) => P_0, "VisibleItems")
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
		object[] array6 = new object[0 + 4];
		array6[0] = dataTemplate;
		array6[1] = collectionView;
		array6[2] = grid2;
		array6[3] = codingBackupPage;
		object[] parentValues = array6;
		CodingBackupPage root = codingBackupPage;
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
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			Span span4 = new Span();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			Span span5 = new Span();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			Span span6 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			BindingExtension bindingExtension8 = new BindingExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			BindingExtension bindingExtension10 = new BindingExtension();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			BindingExtension bindingExtension11 = new BindingExtension();
			TranslateExtension translateExtension7 = new TranslateExtension();
			Label label4 = new Label();
			BindingExtension bindingExtension12 = new BindingExtension();
			Entry entry = new Entry();
			StackLayout stackLayout = new StackLayout();
			StackLayout stackLayout2 = new StackLayout();
			StackLayout stackLayout3 = new StackLayout();
			BindingExtension bindingExtension13 = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			Grid grid3 = new Grid();
			Grid grid4 = new Grid();
			NameScope nameScope92 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope92);
			tapGestureRecognizer.transientNamescope = nameScope92;
			stackLayout3.transientNamescope = nameScope92;
			label.transientNamescope = nameScope92;
			formattedString.transientNamescope = nameScope92;
			span.transientNamescope = nameScope92;
			span2.transientNamescope = nameScope92;
			span3.transientNamescope = nameScope92;
			label2.transientNamescope = nameScope92;
			formattedString2.transientNamescope = nameScope92;
			span4.transientNamescope = nameScope92;
			span5.transientNamescope = nameScope92;
			span6.transientNamescope = nameScope92;
			label3.transientNamescope = nameScope92;
			stackLayout2.transientNamescope = nameScope92;
			stackLayout.transientNamescope = nameScope92;
			label4.transientNamescope = nameScope92;
			entry.transientNamescope = nameScope92;
			((INameScope)nameScope92).RegisterName("entryPassword", (object)entry);
			if (entry.StyleId == null)
			{
				entry.StyleId = "entryPassword";
			}
			checkBox.transientNamescope = nameScope92;
			grid3.transientNamescope = nameScope92;
			grid4.SetValue(View.MarginProperty, new Thickness(0.0, 2.0));
			staticResourceExtension11.Key = "HorizontalPagePadding";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "HorizontalPagePadding"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length;
			object[] array7 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array7, 1, length);
			array7[0] = grid4;
			object obj7;
			xamlServiceProvider8.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array7, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[6] { nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 25)));
			object obj8 = staticResourceExtension20.ProvideValue(xamlServiceProvider8);
			grid4.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(Thickness)obj8) : obj8);
			grid4.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid4.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			tapGestureRecognizer.Tapped += root.item_Tapped;
			grid4.GestureRecognizers.Add(tapGestureRecognizer);
			stackLayout3.SetValue(Grid.RowProperty, 0);
			stackLayout3.SetValue(Grid.ColumnProperty, 0);
			stackLayout3.SetValue(StackLayout.OrientationProperty, StackOrientation.Vertical);
			span.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
			bindingExtension4.Path = "Title";
			bindingExtension4.TypedBinding = new TypedBinding<CodingLogItem, string>((CodingLogItem P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), (CodingLogItem P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Title = P_1;
				}
			}, new Tuple<Func<CodingLogItem, object>, string>[1]
			{
				new Tuple<Func<CodingLogItem, object>, string>((CodingLogItem P_0) => P_0, "Title")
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
			span.SetBinding(Span.TextProperty, typedBinding4);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, ": ");
			formattedString.Spans.Add(span2);
			bindingExtension5.Path = "UserFriendlyValue";
			bindingExtension5.TypedBinding = new TypedBinding<CodingLogItem, string>((CodingLogItem P_0) => (P_0 != null) ? (P_0.UserFriendlyValue, true) : default((string, bool)), (CodingLogItem P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.UserFriendlyValue = P_1;
				}
			}, new Tuple<Func<CodingLogItem, object>, string>[1]
			{
				new Tuple<Func<CodingLogItem, object>, string>((CodingLogItem P_0) => P_0, "UserFriendlyValue")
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
			span3.SetBinding(Span.TextProperty, typedBinding5);
			formattedString.Spans.Add(span3);
			label.SetValue(Label.FormattedTextProperty, formattedString);
			stackLayout3.Children.Add(label);
			staticResourceExtension12.Key = "SmallFontSize";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "SmallFontSize"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length2;
			object[] array8 = new object[(length2 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array8, 5, length2);
			array8[0] = span4;
			array8[1] = formattedString2;
			array8[2] = label2;
			array8[3] = stackLayout3;
			array8[4] = grid4;
			object obj9;
			xamlServiceProvider9.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array8, Span.FontSizeProperty, new NameScope[10] { nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 47)));
			object obj10 = staticResourceExtension21.ProvideValue(xamlServiceProvider9);
			span4.SetValue(Span.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			bindingExtension6.Path = "Date";
			bindingExtension6.TypedBinding = new TypedBinding<CodingLogItem, string>((CodingLogItem P_0) => (P_0 != null) ? (P_0.Date, true) : default((string, bool)), null, new Tuple<Func<CodingLogItem, object>, string>[1]
			{
				new Tuple<Func<CodingLogItem, object>, string>((CodingLogItem P_0) => P_0, "Date")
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
			span4.SetBinding(Span.TextProperty, typedBinding6);
			formattedString2.Spans.Add(span4);
			staticResourceExtension13.Key = "SmallFontSize";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "SmallFontSize"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length3;
			object[] array9 = new object[(length3 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array9, 5, length3);
			array9[0] = span5;
			array9[1] = formattedString2;
			array9[2] = label2;
			array9[3] = stackLayout3;
			array9[4] = grid4;
			object obj11;
			xamlServiceProvider10.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array9, Span.FontSizeProperty, new NameScope[10] { nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 47)));
			object obj12 = staticResourceExtension22.ProvideValue(xamlServiceProvider10);
			span5.SetValue(Span.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			span5.SetValue(Span.TextProperty, " / VIN:");
			formattedString2.Spans.Add(span5);
			staticResourceExtension14.Key = "SmallFontSize";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "SmallFontSize"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length4;
			object[] array10 = new object[(length4 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array10, 5, length4);
			array10[0] = span6;
			array10[1] = formattedString2;
			array10[2] = label2;
			array10[3] = stackLayout3;
			array10[4] = grid4;
			object obj13;
			xamlServiceProvider11.Add(typeFromHandle9, obj13 = new SimpleValueTargetProvider(array10, Span.FontSizeProperty, new NameScope[10] { nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 47)));
			object obj14 = staticResourceExtension23.ProvideValue(xamlServiceProvider11);
			span6.SetValue(Span.FontSizeProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(double)obj14) : obj14);
			bindingExtension7.Path = "VIN";
			bindingExtension7.TypedBinding = new TypedBinding<CodingLogItem, string>((CodingLogItem P_0) => (P_0 != null) ? (P_0.VIN, true) : default((string, bool)), (CodingLogItem P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.VIN = P_1;
				}
			}, new Tuple<Func<CodingLogItem, object>, string>[1]
			{
				new Tuple<Func<CodingLogItem, object>, string>((CodingLogItem P_0) => P_0, "VIN")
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
			span6.SetBinding(Span.TextProperty, typedBinding7);
			formattedString2.Spans.Add(span6);
			label2.SetValue(Label.FormattedTextProperty, formattedString2);
			stackLayout3.Children.Add(label2);
			staticResourceExtension15.Key = "SmallFontSize";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "SmallFontSize"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length5;
			object[] array11 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array11, 3, length5);
			array11[0] = label3;
			array11[1] = stackLayout3;
			array11[2] = grid4;
			object obj15;
			xamlServiceProvider12.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array11, Label.FontSizeProperty, new NameScope[8] { nameScope92, nameScope92, nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 33)));
			object obj16 = staticResourceExtension24.ProvideValue(xamlServiceProvider12);
			label3.SetValue(Label.FontSizeProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? ((object)(double)obj16) : obj16);
			bindingExtension8.Mode = BindingMode.OneTime;
			bindingExtension8.Path = "HasAdditionalGeneratedInfo";
			bindingExtension8.TypedBinding = new TypedBinding<CodingLogItem, bool>((CodingLogItem P_0) => (P_0 != null) ? (P_0.HasAdditionalGeneratedInfo, true) : default((bool, bool)), null, null);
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
			bindingExtension9.Mode = BindingMode.OneTime;
			bindingExtension9.Path = "AdditionalGeneratedInfo";
			bindingExtension9.TypedBinding = new TypedBinding<CodingLogItem, string>((CodingLogItem P_0) => (P_0 != null) ? (P_0.AdditionalGeneratedInfo, true) : default((string, bool)), null, null);
			bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
			bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
			bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
			bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
			bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
			bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
			bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
			bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
			BindingBase typedBinding9 = bindingExtension9.TypedBinding;
			label3.SetBinding(Label.TextProperty, typedBinding9);
			stackLayout3.Children.Add(label3);
			staticResourceExtension16.Key = "VagCodingPlatformToTrueConverter";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "VagCodingPlatformToTrueConverter"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length6;
			object[] array12 = new object[(length6 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array12, 4, length6);
			array12[0] = bindingExtension10;
			array12[1] = stackLayout2;
			array12[2] = stackLayout3;
			array12[3] = grid4;
			object obj17;
			xamlServiceProvider13.Add(typeFromHandle11, obj17 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(96, 42)));
			object converter = staticResourceExtension25.ProvideValue(xamlServiceProvider13);
			bindingExtension10.Converter = (IValueConverter)converter;
			bindingExtension10.Path = ".";
			bindingExtension10.TypedBinding = new TypedBinding<CodingLogItem, CodingLogItem>((CodingLogItem P_0) => (P_0, true), null, null);
			bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
			bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
			bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
			bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
			bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
			bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
			bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
			bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
			BindingBase typedBinding10 = bindingExtension10.TypedBinding;
			stackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
			stackLayout2.SetValue(StackLayout.OrientationProperty, StackOrientation.Vertical);
			bindingExtension11.Mode = BindingMode.OneWay;
			staticResourceExtension17.Key = "BoolConverterAlwaysTrueOnIOS";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "BoolConverterAlwaysTrueOnIOS"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length7;
			object[] array13 = new object[(length7 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array13, 5, length7);
			array13[0] = bindingExtension11;
			array13[1] = stackLayout;
			array13[2] = stackLayout2;
			array13[3] = stackLayout3;
			array13[4] = grid4;
			object obj18;
			xamlServiceProvider14.Add(typeFromHandle12, obj18 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[10] { nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 46)));
			object converter2 = staticResourceExtension26.ProvideValue(xamlServiceProvider14);
			bindingExtension11.Converter = (IValueConverter)converter2;
			bindingExtension11.Path = "Selected";
			bindingExtension11.TypedBinding = new TypedBinding<CodingLogItem, bool>((CodingLogItem P_0) => (P_0 != null) ? (P_0.Selected, true) : default((bool, bool)), null, new Tuple<Func<CodingLogItem, object>, string>[1]
			{
				new Tuple<Func<CodingLogItem, object>, string>((CodingLogItem P_0) => P_0, "Selected")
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
			stackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
			stackLayout.SetValue(StackLayout.OrientationProperty, StackOrientation.Horizontal);
			translateExtension7.Text = "coding_Password";
			BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
			label4.SetBinding(Label.TextProperty, binding9);
			label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			stackLayout.Children.Add(label4);
			bindingExtension12.Mode = BindingMode.TwoWay;
			bindingExtension12.Path = "Password";
			bindingExtension12.TypedBinding = new TypedBinding<CodingLogItem, string>((CodingLogItem P_0) => (P_0 != null) ? (P_0.Password, true) : default((string, bool)), (CodingLogItem P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Password = P_1;
				}
			}, new Tuple<Func<CodingLogItem, object>, string>[1]
			{
				new Tuple<Func<CodingLogItem, object>, string>((CodingLogItem P_0) => P_0, "Password")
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
			entry.SetBinding(Entry.TextProperty, typedBinding12);
			entry.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			entry.SetValue(VisualElement.WidthRequestProperty, 100.0);
			stackLayout.Children.Add(entry);
			stackLayout2.Children.Add(stackLayout);
			stackLayout3.Children.Add(stackLayout2);
			grid4.Children.Add(stackLayout3);
			checkBox.SetValue(Grid.RowProperty, 0);
			checkBox.SetValue(Grid.ColumnProperty, 1);
			checkBox.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension13.Mode = BindingMode.TwoWay;
			bindingExtension13.Path = "Selected";
			bindingExtension13.TypedBinding = new TypedBinding<CodingLogItem, bool>((CodingLogItem P_0) => (P_0 != null) ? (P_0.Selected, true) : default((bool, bool)), (CodingLogItem P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Selected = P_1;
				}
			}, new Tuple<Func<CodingLogItem, object>, string>[1]
			{
				new Tuple<Func<CodingLogItem, object>, string>((CodingLogItem P_0) => P_0, "Selected")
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
			checkBox.SetBinding(CheckBox.IsCheckedProperty, typedBinding13);
			checkBox.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
			grid4.Children.Add(checkBox);
			grid3.SetValue(Grid.RowProperty, 1);
			grid3.SetValue(Grid.ColumnProperty, 0);
			grid3.SetValue(Grid.ColumnSpanProperty, 2);
			grid3.SetValue(View.MarginProperty, new Thickness(5.0, 3.0));
			staticResourceExtension18.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length8;
			object[] array14 = new object[(length8 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array14, 3, length8);
			array14[0] = appThemeBindingExtension3;
			array14[1] = grid3;
			array14[2] = grid4;
			object obj19;
			xamlServiceProvider15.Add(typeFromHandle13, obj19 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope92, nameScope92, nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj19);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj19);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(120, 29)));
			object dark3 = staticResourceExtension27.ProvideValue(xamlServiceProvider15);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension19.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length9;
			object[] array15 = new object[(length9 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array15, 3, length9);
			array15[0] = appThemeBindingExtension3;
			array15[1] = grid3;
			array15[2] = grid4;
			object obj20;
			xamlServiceProvider16.Add(typeFromHandle14, obj20 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope92, nameScope92, nameScope92, nameScope92, nameScope64, nameScope58, nameScope13, nameScope2 }, root));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj20);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj20);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(120, 29)));
			object light3 = staticResourceExtension28.ProvideValue(xamlServiceProvider16);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			xamlServiceProvider17.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(120, 29)));
			BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider17);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding10);
			grid3.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid4.Children.Add(grid3);
			return grid4;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid2.Children.Add(collectionView);
		editor.SetValue(Grid.RowProperty, 2);
		editor.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid2.Children.Add(editor);
		activityFrame.SetValue(Grid.RowProperty, 2);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid2.Children.Add(activityFrame);
		grid.SetValue(Grid.RowProperty, 3);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		translateExtension5.Text = "coding_Restore";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsButton2.SetValue(Grid.ColumnProperty, 0);
		settingsButton2.SetValue(VisualElement.IsEnabledProperty, false);
		settingsButton2.Tapped += codingBackupPage.btnRestore_Tapped;
		grid.Children.Add(settingsButton2);
		translateExtension6.Text = "coding_ShowHide";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsButton3.SetValue(Grid.ColumnProperty, 1);
		settingsButton3.SetValue(VisualElement.IsEnabledProperty, false);
		settingsButton3.Tapped += codingBackupPage.btnShowHide_Tapped;
		grid.Children.Add(settingsButton3);
		grid2.Children.Add(grid);
		codingBackupPage.SetValue(ContentPage.ContentProperty, grid2);
	}
}
