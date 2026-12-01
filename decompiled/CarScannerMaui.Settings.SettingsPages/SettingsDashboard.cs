using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ProxySettings;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Dashboard.Views;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ProfilesV2;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SkiaSharp;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsDashboard.xaml")]
public class SettingsDashboard : ContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private FakePid fakePid = new FakePid(0.0, 7000.0)
	{
		Units = UnitsHelper.Units.rpm
	};

	private DashboardItemViewModel dashVM;

	private BaseDashboardItemView dashView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid previewGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyDashboardTheme;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnPickBackgroundImage;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetImage;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnBackup;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnRestore;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetDashboard;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryCarPlayRefreshInterval;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryCarPlayMaxNumberOfItemsOnScreen;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryCarPlayDashboardMaxItemsPerRow;

	public SettingsDashboard()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 23);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_Dashboard");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 47);
			InitializeComponent();
			BuildPreview();
			SharedSettings.Current.PropertyChanged -= SharedSettings_PropertyChanged;
			SharedSettings.Current.PropertyChanged += SharedSettings_PropertyChanged;
			if (CarPlayManager.Instance.IsConnected)
			{
				entryCarPlayMaxNumberOfItemsOnScreen.IsVisible = true;
				entryCarPlayDashboardMaxItemsPerRow.IsVisible = true;
				entryCarPlayRefreshInterval.IsVisible = true;
				if (OperatingSystem.IsIOS())
				{
					entryCarPlayMaxNumberOfItemsOnScreen.Description = "";
				}
			}
			if (OperatingSystem.IsAndroid())
			{
				entryCarPlayMaxNumberOfItemsOnScreen.IsVisible = true;
			}
			wasLoaded = true;
		}
		if (wasLoaded)
		{
			UpdateResetImageVisibility();
		}
		base.OnNavigatedTo(args);
	}

	private void SharedSettings_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "DashboardTheme")
		{
			BuildPreview();
		}
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		LifecycleLogger.LogFire("OnNavigatedFrom", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 98);
		SharedSettings.Current.PropertyChanged -= SharedSettings_PropertyChanged;
		fakePid?.Stop();
		dashView?.ClearResources();
		base.OnNavigatedFrom(args);
	}

	private void BuildPreview()
	{
		if (dashView != null)
		{
			previewGrid.Children.Clear();
			dashView.ClearResources();
			fakePid.Stop();
		}
		DashboardItem item = new DashboardItem
		{
			ItemType = DashboardItemTypes.Gauge,
			Minimum = 0.0,
			Maximum = 7000.0,
			ShowAvg = false,
			ShowMinMax = false,
			GaugeRedRangeColor = Colors.Red,
			GaugeRedRangeEndValue = 6000.0,
			GaugeRedRangeStartValue = 7000.0,
			GaugeRedRangeVisible = true,
			CustomInterval = 1000.0,
			UseCustomInterval = true,
			TitleFontSize = 0.0,
			HighWarningValueStart = 6000.0,
			HighWarningValueChangeColor = true,
			HighWarningValueColor = Colors.Red,
			OverrideName = false,
			CustomName = "",
			DashboardItemTitlePosition = DashboardItemTitlePositions.Bottom,
			DataSources = 
			{
				new DashboardItemDataSource
				{
					ItemColor = Colors.DarkRed,
					PID_Id = 0
				}
			}
		};
		switch (SharedSettings.Current.DashboardTheme)
		{
		case DashboardThemes.CarScanner:
			item.ApplyCarScannerTheme();
			break;
		case DashboardThemes.Dark:
			item.ApplyDarkTheme();
			break;
		case DashboardThemes.Light:
			item.ApplyLightTheme();
			break;
		}
		dashVM = new DashboardItemViewModel(item);
		dashVM.FirstLiveDataModel.SelectedPID = fakePid;
		fakePid.Steps = 7;
		dashView = new BaseDashboardItemView
		{
			BindingContext = dashVM,
			HorizontalOptions = LayoutOptions.Fill
		};
		fakePid.Start();
		previewGrid.Children.Add(dashView);
	}

	private void btnApplyDashboardTheme_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnApplyDashboardTheme_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 181);
		if (string.IsNullOrEmpty(SharedSettings.Current.DashboardV2) && string.IsNullOrEmpty(SharedSettings.Current.Dashboard))
		{
			return;
		}
		List<DashboardPageModel> list = DashboardConfirurationHelper.Load();
		foreach (DashboardPageModel item in list)
		{
			foreach (DashboardItem item2 in item.Items)
			{
				item2.ApplyCurrentTheme();
			}
		}
		DashboardConfirurationHelper.Save(list);
	}

	private async void btnPickBackgroundImage_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPickBackgroundImage_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 197);
		if (sender is View view)
		{
			view.IsEnabled = false;
		}
		try
		{
			using Stream img_stream = await PlatformHelper.CommonService.PickImageStreamAsync();
			if (img_stream == null)
			{
				return;
			}
			try
			{
				string[] dashboardBackgroundFiles = GetDashboardBackgroundFiles();
				foreach (string path in dashboardBackgroundFiles)
				{
					try
					{
						File.Delete(path);
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception)
			{
			}
			string filepath = FileSystemHelper.GetLocalFilePath("dashbg_" + DateTime.Now.Ticks);
			try
			{
				DisplayInfo mainDisplayInfo = DeviceDisplay.MainDisplayInfo;
				int val = (int)mainDisplayInfo.Width;
				int val2 = (int)mainDisplayInfo.Height;
				int val3 = (int)((double)Math.Max(val, val2) * 1.5);
				val3 = Math.Min(val3, 4096);
				await CreateScaledCopyAsync(img_stream, filepath, val3);
			}
			catch (Exception ex3)
			{
				_ = ex3;
				using FileStream fstream = File.Create(filepath);
				_ = 2;
				try
				{
					await img_stream.CopyToAsync(fstream);
				}
				catch (Exception)
				{
				}
			}
			UpdateResetImageVisibility();
			List<DashboardPageModel> pages = DashboardConfirurationHelper.Load();
			await Task.Delay(1000);
			if (!pages.Any((DashboardPageModel page) => page.Items.Any((DashboardItem item) => item.BackgroundColor != Colors.Transparent || item.ShowGradientBackground)))
			{
				return;
			}
			if (await DisplayAlert(Translate.GetString("settingsDashboard_DashSetItemsToTransparentTitle"), Translate.GetString("settingsDashboard_DashSetItemsToTransparentText"), Translate.GetString("common_Yes"), Translate.GetString("common_No")))
			{
				foreach (DashboardPageModel item in pages)
				{
					foreach (DashboardItem item2 in item.Items)
					{
						item2.BackgroundColor = Colors.Transparent;
						item2.ShowGradientBackground = false;
					}
				}
			}
			DashboardConfirurationHelper.Save(pages);
		}
		catch (Exception ex5)
		{
			if (!(ex5 is TaskCanceledException))
			{
				await DisplayAlert("Error!", (ex5 != null) ? ex5.ToString() : "", "OK");
			}
		}
		finally
		{
			await Task.Delay(500);
			if (sender is View view2)
			{
				view2.IsEnabled = true;
			}
		}
	}

	private static string[] GetDashboardBackgroundFiles()
	{
		string localStoragePath = FileSystemHelper.LocalStoragePath;
		if (!Directory.Exists(localStoragePath))
		{
			return Array.Empty<string>();
		}
		return Directory.EnumerateFiles(localStoragePath).Where((string path) =>
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			return fileNameWithoutExtension.Equals("dashbg", StringComparison.OrdinalIgnoreCase) || fileNameWithoutExtension.StartsWith("dashbg_", StringComparison.OrdinalIgnoreCase);
		}).ToArray();
	}

	private void UpdateResetImageVisibility()
	{
		btnResetImage.IsVisible = GetDashboardBackgroundFiles().Length != 0;
	}

	public static async Task<string?> CreateScaledCopyAsync(Stream input, string dstPath, int maxSidePx, int jpegQuality = 85)
	{
		using SKCodec codec = SKCodec.Create(input);
		if (codec == null)
		{
			return null;
		}
		SKImageInfo info = codec.Info;
		int width = info.Width;
		int height = info.Height;
		float desiredSize = GetDesiredSize(width, height, maxSidePx);
		SKSizeI sKSizeI = codec.GetScaledDimensions(desiredSize);
		if (sKSizeI.Width <= 0 || sKSizeI.Height <= 0)
		{
			sKSizeI = new SKSizeI(width, height);
		}
		SKImageInfo sKImageInfo = new SKImageInfo(sKSizeI.Width, sKSizeI.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
		using SKBitmap decoded = new SKBitmap();
		if (!decoded.TryAllocPixels(sKImageInfo))
		{
			return null;
		}
		SKCodecResult pixels = codec.GetPixels(sKImageInfo, decoded.GetPixels(), default);
		if (pixels != SKCodecResult.Success && pixels != SKCodecResult.IncompleteInput)
		{
			return null;
		}
		int num = Math.Max(decoded.Width, decoded.Height);
		SKBitmap finalBitmap = decoded;
		if (num > maxSidePx)
		{
			float num2 = (float)maxSidePx / (float)num;
			int num3 = Math.Max(1, (int)((float)decoded.Width * num2));
			int num4 = Math.Max(1, (int)((float)decoded.Height * num2));
			SKBitmap sKBitmap = decoded.Resize(new SKImageInfo(num3, num4), SKSamplingOptions.Default);
			if (sKBitmap == null)
			{
				return null;
			}
			finalBitmap = sKBitmap;
		}
		try
		{
			using SKImage image = SKImage.FromBitmap(finalBitmap);
			using SKData data = image.Encode(SKEncodedImageFormat.Jpeg, jpegQuality);
			Directory.CreateDirectory(Path.GetDirectoryName(dstPath));
			await using (FileStream fileStream = File.Open(dstPath, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				data.SaveTo(fileStream);
			}
			return dstPath;
		}
		finally
		{
			if (finalBitmap != decoded)
			{
				finalBitmap.Dispose();
			}
		}
	}

	private static float GetDesiredSize(int srcW, int srcH, int maxSidePx)
	{
		int num = Math.Max(srcW, srcH);
		if (num <= maxSidePx)
		{
			return 1f;
		}
		return (float)maxSidePx / (float)num;
	}

	private async void btnResetImage_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnResetImage_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 406);
		await DeleteDashboardBackgroundImage();
	}

	private async void btnBackup_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnBackup_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 412);
		if (!string.IsNullOrEmpty(SharedSettings.Current.DashboardV2))
		{
			string localFilePath = FileSystemHelper.GetLocalFilePath("dashboardv2.json");
			using (FileStream stream = File.Open(localFilePath, FileMode.Create))
			{
				using StreamWriter streamWriter = new StreamWriter(stream);
				streamWriter.Write(SharedSettings.Current.DashboardV2);
				streamWriter.Flush();
			}
			try
			{
				await Share.RequestAsync(new ShareFileRequest
				{
					Title = "Dashboard backup",
					File = new ShareFile(localFilePath)
				});
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		await DisplayAlert("Dashboard is empty!", "", "OK");
	}

	private async void btnRestore_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnRestore_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 444);
		try
		{
			FileResult fileResult = await FilePicker.PickAsync();
			if (fileResult == null || !fileResult.FileName.EndsWith("json", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			using Stream fstream = await fileResult.OpenReadAsync();
			using StreamReader sr = new StreamReader(fstream, Encoding.UTF8);
			string json = sr.ReadToEnd();
			if (!(await ImportDashboardJson(json)))
			{
				return;
			}
		}
		catch (Exception ex)
		{
			_ = ex;
			await DisplayAlert("Error!", "", "OK");
		}
	}

	private async Task<bool> ImportDashboardJson(string json)
	{
		LifecycleLogger.LogFire("ImportDashboardJson", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 483);
		int num = 0;
		try
		{
			if (TryStrictDeserializeNewtonsoft<List<ProxyPage>>(json).errors.Length == 0)
			{
				num = 1;
				string dashboardV = ProxyDashboardItemConverter.Convert(json);
				SharedSettings.Current.DashboardV2 = dashboardV;
				return false;
			}
		}
		catch
		{
		}
		if (num == 0)
		{
			try
			{
				JsonConvert.DeserializeObject<List<DashboardPageModel>>(json);
				num = 2;
				SharedSettings.Current.DashboardV2 = json;
				return false;
			}
			catch
			{
			}
		}
		if (num == 0)
		{
			await DisplayAlert("Error!", "Wrong JSON Dashboard format!", "OK");
		}
		return true;
	}

	private static (T? value, string[] errors) TryStrictDeserializeNewtonsoft<T>(string json)
	{
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			MissingMemberHandling = MissingMemberHandling.Error
		};
		List<string> errs = new List<string>();
		jsonSerializerSettings.Error = (EventHandler<ErrorEventArgs>)Delegate.Combine(jsonSerializerSettings.Error, (EventHandler<ErrorEventArgs>)((object? obj, ErrorEventArgs e2) =>
		{
			errs.Add(e2.ErrorContext.Error.Message);
			e2.ErrorContext.Handled = true;
		}));
		T val = JsonConvert.DeserializeObject<T>(json, jsonSerializerSettings);
		return (value: (errs.Count == 0) ? val : default(T), errors: errs.ToArray());
	}

	private async void btnResetDashboard_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnResetDashboard_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 539);
		if (!(await DisplayAlert(Translate.GetString("settingsDashboard_ResetDashboard_Title"), Translate.GetString("settingsDashboard_ResetDashboard_Text"), Translate.GetString("common_Yes"), Translate.GetString("common_No"))))
		{
			return;
		}
		try
		{
			btnResetDashboard.IsEnabled = false;
			btnResetDashboard.Style = (Style)Application.Current.Resources["DisabledSettingsButton"];
			SharedSettings.Current.Dashboard = "";
			SharedSettings.Current.DashboardV2 = "";
			await DeleteDashboardBackgroundImage();
			OBDReaderProfileV2 profile = null;
			await Task.Run(async () =>
			{
				ProfileV2Model profilesModel = new ProfileV2Model();
				await profilesModel.LoadProfilesAsync();
				profile = profilesModel.GetProfileForUpdate(SharedSettings.Current.ProfileUpdateAlias);
			});
			if (profile != null)
			{
				profile.ApplyTweaks(onlyDashboard: true, forceReplaceDashboard: true);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			btnResetDashboard.IsEnabled = true;
			btnResetDashboard.Style = null;
		}
	}

	private async Task DeleteDashboardBackgroundImage()
	{
		LifecycleLogger.LogFire("DeleteDashboardBackgroundImage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsDashboard.xaml.cs", 580);
		try
		{
			int num = 0;
			object obj = default;
			try
			{
				string[] dashboardBackgroundFiles = GetDashboardBackgroundFiles();
				foreach (string path in dashboardBackgroundFiles)
				{
					try
					{
						File.Delete(path);
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception ex2)
			{
				obj = ex2;
				num = 1;
			}
			if (num == 1)
			{
				Exception ex3 = (Exception)obj;
				await DisplayAlert("Error", ex3.ToString(), "OK");
			}
		}
		finally
		{
			UpdateResetImageVisibility();
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("previewGrid")]
	[MemberNotNull("btnApplyDashboardTheme")]
	[MemberNotNull("btnPickBackgroundImage")]
	[MemberNotNull("btnResetImage")]
	[MemberNotNull("btnBackup")]
	[MemberNotNull("btnRestore")]
	[MemberNotNull("btnResetDashboard")]
	[MemberNotNull("entryCarPlayRefreshInterval")]
	[MemberNotNull("entryCarPlayMaxNumberOfItemsOnScreen")]
	[MemberNotNull("entryCarPlayDashboardMaxItemsPerRow")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		Grid grid = new Grid();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		DashboardThemes dashboardThemes = DashboardThemes.Dark;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		DashboardThemes dashboardThemes2 = DashboardThemes.Light;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		DashboardThemes dashboardThemes3 = DashboardThemes.CarScanner;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		On obj = new On();
		On obj2 = new On();
		OnPlatform<bool> onPlatform = new OnPlatform<bool>();
		SettingsCheckBox settingsCheckBox7 = new SettingsCheckBox();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		On obj3 = new On();
		On obj4 = new On();
		OnPlatform<bool> onPlatform2 = new OnPlatform<bool>();
		SettingsCheckBox settingsCheckBox8 = new SettingsCheckBox();
		TranslateExtension translateExtension17 = new TranslateExtension();
		DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		TranslateExtension translateExtension18 = new TranslateExtension();
		DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension19 = new TranslateExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		TranslateExtension translateExtension20 = new TranslateExtension();
		SettingsButton settingsButton5 = new SettingsButton();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension21 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension22 = new TranslateExtension();
		SettingsButton settingsButton6 = new SettingsButton();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension24 = new TranslateExtension();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension26 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsDashboard settingsDashboard;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsDashboard = this) ?? new NameScope());
		NameScope.SetNameScope(settingsDashboard, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsDashboard);
		if (settingsDashboard.StyleId == null)
		{
			settingsDashboard.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("previewGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "previewGrid";
		}
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyDashboardTheme", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnApplyDashboardTheme";
		}
		label3.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		settingsCheckBox7.transientNamescope = nameScope;
		settingsCheckBox8.transientNamescope = nameScope;
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPickBackgroundImage", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnPickBackgroundImage";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetImage", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnResetImage";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBackup", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnBackup";
		}
		settingsButton5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRestore", (object)settingsButton5);
		if (settingsButton5.StyleId == null)
		{
			settingsButton5.StyleId = "btnRestore";
		}
		label4.transientNamescope = nameScope;
		settingsButton6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetDashboard", (object)settingsButton6);
		if (settingsButton6.StyleId == null)
		{
			settingsButton6.StyleId = "btnResetDashboard";
		}
		settingsNumericEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryCarPlayRefreshInterval", (object)settingsNumericEntry);
		if (settingsNumericEntry.StyleId == null)
		{
			settingsNumericEntry.StyleId = "entryCarPlayRefreshInterval";
		}
		settingsNumericEntry2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryCarPlayMaxNumberOfItemsOnScreen", (object)settingsNumericEntry2);
		if (settingsNumericEntry2.StyleId == null)
		{
			settingsNumericEntry2.StyleId = "entryCarPlayMaxNumberOfItemsOnScreen";
		}
		settingsNumericEntry3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryCarPlayDashboardMaxItemsPerRow", (object)settingsNumericEntry3);
		if (settingsNumericEntry3.StyleId == null)
		{
			settingsNumericEntry3.StyleId = "entryCarPlayDashboardMaxItemsPerRow";
		}
		boxView.transientNamescope = nameScope;
		page = settingsDashboard;
		previewGrid = grid;
		btnApplyDashboardTheme = settingsButton;
		btnPickBackgroundImage = settingsButton2;
		btnResetImage = settingsButton3;
		btnBackup = settingsButton4;
		btnRestore = settingsButton5;
		btnResetDashboard = settingsButton6;
		entryCarPlayRefreshInterval = settingsNumericEntry;
		entryCarPlayMaxNumberOfItemsOnScreen = settingsNumericEntry2;
		entryCarPlayDashboardMaxItemsPerRow = settingsNumericEntry3;
		translateExtension.Text = "settingsRoot_Dashboard";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsDashboard.SetBinding(Page.TitleProperty, binding);
		settingsDashboard.SetValue(BindableObject.BindingContextProperty, current);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = settingsDashboard;
		object obj5;
		xamlServiceProvider.Add(typeFromHandle, obj5 = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsDashboard));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 30)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = settingsDashboard;
		object obj7;
		xamlServiceProvider2.Add(typeFromHandle2, obj7 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsDashboard));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 20)));
		object obj8 = staticResourceExtension9.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension2.Text = "settingsDashboard_ChooseTheme";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label);
		grid.SetValue(VisualElement.HeightRequestProperty, 250.0);
		grid.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		verticalStackLayout.Children.Add(grid);
		translateExtension3.Text = "settingsDashboard_ThemeDark";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding3);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "DashboardTheme";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, DashboardThemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardTheme, true) : default((DashboardThemes, bool)), (SharedSettings P_0, DashboardThemes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardTheme")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, dashboardThemes);
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension4.Text = "settingsDashboard_ThemeLight";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "DashboardTheme";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, DashboardThemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardTheme, true) : default((DashboardThemes, bool)), (SharedSettings P_0, DashboardThemes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardTheme")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding2);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, dashboardThemes2);
		verticalStackLayout.Children.Add(settingsRadioItem2);
		translateExtension5.Text = "settingsDashboard_ThemeCarScanner";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "DashboardTheme";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, DashboardThemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardTheme, true) : default((DashboardThemes, bool)), (SharedSettings P_0, DashboardThemes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardTheme")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding3);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, dashboardThemes3);
		verticalStackLayout.Children.Add(settingsRadioItem3);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = label2;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = settingsDashboard;
		object obj9;
		xamlServiceProvider3.Add(typeFromHandle3, obj9 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsDashboard));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 20)));
		object obj10 = staticResourceExtension10.ProvideValue(xamlServiceProvider3);
		label2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension6.Text = "settingsDashboard_ApplyDashboardThemeDescription";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding6);
		verticalStackLayout.Children.Add(label2);
		translateExtension7.Text = "common_Apply";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsButton.Tapped += settingsDashboard.btnApplyDashboardTheme_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = label3;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = settingsDashboard;
		object obj11;
		xamlServiceProvider4.Add(typeFromHandle4, obj11 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsDashboard));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 20)));
		object obj12 = staticResourceExtension11.ProvideValue(xamlServiceProvider4);
		label3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension8.Text = "settingsDashboard_Appearance";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding8);
		verticalStackLayout.Children.Add(label3);
		translateExtension9.Text = "settingsDashboard_RearrangeOnRotation";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "DashboardRearrangeOnRotation";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardRearrangeOnRotation, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardRearrangeOnRotation = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardRearrangeOnRotation")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension10.Text = "settingsDashboard_HudMode";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "DashboardHUDMode";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardHUDMode, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardHUDMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardHUDMode")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding5);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension11.Text = "settingsDashboard_HideTopControls";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "DashboardHideTopControls";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardHideTopControls, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardHideTopControls = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardHideTopControls")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension12.Text = "settingsDashboard_CircularGaugeAnimation";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding12);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "DashboardCircularGaugeAnimation";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardCircularGaugeAnimation, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardCircularGaugeAnimation = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardCircularGaugeAnimation")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsCheckBox4);
		translateExtension13.Text = "settingsDashboard_Fullscreen";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "DashboardUseFullscreen";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardUseFullscreen, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardUseFullscreen = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardUseFullscreen")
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
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsCheckBox5);
		translateExtension14.Text = "settingsDashboard_FontAutoScaling";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsCheckBox6.SetBinding(SettingsItemBase.TitleProperty, binding14);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "FontAutoScalingDashboard";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FontAutoScalingDashboard = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FontAutoScalingDashboard")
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
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding9);
		verticalStackLayout.Children.Add(settingsCheckBox6);
		translateExtension15.Text = "settingsDashboard_AndroidRecolorStatusBarInDarkTheme";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsCheckBox7.SetBinding(SettingsItemBase.TitleProperty, binding15);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "AndroidRecolorStatusBarInDarkTheme";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidRecolorStatusBarInDarkTheme, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidRecolorStatusBarInDarkTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidRecolorStatusBarInDarkTheme")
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
		settingsCheckBox7.SetBinding(SettingsCheckBox.ValueProperty, typedBinding10);
		obj.Platform = new List<string>(1) { "Android" };
		obj.Value = "True";
		onPlatform.Platforms.Add(obj);
		obj2.Platform = new List<string>(1) { "iOS" };
		obj2.Value = "False";
		onPlatform.Platforms.Add(obj2);
		settingsCheckBox7.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform);
		verticalStackLayout.Children.Add(settingsCheckBox7);
		translateExtension16.Text = "settingsDashboard_ChangeNavigationBarColor";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsCheckBox8.SetBinding(SettingsItemBase.TitleProperty, binding16);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "AndroidRecolorNavBar";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidRecolorNavBar, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidRecolorNavBar = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidRecolorNavBar")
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
		settingsCheckBox8.SetBinding(SettingsCheckBox.ValueProperty, typedBinding11);
		obj3.Platform = new List<string>(1) { "Android" };
		obj3.Value = "True";
		onPlatform2.Platforms.Add(obj3);
		obj4.Platform = new List<string>(1) { "iOS" };
		obj4.Value = "False";
		onPlatform2.Platforms.Add(obj4);
		settingsCheckBox8.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform2);
		verticalStackLayout.Children.Add(settingsCheckBox8);
		translateExtension17.Text = "settingsDashboard_ChooseDashboardBackgroundImage";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsButton2.Tapped += settingsDashboard.btnPickBackgroundImage_Tapped;
		dynamicResourceExtension.Key = "ButtonAccentColor";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 17)));
		DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		((IDynamicResourceHandler)settingsButton2).SetDynamicResource(SettingsItemBase.TitleColorProperty, dynamicResource.Key);
		verticalStackLayout.Children.Add(settingsButton2);
		translateExtension18.Text = "settingsDashboard_ResetDashboardBackgroundImage";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding18);
		settingsButton3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsButton3.Tapped += settingsDashboard.btnResetImage_Tapped;
		dynamicResourceExtension2.Key = "ButtonAccentColor";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(81, 17)));
		DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider6);
		((IDynamicResourceHandler)settingsButton3).SetDynamicResource(SettingsItemBase.TitleColorProperty, dynamicResource2.Key);
		verticalStackLayout.Children.Add(settingsButton3);
		translateExtension19.Text = "settingsDashboard_Backup";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding19);
		settingsButton4.Tapped += settingsDashboard.btnBackup_Tapped;
		verticalStackLayout.Children.Add(settingsButton4);
		translateExtension20.Text = "settingsDashboard_Restore";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsButton5.SetBinding(SettingsItemBase.TitleProperty, binding20);
		settingsButton5.Tapped += settingsDashboard.btnRestore_Tapped;
		verticalStackLayout.Children.Add(settingsButton5);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = label4;
		array5[1] = verticalStackLayout;
		array5[2] = scrollView;
		array5[3] = settingsDashboard;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle5, obj13 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsDashboard));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 20)));
		object obj14 = staticResourceExtension12.ProvideValue(xamlServiceProvider7);
		label4.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		translateExtension21.Text = "settingsDashboard_ResetDashboardToDefault";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding21);
		verticalStackLayout.Children.Add(label4);
		translateExtension22.Text = "settingsDashboard_btnDashReset";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsButton6.SetBinding(SettingsItemBase.TitleProperty, binding22);
		settingsButton6.Tapped += settingsDashboard.btnResetDashboard_Tapped;
		verticalStackLayout.Children.Add(settingsButton6);
		translateExtension23.Text = "settingsInterface_CarPlayRefreshInterval";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding23);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		settingsNumericEntry.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(minimumProperty, result);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "CarPlayUpdateInterval";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.CarPlayUpdateInterval, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CarPlayUpdateInterval = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CarPlayUpdateInterval")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding12);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		translateExtension24.Text = "settingsInterface_CarPlayMaxNumberOfItemsOnScreen";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding24);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		translateExtension25.Text = "settingsInterface_CarPlayMaxNumberOfItemsOnScreen_Description";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.DescriptionProperty, binding25);
		settingsNumericEntry2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("10", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry2.SetValue(maximumProperty, result2);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry2.SetValue(minimumProperty2, result3);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "CarPlayDashboardMaxItemsOnPage";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.CarPlayDashboardMaxItemsOnPage, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CarPlayDashboardMaxItemsOnPage = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CarPlayDashboardMaxItemsOnPage")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding13);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		translateExtension26.Text = "settingsDashboard_CarPlayDashboardMaxItemsPerRow";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding26);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		settingsNumericEntry3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("10", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericEntry3.SetValue(maximumProperty2, result4);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericEntry3.SetValue(minimumProperty3, result5);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "CarPlayDashboardMaxItemsPerRow";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.CarPlayDashboardMaxItemsPerRow, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CarPlayDashboardMaxItemsPerRow = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CarPlayDashboardMaxItemsPerRow")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding14);
		verticalStackLayout.Children.Add(settingsNumericEntry3);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(128, 17)));
		object obj15 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj15 == null || !typeof(BindingBase).IsAssignableFrom(obj15.GetType())) ? ((object)(bool)obj15) : obj15);
		staticResourceExtension6.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = appThemeBindingExtension;
		array6[1] = boxView;
		array6[2] = verticalStackLayout;
		array6[3] = scrollView;
		array6[4] = settingsDashboard;
		object obj16;
		xamlServiceProvider9.Add(typeFromHandle6, obj16 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsDashboard));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		object light = staticResourceExtension13.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension.Light = light;
		staticResourceExtension7.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = appThemeBindingExtension;
		array7[1] = boxView;
		array7[2] = verticalStackLayout;
		array7[3] = scrollView;
		array7[4] = settingsDashboard;
		object obj17;
		xamlServiceProvider10.Add(typeFromHandle7, obj17 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsDashboard));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		object dark = staticResourceExtension14.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider11);
		boxView.SetBinding(BoxView.ColorProperty, binding27);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		settingsDashboard.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
