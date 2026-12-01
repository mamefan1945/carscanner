using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using MR.Gestures;
using Newtonsoft.Json;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsSensorsList.xaml")]
public class SettingsSensorsList : Microsoft.Maui.Controls.ContentPage, IQueryAttributable
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.ContentPage me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView collectionView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnExport;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnImport;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnTestSupported;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnEnableAllSensors;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetRoles;

	internal PidListModel Model { get; private set; }

	public SettingsSensorsList()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 19);
		Content = new Microsoft.Maui.Controls.ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 39);
			InitializeComponent();
			if (Model.IsEnableButtonVisible)
			{
				collectionView.ItemTemplate = (DataTemplate)Resources["nonEditablePIDWithEnableButton"];
			}
			if (Model.IsDisableButtonVisible)
			{
				collectionView.ItemTemplate = (DataTemplate)Resources["nonEditablePIDWithDisableButton"];
			}
			BindingContext = Model;
			if (Model.DisplayExportImport)
			{
				ToolbarItems.Add(new ToolbarItem("", "toolbar_add.png", AddNewPid));
			}
			if (Model.IsDeleteAllButtonVisible)
			{
				ToolbarItem item = new ToolbarItem("", "toolbar_recycle.png", DeletaAllCustomSensors);
				ToolbarItems.Add(item);
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		if (wasLoaded)
		{
			base.OnSizeAllocated(width, height);
			collectionView.InvalidateMeasure();
			foreach (Microsoft.Maui.Controls.Grid item in collectionView.GetVisualTreeDescendants().OfType<Microsoft.Maui.Controls.Grid>())
			{
				item.InvalidateMeasure();
			}
		}
		if (!wasLoaded)
		{
			return;
		}
		base.OnSizeAllocated(width, height);
		collectionView.InvalidateMeasure();
		foreach (MR.Gestures.Grid item2 in collectionView.GetVisualTreeDescendants().OfType<MR.Gestures.Grid>())
		{
			item2.InvalidateMeasure();
		}
	}

	private async void DeletaAllCustomSensors()
	{
		LifecycleLogger.LogFire("DeletaAllCustomSensors", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 97);
		if (await DisplayAlert(Translate.GetString("settingsSensors_DeleteAllCustomTitle"), "", "OK", Translate.GetString("common_Cancel")))
		{
			CustomPIDViewModel.CurrentCustom.PidCollection.Clear();
			CustomPIDViewModel.CurrentCustom.Save();
			LiveDataPIDModel.UpdatePIDCollection(App.OBDReader);
			Model.Clear();
		}
	}

	private void AddNewPid()
	{
		LifecycleLogger.LogFire("AddNewPid", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 109);
		CustomPID customPID = new CustomPID("New sensor", "", "", "", "A", UnitsHelper.Units.None, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.Formula, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false);
		CustomPIDViewModel.CurrentCustom.PidCollection.Add(customPID);
		CustomPIDViewModel.CurrentCustom.Save();
		LiveDataPIDModel.AddPid(customPID, checkIfAlreadyContains: false);
		CustomPIDViewModel.EnsureUniqueIds();
		Model.Add(customPID);
		collectionView.ScrollTo(customPID, ScrollToPosition.Start);
	}

	private async void GridNonEditable_LongPressed(object sender, LongPressEventArgs e)
	{
		LifecycleLogger.LogFire("GridNonEditable_LongPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 128);
	}

	private async void GridEditable_LongPressed(object sender, LongPressEventArgs e)
	{
		LifecycleLogger.LogFire("GridEditable_LongPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 134);
		if (!(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext }) || !(bindingContext is CustomPID cpid))
		{
			return;
		}
		string s_copy = App.LocalizationManager["common_Copy"];
		string s_remove = App.LocalizationManager["common_Remove"];
		string text = await this.DisplayActionSheetCustom(App.LocalizationManager["common_SelectAction"], App.LocalizationManager["common_Cancel"], null, s_copy, s_remove);
		if (text == s_copy)
		{
			CustomPID customPID = JsonConvert.DeserializeObject<CustomPID>(JsonConvert.SerializeObject(cpid));
			if (customPID != null)
			{
				customPID.Name += " (1)";
				int num = 1001;
				try
				{
					num = CustomPIDViewModel.CurrentCustom.PidCollection.Max((CustomPID customPID2) => customPID2.Id);
				}
				catch (Exception)
				{
				}
				SharedSettings.Current.CustomPidLastId = num;
				customPID.Id = num;
				CustomPIDViewModel.CurrentCustom.PidCollection.Add(customPID);
				CustomPIDViewModel.EnsureUniqueIds();
				CustomPIDViewModel.CurrentCustom.Save();
				Model.Add(customPID);
				collectionView.ScrollTo(cpid, ScrollToPosition.Start);
			}
		}
		if (text == s_remove)
		{
			Model.Remove(cpid);
			CustomPIDViewModel.CurrentCustom.PidCollection.Remove(cpid);
			CustomPIDViewModel.CurrentCustom.Save();
		}
	}

	private async void GridNonEditable_Tapped(object sender, TapEventArgs e)
	{
		LifecycleLogger.LogFire("GridNonEditable_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 177);
		if (sender is BindableObject { BindingContext: not null, BindingContext: IPID bindingContext })
		{
			collectionView.IsEnabled = false;
			await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsPidOverridePage, new SettingsPidOverrideNavigationArgs(bindingContext));
			collectionView.IsEnabled = true;
		}
	}

	private async void GridEditable_Tapped(object sender, TapEventArgs e)
	{
		LifecycleLogger.LogFire("GridEditable_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 191);
		if (sender is BindableObject { BindingContext: not null, BindingContext: CustomPID bindingContext })
		{
			collectionView.IsEnabled = false;
			await AppNavigation.GoToAsync(AppRoutes.Settings.CustomPIDEditor, new CustomPidEditorNavigationArgs(bindingContext));
			collectionView.IsEnabled = true;
		}
	}

	private void Grid_Down(object sender, DownUpEventArgs e)
	{
		LifecycleLogger.LogFire("Grid_Down", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 202);
		if (sender is MR.Gestures.Grid grid && SharedSettings.Current.UIAnimations)
		{
			try
			{
				grid.ScaleTo(0.95, 100u).TimeoutAfter(TimeSpan.FromMilliseconds(150L));
			}
			catch (Exception)
			{
				grid.Scale = 0.95;
			}
		}
	}

	private void Grid_Up(object sender, DownUpEventArgs e)
	{
		LifecycleLogger.LogFire("Grid_Up", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 222);
		if (sender is MR.Gestures.Grid grid && SharedSettings.Current.UIAnimations)
		{
			try
			{
				grid.ScaleTo(1.0, 50u).TimeoutAfter(TimeSpan.FromMilliseconds(100L));
			}
			catch (Exception)
			{
				grid.Scale = 1.0;
			}
		}
	}

	private void btnEnable_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnEnable_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 243);
		if (sender is Microsoft.Maui.Controls.Button { BindingContext: not null, BindingContext: CustomPID bindingContext } button)
		{
			button.IsEnabled = false;
			CustomPIDViewModel.CurrentProfile.PidCollection.Add(bindingContext);
			CustomPIDViewModel.DisabledProfile.PidCollection.Remove(bindingContext);
			CustomPIDViewModel.CurrentProfile.Save();
			CustomPIDViewModel.DisabledProfile.Save();
			Model.Remove(bindingContext);
			button.IsEnabled = true;
		}
	}

	private void btnDisable_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnDisable_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 259);
		if (sender is Microsoft.Maui.Controls.Button { BindingContext: not null, BindingContext: CustomPID bindingContext } button)
		{
			button.IsEnabled = false;
			CustomPIDViewModel.CurrentProfile.PidCollection.Remove(bindingContext);
			CustomPIDViewModel.DisabledProfile.PidCollection.Add(bindingContext);
			CustomPIDViewModel.CurrentProfile.Save();
			CustomPIDViewModel.DisabledProfile.Save();
			Model.Remove(bindingContext);
			button.IsEnabled = true;
		}
	}

	private async void btnExport_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnExport_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 275);
		string cacheDirectory = FileSystem.CacheDirectory;
		string path = "custompids.csp";
		string text = Path.Combine(cacheDirectory, path);
		string value = JsonConvert.SerializeObject(CustomPIDViewModel.CurrentCustom.PidCollection);
		try
		{
			using StreamWriter streamWriter = new StreamWriter(text, append: false, Encoding.UTF8);
			streamWriter.WriteLine(value);
			streamWriter.Flush();
		}
		catch (Exception)
		{
		}
		try
		{
			await Share.RequestAsync(new ShareFileRequest
			{
				Title = "Custom PIDs",
				File = new ShareFile(text)
			});
		}
		catch (Exception)
		{
		}
	}

	private async void btnImport_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnImport_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 309);
		try
		{
			FileResult fileResult = await FilePicker.PickAsync();
			if (fileResult == null)
			{
				return;
			}
			if (fileResult.FileName.EndsWith("csp", StringComparison.OrdinalIgnoreCase))
			{
				using (Stream stream = await fileResult.OpenReadAsync())
				{
					using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
					foreach (CustomPID pid in JsonConvert.DeserializeObject<List<CustomPID>>(streamReader.ReadToEnd()))
					{
						if (pid.Id <= 1000000 || pid.Id >= 10000000)
						{
							pid.Id = -1000;
						}
						CustomPID customPID = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault((CustomPID customPID2) => customPID2.Id == pid.Id);
						if (customPID != null)
						{
							CustomPIDViewModel.CurrentCustom.PidCollection.Remove(customPID);
						}
						CustomPIDViewModel.CurrentCustom.PidCollection.Add(pid);
						if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
						{
							LiveDataPIDModel.AddPid(pid, checkIfAlreadyContains: false);
						}
					}
					CustomPIDViewModel.CurrentCustom.Save();
					CustomPIDViewModel.EnsureUniqueIds();
					foreach (CustomPID item in CustomPIDViewModel.CurrentCustom.PidCollection)
					{
						try
						{
							item.ReloadFormula();
						}
						catch (Exception)
						{
						}
					}
					Model.UpdatePidsList(CustomPIDViewModel.CurrentCustom.PidCollection);
					return;
				}
			}
			if (!fileResult.FileName.EndsWith("csv", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			using (FileStream stream2 = File.OpenRead(fileResult.FullPath))
			{
				foreach (CustomPID item2 in CSVLoader.LoadFromCSV(stream2))
				{
					CustomPIDViewModel.CurrentCustom.PidCollection.Add(item2);
				}
			}
			CustomPIDViewModel.CurrentCustom.Save();
			foreach (CustomPID item3 in CustomPIDViewModel.CurrentCustom.PidCollection)
			{
				try
				{
					item3.ReloadFormula();
				}
				catch (Exception)
				{
				}
			}
			Model.UpdatePidsList(CustomPIDViewModel.CurrentCustom.PidCollection);
		}
		catch (Exception)
		{
		}
	}

	private async void btnTestSupported_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnTestSupported_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensorsList.xaml.cs", 389);
		SharedSettings.Current.ShouldCheckProfilePIDs = true;
		await DisplayAlert(Translate.GetString("settingsSensors_TestSupported"), Translate.GetString("settingsSensors_TestSupportedScheduled_Text"), "OK");
	}

	private async void btnResetRoles_Tapped(object sender, EventArgs e)
	{
		if (await DisplayAlert(Translate.GetString("settingsSensors_ResetRolesQuestion"), "", "OK", Translate.GetString("common_Cancel")))
		{
			PIDOverrideDictionary.Instance.Clear();
			PIDOverrideDictionary.Instance.Save();
			App.OBDReader.CurrentCarData.InitializeCalculatedPIDs();
			List<PID> list = new List<PID>();
			list.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => (pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status) && !pID.Command.StartsWith("09") && !pID.Command.StartsWith("1A") && pID.Role != Roles.None));
			list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
			list.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
			Model.UpdatePidsList(list);
		}
	}

	private void btnEnableAllSensors_Tapped(object sender, EventArgs e)
	{
		foreach (CustomPID item in CustomPIDViewModel.DisabledProfile.PidCollection)
		{
			CustomPIDViewModel.CurrentProfile.PidCollection.Add(item);
		}
		CustomPIDViewModel.DisabledProfile.PidCollection.Clear();
		CustomPIDViewModel.DisabledProfile.Save();
		CustomPIDViewModel.CurrentProfile.Save();
		App.OBDReader.CurrentCarData.InitializeCalculatedPIDs();
		if (Model.ModelType == PidListModel.PidListModelTypes.ProfileAll)
		{
			Model.UpdatePidsList(CustomPIDViewModel.CurrentProfile.PidCollection);
		}
		else if (Model.ModelType == PidListModel.PidListModelTypes.ProfileDisabled)
		{
			Model.UpdatePidsList(CustomPIDViewModel.DisabledProfile.PidCollection);
		}
		else if (Model.ModelType == PidListModel.PidListModelTypes.ProfileActive)
		{
			Model.UpdatePidsList(CustomPIDViewModel.CurrentProfile.PidCollection);
		}
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		SettingsSensorsListNavigationArgs required = NavigationArgumentReader.GetRequired<SettingsSensorsListNavigationArgs>(query);
		Model = required.Model;
		Title = Model.Title;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("collectionView")]
	[MemberNotNull("btnExport")]
	[MemberNotNull("btnImport")]
	[MemberNotNull("btnTestSupported")]
	[MemberNotNull("btnEnableAllSensors")]
	[MemberNotNull("btnResetRoles")]
	private void InitializeComponent()
	{
		BindingExtension bindingExtension = new BindingExtension();
		SkipCyclesIntToPriorityStringConverter value = new SkipCyclesIntToPriorityStringConverter();
		PidToUnitsTitleConverter value2 = new PidToUnitsTitleConverter();
		BoolToNegativeConverter value3 = new BoolToNegativeConverter();
		UnitsToStringConverter value4 = new UnitsToStringConverter();
		EnumValueToTrueConverter value5 = new EnumValueToTrueConverter();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		DataTemplate dataTemplate3 = new DataTemplate();
		DataTemplate dataTemplate4 = new DataTemplate();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		PIDItemDataTemplateSelector pIDItemDataTemplateSelector = new PIDItemDataTemplateSelector();
		BindingExtension bindingExtension2 = new BindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		CollectionView collectionView = new CollectionView();
		TranslateExtension translateExtension = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		SettingsButton settingsButton5 = new SettingsButton();
		Microsoft.Maui.Controls.Grid grid = new Microsoft.Maui.Controls.Grid();
		Microsoft.Maui.Controls.Grid grid2 = new Microsoft.Maui.Controls.Grid();
		SettingsSensorsList settingsSensorsList;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsSensorsList = this) ?? new NameScope());
		NameScope.SetNameScope(settingsSensorsList, nameScope);
		((INameScope)nameScope).RegisterName("me", (object)settingsSensorsList);
		if (settingsSensorsList.StyleId == null)
		{
			settingsSensorsList.StyleId = "me";
		}
		grid2.transientNamescope = nameScope;
		customEntry.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("collectionView", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "collectionView";
		}
		grid.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnExport", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnExport";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnImport", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnImport";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnTestSupported", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnTestSupported";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnEnableAllSensors", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnEnableAllSensors";
		}
		settingsButton5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetRoles", (object)settingsButton5);
		if (settingsButton5.StyleId == null)
		{
			settingsButton5.StyleId = "btnResetRoles";
		}
		me = settingsSensorsList;
		this.collectionView = collectionView;
		btnExport = settingsButton;
		btnImport = settingsButton2;
		btnTestSupported = settingsButton3;
		btnEnableAllSensors = settingsButton4;
		btnResetRoles = settingsButton5;
		bindingExtension.Path = "Title";
		bindingExtension.TypedBinding = new TypedBinding<PidListModel, string>((PidListModel P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), (PidListModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Title = P_1;
			}
		}, new Tuple<Func<PidListModel, object>, string>[1]
		{
			new Tuple<Func<PidListModel, object>, string>((PidListModel P_0) => P_0, "Title")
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
		settingsSensorsList.SetBinding(Page.TitleProperty, typedBinding);
		settingsSensorsList.SetValue(Page.PaddingProperty, new Thickness(5.0, 0.0));
		settingsSensorsList.Resources.Add("SkipCyclesIntToPriorityStringConverter", value);
		settingsSensorsList.Resources.Add("PidToUnitsTitleConverter", value2);
		settingsSensorsList.Resources.Add("BoolToNegativeConverter", value3);
		settingsSensorsList.Resources.Add("UnitsToStringConverter", value4);
		settingsSensorsList.Resources.Add("EnumValueToTrueConverter", value5);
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
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = settingsSensorsList;
		object[] parentValues = array;
		SettingsSensorsList root = settingsSensorsList;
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
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			BindingExtension bindingExtension10 = new BindingExtension();
			DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
			Span span = new Span();
			BindingExtension bindingExtension11 = new BindingExtension();
			Span span2 = new Span();
			Span span3 = new Span();
			TranslateExtension translateExtension6 = new TranslateExtension();
			Span span4 = new Span();
			BindingExtension bindingExtension12 = new BindingExtension();
			Span span5 = new Span();
			Span span6 = new Span();
			BindingExtension bindingExtension13 = new BindingExtension();
			Span span7 = new Span();
			Span span8 = new Span();
			TranslateExtension translateExtension7 = new TranslateExtension();
			Span span9 = new Span();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			BindingExtension bindingExtension14 = new BindingExtension();
			Span span10 = new Span();
			FormattedString formattedString = new FormattedString();
			Microsoft.Maui.Controls.Label label2 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			BindingExtension bindingExtension15 = new BindingExtension();
			DynamicResourceExtension dynamicResourceExtension3 = new DynamicResourceExtension();
			BindingExtension bindingExtension16 = new BindingExtension();
			BindingExtension bindingExtension17 = new BindingExtension();
			Microsoft.Maui.Controls.Label label3 = new Microsoft.Maui.Controls.Label();
			DynamicResourceExtension dynamicResourceExtension4 = new DynamicResourceExtension();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			BindingExtension bindingExtension18 = new BindingExtension();
			BindingExtension bindingExtension19 = new BindingExtension();
			Microsoft.Maui.Controls.Label label4 = new Microsoft.Maui.Controls.Label();
			Microsoft.Maui.Controls.StackLayout stackLayout = new Microsoft.Maui.Controls.StackLayout();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			BindingExtension bindingExtension20 = new BindingExtension();
			DynamicResourceExtension dynamicResourceExtension5 = new DynamicResourceExtension();
			TranslateExtension translateExtension8 = new TranslateExtension();
			Span span11 = new Span();
			BindingExtension bindingExtension21 = new BindingExtension();
			Span span12 = new Span();
			Span span13 = new Span();
			TranslateExtension translateExtension9 = new TranslateExtension();
			Span span14 = new Span();
			BindingExtension bindingExtension22 = new BindingExtension();
			Span span15 = new Span();
			Span span16 = new Span();
			BindingExtension bindingExtension23 = new BindingExtension();
			Span span17 = new Span();
			Span span18 = new Span();
			BindingExtension bindingExtension24 = new BindingExtension();
			Span span19 = new Span();
			Span span20 = new Span();
			BindingExtension bindingExtension25 = new BindingExtension();
			Span span21 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Microsoft.Maui.Controls.Label label5 = new Microsoft.Maui.Controls.Label();
			Microsoft.Maui.Controls.StackLayout stackLayout2 = new Microsoft.Maui.Controls.StackLayout();
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
			BindingExtension bindingExtension26 = new BindingExtension();
			DynamicResourceExtension dynamicResourceExtension6 = new DynamicResourceExtension();
			TranslateExtension translateExtension10 = new TranslateExtension();
			Span span22 = new Span();
			BindingExtension bindingExtension27 = new BindingExtension();
			Span span23 = new Span();
			Span span24 = new Span();
			TranslateExtension translateExtension11 = new TranslateExtension();
			Span span25 = new Span();
			BindingExtension bindingExtension28 = new BindingExtension();
			Span span26 = new Span();
			FormattedString formattedString3 = new FormattedString();
			Microsoft.Maui.Controls.Label label6 = new Microsoft.Maui.Controls.Label();
			Microsoft.Maui.Controls.StackLayout stackLayout3 = new Microsoft.Maui.Controls.StackLayout();
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
			BindingExtension bindingExtension29 = new BindingExtension();
			DynamicResourceExtension dynamicResourceExtension7 = new DynamicResourceExtension();
			TranslateExtension translateExtension12 = new TranslateExtension();
			Microsoft.Maui.Controls.Label label7 = new Microsoft.Maui.Controls.Label();
			Microsoft.Maui.Controls.StackLayout stackLayout4 = new Microsoft.Maui.Controls.StackLayout();
			Microsoft.Maui.Controls.StackLayout stackLayout5 = new Microsoft.Maui.Controls.StackLayout();
			DynamicResourceExtension dynamicResourceExtension8 = new DynamicResourceExtension();
			TranslateExtension translateExtension13 = new TranslateExtension();
			Span span27 = new Span();
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
			BindingExtension bindingExtension30 = new BindingExtension();
			Span span28 = new Span();
			FormattedString formattedString4 = new FormattedString();
			Microsoft.Maui.Controls.Label label8 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Grid grid3 = new Microsoft.Maui.Controls.Grid();
			MR.Gestures.Grid grid4 = new MR.Gestures.Grid();
			NameScope nameScope108 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope108);
			label.transientNamescope = nameScope108;
			stackLayout5.transientNamescope = nameScope108;
			label2.transientNamescope = nameScope108;
			formattedString.transientNamescope = nameScope108;
			span.transientNamescope = nameScope108;
			span2.transientNamescope = nameScope108;
			span3.transientNamescope = nameScope108;
			span4.transientNamescope = nameScope108;
			span5.transientNamescope = nameScope108;
			span6.transientNamescope = nameScope108;
			span7.transientNamescope = nameScope108;
			span8.transientNamescope = nameScope108;
			span9.transientNamescope = nameScope108;
			span10.transientNamescope = nameScope108;
			stackLayout.transientNamescope = nameScope108;
			label3.transientNamescope = nameScope108;
			label4.transientNamescope = nameScope108;
			stackLayout2.transientNamescope = nameScope108;
			label5.transientNamescope = nameScope108;
			formattedString2.transientNamescope = nameScope108;
			span11.transientNamescope = nameScope108;
			span12.transientNamescope = nameScope108;
			span13.transientNamescope = nameScope108;
			span14.transientNamescope = nameScope108;
			span15.transientNamescope = nameScope108;
			span16.transientNamescope = nameScope108;
			span17.transientNamescope = nameScope108;
			span18.transientNamescope = nameScope108;
			span19.transientNamescope = nameScope108;
			span20.transientNamescope = nameScope108;
			span21.transientNamescope = nameScope108;
			stackLayout3.transientNamescope = nameScope108;
			label6.transientNamescope = nameScope108;
			formattedString3.transientNamescope = nameScope108;
			span22.transientNamescope = nameScope108;
			span23.transientNamescope = nameScope108;
			span24.transientNamescope = nameScope108;
			span25.transientNamescope = nameScope108;
			span26.transientNamescope = nameScope108;
			stackLayout4.transientNamescope = nameScope108;
			label7.transientNamescope = nameScope108;
			label8.transientNamescope = nameScope108;
			formattedString4.transientNamescope = nameScope108;
			span27.transientNamescope = nameScope108;
			span28.transientNamescope = nameScope108;
			grid3.transientNamescope = nameScope108;
			grid4.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 2.0));
			grid4.Down += root.Grid_Down;
			grid4.LongPressed += root.GridEditable_LongPressed;
			grid4.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid4.Tapped += root.GridEditable_Tapped;
			grid4.Up += root.Grid_Up;
			label.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 21)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
			((IDynamicResourceHandler)label).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension9.Mode = BindingMode.OneWay;
			bindingExtension9.Path = "Name";
			bindingExtension9.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Name")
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
			label.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding9);
			grid4.Children.Add(label);
			stackLayout5.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			bindingExtension10.Mode = BindingMode.OneWay;
			staticResourceExtension16.Key = "BoolToNegativeConverter";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "BoolToNegativeConverter"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array12 = new object[(length = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array12, 3, length);
			array12[0] = bindingExtension10;
			array12[1] = stackLayout5;
			array12[2] = grid4;
			object obj13;
			xamlServiceProvider9.Add(typeFromHandle8, obj13 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(44, 21)));
			object converter = staticResourceExtension26.ProvideValue(xamlServiceProvider9);
			bindingExtension10.Converter = (IValueConverter)converter;
			bindingExtension10.Path = "IsFormulaHidden";
			bindingExtension10.TypedBinding = new TypedBinding<CustomPID, bool>((CustomPID P_0) => (P_0 != null) ? (P_0.IsFormulaHidden, true) : default((bool, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "IsFormulaHidden")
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
			stackLayout5.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
			stackLayout5.SetValue(Microsoft.Maui.Controls.StackLayout.OrientationProperty, StackOrientation.Vertical);
			dynamicResourceExtension2.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 28)));
			DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider10);
			((IDynamicResourceHandler)label2).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource2.Key);
			span.SetValue(Span.TextProperty, "ID=");
			formattedString.Spans.Add(span);
			bindingExtension11.Mode = BindingMode.OneWay;
			bindingExtension11.Path = "Id";
			bindingExtension11.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.Id, true) : default((int, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Id")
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
			span2.SetBinding(Span.TextProperty, typedBinding11);
			formattedString.Spans.Add(span2);
			span3.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span3);
			translateExtension6.Text = "PidEditor_Header";
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
			span4.SetBinding(Span.TextProperty, binding6);
			formattedString.Spans.Add(span4);
			bindingExtension12.Mode = BindingMode.OneWay;
			bindingExtension12.Path = "Header";
			bindingExtension12.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Header, true) : default((string, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Header")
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
			span5.SetBinding(Span.TextProperty, typedBinding12);
			formattedString.Spans.Add(span5);
			span6.SetValue(Span.TextProperty, ", PID: ");
			formattedString.Spans.Add(span6);
			bindingExtension13.Mode = BindingMode.OneWay;
			bindingExtension13.Path = "Command";
			bindingExtension13.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Command, true) : default((string, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Command")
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
			span7.SetBinding(Span.TextProperty, typedBinding13);
			formattedString.Spans.Add(span7);
			span8.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span8);
			translateExtension7.Text = "PidEditor_Units";
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
			span9.SetBinding(Span.TextProperty, binding7);
			formattedString.Spans.Add(span9);
			bindingExtension14.Mode = BindingMode.OneWay;
			staticResourceExtension17.Key = "UnitsToStringConverter";
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
			{
				Key = "UnitsToStringConverter"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array13 = new object[(length2 = parentValues.Length) + 6];
			Array.Copy(parentValues, 0, array13, 6, length2);
			array13[0] = bindingExtension14;
			array13[1] = span10;
			array13[2] = formattedString;
			array13[3] = label2;
			array13[4] = stackLayout5;
			array13[5] = grid4;
			object obj14;
			xamlServiceProvider11.Add(typeFromHandle9, obj14 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[10] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 39)));
			object converter2 = staticResourceExtension27.ProvideValue(xamlServiceProvider11);
			bindingExtension14.Converter = (IValueConverter)converter2;
			bindingExtension14.Path = "Units";
			bindingExtension14.TypedBinding = new TypedBinding<CustomPID, UnitsHelper.Units>((CustomPID P_0) => (P_0 != null) ? (P_0.Units, true) : default((UnitsHelper.Units, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Units")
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
			span10.SetBinding(Span.TextProperty, typedBinding14);
			formattedString.Spans.Add(span10);
			label2.SetValue(Microsoft.Maui.Controls.Label.FormattedTextProperty, formattedString);
			stackLayout5.Children.Add(label2);
			bindingExtension15.Mode = BindingMode.OneWay;
			staticResourceExtension18.Key = "EnumValueToTrueConverter";
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
			{
				Key = "EnumValueToTrueConverter"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array14 = new object[(length3 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array14, 4, length3);
			array14[0] = bindingExtension15;
			array14[1] = stackLayout;
			array14[2] = stackLayout5;
			array14[3] = grid4;
			object obj15;
			xamlServiceProvider12.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array14, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 34)));
			object converter3 = staticResourceExtension28.ProvideValue(xamlServiceProvider12);
			bindingExtension15.Converter = (IValueConverter)converter3;
			bindingExtension15.ConverterParameter = "0";
			bindingExtension15.Path = "Type";
			bindingExtension15.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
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
			stackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
			stackLayout.SetValue(Microsoft.Maui.Controls.StackLayout.OrientationProperty, StackOrientation.Vertical);
			dynamicResourceExtension3.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 29)));
			DynamicResource dynamicResource3 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider13);
			((IDynamicResourceHandler)label3).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource3.Key);
			bindingExtension16.Mode = BindingMode.OneWay;
			bindingExtension16.Path = "IsFormulaCorrect";
			bindingExtension16.TypedBinding = new TypedBinding<CustomPID, bool>((CustomPID P_0) => (P_0 != null) ? (P_0.IsFormulaCorrect, true) : default((bool, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "IsFormulaCorrect")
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
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding16);
			bindingExtension17.Path = "Formula";
			bindingExtension17.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Formula, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Formula = P_1;
				}
			}, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Formula")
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
			label3.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding17);
			label3.SetValue(Microsoft.Maui.Controls.Label.TextColorProperty, Colors.Green);
			stackLayout.Children.Add(label3);
			dynamicResourceExtension4.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(70, 29)));
			DynamicResource dynamicResource4 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension4).ProvideValue((IServiceProvider)xamlServiceProvider14);
			((IDynamicResourceHandler)label4).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource4.Key);
			bindingExtension18.Mode = BindingMode.OneWay;
			staticResourceExtension19.Key = "BoolToNegativeConverter";
			StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
			{
				Key = "BoolToNegativeConverter"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array15 = new object[(length4 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array15, 5, length4);
			array15[0] = bindingExtension18;
			array15[1] = label4;
			array15[2] = stackLayout;
			array15[3] = stackLayout5;
			array15[4] = grid4;
			object obj16;
			xamlServiceProvider15.Add(typeFromHandle11, obj16 = new SimpleValueTargetProvider(array15, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 29)));
			object converter4 = staticResourceExtension29.ProvideValue(xamlServiceProvider15);
			bindingExtension18.Converter = (IValueConverter)converter4;
			bindingExtension18.Path = "IsFormulaCorrect";
			bindingExtension18.TypedBinding = new TypedBinding<CustomPID, bool>((CustomPID P_0) => (P_0 != null) ? (P_0.IsFormulaCorrect, true) : default((bool, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "IsFormulaCorrect")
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
			label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding18);
			bindingExtension19.Path = "Formula";
			bindingExtension19.TypedBinding = new TypedBinding<CustomPID, string>((CustomPID P_0) => (P_0 != null) ? (P_0.Formula, true) : default((string, bool)), (CustomPID P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Formula = P_1;
				}
			}, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Formula")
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
			label4.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding19);
			label4.SetValue(Microsoft.Maui.Controls.Label.TextColorProperty, Colors.Red);
			stackLayout.Children.Add(label4);
			stackLayout5.Children.Add(stackLayout);
			bindingExtension20.Mode = BindingMode.OneWay;
			staticResourceExtension20.Key = "EnumValueToTrueConverter";
			StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
			{
				Key = "EnumValueToTrueConverter"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length5;
			object[] array16 = new object[(length5 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array16, 4, length5);
			array16[0] = bindingExtension20;
			array16[1] = stackLayout2;
			array16[2] = stackLayout5;
			array16[3] = grid4;
			object obj17;
			xamlServiceProvider16.Add(typeFromHandle12, obj17 = new SimpleValueTargetProvider(array16, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 34)));
			object converter5 = staticResourceExtension30.ProvideValue(xamlServiceProvider16);
			bindingExtension20.Converter = (IValueConverter)converter5;
			bindingExtension20.ConverterParameter = "1";
			bindingExtension20.Path = "Type";
			bindingExtension20.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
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
			stackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding20);
			stackLayout2.SetValue(Microsoft.Maui.Controls.StackLayout.OrientationProperty, StackOrientation.Vertical);
			dynamicResourceExtension5.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 32)));
			DynamicResource dynamicResource5 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension5).ProvideValue((IServiceProvider)xamlServiceProvider17);
			((IDynamicResourceHandler)label5).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource5.Key);
			translateExtension8.Text = "PidEditor_Byte";
			BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
			span11.SetBinding(Span.TextProperty, binding8);
			formattedString2.Spans.Add(span11);
			span12.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
			bindingExtension21.Mode = BindingMode.OneWay;
			bindingExtension21.Path = "StartByteId";
			bindingExtension21.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.StartByteId, true) : default((int, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "StartByteId")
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
			span12.SetBinding(Span.TextProperty, typedBinding21);
			formattedString2.Spans.Add(span12);
			span13.SetValue(Span.TextProperty, ", ");
			formattedString2.Spans.Add(span13);
			translateExtension9.Text = "PidEditor_DataLength";
			BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
			span14.SetBinding(Span.TextProperty, binding9);
			formattedString2.Spans.Add(span14);
			bindingExtension22.Mode = BindingMode.OneWay;
			bindingExtension22.Path = "DataLength";
			bindingExtension22.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.DataLength, true) : default((int, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "DataLength")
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
			span15.SetBinding(Span.TextProperty, typedBinding22);
			formattedString2.Spans.Add(span15);
			span16.SetValue(Span.TextProperty, ", X*");
			formattedString2.Spans.Add(span16);
			bindingExtension23.Mode = BindingMode.OneWay;
			bindingExtension23.Path = "Multiplier";
			bindingExtension23.TypedBinding = new TypedBinding<CustomPID, double>((CustomPID P_0) => (P_0 != null) ? (P_0.Multiplier, true) : default((double, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Multiplier")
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
			span17.SetBinding(Span.TextProperty, typedBinding23);
			formattedString2.Spans.Add(span17);
			span18.SetValue(Span.TextProperty, "/");
			formattedString2.Spans.Add(span18);
			bindingExtension24.Mode = BindingMode.OneWay;
			bindingExtension24.Path = "Divider";
			bindingExtension24.TypedBinding = new TypedBinding<CustomPID, double>((CustomPID P_0) => (P_0 != null) ? (P_0.Divider, true) : default((double, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Divider")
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
			span19.SetBinding(Span.TextProperty, typedBinding24);
			formattedString2.Spans.Add(span19);
			span20.SetValue(Span.TextProperty, "+");
			formattedString2.Spans.Add(span20);
			bindingExtension25.Mode = BindingMode.OneWay;
			bindingExtension25.Path = "Offset";
			bindingExtension25.TypedBinding = new TypedBinding<CustomPID, double>((CustomPID P_0) => (P_0 != null) ? (P_0.Offset, true) : default((double, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Offset")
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
			span21.SetBinding(Span.TextProperty, typedBinding25);
			formattedString2.Spans.Add(span21);
			label5.SetValue(Microsoft.Maui.Controls.Label.FormattedTextProperty, formattedString2);
			stackLayout2.Children.Add(label5);
			stackLayout5.Children.Add(stackLayout2);
			bindingExtension26.Mode = BindingMode.OneWay;
			staticResourceExtension21.Key = "EnumValueToTrueConverter";
			StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
			{
				Key = "EnumValueToTrueConverter"
			};
			XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length6;
			object[] array17 = new object[(length6 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array17, 4, length6);
			array17[0] = bindingExtension26;
			array17[1] = stackLayout3;
			array17[2] = stackLayout5;
			array17[3] = grid4;
			object obj18;
			xamlServiceProvider18.Add(typeFromHandle13, obj18 = new SimpleValueTargetProvider(array17, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider18.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(96, 34)));
			object converter6 = staticResourceExtension31.ProvideValue(xamlServiceProvider18);
			bindingExtension26.Converter = (IValueConverter)converter6;
			bindingExtension26.ConverterParameter = "2";
			bindingExtension26.Path = "Type";
			bindingExtension26.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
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
			stackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding26);
			stackLayout3.SetValue(Microsoft.Maui.Controls.StackLayout.OrientationProperty, StackOrientation.Vertical);
			dynamicResourceExtension6.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
			xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 32)));
			DynamicResource dynamicResource6 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension6).ProvideValue((IServiceProvider)xamlServiceProvider19);
			((IDynamicResourceHandler)label6).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource6.Key);
			translateExtension10.Text = "PidEditor_Byte";
			BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
			span22.SetBinding(Span.TextProperty, binding10);
			formattedString3.Spans.Add(span22);
			bindingExtension27.Mode = BindingMode.OneWay;
			bindingExtension27.Path = "StartByteId";
			bindingExtension27.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.StartByteId, true) : default((int, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "StartByteId")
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
			span23.SetBinding(Span.TextProperty, typedBinding27);
			formattedString3.Spans.Add(span23);
			span24.SetValue(Span.TextProperty, ", ");
			formattedString3.Spans.Add(span24);
			translateExtension11.Text = "PidEditor_Bit";
			BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
			span25.SetBinding(Span.TextProperty, binding11);
			formattedString3.Spans.Add(span25);
			bindingExtension28.Mode = BindingMode.OneWay;
			bindingExtension28.Path = "Bit";
			bindingExtension28.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.Bit, true) : default((int, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Bit")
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
			span26.SetBinding(Span.TextProperty, typedBinding28);
			formattedString3.Spans.Add(span26);
			label6.SetValue(Microsoft.Maui.Controls.Label.FormattedTextProperty, formattedString3);
			stackLayout3.Children.Add(label6);
			stackLayout5.Children.Add(stackLayout3);
			bindingExtension29.Mode = BindingMode.OneWay;
			staticResourceExtension22.Key = "EnumValueToTrueConverter";
			StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
			{
				Key = "EnumValueToTrueConverter"
			};
			XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length7;
			object[] array18 = new object[(length7 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array18, 4, length7);
			array18[0] = bindingExtension29;
			array18[1] = stackLayout4;
			array18[2] = stackLayout5;
			array18[3] = grid4;
			object obj19;
			xamlServiceProvider20.Add(typeFromHandle14, obj19 = new SimpleValueTargetProvider(array18, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider20.Add(typeof(IReferenceProvider), obj19);
			xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj19);
			xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(110, 34)));
			object converter7 = staticResourceExtension32.ProvideValue(xamlServiceProvider20);
			bindingExtension29.Converter = (IValueConverter)converter7;
			bindingExtension29.ConverterParameter = "3";
			bindingExtension29.Path = "Type";
			bindingExtension29.TypedBinding = new TypedBinding<CustomPID, CustomPIDType>((CustomPID P_0) => (P_0 != null) ? (P_0.Type, true) : default((CustomPIDType, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "Type")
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
			stackLayout4.SetBinding(VisualElement.IsVisibleProperty, typedBinding29);
			stackLayout4.SetValue(Microsoft.Maui.Controls.StackLayout.OrientationProperty, StackOrientation.Vertical);
			dynamicResourceExtension7.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
			xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(111, 32)));
			DynamicResource dynamicResource7 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension7).ProvideValue((IServiceProvider)xamlServiceProvider21);
			((IDynamicResourceHandler)label7).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource7.Key);
			translateExtension12.Text = "PidEditor_IsAction";
			BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
			label7.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding12);
			stackLayout4.Children.Add(label7);
			stackLayout5.Children.Add(stackLayout4);
			grid4.Children.Add(stackLayout5);
			label8.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 2);
			dynamicResourceExtension8.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
			xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(115, 37)));
			DynamicResource dynamicResource8 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension8).ProvideValue((IServiceProvider)xamlServiceProvider22);
			((IDynamicResourceHandler)label8).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource8.Key);
			translateExtension13.Text = "PidEditor_Priority";
			BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
			span27.SetBinding(Span.TextProperty, binding13);
			formattedString4.Spans.Add(span27);
			bindingExtension30.Mode = BindingMode.OneWay;
			staticResourceExtension23.Key = "SkipCyclesIntToPriorityStringConverter";
			StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
			{
				Key = "SkipCyclesIntToPriorityStringConverter"
			};
			XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IProvideValueTarget);
			int length8;
			object[] array19 = new object[(length8 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array19, 5, length8);
			array19[0] = bindingExtension30;
			array19[1] = span28;
			array19[2] = formattedString4;
			array19[3] = label8;
			array19[4] = grid4;
			object obj20;
			xamlServiceProvider23.Add(typeFromHandle15, obj20 = new SimpleValueTargetProvider(array19, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider23.Add(typeof(IReferenceProvider), obj20);
			xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj20);
			xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 35)));
			object converter8 = staticResourceExtension33.ProvideValue(xamlServiceProvider23);
			bindingExtension30.Converter = (IValueConverter)converter8;
			bindingExtension30.Path = "SkipCycles";
			bindingExtension30.TypedBinding = new TypedBinding<CustomPID, int>((CustomPID P_0) => (P_0 != null) ? (P_0.SkipCycles, true) : default((int, bool)), null, new Tuple<Func<CustomPID, object>, string>[1]
			{
				new Tuple<Func<CustomPID, object>, string>((CustomPID P_0) => P_0, "SkipCycles")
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
			span28.SetBinding(Span.TextProperty, typedBinding30);
			formattedString4.Spans.Add(span28);
			label8.SetValue(Microsoft.Maui.Controls.Label.FormattedTextProperty, formattedString4);
			grid4.Children.Add(label8);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 3);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension24.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
			Type? typeFromHandle16 = typeof(IProvideValueTarget);
			int length9;
			object[] array20 = new object[(length9 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array20, 3, length9);
			array20[0] = appThemeBindingExtension;
			array20[1] = grid3;
			array20[2] = grid4;
			object obj21;
			xamlServiceProvider24.Add(typeFromHandle16, obj21 = new SimpleValueTargetProvider(array20, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider24.Add(typeof(IReferenceProvider), obj21);
			xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj21);
			xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(127, 21)));
			object dark = staticResourceExtension34.ProvideValue(xamlServiceProvider24);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension25.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
			Type? typeFromHandle17 = typeof(IProvideValueTarget);
			int length10;
			object[] array21 = new object[(length10 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array21, 3, length10);
			array21[0] = appThemeBindingExtension;
			array21[1] = grid3;
			array21[2] = grid4;
			object obj22;
			xamlServiceProvider25.Add(typeFromHandle17, obj22 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope20, nameScope9, nameScope2 }, root));
			xamlServiceProvider25.Add(typeof(IReferenceProvider), obj22);
			xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj22);
			xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(127, 21)));
			object light = staticResourceExtension35.ProvideValue(xamlServiceProvider25);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
			xamlServiceProvider26.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(127, 21)));
			BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider26);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding14);
			grid3.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid4.Children.Add(grid3);
			return grid4;
		};
		settingsSensorsList.Resources.Add("editablePID", dataTemplate);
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
		object[] array2 = new object[0 + 2];
		array2[0] = dataTemplate2;
		array2[1] = settingsSensorsList;
		object[] parentValues2 = array2;
		SettingsSensorsList root2 = settingsSensorsList;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope106;
			NameScope nameScope3 = _scope107;
			NameScope nameScope4 = _scope108;
			NameScope nameScope5 = _scope109;
			NameScope nameScope6 = _scope110;
			NameScope nameScope7 = _scope111;
			NameScope nameScope8 = _scope112;
			NameScope nameScope9 = _scope113;
			NameScope nameScope10 = _scope114;
			NameScope nameScope11 = _scope115;
			NameScope nameScope12 = _scope116;
			NameScope nameScope13 = _scope117;
			NameScope nameScope14 = _scope118;
			NameScope nameScope15 = _scope119;
			NameScope nameScope16 = _scope120;
			NameScope nameScope17 = _scope121;
			NameScope nameScope18 = _scope122;
			NameScope nameScope19 = _scope123;
			NameScope nameScope20 = _scope124;
			NameScope nameScope21 = _scope125;
			NameScope nameScope22 = _scope126;
			NameScope nameScope23 = _scope127;
			NameScope nameScope24 = _scope128;
			NameScope nameScope25 = _scope129;
			NameScope nameScope26 = _scope130;
			NameScope nameScope27 = _scope131;
			NameScope nameScope28 = _scope132;
			NameScope nameScope29 = _scope133;
			NameScope nameScope30 = _scope134;
			NameScope nameScope31 = _scope135;
			NameScope nameScope32 = _scope136;
			NameScope nameScope33 = _scope137;
			NameScope nameScope34 = _scope138;
			NameScope nameScope35 = _scope139;
			NameScope nameScope36 = _scope140;
			NameScope nameScope37 = _scope141;
			NameScope nameScope38 = _scope142;
			NameScope nameScope39 = _scope143;
			NameScope nameScope40 = _scope144;
			NameScope nameScope41 = _scope145;
			NameScope nameScope42 = _scope146;
			NameScope nameScope43 = _scope147;
			NameScope nameScope44 = _scope148;
			NameScope nameScope45 = _scope149;
			NameScope nameScope46 = _scope150;
			NameScope nameScope47 = _scope151;
			NameScope nameScope48 = _scope152;
			NameScope nameScope49 = _scope153;
			NameScope nameScope50 = _scope154;
			NameScope nameScope51 = _scope155;
			NameScope nameScope52 = _scope156;
			NameScope nameScope53 = _scope157;
			NameScope nameScope54 = _scope158;
			NameScope nameScope55 = _scope159;
			NameScope nameScope56 = _scope160;
			NameScope nameScope57 = _scope161;
			NameScope nameScope58 = _scope162;
			NameScope nameScope59 = _scope163;
			NameScope nameScope60 = _scope164;
			NameScope nameScope61 = _scope165;
			NameScope nameScope62 = _scope166;
			NameScope nameScope63 = _scope167;
			NameScope nameScope64 = _scope168;
			NameScope nameScope65 = _scope169;
			NameScope nameScope66 = _scope170;
			NameScope nameScope67 = _scope171;
			NameScope nameScope68 = _scope172;
			NameScope nameScope69 = _scope173;
			NameScope nameScope70 = _scope174;
			NameScope nameScope71 = _scope175;
			NameScope nameScope72 = _scope176;
			NameScope nameScope73 = _scope177;
			NameScope nameScope74 = _scope178;
			NameScope nameScope75 = _scope179;
			NameScope nameScope76 = _scope180;
			NameScope nameScope77 = _scope181;
			NameScope nameScope78 = _scope182;
			NameScope nameScope79 = _scope183;
			NameScope nameScope80 = _scope184;
			NameScope nameScope81 = _scope185;
			NameScope nameScope82 = _scope186;
			NameScope nameScope83 = _scope187;
			NameScope nameScope84 = _scope188;
			NameScope nameScope85 = _scope189;
			NameScope nameScope86 = _scope190;
			NameScope nameScope87 = _scope191;
			NameScope nameScope88 = _scope192;
			NameScope nameScope89 = _scope193;
			NameScope nameScope90 = _scope194;
			NameScope nameScope91 = _scope195;
			NameScope nameScope92 = _scope196;
			NameScope nameScope93 = _scope197;
			NameScope nameScope94 = _scope198;
			NameScope nameScope95 = _scope199;
			NameScope nameScope96 = _scope200;
			NameScope nameScope97 = _scope201;
			NameScope nameScope98 = _scope202;
			NameScope nameScope99 = _scope203;
			NameScope nameScope100 = _scope204;
			NameScope nameScope101 = _scope205;
			NameScope nameScope102 = _scope206;
			NameScope nameScope103 = _scope207;
			NameScope nameScope104 = _scope208;
			NameScope nameScope105 = _scope209;
			NameScope nameScope106 = _scope210;
			NameScope nameScope107 = _scope211;
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
			DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
			Span span = new Span();
			BindingExtension bindingExtension10 = new BindingExtension();
			Span span2 = new Span();
			Span span3 = new Span();
			TranslateExtension translateExtension6 = new TranslateExtension();
			Span span4 = new Span();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			BindingExtension bindingExtension11 = new BindingExtension();
			Span span5 = new Span();
			Span span6 = new Span();
			TranslateExtension translateExtension7 = new TranslateExtension();
			Span span7 = new Span();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			BindingExtension bindingExtension12 = new BindingExtension();
			Span span8 = new Span();
			Span span9 = new Span();
			TranslateExtension translateExtension8 = new TranslateExtension();
			Span span10 = new Span();
			BindingExtension bindingExtension13 = new BindingExtension();
			Span span11 = new Span();
			FormattedString formattedString = new FormattedString();
			Microsoft.Maui.Controls.Label label2 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Grid grid3 = new Microsoft.Maui.Controls.Grid();
			MR.Gestures.Grid grid4 = new MR.Gestures.Grid();
			NameScope nameScope108 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope108);
			label.transientNamescope = nameScope108;
			label2.transientNamescope = nameScope108;
			formattedString.transientNamescope = nameScope108;
			span.transientNamescope = nameScope108;
			span2.transientNamescope = nameScope108;
			span3.transientNamescope = nameScope108;
			span4.transientNamescope = nameScope108;
			span5.transientNamescope = nameScope108;
			span6.transientNamescope = nameScope108;
			span7.transientNamescope = nameScope108;
			span8.transientNamescope = nameScope108;
			span9.transientNamescope = nameScope108;
			span10.transientNamescope = nameScope108;
			span11.transientNamescope = nameScope108;
			grid3.transientNamescope = nameScope108;
			grid4.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 2.0));
			grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid4.Down += root2.Grid_Down;
			grid4.LongPressed += root2.GridNonEditable_LongPressed;
			grid4.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid4.Tapped += root2.GridNonEditable_Tapped;
			grid4.Up += root2.Grid_Up;
			label.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(149, 21)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
			((IDynamicResourceHandler)label).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension9.Mode = BindingMode.OneWay;
			bindingExtension9.Path = "Name";
			bindingExtension9.TypedBinding = new TypedBinding<PID, string>((PID P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Name")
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
			label.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding9);
			grid4.Children.Add(label);
			label2.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			label2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			dynamicResourceExtension2.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(155, 21)));
			DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
			((IDynamicResourceHandler)label2).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource2.Key);
			span.SetValue(Span.TextProperty, "ID=");
			formattedString.Spans.Add(span);
			bindingExtension10.Mode = BindingMode.OneWay;
			bindingExtension10.Path = "Id";
			bindingExtension10.TypedBinding = new TypedBinding<PID, int>((PID P_0) => (P_0 != null) ? (P_0.Id, true) : default((int, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Id")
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
			span2.SetBinding(Span.TextProperty, typedBinding10);
			formattedString.Spans.Add(span2);
			span3.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span3);
			translateExtension6.Text = "PidEditor_Priority";
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
			span4.SetBinding(Span.TextProperty, binding6);
			formattedString.Spans.Add(span4);
			bindingExtension11.Mode = BindingMode.OneWay;
			staticResourceExtension16.Key = "SkipCyclesIntToPriorityStringConverter";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "SkipCyclesIntToPriorityStringConverter"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array12 = new object[(length = parentValues2.Length) + 5];
			Array.Copy(parentValues2, 0, array12, 5, length);
			array12[0] = bindingExtension11;
			array12[1] = span5;
			array12[2] = formattedString;
			array12[3] = label2;
			array12[4] = grid4;
			object obj13;
			xamlServiceProvider10.Add(typeFromHandle8, obj13 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope23, nameScope9, nameScope2 }, root2));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(162, 35)));
			object converter = staticResourceExtension20.ProvideValue(xamlServiceProvider10);
			bindingExtension11.Converter = (IValueConverter)converter;
			bindingExtension11.Path = "SkipCycles";
			bindingExtension11.TypedBinding = new TypedBinding<PID, int>((PID P_0) => (P_0 != null) ? (P_0.SkipCycles, true) : default((int, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "SkipCycles")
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
			span5.SetBinding(Span.TextProperty, typedBinding11);
			formattedString.Spans.Add(span5);
			span6.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span6);
			translateExtension7.Text = "PidEditor_Units";
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
			span7.SetBinding(Span.TextProperty, binding7);
			formattedString.Spans.Add(span7);
			staticResourceExtension17.Key = "PidToUnitsTitleConverter";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "PidToUnitsTitleConverter"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array13 = new object[(length2 = parentValues2.Length) + 5];
			Array.Copy(parentValues2, 0, array13, 5, length2);
			array13[0] = bindingExtension12;
			array13[1] = span8;
			array13[2] = formattedString;
			array13[3] = label2;
			array13[4] = grid4;
			object obj14;
			xamlServiceProvider11.Add(typeFromHandle9, obj14 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope23, nameScope9, nameScope2 }, root2));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(165, 35)));
			object converter2 = staticResourceExtension21.ProvideValue(xamlServiceProvider11);
			bindingExtension12.Converter = (IValueConverter)converter2;
			bindingExtension12.Path = ".";
			bindingExtension12.TypedBinding = new TypedBinding<PID, PID>((PID P_0) => (P_0, true), null, null);
			bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
			bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
			bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
			bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
			bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
			bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
			bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
			bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
			BindingBase typedBinding12 = bindingExtension12.TypedBinding;
			span8.SetBinding(Span.TextProperty, typedBinding12);
			formattedString.Spans.Add(span8);
			span9.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span9);
			translateExtension8.Text = "PidEditor_Role";
			BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
			span10.SetBinding(Span.TextProperty, binding8);
			formattedString.Spans.Add(span10);
			bindingExtension13.Mode = BindingMode.OneWay;
			bindingExtension13.Path = "Role";
			bindingExtension13.TypedBinding = new TypedBinding<PID, Roles>((PID P_0) => (P_0 != null) ? (P_0.Role, true) : default((Roles, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Role")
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
			span11.SetBinding(Span.TextProperty, typedBinding13);
			formattedString.Spans.Add(span11);
			label2.SetValue(Microsoft.Maui.Controls.Label.FormattedTextProperty, formattedString);
			grid4.Children.Add(label2);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 2);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension18.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array14 = new object[(length3 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array14, 3, length3);
			array14[0] = appThemeBindingExtension;
			array14[1] = grid3;
			array14[2] = grid4;
			object obj15;
			xamlServiceProvider12.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope23, nameScope9, nameScope2 }, root2));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 21)));
			object dark = staticResourceExtension22.ProvideValue(xamlServiceProvider12);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension19.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array15 = new object[(length4 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array15, 3, length4);
			array15[0] = appThemeBindingExtension;
			array15[1] = grid3;
			array15[2] = grid4;
			object obj16;
			xamlServiceProvider13.Add(typeFromHandle11, obj16 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope23, nameScope9, nameScope2 }, root2));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 21)));
			object light = staticResourceExtension23.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			xamlServiceProvider14.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 21)));
			BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider14);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding9);
			grid3.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid4.Children.Add(grid3);
			return grid4;
		};
		settingsSensorsList.Resources.Add("nonEditablePID", dataTemplate2);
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
		object[] array3 = new object[0 + 2];
		array3[0] = dataTemplate3;
		array3[1] = settingsSensorsList;
		object[] parentValues3 = array3;
		SettingsSensorsList root3 = settingsSensorsList;
		dataTemplate3.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope212;
			NameScope nameScope3 = _scope213;
			NameScope nameScope4 = _scope214;
			NameScope nameScope5 = _scope215;
			NameScope nameScope6 = _scope216;
			NameScope nameScope7 = _scope217;
			NameScope nameScope8 = _scope218;
			NameScope nameScope9 = _scope219;
			NameScope nameScope10 = _scope220;
			NameScope nameScope11 = _scope221;
			NameScope nameScope12 = _scope222;
			NameScope nameScope13 = _scope223;
			NameScope nameScope14 = _scope224;
			NameScope nameScope15 = _scope225;
			NameScope nameScope16 = _scope226;
			NameScope nameScope17 = _scope227;
			NameScope nameScope18 = _scope228;
			NameScope nameScope19 = _scope229;
			NameScope nameScope20 = _scope230;
			NameScope nameScope21 = _scope231;
			NameScope nameScope22 = _scope232;
			NameScope nameScope23 = _scope233;
			NameScope nameScope24 = _scope234;
			NameScope nameScope25 = _scope235;
			NameScope nameScope26 = _scope236;
			NameScope nameScope27 = _scope237;
			NameScope nameScope28 = _scope238;
			NameScope nameScope29 = _scope239;
			NameScope nameScope30 = _scope240;
			NameScope nameScope31 = _scope241;
			NameScope nameScope32 = _scope242;
			NameScope nameScope33 = _scope243;
			NameScope nameScope34 = _scope244;
			NameScope nameScope35 = _scope245;
			NameScope nameScope36 = _scope246;
			NameScope nameScope37 = _scope247;
			NameScope nameScope38 = _scope248;
			NameScope nameScope39 = _scope249;
			NameScope nameScope40 = _scope250;
			NameScope nameScope41 = _scope251;
			NameScope nameScope42 = _scope252;
			NameScope nameScope43 = _scope253;
			NameScope nameScope44 = _scope254;
			NameScope nameScope45 = _scope255;
			NameScope nameScope46 = _scope256;
			NameScope nameScope47 = _scope257;
			NameScope nameScope48 = _scope258;
			NameScope nameScope49 = _scope259;
			NameScope nameScope50 = _scope260;
			NameScope nameScope51 = _scope261;
			NameScope nameScope52 = _scope262;
			NameScope nameScope53 = _scope263;
			NameScope nameScope54 = _scope264;
			NameScope nameScope55 = _scope265;
			NameScope nameScope56 = _scope266;
			NameScope nameScope57 = _scope267;
			NameScope nameScope58 = _scope268;
			NameScope nameScope59 = _scope269;
			NameScope nameScope60 = _scope270;
			NameScope nameScope61 = _scope271;
			NameScope nameScope62 = _scope272;
			NameScope nameScope63 = _scope273;
			NameScope nameScope64 = _scope274;
			NameScope nameScope65 = _scope275;
			NameScope nameScope66 = _scope276;
			NameScope nameScope67 = _scope277;
			NameScope nameScope68 = _scope278;
			NameScope nameScope69 = _scope279;
			NameScope nameScope70 = _scope280;
			NameScope nameScope71 = _scope281;
			NameScope nameScope72 = _scope282;
			NameScope nameScope73 = _scope283;
			NameScope nameScope74 = _scope284;
			NameScope nameScope75 = _scope285;
			NameScope nameScope76 = _scope286;
			NameScope nameScope77 = _scope287;
			NameScope nameScope78 = _scope288;
			NameScope nameScope79 = _scope289;
			NameScope nameScope80 = _scope290;
			NameScope nameScope81 = _scope291;
			NameScope nameScope82 = _scope292;
			NameScope nameScope83 = _scope293;
			NameScope nameScope84 = _scope294;
			NameScope nameScope85 = _scope295;
			NameScope nameScope86 = _scope296;
			NameScope nameScope87 = _scope297;
			NameScope nameScope88 = _scope298;
			NameScope nameScope89 = _scope299;
			NameScope nameScope90 = _scope300;
			NameScope nameScope91 = _scope301;
			NameScope nameScope92 = _scope302;
			NameScope nameScope93 = _scope303;
			NameScope nameScope94 = _scope304;
			NameScope nameScope95 = _scope305;
			NameScope nameScope96 = _scope306;
			NameScope nameScope97 = _scope307;
			NameScope nameScope98 = _scope308;
			NameScope nameScope99 = _scope309;
			NameScope nameScope100 = _scope310;
			NameScope nameScope101 = _scope311;
			NameScope nameScope102 = _scope312;
			NameScope nameScope103 = _scope313;
			NameScope nameScope104 = _scope314;
			NameScope nameScope105 = _scope315;
			NameScope nameScope106 = _scope316;
			NameScope nameScope107 = _scope317;
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
			DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
			Span span = new Span();
			BindingExtension bindingExtension10 = new BindingExtension();
			Span span2 = new Span();
			Span span3 = new Span();
			TranslateExtension translateExtension6 = new TranslateExtension();
			Span span4 = new Span();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			BindingExtension bindingExtension11 = new BindingExtension();
			Span span5 = new Span();
			Span span6 = new Span();
			TranslateExtension translateExtension7 = new TranslateExtension();
			Span span7 = new Span();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			BindingExtension bindingExtension12 = new BindingExtension();
			Span span8 = new Span();
			Span span9 = new Span();
			TranslateExtension translateExtension8 = new TranslateExtension();
			Span span10 = new Span();
			BindingExtension bindingExtension13 = new BindingExtension();
			Span span11 = new Span();
			FormattedString formattedString = new FormattedString();
			Microsoft.Maui.Controls.Label label2 = new Microsoft.Maui.Controls.Label();
			MR.Gestures.Grid grid3 = new MR.Gestures.Grid();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			TranslateExtension translateExtension9 = new TranslateExtension();
			Microsoft.Maui.Controls.Button button = new Microsoft.Maui.Controls.Button();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Grid grid4 = new Microsoft.Maui.Controls.Grid();
			Microsoft.Maui.Controls.Grid grid5 = new Microsoft.Maui.Controls.Grid();
			NameScope nameScope108 = new NameScope();
			NameScope.SetNameScope(grid5, nameScope108);
			grid3.transientNamescope = nameScope108;
			label.transientNamescope = nameScope108;
			label2.transientNamescope = nameScope108;
			formattedString.transientNamescope = nameScope108;
			span.transientNamescope = nameScope108;
			span2.transientNamescope = nameScope108;
			span3.transientNamescope = nameScope108;
			span4.transientNamescope = nameScope108;
			span5.transientNamescope = nameScope108;
			span6.transientNamescope = nameScope108;
			span7.transientNamescope = nameScope108;
			span8.transientNamescope = nameScope108;
			span9.transientNamescope = nameScope108;
			span10.transientNamescope = nameScope108;
			span11.transientNamescope = nameScope108;
			button.transientNamescope = nameScope108;
			((INameScope)nameScope108).RegisterName("btnEnable", (object)button);
			if (button.StyleId == null)
			{
				button.StyleId = "btnEnable";
			}
			grid4.transientNamescope = nameScope108;
			grid5.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid5.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpacingProperty, 5.0);
			grid3.Down += root3.Grid_Down;
			grid3.LongPressed += root3.GridNonEditable_LongPressed;
			grid3.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid3.Tapped += root3.GridNonEditable_Tapped;
			grid3.Up += root3.Grid_Up;
			label.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(198, 25)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
			((IDynamicResourceHandler)label).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension9.Mode = BindingMode.OneWay;
			bindingExtension9.Path = "Name";
			bindingExtension9.TypedBinding = new TypedBinding<PID, string>((PID P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Name")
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
			label.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding9);
			grid3.Children.Add(label);
			label2.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			label2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			dynamicResourceExtension2.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(203, 25)));
			DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
			((IDynamicResourceHandler)label2).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource2.Key);
			span.SetValue(Span.TextProperty, "ID=");
			formattedString.Spans.Add(span);
			bindingExtension10.Mode = BindingMode.OneWay;
			bindingExtension10.Path = "Id";
			bindingExtension10.TypedBinding = new TypedBinding<PID, int>((PID P_0) => (P_0 != null) ? (P_0.Id, true) : default((int, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Id")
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
			span2.SetBinding(Span.TextProperty, typedBinding10);
			formattedString.Spans.Add(span2);
			span3.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span3);
			translateExtension6.Text = "PidEditor_Priority";
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
			span4.SetBinding(Span.TextProperty, binding6);
			formattedString.Spans.Add(span4);
			bindingExtension11.Mode = BindingMode.OneWay;
			staticResourceExtension16.Key = "SkipCyclesIntToPriorityStringConverter";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "SkipCyclesIntToPriorityStringConverter"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array12 = new object[(length = parentValues3.Length) + 6];
			Array.Copy(parentValues3, 0, array12, 6, length);
			array12[0] = bindingExtension11;
			array12[1] = span5;
			array12[2] = formattedString;
			array12[3] = label2;
			array12[4] = grid3;
			array12[5] = grid5;
			object obj13;
			xamlServiceProvider10.Add(typeFromHandle8, obj13 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[10] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope25, nameScope9, nameScope2 }, root3));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(210, 39)));
			object converter = staticResourceExtension21.ProvideValue(xamlServiceProvider10);
			bindingExtension11.Converter = (IValueConverter)converter;
			bindingExtension11.Path = "SkipCycles";
			bindingExtension11.TypedBinding = new TypedBinding<PID, int>((PID P_0) => (P_0 != null) ? (P_0.SkipCycles, true) : default((int, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "SkipCycles")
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
			span5.SetBinding(Span.TextProperty, typedBinding11);
			formattedString.Spans.Add(span5);
			span6.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span6);
			translateExtension7.Text = "PidEditor_Units";
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
			span7.SetBinding(Span.TextProperty, binding7);
			formattedString.Spans.Add(span7);
			staticResourceExtension17.Key = "PidToUnitsTitleConverter";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "PidToUnitsTitleConverter"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array13 = new object[(length2 = parentValues3.Length) + 6];
			Array.Copy(parentValues3, 0, array13, 6, length2);
			array13[0] = bindingExtension12;
			array13[1] = span8;
			array13[2] = formattedString;
			array13[3] = label2;
			array13[4] = grid3;
			array13[5] = grid5;
			object obj14;
			xamlServiceProvider11.Add(typeFromHandle9, obj14 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[10] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope25, nameScope9, nameScope2 }, root3));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 39)));
			object converter2 = staticResourceExtension22.ProvideValue(xamlServiceProvider11);
			bindingExtension12.Converter = (IValueConverter)converter2;
			bindingExtension12.Path = ".";
			bindingExtension12.TypedBinding = new TypedBinding<PID, PID>((PID P_0) => (P_0, true), null, null);
			bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
			bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
			bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
			bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
			bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
			bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
			bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
			bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
			BindingBase typedBinding12 = bindingExtension12.TypedBinding;
			span8.SetBinding(Span.TextProperty, typedBinding12);
			formattedString.Spans.Add(span8);
			span9.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span9);
			translateExtension8.Text = "PidEditor_Role";
			BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
			span10.SetBinding(Span.TextProperty, binding8);
			formattedString.Spans.Add(span10);
			bindingExtension13.Mode = BindingMode.OneWay;
			bindingExtension13.Path = "Role";
			bindingExtension13.TypedBinding = new TypedBinding<PID, Roles>((PID P_0) => (P_0 != null) ? (P_0.Role, true) : default((Roles, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Role")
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
			span11.SetBinding(Span.TextProperty, typedBinding13);
			formattedString.Spans.Add(span11);
			label2.SetValue(Microsoft.Maui.Controls.Label.FormattedTextProperty, formattedString);
			grid3.Children.Add(label2);
			grid5.Children.Add(grid3);
			button.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			button.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			button.SetValue(View.MarginProperty, new Thickness(0.0, 5.0));
			button.Clicked += root3.btnEnable_Clicked;
			staticResourceExtension18.Key = "ConnectButtonStyle";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "ConnectButtonStyle"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array14 = new object[(length3 = parentValues3.Length) + 2];
			Array.Copy(parentValues3, 0, array14, 2, length3);
			array14[0] = button;
			array14[1] = grid5;
			object obj15;
			xamlServiceProvider12.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[6] { nameScope108, nameScope108, nameScope108, nameScope25, nameScope9, nameScope2 }, root3));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(228, 21)));
			object obj16 = staticResourceExtension23.ProvideValue(xamlServiceProvider12);
			button.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
			translateExtension9.Text = "settingsSensors_Enable";
			BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
			button.SetBinding(Microsoft.Maui.Controls.Button.TextProperty, binding9);
			button.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
			grid5.Children.Add(button);
			grid4.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpanProperty, 2);
			grid4.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension19.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array15 = new object[(length4 = parentValues3.Length) + 3];
			Array.Copy(parentValues3, 0, array15, 3, length4);
			array15[0] = appThemeBindingExtension;
			array15[1] = grid4;
			array15[2] = grid5;
			object obj17;
			xamlServiceProvider13.Add(typeFromHandle11, obj17 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope25, nameScope9, nameScope2 }, root3));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(236, 21)));
			object dark = staticResourceExtension24.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension20.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length5;
			object[] array16 = new object[(length5 = parentValues3.Length) + 3];
			Array.Copy(parentValues3, 0, array16, 3, length5);
			array16[0] = appThemeBindingExtension;
			array16[1] = grid4;
			array16[2] = grid5;
			object obj18;
			xamlServiceProvider14.Add(typeFromHandle12, obj18 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope25, nameScope9, nameScope2 }, root3));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(236, 21)));
			object light = staticResourceExtension25.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid4, VisualElement.BackgroundColorProperty));
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(236, 21)));
			BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider15);
			grid4.SetBinding(VisualElement.BackgroundColorProperty, binding10);
			grid4.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid5.Children.Add(grid4);
			return grid5;
		};
		settingsSensorsList.Resources.Add("nonEditablePIDWithEnableButton", dataTemplate3);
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
		object[] array4 = new object[0 + 2];
		array4[0] = dataTemplate4;
		array4[1] = settingsSensorsList;
		object[] parentValues4 = array4;
		SettingsSensorsList root4 = settingsSensorsList;
		dataTemplate4.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope318;
			NameScope nameScope3 = _scope319;
			NameScope nameScope4 = _scope320;
			NameScope nameScope5 = _scope321;
			NameScope nameScope6 = _scope322;
			NameScope nameScope7 = _scope323;
			NameScope nameScope8 = _scope324;
			NameScope nameScope9 = _scope325;
			NameScope nameScope10 = _scope326;
			NameScope nameScope11 = _scope327;
			NameScope nameScope12 = _scope328;
			NameScope nameScope13 = _scope329;
			NameScope nameScope14 = _scope330;
			NameScope nameScope15 = _scope331;
			NameScope nameScope16 = _scope332;
			NameScope nameScope17 = _scope333;
			NameScope nameScope18 = _scope334;
			NameScope nameScope19 = _scope335;
			NameScope nameScope20 = _scope336;
			NameScope nameScope21 = _scope337;
			NameScope nameScope22 = _scope338;
			NameScope nameScope23 = _scope339;
			NameScope nameScope24 = _scope340;
			NameScope nameScope25 = _scope341;
			NameScope nameScope26 = _scope342;
			NameScope nameScope27 = _scope343;
			NameScope nameScope28 = _scope344;
			NameScope nameScope29 = _scope345;
			NameScope nameScope30 = _scope346;
			NameScope nameScope31 = _scope347;
			NameScope nameScope32 = _scope348;
			NameScope nameScope33 = _scope349;
			NameScope nameScope34 = _scope350;
			NameScope nameScope35 = _scope351;
			NameScope nameScope36 = _scope352;
			NameScope nameScope37 = _scope353;
			NameScope nameScope38 = _scope354;
			NameScope nameScope39 = _scope355;
			NameScope nameScope40 = _scope356;
			NameScope nameScope41 = _scope357;
			NameScope nameScope42 = _scope358;
			NameScope nameScope43 = _scope359;
			NameScope nameScope44 = _scope360;
			NameScope nameScope45 = _scope361;
			NameScope nameScope46 = _scope362;
			NameScope nameScope47 = _scope363;
			NameScope nameScope48 = _scope364;
			NameScope nameScope49 = _scope365;
			NameScope nameScope50 = _scope366;
			NameScope nameScope51 = _scope367;
			NameScope nameScope52 = _scope368;
			NameScope nameScope53 = _scope369;
			NameScope nameScope54 = _scope370;
			NameScope nameScope55 = _scope371;
			NameScope nameScope56 = _scope372;
			NameScope nameScope57 = _scope373;
			NameScope nameScope58 = _scope374;
			NameScope nameScope59 = _scope375;
			NameScope nameScope60 = _scope376;
			NameScope nameScope61 = _scope377;
			NameScope nameScope62 = _scope378;
			NameScope nameScope63 = _scope379;
			NameScope nameScope64 = _scope380;
			NameScope nameScope65 = _scope381;
			NameScope nameScope66 = _scope382;
			NameScope nameScope67 = _scope383;
			NameScope nameScope68 = _scope384;
			NameScope nameScope69 = _scope385;
			NameScope nameScope70 = _scope386;
			NameScope nameScope71 = _scope387;
			NameScope nameScope72 = _scope388;
			NameScope nameScope73 = _scope389;
			NameScope nameScope74 = _scope390;
			NameScope nameScope75 = _scope391;
			NameScope nameScope76 = _scope392;
			NameScope nameScope77 = _scope393;
			NameScope nameScope78 = _scope394;
			NameScope nameScope79 = _scope395;
			NameScope nameScope80 = _scope396;
			NameScope nameScope81 = _scope397;
			NameScope nameScope82 = _scope398;
			NameScope nameScope83 = _scope399;
			NameScope nameScope84 = _scope400;
			NameScope nameScope85 = _scope401;
			NameScope nameScope86 = _scope402;
			NameScope nameScope87 = _scope403;
			NameScope nameScope88 = _scope404;
			NameScope nameScope89 = _scope405;
			NameScope nameScope90 = _scope406;
			NameScope nameScope91 = _scope407;
			NameScope nameScope92 = _scope408;
			NameScope nameScope93 = _scope409;
			NameScope nameScope94 = _scope410;
			NameScope nameScope95 = _scope411;
			NameScope nameScope96 = _scope412;
			NameScope nameScope97 = _scope413;
			NameScope nameScope98 = _scope414;
			NameScope nameScope99 = _scope415;
			NameScope nameScope100 = _scope416;
			NameScope nameScope101 = _scope417;
			NameScope nameScope102 = _scope418;
			NameScope nameScope103 = _scope419;
			NameScope nameScope104 = _scope420;
			NameScope nameScope105 = _scope421;
			NameScope nameScope106 = _scope422;
			NameScope nameScope107 = _scope423;
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
			DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
			Span span = new Span();
			BindingExtension bindingExtension10 = new BindingExtension();
			Span span2 = new Span();
			Span span3 = new Span();
			TranslateExtension translateExtension6 = new TranslateExtension();
			Span span4 = new Span();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			BindingExtension bindingExtension11 = new BindingExtension();
			Span span5 = new Span();
			Span span6 = new Span();
			TranslateExtension translateExtension7 = new TranslateExtension();
			Span span7 = new Span();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			BindingExtension bindingExtension12 = new BindingExtension();
			Span span8 = new Span();
			Span span9 = new Span();
			TranslateExtension translateExtension8 = new TranslateExtension();
			Span span10 = new Span();
			BindingExtension bindingExtension13 = new BindingExtension();
			Span span11 = new Span();
			FormattedString formattedString = new FormattedString();
			Microsoft.Maui.Controls.Label label2 = new Microsoft.Maui.Controls.Label();
			MR.Gestures.Grid grid3 = new MR.Gestures.Grid();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			TranslateExtension translateExtension9 = new TranslateExtension();
			Microsoft.Maui.Controls.Button button = new Microsoft.Maui.Controls.Button();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Grid grid4 = new Microsoft.Maui.Controls.Grid();
			Microsoft.Maui.Controls.Grid grid5 = new Microsoft.Maui.Controls.Grid();
			NameScope nameScope108 = new NameScope();
			NameScope.SetNameScope(grid5, nameScope108);
			grid3.transientNamescope = nameScope108;
			label.transientNamescope = nameScope108;
			label2.transientNamescope = nameScope108;
			formattedString.transientNamescope = nameScope108;
			span.transientNamescope = nameScope108;
			span2.transientNamescope = nameScope108;
			span3.transientNamescope = nameScope108;
			span4.transientNamescope = nameScope108;
			span5.transientNamescope = nameScope108;
			span6.transientNamescope = nameScope108;
			span7.transientNamescope = nameScope108;
			span8.transientNamescope = nameScope108;
			span9.transientNamescope = nameScope108;
			span10.transientNamescope = nameScope108;
			span11.transientNamescope = nameScope108;
			button.transientNamescope = nameScope108;
			((INameScope)nameScope108).RegisterName("btnDisable", (object)button);
			if (button.StyleId == null)
			{
				button.StyleId = "btnDisable";
			}
			grid4.transientNamescope = nameScope108;
			grid5.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid5.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpacingProperty, 5.0);
			grid3.Down += root4.Grid_Down;
			grid3.LongPressed += root4.GridNonEditable_LongPressed;
			grid3.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid3.Tapped += root4.GridNonEditable_Tapped;
			grid3.Up += root4.Grid_Up;
			label.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			label.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(260, 25)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
			((IDynamicResourceHandler)label).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension9.Mode = BindingMode.OneWay;
			bindingExtension9.Path = "Name";
			bindingExtension9.TypedBinding = new TypedBinding<PID, string>((PID P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Name")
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
			label.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding9);
			grid3.Children.Add(label);
			label2.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			label2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			dynamicResourceExtension2.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(265, 25)));
			DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
			((IDynamicResourceHandler)label2).SetDynamicResource(Microsoft.Maui.Controls.Label.FontSizeProperty, dynamicResource2.Key);
			span.SetValue(Span.TextProperty, "ID=");
			formattedString.Spans.Add(span);
			bindingExtension10.Mode = BindingMode.OneWay;
			bindingExtension10.Path = "Id";
			bindingExtension10.TypedBinding = new TypedBinding<PID, int>((PID P_0) => (P_0 != null) ? (P_0.Id, true) : default((int, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Id")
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
			span2.SetBinding(Span.TextProperty, typedBinding10);
			formattedString.Spans.Add(span2);
			span3.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span3);
			translateExtension6.Text = "PidEditor_Priority";
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
			span4.SetBinding(Span.TextProperty, binding6);
			formattedString.Spans.Add(span4);
			bindingExtension11.Mode = BindingMode.OneWay;
			staticResourceExtension16.Key = "SkipCyclesIntToPriorityStringConverter";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "SkipCyclesIntToPriorityStringConverter"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array12 = new object[(length = parentValues4.Length) + 6];
			Array.Copy(parentValues4, 0, array12, 6, length);
			array12[0] = bindingExtension11;
			array12[1] = span5;
			array12[2] = formattedString;
			array12[3] = label2;
			array12[4] = grid3;
			array12[5] = grid5;
			object obj13;
			xamlServiceProvider10.Add(typeFromHandle8, obj13 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[10] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope28, nameScope9, nameScope2 }, root4));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(272, 39)));
			object converter = staticResourceExtension21.ProvideValue(xamlServiceProvider10);
			bindingExtension11.Converter = (IValueConverter)converter;
			bindingExtension11.Path = "SkipCycles";
			bindingExtension11.TypedBinding = new TypedBinding<PID, int>((PID P_0) => (P_0 != null) ? (P_0.SkipCycles, true) : default((int, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "SkipCycles")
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
			span5.SetBinding(Span.TextProperty, typedBinding11);
			formattedString.Spans.Add(span5);
			span6.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span6);
			translateExtension7.Text = "PidEditor_Units";
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
			span7.SetBinding(Span.TextProperty, binding7);
			formattedString.Spans.Add(span7);
			staticResourceExtension17.Key = "PidToUnitsTitleConverter";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "PidToUnitsTitleConverter"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array13 = new object[(length2 = parentValues4.Length) + 6];
			Array.Copy(parentValues4, 0, array13, 6, length2);
			array13[0] = bindingExtension12;
			array13[1] = span8;
			array13[2] = formattedString;
			array13[3] = label2;
			array13[4] = grid3;
			array13[5] = grid5;
			object obj14;
			xamlServiceProvider11.Add(typeFromHandle9, obj14 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[10] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope108, nameScope28, nameScope9, nameScope2 }, root4));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(275, 39)));
			object converter2 = staticResourceExtension22.ProvideValue(xamlServiceProvider11);
			bindingExtension12.Converter = (IValueConverter)converter2;
			bindingExtension12.Path = ".";
			bindingExtension12.TypedBinding = new TypedBinding<PID, PID>((PID P_0) => (P_0, true), null, null);
			bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
			bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
			bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
			bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
			bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
			bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
			bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
			bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
			BindingBase typedBinding12 = bindingExtension12.TypedBinding;
			span8.SetBinding(Span.TextProperty, typedBinding12);
			formattedString.Spans.Add(span8);
			span9.SetValue(Span.TextProperty, ", ");
			formattedString.Spans.Add(span9);
			translateExtension8.Text = "PidEditor_Role";
			BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
			span10.SetBinding(Span.TextProperty, binding8);
			formattedString.Spans.Add(span10);
			bindingExtension13.Mode = BindingMode.OneWay;
			bindingExtension13.Path = "Role";
			bindingExtension13.TypedBinding = new TypedBinding<PID, Roles>((PID P_0) => (P_0 != null) ? (P_0.Role, true) : default((Roles, bool)), null, new Tuple<Func<PID, object>, string>[1]
			{
				new Tuple<Func<PID, object>, string>((PID P_0) => P_0, "Role")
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
			span11.SetBinding(Span.TextProperty, typedBinding13);
			formattedString.Spans.Add(span11);
			label2.SetValue(Microsoft.Maui.Controls.Label.FormattedTextProperty, formattedString);
			grid3.Children.Add(label2);
			grid5.Children.Add(grid3);
			button.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			button.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			button.SetValue(View.MarginProperty, new Thickness(0.0, 5.0));
			button.Clicked += root4.btnDisable_Clicked;
			staticResourceExtension18.Key = "DangerButtonStyle";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "DangerButtonStyle"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array14 = new object[(length3 = parentValues4.Length) + 2];
			Array.Copy(parentValues4, 0, array14, 2, length3);
			array14[0] = button;
			array14[1] = grid5;
			object obj15;
			xamlServiceProvider12.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[6] { nameScope108, nameScope108, nameScope108, nameScope28, nameScope9, nameScope2 }, root4));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(289, 21)));
			object obj16 = staticResourceExtension23.ProvideValue(xamlServiceProvider12);
			button.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
			translateExtension9.Text = "settingsSensors_Disable";
			BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
			button.SetBinding(Microsoft.Maui.Controls.Button.TextProperty, binding9);
			button.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
			grid5.Children.Add(button);
			grid4.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpanProperty, 2);
			grid4.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension19.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array15 = new object[(length4 = parentValues4.Length) + 3];
			Array.Copy(parentValues4, 0, array15, 3, length4);
			array15[0] = appThemeBindingExtension;
			array15[1] = grid4;
			array15[2] = grid5;
			object obj17;
			xamlServiceProvider13.Add(typeFromHandle11, obj17 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope28, nameScope9, nameScope2 }, root4));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(298, 21)));
			object dark = staticResourceExtension24.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension20.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length5;
			object[] array16 = new object[(length5 = parentValues4.Length) + 3];
			Array.Copy(parentValues4, 0, array16, 3, length5);
			array16[0] = appThemeBindingExtension;
			array16[1] = grid4;
			array16[2] = grid5;
			object obj18;
			xamlServiceProvider14.Add(typeFromHandle12, obj18 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope108, nameScope108, nameScope108, nameScope108, nameScope28, nameScope9, nameScope2 }, root4));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(298, 21)));
			object light = staticResourceExtension25.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid4, VisualElement.BackgroundColorProperty));
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(298, 21)));
			BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider15);
			grid4.SetBinding(VisualElement.BackgroundColorProperty, binding10);
			grid4.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid5.Children.Add(grid4);
			return grid5;
		};
		settingsSensorsList.Resources.Add("nonEditablePIDWithDisableButton", dataTemplate4);
		staticResourceExtension.Key = "editablePID";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "editablePID"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 2];
		array5[0] = pIDItemDataTemplateSelector;
		array5[1] = settingsSensorsList;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array5, typeof(PIDItemDataTemplateSelector).GetRuntimeProperty("EditableCustomPID"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsSensorsList));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(308, 13)));
		object editableCustomPID = staticResourceExtension9.ProvideValue(xamlServiceProvider);
		pIDItemDataTemplateSelector.EditableCustomPID = (DataTemplate)editableCustomPID;
		staticResourceExtension2.Key = "nonEditablePID";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "nonEditablePID"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 2];
		array6[0] = pIDItemDataTemplateSelector;
		array6[1] = settingsSensorsList;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array6, typeof(PIDItemDataTemplateSelector).GetRuntimeProperty("NonEditablePID"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsSensorsList));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(309, 13)));
		object nonEditablePID = staticResourceExtension10.ProvideValue(xamlServiceProvider2);
		pIDItemDataTemplateSelector.NonEditablePID = (DataTemplate)nonEditablePID;
		settingsSensorsList.Resources.Add("PIDItemDataTemplateSelector", pIDItemDataTemplateSelector);
		grid2.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		customEntry.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
		customEntry.SetValue(Microsoft.Maui.Controls.Entry.PlaceholderProperty, "\ud83d\udd0e");
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "Filter";
		bindingExtension2.TypedBinding = new TypedBinding<PidListModel, string>((PidListModel P_0) => (P_0 != null) ? (P_0.Filter, true) : default((string, bool)), (PidListModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Filter = P_1;
			}
		}, new Tuple<Func<PidListModel, object>, string>[1]
		{
			new Tuple<Func<PidListModel, object>, string>((PidListModel P_0) => P_0, "Filter")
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
		customEntry.SetBinding(Microsoft.Maui.Controls.Entry.TextProperty, typedBinding2);
		grid2.Children.Add(customEntry);
		collectionView.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
		staticResourceExtension3.Key = "PIDItemDataTemplateSelector";
		collectionView.SetValue(ItemsView.ItemTemplateProperty, pIDItemDataTemplateSelector);
		bindingExtension3.Path = ".";
		bindingExtension3.TypedBinding = new TypedBinding<PidListModel, PidListModel>((PidListModel P_0) => (P_0, true), null, null);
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
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		grid2.Children.Add(collectionView);
		grid.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 2);
		grid.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpacingProperty, 5.0);
		translateExtension.Text = "common_Export";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding);
		settingsButton.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
		bindingExtension4.Path = "DisplayExportImport";
		bindingExtension4.TypedBinding = new TypedBinding<PidListModel, bool>((PidListModel P_0) => (P_0 != null) ? (P_0.DisplayExportImport, true) : default((bool, bool)), (PidListModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DisplayExportImport = P_1;
			}
		}, new Tuple<Func<PidListModel, object>, string>[1]
		{
			new Tuple<Func<PidListModel, object>, string>((PidListModel P_0) => P_0, "DisplayExportImport")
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
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
		staticResourceExtension4.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = settingsButton;
		array7[1] = grid;
		array7[2] = grid2;
		array7[3] = settingsSensorsList;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsSensorsList));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(333, 17)));
		object obj4 = staticResourceExtension11.ProvideValue(xamlServiceProvider3);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		settingsButton.Tapped += settingsSensorsList.btnExport_Tapped;
		grid.Children.Add(settingsButton);
		translateExtension2.Text = "common_Import";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsButton2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
		bindingExtension5.Path = "DisplayExportImport";
		bindingExtension5.TypedBinding = new TypedBinding<PidListModel, bool>((PidListModel P_0) => (P_0 != null) ? (P_0.DisplayExportImport, true) : default((bool, bool)), (PidListModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DisplayExportImport = P_1;
			}
		}, new Tuple<Func<PidListModel, object>, string>[1]
		{
			new Tuple<Func<PidListModel, object>, string>((PidListModel P_0) => P_0, "DisplayExportImport")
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
		settingsButton2.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		staticResourceExtension5.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 4];
		array8[0] = settingsButton2;
		array8[1] = grid;
		array8[2] = grid2;
		array8[3] = settingsSensorsList;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsSensorsList));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(340, 17)));
		object obj6 = staticResourceExtension12.ProvideValue(xamlServiceProvider4);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton2.Tapped += settingsSensorsList.btnImport_Tapped;
		grid.Children.Add(settingsButton2);
		translateExtension3.Text = "settingsSensors_TestSupported";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsButton3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
		bindingExtension6.Path = "IsTestSupportedButtonVisible";
		bindingExtension6.TypedBinding = new TypedBinding<PidListModel, bool>((PidListModel P_0) => (P_0 != null) ? (P_0.IsTestSupportedButtonVisible, true) : default((bool, bool)), (PidListModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsTestSupportedButtonVisible = P_1;
			}
		}, new Tuple<Func<PidListModel, object>, string>[1]
		{
			new Tuple<Func<PidListModel, object>, string>((PidListModel P_0) => P_0, "IsTestSupportedButtonVisible")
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
		settingsButton3.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		staticResourceExtension6.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 4];
		array9[0] = settingsButton3;
		array9[1] = grid;
		array9[2] = grid2;
		array9[3] = settingsSensorsList;
		object obj7;
		xamlServiceProvider5.Add(typeFromHandle5, obj7 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsSensorsList));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(347, 17)));
		object obj8 = staticResourceExtension13.ProvideValue(xamlServiceProvider5);
		settingsButton3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		settingsButton3.Tapped += settingsSensorsList.btnTestSupported_Tapped;
		grid.Children.Add(settingsButton3);
		translateExtension4.Text = "settingsSensors_EnableAllSensors";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsButton4.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
		bindingExtension7.Path = "IsTestSupportedButtonVisible";
		bindingExtension7.TypedBinding = new TypedBinding<PidListModel, bool>((PidListModel P_0) => (P_0 != null) ? (P_0.IsTestSupportedButtonVisible, true) : default((bool, bool)), (PidListModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsTestSupportedButtonVisible = P_1;
			}
		}, new Tuple<Func<PidListModel, object>, string>[1]
		{
			new Tuple<Func<PidListModel, object>, string>((PidListModel P_0) => P_0, "IsTestSupportedButtonVisible")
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
		settingsButton4.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
		staticResourceExtension7.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 4];
		array10[0] = settingsButton4;
		array10[1] = grid;
		array10[2] = grid2;
		array10[3] = settingsSensorsList;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsSensorsList));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(354, 17)));
		object obj10 = staticResourceExtension14.ProvideValue(xamlServiceProvider6);
		settingsButton4.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		settingsButton4.Tapped += settingsSensorsList.btnEnableAllSensors_Tapped;
		grid.Children.Add(settingsButton4);
		translateExtension5.Text = "settingsSensors_ResetRoles";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton5.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsButton5.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
		settingsButton5.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpanProperty, 2);
		bindingExtension8.Path = "IsResetRolesButtonVisible";
		bindingExtension8.TypedBinding = new TypedBinding<PidListModel, bool>((PidListModel P_0) => (P_0 != null) ? (P_0.IsResetRolesButtonVisible, true) : default((bool, bool)), (PidListModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsResetRolesButtonVisible = P_1;
			}
		}, new Tuple<Func<PidListModel, object>, string>[1]
		{
			new Tuple<Func<PidListModel, object>, string>((PidListModel P_0) => P_0, "IsResetRolesButtonVisible")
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
		settingsButton5.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		staticResourceExtension8.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 4];
		array11[0] = settingsButton5;
		array11[1] = grid;
		array11[2] = grid2;
		array11[3] = settingsSensorsList;
		object obj11;
		xamlServiceProvider7.Add(typeFromHandle7, obj11 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsSensorsList));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(362, 17)));
		object obj12 = staticResourceExtension15.ProvideValue(xamlServiceProvider7);
		settingsButton5.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		settingsButton5.Tapped += settingsSensorsList.btnResetRoles_Tapped;
		grid.Children.Add(settingsButton5);
		grid2.Children.Add(grid);
		settingsSensorsList.SetValue(Microsoft.Maui.Controls.ContentPage.ContentProperty, grid2);
	}
}
