using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Converters;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Coding.PagesV2;

[XamlFilePath("Coding\\PagesV2\\LongCodingPage.xaml")]
public class LongCodingPage : ContentPage, IQueryAttributable
{
	private string defaultAddress = "0600";

	private bool first_appearing = true;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryPassword;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox switchCustomAddress;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryCustomAddress;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnUpdateState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSaveNewValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Editor editorHex;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetOnOff;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetSoft;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetHard;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	internal LongCodingModel Model { get; private set; }

	public LongCodingPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 14);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 21);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		Model = new LongCodingModel(required);
		BindingContext = Model;
		switchCustomAddress.IsVisible = SharedSettings.Current.AdsProductPurchased;
		MQBAdaptationTemplate mQBAdaptationTemplate = (MQBAdaptationTemplate)Model.Coding;
		defaultAddress = mQBAdaptationTemplate.Address;
	}

	private async void btnResetOnOff_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnResetOnOff_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 33);
		await ResetECU("02");
	}

	private async void btnResetHard_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnResetHard_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 40);
		await ResetECU("01");
	}

	private async void btnResetSoft_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnResetSoft_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 46);
		await ResetECU("03");
	}

	private async Task ResetECU(string reset_value)
	{
		LifecycleLogger.LogFire("ResetECU", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 52);
		cv.IsEnabled = false;
		activityFrame.IsVisible = true;
		if (Model.Coding is MQBLongCoding mQBLongCoding)
		{
			SemaphoreSlim semaphoreSlim = new SemaphoreSlim(0, 1);
			OBDRequest oBDRequest = new OBDRequest("11" + reset_value, mQBLongCoding.RequestHeader, "ATSP6;ATSH" + mQBLongCoding.RequestHeader + ";1003", "", Repeat: false);
			oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
			{
				semaphoreSlim.Release();
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
			await semaphoreSlim.WaitAsync();
			cv.IsEnabled = true;
			activityFrame.IsVisible = false;
		}
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 81);
		if (first_appearing)
		{
			first_appearing = false;
			await UpdateState();
		}
	}

	public async Task UpdateState()
	{
		LifecycleLogger.LogFire("UpdateState", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 91);
		activityFrame.IsVisible = true;
		cv.IsEnabled = false;
		if (Model.UseCustomAddress)
		{
			int result = 0;
			if (Model.CustomAddress.Length != 4 || !int.TryParse(Model.CustomAddress, NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat, out result))
			{
				await DisplayAlert("Wrong custom address format!", "Address should be in HEX format.\nCorrect format example: 01FF", "OK");
				return;
			}
			((MQBAdaptationTemplate)Model.Coding).Address = Model.CustomAddress;
		}
		else
		{
			((MQBAdaptationTemplate)Model.Coding).Address = defaultAddress;
		}
		string password = "";
		if (await Model.Coding.UpdateCurrentState(password) == CodingRequestResult.Success)
		{
			Model.Data = new HexStringObject(Model.Coding.CurrentState);
		}
		activityFrame.IsVisible = false;
		cv.IsEnabled = true;
	}

	private async void BtnUpdateState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnUpdateState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 131);
		UpdateState();
	}

	private void Entry_Completed(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("Entry_Completed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 138);
		PlatformHelper.CommonService.HideKeyboard();
	}

	private void FullHexEditor_Completed(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("FullHexEditor_Completed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 144);
		PlatformHelper.CommonService.HideKeyboard();
		Editor editor = (Editor)sender;
		Model.Data.ApplyChanges(editor.Text);
	}

	private void FullHexEditor_Unfocused(object sender, FocusEventArgs e)
	{
		LifecycleLogger.LogFire("FullHexEditor_Unfocused", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 152);
		Editor editor = (Editor)sender;
		Model.Data.ApplyChanges(editor.Text);
		PlatformHelper.CommonService.HideKeyboard();
	}

	private void BinEntry_Unfocused(object sender, FocusEventArgs e)
	{
		LifecycleLogger.LogFire("BinEntry_Unfocused", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 160);
		Entry entry = (Entry)sender;
		((ByteObject)entry.BindingContext).Bin = entry.Text;
		PlatformHelper.CommonService.HideKeyboard();
	}

	private void BinEntry_Completed(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BinEntry_Completed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 169);
		Entry entry = (Entry)sender;
		((ByteObject)entry.BindingContext).Bin = entry.Text;
		PlatformHelper.CommonService.HideKeyboard();
	}

	private void HexEntry_Unfocused(object sender, FocusEventArgs e)
	{
		LifecycleLogger.LogFire("HexEntry_Unfocused", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 178);
		Entry entry = (Entry)sender;
		((ByteObject)entry.BindingContext).Hex = entry.Text;
		PlatformHelper.CommonService.HideKeyboard();
	}

	private void HexEntry_Completed(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("HexEntry_Completed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 188);
		Entry entry = (Entry)sender;
		((ByteObject)entry.BindingContext).Hex = entry.Text;
		PlatformHelper.CommonService.HideKeyboard();
	}

	private async void btnSaveState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSaveState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\LongCodingPage.xaml.cs", 197);
		if (Model.Coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", Translate.GetString("common_FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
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
		if (Model.UseCustomAddress)
		{
			int result = 0;
			if (Model.CustomAddress.Length != 4 || !int.TryParse(Model.CustomAddress, NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat, out result))
			{
				await DisplayAlert("Wrong custom address format!", "Address should be in HEX format.\nCorrect format example: 01FF", "OK");
				return;
			}
			((MQBAdaptationTemplate)Model.Coding).Address = Model.CustomAddress;
		}
		else
		{
			((MQBAdaptationTemplate)Model.Coding).Address = defaultAddress;
		}
		activityFrame.IsVisible = true;
		cv.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				activityFrame.Text = text;
			});
		});
		CodingRequestResult codingRequestResult = await Model.Coding.Execute(entryPassword.Value, Model.Data.Hex.Replace(" ", ""), Model.Data.Hex, progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
		}
		else
		{
			SharedSettings.Current.CodingsCounter++;
		}
		await UpdateState();
		activityFrame.IsVisible = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		cv.IsEnabled = true;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("cv")]
	[MemberNotNull("entryPassword")]
	[MemberNotNull("switchCustomAddress")]
	[MemberNotNull("entryCustomAddress")]
	[MemberNotNull("btnUpdateState")]
	[MemberNotNull("btnSaveNewValue")]
	[MemberNotNull("editorHex")]
	[MemberNotNull("btnResetOnOff")]
	[MemberNotNull("btnResetSoft")]
	[MemberNotNull("btnResetHard")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter emptyStringToFalseConverter = new EmptyStringToFalseConverter();
		EmptyStringToTrueConverter emptyStringToTrueConverter = new EmptyStringToTrueConverter();
		VagCodingPlatformToTrueConverter vagCodingPlatformToTrueConverter = new VagCodingPlatformToTrueConverter();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Span span = new Span();
		Span span2 = new Span();
		BindingExtension bindingExtension5 = new BindingExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label3 = new Label();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Span span4 = new Span();
		BindingExtension bindingExtension9 = new BindingExtension();
		Span span5 = new Span();
		FormattedString formattedString2 = new FormattedString();
		Label label4 = new Label();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label5 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		BindingExtension bindingExtension12 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry2 = new SettingsShortTextEntry();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		Label label6 = new Label();
		DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
		Editor editor = new Editor();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		DataTemplate dataTemplate = new DataTemplate();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		TranslateExtension translateExtension10 = new TranslateExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension11 = new TranslateExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		TranslateExtension translateExtension12 = new TranslateExtension();
		SettingsButton settingsButton5 = new SettingsButton();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		TranslateExtension translateExtension13 = new TranslateExtension();
		Label label7 = new Label();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		TranslateExtension translateExtension14 = new TranslateExtension();
		Label label8 = new Label();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		LongCodingPage longCodingPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(longCodingPage = this) ?? new NameScope());
		NameScope.SetNameScope(longCodingPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)longCodingPage);
		if (longCodingPage.StyleId == null)
		{
			longCodingPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		verticalStackLayout3.transientNamescope = nameScope;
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
		settingsCheckBox.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("switchCustomAddress", (object)settingsCheckBox);
		if (settingsCheckBox.StyleId == null)
		{
			settingsCheckBox.StyleId = "switchCustomAddress";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		settingsShortTextEntry2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryCustomAddress", (object)settingsShortTextEntry2);
		if (settingsShortTextEntry2.StyleId == null)
		{
			settingsShortTextEntry2.StyleId = "entryCustomAddress";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUpdateState", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnUpdateState";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSaveNewValue", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnSaveNewValue";
		}
		label6.transientNamescope = nameScope;
		editor.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("editorHex", (object)editor);
		if (editor.StyleId == null)
		{
			editor.StyleId = "editorHex";
		}
		verticalStackLayout4.transientNamescope = nameScope;
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetOnOff", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnResetOnOff";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetSoft", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnResetSoft";
		}
		settingsButton5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetHard", (object)settingsButton5);
		if (settingsButton5.StyleId == null)
		{
			settingsButton5.StyleId = "btnResetHard";
		}
		label7.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = longCodingPage;
		cv = collectionView;
		entryPassword = settingsShortTextEntry;
		switchCustomAddress = settingsCheckBox;
		entryCustomAddress = settingsShortTextEntry2;
		btnUpdateState = settingsButton;
		btnSaveNewValue = settingsButton2;
		editorHex = editor;
		btnResetOnOff = settingsButton3;
		btnResetSoft = settingsButton4;
		btnResetHard = settingsButton5;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		longCodingPage.SetBinding(Page.TitleProperty, binding);
		longCodingPage.Loaded += longCodingPage.page_Loaded;
		longCodingPage.Resources.Add("EmptyStringToFalseConverter", emptyStringToFalseConverter);
		longCodingPage.Resources.Add("EmptyStringToTrueConverter", emptyStringToTrueConverter);
		longCodingPage.Resources.Add("VagCodingPlatformToTrueConverter", vagCodingPlatformToTrueConverter);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		collectionView.SetValue(Grid.RowProperty, 0);
		bindingExtension.Path = "Data";
		bindingExtension.TypedBinding = new TypedBinding<LongCodingModel, HexStringObject>((LongCodingModel P_0) => (P_0 != null) ? (P_0.Data, true) : default((HexStringObject, bool)), (LongCodingModel P_0, HexStringObject P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Data = P_1;
			}
		}, new Tuple<Func<LongCodingModel, object>, string>[1]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Data")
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
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding);
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = label;
		array[1] = verticalStackLayout3;
		array[2] = collectionView;
		array[3] = grid;
		array[4] = longCodingPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 25)));
		object obj2 = staticResourceExtension16.ProvideValue(xamlServiceProvider);
		label.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		bindingExtension2.Path = "Coding.Name";
		bindingExtension2.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).Name, true);
				}
			}
			return ((string, bool))default;
		}, (LongCodingModel P_0, string P_1) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					((ICodingContainer)obj23).Name = P_1;
				}
			}
		}, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "Name")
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
		label.SetBinding(Label.TextProperty, typedBinding2);
		verticalStackLayout3.Children.Add(label);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label2;
		array2[1] = verticalStackLayout3;
		array2[2] = collectionView;
		array2[3] = grid;
		array2[4] = longCodingPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 28)));
		object obj4 = staticResourceExtension17.ProvideValue(xamlServiceProvider2);
		label2.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension3.Path = "Coding.Description";
		bindingExtension3.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).Description, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "Description")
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
		label2.SetBinding(Label.TextProperty, typedBinding3);
		verticalStackLayout3.Children.Add(label2);
		staticResourceExtension3.Key = "EmptyStringToFalseConverter";
		bindingExtension4.Converter = emptyStringToFalseConverter;
		bindingExtension4.Path = "Coding.InnerDescription";
		bindingExtension4.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).InnerDescription, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "InnerDescription")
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
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label3;
		array3[1] = verticalStackLayout3;
		array3[2] = collectionView;
		array3[3] = grid;
		array3[4] = longCodingPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 130)));
		object obj6 = staticResourceExtension18.ProvideValue(xamlServiceProvider3);
		label3.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension2.Text = "common_Important";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding2);
		span.SetValue(Span.TextColorProperty, Colors.Red);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		bindingExtension5.Path = "Coding.InnerDescription";
		bindingExtension5.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).InnerDescription, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "InnerDescription")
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
		label3.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout3.Children.Add(label3);
		bindingExtension6.Path = "Coding.PasswordVisible";
		bindingExtension6.TypedBinding = new TypedBinding<LongCodingModel, bool>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).PasswordVisible, true);
				}
			}
			return ((bool, bool))default;
		}, null, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "PasswordVisible")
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		staticResourceExtension5.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = verticalStackLayout;
		array4[1] = verticalStackLayout3;
		array4[2] = collectionView;
		array4[3] = grid;
		array4[4] = longCodingPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 87)));
		object obj8 = staticResourceExtension19.ProvideValue(xamlServiceProvider4);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension3.Text = "coding_Password";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding3);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "Coding.Password";
		bindingExtension7.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).Password, true);
				}
			}
			return ((string, bool))default;
		}, (LongCodingModel P_0, string P_1) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					((ICodingContainer)obj23).Password = P_1;
				}
			}
		}, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "Password")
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
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		staticResourceExtension6.Key = "EmptyStringToFalseConverter";
		bindingExtension8.Converter = emptyStringToFalseConverter;
		bindingExtension8.Path = "Coding.PasswordHint";
		bindingExtension8.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).PasswordHint, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "PasswordHint")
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
		staticResourceExtension7.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = label4;
		array5[1] = verticalStackLayout;
		array5[2] = verticalStackLayout3;
		array5[3] = collectionView;
		array5[4] = grid;
		array5[5] = longCodingPage;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(55, 130)));
		object obj10 = staticResourceExtension20.ProvideValue(xamlServiceProvider5);
		label4.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension4.Text = "coding_PasswordHint";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		span4.SetBinding(Span.TextProperty, binding4);
		formattedString2.Spans.Add(span4);
		bindingExtension9.Path = "Coding.PasswordHint";
		bindingExtension9.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).PasswordHint, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "PasswordHint")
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
		span5.SetBinding(Span.TextProperty, typedBinding9);
		formattedString2.Spans.Add(span5);
		label4.SetValue(Label.FormattedTextProperty, formattedString2);
		verticalStackLayout.Children.Add(label4);
		bindingExtension10.Mode = BindingMode.OneWay;
		staticResourceExtension8.Key = "EmptyStringToTrueConverter";
		bindingExtension10.Converter = emptyStringToTrueConverter;
		bindingExtension10.Path = "Coding.Password";
		bindingExtension10.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Coding;
				if (obj23 != null)
				{
					return (((ICodingContainer)obj23).Password, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Coding"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Coding, "Password")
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
		label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		staticResourceExtension9.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = label5;
		array6[1] = verticalStackLayout;
		array6[2] = verticalStackLayout3;
		array6[3] = collectionView;
		array6[4] = grid;
		array6[5] = longCodingPage;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 29)));
		object obj12 = staticResourceExtension21.ProvideValue(xamlServiceProvider6);
		label5.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension5.Text = "coding_PasswordNotRequired";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label5);
		verticalStackLayout3.Children.Add(verticalStackLayout);
		translateExtension6.Text = "coding_CustomAddress";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "UseCustomAddress";
		bindingExtension11.TypedBinding = new TypedBinding<LongCodingModel, bool>((LongCodingModel P_0) => (P_0 != null) ? (P_0.UseCustomAddress, true) : default((bool, bool)), (LongCodingModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseCustomAddress = P_1;
			}
		}, new Tuple<Func<LongCodingModel, object>, string>[1]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "UseCustomAddress")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding11);
		verticalStackLayout3.Children.Add(settingsCheckBox);
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "UseCustomAddress";
		bindingExtension12.TypedBinding = new TypedBinding<LongCodingModel, bool>((LongCodingModel P_0) => (P_0 != null) ? (P_0.UseCustomAddress, true) : default((bool, bool)), null, new Tuple<Func<LongCodingModel, object>, string>[1]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "UseCustomAddress")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		staticResourceExtension10.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = verticalStackLayout2;
		array7[1] = verticalStackLayout3;
		array7[2] = collectionView;
		array7[3] = grid;
		array7[4] = longCodingPage;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(72, 94)));
		object obj14 = staticResourceExtension22.ProvideValue(xamlServiceProvider7);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		settingsShortTextEntry2.SetValue(SettingsEntryItemBase.TitleProperty, "Address:");
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "CustomAddress";
		bindingExtension13.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) => (P_0 != null) ? (P_0.CustomAddress, true) : default((string, bool)), (LongCodingModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CustomAddress = P_1;
			}
		}, new Tuple<Func<LongCodingModel, object>, string>[1]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "CustomAddress")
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
		settingsShortTextEntry2.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding13);
		verticalStackLayout2.Children.Add(settingsShortTextEntry2);
		verticalStackLayout3.Children.Add(verticalStackLayout2);
		translateExtension7.Text = "common_Refresh";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding7);
		bindingExtension14.Path = "HasCurrentState";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver.Add("codingPagesV2", "clr-namespace:CarScannerMaui.Coding.PagesV2");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider8.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver, typeof(LongCodingPage).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider8);
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, binding8);
		settingsButton.Tapped += longCodingPage.BtnUpdateState_Clicked;
		verticalStackLayout3.Children.Add(settingsButton);
		translateExtension8.Text = "coding_Apply";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsButton2.Tapped += longCodingPage.btnSaveState_Clicked;
		verticalStackLayout3.Children.Add(settingsButton2);
		staticResourceExtension11.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = label6;
		array8[1] = verticalStackLayout3;
		array8[2] = collectionView;
		array8[3] = grid;
		array8[4] = longCodingPage;
		object obj15;
		xamlServiceProvider9.Add(typeFromHandle9, obj15 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 28)));
		object obj16 = staticResourceExtension23.ProvideValue(xamlServiceProvider9);
		label6.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		translateExtension9.Text = "coding_Data";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding10);
		verticalStackLayout3.Children.Add(label6);
		editor.SetValue(Editor.AutoSizeProperty, EditorAutoSizeOption.TextChanges);
		dynamicResourceExtension.Key = "EntryBackgroundColor";
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 25)));
		DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider10);
		((IDynamicResourceHandler)editor).SetDynamicResource(VisualElement.BackgroundColorProperty, dynamicResource.Key);
		editor.Completed += longCodingPage.FullHexEditor_Completed;
		editor.SetValue(InputView.IsSpellCheckEnabledProperty, false);
		editor.SetValue(Editor.IsTextPredictionEnabledProperty, false);
		editor.SetValue(InputView.KeyboardProperty, new KeyboardTypeConverter().ConvertFromInvariantString("Default"));
		bindingExtension15.Mode = BindingMode.OneWay;
		bindingExtension15.Path = "Data.Hex";
		bindingExtension15.TypedBinding = new TypedBinding<LongCodingModel, string>((LongCodingModel P_0) =>
		{
			object obj23 = P_0;
			if (obj23 != null)
			{
				obj23 = ((LongCodingModel)obj23).Data;
				if (obj23 != null)
				{
					return (((HexStringObject)obj23).Hex, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<LongCodingModel, object>, string>[2]
		{
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0, "Data"),
			new Tuple<Func<LongCodingModel, object>, string>((LongCodingModel P_0) => P_0.Data, "Hex")
		});
		bindingExtension15.TypedBinding.Mode = bindingExtension15.Mode;
		bindingExtension15.TypedBinding.Converter = bindingExtension15.Converter;
		bindingExtension15.TypedBinding.ConverterParameter = bindingExtension15.ConverterParameter;
		bindingExtension15.TypedBinding.StringFormat = bindingExtension15.StringFormat;
		bindingExtension15.TypedBinding.Source = bindingExtension15.Source;
		bindingExtension15.TypedBinding.UpdateSourceEventName = bindingExtension15.UpdateSourceEventName;
		bindingExtension15.TypedBinding.FallbackValue = bindingExtension15.FallbackValue;
		bindingExtension15.TypedBinding.TargetNullValue = bindingExtension15.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension15.TypedBinding;
		editor.SetBinding(Editor.TextProperty, typedBinding14);
		dynamicResourceExtension2.Key = "TextColor";
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(99, 25)));
		DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider11);
		((IDynamicResourceHandler)editor).SetDynamicResource(Editor.TextColorProperty, dynamicResource2.Key);
		editor.Unfocused += longCodingPage.FullHexEditor_Unfocused;
		verticalStackLayout3.Children.Add(editor);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, verticalStackLayout3);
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
		object[] array9 = new object[0 + 4];
		array9[0] = dataTemplate;
		array9[1] = collectionView;
		array9[2] = grid;
		array9[3] = longCodingPage;
		object[] parentValues = array9;
		LongCodingPage root = longCodingPage;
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
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
			TranslateExtension translateExtension15 = new TranslateExtension();
			Span span6 = new Span();
			Span span7 = new Span();
			BindingExtension bindingExtension17 = new BindingExtension();
			Span span8 = new Span();
			Span span9 = new Span();
			FormattedString formattedString3 = new FormattedString();
			Label label9 = new Label();
			Label label10 = new Label();
			BindingExtension bindingExtension18 = new BindingExtension();
			Entry entry = new Entry();
			HorizontalStackLayout horizontalStackLayout = new HorizontalStackLayout();
			Label label11 = new Label();
			BindingExtension bindingExtension19 = new BindingExtension();
			Entry entry2 = new Entry();
			HorizontalStackLayout horizontalStackLayout2 = new HorizontalStackLayout();
			Label label12 = new Label();
			Label label13 = new Label();
			Label label14 = new Label();
			Label label15 = new Label();
			Label label16 = new Label();
			Label label17 = new Label();
			Label label18 = new Label();
			Label label19 = new Label();
			BindingExtension bindingExtension20 = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			BindingExtension bindingExtension21 = new BindingExtension();
			CheckBox checkBox2 = new CheckBox();
			BindingExtension bindingExtension22 = new BindingExtension();
			CheckBox checkBox3 = new CheckBox();
			BindingExtension bindingExtension23 = new BindingExtension();
			CheckBox checkBox4 = new CheckBox();
			BindingExtension bindingExtension24 = new BindingExtension();
			CheckBox checkBox5 = new CheckBox();
			BindingExtension bindingExtension25 = new BindingExtension();
			CheckBox checkBox6 = new CheckBox();
			BindingExtension bindingExtension26 = new BindingExtension();
			CheckBox checkBox7 = new CheckBox();
			BindingExtension bindingExtension27 = new BindingExtension();
			CheckBox checkBox8 = new CheckBox();
			Grid grid2 = new Grid();
			ScrollView scrollView = new ScrollView();
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid3 = new Grid();
			VerticalStackLayout verticalStackLayout5 = new VerticalStackLayout();
			NameScope nameScope179 = new NameScope();
			NameScope.SetNameScope(verticalStackLayout5, nameScope179);
			label9.transientNamescope = nameScope179;
			formattedString3.transientNamescope = nameScope179;
			span6.transientNamescope = nameScope179;
			span7.transientNamescope = nameScope179;
			span8.transientNamescope = nameScope179;
			span9.transientNamescope = nameScope179;
			horizontalStackLayout.transientNamescope = nameScope179;
			label10.transientNamescope = nameScope179;
			entry.transientNamescope = nameScope179;
			horizontalStackLayout2.transientNamescope = nameScope179;
			label11.transientNamescope = nameScope179;
			entry2.transientNamescope = nameScope179;
			scrollView.transientNamescope = nameScope179;
			grid2.transientNamescope = nameScope179;
			label12.transientNamescope = nameScope179;
			label13.transientNamescope = nameScope179;
			label14.transientNamescope = nameScope179;
			label15.transientNamescope = nameScope179;
			label16.transientNamescope = nameScope179;
			label17.transientNamescope = nameScope179;
			label18.transientNamescope = nameScope179;
			label19.transientNamescope = nameScope179;
			checkBox.transientNamescope = nameScope179;
			checkBox2.transientNamescope = nameScope179;
			checkBox3.transientNamescope = nameScope179;
			checkBox4.transientNamescope = nameScope179;
			checkBox5.transientNamescope = nameScope179;
			checkBox6.transientNamescope = nameScope179;
			checkBox7.transientNamescope = nameScope179;
			checkBox8.transientNamescope = nameScope179;
			grid3.transientNamescope = nameScope179;
			verticalStackLayout5.SetValue(View.MarginProperty, new Thickness(10.0, 5.0));
			staticResourceExtension27.Key = "SettingsVerticalLayout";
			StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
			{
				Key = "SettingsVerticalLayout"
			};
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length;
			object[] array13 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array13, 1, length);
			array13[0] = verticalStackLayout5;
			object obj23;
			xamlServiceProvider16.Add(typeFromHandle14, obj23 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[6] { nameScope179, nameScope179, nameScope140, nameScope18, nameScope16, nameScope2 }, root));
			xamlServiceProvider16.Add(typeof(IReferenceProvider), obj23);
			xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj23);
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 56)));
			object obj24 = staticResourceExtension30.ProvideValue(xamlServiceProvider16);
			verticalStackLayout5.SetValue(VisualElement.StyleProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
			label9.SetValue(Grid.ColumnProperty, 0);
			span6.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
			translateExtension15.Text = "coding_Byte";
			BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
			span6.SetBinding(Span.TextProperty, binding17);
			formattedString3.Spans.Add(span6);
			span7.SetValue(Span.TextProperty, " ");
			formattedString3.Spans.Add(span7);
			span8.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
			bindingExtension17.Path = "ByteIdx";
			bindingExtension17.TypedBinding = new TypedBinding<ByteObject, int>((ByteObject P_0) => (P_0 != null) ? (P_0.ByteIdx, true) : default((int, bool)), (ByteObject P_0, int P_1) =>
			{
				if (P_0 != null)
				{
					P_0.ByteIdx = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "ByteIdx")
			});
			bindingExtension17.TypedBinding.Mode = bindingExtension17.Mode;
			bindingExtension17.TypedBinding.Converter = bindingExtension17.Converter;
			bindingExtension17.TypedBinding.ConverterParameter = bindingExtension17.ConverterParameter;
			bindingExtension17.TypedBinding.StringFormat = bindingExtension17.StringFormat;
			bindingExtension17.TypedBinding.Source = bindingExtension17.Source;
			bindingExtension17.TypedBinding.UpdateSourceEventName = bindingExtension17.UpdateSourceEventName;
			bindingExtension17.TypedBinding.FallbackValue = bindingExtension17.FallbackValue;
			bindingExtension17.TypedBinding.TargetNullValue = bindingExtension17.TargetNullValue;
			BindingBase typedBinding15 = bindingExtension17.TypedBinding;
			span8.SetBinding(Span.TextProperty, typedBinding15);
			formattedString3.Spans.Add(span8);
			span9.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
			span9.SetValue(Span.TextProperty, ":");
			formattedString3.Spans.Add(span9);
			label9.SetValue(Label.FormattedTextProperty, formattedString3);
			verticalStackLayout5.Children.Add(label9);
			horizontalStackLayout.SetValue(StackBase.SpacingProperty, 5.0);
			label10.SetValue(Label.TextProperty, "HEX:");
			label10.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			label10.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Center);
			horizontalStackLayout.Children.Add(label10);
			entry.SetValue(Grid.ColumnProperty, 1);
			entry.Completed += root.HexEntry_Completed;
			entry.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			entry.SetValue(InputView.IsSpellCheckEnabledProperty, false);
			entry.SetValue(Entry.IsTextPredictionEnabledProperty, false);
			bindingExtension18.Mode = BindingMode.OneWay;
			bindingExtension18.Path = "Hex";
			bindingExtension18.TypedBinding = new TypedBinding<ByteObject, string>((ByteObject P_0) => (P_0 != null) ? (P_0.Hex, true) : default((string, bool)), null, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Hex")
			});
			bindingExtension18.TypedBinding.Mode = bindingExtension18.Mode;
			bindingExtension18.TypedBinding.Converter = bindingExtension18.Converter;
			bindingExtension18.TypedBinding.ConverterParameter = bindingExtension18.ConverterParameter;
			bindingExtension18.TypedBinding.StringFormat = bindingExtension18.StringFormat;
			bindingExtension18.TypedBinding.Source = bindingExtension18.Source;
			bindingExtension18.TypedBinding.UpdateSourceEventName = bindingExtension18.UpdateSourceEventName;
			bindingExtension18.TypedBinding.FallbackValue = bindingExtension18.FallbackValue;
			bindingExtension18.TypedBinding.TargetNullValue = bindingExtension18.TargetNullValue;
			BindingBase typedBinding16 = bindingExtension18.TypedBinding;
			entry.SetBinding(Entry.TextProperty, typedBinding16);
			entry.Unfocused += root.HexEntry_Unfocused;
			entry.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			entry.SetValue(Entry.VerticalTextAlignmentProperty, TextAlignment.Center);
			horizontalStackLayout.Children.Add(entry);
			verticalStackLayout5.Children.Add(horizontalStackLayout);
			horizontalStackLayout2.SetValue(StackBase.SpacingProperty, 5.0);
			label11.SetValue(Label.TextProperty, "BIN:");
			label11.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			label11.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Center);
			horizontalStackLayout2.Children.Add(label11);
			entry2.SetValue(Grid.ColumnProperty, 1);
			entry2.Completed += root.BinEntry_Completed;
			entry2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			entry2.SetValue(InputView.IsSpellCheckEnabledProperty, false);
			entry2.SetValue(Entry.IsTextPredictionEnabledProperty, false);
			bindingExtension19.Mode = BindingMode.OneWay;
			bindingExtension19.Path = "Bin";
			bindingExtension19.TypedBinding = new TypedBinding<ByteObject, string>((ByteObject P_0) => (P_0 != null) ? (P_0.Bin, true) : default((string, bool)), null, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bin")
			});
			bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
			bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
			bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
			bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
			bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
			bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
			bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
			bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
			BindingBase typedBinding17 = bindingExtension19.TypedBinding;
			entry2.SetBinding(Entry.TextProperty, typedBinding17);
			entry2.Unfocused += root.BinEntry_Unfocused;
			entry2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			entry2.SetValue(Entry.VerticalTextAlignmentProperty, TextAlignment.Center);
			horizontalStackLayout2.Children.Add(entry2);
			verticalStackLayout5.Children.Add(horizontalStackLayout2);
			scrollView.SetValue(ScrollView.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Never);
			scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Horizontal);
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.RowSpacingProperty, 4.0);
			label12.SetValue(Grid.RowProperty, 0);
			label12.SetValue(Grid.ColumnProperty, 0);
			label12.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label12.SetValue(Label.TextProperty, "7");
			grid2.Children.Add(label12);
			label13.SetValue(Grid.RowProperty, 0);
			label13.SetValue(Grid.ColumnProperty, 1);
			label13.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label13.SetValue(Label.TextProperty, "6");
			grid2.Children.Add(label13);
			label14.SetValue(Grid.RowProperty, 0);
			label14.SetValue(Grid.ColumnProperty, 2);
			label14.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label14.SetValue(Label.TextProperty, "5");
			grid2.Children.Add(label14);
			label15.SetValue(Grid.RowProperty, 0);
			label15.SetValue(Grid.ColumnProperty, 3);
			label15.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label15.SetValue(Label.TextProperty, "4");
			grid2.Children.Add(label15);
			label16.SetValue(Grid.RowProperty, 0);
			label16.SetValue(Grid.ColumnProperty, 4);
			label16.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label16.SetValue(Label.TextProperty, "3");
			grid2.Children.Add(label16);
			label17.SetValue(Grid.RowProperty, 0);
			label17.SetValue(Grid.ColumnProperty, 5);
			label17.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label17.SetValue(Label.TextProperty, "2");
			grid2.Children.Add(label17);
			label18.SetValue(Grid.RowProperty, 0);
			label18.SetValue(Grid.ColumnProperty, 6);
			label18.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label18.SetValue(Label.TextProperty, "1");
			grid2.Children.Add(label18);
			label19.SetValue(Grid.RowProperty, 0);
			label19.SetValue(Grid.ColumnProperty, 7);
			label19.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label19.SetValue(Label.TextProperty, "0");
			grid2.Children.Add(label19);
			checkBox.SetValue(Grid.RowProperty, 1);
			checkBox.SetValue(Grid.ColumnProperty, 0);
			checkBox.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension20.Mode = BindingMode.TwoWay;
			bindingExtension20.Path = "Bit7";
			bindingExtension20.TypedBinding = new TypedBinding<ByteObject, bool>((ByteObject P_0) => (P_0 != null) ? (P_0.Bit7, true) : default((bool, bool)), (ByteObject P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Bit7 = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bit7")
			});
			bindingExtension20.TypedBinding.Mode = bindingExtension20.Mode;
			bindingExtension20.TypedBinding.Converter = bindingExtension20.Converter;
			bindingExtension20.TypedBinding.ConverterParameter = bindingExtension20.ConverterParameter;
			bindingExtension20.TypedBinding.StringFormat = bindingExtension20.StringFormat;
			bindingExtension20.TypedBinding.Source = bindingExtension20.Source;
			bindingExtension20.TypedBinding.UpdateSourceEventName = bindingExtension20.UpdateSourceEventName;
			bindingExtension20.TypedBinding.FallbackValue = bindingExtension20.FallbackValue;
			bindingExtension20.TypedBinding.TargetNullValue = bindingExtension20.TargetNullValue;
			BindingBase typedBinding18 = bindingExtension20.TypedBinding;
			checkBox.SetBinding(CheckBox.IsCheckedProperty, typedBinding18);
			grid2.Children.Add(checkBox);
			checkBox2.SetValue(Grid.RowProperty, 1);
			checkBox2.SetValue(Grid.ColumnProperty, 1);
			checkBox2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension21.Mode = BindingMode.TwoWay;
			bindingExtension21.Path = "Bit6";
			bindingExtension21.TypedBinding = new TypedBinding<ByteObject, bool>((ByteObject P_0) => (P_0 != null) ? (P_0.Bit6, true) : default((bool, bool)), (ByteObject P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Bit6 = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bit6")
			});
			bindingExtension21.TypedBinding.Mode = bindingExtension21.Mode;
			bindingExtension21.TypedBinding.Converter = bindingExtension21.Converter;
			bindingExtension21.TypedBinding.ConverterParameter = bindingExtension21.ConverterParameter;
			bindingExtension21.TypedBinding.StringFormat = bindingExtension21.StringFormat;
			bindingExtension21.TypedBinding.Source = bindingExtension21.Source;
			bindingExtension21.TypedBinding.UpdateSourceEventName = bindingExtension21.UpdateSourceEventName;
			bindingExtension21.TypedBinding.FallbackValue = bindingExtension21.FallbackValue;
			bindingExtension21.TypedBinding.TargetNullValue = bindingExtension21.TargetNullValue;
			BindingBase typedBinding19 = bindingExtension21.TypedBinding;
			checkBox2.SetBinding(CheckBox.IsCheckedProperty, typedBinding19);
			grid2.Children.Add(checkBox2);
			checkBox3.SetValue(Grid.RowProperty, 1);
			checkBox3.SetValue(Grid.ColumnProperty, 2);
			checkBox3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension22.Mode = BindingMode.TwoWay;
			bindingExtension22.Path = "Bit5";
			bindingExtension22.TypedBinding = new TypedBinding<ByteObject, bool>((ByteObject P_0) => (P_0 != null) ? (P_0.Bit5, true) : default((bool, bool)), (ByteObject P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Bit5 = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bit5")
			});
			bindingExtension22.TypedBinding.Mode = bindingExtension22.Mode;
			bindingExtension22.TypedBinding.Converter = bindingExtension22.Converter;
			bindingExtension22.TypedBinding.ConverterParameter = bindingExtension22.ConverterParameter;
			bindingExtension22.TypedBinding.StringFormat = bindingExtension22.StringFormat;
			bindingExtension22.TypedBinding.Source = bindingExtension22.Source;
			bindingExtension22.TypedBinding.UpdateSourceEventName = bindingExtension22.UpdateSourceEventName;
			bindingExtension22.TypedBinding.FallbackValue = bindingExtension22.FallbackValue;
			bindingExtension22.TypedBinding.TargetNullValue = bindingExtension22.TargetNullValue;
			BindingBase typedBinding20 = bindingExtension22.TypedBinding;
			checkBox3.SetBinding(CheckBox.IsCheckedProperty, typedBinding20);
			grid2.Children.Add(checkBox3);
			checkBox4.SetValue(Grid.RowProperty, 1);
			checkBox4.SetValue(Grid.ColumnProperty, 3);
			checkBox4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension23.Mode = BindingMode.TwoWay;
			bindingExtension23.Path = "Bit4";
			bindingExtension23.TypedBinding = new TypedBinding<ByteObject, bool>((ByteObject P_0) => (P_0 != null) ? (P_0.Bit4, true) : default((bool, bool)), (ByteObject P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Bit4 = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bit4")
			});
			bindingExtension23.TypedBinding.Mode = bindingExtension23.Mode;
			bindingExtension23.TypedBinding.Converter = bindingExtension23.Converter;
			bindingExtension23.TypedBinding.ConverterParameter = bindingExtension23.ConverterParameter;
			bindingExtension23.TypedBinding.StringFormat = bindingExtension23.StringFormat;
			bindingExtension23.TypedBinding.Source = bindingExtension23.Source;
			bindingExtension23.TypedBinding.UpdateSourceEventName = bindingExtension23.UpdateSourceEventName;
			bindingExtension23.TypedBinding.FallbackValue = bindingExtension23.FallbackValue;
			bindingExtension23.TypedBinding.TargetNullValue = bindingExtension23.TargetNullValue;
			BindingBase typedBinding21 = bindingExtension23.TypedBinding;
			checkBox4.SetBinding(CheckBox.IsCheckedProperty, typedBinding21);
			grid2.Children.Add(checkBox4);
			checkBox5.SetValue(Grid.RowProperty, 1);
			checkBox5.SetValue(Grid.ColumnProperty, 4);
			checkBox5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension24.Mode = BindingMode.TwoWay;
			bindingExtension24.Path = "Bit3";
			bindingExtension24.TypedBinding = new TypedBinding<ByteObject, bool>((ByteObject P_0) => (P_0 != null) ? (P_0.Bit3, true) : default((bool, bool)), (ByteObject P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Bit3 = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bit3")
			});
			bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
			bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
			bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
			bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
			bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
			bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
			bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
			bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
			BindingBase typedBinding22 = bindingExtension24.TypedBinding;
			checkBox5.SetBinding(CheckBox.IsCheckedProperty, typedBinding22);
			grid2.Children.Add(checkBox5);
			checkBox6.SetValue(Grid.RowProperty, 1);
			checkBox6.SetValue(Grid.ColumnProperty, 5);
			checkBox6.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension25.Mode = BindingMode.TwoWay;
			bindingExtension25.Path = "Bit2";
			bindingExtension25.TypedBinding = new TypedBinding<ByteObject, bool>((ByteObject P_0) => (P_0 != null) ? (P_0.Bit2, true) : default((bool, bool)), (ByteObject P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Bit2 = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bit2")
			});
			bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
			bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
			bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
			bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
			bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
			bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
			bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
			bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
			BindingBase typedBinding23 = bindingExtension25.TypedBinding;
			checkBox6.SetBinding(CheckBox.IsCheckedProperty, typedBinding23);
			grid2.Children.Add(checkBox6);
			checkBox7.SetValue(Grid.RowProperty, 1);
			checkBox7.SetValue(Grid.ColumnProperty, 6);
			checkBox7.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension26.Mode = BindingMode.TwoWay;
			bindingExtension26.Path = "Bit1";
			bindingExtension26.TypedBinding = new TypedBinding<ByteObject, bool>((ByteObject P_0) => (P_0 != null) ? (P_0.Bit1, true) : default((bool, bool)), (ByteObject P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Bit1 = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bit1")
			});
			bindingExtension26.TypedBinding.Mode = bindingExtension26.Mode;
			bindingExtension26.TypedBinding.Converter = bindingExtension26.Converter;
			bindingExtension26.TypedBinding.ConverterParameter = bindingExtension26.ConverterParameter;
			bindingExtension26.TypedBinding.StringFormat = bindingExtension26.StringFormat;
			bindingExtension26.TypedBinding.Source = bindingExtension26.Source;
			bindingExtension26.TypedBinding.UpdateSourceEventName = bindingExtension26.UpdateSourceEventName;
			bindingExtension26.TypedBinding.FallbackValue = bindingExtension26.FallbackValue;
			bindingExtension26.TypedBinding.TargetNullValue = bindingExtension26.TargetNullValue;
			BindingBase typedBinding24 = bindingExtension26.TypedBinding;
			checkBox7.SetBinding(CheckBox.IsCheckedProperty, typedBinding24);
			grid2.Children.Add(checkBox7);
			checkBox8.SetValue(Grid.RowProperty, 1);
			checkBox8.SetValue(Grid.ColumnProperty, 7);
			checkBox8.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension27.Mode = BindingMode.TwoWay;
			bindingExtension27.Path = "Bit0";
			bindingExtension27.TypedBinding = new TypedBinding<ByteObject, bool>((ByteObject P_0) => (P_0 != null) ? (P_0.Bit0, true) : default((bool, bool)), (ByteObject P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Bit0 = P_1;
				}
			}, new Tuple<Func<ByteObject, object>, string>[1]
			{
				new Tuple<Func<ByteObject, object>, string>((ByteObject P_0) => P_0, "Bit0")
			});
			bindingExtension27.TypedBinding.Mode = bindingExtension27.Mode;
			bindingExtension27.TypedBinding.Converter = bindingExtension27.Converter;
			bindingExtension27.TypedBinding.ConverterParameter = bindingExtension27.ConverterParameter;
			bindingExtension27.TypedBinding.StringFormat = bindingExtension27.StringFormat;
			bindingExtension27.TypedBinding.Source = bindingExtension27.Source;
			bindingExtension27.TypedBinding.UpdateSourceEventName = bindingExtension27.UpdateSourceEventName;
			bindingExtension27.TypedBinding.FallbackValue = bindingExtension27.FallbackValue;
			bindingExtension27.TypedBinding.TargetNullValue = bindingExtension27.TargetNullValue;
			BindingBase typedBinding25 = bindingExtension27.TypedBinding;
			checkBox8.SetBinding(CheckBox.IsCheckedProperty, typedBinding25);
			grid2.Children.Add(checkBox8);
			scrollView.Content = grid2;
			verticalStackLayout5.Children.Add(scrollView);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 2.0));
			staticResourceExtension28.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IProvideValueTarget);
			int length2;
			object[] array14 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array14, 3, length2);
			array14[0] = appThemeBindingExtension;
			array14[1] = grid3;
			array14[2] = verticalStackLayout5;
			object obj25;
			xamlServiceProvider17.Add(typeFromHandle15, obj25 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope179, nameScope179, nameScope179, nameScope179, nameScope140, nameScope18, nameScope16, nameScope2 }, root));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj25);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj25);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(239, 29)));
			object dark = staticResourceExtension31.ProvideValue(xamlServiceProvider17);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension29.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
			Type? typeFromHandle16 = typeof(IProvideValueTarget);
			int length3;
			object[] array15 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array15, 3, length3);
			array15[0] = appThemeBindingExtension;
			array15[1] = grid3;
			array15[2] = verticalStackLayout5;
			object obj26;
			xamlServiceProvider18.Add(typeFromHandle16, obj26 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope179, nameScope179, nameScope179, nameScope179, nameScope140, nameScope18, nameScope16, nameScope2 }, root));
			xamlServiceProvider18.Add(typeof(IReferenceProvider), obj26);
			xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj26);
			xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(239, 29)));
			object light = staticResourceExtension32.ProvideValue(xamlServiceProvider18);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
			xamlServiceProvider19.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(239, 29)));
			BindingBase binding18 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider19);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding18);
			grid3.SetValue(VisualElement.HeightRequestProperty, 2.0);
			verticalStackLayout5.Children.Add(grid3);
			return verticalStackLayout5;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		staticResourceExtension12.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 4];
		array10[0] = verticalStackLayout4;
		array10[1] = collectionView;
		array10[2] = grid;
		array10[3] = longCodingPage;
		object obj17;
		xamlServiceProvider12.Add(typeFromHandle10, obj17 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(247, 38)));
		object obj18 = staticResourceExtension24.ProvideValue(xamlServiceProvider12);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension10.Text = "coding_KeyOnOffReset";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding11);
		settingsButton3.Tapped += longCodingPage.btnResetOnOff_Clicked;
		verticalStackLayout4.Children.Add(settingsButton3);
		translateExtension11.Text = "coding_SoftReset";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsButton4.Tapped += longCodingPage.btnResetSoft_Clicked;
		verticalStackLayout4.Children.Add(settingsButton4);
		translateExtension12.Text = "coding_HardReset";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsButton5.SetBinding(SettingsItemBase.TitleProperty, binding13);
		settingsButton5.Tapped += longCodingPage.btnResetHard_Clicked;
		verticalStackLayout4.Children.Add(settingsButton5);
		label7.SetValue(BindableObject.BindingContextProperty, current);
		staticResourceExtension13.Key = "VagCodingPlatformToTrueConverter";
		bindingExtension16.Converter = vagCodingPlatformToTrueConverter;
		bindingExtension16.Path = "CodingLastPlatformSelected";
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver2.Add("codingPagesV2", "clr-namespace:CarScannerMaui.Coding.PagesV2");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider13.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver2, typeof(LongCodingPage).Assembly));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)bindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider13);
		label7.SetBinding(VisualElement.IsVisibleProperty, binding14);
		staticResourceExtension14.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = label7;
		array11[1] = verticalStackLayout4;
		array11[2] = collectionView;
		array11[3] = grid;
		array11[4] = longCodingPage;
		object obj19;
		xamlServiceProvider14.Add(typeFromHandle12, obj19 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(263, 25)));
		object obj20 = staticResourceExtension25.ProvideValue(xamlServiceProvider14);
		label7.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		translateExtension13.Text = "coding_VagOpenHoodWarning";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding15);
		verticalStackLayout4.Children.Add(label7);
		staticResourceExtension15.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 5];
		array12[0] = label8;
		array12[1] = verticalStackLayout4;
		array12[2] = collectionView;
		array12[3] = grid;
		array12[4] = longCodingPage;
		object obj21;
		xamlServiceProvider15.Add(typeFromHandle13, obj21 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, longCodingPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(265, 28)));
		object obj22 = staticResourceExtension26.ProvideValue(xamlServiceProvider15);
		label8.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		translateExtension14.Text = "coding_UseHistory";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		label8.SetBinding(Label.TextProperty, binding16);
		verticalStackLayout4.Children.Add(label8);
		collectionView.SetValue(StructuredItemsView.FooterProperty, verticalStackLayout4);
		grid.Children.Add(collectionView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		longCodingPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
