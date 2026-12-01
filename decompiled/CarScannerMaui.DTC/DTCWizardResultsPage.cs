#define TRACE
using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.DTC;

[XamlFilePath("DTC\\DTCWizardResultsPage.xaml")]
public class DTCWizardResultsPage : AutoAdjustableContentPage, IQueryAttributable
{
	private int QueueLength;

	private DTCWizardSetupPage.DTCMode Mode;

	private OBDRequest[] commands = new OBDRequest[0];

	private bool jobStarted;

	private ConcurrentBag<DTCItemV2> dtcs = new ConcurrentBag<DTCItemV2>();

	private bool wasLoaded;

	private bool _navigationInProgress;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private StackLayout panelNoDTC;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelDeepDTCHint;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbFinished;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cvDTC;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCancel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridFinishButtonsRead;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnBack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnExportReport;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnClear;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridFinishButtonsClear;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnRead;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public DTCWizardResultsPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 15);
		InitializeComponent();
		if (SharedSettings.Current.AdsProductPurchased)
		{
			ad.IsVisible = false;
		}
		else
		{
			ad.IsVisible = true;
		}
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		DTCWizardResultsPageNavigationArgs required = NavigationArgumentReader.GetRequired<DTCWizardResultsPageNavigationArgs>(query);
		Init(required.Mode, required.Commands);
	}

	private void Init(DTCWizardSetupPage.DTCMode mode, OBDRequest[] commands)
	{
		LifecycleLogger.LogFire("Init", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 37);
		dtcs = new ConcurrentBag<DTCItemV2>();
		this.commands = commands;
		jobStarted = false;
		Mode = mode;
		QueueLength = commands.Length;
		activityFrame.Text = QueueLength.ToString();
		if (mode == DTCWizardSetupPage.DTCMode.Read)
		{
			cvDTC.ItemsSource = App.OBDReader.CurrentCarData.DTCs;
			if (App.OBDSimulator.IsActive)
			{
				cvDTC.ItemsSource = null;
			}
			cvDTC.IsVisible = true;
		}
		else
		{
			cvDTC.IsVisible = false;
		}
		if (QueueLength == 0 && App.OBDSimulator.IsActive)
		{
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			if (Mode != DTCWizardSetupPage.DTCMode.Read)
			{
				App.OBDReader.CurrentCarData.DTCs.Clear();
			}
		}
		else if (QueueLength == 0)
		{
			activityFrame.Text = "QueueLength=0";
		}
	}

	private void UpdateDTCList()
	{
		bool flag = false;
		List<DTCItemV2> list = new List<DTCItemV2>();
		DTCItemV2 result;
		while (App.OBDReader.CurrentCarData.DTCs.TryDequeue(out result))
		{
			list.Add(result);
		}
		foreach (DTCItemV2 dtc in list)
		{
			if ((!SharedSettings.Current.HideDTCWithUncomplitedTests || !dtc.OnlyTestNotComplitedDTC) && (!SharedSettings.Current.HideArchiveDTC || !dtc.IsArchive) && !dtcs.ToArray().Any((DTCItemV2 dTCItemV) => dTCItemV.Equals(dtc)))
			{
				dtc.LoadDescription();
				dtcs.Add(dtc);
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		if (MainThread.IsMainThread)
		{
			cvDTC.ItemsSource = null;
			cvDTC.ItemsSource = dtcs.ToArray();
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			cvDTC.ItemsSource = null;
			cvDTC.ItemsSource = dtcs.ToArray();
		});
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 127);
		App.OBDReader.DTCReadingQueueProgress -= OBDReader_DTCReadingQueueProgress;
		return base.OnBackButtonPressed();
	}

	private async void ContentPage_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 134);
		if (wasLoaded)
		{
			return;
		}
		wasLoaded = true;
		if (App.OBDSimulator.IsActive)
		{
			jobStarted = true;
			await Task.Delay(1500);
			if (Mode == DTCWizardSetupPage.DTCMode.Read)
			{
				cvDTC.ItemsSource = App.OBDReader.CurrentCarData.DTCs;
				FinishRead();
			}
			else
			{
				FinishClear();
			}
			activityFrame.IsVisible = false;
		}
		else
		{
			if (jobStarted)
			{
				return;
			}
			activityFrame.IsVisible = true;
			Progress<string> progress = new Progress<string>();
			dtcs = new ConcurrentBag<DTCItemV2>();
			if (Mode == DTCWizardSetupPage.DTCMode.Read)
			{
				Dispatcher.StartTimer(TimeSpan.FromSeconds(3L), () =>
				{
					if (!IsResultsPageActive() || Mode != DTCWizardSetupPage.DTCMode.Read || !btnCancel.IsVisible)
					{
						return false;
					}
					UpdateDTCList();
					return true;
				});
			}
			progress.ProgressChanged += ProgressChanged;
			App.OBDReader.DTCReadingQueueProgress -= OBDReader_DTCReadingQueueProgress;
			App.OBDReader.DTCReadingQueueProgress += OBDReader_DTCReadingQueueProgress;
			await DTCWorker.Start(commands, Mode == DTCWizardSetupPage.DTCMode.Read, progress);
			jobStarted = true;
		}
	}

	private bool IsResultsPageActive()
	{
		try
		{
			return Window != null && cvDTC?.Handler?.PlatformView != null && App.GetCurrentPage() == this;
		}
		catch
		{
			return false;
		}
	}

	private void ProgressChanged(object sender, string progress)
	{
		if (SharedSettings.Current.ShowExperimental)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				activityFrame.Text = progress;
			});
		}
	}

	private async void ClearOneLinkButton_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ClearOneLinkButton_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 210);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext } && bindingContext is DTCItemV2 dtc && await DisplayAlert(Translate.GetString("common_WARNING"), string.Format(Translate.GetString("dtc_OldStyle_ClearOneECUDTC"), dtc.ECU), "OK", Translate.GetString("common_Cancel")))
		{
			OBDRequest[] requestForClear = dtc.GetRequestForClear();
			Init(DTCWizardSetupPage.DTCMode.Clear, requestForClear);
			wasLoaded = false;
			ContentPage_Loaded(this, EventArgs.Empty);
		}
	}

	private async void btnCancel_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCancel_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 227);
		if (await DisplayAlert(Translate.GetString("dtc_OldStyle_StopOperation"), "", Translate.GetString("common_Yes"), Translate.GetString("common_No")))
		{
			btnCancel.IsEnabled = false;
			App.OBDReader.DTCReadingQueueProgress -= OBDReader_DTCReadingQueueProgress;
			App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Universal;
			App.OBDReader.ReplaceQueue(new List<OBDRequest>());
			FinishRead();
			if (!(await App.OBDReader.CheckECUConnectionWhileRunning()))
			{
				activityFrame.Text = Translate.GetString("dtc_OldStyle_EcuDisconnected");
				await App.OBDReader.Stop("DTCWizardResult:UserCancelled");
				await App.OBDReader.ReinitializeConnectionToECU("DTCResults: btnCancel");
			}
			activityFrame.IsVisible = false;
		}
	}

	private async void btnBack_Clicked(object sender, EventArgs e)
	{
		if (!TryBeginNavigation())
		{
			return;
		}
		LifecycleLogger.LogFire("btnBack_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 261);
		try
		{
			App.OBDReader.DTCReadingQueueProgress -= OBDReader_DTCReadingQueueProgress;
			await AppNavigation.GoBackAsync();
		}
		catch (Exception value)
		{
			Trace.TraceError($"DTCWizardResultsPage.btnBack_Clicked: {value}");
		}
		finally
		{
			EndNavigation();
		}
	}

	private void DTCItem_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("DTCItem_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 285);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: DTCItemV2 bindingContext })
		{
			DTCWorker.GoogleForDTC(bindingContext.Code);
		}
	}

	private async void btnClear_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnClear_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 294);
		if (!TryBeginNavigation())
		{
			return;
		}
		try
		{
			if (cvDTC.ItemsSource == null)
			{
				await GoToFullDTClear();
				return;
			}
			List<DTCItemV2> list = (cvDTC.ItemsSource as IEnumerable<DTCItemV2>).ToList();
			list.Reverse();
			if (list.Count == 0)
			{
				await GoToFullDTClear();
				return;
			}
			List<OBDRequest[]> clearRequestsCollection = new List<OBDRequest[]>();
			foreach (DTCItemV2 item in list)
			{
				OBDRequest[] requestForClear = item.GetRequestForClear();
				bool flag = true;
				foreach (OBDRequest[] item2 in clearRequestsCollection)
				{
					if (item2.Length != requestForClear.Length)
					{
						continue;
					}
					bool flag2 = true;
					for (int num = 0; num < item2.Length; num++)
					{
						if (!item2[num].Equals(requestForClear[num]))
						{
							flag2 = false;
							break;
						}
					}
					if (flag2)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					clearRequestsCollection.Add(requestForClear);
				}
			}
			if (clearRequestsCollection.Count > 0)
			{
				string action_clear_found = Translate.GetString("dtc_ClearFoundDTC");
				string action_clear_full = Translate.GetString("dtc_ClearFullMode");
				string title = Translate.GetString("dtc_ClearFoundsQuestion");
				string cancel = Translate.GetString("common_Cancel");
				string text = await this.DisplayActionSheetCustom(title, cancel, null, action_clear_found, action_clear_full);
				if (text == cancel)
				{
					return;
				}
				if (text == action_clear_full)
				{
					await GoToFullDTClear();
				}
				else
				{
					if (!(text == action_clear_found))
					{
						return;
					}
					List<OBDRequest> list2 = new List<OBDRequest>();
					foreach (OBDRequest[] item3 in clearRequestsCollection)
					{
						list2.AddRange(item3);
					}
					list2.AddRange(DTCWorker.GetRestoreConnectionCommands());
					Init(DTCWizardSetupPage.DTCMode.Clear, list2.ToArray());
					wasLoaded = false;
					ContentPage_Loaded(this, EventArgs.Empty);
				}
			}
			else
			{
				await GoToFullDTClear();
			}
		}
		catch (Exception value)
		{
			Trace.TraceError($"DTCWizardResultsPage.btnClear_Clicked: {value}");
		}
		finally
		{
			EndNavigation();
		}
	}

	private void OBDReader_DTCReadingQueueProgress(object sender, int requestsInQueueLeft)
	{
		if (!jobStarted)
		{
			return;
		}
		MainThreadHelper.InvokeOnMainThread(async () =>
		{
			_ = 2;
			try
			{
				double num = (double)(QueueLength - requestsInQueueLeft) / (double)QueueLength * 100.0;
				activityFrame.Text = num.ToString("0") + "% [" + requestsInQueueLeft + "]";
				if (requestsInQueueLeft < 1)
				{
					App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Universal;
					ProgressChanged(this, "Finished! Checking ECU connection");
					if (!(await App.OBDReader.CheckECUConnectionWhileRunning()))
					{
						ProgressChanged(this, "ECU disconnected, trying to reconnect.");
						await App.OBDReader.Stop("DTCWizardResults: ECU disconnected, trying to reconnect");
						await App.OBDReader.ReinitializeConnectionToECU("DTCResults finishing queue #163");
						ProgressChanged(this, "Reconnected");
					}
					activityFrame.IsVisible = false;
					if (Mode == DTCWizardSetupPage.DTCMode.Read)
					{
						FinishRead();
					}
					else
					{
						FinishClear();
					}
					App.OBDReader.DTCReadingQueueProgress -= OBDReader_DTCReadingQueueProgress;
					NavigationPage.SetHasBackButton(this, value: true);
					NavigationPage.SetBackButtonTitle(this, Translate.GetString("common_Back"));
				}
			}
			catch (Exception)
			{
			}
		});
	}

	private void FinishRead()
	{
		btnCancel.IsVisible = false;
		gridFinishButtonsRead.IsVisible = true;
		gridFinishButtonsClear.IsVisible = false;
		if (dtcs.Count == 0 && App.OBDReader.CurrentCarData.DTCs.IsEmpty)
		{
			panelNoDTC.IsVisible = true;
			cvDTC.IsVisible = false;
			btnExportReport.IsVisible = false;
		}
		else
		{
			UpdateDTCList();
			App.OBDReader.CurrentCarData.Recorder?.Record(dtcs.ToList());
			panelNoDTC.IsVisible = false;
			cvDTC.IsVisible = true;
			btnExportReport.IsVisible = true;
		}
	}

	private void FinishClear()
	{
		btnCancel.IsVisible = false;
		gridFinishButtonsRead.IsVisible = false;
		gridFinishButtonsClear.IsVisible = true;
		activityFrame.IsVisible = false;
		lbFinished.IsVisible = true;
	}

	private async Task GoToWizardSetupAsync(DTCWizardSetupPage.DTCMode mode)
	{
		Shell shell = Shell.Current ?? throw new InvalidOperationException("Shell.Current is null.");
		IReadOnlyList<Page> navigationStack = shell.Navigation.NavigationStack;
		if (navigationStack.Count >= 3)
		{
			if (navigationStack[navigationStack.Count - 1] == this)
			{
				if (navigationStack[navigationStack.Count - 2] is DTCWizardSetupPage)
				{
					if (navigationStack[navigationStack.Count - 3] is DTCWizardStartPage)
					{
						App.OBDReader.DTCReadingQueueProgress -= OBDReader_DTCReadingQueueProgress;
						await shell.GoToAsync(new ShellNavigationState("../.."), animate: false);
						if (!(shell.CurrentPage is DTCWizardStartPage))
						{
							throw new InvalidOperationException("Failed to return to DTCWizardStartPage.");
						}
						await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardSetupPage, mode);
						return;
					}
				}
			}
		}
		throw new InvalidOperationException("Unexpected navigation stack in DTC wizard.");
	}

	private Task GoToFullDTClear()
	{
		return GoToWizardSetupAsync(DTCWizardSetupPage.DTCMode.Clear);
	}

	private async void btnRead_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnRead_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 508);
		btnRead.IsEnabled = false;
		try
		{
			await GoToWizardSetupAsync(DTCWizardSetupPage.DTCMode.Read);
		}
		catch (Exception value)
		{
			Trace.TraceError($"DTCWizardResultsPage.btnRead_Clicked: {value}");
		}
		finally
		{
			btnRead.IsEnabled = true;
		}
	}

	private async void btnExportReport_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnExportReport_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardResultsPage.xaml.cs", 530);
		btnExportReport.IsEnabled = false;
		string text = ReportGenerator.CreateReport((IEnumerable<DTCItemV2>)cvDTC.ItemsSource);
		try
		{
			await Share.RequestAsync(text);
		}
		catch (Exception)
		{
		}
		btnExportReport.IsEnabled = true;
	}

	private bool TryBeginNavigation()
	{
		if (_navigationInProgress)
		{
			return false;
		}
		if (Shell.Current?.CurrentPage != this)
		{
			return false;
		}
		_navigationInProgress = true;
		return true;
	}

	private void EndNavigation()
	{
		_navigationInProgress = false;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("panelNoDTC")]
	[MemberNotNull("labelDeepDTCHint")]
	[MemberNotNull("lbFinished")]
	[MemberNotNull("cvDTC")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("btnCancel")]
	[MemberNotNull("gridFinishButtonsRead")]
	[MemberNotNull("btnBack")]
	[MemberNotNull("btnExportReport")]
	[MemberNotNull("btnClear")]
	[MemberNotNull("gridFinishButtonsClear")]
	[MemberNotNull("btnRead")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DTCStatusCollectionToStringConverter value = new DTCStatusCollectionToStringConverter();
		DTCDescriptionCollectionToStringConverter value2 = new DTCDescriptionCollectionToStringConverter();
		DTCCodeToStringConverter value3 = new DTCCodeToStringConverter();
		EmptyStringToFalseConverter value4 = new EmptyStringToFalseConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label2 = new Label();
		StackLayout stackLayout = new StackLayout();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label3 = new Label();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		TranslateExtension translateExtension5 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension8 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		Grid grid = new Grid();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		Button button = new Button();
		TranslateExtension translateExtension10 = new TranslateExtension();
		Button button2 = new Button();
		Grid grid2 = new Grid();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid3 = new Grid();
		DTCWizardResultsPage dTCWizardResultsPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dTCWizardResultsPage = this) ?? new NameScope());
		NameScope.SetNameScope(dTCWizardResultsPage, nameScope);
		grid3.transientNamescope = nameScope;
		stackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelNoDTC", (object)stackLayout);
		if (stackLayout.StyleId == null)
		{
			stackLayout.StyleId = "panelNoDTC";
		}
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelDeepDTCHint", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "labelDeepDTCHint";
		}
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbFinished", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "lbFinished";
		}
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cvDTC", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cvDTC";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCancel", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnCancel";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridFinishButtonsRead", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "gridFinishButtonsRead";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBack", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnBack";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnExportReport", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnExportReport";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnClear", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnClear";
		}
		grid2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridFinishButtonsClear", (object)grid2);
		if (grid2.StyleId == null)
		{
			grid2.StyleId = "gridFinishButtonsClear";
		}
		button.transientNamescope = nameScope;
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRead", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnRead";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		panelNoDTC = stackLayout;
		labelDeepDTCHint = label2;
		lbFinished = label3;
		cvDTC = collectionView;
		this.activityFrame = activityFrame;
		btnCancel = settingsButton;
		gridFinishButtonsRead = grid;
		btnBack = settingsButton2;
		btnExportReport = settingsButton3;
		btnClear = settingsButton4;
		gridFinishButtonsClear = grid2;
		btnRead = button2;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnDtcErrors";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dTCWizardResultsPage.SetBinding(Page.TitleProperty, binding);
		dTCWizardResultsPage.Loaded += dTCWizardResultsPage.ContentPage_Loaded;
		dTCWizardResultsPage.SetValue(NavigationPage.HasBackButtonProperty, false);
		dTCWizardResultsPage.Resources.Add("DTCStatusCollectionToStringConverter", value);
		dTCWizardResultsPage.Resources.Add("DTCDescriptionCollectionToStringConverter", value2);
		dTCWizardResultsPage.Resources.Add("DTCCodeToStringConverter", value3);
		dTCWizardResultsPage.Resources.Add("EmptyStringToFalseConverter", value4);
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = grid3;
		array[1] = dTCWizardResultsPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[3] { nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(24, 9)));
		object obj2 = staticResourceExtension10.ProvideValue(xamlServiceProvider);
		grid3.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		grid3.SetValue(Grid.RowSpacingProperty, 4.0);
		stackLayout.SetValue(Grid.RowProperty, 0);
		stackLayout.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		stackLayout.SetValue(StackLayout.OrientationProperty, StackOrientation.Vertical);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		translateExtension2.Text = "dtc_NoDTC";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		stackLayout.Children.Add(label);
		translateExtension3.Text = "dtc_OldStyle_NoDTCDeepRecommendation";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding3);
		stackLayout.Children.Add(label2);
		grid3.Children.Add(stackLayout);
		label3.SetValue(Grid.RowProperty, 0);
		label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		translateExtension4.Text = "dtc_OldStyle_DTCClearFinished";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding4);
		grid3.Children.Add(label3);
		collectionView.SetValue(Grid.RowProperty, 0);
		staticResourceExtension2.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = collectionView;
		array2[1] = grid3;
		array2[2] = dTCWizardResultsPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, View.MarginProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 13)));
		object obj4 = staticResourceExtension11.ProvideValue(xamlServiceProvider2);
		collectionView.SetValue(View.MarginProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(Thickness)obj4) : obj4);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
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
		object[] array3 = new object[0 + 4];
		array3[0] = dataTemplate;
		array3[1] = collectionView;
		array3[2] = grid3;
		array3[3] = dTCWizardResultsPage;
		object[] parentValues = array3;
		DTCWizardResultsPage root = dTCWizardResultsPage;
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
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Label label4 = new Label();
			TranslateExtension translateExtension11 = new TranslateExtension();
			Span span = new Span();
			BindingExtension bindingExtension2 = new BindingExtension();
			Span span2 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label5 = new Label();
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Label label6 = new Label();
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			Label label7 = new Label();
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
			TranslateExtension translateExtension12 = new TranslateExtension();
			Label label8 = new Label();
			VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
			IconButton iconButton = new IconButton();
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			Grid grid4 = new Grid();
			Grid grid5 = new Grid();
			NameScope nameScope127 = new NameScope();
			NameScope.SetNameScope(grid5, nameScope127);
			tapGestureRecognizer.transientNamescope = nameScope127;
			label4.transientNamescope = nameScope127;
			((INameScope)nameScope127).RegisterName("labelCode", (object)label4);
			if (label4.StyleId == null)
			{
				label4.StyleId = "labelCode";
			}
			verticalStackLayout.transientNamescope = nameScope127;
			label5.transientNamescope = nameScope127;
			formattedString.transientNamescope = nameScope127;
			span.transientNamescope = nameScope127;
			span2.transientNamescope = nameScope127;
			label6.transientNamescope = nameScope127;
			label7.transientNamescope = nameScope127;
			label8.transientNamescope = nameScope127;
			iconButton.transientNamescope = nameScope127;
			((INameScope)nameScope127).RegisterName("ClearOneLinkButton", (object)iconButton);
			if (iconButton.StyleId == null)
			{
				iconButton.StyleId = "ClearOneLinkButton";
			}
			grid4.transientNamescope = nameScope127;
			grid5.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid5.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			tapGestureRecognizer.Tapped += root.DTCItem_Tapped;
			grid5.GestureRecognizers.Add(tapGestureRecognizer);
			label4.SetValue(Grid.RowProperty, 0);
			label4.SetValue(Grid.ColumnProperty, 0);
			label4.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension19.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length;
			object[] array11 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array11, 2, length);
			array11[0] = label4;
			array11[1] = grid5;
			object obj15;
			xamlServiceProvider12.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array11, Label.FontSizeProperty, new NameScope[7] { nameScope127, nameScope127, nameScope127, nameScope49, nameScope43, nameScope17, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 29)));
			object obj16 = staticResourceExtension27.ProvideValue(xamlServiceProvider12);
			label4.SetValue(Label.FontSizeProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? ((object)(double)obj16) : obj16);
			staticResourceExtension20.Key = "DTCCodeToStringConverter";
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
			{
				Key = "DTCCodeToStringConverter"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length2;
			object[] array12 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array12, 3, length2);
			array12[0] = bindingExtension;
			array12[1] = label4;
			array12[2] = grid5;
			object obj17;
			xamlServiceProvider13.Add(typeFromHandle11, obj17 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope127, nameScope127, nameScope127, nameScope127, nameScope49, nameScope43, nameScope17, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 29)));
			object converter = staticResourceExtension28.ProvideValue(xamlServiceProvider13);
			bindingExtension.Converter = (IValueConverter)converter;
			bindingExtension.Path = "Code";
			bindingExtension.TypedBinding = new TypedBinding<DTCItemV2, string>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.Code, true) : default((string, bool)), (DTCItemV2 P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Code = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "Code")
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
			label4.SetBinding(Label.TextProperty, typedBinding);
			grid5.Children.Add(label4);
			verticalStackLayout.SetValue(Grid.RowProperty, 1);
			verticalStackLayout.SetValue(Grid.ColumnProperty, 0);
			span.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
			translateExtension11.Text = "dtc_OldStyle_ECU";
			BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
			span.SetBinding(Span.TextProperty, binding13);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
			bindingExtension2.Path = "ECU";
			bindingExtension2.TypedBinding = new TypedBinding<DTCItemV2, string>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.ECU, true) : default((string, bool)), (DTCItemV2 P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.ECU = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "ECU")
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
			span2.SetBinding(Span.TextProperty, typedBinding2);
			formattedString.Spans.Add(span2);
			label5.SetValue(Label.FormattedTextProperty, formattedString);
			verticalStackLayout.Children.Add(label5);
			staticResourceExtension21.Key = "DTCStatusCollectionToStringConverter";
			StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
			{
				Key = "DTCStatusCollectionToStringConverter"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length3;
			object[] array13 = new object[(length3 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array13, 4, length3);
			array13[0] = bindingExtension3;
			array13[1] = label6;
			array13[2] = verticalStackLayout;
			array13[3] = grid5;
			object obj18;
			xamlServiceProvider14.Add(typeFromHandle12, obj18 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope127, nameScope127, nameScope127, nameScope127, nameScope127, nameScope49, nameScope43, nameScope17, nameScope2 }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(73, 33)));
			object converter2 = staticResourceExtension29.ProvideValue(xamlServiceProvider14);
			bindingExtension3.Converter = (IValueConverter)converter2;
			bindingExtension3.Path = "Statuses";
			bindingExtension3.TypedBinding = new TypedBinding<DTCItemV2, List<DTCStatusHelper.DTCStatus>>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.Statuses, true) : default((List<DTCStatusHelper.DTCStatus>, bool)), (DTCItemV2 P_0, List<DTCStatusHelper.DTCStatus> P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Statuses = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "Statuses")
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
			label6.SetBinding(Label.FormattedTextProperty, typedBinding3);
			bindingExtension4.Path = "StatusVisible";
			bindingExtension4.TypedBinding = new TypedBinding<DTCItemV2, bool>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.StatusVisible, true) : default((bool, bool)), null, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "StatusVisible")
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
			label6.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
			label6.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			verticalStackLayout.Children.Add(label6);
			staticResourceExtension22.Key = "SmallFontSize";
			StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
			{
				Key = "SmallFontSize"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length4;
			object[] array14 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array14, 3, length4);
			array14[0] = label7;
			array14[1] = verticalStackLayout;
			array14[2] = grid5;
			object obj19;
			xamlServiceProvider15.Add(typeFromHandle13, obj19 = new SimpleValueTargetProvider(array14, Label.FontSizeProperty, new NameScope[8] { nameScope127, nameScope127, nameScope127, nameScope127, nameScope49, nameScope43, nameScope17, nameScope2 }, root));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj19);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj19);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(79, 33)));
			object obj20 = staticResourceExtension30.ProvideValue(xamlServiceProvider15);
			label7.SetValue(Label.FontSizeProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? ((object)(double)obj20) : obj20);
			staticResourceExtension23.Key = "DTCDescriptionCollectionToStringConverter";
			StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
			{
				Key = "DTCDescriptionCollectionToStringConverter"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length5;
			object[] array15 = new object[(length5 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array15, 4, length5);
			array15[0] = bindingExtension5;
			array15[1] = label7;
			array15[2] = verticalStackLayout;
			array15[3] = grid5;
			object obj21;
			xamlServiceProvider16.Add(typeFromHandle14, obj21 = new SimpleValueTargetProvider(array15, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope127, nameScope127, nameScope127, nameScope127, nameScope127, nameScope49, nameScope43, nameScope17, nameScope2 }, root));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj21);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj21);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 33)));
			object converter3 = staticResourceExtension31.ProvideValue(xamlServiceProvider16);
			bindingExtension5.Converter = (IValueConverter)converter3;
			bindingExtension5.Path = "Descriptions";
			bindingExtension5.TypedBinding = new TypedBinding<DTCItemV2, ObservableCollection<BrandAndDescription>>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.Descriptions, true) : default((ObservableCollection<BrandAndDescription>, bool)), (DTCItemV2 P_0, ObservableCollection<BrandAndDescription> P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Descriptions = P_1;
				}
			}, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "Descriptions")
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
			label7.SetBinding(Label.FormattedTextProperty, typedBinding5);
			bindingExtension6.Path = "DescriptionsVisible";
			bindingExtension6.TypedBinding = new TypedBinding<DTCItemV2, bool>((DTCItemV2 P_0) => (P_0 != null) ? (P_0.DescriptionsVisible, true) : default((bool, bool)), null, new Tuple<Func<DTCItemV2, object>, string>[1]
			{
				new Tuple<Func<DTCItemV2, object>, string>((DTCItemV2 P_0) => P_0, "DescriptionsVisible")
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
			label7.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
			label7.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			verticalStackLayout.Children.Add(label7);
			label8.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
			staticResourceExtension24.Key = "SmallFontSize";
			StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
			{
				Key = "SmallFontSize"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IProvideValueTarget);
			int length6;
			object[] array16 = new object[(length6 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array16, 3, length6);
			array16[0] = label8;
			array16[1] = verticalStackLayout;
			array16[2] = grid5;
			object obj22;
			xamlServiceProvider17.Add(typeFromHandle15, obj22 = new SimpleValueTargetProvider(array16, Label.FontSizeProperty, new NameScope[8] { nameScope127, nameScope127, nameScope127, nameScope127, nameScope49, nameScope43, nameScope17, nameScope2 }, root));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj22);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj22);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(85, 33)));
			object obj23 = staticResourceExtension32.ProvideValue(xamlServiceProvider17);
			label8.SetValue(Label.FontSizeProperty, (obj23 == null || !typeof(BindingBase).IsAssignableFrom(obj23.GetType())) ? ((object)(double)obj23) : obj23);
			label8.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			translateExtension12.Text = "dtc_TapToGetDescription";
			BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
			label8.SetBinding(Label.TextProperty, binding14);
			verticalStackLayout.Children.Add(label8);
			grid5.Children.Add(verticalStackLayout);
			iconButton.SetValue(Grid.RowProperty, 0);
			iconButton.SetValue(Grid.RowSpanProperty, 2);
			iconButton.SetValue(Grid.ColumnProperty, 1);
			iconButton.SetValue(IconButton.IconHeightProperty, 32.0);
			iconButton.SetValue(IconButton.IconSourceProperty, ImageSource.FromFile("toolbar_recycle.png"));
			iconButton.SetValue(IconButton.IconWidthProperty, 32.0);
			iconButton.Tapped += root.ClearOneLinkButton_Clicked;
			iconButton.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
			grid5.Children.Add(iconButton);
			grid4.SetValue(Grid.RowProperty, 2);
			grid4.SetValue(Grid.ColumnProperty, 0);
			grid4.SetValue(Grid.ColumnSpanProperty, 2);
			grid4.SetValue(View.MarginProperty, new Thickness(0.0, 3.0));
			staticResourceExtension25.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
			Type? typeFromHandle16 = typeof(IProvideValueTarget);
			int length7;
			object[] array17 = new object[(length7 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array17, 3, length7);
			array17[0] = appThemeBindingExtension3;
			array17[1] = grid4;
			array17[2] = grid5;
			object obj24;
			xamlServiceProvider18.Add(typeFromHandle16, obj24 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope127, nameScope127, nameScope127, nameScope127, nameScope49, nameScope43, nameScope17, nameScope2 }, root));
			xamlServiceProvider18.Add(typeof(IReferenceProvider), obj24);
			xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj24);
			xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 29)));
			object dark3 = staticResourceExtension33.ProvideValue(xamlServiceProvider18);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension26.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
			Type? typeFromHandle17 = typeof(IProvideValueTarget);
			int length8;
			object[] array18 = new object[(length8 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array18, 3, length8);
			array18[0] = appThemeBindingExtension3;
			array18[1] = grid4;
			array18[2] = grid5;
			object obj25;
			xamlServiceProvider19.Add(typeFromHandle17, obj25 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope127, nameScope127, nameScope127, nameScope127, nameScope49, nameScope43, nameScope17, nameScope2 }, root));
			xamlServiceProvider19.Add(typeof(IReferenceProvider), obj25);
			xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj25);
			xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 29)));
			object light3 = staticResourceExtension34.ProvideValue(xamlServiceProvider19);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
			xamlServiceProvider20.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid4, VisualElement.BackgroundProperty));
			xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 29)));
			BindingBase binding15 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider20);
			grid4.SetBinding(VisualElement.BackgroundProperty, binding15);
			grid4.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid5.Children.Add(grid4);
			return grid5;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid3.Children.Add(collectionView);
		activityFrame.SetValue(Grid.RowProperty, 1);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid3.Children.Add(activityFrame);
		translateExtension5.Text = "common_Cancel";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsButton.SetValue(Grid.RowProperty, 2);
		staticResourceExtension3.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = settingsButton;
		array4[1] = grid3;
		array4[2] = dTCWizardResultsPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array4, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 13)));
		object obj6 = staticResourceExtension12.ProvideValue(xamlServiceProvider3);
		settingsButton.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(Thickness)obj6) : obj6);
		staticResourceExtension4.Key = "DarkError";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = appThemeBindingExtension;
		array5[1] = settingsButton;
		array5[2] = grid3;
		array5[3] = dTCWizardResultsPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(125, 13)));
		object dark = staticResourceExtension13.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension5.Key = "LightError";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension;
		array6[1] = settingsButton;
		array6[2] = grid3;
		array6[3] = dTCWizardResultsPage;
		object obj8;
		xamlServiceProvider5.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(125, 13)));
		object light = staticResourceExtension14.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsButton, VisualElement.BackgroundColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(125, 13)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		settingsButton.SetBinding(VisualElement.BackgroundColorProperty, binding6);
		settingsButton.Tapped += dTCWizardResultsPage.btnCancel_Clicked;
		settingsButton.SetValue(SettingsItemBase.TitleColorProperty, Colors.White);
		grid3.Children.Add(settingsButton);
		grid.SetValue(Grid.RowProperty, 2);
		staticResourceExtension6.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = grid;
		array7[1] = grid3;
		array7[2] = dTCWizardResultsPage;
		object obj9;
		xamlServiceProvider7.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array7, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 13)));
		object obj10 = staticResourceExtension15.ProvideValue(xamlServiceProvider7);
		grid.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(Thickness)obj10) : obj10);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		grid.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		translateExtension6.Text = "common_Back";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsButton2.SetValue(Grid.ColumnProperty, 0);
		settingsButton2.Tapped += dTCWizardResultsPage.btnBack_Clicked;
		grid.Children.Add(settingsButton2);
		translateExtension7.Text = "common_Export";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsButton3.SetValue(Grid.ColumnProperty, 1);
		settingsButton3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsButton3.Tapped += dTCWizardResultsPage.btnExportReport_Clicked;
		grid.Children.Add(settingsButton3);
		translateExtension8.Text = "dtc_btnClear";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsButton4.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension7.Key = "DarkError";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension2;
		array8[1] = settingsButton4;
		array8[2] = grid;
		array8[3] = grid3;
		array8[4] = dTCWizardResultsPage;
		object obj11;
		xamlServiceProvider8.Add(typeFromHandle7, obj11 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(151, 17)));
		object dark2 = staticResourceExtension16.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension8.Key = "LightError";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = appThemeBindingExtension2;
		array9[1] = settingsButton4;
		array9[2] = grid;
		array9[3] = grid3;
		array9[4] = dTCWizardResultsPage;
		object obj12;
		xamlServiceProvider9.Add(typeFromHandle8, obj12 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(151, 17)));
		object light2 = staticResourceExtension17.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		xamlServiceProvider10.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsButton4, VisualElement.BackgroundColorProperty));
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(151, 17)));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider10);
		settingsButton4.SetBinding(VisualElement.BackgroundColorProperty, binding10);
		settingsButton4.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		settingsButton4.Tapped += dTCWizardResultsPage.btnClear_Clicked;
		settingsButton4.SetValue(SettingsItemBase.TitleColorProperty, Colors.White);
		grid.Children.Add(settingsButton4);
		grid3.Children.Add(grid);
		grid2.SetValue(Grid.RowProperty, 2);
		staticResourceExtension9.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 3];
		array10[0] = grid2;
		array10[1] = grid3;
		array10[2] = dTCWizardResultsPage;
		object obj13;
		xamlServiceProvider11.Add(typeFromHandle9, obj13 = new SimpleValueTargetProvider(array10, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCWizardResultsPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(160, 13)));
		object obj14 = staticResourceExtension18.ProvideValue(xamlServiceProvider11);
		grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(Thickness)obj14) : obj14);
		grid2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		button.SetValue(Grid.ColumnProperty, 0);
		button.Clicked += dTCWizardResultsPage.btnBack_Clicked;
		button.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		translateExtension9.Text = "common_Back";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		button.SetBinding(Button.TextProperty, binding11);
		grid2.Children.Add(button);
		button2.SetValue(Grid.ColumnProperty, 1);
		button2.Clicked += dTCWizardResultsPage.btnRead_Clicked;
		button2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		button2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("true"));
		translateExtension10.Text = "dtc_btnRead";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		button2.SetBinding(Button.TextProperty, binding12);
		grid2.Children.Add(button2);
		grid3.Children.Add(grid2);
		complexAdViewV.SetValue(Grid.RowProperty, 4);
		grid3.Children.Add(complexAdViewV);
		dTCWizardResultsPage.SetValue(ContentPage.ContentProperty, grid3);
	}
}
