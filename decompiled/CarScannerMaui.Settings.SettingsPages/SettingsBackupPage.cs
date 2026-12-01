using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Backup;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsBackupPage.xaml")]
public class SettingsBackupPage : ContentPage
{
	private bool _busy;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout stackButtons;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCreateBackup;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnRestoreFromBackup;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout legacyBackupStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public SettingsBackupPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsBackupPage.xaml.cs", 18);
		InitializeComponent();
		LoadFiles();
	}

	private void LoadFiles()
	{
		List<FileSystemElement> files = BackupManager.GetFiles();
		BindableLayout.SetItemsSource(legacyBackupStack, files);
		legacyBackupStack.IsVisible = files.Count > 0;
	}

	private async void oldBackupFile_Tapped(object sender, EventArgs e)
	{
		if (_busy || !(sender is BindableObject { BindingContext: var bindingContext }) || !(bindingContext is FileSystemElement file))
		{
			return;
		}
		string delete = Translate.GetString("common_Delete");
		string export = Translate.GetString("common_Export");
		string restore = Translate.GetString("backup_RestoreBackup");
		string text = await this.DisplayActionSheetCustom(new string[3] { restore, export, delete });
		if (text == delete)
		{
			try
			{
				File.Delete(file.Path);
				LoadFiles();
				return;
			}
			catch (Exception ex)
			{
				Log(ex);
				await ShowErrorAsync(ex.Message);
				return;
			}
		}
		if (text == export)
		{
			await ShareFileAsync(file.Path, sender as VisualElement);
		}
		else if (text == restore)
		{
			await RestoreFromFileAsync(file);
		}
	}

	private async Task RestoreFromFileAsync(FileSystemElement file)
	{
		if (_busy)
		{
			return;
		}
		string title = string.Format(Translate.GetString("backup_RestoreBackupConfirmationTitle"), file.Name);
		if (!(await DisplayAlert(title, Translate.GetString("backup_RestoreBackupConfirmationText"), "OK", Translate.GetString("common_Cancel"))))
		{
			return;
		}
		_busy = true;
		stackButtons.IsEnabled = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		activityFrame.IsVisible = true;
		try
		{
			Progress<string> progress = new Progress<string>((string text) =>
			{
				activityFrame.Text = text;
			});
			BackupRestoreResult backupRestoreResult = await Task.Run(() => BackupManager.LoadFromBackupDetailed(file, progress));
			activityFrame.IsVisible = false;
			if (!backupRestoreResult.Success)
			{
				await ShowErrorAsync(backupRestoreResult.ErrorMessage ?? "Unknown restore error.");
				return;
			}
			await DisplayAlert(Translate.GetString("backup_RestoreFinishedTitle"), string.Format(Translate.GetString("backup_RestoreFinishedText"), backupRestoreResult.CarName), "OK");
			await AppNavigation.GoToRootAsync();
		}
		catch (Exception ex)
		{
			Log(ex);
			await ShowErrorAsync(ex.Message);
		}
		finally
		{
			activityFrame.IsVisible = false;
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			stackButtons.IsEnabled = true;
			_busy = false;
		}
	}

	private async Task ShareFileAsync(string path, VisualElement? anchor)
	{
		try
		{
			if (!File.Exists(path))
			{
				throw new FileNotFoundException("Backup file not found.", path);
			}
			if (OperatingSystem.IsAndroid())
			{
				string exportFile = Translate.GetString("common_ExportFile");
				string exportSend = Translate.GetString("common_ExportSend");
				string text = await this.DisplayActionSheetCustom(exportFile, exportSend);
				if (text == exportSend)
				{
					await Email.ComposeAsync(new EmailMessage("Car Scanner Backup", "")
					{
						Attachments = 
						{
							new EmailAttachment(path)
						}
					});
					return;
				}
				if (text != exportFile)
				{
					return;
				}
			}
			await Share.RequestAsync(new ShareFileRequest(new ShareFile(path))
			{
				PresentationSourceBounds = GetShareBounds(anchor ?? btnCreateBackup)
			});
		}
		catch (Exception ex)
		{
			Log(ex);
			await ShowErrorAsync(ex.Message);
		}
	}

	private static Rect GetShareBounds(VisualElement? element)
	{
		if (!OperatingSystem.IsIOS() || DeviceInfo.Idiom != DeviceIdiom.Tablet)
		{
			return Rect.Zero;
		}
		if (element == null || element.Width <= 0.0 || element.Height <= 0.0)
		{
			return new Rect(1.0, 1.0, 1.0, 1.0);
		}
		double num = element.X;
		double num2 = element.Y;
		for (Element parent = element.Parent; parent != null; parent = parent.Parent)
		{
			if (parent is ScrollView scrollView)
			{
				num -= scrollView.ScrollX;
				num2 -= scrollView.ScrollY;
			}
			if (parent is VisualElement visualElement)
			{
				num += visualElement.X;
				num2 += visualElement.Y;
			}
		}
		return new Rect(num, num2, Math.Max(1.0, element.Width), Math.Max(1.0, element.Height));
	}

	private async void btnCreateBackup_Tapped(object sender, EventArgs e)
	{
		if (_busy)
		{
			return;
		}
		_busy = true;
		stackButtons.IsEnabled = false;
		try
		{
			bool includeRecords = await DisplayAlert(Translate.GetString("backup_IncludeDataRecordsTitle"), Translate.GetString("backup_IncludeDataRecordsText"), Translate.GetString("common_Yes"), Translate.GetString("common_No"));
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			activityFrame.IsVisible = true;
			Progress<(int, string)> progress = new Progress<(int, string)>(((int, string) tuple) =>
			{
				activityFrame.Text = $"{tuple.Item2}\n{tuple.Item1}%";
			});
			BackupCreateResult result = await Task.Run(() => BackupManager.CreateBackupDetailed(includeRecords, progress));
			activityFrame.IsVisible = false;
			if (!result.Success)
			{
				await ShowErrorAsync(result.ErrorMessage ?? "Unknown backup error.");
				return;
			}
			if (result.SkippedFiles.Count > 0)
			{
				string value = string.Join("\n", result.SkippedFiles.Take(5));
				string value2 = ((result.SkippedFiles.Count > 5) ? $"\n... +{result.SkippedFiles.Count - 5}" : "");
				await DisplayAlert("Backup created with warnings", $"Files skipped: {result.SkippedFiles.Count}\n{value}{value2}", "OK");
			}
			await Share.RequestAsync(new ShareFileRequest(new ShareFile(result.Path))
			{
				PresentationSourceBounds = GetShareBounds(btnCreateBackup)
			});
		}
		catch (Exception ex)
		{
			Log(ex);
			await ShowErrorAsync(ex.Message);
		}
		finally
		{
			activityFrame.IsVisible = false;
			stackButtons.IsEnabled = true;
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			_busy = false;
		}
	}

	private async void btnRestoreFromBackup_Tapped(object sender, EventArgs e)
	{
		if (_busy)
		{
			return;
		}
		stackButtons.IsEnabled = false;
		try
		{
			FileResult fileResult = await FilePicker.PickAsync();
			if (fileResult == null)
			{
				return;
			}
			if (!fileResult.FileName.EndsWith(".cbz", StringComparison.OrdinalIgnoreCase))
			{
				await ShowErrorAsync("Please select a Car Scanner .cbz backup.");
				return;
			}
			FileSystemElement file = new FileSystemElement(fileResult.FullPath ?? fileResult.FileName, FileSystemElementType.File, isRoot: false, fileResult);
			await RestoreFromFileAsync(file);
		}
		catch (Exception ex)
		{
			Log(ex);
			await ShowErrorAsync(ex.Message);
		}
		finally
		{
			stackButtons.IsEnabled = true;
		}
	}

	private Task ShowErrorAsync(string message)
	{
		return DisplayAlert("Backup error", message, "OK");
	}

	private static void Log(Exception ex)
	{
		LifecycleLogger.Log("SettingsBackupPage: " + ex, "Log", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsBackupPage.xaml.cs", 200, writeToLog: true);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("stackButtons")]
	[MemberNotNull("btnCreateBackup")]
	[MemberNotNull("btnRestoreFromBackup")]
	[MemberNotNull("legacyBackupStack")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		SettingsBackupPage settingsBackupPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsBackupPage = this) ?? new NameScope());
		NameScope.SetNameScope(settingsBackupPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsBackupPage);
		if (settingsBackupPage.StyleId == null)
		{
			settingsBackupPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("stackButtons", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "stackButtons";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCreateBackup", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnCreateBackup";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRestoreFromBackup", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnRestoreFromBackup";
		}
		label.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("legacyBackupStack", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "legacyBackupStack";
		}
		boxView.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = settingsBackupPage;
		stackButtons = verticalStackLayout2;
		btnCreateBackup = settingsButton;
		btnRestoreFromBackup = settingsButton2;
		legacyBackupStack = verticalStackLayout;
		this.activityFrame = activityFrame;
		translateExtension.Text = "settingsRoot_BackupTitle";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsBackupPage.SetBinding(Page.TitleProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout2;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = settingsBackupPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsBackupPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(18, 56)));
		object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "backup_CreateBackup";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsButton.Tapped += settingsBackupPage.btnCreateBackup_Tapped;
		verticalStackLayout2.Children.Add(settingsButton);
		translateExtension3.Text = "backup_RestoreBackup";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsButton2.Tapped += settingsBackupPage.btnRestoreFromBackup_Tapped;
		verticalStackLayout2.Children.Add(settingsButton2);
		referenceExtension.Name = "legacyBackupStack";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 6];
		array2[0] = bindingExtension;
		array2[1] = label;
		array2[2] = verticalStackLayout2;
		array2[3] = scrollView;
		array2[4] = grid;
		array2[5] = settingsBackupPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsBackupPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		bindingExtension.Source = source;
		bindingExtension.Path = "IsVisible";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsBackupPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		label.SetBinding(VisualElement.IsVisibleProperty, binding4);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label;
		array3[1] = verticalStackLayout2;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = settingsBackupPage;
		object obj4;
		xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsBackupPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 21)));
		object obj5 = staticResourceExtension7.ProvideValue(xamlServiceProvider4);
		label.SetValue(VisualElement.StyleProperty, (obj5 == null || !typeof(BindingBase).IsAssignableFrom(obj5.GetType())) ? obj5 : obj5);
		label.SetValue(Label.TextProperty, "Legacy backup");
		verticalStackLayout2.Children.Add(label);
		staticResourceExtension3.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = verticalStackLayout;
		array4[1] = verticalStackLayout2;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = settingsBackupPage;
		object obj6;
		xamlServiceProvider5.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsBackupPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 65)));
		object obj7 = staticResourceExtension8.ProvideValue(xamlServiceProvider5);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj7 == null || !typeof(BindingBase).IsAssignableFrom(obj7.GetType())) ? obj7 : obj7);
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
		object[] array5 = new object[0 + 6];
		array5[0] = dataTemplate;
		array5[1] = verticalStackLayout;
		array5[2] = verticalStackLayout2;
		array5[3] = scrollView;
		array5[4] = grid;
		array5[5] = settingsBackupPage;
		object[] parentValues = array5;
		SettingsBackupPage root = settingsBackupPage;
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
			BindingExtension bindingExtension2 = new BindingExtension();
			SettingsAction settingsAction = new SettingsAction();
			NameScope nameScope55 = new NameScope();
			NameScope.SetNameScope(settingsAction, nameScope55);
			((INameScope)nameScope55).RegisterName("oldBackupFile", (object)settingsAction);
			if (settingsAction.StyleId == null)
			{
				settingsAction.StyleId = "oldBackupFile";
			}
			bindingExtension2.Path = "Name";
			bindingExtension2.TypedBinding = new TypedBinding<FileSystemElement, string>((FileSystemElement P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (FileSystemElement P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Name = P_1;
				}
			}, new Tuple<Func<FileSystemElement, object>, string>[1]
			{
				new Tuple<Func<FileSystemElement, object>, string>((FileSystemElement P_0) => P_0, "Name")
			});
			bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
			bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
			bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
			bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
			bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
			bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
			bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
			bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
			BindingBase typedBinding = bindingExtension2.TypedBinding;
			settingsAction.SetBinding(SettingsItemBase.TitleProperty, typedBinding);
			settingsAction.Tapped += root.oldBackupFile_Tapped;
			return settingsAction;
		};
		verticalStackLayout.SetValue(BindableLayout.ItemTemplateProperty, dataTemplate);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 21)));
		object obj8 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(bool)obj8) : obj8);
		staticResourceExtension4.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = appThemeBindingExtension;
		array6[1] = boxView;
		array6[2] = verticalStackLayout2;
		array6[3] = scrollView;
		array6[4] = grid;
		array6[5] = settingsBackupPage;
		object obj9;
		xamlServiceProvider7.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsBackupPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 21)));
		object light = staticResourceExtension9.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension.Light = light;
		staticResourceExtension5.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = appThemeBindingExtension;
		array7[1] = boxView;
		array7[2] = verticalStackLayout2;
		array7[3] = scrollView;
		array7[4] = grid;
		array7[5] = settingsBackupPage;
		object obj10;
		xamlServiceProvider8.Add(typeFromHandle7, obj10 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsBackupPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 21)));
		object dark = staticResourceExtension10.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 21)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider9);
		boxView.SetBinding(BoxView.ColorProperty, binding5);
		verticalStackLayout2.Children.Add(boxView);
		scrollView.Content = verticalStackLayout2;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		settingsBackupPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
