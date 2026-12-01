using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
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
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Coding.PagesV2.VAG_MQB;

[XamlFilePath("Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml")]
public class MQBTailGatePageCustomization : ContentPage, IQueryAttributable
{
	private bool first_appearing = true;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout stackRoot;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryPassword;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnUpdateState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnLoadFromUserBytes;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApply;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	internal TailGateParametrizeCustomizationCoding Coding { get; private set; }

	public MQBTailGatePageCustomization()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml.cs", 14);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml.cs", 21);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		Coding = (TailGateParametrizeCustomizationCoding)required;
		BindingContext = Coding;
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml.cs", 32);
		if (first_appearing)
		{
			first_appearing = false;
			stackRoot.IsEnabled = false;
			activityFrame.IsVisible = true;
			await Coding.UpdateCurrentState("");
			activityFrame.IsVisible = false;
			stackRoot.IsEnabled = true;
		}
	}

	private async void btnChooseOtherVersion_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnChooseOtherVersion_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml.cs", 46);
		TailGateParametrizeCustomizationCoding coding = BindingContext as TailGateParametrizeCustomizationCoding;
		if (string.IsNullOrEmpty(coding.PartNumber))
		{
			await DisplayAlert("Error", "Partnumber not detected, coding not supported!", "OK");
			return;
		}
		if (coding.LongCoding == null || coding.LongCoding.Length == 0)
		{
			await DisplayAlert("Error", "Long coding not detected, coding not supported!", "OK");
			return;
		}
		IEnumerable<ValueItemWithTranslation> items = from text in (from result in PackageFileReader.GetFilesInDirectory("vag.tailgate6d.")
				orderby result
				select result).ToArray()
			where text.Contains(Coding.PartNumber, StringComparison.OrdinalIgnoreCase) || text.Contains(Coding.DSVersion, StringComparison.OrdinalIgnoreCase)
			select new ValueItemWithTranslation
			{
				Title = Path.GetFileNameWithoutExtension(text).Replace('_', ' ').Trim(' ')
					.ToUpper(),
				Value = text
			};
		Action<ValueItemWithTranslation> selectedCallback = (ValueItemWithTranslation selected) =>
		{
			try
			{
				MQB_6D_DatasetBuilderModel mQB_6D_DatasetBuilderModel = new MQB_6D_DatasetBuilderModel();
				using (Stream stream = PackageFileReader.OpenFileStream("vag.tailgate6d." + selected.Value))
				{
					byte[] array = new byte[stream.Length];
					stream.Read(array, 0, array.Length);
					mQB_6D_DatasetBuilderModel.LoadFromBytes(array, coding.PartNumber, coding.LongCoding);
				}
				coding.Model = mQB_6D_DatasetBuilderModel;
				coding.DisplayControls = true;
			}
			catch (Exception)
			{
				App.GetCurrentPage()?.DisplayAlert("Error!", "Error loading dataset " + selected.Title, "OK");
			}
		};
		ItemWithValueSelectorPageNavigationArgs argument = new ItemWithValueSelectorPageNavigationArgs("Dataset version", items, null, selectedCallback);
		await AppNavigation.GoToAsync(AppRoutes.Coding.ItemWithValueSelectorPage, argument);
	}

	private async void btnApply_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnApply_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml.cs", 92);
		TailGateParametrizeCustomizationCoding Coding = BindingContext as TailGateParametrizeCustomizationCoding;
		if (!Coding.Model.IsLoaded)
		{
			await DisplayAlert(Coding.CurrentState, "", "OK");
		}
		if (Coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", Translate.GetString("FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		if (SharedSettings.Current.CodingsCounter >= 3 && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", string.Format(Translate.GetString("coding_FreeCodingsFinished"), SharedSettings.Current.CodingsCounter, 3), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		activityFrame.IsVisible = true;
		stackRoot.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				activityFrame.Text = text;
			});
		});
		CodingRequestResult codingRequestResult = await Coding.Execute(entryPassword.Value, "", "", progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
		}
		else
		{
			SharedSettings.Current.CodingsCounter++;
			await DisplayAlert(Coding.Name, Translate.GetString("coding_OperationFinished"), "OK");
		}
		activityFrame.IsVisible = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		stackRoot.IsEnabled = true;
	}

	private async void BtnUpdateState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnUpdateState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml.cs", 145);
		await UpdateState();
	}

	public async Task UpdateState()
	{
		LifecycleLogger.LogFire("UpdateState", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml.cs", 151);
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		activityFrame.IsVisible = true;
		stackRoot.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + text;
			});
		});
		if (!App.OBDSimulator.IsActive)
		{
			await Coding.UpdateCurrentState("", progress);
		}
		activityFrame.IsVisible = false;
		stackRoot.IsEnabled = true;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
	}

	private void BtnLoadFromUserBytes_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnLoadFromUserBytes_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\MQBTailGatePageCustomization.xaml.cs", 171);
		Coding.Model.LoadFromUserBytes();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("stackRoot")]
	[MemberNotNull("entryPassword")]
	[MemberNotNull("btnUpdateState")]
	[MemberNotNull("btnLoadFromUserBytes")]
	[MemberNotNull("btnApply")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter emptyStringToFalseConverter = new EmptyStringToFalseConverter();
		EmptyStringToTrueConverter emptyStringToTrueConverter = new EmptyStringToTrueConverter();
		VagCodingPlatformToTrueConverter value = new VagCodingPlatformToTrueConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Span span = new Span();
		Span span2 = new Span();
		BindingExtension bindingExtension4 = new BindingExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label3 = new Label();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Span span4 = new Span();
		BindingExtension bindingExtension8 = new BindingExtension();
		Span span5 = new Span();
		FormattedString formattedString2 = new FormattedString();
		Label label4 = new Label();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label5 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		BindingExtension bindingExtension10 = new BindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		BindingExtension bindingExtension13 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		Label label6 = new Label();
		BindingExtension bindingExtension17 = new BindingExtension();
		Byte64Values byte64Values = Byte64Values.Unknown;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		BindingExtension bindingExtension18 = new BindingExtension();
		Byte64Values byte64Values2 = Byte64Values.NoEasyClose;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		BindingExtension bindingExtension19 = new BindingExtension();
		Byte64Values byte64Values3 = Byte64Values.OpenCloseFromRemote;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		BindingExtension bindingExtension20 = new BindingExtension();
		Byte64Values byte64Values4 = Byte64Values.OnlyOpenFromRemote;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		Label label7 = new Label();
		BindingExtension bindingExtension25 = new BindingExtension();
		Byte66LowNibblePartValues byte66LowNibblePartValues = Byte66LowNibblePartValues.Unknown;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		BindingExtension bindingExtension26 = new BindingExtension();
		Byte66LowNibblePartValues byte66LowNibblePartValues2 = Byte66LowNibblePartValues.AllowOpenAndCloseWhileIgnitionOnAndOff;
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		BindingExtension bindingExtension27 = new BindingExtension();
		Byte66LowNibblePartValues byte66LowNibblePartValues3 = Byte66LowNibblePartValues.AllowClosingWhileEngineRunning;
		SettingsRadioItem settingsRadioItem7 = new SettingsRadioItem();
		BindingExtension bindingExtension28 = new BindingExtension();
		Byte66LowNibblePartValues byte66LowNibblePartValues4 = Byte66LowNibblePartValues.AllowOnlyOpeningWhileIgnitionTurnedOn;
		SettingsRadioItem settingsRadioItem8 = new SettingsRadioItem();
		BindingExtension bindingExtension29 = new BindingExtension();
		Byte66LowNibblePartValues byte66LowNibblePartValues5 = Byte66LowNibblePartValues.AllowOnlyOpeningWhileIgnitionTurnedOnOrOff;
		SettingsRadioItem settingsRadioItem9 = new SettingsRadioItem();
		BindingExtension bindingExtension30 = new BindingExtension();
		Byte66LowNibblePartValues byte66LowNibblePartValues6 = Byte66LowNibblePartValues.AllowOnlyOpeningWhileIgnitionTurnedOff;
		SettingsRadioItem settingsRadioItem10 = new SettingsRadioItem();
		BindingExtension bindingExtension31 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		BindingExtension bindingExtension32 = new BindingExtension();
		SettingsCheckBox settingsCheckBox7 = new SettingsCheckBox();
		BindingExtension bindingExtension33 = new BindingExtension();
		SettingsCheckBox settingsCheckBox8 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		Label label8 = new Label();
		BindingExtension bindingExtension34 = new BindingExtension();
		EasyCloseModes easyCloseModes = EasyCloseModes.Unknown;
		SettingsRadioItem settingsRadioItem11 = new SettingsRadioItem();
		BindingExtension bindingExtension35 = new BindingExtension();
		EasyCloseModes easyCloseModes2 = EasyCloseModes.Enabled;
		SettingsRadioItem settingsRadioItem12 = new SettingsRadioItem();
		BindingExtension bindingExtension36 = new BindingExtension();
		EasyCloseModes easyCloseModes3 = EasyCloseModes.Disabled;
		SettingsRadioItem settingsRadioItem13 = new SettingsRadioItem();
		BindingExtension bindingExtension37 = new BindingExtension();
		SettingsCheckBox settingsCheckBox9 = new SettingsCheckBox();
		BindingExtension bindingExtension38 = new BindingExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		BindingExtension bindingExtension40 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry2 = new SettingsLongTextEntry();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		SettingsButton settingsButton3 = new SettingsButton();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		VerticalStackLayout verticalStackLayout5 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		MQBTailGatePageCustomization mQBTailGatePageCustomization;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(mQBTailGatePageCustomization = this) ?? new NameScope());
		NameScope.SetNameScope(mQBTailGatePageCustomization, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)mQBTailGatePageCustomization);
		if (mQBTailGatePageCustomization.StyleId == null)
		{
			mQBTailGatePageCustomization.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("stackRoot", (object)verticalStackLayout5);
		if (verticalStackLayout5.StyleId == null)
		{
			verticalStackLayout5.StyleId = "stackRoot";
		}
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryPassword", (object)settingsShortTextEntry);
		if (settingsShortTextEntry.StyleId == null)
		{
			settingsShortTextEntry.StyleId = "entryPassword";
		}
		label4.transientNamescope = nameScope;
		formattedString2.transientNamescope = nameScope;
		span4.transientNamescope = nameScope;
		span5.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUpdateState", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnUpdateState";
		}
		verticalStackLayout4.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		settingsRadioItem6.transientNamescope = nameScope;
		settingsRadioItem7.transientNamescope = nameScope;
		settingsRadioItem8.transientNamescope = nameScope;
		settingsRadioItem9.transientNamescope = nameScope;
		settingsRadioItem10.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		settingsCheckBox7.transientNamescope = nameScope;
		settingsCheckBox8.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		settingsRadioItem11.transientNamescope = nameScope;
		settingsRadioItem12.transientNamescope = nameScope;
		settingsRadioItem13.transientNamescope = nameScope;
		settingsCheckBox9.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		settingsLongTextEntry2.transientNamescope = nameScope;
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnLoadFromUserBytes", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnLoadFromUserBytes";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApply", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnApply";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = mQBTailGatePageCustomization;
		stackRoot = verticalStackLayout5;
		entryPassword = settingsShortTextEntry;
		btnUpdateState = settingsButton;
		btnLoadFromUserBytes = settingsButton2;
		btnApply = settingsButton3;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		mQBTailGatePageCustomization.SetBinding(Page.TitleProperty, binding);
		mQBTailGatePageCustomization.Loaded += mQBTailGatePageCustomization.page_Loaded;
		mQBTailGatePageCustomization.Resources.Add("EmptyStringToFalseConverter", emptyStringToFalseConverter);
		mQBTailGatePageCustomization.Resources.Add("EmptyStringToTrueConverter", emptyStringToTrueConverter);
		mQBTailGatePageCustomization.Resources.Add("VagCodingPlatformToTrueConverter", value);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout5;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = mQBTailGatePageCustomization;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 53)));
		object obj2 = staticResourceExtension19.ProvideValue(xamlServiceProvider);
		verticalStackLayout5.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout5;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = mQBTailGatePageCustomization;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 21)));
		object obj4 = staticResourceExtension20.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension.Path = "Name";
		bindingExtension.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Name = P_1;
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Name")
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
		label.SetBinding(Label.TextProperty, typedBinding);
		verticalStackLayout5.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label2;
		array3[1] = verticalStackLayout5;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = mQBTailGatePageCustomization;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 24)));
		object obj6 = staticResourceExtension21.ProvideValue(xamlServiceProvider3);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension2.Path = "Description";
		bindingExtension2.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.Description, true) : default((string, bool)), (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Description = P_1;
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Description")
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
		label2.SetBinding(Label.TextProperty, typedBinding2);
		verticalStackLayout5.Children.Add(label2);
		staticResourceExtension4.Key = "EmptyStringToFalseConverter";
		bindingExtension3.Converter = emptyStringToFalseConverter;
		bindingExtension3.Path = "InnerDescription";
		bindingExtension3.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.InnerDescription, true) : default((string, bool)), (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InnerDescription = P_1;
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "InnerDescription")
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
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = label3;
		array4[1] = verticalStackLayout5;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = mQBTailGatePageCustomization;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 119)));
		object obj8 = staticResourceExtension22.ProvideValue(xamlServiceProvider4);
		label3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension2.Text = "common_Important";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding2);
		span.SetValue(Span.TextColorProperty, Colors.Red);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		bindingExtension4.Path = "InnerDescription";
		bindingExtension4.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.InnerDescription, true) : default((string, bool)), (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InnerDescription = P_1;
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "InnerDescription")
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
		span3.SetBinding(Span.TextProperty, typedBinding4);
		formattedString.Spans.Add(span3);
		label3.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout5.Children.Add(label3);
		bindingExtension5.Path = "PasswordVisible";
		bindingExtension5.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.PasswordVisible, true) : default((bool, bool)), (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PasswordVisible = P_1;
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "PasswordVisible")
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		staticResourceExtension6.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = verticalStackLayout;
		array5[1] = verticalStackLayout5;
		array5[2] = scrollView;
		array5[3] = grid;
		array5[4] = mQBTailGatePageCustomization;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 76)));
		object obj10 = staticResourceExtension23.ProvideValue(xamlServiceProvider5);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension3.Text = "coding_Password";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding3);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "Password";
		bindingExtension6.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.Password, true) : default((string, bool)), (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Password = P_1;
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Password")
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
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		staticResourceExtension7.Key = "EmptyStringToFalseConverter";
		bindingExtension7.Converter = emptyStringToFalseConverter;
		bindingExtension7.Path = "PasswordHint";
		bindingExtension7.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.PasswordHint, true) : default((string, bool)), (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PasswordHint = P_1;
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "PasswordHint")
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
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
		staticResourceExtension8.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = label4;
		array6[1] = verticalStackLayout;
		array6[2] = verticalStackLayout5;
		array6[3] = scrollView;
		array6[4] = grid;
		array6[5] = mQBTailGatePageCustomization;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 119)));
		object obj12 = staticResourceExtension24.ProvideValue(xamlServiceProvider6);
		label4.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension4.Text = "coding_PasswordHint";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		span4.SetBinding(Span.TextProperty, binding4);
		formattedString2.Spans.Add(span4);
		bindingExtension8.Path = "PasswordHint";
		bindingExtension8.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.PasswordHint, true) : default((string, bool)), (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PasswordHint = P_1;
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "PasswordHint")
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
		span5.SetBinding(Span.TextProperty, typedBinding8);
		formattedString2.Spans.Add(span5);
		label4.SetValue(Label.FormattedTextProperty, formattedString2);
		verticalStackLayout.Children.Add(label4);
		bindingExtension9.Mode = BindingMode.OneWay;
		staticResourceExtension9.Key = "EmptyStringToTrueConverter";
		bindingExtension9.Converter = emptyStringToTrueConverter;
		bindingExtension9.Path = "Password";
		bindingExtension9.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.Password, true) : default((string, bool)), null, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Password")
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
		label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding9);
		staticResourceExtension10.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = label5;
		array7[1] = verticalStackLayout;
		array7[2] = verticalStackLayout5;
		array7[3] = scrollView;
		array7[4] = grid;
		array7[5] = mQBTailGatePageCustomization;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 25)));
		object obj14 = staticResourceExtension25.ProvideValue(xamlServiceProvider7);
		label5.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		translateExtension5.Text = "coding_PasswordNotRequired";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label5);
		verticalStackLayout5.Children.Add(verticalStackLayout);
		bindingExtension10.Mode = BindingMode.OneWay;
		bindingExtension10.Path = "CurrentState";
		bindingExtension10.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.CurrentState, true) : default((string, bool)), null, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "CurrentState")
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
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, typedBinding10);
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "HasCurrentState";
		bindingExtension11.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.HasCurrentState, true) : default((bool, bool)), null, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "HasCurrentState")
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
		settingsLabel.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		settingsLabel.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		verticalStackLayout5.Children.Add(settingsLabel);
		translateExtension6.Text = "common_Refresh";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "HasCurrentState";
		bindingExtension12.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.HasCurrentState, true) : default((bool, bool)), null, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "HasCurrentState")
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
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		settingsButton.Tapped += mQBTailGatePageCustomization.BtnUpdateState_Clicked;
		verticalStackLayout5.Children.Add(settingsButton);
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "DisplayControls";
		bindingExtension13.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) => (P_0 != null) ? (P_0.DisplayControls, true) : default((bool, bool)), null, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[1]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "DisplayControls")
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
		verticalStackLayout4.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		staticResourceExtension11.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = verticalStackLayout4;
		array8[1] = verticalStackLayout5;
		array8[2] = scrollView;
		array8[3] = grid;
		array8[4] = mQBTailGatePageCustomization;
		object obj15;
		xamlServiceProvider8.Add(typeFromHandle8, obj15 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(72, 89)));
		object obj16 = staticResourceExtension26.ProvideValue(xamlServiceProvider8);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		settingsCheckBox.SetValue(SettingsItemBase.TitleProperty, "Make byte 0x62 equal to long coding value");
		staticResourceExtension12.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 7];
		array9[0] = bindingExtension14;
		array9[1] = settingsCheckBox;
		array9[2] = verticalStackLayout4;
		array9[3] = verticalStackLayout5;
		array9[4] = scrollView;
		array9[5] = grid;
		array9[6] = mQBTailGatePageCustomization;
		object obj17;
		xamlServiceProvider9.Add(typeFromHandle9, obj17 = new SimpleValueTargetProvider(array9, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 25)));
		object converter = staticResourceExtension27.ProvideValue(xamlServiceProvider9);
		bindingExtension14.Converter = (IValueConverter)converter;
		bindingExtension14.Path = "Model.IsByte62EqualsToLongCodingFirstByte";
		bindingExtension14.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).IsByte62EqualsToLongCodingFirstByte, true);
				}
			}
			return ((bool, bool))default;
		}, null, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "IsByte62EqualsToLongCodingFirstByte")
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
		settingsCheckBox.SetBinding(VisualElement.IsVisibleProperty, typedBinding14);
		bindingExtension15.Path = "Model.ShouldSetByte62FromLongCoding";
		bindingExtension15.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).ShouldSetByte62FromLongCoding, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).ShouldSetByte62FromLongCoding = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "ShouldSetByte62FromLongCoding")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding15);
		verticalStackLayout4.Children.Add(settingsCheckBox);
		staticResourceExtension13.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 7];
		array10[0] = bindingExtension16;
		array10[1] = verticalStackLayout2;
		array10[2] = verticalStackLayout4;
		array10[3] = verticalStackLayout5;
		array10[4] = scrollView;
		array10[5] = grid;
		array10[6] = mQBTailGatePageCustomization;
		object obj18;
		xamlServiceProvider10.Add(typeFromHandle10, obj18 = new SimpleValueTargetProvider(array10, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 42)));
		object converter2 = staticResourceExtension28.ProvideValue(xamlServiceProvider10);
		bindingExtension16.Converter = (IValueConverter)converter2;
		bindingExtension16.Path = "Model.UseUserDefinedBytes";
		bindingExtension16.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).UseUserDefinedBytes, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).UseUserDefinedBytes = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "UseUserDefinedBytes")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding16);
		staticResourceExtension14.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 6];
		array11[0] = verticalStackLayout2;
		array11[1] = verticalStackLayout4;
		array11[2] = verticalStackLayout5;
		array11[3] = scrollView;
		array11[4] = grid;
		array11[5] = mQBTailGatePageCustomization;
		object obj19;
		xamlServiceProvider11.Add(typeFromHandle11, obj19 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 142)));
		object obj20 = staticResourceExtension29.ProvideValue(xamlServiceProvider11);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		staticResourceExtension15.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 7];
		array12[0] = label6;
		array12[1] = verticalStackLayout2;
		array12[2] = verticalStackLayout4;
		array12[3] = verticalStackLayout5;
		array12[4] = scrollView;
		array12[5] = grid;
		array12[6] = mQBTailGatePageCustomization;
		object obj21;
		xamlServiceProvider12.Add(typeFromHandle12, obj21 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 32)));
		object obj22 = staticResourceExtension30.ProvideValue(xamlServiceProvider12);
		label6.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		label6.SetValue(Label.TextProperty, "Easy close options:");
		verticalStackLayout2.Children.Add(label6);
		settingsRadioItem.SetValue(SettingsItemBase.TitleProperty, "Unknown/Leave unchanged");
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "Model.Byte64";
		bindingExtension17.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte64Values>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte64, true);
				}
			}
			return ((Byte64Values, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte64Values P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte64 = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte64")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding17);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, byte64Values);
		verticalStackLayout2.Children.Add(settingsRadioItem);
		settingsRadioItem2.SetValue(SettingsItemBase.TitleProperty, "No Easy close");
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "Model.Byte64";
		bindingExtension18.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte64Values>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte64, true);
				}
			}
			return ((Byte64Values, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte64Values P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte64 = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte64")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding18);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, byte64Values2);
		verticalStackLayout2.Children.Add(settingsRadioItem2);
		settingsRadioItem3.SetValue(SettingsItemBase.TitleProperty, "Open/Close from remote");
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "Model.Byte64";
		bindingExtension19.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte64Values>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte64, true);
				}
			}
			return ((Byte64Values, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte64Values P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte64 = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte64")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding19);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, byte64Values3);
		verticalStackLayout2.Children.Add(settingsRadioItem3);
		settingsRadioItem4.SetValue(SettingsItemBase.TitleProperty, "Only open from remote");
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "Model.Byte64";
		bindingExtension20.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte64Values>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte64, true);
				}
			}
			return ((Byte64Values, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte64Values P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte64 = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte64")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding20);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, byte64Values4);
		verticalStackLayout2.Children.Add(settingsRadioItem4);
		verticalStackLayout4.Children.Add(verticalStackLayout2);
		settingsCheckBox2.SetValue(SettingsItemBase.TitleProperty, "Kick Close enabled");
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "Model.KickCloseEnabled";
		bindingExtension21.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).KickCloseEnabled, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).KickCloseEnabled = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "KickCloseEnabled")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding21);
		verticalStackLayout4.Children.Add(settingsCheckBox2);
		settingsCheckBox3.SetValue(SettingsItemBase.TitleProperty, "Closing forbidden when key is near");
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "Model.IsClosingForbiddenWhenKeyIsNear";
		bindingExtension22.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).IsClosingForbiddenWhenKeyIsNear, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).IsClosingForbiddenWhenKeyIsNear = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "IsClosingForbiddenWhenKeyIsNear")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding22);
		verticalStackLayout4.Children.Add(settingsCheckBox3);
		settingsCheckBox4.SetValue(SettingsItemBase.TitleProperty, "Remote closing forbidden");
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "Model.IsRemoteClosingForbidden";
		bindingExtension23.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).IsRemoteClosingForbidden, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).IsRemoteClosingForbidden = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "IsRemoteClosingForbidden")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding23);
		verticalStackLayout4.Children.Add(settingsCheckBox4);
		settingsCheckBox5.SetValue(SettingsItemBase.TitleProperty, "Opening forbidden while ignition turned on");
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "Model.IsOpeningForbiddenWhileIgnitionTurnedOn";
		bindingExtension24.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).IsOpeningForbiddenWhileIgnitionTurnedOn, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).IsOpeningForbiddenWhileIgnitionTurnedOn = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "IsOpeningForbiddenWhileIgnitionTurnedOn")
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
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding24);
		verticalStackLayout4.Children.Add(settingsCheckBox5);
		staticResourceExtension16.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 6];
		array13[0] = label7;
		array13[1] = verticalStackLayout4;
		array13[2] = verticalStackLayout5;
		array13[3] = scrollView;
		array13[4] = grid;
		array13[5] = mQBTailGatePageCustomization;
		object obj23;
		xamlServiceProvider13.Add(typeFromHandle13, obj23 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 28)));
		object obj24 = staticResourceExtension31.ProvideValue(xamlServiceProvider13);
		label7.SetValue(VisualElement.StyleProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
		label7.SetValue(Label.TextProperty, "Interior button:");
		verticalStackLayout4.Children.Add(label7);
		settingsRadioItem5.SetValue(SettingsItemBase.TitleProperty, "Unknown/Leave unchaged");
		bindingExtension25.Mode = BindingMode.TwoWay;
		bindingExtension25.Path = "Model.Byte66InteriorButton";
		bindingExtension25.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte66LowNibblePartValues>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton, true);
				}
			}
			return ((Byte66LowNibblePartValues, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte66LowNibblePartValues P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte66InteriorButton")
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
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding25);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, byte66LowNibblePartValues);
		verticalStackLayout4.Children.Add(settingsRadioItem5);
		settingsRadioItem6.SetValue(SettingsItemBase.TitleProperty, "Allow open and close while ignition on and off");
		bindingExtension26.Mode = BindingMode.TwoWay;
		bindingExtension26.Path = "Model.Byte66InteriorButton";
		bindingExtension26.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte66LowNibblePartValues>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton, true);
				}
			}
			return ((Byte66LowNibblePartValues, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte66LowNibblePartValues P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte66InteriorButton")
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
		settingsRadioItem6.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding26);
		settingsRadioItem6.SetValue(SettingsRadioItem.ValueProperty, byte66LowNibblePartValues2);
		verticalStackLayout4.Children.Add(settingsRadioItem6);
		settingsRadioItem7.SetValue(SettingsItemBase.TitleProperty, "Allow closing while engine is running");
		bindingExtension27.Mode = BindingMode.TwoWay;
		bindingExtension27.Path = "Model.Byte66InteriorButton";
		bindingExtension27.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte66LowNibblePartValues>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton, true);
				}
			}
			return ((Byte66LowNibblePartValues, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte66LowNibblePartValues P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte66InteriorButton")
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
		settingsRadioItem7.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding27);
		settingsRadioItem7.SetValue(SettingsRadioItem.ValueProperty, byte66LowNibblePartValues3);
		verticalStackLayout4.Children.Add(settingsRadioItem7);
		settingsRadioItem8.SetValue(SettingsItemBase.TitleProperty, "Allow only opening while ignition is turned On");
		bindingExtension28.Mode = BindingMode.TwoWay;
		bindingExtension28.Path = "Model.Byte66InteriorButton";
		bindingExtension28.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte66LowNibblePartValues>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton, true);
				}
			}
			return ((Byte66LowNibblePartValues, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte66LowNibblePartValues P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte66InteriorButton")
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
		settingsRadioItem8.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding28);
		settingsRadioItem8.SetValue(SettingsRadioItem.ValueProperty, byte66LowNibblePartValues4);
		verticalStackLayout4.Children.Add(settingsRadioItem8);
		settingsRadioItem9.SetValue(SettingsItemBase.TitleProperty, "Allow only opening while ignition is turned On or Off");
		bindingExtension29.Mode = BindingMode.TwoWay;
		bindingExtension29.Path = "Model.Byte66InteriorButton";
		bindingExtension29.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte66LowNibblePartValues>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton, true);
				}
			}
			return ((Byte66LowNibblePartValues, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte66LowNibblePartValues P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte66InteriorButton")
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
		settingsRadioItem9.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding29);
		settingsRadioItem9.SetValue(SettingsRadioItem.ValueProperty, byte66LowNibblePartValues5);
		verticalStackLayout4.Children.Add(settingsRadioItem9);
		settingsRadioItem10.SetValue(SettingsItemBase.TitleProperty, "Allow only opening while ignition is turned Off");
		bindingExtension30.Mode = BindingMode.TwoWay;
		bindingExtension30.Path = "Model.Byte66InteriorButton";
		bindingExtension30.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, Byte66LowNibblePartValues>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton, true);
				}
			}
			return ((Byte66LowNibblePartValues, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, Byte66LowNibblePartValues P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Byte66InteriorButton = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Byte66InteriorButton")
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
		settingsRadioItem10.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding30);
		settingsRadioItem10.SetValue(SettingsRadioItem.ValueProperty, byte66LowNibblePartValues6);
		verticalStackLayout4.Children.Add(settingsRadioItem10);
		settingsCheckBox6.SetValue(SettingsItemBase.TitleProperty, "Interior button: only unlocks trunk");
		bindingExtension31.Mode = BindingMode.TwoWay;
		bindingExtension31.Path = "Model.InteriorButtonOnlyUnlocksTrunk";
		bindingExtension31.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).InteriorButtonOnlyUnlocksTrunk, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).InteriorButtonOnlyUnlocksTrunk = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "InteriorButtonOnlyUnlocksTrunk")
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
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding31);
		verticalStackLayout4.Children.Add(settingsCheckBox6);
		settingsCheckBox7.SetValue(SettingsItemBase.TitleProperty, "Interior button: close by holding");
		bindingExtension32.Mode = BindingMode.TwoWay;
		bindingExtension32.Path = "Model.InteriorButtonCloseByHolding";
		bindingExtension32.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).InteriorButtonCloseByHolding, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).InteriorButtonCloseByHolding = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "InteriorButtonCloseByHolding")
		});
		bindingExtension32.TypedBinding.Mode = bindingExtension32.Mode;
		bindingExtension32.TypedBinding.Converter = bindingExtension32.Converter;
		bindingExtension32.TypedBinding.ConverterParameter = bindingExtension32.ConverterParameter;
		bindingExtension32.TypedBinding.StringFormat = bindingExtension32.StringFormat;
		bindingExtension32.TypedBinding.Source = bindingExtension32.Source;
		bindingExtension32.TypedBinding.UpdateSourceEventName = bindingExtension32.UpdateSourceEventName;
		bindingExtension32.TypedBinding.FallbackValue = bindingExtension32.FallbackValue;
		bindingExtension32.TypedBinding.TargetNullValue = bindingExtension32.TargetNullValue;
		BindingBase typedBinding32 = bindingExtension32.TypedBinding;
		settingsCheckBox7.SetBinding(SettingsCheckBox.ValueProperty, typedBinding32);
		verticalStackLayout4.Children.Add(settingsCheckBox7);
		settingsCheckBox8.SetValue(SettingsItemBase.TitleProperty, "Interior button: Restricted");
		bindingExtension33.Mode = BindingMode.TwoWay;
		bindingExtension33.Path = "Model.InteriorButtonRestricted";
		bindingExtension33.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).InteriorButtonRestricted, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).InteriorButtonRestricted = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "InteriorButtonRestricted")
		});
		bindingExtension33.TypedBinding.Mode = bindingExtension33.Mode;
		bindingExtension33.TypedBinding.Converter = bindingExtension33.Converter;
		bindingExtension33.TypedBinding.ConverterParameter = bindingExtension33.ConverterParameter;
		bindingExtension33.TypedBinding.StringFormat = bindingExtension33.StringFormat;
		bindingExtension33.TypedBinding.Source = bindingExtension33.Source;
		bindingExtension33.TypedBinding.UpdateSourceEventName = bindingExtension33.UpdateSourceEventName;
		bindingExtension33.TypedBinding.FallbackValue = bindingExtension33.FallbackValue;
		bindingExtension33.TypedBinding.TargetNullValue = bindingExtension33.TargetNullValue;
		BindingBase typedBinding33 = bindingExtension33.TypedBinding;
		settingsCheckBox8.SetBinding(SettingsCheckBox.ValueProperty, typedBinding33);
		verticalStackLayout4.Children.Add(settingsCheckBox8);
		staticResourceExtension17.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 6];
		array14[0] = label8;
		array14[1] = verticalStackLayout4;
		array14[2] = verticalStackLayout5;
		array14[3] = scrollView;
		array14[4] = grid;
		array14[5] = mQBTailGatePageCustomization;
		object obj25;
		xamlServiceProvider14.Add(typeFromHandle14, obj25 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 28)));
		object obj26 = staticResourceExtension32.ProvideValue(xamlServiceProvider14);
		label8.SetValue(VisualElement.StyleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		label8.SetValue(Label.TextProperty, "Easy close configuration:");
		verticalStackLayout4.Children.Add(label8);
		settingsRadioItem11.SetValue(SettingsItemBase.TitleProperty, "Unknown/Leave unchaged");
		bindingExtension34.Mode = BindingMode.TwoWay;
		bindingExtension34.Path = "Model.EasyCloseEnabled";
		bindingExtension34.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, EasyCloseModes>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).EasyCloseEnabled, true);
				}
			}
			return ((EasyCloseModes, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, EasyCloseModes P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).EasyCloseEnabled = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "EasyCloseEnabled")
		});
		bindingExtension34.TypedBinding.Mode = bindingExtension34.Mode;
		bindingExtension34.TypedBinding.Converter = bindingExtension34.Converter;
		bindingExtension34.TypedBinding.ConverterParameter = bindingExtension34.ConverterParameter;
		bindingExtension34.TypedBinding.StringFormat = bindingExtension34.StringFormat;
		bindingExtension34.TypedBinding.Source = bindingExtension34.Source;
		bindingExtension34.TypedBinding.UpdateSourceEventName = bindingExtension34.UpdateSourceEventName;
		bindingExtension34.TypedBinding.FallbackValue = bindingExtension34.FallbackValue;
		bindingExtension34.TypedBinding.TargetNullValue = bindingExtension34.TargetNullValue;
		BindingBase typedBinding34 = bindingExtension34.TypedBinding;
		settingsRadioItem11.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding34);
		settingsRadioItem11.SetValue(SettingsRadioItem.ValueProperty, easyCloseModes);
		verticalStackLayout4.Children.Add(settingsRadioItem11);
		settingsRadioItem12.SetValue(SettingsItemBase.TitleProperty, "Enabled");
		bindingExtension35.Mode = BindingMode.TwoWay;
		bindingExtension35.Path = "Model.EasyCloseEnabled";
		bindingExtension35.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, EasyCloseModes>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).EasyCloseEnabled, true);
				}
			}
			return ((EasyCloseModes, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, EasyCloseModes P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).EasyCloseEnabled = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "EasyCloseEnabled")
		});
		bindingExtension35.TypedBinding.Mode = bindingExtension35.Mode;
		bindingExtension35.TypedBinding.Converter = bindingExtension35.Converter;
		bindingExtension35.TypedBinding.ConverterParameter = bindingExtension35.ConverterParameter;
		bindingExtension35.TypedBinding.StringFormat = bindingExtension35.StringFormat;
		bindingExtension35.TypedBinding.Source = bindingExtension35.Source;
		bindingExtension35.TypedBinding.UpdateSourceEventName = bindingExtension35.UpdateSourceEventName;
		bindingExtension35.TypedBinding.FallbackValue = bindingExtension35.FallbackValue;
		bindingExtension35.TypedBinding.TargetNullValue = bindingExtension35.TargetNullValue;
		BindingBase typedBinding35 = bindingExtension35.TypedBinding;
		settingsRadioItem12.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding35);
		settingsRadioItem12.SetValue(SettingsRadioItem.ValueProperty, easyCloseModes2);
		verticalStackLayout4.Children.Add(settingsRadioItem12);
		settingsRadioItem13.SetValue(SettingsItemBase.TitleProperty, "Disabled");
		bindingExtension36.Mode = BindingMode.TwoWay;
		bindingExtension36.Path = "Model.EasyCloseEnabled";
		bindingExtension36.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, EasyCloseModes>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).EasyCloseEnabled, true);
				}
			}
			return ((EasyCloseModes, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, EasyCloseModes P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).EasyCloseEnabled = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "EasyCloseEnabled")
		});
		bindingExtension36.TypedBinding.Mode = bindingExtension36.Mode;
		bindingExtension36.TypedBinding.Converter = bindingExtension36.Converter;
		bindingExtension36.TypedBinding.ConverterParameter = bindingExtension36.ConverterParameter;
		bindingExtension36.TypedBinding.StringFormat = bindingExtension36.StringFormat;
		bindingExtension36.TypedBinding.Source = bindingExtension36.Source;
		bindingExtension36.TypedBinding.UpdateSourceEventName = bindingExtension36.UpdateSourceEventName;
		bindingExtension36.TypedBinding.FallbackValue = bindingExtension36.FallbackValue;
		bindingExtension36.TypedBinding.TargetNullValue = bindingExtension36.TargetNullValue;
		BindingBase typedBinding36 = bindingExtension36.TypedBinding;
		settingsRadioItem13.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding36);
		settingsRadioItem13.SetValue(SettingsRadioItem.ValueProperty, easyCloseModes3);
		verticalStackLayout4.Children.Add(settingsRadioItem13);
		settingsCheckBox9.SetValue(SettingsItemBase.TitleProperty, "Use user defined bytes");
		bindingExtension37.Mode = BindingMode.TwoWay;
		bindingExtension37.Path = "Model.UseUserDefinedBytes";
		bindingExtension37.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).UseUserDefinedBytes, true);
				}
			}
			return ((bool, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, bool P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).UseUserDefinedBytes = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "UseUserDefinedBytes")
		});
		bindingExtension37.TypedBinding.Mode = bindingExtension37.Mode;
		bindingExtension37.TypedBinding.Converter = bindingExtension37.Converter;
		bindingExtension37.TypedBinding.ConverterParameter = bindingExtension37.ConverterParameter;
		bindingExtension37.TypedBinding.StringFormat = bindingExtension37.StringFormat;
		bindingExtension37.TypedBinding.Source = bindingExtension37.Source;
		bindingExtension37.TypedBinding.UpdateSourceEventName = bindingExtension37.UpdateSourceEventName;
		bindingExtension37.TypedBinding.FallbackValue = bindingExtension37.FallbackValue;
		bindingExtension37.TypedBinding.TargetNullValue = bindingExtension37.TargetNullValue;
		BindingBase typedBinding37 = bindingExtension37.TypedBinding;
		settingsCheckBox9.SetBinding(SettingsCheckBox.ValueProperty, typedBinding37);
		verticalStackLayout4.Children.Add(settingsCheckBox9);
		bindingExtension38.Mode = BindingMode.OneWay;
		bindingExtension38.Path = "Model.UseUserDefinedBytes";
		bindingExtension38.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, bool>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).UseUserDefinedBytes, true);
				}
			}
			return ((bool, bool))default;
		}, null, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "UseUserDefinedBytes")
		});
		bindingExtension38.TypedBinding.Mode = bindingExtension38.Mode;
		bindingExtension38.TypedBinding.Converter = bindingExtension38.Converter;
		bindingExtension38.TypedBinding.ConverterParameter = bindingExtension38.ConverterParameter;
		bindingExtension38.TypedBinding.StringFormat = bindingExtension38.StringFormat;
		bindingExtension38.TypedBinding.Source = bindingExtension38.Source;
		bindingExtension38.TypedBinding.UpdateSourceEventName = bindingExtension38.UpdateSourceEventName;
		bindingExtension38.TypedBinding.FallbackValue = bindingExtension38.FallbackValue;
		bindingExtension38.TypedBinding.TargetNullValue = bindingExtension38.TargetNullValue;
		BindingBase typedBinding38 = bindingExtension38.TypedBinding;
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding38);
		staticResourceExtension18.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 6];
		array15[0] = verticalStackLayout3;
		array15[1] = verticalStackLayout4;
		array15[2] = verticalStackLayout5;
		array15[3] = scrollView;
		array15[4] = grid;
		array15[5] = mQBTailGatePageCustomization;
		object obj27;
		xamlServiceProvider15.Add(typeFromHandle15, obj27 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, mQBTailGatePageCustomization));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(147, 103)));
		object obj28 = staticResourceExtension33.ProvideValue(xamlServiceProvider15);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		settingsLongTextEntry.SetValue(SettingsVerticalItemBase.TitleProperty, "Bytes 0x64 - 0x67:");
		bindingExtension39.Mode = BindingMode.TwoWay;
		bindingExtension39.Path = "Model.Bytes64_67";
		bindingExtension39.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Bytes64_67, true);
				}
			}
			return ((string, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Bytes64_67 = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Bytes64_67")
		});
		bindingExtension39.TypedBinding.Mode = bindingExtension39.Mode;
		bindingExtension39.TypedBinding.Converter = bindingExtension39.Converter;
		bindingExtension39.TypedBinding.ConverterParameter = bindingExtension39.ConverterParameter;
		bindingExtension39.TypedBinding.StringFormat = bindingExtension39.StringFormat;
		bindingExtension39.TypedBinding.Source = bindingExtension39.Source;
		bindingExtension39.TypedBinding.UpdateSourceEventName = bindingExtension39.UpdateSourceEventName;
		bindingExtension39.TypedBinding.FallbackValue = bindingExtension39.FallbackValue;
		bindingExtension39.TypedBinding.TargetNullValue = bindingExtension39.TargetNullValue;
		BindingBase typedBinding39 = bindingExtension39.TypedBinding;
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding39);
		verticalStackLayout3.Children.Add(settingsLongTextEntry);
		settingsLongTextEntry2.SetValue(SettingsVerticalItemBase.TitleProperty, "Bytes 0x6B - 0x6C:");
		bindingExtension40.Mode = BindingMode.TwoWay;
		bindingExtension40.Path = "Model.Bytes6B_6C";
		bindingExtension40.TypedBinding = new TypedBinding<TailGateParametrizeCustomizationCoding, string>((TailGateParametrizeCustomizationCoding P_0) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					return (((MQB_6D_DatasetBuilderModel)obj29).Bytes6B_6C, true);
				}
			}
			return ((string, bool))default;
		}, (TailGateParametrizeCustomizationCoding P_0, string P_1) =>
		{
			object obj29 = P_0;
			if (obj29 != null)
			{
				obj29 = ((TailGateParametrizeCustomizationCoding)obj29).Model;
				if (obj29 != null)
				{
					((MQB_6D_DatasetBuilderModel)obj29).Bytes6B_6C = P_1;
				}
			}
		}, new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>[2]
		{
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0, "Model"),
			new Tuple<Func<TailGateParametrizeCustomizationCoding, object>, string>((TailGateParametrizeCustomizationCoding P_0) => P_0.Model, "Bytes6B_6C")
		});
		bindingExtension40.TypedBinding.Mode = bindingExtension40.Mode;
		bindingExtension40.TypedBinding.Converter = bindingExtension40.Converter;
		bindingExtension40.TypedBinding.ConverterParameter = bindingExtension40.ConverterParameter;
		bindingExtension40.TypedBinding.StringFormat = bindingExtension40.StringFormat;
		bindingExtension40.TypedBinding.Source = bindingExtension40.Source;
		bindingExtension40.TypedBinding.UpdateSourceEventName = bindingExtension40.UpdateSourceEventName;
		bindingExtension40.TypedBinding.FallbackValue = bindingExtension40.FallbackValue;
		bindingExtension40.TypedBinding.TargetNullValue = bindingExtension40.TargetNullValue;
		BindingBase typedBinding40 = bindingExtension40.TypedBinding;
		settingsLongTextEntry2.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding40);
		verticalStackLayout3.Children.Add(settingsLongTextEntry2);
		settingsButton2.SetValue(SettingsItemBase.TitleProperty, "Load from user bytes");
		settingsButton2.Tapped += mQBTailGatePageCustomization.BtnLoadFromUserBytes_Clicked;
		verticalStackLayout3.Children.Add(settingsButton2);
		verticalStackLayout4.Children.Add(verticalStackLayout3);
		settingsButton3.SetValue(SettingsItemBase.TitleProperty, "Apply");
		settingsButton3.Tapped += mQBTailGatePageCustomization.btnApply_Clicked;
		verticalStackLayout4.Children.Add(settingsButton3);
		verticalStackLayout5.Children.Add(verticalStackLayout4);
		scrollView.Content = verticalStackLayout5;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		mQBTailGatePageCustomization.SetValue(ContentPage.ContentProperty, grid);
	}
}
