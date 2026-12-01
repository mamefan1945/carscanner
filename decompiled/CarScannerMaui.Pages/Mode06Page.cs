using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using MR.Gestures;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\Mode06Page.xaml")]
public class Mode06Page : AutoAdjustableContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private bool IsReadingData;

	private ToolbarItem toolbarInfo;

	private ToolbarItem toolbarRefresh;

	private ToolbarItem toolbarExport;

	private bool full_search_completed;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private RefreshView refreshView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Label lbNotSupported;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.ProgressBar progress;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public Mode06Page()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\Mode06Page.xaml.cs", 15);
		Title = Translate.GetString("Mode06Page_Title");
		InitializeComponent();
		if (SharedSettings.Current.AdsProductPurchased)
		{
			ad.IsVisible = false;
		}
		else
		{
			ad.IsVisible = true;
		}
		toolbarInfo = new ToolbarItem("", "toolbar_info.png", ToolbarInfo_Tapped);
		toolbarRefresh = new ToolbarItem("", "toolbar_refresh.png", ToolbarRefresh_Tapped);
		toolbarExport = new ToolbarItem("", "toolbar_export.png", ToolbarExport_Tapped);
		ToolbarItems.Add(toolbarRefresh);
		ToolbarItems.Add(toolbarInfo);
		cv.ItemsSource = App.OBDReader.CurrentCarData.Mode06TestCollection;
	}

	private async void ToolbarExport_Tapped()
	{
		try
		{
			List<Mode6Test> list = new List<Mode6Test>(App.OBDReader.CurrentCarData.Mode06TestCollection);
			StringBuilder stringBuilder = new StringBuilder(12 + list.Count * 4);
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 3, stringBuilder2);
			handler.AppendFormatted(App.AppTitle);
			handler.AppendLiteral("\r\n");
			handler.AppendFormatted(Title);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(DateTime.Now);
			stringBuilder3.Append(ref handler);
			if (App.OBDReader.CarInfoModel != null && App.OBDReader.CarInfoModel.IsVINAvailable && string.IsNullOrEmpty(App.OBDReader.CarInfoModel.VIN))
			{
				stringBuilder.Append(Translate.GetString("\r\nVIN: "));
				stringBuilder.Append(App.OBDReader.CarInfoModel.VIN);
			}
			stringBuilder.Append("\r\n");
			stringBuilder.Append(Translate.GetString("main_SelectedConnectionProfile"));
			stringBuilder.Append(SharedSettings.Current.SelectedBrand);
			stringBuilder.Append(" ");
			stringBuilder.Append(SharedSettings.Current.SelectedProfileV2Name);
			foreach (Mode6Test item in list)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 8, stringBuilder2);
				handler.AppendLiteral("\r\n");
				handler.AppendFormatted(item.MonitorName);
				handler.AppendLiteral(": ");
				handler.AppendFormatted(item.TestId);
				handler.AppendLiteral(": ");
				handler.AppendFormatted(item.TestValue);
				handler.AppendFormatted(item.UnitsValue);
				handler.AppendLiteral(" ");
				handler.AppendLiteral("(Min=");
				handler.AppendFormatted(item.MinValue);
				handler.AppendFormatted(item.UnitsValue);
				handler.AppendLiteral(" Max=");
				handler.AppendFormatted(item.MaxValue);
				handler.AppendFormatted(item.UnitsValue);
				handler.AppendLiteral(") ");
				stringBuilder4.Append(ref handler);
				if (SharedSettings.Current.AdsProductPurchased)
				{
					if (item.TestPassed)
					{
						stringBuilder.Append(Translate.GetString("Mode06Page_tbPassed"));
					}
					else
					{
						stringBuilder.Append(Translate.GetString("Mode06Page_tbFailed"));
					}
				}
			}
			await Share.RequestAsync(stringBuilder.ToString());
		}
		catch (Exception)
		{
		}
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\Mode06Page.xaml.cs", 105);
			wasLoaded = true;
			ReadMode06Data();
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private void ToolbarInfo_Tapped()
	{
		DisplayAlert(Translate.GetString("Mode06Page_Title"), Translate.GetString("Mode06Alert_Text"), "OK");
	}

	private async void VerticalStackLayout_LongPressing(object sender, LongPressEventArgs e)
	{
		if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext }) || !(bindingContext is Mode6Test m6t))
		{
			return;
		}
		string act_createSensor = App.LocalizationManager["Mode06Page_CreateSensor"];
		string cancel = App.LocalizationManager["common_Cancel"];
		if (await this.DisplayActionSheetCustom(App.LocalizationManager["common_SelectAction"], cancel, null, act_createSensor) == act_createSensor && !App.OBDSimulator.IsActive)
		{
			try
			{
				CustomPID customPID = Mode6Test.CreateCustomPidFromMode6Test(m6t);
				customPID.IsFormulaHidden = true;
				CustomPIDViewModel.CurrentCustom.PidCollection.Add(customPID);
				CustomPIDViewModel.CurrentCustom.Save();
				LiveDataPIDModel.UpdatePIDCollection(App.OBDReader);
				await DisplayAlert(Translate.GetString("Mode06Page_SensorCreated_Title"), Translate.GetString("Mode06Page_SensorCreated_Text"), "OK");
			}
			catch (Exception ex)
			{
				await DisplayAlert(Translate.GetString("common_Error"), ex.Message, "OK");
			}
		}
	}

	private async void ToolbarRefresh_Tapped()
	{
		LifecycleLogger.LogFire("ToolbarRefresh_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\Mode06Page.xaml.cs", 168);
		await ReadMode06Data();
	}

	private async void refreshView_Refreshing(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("refreshView_Refreshing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\Mode06Page.xaml.cs", 174);
		await ReadMode06Data();
	}

	private async Task ReadMode06Data()
	{
		if (IsReadingData)
		{
			return;
		}
		IsReadingData = true;
		refreshView.IsRefreshing = true;
		ToolbarItems.Remove(toolbarRefresh);
		this.progress.IsVisible = true;
		lbNotSupported.IsVisible = false;
		lbNotSupported.Text = "";
		Progress<double> progress = new Progress<double>((double num) =>
		{
			this.progress.Progress = num;
		});
		if (App.OBDSimulator.IsActive)
		{
			App.OBDReader.CurrentCarData.Mode06TestCollection.Clear();
			Mode6Test mode6Test = new Mode6Test
			{
				MaxValue = 100.0,
				MinValue = 0.0,
				MonitorName = "Test monitor Id 01",
				TestId = "Range test",
				TestValue = 150.0,
				Units = UnitsHelper.Units.None
			};
			mode6Test.CheckTestPassed();
			App.OBDReader.CurrentCarData.Mode06TestCollection.Add(mode6Test);
			mode6Test = new Mode6Test
			{
				MaxValue = 20.0,
				MinValue = 0.0,
				MonitorName = "Test monitor Id 02",
				TestId = "Voltage test",
				TestValue = 15.0,
				Units = UnitsHelper.Units.volts
			};
			mode6Test.CheckTestPassed();
			App.OBDReader.CurrentCarData.Mode06TestCollection.Add(mode6Test);
		}
		else if (!full_search_completed)
		{
			await App.OBDReader.ReadMode06(progress);
			full_search_completed = true;
		}
		else
		{
			string[] pids = App.OBDReader.CurrentCarData.Mode06TestCollection.Select((Mode6Test mode6Test2) => mode6Test2.Cmd).Distinct().ToArray();
			await App.OBDReader.ReadMode06(progress, pids);
		}
		if (App.OBDReader.CurrentCarData.Mode06TestCollection != null && App.OBDReader.CurrentCarData.Mode06TestCollection.Count == 0)
		{
			string text = Translate.GetString("Mode06Page_NotSupported_OrBadELM");
			if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
			{
				text = Translate.GetString("Mode06Page_NotSupported");
			}
			else if (SharedSettings.Current.FuelType == FuelTypes.Diesel && (SharedSettings.Current.SelectedBrand == "Hyundai" || SharedSettings.Current.SelectedBrand == "Kia" || SharedSettings.Current.SelectedBrand == "Genesis"))
			{
				text = Translate.GetString("Mode06Page_NotSupported");
			}
			lbNotSupported.Text = text;
			lbNotSupported.IsVisible = true;
		}
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
		this.progress.IsVisible = false;
		ToolbarItems.Clear();
		ToolbarItems.Add(toolbarRefresh);
		ToolbarItems.Add(toolbarInfo);
		if (!App.OBDSimulator.IsActive && App.OBDReader.CurrentCarData.Mode06TestCollection != null && App.OBDReader.CurrentCarData.Mode06TestCollection.Count > 0 && !ToolbarItems.Contains(toolbarExport))
		{
			ToolbarItems.Add(toolbarExport);
		}
		IsReadingData = false;
		refreshView.IsRefreshing = false;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("refreshView")]
	[MemberNotNull("cv")]
	[MemberNotNull("lbNotSupported")]
	[MemberNotNull("progress")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		RefreshView refreshView = new RefreshView();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
		Microsoft.Maui.Controls.ProgressBar progressBar = new Microsoft.Maui.Controls.ProgressBar();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Microsoft.Maui.Controls.Grid grid = new Microsoft.Maui.Controls.Grid();
		Mode06Page mode06Page;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(mode06Page = this) ?? new NameScope());
		NameScope.SetNameScope(mode06Page, nameScope);
		grid.transientNamescope = nameScope;
		refreshView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("refreshView", (object)refreshView);
		if (refreshView.StyleId == null)
		{
			refreshView.StyleId = "refreshView";
		}
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbNotSupported", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lbNotSupported";
		}
		progressBar.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("progress", (object)progressBar);
		if (progressBar.StyleId == null)
		{
			progressBar.StyleId = "progress";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		this.refreshView = refreshView;
		cv = collectionView;
		lbNotSupported = label;
		progress = progressBar;
		ad = complexAdViewV;
		translateExtension.Text = "Mode06Page_Title";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		mode06Page.SetBinding(Page.TitleProperty, binding);
		mode06Page.SetValue(Page.PaddingProperty, new Thickness(5.0, 0.0));
		grid.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		refreshView.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
		refreshView.Refreshing += mode06Page.refreshView_Refreshing;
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
		object[] array = new object[0 + 5];
		array[0] = dataTemplate;
		array[1] = collectionView;
		array[2] = refreshView;
		array[3] = grid;
		array[4] = mode06Page;
		object[] parentValues = array;
		Mode06Page root = mode06Page;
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
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Microsoft.Maui.Controls.Label label2 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Microsoft.Maui.Controls.Label label3 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			TranslateExtension translateExtension2 = new TranslateExtension();
			Microsoft.Maui.Controls.Label label4 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
			TranslateExtension translateExtension3 = new TranslateExtension();
			Microsoft.Maui.Controls.Label label5 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			TranslateExtension translateExtension4 = new TranslateExtension();
			Microsoft.Maui.Controls.Label label6 = new Microsoft.Maui.Controls.Label();
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
			TranslateExtension translateExtension5 = new TranslateExtension();
			Microsoft.Maui.Controls.Label label7 = new Microsoft.Maui.Controls.Label();
			BindingExtension bindingExtension3 = new BindingExtension();
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Microsoft.Maui.Controls.Label label8 = new Microsoft.Maui.Controls.Label();
			BindingExtension bindingExtension5 = new BindingExtension();
			Microsoft.Maui.Controls.Label label9 = new Microsoft.Maui.Controls.Label();
			MR.Gestures.VerticalStackLayout verticalStackLayout = new MR.Gestures.VerticalStackLayout();
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Label label10 = new Microsoft.Maui.Controls.Label();
			BindingExtension bindingExtension8 = new BindingExtension();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Label label11 = new Microsoft.Maui.Controls.Label();
			MR.Gestures.VerticalStackLayout verticalStackLayout2 = new MR.Gestures.VerticalStackLayout();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Microsoft.Maui.Controls.Label label12 = new Microsoft.Maui.Controls.Label();
			BindingExtension bindingExtension10 = new BindingExtension();
			Microsoft.Maui.Controls.Label label13 = new Microsoft.Maui.Controls.Label();
			MR.Gestures.VerticalStackLayout verticalStackLayout3 = new MR.Gestures.VerticalStackLayout();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			BindingExtension bindingExtension11 = new BindingExtension();
			Microsoft.Maui.Controls.Label label14 = new Microsoft.Maui.Controls.Label();
			BindingExtension bindingExtension12 = new BindingExtension();
			Microsoft.Maui.Controls.Label label15 = new Microsoft.Maui.Controls.Label();
			MR.Gestures.VerticalStackLayout verticalStackLayout4 = new MR.Gestures.VerticalStackLayout();
			BindingExtension bindingExtension13 = new BindingExtension();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			BindingExtension bindingExtension14 = new BindingExtension();
			TranslateExtension translateExtension6 = new TranslateExtension();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Label label16 = new Microsoft.Maui.Controls.Label();
			BindingExtension bindingExtension15 = new BindingExtension();
			TranslateExtension translateExtension7 = new TranslateExtension();
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Label label17 = new Microsoft.Maui.Controls.Label();
			MR.Gestures.VerticalStackLayout verticalStackLayout5 = new MR.Gestures.VerticalStackLayout();
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
			BindingExtension bindingExtension16 = new BindingExtension();
			TranslateExtension translateExtension8 = new TranslateExtension();
			Microsoft.Maui.Controls.Label label18 = new Microsoft.Maui.Controls.Label();
			MR.Gestures.Grid grid2 = new MR.Gestures.Grid();
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
			Microsoft.Maui.Controls.Grid grid3 = new Microsoft.Maui.Controls.Grid();
			MR.Gestures.VerticalStackLayout verticalStackLayout6 = new MR.Gestures.VerticalStackLayout();
			NameScope nameScope34 = new NameScope();
			NameScope.SetNameScope(verticalStackLayout6, nameScope34);
			label2.transientNamescope = nameScope34;
			label3.transientNamescope = nameScope34;
			grid2.transientNamescope = nameScope34;
			label4.transientNamescope = nameScope34;
			label5.transientNamescope = nameScope34;
			label6.transientNamescope = nameScope34;
			label7.transientNamescope = nameScope34;
			verticalStackLayout.transientNamescope = nameScope34;
			label8.transientNamescope = nameScope34;
			label9.transientNamescope = nameScope34;
			verticalStackLayout2.transientNamescope = nameScope34;
			label10.transientNamescope = nameScope34;
			label11.transientNamescope = nameScope34;
			verticalStackLayout3.transientNamescope = nameScope34;
			label12.transientNamescope = nameScope34;
			label13.transientNamescope = nameScope34;
			verticalStackLayout4.transientNamescope = nameScope34;
			label14.transientNamescope = nameScope34;
			label15.transientNamescope = nameScope34;
			verticalStackLayout5.transientNamescope = nameScope34;
			label16.transientNamescope = nameScope34;
			label17.transientNamescope = nameScope34;
			label18.transientNamescope = nameScope34;
			grid3.transientNamescope = nameScope34;
			verticalStackLayout6.LongPressing += root.VerticalStackLayout_LongPressing;
			label2.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension3.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length;
			object[] array3 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array3, 2, length);
			array3[0] = label2;
			array3[1] = verticalStackLayout6;
			object obj3;
			xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array3, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[8] { nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 33)));
			object obj4 = staticResourceExtension27.ProvideValue(xamlServiceProvider2);
			label2.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
			label2.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Start);
			label2.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension.Path = "MonitorName";
			bindingExtension.TypedBinding = new TypedBinding<Mode6Test, string>((Mode6Test P_0) => (P_0 != null) ? (P_0.MonitorName, true) : default((string, bool)), (Mode6Test P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.MonitorName = P_1;
				}
			}, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "MonitorName")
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
			label2.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding);
			verticalStackLayout6.Children.Add(label2);
			staticResourceExtension4.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length2;
			object[] array4 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array4, 2, length2);
			array4[0] = label3;
			array4[1] = verticalStackLayout6;
			object obj5;
			xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array4, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[8] { nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(35, 33)));
			object obj6 = staticResourceExtension28.ProvideValue(xamlServiceProvider3);
			label3.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
			label3.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Start);
			label3.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension2.Path = "TestId";
			bindingExtension2.TypedBinding = new TypedBinding<Mode6Test, string>((Mode6Test P_0) => (P_0 != null) ? (P_0.TestId, true) : default((string, bool)), (Mode6Test P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.TestId = P_1;
				}
			}, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "TestId")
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
			label3.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding2);
			verticalStackLayout6.Children.Add(label3);
			grid2.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid2.SetValue(VisualElement.InputTransparentProperty, true);
			grid2.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(Microsoft.Maui.Controls.Grid.RowSpacingProperty, 5.0);
			label4.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label4.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			label4.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension5.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length3;
			object[] array5 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array5, 3, length3);
			array5[0] = label4;
			array5[1] = grid2;
			array5[2] = verticalStackLayout6;
			object obj7;
			xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array5, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 37)));
			object obj8 = staticResourceExtension29.ProvideValue(xamlServiceProvider4);
			label4.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
			label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			translateExtension2.Text = "Mode06Page_tbValue";
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
			label4.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding2);
			grid2.Children.Add(label4);
			label5.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label5.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			label5.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension6.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length4;
			object[] array6 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array6, 3, length4);
			array6[0] = label5;
			array6[1] = grid2;
			array6[2] = verticalStackLayout6;
			object obj9;
			xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array6, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 37)));
			object obj10 = staticResourceExtension30.ProvideValue(xamlServiceProvider5);
			label5.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			label5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			translateExtension3.Text = "Mode06Page_tbMinimum";
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
			label5.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding3);
			grid2.Children.Add(label5);
			label6.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label6.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 2);
			label6.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension7.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length5;
			object[] array7 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array7, 3, length5);
			array7[0] = label6;
			array7[1] = grid2;
			array7[2] = verticalStackLayout6;
			object obj11;
			xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array7, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 37)));
			object obj12 = staticResourceExtension31.ProvideValue(xamlServiceProvider6);
			label6.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			label6.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			translateExtension4.Text = "Mode06Page_tbMaximum";
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
			label6.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding4);
			grid2.Children.Add(label6);
			label7.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
			label7.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 3);
			label7.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension8.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length6;
			object[] array8 = new object[(length6 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array8, 3, length6);
			array8[0] = label7;
			array8[1] = grid2;
			array8[2] = verticalStackLayout6;
			object obj13;
			xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array8, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(70, 37)));
			object obj14 = staticResourceExtension32.ProvideValue(xamlServiceProvider7);
			label7.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(double)obj14) : obj14);
			label7.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			translateExtension5.Text = "Mode06Page_tbResult";
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
			label7.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding5);
			grid2.Children.Add(label7);
			verticalStackLayout.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			verticalStackLayout.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			verticalStackLayout.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			verticalStackLayout.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "TestPassed";
			bindingExtension3.TypedBinding = new TypedBinding<Mode6Test, bool>((Mode6Test P_0) => (P_0 != null) ? (P_0.TestPassed, true) : default((bool, bool)), null, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "TestPassed")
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
			verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
			staticResourceExtension9.Key = "SettingsVerticalLayout";
			StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
			{
				Key = "SettingsVerticalLayout"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length7;
			object[] array9 = new object[(length7 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array9, 3, length7);
			array9[0] = verticalStackLayout;
			array9[1] = grid2;
			array9[2] = verticalStackLayout6;
			object obj15;
			xamlServiceProvider8.Add(typeFromHandle8, obj15 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 37)));
			object obj16 = staticResourceExtension33.ProvideValue(xamlServiceProvider8);
			verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
			label8.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label8.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			label8.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension4.Path = "TestValue";
			bindingExtension4.TypedBinding = new TypedBinding<Mode6Test, double>((Mode6Test P_0) => (P_0 != null) ? (P_0.TestValue, true) : default((double, bool)), (Mode6Test P_0, double P_1) =>
			{
				if (P_0 != null)
				{
					P_0.TestValue = P_1;
				}
			}, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "TestValue")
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
			label8.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding4);
			verticalStackLayout.Children.Add(label8);
			label9.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label9.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			label9.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension5.Path = "UnitsValue";
			bindingExtension5.TypedBinding = new TypedBinding<Mode6Test, string>((Mode6Test P_0) => (P_0 != null) ? (P_0.UnitsValue, true) : default((string, bool)), null, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "UnitsValue")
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
			label9.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding5);
			verticalStackLayout.Children.Add(label9);
			grid2.Children.Add(verticalStackLayout);
			verticalStackLayout2.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			verticalStackLayout2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
			verticalStackLayout2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			verticalStackLayout2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			verticalStackLayout2.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension6.Mode = BindingMode.OneWay;
			staticResourceExtension10.Key = "BoolToNegativeConverter";
			StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
			{
				Key = "BoolToNegativeConverter"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length8;
			object[] array10 = new object[(length8 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array10, 4, length8);
			array10[0] = bindingExtension6;
			array10[1] = verticalStackLayout2;
			array10[2] = grid2;
			array10[3] = verticalStackLayout6;
			object obj17;
			xamlServiceProvider9.Add(typeFromHandle9, obj17 = new SimpleValueTargetProvider(array10, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[10] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj17);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj17);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(99, 37)));
			object converter = staticResourceExtension34.ProvideValue(xamlServiceProvider9);
			bindingExtension6.Converter = (IValueConverter)converter;
			bindingExtension6.Path = "TestPassed";
			bindingExtension6.TypedBinding = new TypedBinding<Mode6Test, bool>((Mode6Test P_0) => (P_0 != null) ? (P_0.TestPassed, true) : default((bool, bool)), null, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "TestPassed")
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
			verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
			staticResourceExtension11.Key = "SettingsVerticalLayout";
			StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
			{
				Key = "SettingsVerticalLayout"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length9;
			object[] array11 = new object[(length9 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array11, 3, length9);
			array11[0] = verticalStackLayout2;
			array11[1] = grid2;
			array11[2] = verticalStackLayout6;
			object obj18;
			xamlServiceProvider10.Add(typeFromHandle10, obj18 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(100, 37)));
			object obj19 = staticResourceExtension35.ProvideValue(xamlServiceProvider10);
			verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? obj19 : obj19);
			label10.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label10.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			label10.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension7.Path = "TestValue";
			bindingExtension7.TypedBinding = new TypedBinding<Mode6Test, double>((Mode6Test P_0) => (P_0 != null) ? (P_0.TestValue, true) : default((double, bool)), (Mode6Test P_0, double P_1) =>
			{
				if (P_0 != null)
				{
					P_0.TestValue = P_1;
				}
			}, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "TestValue")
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
			label10.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding7);
			staticResourceExtension12.Key = "DarkError";
			StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
			{
				Key = "DarkError"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length10;
			object[] array12 = new object[(length10 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array12, 5, length10);
			array12[0] = appThemeBindingExtension;
			array12[1] = label10;
			array12[2] = verticalStackLayout2;
			array12[3] = grid2;
			array12[4] = verticalStackLayout6;
			object obj20;
			xamlServiceProvider11.Add(typeFromHandle11, obj20 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj20);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj20);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 41)));
			object dark = staticResourceExtension36.ProvideValue(xamlServiceProvider11);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension13.Key = "LightError";
			StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
			{
				Key = "LightError"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length11;
			object[] array13 = new object[(length11 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array13, 5, length11);
			array13[0] = appThemeBindingExtension;
			array13[1] = label10;
			array13[2] = verticalStackLayout2;
			array13[3] = grid2;
			array13[4] = verticalStackLayout6;
			object obj21;
			xamlServiceProvider12.Add(typeFromHandle12, obj21 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj21);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj21);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 41)));
			object light = staticResourceExtension37.ProvideValue(xamlServiceProvider12);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			xamlServiceProvider13.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label10, Microsoft.Maui.Controls.Label.TextColorProperty));
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 41)));
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider13);
			label10.SetBinding(Microsoft.Maui.Controls.Label.TextColorProperty, binding6);
			verticalStackLayout2.Children.Add(label10);
			label11.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label11.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			label11.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension8.Path = "UnitsValue";
			bindingExtension8.TypedBinding = new TypedBinding<Mode6Test, string>((Mode6Test P_0) => (P_0 != null) ? (P_0.UnitsValue, true) : default((string, bool)), null, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "UnitsValue")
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
			label11.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding8);
			staticResourceExtension14.Key = "DarkError";
			StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
			{
				Key = "DarkError"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length12;
			object[] array14 = new object[(length12 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array14, 5, length12);
			array14[0] = appThemeBindingExtension2;
			array14[1] = label11;
			array14[2] = verticalStackLayout2;
			array14[3] = grid2;
			array14[4] = verticalStackLayout6;
			object obj22;
			xamlServiceProvider14.Add(typeFromHandle13, obj22 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj22);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj22);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 41)));
			object dark2 = staticResourceExtension38.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension2.Dark = dark2;
			staticResourceExtension15.Key = "LightError";
			StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
			{
				Key = "LightError"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length13;
			object[] array15 = new object[(length13 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array15, 5, length13);
			array15[0] = appThemeBindingExtension2;
			array15[1] = label11;
			array15[2] = verticalStackLayout2;
			array15[3] = grid2;
			array15[4] = verticalStackLayout6;
			object obj23;
			xamlServiceProvider15.Add(typeFromHandle14, obj23 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj23);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj23);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 41)));
			object light2 = staticResourceExtension39.ProvideValue(xamlServiceProvider15);
			appThemeBindingExtension2.Light = light2;
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			xamlServiceProvider16.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label11, Microsoft.Maui.Controls.Label.TextColorProperty));
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 41)));
			BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider16);
			label11.SetBinding(Microsoft.Maui.Controls.Label.TextColorProperty, binding7);
			verticalStackLayout2.Children.Add(label11);
			grid2.Children.Add(verticalStackLayout2);
			verticalStackLayout3.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			verticalStackLayout3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
			verticalStackLayout3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			verticalStackLayout3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			verticalStackLayout3.SetValue(VisualElement.InputTransparentProperty, true);
			staticResourceExtension16.Key = "SettingsVerticalLayout";
			StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
			{
				Key = "SettingsVerticalLayout"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IProvideValueTarget);
			int length14;
			object[] array16 = new object[(length14 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array16, 3, length14);
			array16[0] = verticalStackLayout3;
			array16[1] = grid2;
			array16[2] = verticalStackLayout6;
			object obj24;
			xamlServiceProvider17.Add(typeFromHandle15, obj24 = new SimpleValueTargetProvider(array16, VisualElement.StyleProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj24);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj24);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 37)));
			object obj25 = staticResourceExtension40.ProvideValue(xamlServiceProvider17);
			verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
			label12.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label12.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			label12.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension9.Path = "MinValue";
			bindingExtension9.TypedBinding = new TypedBinding<Mode6Test, double>((Mode6Test P_0) => (P_0 != null) ? (P_0.MinValue, true) : default((double, bool)), (Mode6Test P_0, double P_1) =>
			{
				if (P_0 != null)
				{
					P_0.MinValue = P_1;
				}
			}, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "MinValue")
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
			label12.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding9);
			verticalStackLayout3.Children.Add(label12);
			label13.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label13.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			label13.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension10.Path = "UnitsValue";
			bindingExtension10.TypedBinding = new TypedBinding<Mode6Test, string>((Mode6Test P_0) => (P_0 != null) ? (P_0.UnitsValue, true) : default((string, bool)), null, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "UnitsValue")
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
			label13.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding10);
			verticalStackLayout3.Children.Add(label13);
			grid2.Children.Add(verticalStackLayout3);
			verticalStackLayout4.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			verticalStackLayout4.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 2);
			verticalStackLayout4.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			verticalStackLayout4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			verticalStackLayout4.SetValue(VisualElement.InputTransparentProperty, true);
			staticResourceExtension17.Key = "SettingsVerticalLayout";
			StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
			{
				Key = "SettingsVerticalLayout"
			};
			XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
			Type? typeFromHandle16 = typeof(IProvideValueTarget);
			int length15;
			object[] array17 = new object[(length15 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array17, 3, length15);
			array17[0] = verticalStackLayout4;
			array17[1] = grid2;
			array17[2] = verticalStackLayout6;
			object obj26;
			xamlServiceProvider18.Add(typeFromHandle16, obj26 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider18.Add(typeof(IReferenceProvider), obj26);
			xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj26);
			xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(142, 37)));
			object obj27 = staticResourceExtension41.ProvideValue(xamlServiceProvider18);
			verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj27 == null || !typeof(BindingBase).IsAssignableFrom(obj27.GetType())) ? obj27 : obj27);
			label14.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label14.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			label14.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension11.Path = "MaxValue";
			bindingExtension11.TypedBinding = new TypedBinding<Mode6Test, double>((Mode6Test P_0) => (P_0 != null) ? (P_0.MaxValue, true) : default((double, bool)), (Mode6Test P_0, double P_1) =>
			{
				if (P_0 != null)
				{
					P_0.MaxValue = P_1;
				}
			}, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "MaxValue")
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
			label14.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding11);
			verticalStackLayout4.Children.Add(label14);
			label15.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label15.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			label15.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension12.Path = "UnitsValue";
			bindingExtension12.TypedBinding = new TypedBinding<Mode6Test, string>((Mode6Test P_0) => (P_0 != null) ? (P_0.UnitsValue, true) : default((string, bool)), null, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "UnitsValue")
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
			label15.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding12);
			verticalStackLayout4.Children.Add(label15);
			grid2.Children.Add(verticalStackLayout4);
			verticalStackLayout5.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			verticalStackLayout5.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 3);
			verticalStackLayout5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			verticalStackLayout5.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension13.Path = "IsPro";
			bindingExtension13.TypedBinding = new TypedBinding<Mode6Test, bool>((Mode6Test P_0) => (P_0 != null) ? (P_0.IsPro, true) : default((bool, bool)), null, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "IsPro")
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
			verticalStackLayout5.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
			staticResourceExtension18.Key = "SettingsVerticalLayout";
			StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
			{
				Key = "SettingsVerticalLayout"
			};
			XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
			Type? typeFromHandle17 = typeof(IProvideValueTarget);
			int length16;
			object[] array18 = new object[(length16 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array18, 3, length16);
			array18[0] = verticalStackLayout5;
			array18[1] = grid2;
			array18[2] = verticalStackLayout6;
			object obj28;
			xamlServiceProvider19.Add(typeFromHandle17, obj28 = new SimpleValueTargetProvider(array18, VisualElement.StyleProperty, new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider19.Add(typeof(IReferenceProvider), obj28);
			xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj28);
			xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(162, 37)));
			object obj29 = staticResourceExtension42.ProvideValue(xamlServiceProvider19);
			verticalStackLayout5.SetValue(VisualElement.StyleProperty, (obj29 == null || !typeof(BindingBase).IsAssignableFrom(obj29.GetType())) ? obj29 : obj29);
			label16.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label16.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			staticResourceExtension19.Key = "BoolToNegativeConverter";
			StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
			{
				Key = "BoolToNegativeConverter"
			};
			XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
			Type? typeFromHandle18 = typeof(IProvideValueTarget);
			int length17;
			object[] array19 = new object[(length17 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array19, 5, length17);
			array19[0] = bindingExtension14;
			array19[1] = label16;
			array19[2] = verticalStackLayout5;
			array19[3] = grid2;
			array19[4] = verticalStackLayout6;
			object obj30;
			xamlServiceProvider20.Add(typeFromHandle18, obj30 = new SimpleValueTargetProvider(array19, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider20.Add(typeof(IReferenceProvider), obj30);
			xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj30);
			xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(166, 41)));
			object converter2 = staticResourceExtension43.ProvideValue(xamlServiceProvider20);
			bindingExtension14.Converter = (IValueConverter)converter2;
			bindingExtension14.Path = "TestPassed";
			bindingExtension14.TypedBinding = new TypedBinding<Mode6Test, bool>((Mode6Test P_0) => (P_0 != null) ? (P_0.TestPassed, true) : default((bool, bool)), (Mode6Test P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.TestPassed = P_1;
				}
			}, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "TestPassed")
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
			label16.SetBinding(VisualElement.IsVisibleProperty, typedBinding14);
			label16.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			translateExtension6.Text = "Mode06Page_tbFailed";
			BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
			label16.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding8);
			staticResourceExtension20.Key = "DarkError";
			StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
			{
				Key = "DarkError"
			};
			XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
			Type? typeFromHandle19 = typeof(IProvideValueTarget);
			int length18;
			object[] array20 = new object[(length18 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array20, 5, length18);
			array20[0] = appThemeBindingExtension3;
			array20[1] = label16;
			array20[2] = verticalStackLayout5;
			array20[3] = grid2;
			array20[4] = verticalStackLayout6;
			object obj31;
			xamlServiceProvider21.Add(typeFromHandle19, obj31 = new SimpleValueTargetProvider(array20, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider21.Add(typeof(IReferenceProvider), obj31);
			xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj31);
			xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(169, 41)));
			object dark3 = staticResourceExtension44.ProvideValue(xamlServiceProvider21);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension21.Key = "LightError";
			StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
			{
				Key = "LightError"
			};
			XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
			Type? typeFromHandle20 = typeof(IProvideValueTarget);
			int length19;
			object[] array21 = new object[(length19 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array21, 5, length19);
			array21[0] = appThemeBindingExtension3;
			array21[1] = label16;
			array21[2] = verticalStackLayout5;
			array21[3] = grid2;
			array21[4] = verticalStackLayout6;
			object obj32;
			xamlServiceProvider22.Add(typeFromHandle20, obj32 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider22.Add(typeof(IReferenceProvider), obj32);
			xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj32);
			xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(169, 41)));
			object light3 = staticResourceExtension45.ProvideValue(xamlServiceProvider22);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
			xamlServiceProvider23.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label16, Microsoft.Maui.Controls.Label.TextColorProperty));
			xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(169, 41)));
			BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider23);
			label16.SetBinding(Microsoft.Maui.Controls.Label.TextColorProperty, binding9);
			verticalStackLayout5.Children.Add(label16);
			label17.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label17.SetValue(Microsoft.Maui.Controls.Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
			bindingExtension15.Path = "TestPassed";
			bindingExtension15.TypedBinding = new TypedBinding<Mode6Test, bool>((Mode6Test P_0) => (P_0 != null) ? (P_0.TestPassed, true) : default((bool, bool)), (Mode6Test P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.TestPassed = P_1;
				}
			}, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "TestPassed")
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
			label17.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
			label17.SetValue(Microsoft.Maui.Controls.Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			translateExtension7.Text = "Mode06Page_tbPassed";
			BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
			label17.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding10);
			staticResourceExtension22.Key = "DarkSuccess";
			StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
			{
				Key = "DarkSuccess"
			};
			XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
			Type? typeFromHandle21 = typeof(IProvideValueTarget);
			int length20;
			object[] array22 = new object[(length20 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array22, 5, length20);
			array22[0] = appThemeBindingExtension4;
			array22[1] = label17;
			array22[2] = verticalStackLayout5;
			array22[3] = grid2;
			array22[4] = verticalStackLayout6;
			object obj33;
			xamlServiceProvider24.Add(typeFromHandle21, obj33 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider24.Add(typeof(IReferenceProvider), obj33);
			xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj33);
			xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 41)));
			object dark4 = staticResourceExtension46.ProvideValue(xamlServiceProvider24);
			appThemeBindingExtension4.Dark = dark4;
			staticResourceExtension23.Key = "LightSuccess";
			StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
			{
				Key = "LightSuccess"
			};
			XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
			Type? typeFromHandle22 = typeof(IProvideValueTarget);
			int length21;
			object[] array23 = new object[(length21 = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array23, 5, length21);
			array23[0] = appThemeBindingExtension4;
			array23[1] = label17;
			array23[2] = verticalStackLayout5;
			array23[3] = grid2;
			array23[4] = verticalStackLayout6;
			object obj34;
			xamlServiceProvider25.Add(typeFromHandle22, obj34 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[11]
			{
				nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7,
				nameScope2
			}, root));
			xamlServiceProvider25.Add(typeof(IReferenceProvider), obj34);
			xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj34);
			xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 41)));
			object light4 = staticResourceExtension47.ProvideValue(xamlServiceProvider25);
			appThemeBindingExtension4.Light = light4;
			XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
			xamlServiceProvider26.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label17, Microsoft.Maui.Controls.Label.TextColorProperty));
			xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 41)));
			BindingBase binding11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider26);
			label17.SetBinding(Microsoft.Maui.Controls.Label.TextColorProperty, binding11);
			verticalStackLayout5.Children.Add(label17);
			grid2.Children.Add(verticalStackLayout5);
			label18.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
			label18.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 3);
			label18.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			staticResourceExtension24.Key = "BoolToNegativeConverter";
			StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
			{
				Key = "BoolToNegativeConverter"
			};
			XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
			Type? typeFromHandle23 = typeof(IProvideValueTarget);
			int length22;
			object[] array24 = new object[(length22 = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array24, 4, length22);
			array24[0] = bindingExtension16;
			array24[1] = label18;
			array24[2] = grid2;
			array24[3] = verticalStackLayout6;
			object obj35;
			xamlServiceProvider27.Add(typeFromHandle23, obj35 = new SimpleValueTargetProvider(array24, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[10] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider27.Add(typeof(IReferenceProvider), obj35);
			xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj35);
			xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 37)));
			object converter3 = staticResourceExtension48.ProvideValue(xamlServiceProvider27);
			bindingExtension16.Converter = (IValueConverter)converter3;
			bindingExtension16.Path = "IsPro";
			bindingExtension16.TypedBinding = new TypedBinding<Mode6Test, bool>((Mode6Test P_0) => (P_0 != null) ? (P_0.IsPro, true) : default((bool, bool)), null, new Tuple<Func<Mode6Test, object>, string>[1]
			{
				new Tuple<Func<Mode6Test, object>, string>((Mode6Test P_0) => P_0, "IsPro")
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
			label18.SetBinding(VisualElement.IsVisibleProperty, typedBinding16);
			translateExtension8.Text = "Mode06Page_tbInPro";
			BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
			label18.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, binding12);
			grid2.Children.Add(label18);
			verticalStackLayout6.Children.Add(grid2);
			grid3.SetValue(View.MarginProperty, new Thickness(5.0, 2.0));
			staticResourceExtension25.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
			Type? typeFromHandle24 = typeof(IProvideValueTarget);
			int length23;
			object[] array25 = new object[(length23 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array25, 3, length23);
			array25[0] = appThemeBindingExtension5;
			array25[1] = grid3;
			array25[2] = verticalStackLayout6;
			object obj36;
			xamlServiceProvider28.Add(typeFromHandle24, obj36 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider28.Add(typeof(IReferenceProvider), obj36);
			xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj36);
			xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(191, 33)));
			object dark5 = staticResourceExtension49.ProvideValue(xamlServiceProvider28);
			appThemeBindingExtension5.Dark = dark5;
			staticResourceExtension26.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IProvideValueTarget);
			int length24;
			object[] array26 = new object[(length24 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array26, 3, length24);
			array26[0] = appThemeBindingExtension5;
			array26[1] = grid3;
			array26[2] = verticalStackLayout6;
			object obj37;
			xamlServiceProvider29.Add(typeFromHandle25, obj37 = new SimpleValueTargetProvider(array26, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope16, nameScope13, nameScope9, nameScope7, nameScope2 }, root));
			xamlServiceProvider29.Add(typeof(IReferenceProvider), obj37);
			xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj37);
			xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(191, 33)));
			object light5 = staticResourceExtension50.ProvideValue(xamlServiceProvider29);
			appThemeBindingExtension5.Light = light5;
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			xamlServiceProvider30.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(191, 33)));
			BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider30);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding13);
			grid3.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			verticalStackLayout6.Children.Add(grid3);
			return verticalStackLayout6;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		refreshView.SetValue(Microsoft.Maui.Controls.ContentView.ContentProperty, collectionView);
		grid.Children.Add(refreshView);
		label.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 0);
		label.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = grid;
		array2[2] = mode06Page;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array2, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, mode06Page));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(205, 13)));
		object obj2 = staticResourceExtension2.ProvideValue(xamlServiceProvider);
		label.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label);
		progressBar.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
		progressBar.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(progressBar);
		complexAdViewV.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 2);
		grid.Children.Add(complexAdViewV);
		mode06Page.SetValue(Microsoft.Maui.Controls.ContentPage.ContentProperty, grid);
	}
}
