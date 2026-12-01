using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using CarScannerMaui.Coding;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2.PIDS;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\CustomCodingEditor.xaml")]
public class CustomCodingEditor : ContentPagePlus, IQueryAttributable
{
	private CustomCodingsListViewModel CodingsList;

	private MQBAdaptationOption _lastSelectedOption;

	private bool _savedForCurrentNavigation;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPagePlus me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Picker pickerGroup;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridTranslations;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView lvTranslations;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnAddTranslation;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnDelTranslation;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnGenRequestHeaderGeneric;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnGenRequestHeaderVag;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnGenRequestHeaderRenault;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnReadAddressToWriteAddress;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry tbATST;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry tbProtocol;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Picker pickerType;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout gridOptions;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView lvOptions;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnAddOption;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnDelOption;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnUpOption;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnDownOption;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridOptionTranslations;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView lvOptionTranslations;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnAddOptionTranslation;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnDelOptionTranslation;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout InputValueTypePanel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout InputFloatPanel;

	public CustomizableCodingTemplate Coding { get; private set; }

	public CustomCodingEditor()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\CustomCodingEditor.xaml.cs", 14);
		InitializeComponent();
	}

	private void SaveOnExit()
	{
		if (!_savedForCurrentNavigation && CodingsList != null)
		{
			CodingsList.Save();
			_savedForCurrentNavigation = true;
		}
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\CustomCodingEditor.xaml.cs", 34);
		SaveOnExit();
		return base.OnBackButtonPressed();
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		_savedForCurrentNavigation = false;
		base.OnNavigatedTo(args);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		SaveOnExit();
		base.OnNavigatedFrom(args);
	}

	private MQBAdaptationOption GetSelectedOption()
	{
		if (Coding?.Options == null || !(lvOptions.SelectedItem is MQBAdaptationOption mQBAdaptationOption))
		{
			return null;
		}
		if (Coding.Options.IndexOf(mQBAdaptationOption) >= 0)
		{
			return mQBAdaptationOption;
		}
		lvOptionTranslations.SelectedItem = null;
		lvOptions.SelectedItem = null;
		return null;
	}

	private void lvOptions_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		MQBAdaptationOption mQBAdaptationOption = lvOptions.SelectedItem as MQBAdaptationOption;
		if (_lastSelectedOption != mQBAdaptationOption)
		{
			_lastSelectedOption = mQBAdaptationOption;
			if (lvOptionTranslations != null)
			{
				lvOptionTranslations.SelectedItem = null;
			}
		}
	}

	private void btnAddOption_Clicked(object sender, EventArgs e)
	{
		if (Coding?.Options != null)
		{
			MQBAdaptationOption mQBAdaptationOption = new MQBAdaptationOption("New", "");
			Coding.Options.Add(mQBAdaptationOption);
			lvOptions.SelectedItem = mQBAdaptationOption;
		}
	}

	private void btnDelOption_Clicked(object sender, EventArgs e)
	{
		MQBAdaptationOption selectedOption = GetSelectedOption();
		if (selectedOption != null)
		{
			lvOptionTranslations.SelectedItem = null;
			lvOptions.SelectedItem = null;
			Coding.Options.Remove(selectedOption);
		}
	}

	private void MoveSelectedOption(int direction)
	{
		MQBAdaptationOption selectedOption = GetSelectedOption();
		if (selectedOption == null)
		{
			return;
		}
		int num = Coding.Options.IndexOf(selectedOption);
		int num2 = num + direction;
		if (num >= 0 && num2 >= 0 && num2 < Coding.Options.Count)
		{
			Coding.Options.Move(num, num2);
			if (lvOptions.SelectedItem != selectedOption)
			{
				lvOptions.SelectedItem = selectedOption;
			}
		}
	}

	private void btnUpOption_Clicked(object sender, EventArgs e)
	{
		MoveSelectedOption(-1);
	}

	private void btnDownOption_Clicked(object sender, EventArgs e)
	{
		MoveSelectedOption(1);
	}

	private void btnAddTranslation_Tapped(object sender, EventArgs e)
	{
		if (Coding?.Translations != null)
		{
			TranslationItem translationItem = new TranslationItem
			{
				Language = ((Coding.Translations.Count == 0) ? "ru" : "lang"),
				Name = Coding.NameRaw,
				ShortName = Coding.DescriptionRaw
			};
			Coding.Translations.Add(translationItem);
			lvTranslations.SelectedItem = translationItem;
		}
	}

	private void btnDelTranslation_Tapped(object sender, EventArgs e)
	{
		if (Coding?.Translations != null && lvTranslations.SelectedItem is TranslationItem item)
		{
			lvTranslations.SelectedItem = null;
			Coding.Translations.Remove(item);
		}
	}

	private void btnGenRequestHeaderGeneric_Clicked(object sender, EventArgs e)
	{
		if (Coding == null || string.IsNullOrWhiteSpace(Coding.RequestHeader))
		{
			return;
		}
		string text = Coding.RequestHeader.Trim();
		if (int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			int num;
			if (sender == btnGenRequestHeaderVag)
			{
				num = 106;
			}
			else
			{
				num = ((sender == btnGenRequestHeaderRenault) ? 32 : 8);
			}
			if (text.StartsWith("7E", StringComparison.OrdinalIgnoreCase))
			{
				num = 8;
			}
			Coding.ResponseHeader = (result + num).ToString("X3", CultureInfo.InvariantCulture);
		}
	}

	private void btnGenRequestHeaderVag_Clicked(object sender, EventArgs e)
	{
		btnGenRequestHeaderGeneric_Clicked(sender, e);
	}

	private void btnGenRequestHeaderRenault_Clicked(object sender, EventArgs e)
	{
		btnGenRequestHeaderGeneric_Clicked(sender, e);
	}

	private void btnReadAddressToWriteAddress_Clicked(object sender, EventArgs e)
	{
		if (Coding != null && !string.IsNullOrWhiteSpace(Coding.ReadModeAndAddress))
		{
			string text = Coding.ReadModeAndAddress.Trim();
			if (text.Length >= 2)
			{
				string text2 = (text.Substring(0, 2).Equals("21", StringComparison.OrdinalIgnoreCase) ? "3B" : "2E");
				Coding.WriteModeAndAddress = text2 + text.Substring(2);
			}
		}
	}

	private void btnAddOptionTranslation_Tapped(object sender, EventArgs e)
	{
		MQBAdaptationOption selectedOption = GetSelectedOption();
		if (selectedOption?.Translations != null)
		{
			TranslationItem translationItem = new TranslationItem
			{
				Language = ((selectedOption.Translations.Count == 0) ? "ru" : (selectedOption.Translations.Any((TranslationItem translationItem2) => translationItem2.Language == "de") ? "lang" : "de")),
				Name = selectedOption.TitleRaw,
				ShortName = ""
			};
			selectedOption.Translations.Add(translationItem);
			lvOptionTranslations.SelectedItem = translationItem;
		}
	}

	private void btnDelOptionTranslation_Tapped(object sender, EventArgs e)
	{
		MQBAdaptationOption selectedOption = GetSelectedOption();
		if (selectedOption?.Translations != null && lvOptionTranslations.SelectedItem is TranslationItem item)
		{
			lvOptionTranslations.SelectedItem = null;
			selectedOption.Translations.Remove(item);
		}
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		CustomCodingEditorNavigationArgs required = NavigationArgumentReader.GetRequired<CustomCodingEditorNavigationArgs>(query);
		Coding = required.Coding;
		CodingsList = required.Model;
		lvOptionTranslations.SelectedItem = null;
		lvOptions.SelectedItem = null;
		lvTranslations.SelectedItem = null;
		_lastSelectedOption = null;
		_savedForCurrentNavigation = false;
		List<string> itemsSource = (from Enum obj in Enum.GetValues(typeof(CodingGroup))
			select Translate.GetString("coding_Group_" + (CodingGroup)(object)obj/*cast due to constrained. prefix*/)).ToList();
		pickerGroup.ItemsSource = itemsSource;
		BindingContext = Coding;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("pickerGroup")]
	[MemberNotNull("gridTranslations")]
	[MemberNotNull("lvTranslations")]
	[MemberNotNull("btnAddTranslation")]
	[MemberNotNull("btnDelTranslation")]
	[MemberNotNull("btnGenRequestHeaderGeneric")]
	[MemberNotNull("btnGenRequestHeaderVag")]
	[MemberNotNull("btnGenRequestHeaderRenault")]
	[MemberNotNull("btnReadAddressToWriteAddress")]
	[MemberNotNull("tbATST")]
	[MemberNotNull("tbProtocol")]
	[MemberNotNull("pickerType")]
	[MemberNotNull("gridOptions")]
	[MemberNotNull("lvOptions")]
	[MemberNotNull("btnAddOption")]
	[MemberNotNull("btnDelOption")]
	[MemberNotNull("btnUpOption")]
	[MemberNotNull("btnDownOption")]
	[MemberNotNull("gridOptionTranslations")]
	[MemberNotNull("lvOptionTranslations")]
	[MemberNotNull("btnAddOptionTranslation")]
	[MemberNotNull("btnDelOptionTranslation")]
	[MemberNotNull("InputValueTypePanel")]
	[MemberNotNull("InputFloatPanel")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EnumToIntConverter value = new EnumToIntConverter();
		CodingInputValueTypeToIntConverterForCustomCodingEditor value2 = new CodingInputValueTypeToIntConverterForCustomCodingEditor();
		EnumValueToTrueConverter value3 = new EnumValueToTrueConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		Label label = new Label();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		Picker picker = new Picker();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry2 = new SettingsLongTextEntry();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry3 = new SettingsLongTextEntry();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry4 = new SettingsLongTextEntry();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		Label label3 = new Label();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		Grid grid = new Grid();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry5 = new SettingsLongTextEntry();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry6 = new SettingsLongTextEntry();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry7 = new SettingsLongTextEntry();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry8 = new SettingsLongTextEntry();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		Grid grid2 = new Grid();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		Label label4 = new Label();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry2 = new SettingsShortTextEntry();
		Button button = new Button();
		Button button2 = new Button();
		Button button3 = new Button();
		Grid grid3 = new Grid();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry3 = new SettingsShortTextEntry();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry4 = new SettingsShortTextEntry();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		BindingExtension bindingExtension17 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry9 = new SettingsLongTextEntry();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry10 = new SettingsLongTextEntry();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry11 = new SettingsLongTextEntry();
		Button button4 = new Button();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry12 = new SettingsLongTextEntry();
		Grid grid4 = new Grid();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry5 = new SettingsShortTextEntry();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry6 = new SettingsShortTextEntry();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry7 = new SettingsShortTextEntry();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry13 = new SettingsLongTextEntry();
		BindingExtension bindingExtension26 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry14 = new SettingsLongTextEntry();
		BindingExtension bindingExtension27 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry15 = new SettingsLongTextEntry();
		BindingExtension bindingExtension28 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		Label label5 = new Label();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		string item = "Options";
		string item2 = "Input";
		string item3 = "IEEE-754 Float";
		string item4 = "HEX";
		string item5 = "ASCII text";
		Picker picker2 = new Picker();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		DataTemplate dataTemplate2 = new DataTemplate();
		CollectionView collectionView2 = new CollectionView();
		Button button5 = new Button();
		Button button6 = new Button();
		Grid grid5 = new Grid();
		Button button7 = new Button();
		Button button8 = new Button();
		Grid grid6 = new Grid();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		ReferenceExtension referenceExtension2 = new ReferenceExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry16 = new SettingsLongTextEntry();
		BindingExtension bindingExtension35 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry17 = new SettingsLongTextEntry();
		BindingExtension bindingExtension36 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry18 = new SettingsLongTextEntry();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		Label label6 = new Label();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		DataTemplate dataTemplate3 = new DataTemplate();
		CollectionView collectionView3 = new CollectionView();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		Grid grid7 = new Grid();
		VerticalStackLayout verticalStackLayout5 = new VerticalStackLayout();
		ReferenceExtension referenceExtension3 = new ReferenceExtension();
		BindingExtension bindingExtension38 = new BindingExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry19 = new SettingsLongTextEntry();
		BindingExtension bindingExtension40 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry20 = new SettingsLongTextEntry();
		BindingExtension bindingExtension41 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry21 = new SettingsLongTextEntry();
		BindingExtension bindingExtension42 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry22 = new SettingsLongTextEntry();
		VerticalStackLayout verticalStackLayout6 = new VerticalStackLayout();
		Grid grid8 = new Grid();
		VerticalStackLayout verticalStackLayout7 = new VerticalStackLayout();
		Grid grid9 = new Grid();
		VerticalStackLayout verticalStackLayout8 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		BindingExtension bindingExtension43 = new BindingExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		BindingExtension bindingExtension44 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		BindingExtension bindingExtension45 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		BindingExtension bindingExtension46 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		BindingExtension bindingExtension47 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		BindingExtension bindingExtension48 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		BindingExtension bindingExtension49 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		VerticalStackLayout verticalStackLayout9 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		BindingExtension bindingExtension50 = new BindingExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		BindingExtension bindingExtension51 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry6 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout10 = new VerticalStackLayout();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout11 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		CustomCodingEditor customCodingEditor;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(customCodingEditor = this) ?? new NameScope());
		NameScope.SetNameScope(customCodingEditor, nameScope);
		((INameScope)nameScope).RegisterName("me", (object)customCodingEditor);
		if (customCodingEditor.StyleId == null)
		{
			customCodingEditor.StyleId = "me";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout11.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		picker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerGroup", (object)picker);
		if (picker.StyleId == null)
		{
			picker.StyleId = "pickerGroup";
		}
		settingsLongTextEntry.transientNamescope = nameScope;
		settingsLongTextEntry2.transientNamescope = nameScope;
		settingsLongTextEntry3.transientNamescope = nameScope;
		settingsLongTextEntry4.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		grid2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridTranslations", (object)grid2);
		if (grid2.StyleId == null)
		{
			grid2.StyleId = "gridTranslations";
		}
		verticalStackLayout.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lvTranslations", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "lvTranslations";
		}
		grid.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAddTranslation", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnAddTranslation";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDelTranslation", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnDelTranslation";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		settingsLongTextEntry5.transientNamescope = nameScope;
		settingsLongTextEntry6.transientNamescope = nameScope;
		settingsLongTextEntry7.transientNamescope = nameScope;
		settingsLongTextEntry8.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		settingsShortTextEntry2.transientNamescope = nameScope;
		grid3.transientNamescope = nameScope;
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnGenRequestHeaderGeneric", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnGenRequestHeaderGeneric";
		}
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnGenRequestHeaderVag", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnGenRequestHeaderVag";
		}
		button3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnGenRequestHeaderRenault", (object)button3);
		if (button3.StyleId == null)
		{
			button3.StyleId = "btnGenRequestHeaderRenault";
		}
		settingsShortTextEntry3.transientNamescope = nameScope;
		settingsShortTextEntry4.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		settingsLongTextEntry9.transientNamescope = nameScope;
		settingsLongTextEntry10.transientNamescope = nameScope;
		grid4.transientNamescope = nameScope;
		settingsLongTextEntry11.transientNamescope = nameScope;
		button4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnReadAddressToWriteAddress", (object)button4);
		if (button4.StyleId == null)
		{
			button4.StyleId = "btnReadAddressToWriteAddress";
		}
		settingsLongTextEntry12.transientNamescope = nameScope;
		settingsShortTextEntry5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("tbATST", (object)settingsShortTextEntry5);
		if (settingsShortTextEntry5.StyleId == null)
		{
			settingsShortTextEntry5.StyleId = "tbATST";
		}
		settingsShortTextEntry6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("tbProtocol", (object)settingsShortTextEntry6);
		if (settingsShortTextEntry6.StyleId == null)
		{
			settingsShortTextEntry6.StyleId = "tbProtocol";
		}
		settingsShortTextEntry7.transientNamescope = nameScope;
		settingsLongTextEntry13.transientNamescope = nameScope;
		settingsLongTextEntry14.transientNamescope = nameScope;
		settingsLongTextEntry15.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		picker2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerType", (object)picker2);
		if (picker2.StyleId == null)
		{
			picker2.StyleId = "pickerType";
		}
		verticalStackLayout8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridOptions", (object)verticalStackLayout8);
		if (verticalStackLayout8.StyleId == null)
		{
			verticalStackLayout8.StyleId = "gridOptions";
		}
		settingsNumericEntry.transientNamescope = nameScope;
		grid9.transientNamescope = nameScope;
		verticalStackLayout4.transientNamescope = nameScope;
		collectionView2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lvOptions", (object)collectionView2);
		if (collectionView2.StyleId == null)
		{
			collectionView2.StyleId = "lvOptions";
		}
		grid5.transientNamescope = nameScope;
		button5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAddOption", (object)button5);
		if (button5.StyleId == null)
		{
			button5.StyleId = "btnAddOption";
		}
		button6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDelOption", (object)button6);
		if (button6.StyleId == null)
		{
			button6.StyleId = "btnDelOption";
		}
		grid6.transientNamescope = nameScope;
		button7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUpOption", (object)button7);
		if (button7.StyleId == null)
		{
			button7.StyleId = "btnUpOption";
		}
		button8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDownOption", (object)button8);
		if (button8.StyleId == null)
		{
			button8.StyleId = "btnDownOption";
		}
		verticalStackLayout7.transientNamescope = nameScope;
		settingsLongTextEntry16.transientNamescope = nameScope;
		settingsLongTextEntry17.transientNamescope = nameScope;
		settingsLongTextEntry18.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		grid8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridOptionTranslations", (object)grid8);
		if (grid8.StyleId == null)
		{
			grid8.StyleId = "gridOptionTranslations";
		}
		verticalStackLayout5.transientNamescope = nameScope;
		collectionView3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lvOptionTranslations", (object)collectionView3);
		if (collectionView3.StyleId == null)
		{
			collectionView3.StyleId = "lvOptionTranslations";
		}
		grid7.transientNamescope = nameScope;
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAddOptionTranslation", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnAddOptionTranslation";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDelOptionTranslation", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnDelOptionTranslation";
		}
		verticalStackLayout6.transientNamescope = nameScope;
		settingsLongTextEntry19.transientNamescope = nameScope;
		settingsLongTextEntry20.transientNamescope = nameScope;
		settingsLongTextEntry21.transientNamescope = nameScope;
		settingsLongTextEntry22.transientNamescope = nameScope;
		verticalStackLayout9.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("InputValueTypePanel", (object)verticalStackLayout9);
		if (verticalStackLayout9.StyleId == null)
		{
			verticalStackLayout9.StyleId = "InputValueTypePanel";
		}
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		verticalStackLayout10.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("InputFloatPanel", (object)verticalStackLayout10);
		if (verticalStackLayout10.StyleId == null)
		{
			verticalStackLayout10.StyleId = "InputFloatPanel";
		}
		settingsNumericEntry6.transientNamescope = nameScope;
		boxView.transientNamescope = nameScope;
		me = customCodingEditor;
		pickerGroup = picker;
		gridTranslations = grid2;
		lvTranslations = collectionView;
		btnAddTranslation = settingsButton;
		btnDelTranslation = settingsButton2;
		btnGenRequestHeaderGeneric = button;
		btnGenRequestHeaderVag = button2;
		btnGenRequestHeaderRenault = button3;
		btnReadAddressToWriteAddress = button4;
		tbATST = settingsShortTextEntry5;
		tbProtocol = settingsShortTextEntry6;
		pickerType = picker2;
		gridOptions = verticalStackLayout8;
		lvOptions = collectionView2;
		btnAddOption = button5;
		btnDelOption = button6;
		btnUpOption = button7;
		btnDownOption = button8;
		gridOptionTranslations = grid8;
		lvOptionTranslations = collectionView3;
		btnAddOptionTranslation = settingsButton3;
		btnDelOptionTranslation = settingsButton4;
		InputValueTypePanel = verticalStackLayout9;
		InputFloatPanel = verticalStackLayout10;
		translateExtension.Text = "settingsCustomCodingEditor_Title";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		customCodingEditor.SetBinding(Page.TitleProperty, binding);
		customCodingEditor.Resources.Add("EnumToIntConverter", value);
		customCodingEditor.Resources.Add("CodingInputValueTypeToIntConverterForCustomCodingEditor", value2);
		customCodingEditor.Resources.Add("EnumValueToTrueConverter", value3);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = verticalStackLayout11;
		array[1] = scrollView;
		array[2] = customCodingEditor;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 30)));
		object obj2 = staticResourceExtension28.ProvideValue(xamlServiceProvider);
		verticalStackLayout11.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = label;
		array2[1] = verticalStackLayout11;
		array2[2] = scrollView;
		array2[3] = customCodingEditor;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 20)));
		object obj4 = staticResourceExtension29.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		label.SetValue(Label.TextProperty, "1. Description:");
		verticalStackLayout11.Children.Add(label);
		label2.SetValue(Label.TextProperty, "Group:");
		verticalStackLayout11.Children.Add(label2);
		bindingExtension.Mode = BindingMode.TwoWay;
		staticResourceExtension3.Key = "EnumToIntConverter";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "EnumToIntConverter"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = bindingExtension;
		array3[1] = picker;
		array3[2] = verticalStackLayout11;
		array3[3] = scrollView;
		array3[4] = customCodingEditor;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(35, 42)));
		object converter = staticResourceExtension30.ProvideValue(xamlServiceProvider3);
		bindingExtension.Converter = (IValueConverter)converter;
		bindingExtension.Path = "Group";
		bindingExtension.TypedBinding = new TypedBinding<CustomizableCodingTemplate, CodingGroup>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Group, true) : default((CodingGroup, bool)), (CustomizableCodingTemplate P_0, CodingGroup P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Group = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Group")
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
		picker.SetBinding(Picker.SelectedIndexProperty, typedBinding);
		verticalStackLayout11.Children.Add(picker);
		settingsLongTextEntry.SetValue(SettingsVerticalItemBase.TitleProperty, "Name:");
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "NameRaw";
		bindingExtension2.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.NameRaw, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.NameRaw = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "NameRaw")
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
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding2);
		verticalStackLayout11.Children.Add(settingsLongTextEntry);
		settingsLongTextEntry2.SetValue(SettingsVerticalItemBase.TitleProperty, "Description:");
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "DescriptionRaw";
		bindingExtension3.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.DescriptionRaw, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DescriptionRaw = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "DescriptionRaw")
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
		settingsLongTextEntry2.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding3);
		verticalStackLayout11.Children.Add(settingsLongTextEntry2);
		settingsLongTextEntry3.SetValue(SettingsVerticalItemBase.TitleProperty, "Inner description:");
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "InnerDescriptionRaw";
		bindingExtension4.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.InnerDescriptionRaw, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InnerDescriptionRaw = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "InnerDescriptionRaw")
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
		settingsLongTextEntry3.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding4);
		verticalStackLayout11.Children.Add(settingsLongTextEntry3);
		settingsLongTextEntry4.SetValue(SettingsVerticalItemBase.TitleProperty, "Comment:");
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "Comment";
		bindingExtension5.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Comment, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Comment = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Comment")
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
		settingsLongTextEntry4.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding5);
		verticalStackLayout11.Children.Add(settingsLongTextEntry4);
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = label3;
		array4[1] = verticalStackLayout11;
		array4[2] = scrollView;
		array4[3] = customCodingEditor;
		object obj6;
		xamlServiceProvider4.Add(typeFromHandle4, obj6 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 20)));
		object obj7 = staticResourceExtension31.ProvideValue(xamlServiceProvider4);
		label3.SetValue(VisualElement.StyleProperty, (obj7 == null || !typeof(BindingBase).IsAssignableFrom(obj7.GetType())) ? obj7 : obj7);
		label3.SetValue(Label.TextProperty, "1.1. Translations:");
		verticalStackLayout11.Children.Add(label3);
		grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(new GridLength(0.4, GridUnitType.Star)), new ColumnDefinition(new GridLength(0.6, GridUnitType.Star))));
		grid2.SetValue(Grid.ColumnSpacingProperty, 5.0);
		verticalStackLayout.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension5.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = verticalStackLayout;
		array5[1] = grid2;
		array5[2] = verticalStackLayout11;
		array5[3] = scrollView;
		array5[4] = customCodingEditor;
		object obj8;
		xamlServiceProvider5.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 54)));
		object obj9 = staticResourceExtension32.ProvideValue(xamlServiceProvider5);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
		collectionView.SetValue(VisualElement.HeightRequestProperty, 100.0);
		bindingExtension6.Path = "Translations";
		bindingExtension6.TypedBinding = new TypedBinding<CustomizableCodingTemplate, ObservableCollection<TranslationItem>>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Translations, true) : default((ObservableCollection<TranslationItem>, bool)), (CustomizableCodingTemplate P_0, ObservableCollection<TranslationItem> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Translations = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Translations")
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
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding6);
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.Single);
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
		NameScope _scope424 = nameScope;
		NameScope _scope425 = nameScope;
		NameScope _scope426 = nameScope;
		NameScope _scope427 = nameScope;
		NameScope _scope428 = nameScope;
		NameScope _scope429 = nameScope;
		NameScope _scope430 = nameScope;
		NameScope _scope431 = nameScope;
		NameScope _scope432 = nameScope;
		NameScope _scope433 = nameScope;
		NameScope _scope434 = nameScope;
		NameScope _scope435 = nameScope;
		NameScope _scope436 = nameScope;
		NameScope _scope437 = nameScope;
		NameScope _scope438 = nameScope;
		NameScope _scope439 = nameScope;
		NameScope _scope440 = nameScope;
		NameScope _scope441 = nameScope;
		NameScope _scope442 = nameScope;
		NameScope _scope443 = nameScope;
		NameScope _scope444 = nameScope;
		NameScope _scope445 = nameScope;
		NameScope _scope446 = nameScope;
		NameScope _scope447 = nameScope;
		NameScope _scope448 = nameScope;
		NameScope _scope449 = nameScope;
		NameScope _scope450 = nameScope;
		NameScope _scope451 = nameScope;
		NameScope _scope452 = nameScope;
		NameScope _scope453 = nameScope;
		NameScope _scope454 = nameScope;
		NameScope _scope455 = nameScope;
		NameScope _scope456 = nameScope;
		NameScope _scope457 = nameScope;
		NameScope _scope458 = nameScope;
		NameScope _scope459 = nameScope;
		NameScope _scope460 = nameScope;
		NameScope _scope461 = nameScope;
		NameScope _scope462 = nameScope;
		NameScope _scope463 = nameScope;
		NameScope _scope464 = nameScope;
		NameScope _scope465 = nameScope;
		NameScope _scope466 = nameScope;
		NameScope _scope467 = nameScope;
		NameScope _scope468 = nameScope;
		NameScope _scope469 = nameScope;
		NameScope _scope470 = nameScope;
		NameScope _scope471 = nameScope;
		NameScope _scope472 = nameScope;
		NameScope _scope473 = nameScope;
		NameScope _scope474 = nameScope;
		NameScope _scope475 = nameScope;
		NameScope _scope476 = nameScope;
		NameScope _scope477 = nameScope;
		NameScope _scope478 = nameScope;
		NameScope _scope479 = nameScope;
		NameScope _scope480 = nameScope;
		object[] array6 = new object[0 + 7];
		array6[0] = dataTemplate;
		array6[1] = collectionView;
		array6[2] = verticalStackLayout;
		array6[3] = grid2;
		array6[4] = verticalStackLayout11;
		array6[5] = scrollView;
		array6[6] = customCodingEditor;
		object[] parentValues = array6;
		CustomCodingEditor root = customCodingEditor;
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
			NameScope nameScope179 = _scope177;
			NameScope nameScope180 = _scope178;
			NameScope nameScope181 = _scope179;
			NameScope nameScope182 = _scope180;
			NameScope nameScope183 = _scope181;
			NameScope nameScope184 = _scope182;
			NameScope nameScope185 = _scope183;
			NameScope nameScope186 = _scope184;
			NameScope nameScope187 = _scope185;
			NameScope nameScope188 = _scope186;
			NameScope nameScope189 = _scope187;
			NameScope nameScope190 = _scope188;
			NameScope nameScope191 = _scope189;
			NameScope nameScope192 = _scope190;
			NameScope nameScope193 = _scope191;
			NameScope nameScope194 = _scope192;
			NameScope nameScope195 = _scope193;
			NameScope nameScope196 = _scope194;
			NameScope nameScope197 = _scope195;
			NameScope nameScope198 = _scope196;
			NameScope nameScope199 = _scope197;
			NameScope nameScope200 = _scope198;
			NameScope nameScope201 = _scope199;
			NameScope nameScope202 = _scope200;
			NameScope nameScope203 = _scope201;
			NameScope nameScope204 = _scope202;
			NameScope nameScope205 = _scope203;
			NameScope nameScope206 = _scope204;
			NameScope nameScope207 = _scope205;
			NameScope nameScope208 = _scope206;
			NameScope nameScope209 = _scope207;
			NameScope nameScope210 = _scope208;
			NameScope nameScope211 = _scope209;
			NameScope nameScope212 = _scope210;
			NameScope nameScope213 = _scope211;
			NameScope nameScope214 = _scope212;
			NameScope nameScope215 = _scope213;
			NameScope nameScope216 = _scope214;
			NameScope nameScope217 = _scope215;
			NameScope nameScope218 = _scope216;
			NameScope nameScope219 = _scope217;
			NameScope nameScope220 = _scope218;
			NameScope nameScope221 = _scope219;
			NameScope nameScope222 = _scope220;
			NameScope nameScope223 = _scope221;
			NameScope nameScope224 = _scope222;
			NameScope nameScope225 = _scope223;
			NameScope nameScope226 = _scope224;
			NameScope nameScope227 = _scope225;
			NameScope nameScope228 = _scope226;
			NameScope nameScope229 = _scope227;
			NameScope nameScope230 = _scope228;
			NameScope nameScope231 = _scope229;
			NameScope nameScope232 = _scope230;
			NameScope nameScope233 = _scope231;
			NameScope nameScope234 = _scope232;
			NameScope nameScope235 = _scope233;
			NameScope nameScope236 = _scope234;
			NameScope nameScope237 = _scope235;
			NameScope nameScope238 = _scope236;
			NameScope nameScope239 = _scope237;
			NameScope nameScope240 = _scope238;
			NameScope nameScope241 = _scope239;
			NameScope nameScope242 = _scope240;
			NameScope nameScope243 = _scope241;
			NameScope nameScope244 = _scope242;
			NameScope nameScope245 = _scope243;
			NameScope nameScope246 = _scope244;
			NameScope nameScope247 = _scope245;
			NameScope nameScope248 = _scope246;
			NameScope nameScope249 = _scope247;
			NameScope nameScope250 = _scope248;
			NameScope nameScope251 = _scope249;
			NameScope nameScope252 = _scope250;
			NameScope nameScope253 = _scope251;
			NameScope nameScope254 = _scope252;
			NameScope nameScope255 = _scope253;
			NameScope nameScope256 = _scope254;
			NameScope nameScope257 = _scope255;
			NameScope nameScope258 = _scope256;
			NameScope nameScope259 = _scope257;
			NameScope nameScope260 = _scope258;
			NameScope nameScope261 = _scope259;
			NameScope nameScope262 = _scope260;
			NameScope nameScope263 = _scope261;
			NameScope nameScope264 = _scope262;
			NameScope nameScope265 = _scope263;
			NameScope nameScope266 = _scope264;
			NameScope nameScope267 = _scope265;
			NameScope nameScope268 = _scope266;
			NameScope nameScope269 = _scope267;
			NameScope nameScope270 = _scope268;
			NameScope nameScope271 = _scope269;
			NameScope nameScope272 = _scope270;
			NameScope nameScope273 = _scope271;
			NameScope nameScope274 = _scope272;
			NameScope nameScope275 = _scope273;
			NameScope nameScope276 = _scope274;
			NameScope nameScope277 = _scope275;
			NameScope nameScope278 = _scope276;
			NameScope nameScope279 = _scope277;
			NameScope nameScope280 = _scope278;
			NameScope nameScope281 = _scope279;
			NameScope nameScope282 = _scope280;
			NameScope nameScope283 = _scope281;
			NameScope nameScope284 = _scope282;
			NameScope nameScope285 = _scope283;
			NameScope nameScope286 = _scope284;
			NameScope nameScope287 = _scope285;
			NameScope nameScope288 = _scope286;
			NameScope nameScope289 = _scope287;
			NameScope nameScope290 = _scope288;
			NameScope nameScope291 = _scope289;
			NameScope nameScope292 = _scope290;
			NameScope nameScope293 = _scope291;
			NameScope nameScope294 = _scope292;
			NameScope nameScope295 = _scope293;
			NameScope nameScope296 = _scope294;
			NameScope nameScope297 = _scope295;
			NameScope nameScope298 = _scope296;
			NameScope nameScope299 = _scope297;
			NameScope nameScope300 = _scope298;
			NameScope nameScope301 = _scope299;
			NameScope nameScope302 = _scope300;
			NameScope nameScope303 = _scope301;
			NameScope nameScope304 = _scope302;
			NameScope nameScope305 = _scope303;
			NameScope nameScope306 = _scope304;
			NameScope nameScope307 = _scope305;
			NameScope nameScope308 = _scope306;
			NameScope nameScope309 = _scope307;
			NameScope nameScope310 = _scope308;
			NameScope nameScope311 = _scope309;
			NameScope nameScope312 = _scope310;
			NameScope nameScope313 = _scope311;
			NameScope nameScope314 = _scope312;
			NameScope nameScope315 = _scope313;
			NameScope nameScope316 = _scope314;
			NameScope nameScope317 = _scope315;
			NameScope nameScope318 = _scope316;
			NameScope nameScope319 = _scope317;
			NameScope nameScope320 = _scope318;
			NameScope nameScope321 = _scope319;
			NameScope nameScope322 = _scope320;
			NameScope nameScope323 = _scope321;
			NameScope nameScope324 = _scope322;
			NameScope nameScope325 = _scope323;
			NameScope nameScope326 = _scope324;
			NameScope nameScope327 = _scope325;
			NameScope nameScope328 = _scope326;
			NameScope nameScope329 = _scope327;
			NameScope nameScope330 = _scope328;
			NameScope nameScope331 = _scope329;
			NameScope nameScope332 = _scope330;
			NameScope nameScope333 = _scope331;
			NameScope nameScope334 = _scope332;
			NameScope nameScope335 = _scope333;
			NameScope nameScope336 = _scope334;
			NameScope nameScope337 = _scope335;
			NameScope nameScope338 = _scope336;
			NameScope nameScope339 = _scope337;
			NameScope nameScope340 = _scope338;
			NameScope nameScope341 = _scope339;
			NameScope nameScope342 = _scope340;
			NameScope nameScope343 = _scope341;
			NameScope nameScope344 = _scope342;
			NameScope nameScope345 = _scope343;
			NameScope nameScope346 = _scope344;
			NameScope nameScope347 = _scope345;
			NameScope nameScope348 = _scope346;
			NameScope nameScope349 = _scope347;
			NameScope nameScope350 = _scope348;
			NameScope nameScope351 = _scope349;
			NameScope nameScope352 = _scope350;
			NameScope nameScope353 = _scope351;
			NameScope nameScope354 = _scope352;
			NameScope nameScope355 = _scope353;
			NameScope nameScope356 = _scope354;
			NameScope nameScope357 = _scope355;
			NameScope nameScope358 = _scope356;
			NameScope nameScope359 = _scope357;
			NameScope nameScope360 = _scope358;
			NameScope nameScope361 = _scope359;
			NameScope nameScope362 = _scope360;
			NameScope nameScope363 = _scope361;
			NameScope nameScope364 = _scope362;
			NameScope nameScope365 = _scope363;
			NameScope nameScope366 = _scope364;
			NameScope nameScope367 = _scope365;
			NameScope nameScope368 = _scope366;
			NameScope nameScope369 = _scope367;
			NameScope nameScope370 = _scope368;
			NameScope nameScope371 = _scope369;
			NameScope nameScope372 = _scope370;
			NameScope nameScope373 = _scope371;
			NameScope nameScope374 = _scope372;
			NameScope nameScope375 = _scope373;
			NameScope nameScope376 = _scope374;
			NameScope nameScope377 = _scope375;
			NameScope nameScope378 = _scope376;
			NameScope nameScope379 = _scope377;
			NameScope nameScope380 = _scope378;
			NameScope nameScope381 = _scope379;
			NameScope nameScope382 = _scope380;
			NameScope nameScope383 = _scope381;
			NameScope nameScope384 = _scope382;
			NameScope nameScope385 = _scope383;
			NameScope nameScope386 = _scope384;
			NameScope nameScope387 = _scope385;
			NameScope nameScope388 = _scope386;
			NameScope nameScope389 = _scope387;
			NameScope nameScope390 = _scope388;
			NameScope nameScope391 = _scope389;
			NameScope nameScope392 = _scope390;
			NameScope nameScope393 = _scope391;
			NameScope nameScope394 = _scope392;
			NameScope nameScope395 = _scope393;
			NameScope nameScope396 = _scope394;
			NameScope nameScope397 = _scope395;
			NameScope nameScope398 = _scope396;
			NameScope nameScope399 = _scope397;
			NameScope nameScope400 = _scope398;
			NameScope nameScope401 = _scope399;
			NameScope nameScope402 = _scope400;
			NameScope nameScope403 = _scope401;
			NameScope nameScope404 = _scope402;
			NameScope nameScope405 = _scope403;
			NameScope nameScope406 = _scope404;
			NameScope nameScope407 = _scope405;
			NameScope nameScope408 = _scope406;
			NameScope nameScope409 = _scope407;
			NameScope nameScope410 = _scope408;
			NameScope nameScope411 = _scope409;
			NameScope nameScope412 = _scope410;
			NameScope nameScope413 = _scope411;
			NameScope nameScope414 = _scope412;
			NameScope nameScope415 = _scope413;
			NameScope nameScope416 = _scope414;
			NameScope nameScope417 = _scope415;
			NameScope nameScope418 = _scope416;
			NameScope nameScope419 = _scope417;
			NameScope nameScope420 = _scope418;
			NameScope nameScope421 = _scope419;
			NameScope nameScope422 = _scope420;
			NameScope nameScope423 = _scope421;
			NameScope nameScope424 = _scope422;
			NameScope nameScope425 = _scope423;
			NameScope nameScope426 = _scope424;
			NameScope nameScope427 = _scope425;
			NameScope nameScope428 = _scope426;
			NameScope nameScope429 = _scope427;
			NameScope nameScope430 = _scope428;
			NameScope nameScope431 = _scope429;
			NameScope nameScope432 = _scope430;
			NameScope nameScope433 = _scope431;
			NameScope nameScope434 = _scope432;
			NameScope nameScope435 = _scope433;
			NameScope nameScope436 = _scope434;
			NameScope nameScope437 = _scope435;
			NameScope nameScope438 = _scope436;
			NameScope nameScope439 = _scope437;
			NameScope nameScope440 = _scope438;
			NameScope nameScope441 = _scope439;
			NameScope nameScope442 = _scope440;
			NameScope nameScope443 = _scope441;
			NameScope nameScope444 = _scope442;
			NameScope nameScope445 = _scope443;
			NameScope nameScope446 = _scope444;
			NameScope nameScope447 = _scope445;
			NameScope nameScope448 = _scope446;
			NameScope nameScope449 = _scope447;
			NameScope nameScope450 = _scope448;
			NameScope nameScope451 = _scope449;
			NameScope nameScope452 = _scope450;
			NameScope nameScope453 = _scope451;
			NameScope nameScope454 = _scope452;
			NameScope nameScope455 = _scope453;
			NameScope nameScope456 = _scope454;
			NameScope nameScope457 = _scope455;
			NameScope nameScope458 = _scope456;
			NameScope nameScope459 = _scope457;
			NameScope nameScope460 = _scope458;
			NameScope nameScope461 = _scope459;
			NameScope nameScope462 = _scope460;
			NameScope nameScope463 = _scope461;
			NameScope nameScope464 = _scope462;
			NameScope nameScope465 = _scope463;
			NameScope nameScope466 = _scope464;
			NameScope nameScope467 = _scope465;
			NameScope nameScope468 = _scope466;
			NameScope nameScope469 = _scope467;
			NameScope nameScope470 = _scope468;
			NameScope nameScope471 = _scope469;
			NameScope nameScope472 = _scope470;
			NameScope nameScope473 = _scope471;
			NameScope nameScope474 = _scope472;
			NameScope nameScope475 = _scope473;
			NameScope nameScope476 = _scope474;
			NameScope nameScope477 = _scope475;
			NameScope nameScope478 = _scope476;
			NameScope nameScope479 = _scope477;
			NameScope nameScope480 = _scope478;
			NameScope nameScope481 = _scope479;
			NameScope nameScope482 = _scope480;
			BindingExtension bindingExtension52 = new BindingExtension();
			Label label7 = new Label();
			NameScope value4 = new NameScope();
			NameScope.SetNameScope(label7, value4);
			label7.SetValue(View.MarginProperty, new Thickness(0.0, 2.0));
			label7.SetValue(Label.PaddingProperty, new Thickness(0.0, 2.0));
			bindingExtension52.Mode = BindingMode.OneWay;
			bindingExtension52.Path = "Language";
			bindingExtension52.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.Language, true) : default((string, bool)), null, new Tuple<Func<TranslationItem, object>, string>[1]
			{
				new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "Language")
			});
			bindingExtension52.TypedBinding.Mode = bindingExtension52.Mode;
			bindingExtension52.TypedBinding.Converter = bindingExtension52.Converter;
			bindingExtension52.TypedBinding.ConverterParameter = bindingExtension52.ConverterParameter;
			bindingExtension52.TypedBinding.StringFormat = bindingExtension52.StringFormat;
			bindingExtension52.TypedBinding.Source = bindingExtension52.Source;
			bindingExtension52.TypedBinding.UpdateSourceEventName = bindingExtension52.UpdateSourceEventName;
			bindingExtension52.TypedBinding.FallbackValue = bindingExtension52.FallbackValue;
			bindingExtension52.TypedBinding.TargetNullValue = bindingExtension52.TargetNullValue;
			BindingBase typedBinding52 = bindingExtension52.TypedBinding;
			label7.SetBinding(Label.TextProperty, typedBinding52);
			return label7;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		verticalStackLayout.Children.Add(collectionView);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "Add");
		settingsButton.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension6.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 7];
		array7[0] = settingsButton;
		array7[1] = grid;
		array7[2] = verticalStackLayout;
		array7[3] = grid2;
		array7[4] = verticalStackLayout11;
		array7[5] = scrollView;
		array7[6] = customCodingEditor;
		object obj10;
		xamlServiceProvider6.Add(typeFromHandle6, obj10 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(69, 29)));
		object obj11 = staticResourceExtension33.ProvideValue(xamlServiceProvider6);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? obj11 : obj11);
		settingsButton.Tapped += customCodingEditor.btnAddTranslation_Tapped;
		grid.Children.Add(settingsButton);
		settingsButton2.SetValue(SettingsItemBase.TitleProperty, "Del");
		settingsButton2.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension7.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 7];
		array8[0] = settingsButton2;
		array8[1] = grid;
		array8[2] = verticalStackLayout;
		array8[3] = grid2;
		array8[4] = verticalStackLayout11;
		array8[5] = scrollView;
		array8[6] = customCodingEditor;
		object obj12;
		xamlServiceProvider7.Add(typeFromHandle7, obj12 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 29)));
		object obj13 = staticResourceExtension34.ProvideValue(xamlServiceProvider7);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj13 == null || !typeof(BindingBase).IsAssignableFrom(obj13.GetType())) ? obj13 : obj13);
		settingsButton2.Tapped += customCodingEditor.btnDelTranslation_Tapped;
		grid.Children.Add(settingsButton2);
		verticalStackLayout.Children.Add(grid);
		grid2.Children.Add(verticalStackLayout);
		verticalStackLayout2.SetValue(Grid.ColumnProperty, 1);
		referenceExtension.Name = "lvTranslations";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = bindingExtension7;
		array9[1] = verticalStackLayout2;
		array9[2] = grid2;
		array9[3] = verticalStackLayout11;
		array9[4] = scrollView;
		array9[5] = customCodingEditor;
		object obj14;
		xamlServiceProvider8.Add(typeFromHandle8, obj14 = new SimpleValueTargetProvider(array9, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj14);
		object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		bindingExtension7.Source = source;
		bindingExtension7.Path = "SelectedItem";
		bindingExtension7.Mode = BindingMode.OneWay;
		bindingExtension7.TypedBinding = new TypedBinding<CollectionView, object>((CollectionView P_0) => (P_0 != null) ? (P_0.SelectedItem, true) : default((object, bool)), null, new Tuple<Func<CollectionView, object>, string>[1]
		{
			new Tuple<Func<CollectionView, object>, string>((CollectionView P_0) => P_0, "SelectedItem")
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
		verticalStackLayout2.SetBinding(BindableObject.BindingContextProperty, typedBinding7);
		staticResourceExtension8.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = verticalStackLayout2;
		array10[1] = grid2;
		array10[2] = verticalStackLayout11;
		array10[3] = scrollView;
		array10[4] = customCodingEditor;
		object obj15;
		xamlServiceProvider9.Add(typeFromHandle9, obj15 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 21)));
		object obj16 = staticResourceExtension35.ProvideValue(xamlServiceProvider9);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		settingsLongTextEntry5.SetValue(SettingsVerticalItemBase.TitleProperty, "Language:");
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "Language";
		bindingExtension8.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.Language, true) : default((string, bool)), (TranslationItem P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Language = P_1;
			}
		}, new Tuple<Func<TranslationItem, object>, string>[1]
		{
			new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "Language")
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
		settingsLongTextEntry5.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding8);
		verticalStackLayout2.Children.Add(settingsLongTextEntry5);
		settingsLongTextEntry6.SetValue(SettingsVerticalItemBase.TitleProperty, "Name:");
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "Name";
		bindingExtension9.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (TranslationItem P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Name = P_1;
			}
		}, new Tuple<Func<TranslationItem, object>, string>[1]
		{
			new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "Name")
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
		settingsLongTextEntry6.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding9);
		verticalStackLayout2.Children.Add(settingsLongTextEntry6);
		settingsLongTextEntry7.SetValue(SettingsVerticalItemBase.TitleProperty, "Short name:");
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "ShortName";
		bindingExtension10.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.ShortName, true) : default((string, bool)), (TranslationItem P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShortName = P_1;
			}
		}, new Tuple<Func<TranslationItem, object>, string>[1]
		{
			new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "ShortName")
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
		settingsLongTextEntry7.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding10);
		verticalStackLayout2.Children.Add(settingsLongTextEntry7);
		settingsLongTextEntry8.SetValue(SettingsVerticalItemBase.TitleProperty, "Inner description:");
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "AdditionalText";
		bindingExtension11.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.AdditionalText, true) : default((string, bool)), (TranslationItem P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AdditionalText = P_1;
			}
		}, new Tuple<Func<TranslationItem, object>, string>[1]
		{
			new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "AdditionalText")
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
		settingsLongTextEntry8.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding11);
		verticalStackLayout2.Children.Add(settingsLongTextEntry8);
		grid2.Children.Add(verticalStackLayout2);
		verticalStackLayout11.Children.Add(grid2);
		staticResourceExtension9.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 4];
		array11[0] = label4;
		array11[1] = verticalStackLayout11;
		array11[2] = scrollView;
		array11[3] = customCodingEditor;
		object obj17;
		xamlServiceProvider10.Add(typeFromHandle10, obj17 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(92, 20)));
		object obj18 = staticResourceExtension36.ProvideValue(xamlServiceProvider10);
		label4.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		label4.SetValue(Label.TextProperty, "2. Address and unit:");
		verticalStackLayout11.Children.Add(label4);
		settingsShortTextEntry.SetValue(SettingsEntryItemBase.TitleProperty, "Request header:");
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "RequestHeader";
		bindingExtension12.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.RequestHeader, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.RequestHeader = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "RequestHeader")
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
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding12);
		verticalStackLayout11.Children.Add(settingsShortTextEntry);
		settingsShortTextEntry2.SetValue(SettingsEntryItemBase.TitleProperty, "Response header:");
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "ResponseHeader";
		bindingExtension13.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ResponseHeader, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ResponseHeader = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ResponseHeader")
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
		verticalStackLayout11.Children.Add(settingsShortTextEntry2);
		grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid3.SetValue(Grid.ColumnSpacingProperty, 5.0);
		button.SetValue(Grid.ColumnProperty, 0);
		button.Clicked += customCodingEditor.btnGenRequestHeaderGeneric_Clicked;
		button.SetValue(Button.TextProperty, "GEN");
		grid3.Children.Add(button);
		button2.SetValue(Grid.ColumnProperty, 1);
		button2.Clicked += customCodingEditor.btnGenRequestHeaderVag_Clicked;
		button2.SetValue(Button.TextProperty, "VAG");
		grid3.Children.Add(button2);
		button3.SetValue(Grid.ColumnProperty, 2);
		button3.Clicked += customCodingEditor.btnGenRequestHeaderRenault_Clicked;
		button3.SetValue(Button.TextProperty, "REN");
		grid3.Children.Add(button3);
		verticalStackLayout11.Children.Add(grid3);
		settingsShortTextEntry3.SetValue(SettingsEntryItemBase.TitleProperty, "Extended address:");
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "ExtendedAddress";
		bindingExtension14.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ExtendedAddress, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ExtendedAddress = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ExtendedAddress")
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
		settingsShortTextEntry3.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding14);
		verticalStackLayout11.Children.Add(settingsShortTextEntry3);
		settingsShortTextEntry4.SetValue(SettingsEntryItemBase.TitleProperty, "Tester address:");
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "TesterAddress";
		bindingExtension15.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.TesterAddress, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TesterAddress = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "TesterAddress")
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
		settingsShortTextEntry4.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding15);
		verticalStackLayout11.Children.Add(settingsShortTextEntry4);
		settingsCheckBox.SetValue(SettingsItemBase.TitleProperty, "Password visible:");
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "PasswordVisible";
		bindingExtension16.TypedBinding = new TypedBinding<CustomizableCodingTemplate, bool>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.PasswordVisible, true) : default((bool, bool)), (CustomizableCodingTemplate P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PasswordVisible = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "PasswordVisible")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding16);
		verticalStackLayout11.Children.Add(settingsCheckBox);
		bindingExtension17.Mode = BindingMode.OneWay;
		bindingExtension17.Path = "PasswordVisible";
		bindingExtension17.TypedBinding = new TypedBinding<CustomizableCodingTemplate, bool>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.PasswordVisible, true) : default((bool, bool)), null, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "PasswordVisible")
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
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding17);
		staticResourceExtension10.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 4];
		array12[0] = verticalStackLayout3;
		array12[1] = verticalStackLayout11;
		array12[2] = scrollView;
		array12[3] = customCodingEditor;
		object obj19;
		xamlServiceProvider11.Add(typeFromHandle11, obj19 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(115, 85)));
		object obj20 = staticResourceExtension37.ProvideValue(xamlServiceProvider11);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		settingsLongTextEntry9.SetValue(SettingsVerticalItemBase.TitleProperty, "Password:");
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "Password";
		bindingExtension18.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Password, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Password = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Password")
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
		settingsLongTextEntry9.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding18);
		verticalStackLayout3.Children.Add(settingsLongTextEntry9);
		settingsLongTextEntry10.SetValue(SettingsVerticalItemBase.TitleProperty, "Password hint:");
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "PasswordHint";
		bindingExtension19.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.PasswordHint, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PasswordHint = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "PasswordHint")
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
		settingsLongTextEntry10.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding19);
		verticalStackLayout3.Children.Add(settingsLongTextEntry10);
		verticalStackLayout11.Children.Add(verticalStackLayout3);
		grid4.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		settingsLongTextEntry11.SetValue(SettingsVerticalItemBase.TitleProperty, "Read mode and address:");
		settingsLongTextEntry11.SetValue(Grid.ColumnProperty, 0);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "ReadModeAndAddress";
		bindingExtension20.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ReadModeAndAddress, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ReadModeAndAddress = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ReadModeAndAddress")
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
		settingsLongTextEntry11.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding20);
		grid4.Children.Add(settingsLongTextEntry11);
		button4.SetValue(Grid.ColumnProperty, 1);
		button4.Clicked += customCodingEditor.btnReadAddressToWriteAddress_Clicked;
		button4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		button4.SetValue(Button.TextProperty, ">");
		button4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid4.Children.Add(button4);
		settingsLongTextEntry12.SetValue(SettingsVerticalItemBase.TitleProperty, "Write mode and address:");
		settingsLongTextEntry12.SetValue(Grid.ColumnProperty, 2);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "WriteModeAndAddress";
		bindingExtension21.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.WriteModeAndAddress, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.WriteModeAndAddress = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "WriteModeAndAddress")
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
		settingsLongTextEntry12.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding21);
		grid4.Children.Add(settingsLongTextEntry12);
		verticalStackLayout11.Children.Add(grid4);
		settingsShortTextEntry5.SetValue(SettingsEntryItemBase.TitleProperty, "ATST (hex):");
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "ATST";
		bindingExtension22.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ATST, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ATST = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ATST")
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
		settingsShortTextEntry5.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding22);
		verticalStackLayout11.Children.Add(settingsShortTextEntry5);
		settingsShortTextEntry6.SetValue(SettingsEntryItemBase.TitleProperty, "Protocol:");
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "Protocol";
		bindingExtension23.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Protocol, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Protocol = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Protocol")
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
		settingsShortTextEntry6.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding23);
		verticalStackLayout11.Children.Add(settingsShortTextEntry6);
		settingsShortTextEntry7.SetValue(SettingsEntryItemBase.TitleProperty, "Open session command: ");
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "OpenSessionCommand";
		bindingExtension24.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.OpenSessionCommand, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.OpenSessionCommand = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "OpenSessionCommand")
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
		settingsShortTextEntry7.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding24);
		verticalStackLayout11.Children.Add(settingsShortTextEntry7);
		settingsLongTextEntry13.SetValue(SettingsVerticalItemBase.TitleProperty, "PreRead Commands:");
		bindingExtension25.Mode = BindingMode.TwoWay;
		bindingExtension25.Path = "PreReadCommands";
		bindingExtension25.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.PreReadCommands, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PreReadCommands = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "PreReadCommands")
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
		settingsLongTextEntry13.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding25);
		verticalStackLayout11.Children.Add(settingsLongTextEntry13);
		settingsLongTextEntry14.SetValue(SettingsVerticalItemBase.TitleProperty, "PreWrite Commands:");
		bindingExtension26.Mode = BindingMode.TwoWay;
		bindingExtension26.Path = "PreWriteCommands";
		bindingExtension26.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.PreWriteCommands, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PreWriteCommands = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "PreWriteCommands")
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
		settingsLongTextEntry14.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding26);
		verticalStackLayout11.Children.Add(settingsLongTextEntry14);
		settingsLongTextEntry15.SetValue(SettingsVerticalItemBase.TitleProperty, "PostWrite Commands:");
		bindingExtension27.Mode = BindingMode.TwoWay;
		bindingExtension27.Path = "PostWriteCommands";
		bindingExtension27.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.PostWriteCommands, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PostWriteCommands = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "PostWriteCommands")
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
		settingsLongTextEntry15.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding27);
		verticalStackLayout11.Children.Add(settingsLongTextEntry15);
		settingsCheckBox2.SetValue(SettingsItemBase.TitleProperty, "Make changes to initial data");
		bindingExtension28.Mode = BindingMode.TwoWay;
		bindingExtension28.Path = "MakeChangesToInitialData";
		bindingExtension28.TypedBinding = new TypedBinding<CustomizableCodingTemplate, bool>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.MakeChangesToInitialData, true) : default((bool, bool)), (CustomizableCodingTemplate P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MakeChangesToInitialData = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "MakeChangesToInitialData")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding28);
		verticalStackLayout11.Children.Add(settingsCheckBox2);
		staticResourceExtension11.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 4];
		array13[0] = label5;
		array13[1] = verticalStackLayout11;
		array13[2] = scrollView;
		array13[3] = customCodingEditor;
		object obj21;
		xamlServiceProvider12.Add(typeFromHandle12, obj21 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(153, 20)));
		object obj22 = staticResourceExtension38.ProvideValue(xamlServiceProvider12);
		label5.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		label5.SetValue(Label.TextProperty, "3. Value type:");
		verticalStackLayout11.Children.Add(label5);
		bindingExtension29.Mode = BindingMode.TwoWay;
		staticResourceExtension12.Key = "CodingInputValueTypeToIntConverterForCustomCodingEditor";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "CodingInputValueTypeToIntConverterForCustomCodingEditor"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = bindingExtension29;
		array14[1] = picker2;
		array14[2] = verticalStackLayout11;
		array14[3] = scrollView;
		array14[4] = customCodingEditor;
		object obj23;
		xamlServiceProvider13.Add(typeFromHandle13, obj23 = new SimpleValueTargetProvider(array14, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 41)));
		object converter2 = staticResourceExtension39.ProvideValue(xamlServiceProvider13);
		bindingExtension29.Converter = (IValueConverter)converter2;
		bindingExtension29.Path = "ValueType";
		bindingExtension29.TypedBinding = new TypedBinding<CustomizableCodingTemplate, AdaptationValueTypes>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ValueType, true) : default((AdaptationValueTypes, bool)), (CustomizableCodingTemplate P_0, AdaptationValueTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueType = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ValueType")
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
		picker2.SetBinding(Picker.SelectedIndexProperty, typedBinding29);
		picker2.Items.Add(item);
		picker2.Items.Add(item2);
		picker2.Items.Add(item3);
		picker2.Items.Add(item4);
		picker2.Items.Add(item5);
		verticalStackLayout11.Children.Add(picker2);
		bindingExtension30.Mode = BindingMode.OneWay;
		staticResourceExtension13.Key = "EnumValueToTrueConverter";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "EnumValueToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = bindingExtension30;
		array15[1] = verticalStackLayout8;
		array15[2] = verticalStackLayout11;
		array15[3] = scrollView;
		array15[4] = customCodingEditor;
		object obj24;
		xamlServiceProvider14.Add(typeFromHandle14, obj24 = new SimpleValueTargetProvider(array15, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(166, 17)));
		object converter3 = staticResourceExtension40.ProvideValue(xamlServiceProvider14);
		bindingExtension30.Converter = (IValueConverter)converter3;
		bindingExtension30.ConverterParameter = "0";
		bindingExtension30.Path = "ValueType";
		bindingExtension30.TypedBinding = new TypedBinding<CustomizableCodingTemplate, AdaptationValueTypes>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ValueType, true) : default((AdaptationValueTypes, bool)), null, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ValueType")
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
		verticalStackLayout8.SetBinding(VisualElement.IsVisibleProperty, typedBinding30);
		staticResourceExtension14.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 4];
		array16[0] = verticalStackLayout8;
		array16[1] = verticalStackLayout11;
		array16[2] = scrollView;
		array16[3] = customCodingEditor;
		object obj25;
		xamlServiceProvider15.Add(typeFromHandle15, obj25 = new SimpleValueTargetProvider(array16, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(167, 17)));
		object obj26 = staticResourceExtension41.ProvideValue(xamlServiceProvider15);
		verticalStackLayout8.SetValue(VisualElement.StyleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		settingsNumericEntry.SetValue(SettingsEntryItemBase.TitleProperty, "Byte number (starting from 0):");
		bindingExtension31.Mode = BindingMode.TwoWay;
		bindingExtension31.Path = "StartByteId";
		bindingExtension31.TypedBinding = new TypedBinding<CustomizableCodingTemplate, int>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.StartByteId, true) : default((int, bool)), (CustomizableCodingTemplate P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StartByteId = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "StartByteId")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding31);
		verticalStackLayout8.Children.Add(settingsNumericEntry);
		grid9.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(new GridLength(0.4, GridUnitType.Star)), new ColumnDefinition(new GridLength(0.6, GridUnitType.Star))));
		verticalStackLayout4.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension15.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 6];
		array17[0] = verticalStackLayout4;
		array17[1] = grid9;
		array17[2] = verticalStackLayout8;
		array17[3] = verticalStackLayout11;
		array17[4] = scrollView;
		array17[5] = customCodingEditor;
		object obj27;
		xamlServiceProvider16.Add(typeFromHandle16, obj27 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(170, 58)));
		object obj28 = staticResourceExtension42.ProvideValue(xamlServiceProvider16);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		collectionView2.SetValue(VisualElement.HeightRequestProperty, 180.0);
		bindingExtension32.Path = "Options";
		bindingExtension32.TypedBinding = new TypedBinding<CustomizableCodingTemplate, ObservableCollection<MQBAdaptationOption>>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Options, true) : default((ObservableCollection<MQBAdaptationOption>, bool)), (CustomizableCodingTemplate P_0, ObservableCollection<MQBAdaptationOption> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Options = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Options")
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
		collectionView2.SetBinding(ItemsView.ItemsSourceProperty, typedBinding32);
		collectionView2.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.Single);
		collectionView2.SelectionChanged += customCodingEditor.lvOptions_SelectionChanged;
		NameScope _scope481 = nameScope;
		NameScope _scope482 = nameScope;
		NameScope _scope483 = nameScope;
		NameScope _scope484 = nameScope;
		NameScope _scope485 = nameScope;
		NameScope _scope486 = nameScope;
		NameScope _scope487 = nameScope;
		NameScope _scope488 = nameScope;
		NameScope _scope489 = nameScope;
		NameScope _scope490 = nameScope;
		NameScope _scope491 = nameScope;
		NameScope _scope492 = nameScope;
		NameScope _scope493 = nameScope;
		NameScope _scope494 = nameScope;
		NameScope _scope495 = nameScope;
		NameScope _scope496 = nameScope;
		NameScope _scope497 = nameScope;
		NameScope _scope498 = nameScope;
		NameScope _scope499 = nameScope;
		NameScope _scope500 = nameScope;
		NameScope _scope501 = nameScope;
		NameScope _scope502 = nameScope;
		NameScope _scope503 = nameScope;
		NameScope _scope504 = nameScope;
		NameScope _scope505 = nameScope;
		NameScope _scope506 = nameScope;
		NameScope _scope507 = nameScope;
		NameScope _scope508 = nameScope;
		NameScope _scope509 = nameScope;
		NameScope _scope510 = nameScope;
		NameScope _scope511 = nameScope;
		NameScope _scope512 = nameScope;
		NameScope _scope513 = nameScope;
		NameScope _scope514 = nameScope;
		NameScope _scope515 = nameScope;
		NameScope _scope516 = nameScope;
		NameScope _scope517 = nameScope;
		NameScope _scope518 = nameScope;
		NameScope _scope519 = nameScope;
		NameScope _scope520 = nameScope;
		NameScope _scope521 = nameScope;
		NameScope _scope522 = nameScope;
		NameScope _scope523 = nameScope;
		NameScope _scope524 = nameScope;
		NameScope _scope525 = nameScope;
		NameScope _scope526 = nameScope;
		NameScope _scope527 = nameScope;
		NameScope _scope528 = nameScope;
		NameScope _scope529 = nameScope;
		NameScope _scope530 = nameScope;
		NameScope _scope531 = nameScope;
		NameScope _scope532 = nameScope;
		NameScope _scope533 = nameScope;
		NameScope _scope534 = nameScope;
		NameScope _scope535 = nameScope;
		NameScope _scope536 = nameScope;
		NameScope _scope537 = nameScope;
		NameScope _scope538 = nameScope;
		NameScope _scope539 = nameScope;
		NameScope _scope540 = nameScope;
		NameScope _scope541 = nameScope;
		NameScope _scope542 = nameScope;
		NameScope _scope543 = nameScope;
		NameScope _scope544 = nameScope;
		NameScope _scope545 = nameScope;
		NameScope _scope546 = nameScope;
		NameScope _scope547 = nameScope;
		NameScope _scope548 = nameScope;
		NameScope _scope549 = nameScope;
		NameScope _scope550 = nameScope;
		NameScope _scope551 = nameScope;
		NameScope _scope552 = nameScope;
		NameScope _scope553 = nameScope;
		NameScope _scope554 = nameScope;
		NameScope _scope555 = nameScope;
		NameScope _scope556 = nameScope;
		NameScope _scope557 = nameScope;
		NameScope _scope558 = nameScope;
		NameScope _scope559 = nameScope;
		NameScope _scope560 = nameScope;
		NameScope _scope561 = nameScope;
		NameScope _scope562 = nameScope;
		NameScope _scope563 = nameScope;
		NameScope _scope564 = nameScope;
		NameScope _scope565 = nameScope;
		NameScope _scope566 = nameScope;
		NameScope _scope567 = nameScope;
		NameScope _scope568 = nameScope;
		NameScope _scope569 = nameScope;
		NameScope _scope570 = nameScope;
		NameScope _scope571 = nameScope;
		NameScope _scope572 = nameScope;
		NameScope _scope573 = nameScope;
		NameScope _scope574 = nameScope;
		NameScope _scope575 = nameScope;
		NameScope _scope576 = nameScope;
		NameScope _scope577 = nameScope;
		NameScope _scope578 = nameScope;
		NameScope _scope579 = nameScope;
		NameScope _scope580 = nameScope;
		NameScope _scope581 = nameScope;
		NameScope _scope582 = nameScope;
		NameScope _scope583 = nameScope;
		NameScope _scope584 = nameScope;
		NameScope _scope585 = nameScope;
		NameScope _scope586 = nameScope;
		NameScope _scope587 = nameScope;
		NameScope _scope588 = nameScope;
		NameScope _scope589 = nameScope;
		NameScope _scope590 = nameScope;
		NameScope _scope591 = nameScope;
		NameScope _scope592 = nameScope;
		NameScope _scope593 = nameScope;
		NameScope _scope594 = nameScope;
		NameScope _scope595 = nameScope;
		NameScope _scope596 = nameScope;
		NameScope _scope597 = nameScope;
		NameScope _scope598 = nameScope;
		NameScope _scope599 = nameScope;
		NameScope _scope600 = nameScope;
		NameScope _scope601 = nameScope;
		NameScope _scope602 = nameScope;
		NameScope _scope603 = nameScope;
		NameScope _scope604 = nameScope;
		NameScope _scope605 = nameScope;
		NameScope _scope606 = nameScope;
		NameScope _scope607 = nameScope;
		NameScope _scope608 = nameScope;
		NameScope _scope609 = nameScope;
		NameScope _scope610 = nameScope;
		NameScope _scope611 = nameScope;
		NameScope _scope612 = nameScope;
		NameScope _scope613 = nameScope;
		NameScope _scope614 = nameScope;
		NameScope _scope615 = nameScope;
		NameScope _scope616 = nameScope;
		NameScope _scope617 = nameScope;
		NameScope _scope618 = nameScope;
		NameScope _scope619 = nameScope;
		NameScope _scope620 = nameScope;
		NameScope _scope621 = nameScope;
		NameScope _scope622 = nameScope;
		NameScope _scope623 = nameScope;
		NameScope _scope624 = nameScope;
		NameScope _scope625 = nameScope;
		NameScope _scope626 = nameScope;
		NameScope _scope627 = nameScope;
		NameScope _scope628 = nameScope;
		NameScope _scope629 = nameScope;
		NameScope _scope630 = nameScope;
		NameScope _scope631 = nameScope;
		NameScope _scope632 = nameScope;
		NameScope _scope633 = nameScope;
		NameScope _scope634 = nameScope;
		NameScope _scope635 = nameScope;
		NameScope _scope636 = nameScope;
		NameScope _scope637 = nameScope;
		NameScope _scope638 = nameScope;
		NameScope _scope639 = nameScope;
		NameScope _scope640 = nameScope;
		NameScope _scope641 = nameScope;
		NameScope _scope642 = nameScope;
		NameScope _scope643 = nameScope;
		NameScope _scope644 = nameScope;
		NameScope _scope645 = nameScope;
		NameScope _scope646 = nameScope;
		NameScope _scope647 = nameScope;
		NameScope _scope648 = nameScope;
		NameScope _scope649 = nameScope;
		NameScope _scope650 = nameScope;
		NameScope _scope651 = nameScope;
		NameScope _scope652 = nameScope;
		NameScope _scope653 = nameScope;
		NameScope _scope654 = nameScope;
		NameScope _scope655 = nameScope;
		NameScope _scope656 = nameScope;
		NameScope _scope657 = nameScope;
		NameScope _scope658 = nameScope;
		NameScope _scope659 = nameScope;
		NameScope _scope660 = nameScope;
		NameScope _scope661 = nameScope;
		NameScope _scope662 = nameScope;
		NameScope _scope663 = nameScope;
		NameScope _scope664 = nameScope;
		NameScope _scope665 = nameScope;
		NameScope _scope666 = nameScope;
		NameScope _scope667 = nameScope;
		NameScope _scope668 = nameScope;
		NameScope _scope669 = nameScope;
		NameScope _scope670 = nameScope;
		NameScope _scope671 = nameScope;
		NameScope _scope672 = nameScope;
		NameScope _scope673 = nameScope;
		NameScope _scope674 = nameScope;
		NameScope _scope675 = nameScope;
		NameScope _scope676 = nameScope;
		NameScope _scope677 = nameScope;
		NameScope _scope678 = nameScope;
		NameScope _scope679 = nameScope;
		NameScope _scope680 = nameScope;
		NameScope _scope681 = nameScope;
		NameScope _scope682 = nameScope;
		NameScope _scope683 = nameScope;
		NameScope _scope684 = nameScope;
		NameScope _scope685 = nameScope;
		NameScope _scope686 = nameScope;
		NameScope _scope687 = nameScope;
		NameScope _scope688 = nameScope;
		NameScope _scope689 = nameScope;
		NameScope _scope690 = nameScope;
		NameScope _scope691 = nameScope;
		NameScope _scope692 = nameScope;
		NameScope _scope693 = nameScope;
		NameScope _scope694 = nameScope;
		NameScope _scope695 = nameScope;
		NameScope _scope696 = nameScope;
		NameScope _scope697 = nameScope;
		NameScope _scope698 = nameScope;
		NameScope _scope699 = nameScope;
		NameScope _scope700 = nameScope;
		NameScope _scope701 = nameScope;
		NameScope _scope702 = nameScope;
		NameScope _scope703 = nameScope;
		NameScope _scope704 = nameScope;
		NameScope _scope705 = nameScope;
		NameScope _scope706 = nameScope;
		NameScope _scope707 = nameScope;
		NameScope _scope708 = nameScope;
		NameScope _scope709 = nameScope;
		NameScope _scope710 = nameScope;
		NameScope _scope711 = nameScope;
		NameScope _scope712 = nameScope;
		NameScope _scope713 = nameScope;
		NameScope _scope714 = nameScope;
		NameScope _scope715 = nameScope;
		NameScope _scope716 = nameScope;
		NameScope _scope717 = nameScope;
		NameScope _scope718 = nameScope;
		NameScope _scope719 = nameScope;
		NameScope _scope720 = nameScope;
		NameScope _scope721 = nameScope;
		NameScope _scope722 = nameScope;
		NameScope _scope723 = nameScope;
		NameScope _scope724 = nameScope;
		NameScope _scope725 = nameScope;
		NameScope _scope726 = nameScope;
		NameScope _scope727 = nameScope;
		NameScope _scope728 = nameScope;
		NameScope _scope729 = nameScope;
		NameScope _scope730 = nameScope;
		NameScope _scope731 = nameScope;
		NameScope _scope732 = nameScope;
		NameScope _scope733 = nameScope;
		NameScope _scope734 = nameScope;
		NameScope _scope735 = nameScope;
		NameScope _scope736 = nameScope;
		NameScope _scope737 = nameScope;
		NameScope _scope738 = nameScope;
		NameScope _scope739 = nameScope;
		NameScope _scope740 = nameScope;
		NameScope _scope741 = nameScope;
		NameScope _scope742 = nameScope;
		NameScope _scope743 = nameScope;
		NameScope _scope744 = nameScope;
		NameScope _scope745 = nameScope;
		NameScope _scope746 = nameScope;
		NameScope _scope747 = nameScope;
		NameScope _scope748 = nameScope;
		NameScope _scope749 = nameScope;
		NameScope _scope750 = nameScope;
		NameScope _scope751 = nameScope;
		NameScope _scope752 = nameScope;
		NameScope _scope753 = nameScope;
		NameScope _scope754 = nameScope;
		NameScope _scope755 = nameScope;
		NameScope _scope756 = nameScope;
		NameScope _scope757 = nameScope;
		NameScope _scope758 = nameScope;
		NameScope _scope759 = nameScope;
		NameScope _scope760 = nameScope;
		NameScope _scope761 = nameScope;
		NameScope _scope762 = nameScope;
		NameScope _scope763 = nameScope;
		NameScope _scope764 = nameScope;
		NameScope _scope765 = nameScope;
		NameScope _scope766 = nameScope;
		NameScope _scope767 = nameScope;
		NameScope _scope768 = nameScope;
		NameScope _scope769 = nameScope;
		NameScope _scope770 = nameScope;
		NameScope _scope771 = nameScope;
		NameScope _scope772 = nameScope;
		NameScope _scope773 = nameScope;
		NameScope _scope774 = nameScope;
		NameScope _scope775 = nameScope;
		NameScope _scope776 = nameScope;
		NameScope _scope777 = nameScope;
		NameScope _scope778 = nameScope;
		NameScope _scope779 = nameScope;
		NameScope _scope780 = nameScope;
		NameScope _scope781 = nameScope;
		NameScope _scope782 = nameScope;
		NameScope _scope783 = nameScope;
		NameScope _scope784 = nameScope;
		NameScope _scope785 = nameScope;
		NameScope _scope786 = nameScope;
		NameScope _scope787 = nameScope;
		NameScope _scope788 = nameScope;
		NameScope _scope789 = nameScope;
		NameScope _scope790 = nameScope;
		NameScope _scope791 = nameScope;
		NameScope _scope792 = nameScope;
		NameScope _scope793 = nameScope;
		NameScope _scope794 = nameScope;
		NameScope _scope795 = nameScope;
		NameScope _scope796 = nameScope;
		NameScope _scope797 = nameScope;
		NameScope _scope798 = nameScope;
		NameScope _scope799 = nameScope;
		NameScope _scope800 = nameScope;
		NameScope _scope801 = nameScope;
		NameScope _scope802 = nameScope;
		NameScope _scope803 = nameScope;
		NameScope _scope804 = nameScope;
		NameScope _scope805 = nameScope;
		NameScope _scope806 = nameScope;
		NameScope _scope807 = nameScope;
		NameScope _scope808 = nameScope;
		NameScope _scope809 = nameScope;
		NameScope _scope810 = nameScope;
		NameScope _scope811 = nameScope;
		NameScope _scope812 = nameScope;
		NameScope _scope813 = nameScope;
		NameScope _scope814 = nameScope;
		NameScope _scope815 = nameScope;
		NameScope _scope816 = nameScope;
		NameScope _scope817 = nameScope;
		NameScope _scope818 = nameScope;
		NameScope _scope819 = nameScope;
		NameScope _scope820 = nameScope;
		NameScope _scope821 = nameScope;
		NameScope _scope822 = nameScope;
		NameScope _scope823 = nameScope;
		NameScope _scope824 = nameScope;
		NameScope _scope825 = nameScope;
		NameScope _scope826 = nameScope;
		NameScope _scope827 = nameScope;
		NameScope _scope828 = nameScope;
		NameScope _scope829 = nameScope;
		NameScope _scope830 = nameScope;
		NameScope _scope831 = nameScope;
		NameScope _scope832 = nameScope;
		NameScope _scope833 = nameScope;
		NameScope _scope834 = nameScope;
		NameScope _scope835 = nameScope;
		NameScope _scope836 = nameScope;
		NameScope _scope837 = nameScope;
		NameScope _scope838 = nameScope;
		NameScope _scope839 = nameScope;
		NameScope _scope840 = nameScope;
		NameScope _scope841 = nameScope;
		NameScope _scope842 = nameScope;
		NameScope _scope843 = nameScope;
		NameScope _scope844 = nameScope;
		NameScope _scope845 = nameScope;
		NameScope _scope846 = nameScope;
		NameScope _scope847 = nameScope;
		NameScope _scope848 = nameScope;
		NameScope _scope849 = nameScope;
		NameScope _scope850 = nameScope;
		NameScope _scope851 = nameScope;
		NameScope _scope852 = nameScope;
		NameScope _scope853 = nameScope;
		NameScope _scope854 = nameScope;
		NameScope _scope855 = nameScope;
		NameScope _scope856 = nameScope;
		NameScope _scope857 = nameScope;
		NameScope _scope858 = nameScope;
		NameScope _scope859 = nameScope;
		NameScope _scope860 = nameScope;
		NameScope _scope861 = nameScope;
		NameScope _scope862 = nameScope;
		NameScope _scope863 = nameScope;
		NameScope _scope864 = nameScope;
		NameScope _scope865 = nameScope;
		NameScope _scope866 = nameScope;
		NameScope _scope867 = nameScope;
		NameScope _scope868 = nameScope;
		NameScope _scope869 = nameScope;
		NameScope _scope870 = nameScope;
		NameScope _scope871 = nameScope;
		NameScope _scope872 = nameScope;
		NameScope _scope873 = nameScope;
		NameScope _scope874 = nameScope;
		NameScope _scope875 = nameScope;
		NameScope _scope876 = nameScope;
		NameScope _scope877 = nameScope;
		NameScope _scope878 = nameScope;
		NameScope _scope879 = nameScope;
		NameScope _scope880 = nameScope;
		NameScope _scope881 = nameScope;
		NameScope _scope882 = nameScope;
		NameScope _scope883 = nameScope;
		NameScope _scope884 = nameScope;
		NameScope _scope885 = nameScope;
		NameScope _scope886 = nameScope;
		NameScope _scope887 = nameScope;
		NameScope _scope888 = nameScope;
		NameScope _scope889 = nameScope;
		NameScope _scope890 = nameScope;
		NameScope _scope891 = nameScope;
		NameScope _scope892 = nameScope;
		NameScope _scope893 = nameScope;
		NameScope _scope894 = nameScope;
		NameScope _scope895 = nameScope;
		NameScope _scope896 = nameScope;
		NameScope _scope897 = nameScope;
		NameScope _scope898 = nameScope;
		NameScope _scope899 = nameScope;
		NameScope _scope900 = nameScope;
		NameScope _scope901 = nameScope;
		NameScope _scope902 = nameScope;
		NameScope _scope903 = nameScope;
		NameScope _scope904 = nameScope;
		NameScope _scope905 = nameScope;
		NameScope _scope906 = nameScope;
		NameScope _scope907 = nameScope;
		NameScope _scope908 = nameScope;
		NameScope _scope909 = nameScope;
		NameScope _scope910 = nameScope;
		NameScope _scope911 = nameScope;
		NameScope _scope912 = nameScope;
		NameScope _scope913 = nameScope;
		NameScope _scope914 = nameScope;
		NameScope _scope915 = nameScope;
		NameScope _scope916 = nameScope;
		NameScope _scope917 = nameScope;
		NameScope _scope918 = nameScope;
		NameScope _scope919 = nameScope;
		NameScope _scope920 = nameScope;
		NameScope _scope921 = nameScope;
		NameScope _scope922 = nameScope;
		NameScope _scope923 = nameScope;
		NameScope _scope924 = nameScope;
		NameScope _scope925 = nameScope;
		NameScope _scope926 = nameScope;
		NameScope _scope927 = nameScope;
		NameScope _scope928 = nameScope;
		NameScope _scope929 = nameScope;
		NameScope _scope930 = nameScope;
		NameScope _scope931 = nameScope;
		NameScope _scope932 = nameScope;
		NameScope _scope933 = nameScope;
		NameScope _scope934 = nameScope;
		NameScope _scope935 = nameScope;
		NameScope _scope936 = nameScope;
		NameScope _scope937 = nameScope;
		NameScope _scope938 = nameScope;
		NameScope _scope939 = nameScope;
		NameScope _scope940 = nameScope;
		NameScope _scope941 = nameScope;
		NameScope _scope942 = nameScope;
		NameScope _scope943 = nameScope;
		NameScope _scope944 = nameScope;
		NameScope _scope945 = nameScope;
		NameScope _scope946 = nameScope;
		NameScope _scope947 = nameScope;
		NameScope _scope948 = nameScope;
		NameScope _scope949 = nameScope;
		NameScope _scope950 = nameScope;
		NameScope _scope951 = nameScope;
		NameScope _scope952 = nameScope;
		NameScope _scope953 = nameScope;
		NameScope _scope954 = nameScope;
		NameScope _scope955 = nameScope;
		NameScope _scope956 = nameScope;
		NameScope _scope957 = nameScope;
		NameScope _scope958 = nameScope;
		NameScope _scope959 = nameScope;
		NameScope _scope960 = nameScope;
		NameScope _scope961 = nameScope;
		object[] array18 = new object[0 + 8];
		array18[0] = dataTemplate2;
		array18[1] = collectionView2;
		array18[2] = verticalStackLayout4;
		array18[3] = grid9;
		array18[4] = verticalStackLayout8;
		array18[5] = verticalStackLayout11;
		array18[6] = scrollView;
		array18[7] = customCodingEditor;
		object[] parentValues2 = array18;
		CustomCodingEditor root2 = customCodingEditor;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope481;
			NameScope nameScope3 = _scope482;
			NameScope nameScope4 = _scope483;
			NameScope nameScope5 = _scope484;
			NameScope nameScope6 = _scope485;
			NameScope nameScope7 = _scope486;
			NameScope nameScope8 = _scope487;
			NameScope nameScope9 = _scope488;
			NameScope nameScope10 = _scope489;
			NameScope nameScope11 = _scope490;
			NameScope nameScope12 = _scope491;
			NameScope nameScope13 = _scope492;
			NameScope nameScope14 = _scope493;
			NameScope nameScope15 = _scope494;
			NameScope nameScope16 = _scope495;
			NameScope nameScope17 = _scope496;
			NameScope nameScope18 = _scope497;
			NameScope nameScope19 = _scope498;
			NameScope nameScope20 = _scope499;
			NameScope nameScope21 = _scope500;
			NameScope nameScope22 = _scope501;
			NameScope nameScope23 = _scope502;
			NameScope nameScope24 = _scope503;
			NameScope nameScope25 = _scope504;
			NameScope nameScope26 = _scope505;
			NameScope nameScope27 = _scope506;
			NameScope nameScope28 = _scope507;
			NameScope nameScope29 = _scope508;
			NameScope nameScope30 = _scope509;
			NameScope nameScope31 = _scope510;
			NameScope nameScope32 = _scope511;
			NameScope nameScope33 = _scope512;
			NameScope nameScope34 = _scope513;
			NameScope nameScope35 = _scope514;
			NameScope nameScope36 = _scope515;
			NameScope nameScope37 = _scope516;
			NameScope nameScope38 = _scope517;
			NameScope nameScope39 = _scope518;
			NameScope nameScope40 = _scope519;
			NameScope nameScope41 = _scope520;
			NameScope nameScope42 = _scope521;
			NameScope nameScope43 = _scope522;
			NameScope nameScope44 = _scope523;
			NameScope nameScope45 = _scope524;
			NameScope nameScope46 = _scope525;
			NameScope nameScope47 = _scope526;
			NameScope nameScope48 = _scope527;
			NameScope nameScope49 = _scope528;
			NameScope nameScope50 = _scope529;
			NameScope nameScope51 = _scope530;
			NameScope nameScope52 = _scope531;
			NameScope nameScope53 = _scope532;
			NameScope nameScope54 = _scope533;
			NameScope nameScope55 = _scope534;
			NameScope nameScope56 = _scope535;
			NameScope nameScope57 = _scope536;
			NameScope nameScope58 = _scope537;
			NameScope nameScope59 = _scope538;
			NameScope nameScope60 = _scope539;
			NameScope nameScope61 = _scope540;
			NameScope nameScope62 = _scope541;
			NameScope nameScope63 = _scope542;
			NameScope nameScope64 = _scope543;
			NameScope nameScope65 = _scope544;
			NameScope nameScope66 = _scope545;
			NameScope nameScope67 = _scope546;
			NameScope nameScope68 = _scope547;
			NameScope nameScope69 = _scope548;
			NameScope nameScope70 = _scope549;
			NameScope nameScope71 = _scope550;
			NameScope nameScope72 = _scope551;
			NameScope nameScope73 = _scope552;
			NameScope nameScope74 = _scope553;
			NameScope nameScope75 = _scope554;
			NameScope nameScope76 = _scope555;
			NameScope nameScope77 = _scope556;
			NameScope nameScope78 = _scope557;
			NameScope nameScope79 = _scope558;
			NameScope nameScope80 = _scope559;
			NameScope nameScope81 = _scope560;
			NameScope nameScope82 = _scope561;
			NameScope nameScope83 = _scope562;
			NameScope nameScope84 = _scope563;
			NameScope nameScope85 = _scope564;
			NameScope nameScope86 = _scope565;
			NameScope nameScope87 = _scope566;
			NameScope nameScope88 = _scope567;
			NameScope nameScope89 = _scope568;
			NameScope nameScope90 = _scope569;
			NameScope nameScope91 = _scope570;
			NameScope nameScope92 = _scope571;
			NameScope nameScope93 = _scope572;
			NameScope nameScope94 = _scope573;
			NameScope nameScope95 = _scope574;
			NameScope nameScope96 = _scope575;
			NameScope nameScope97 = _scope576;
			NameScope nameScope98 = _scope577;
			NameScope nameScope99 = _scope578;
			NameScope nameScope100 = _scope579;
			NameScope nameScope101 = _scope580;
			NameScope nameScope102 = _scope581;
			NameScope nameScope103 = _scope582;
			NameScope nameScope104 = _scope583;
			NameScope nameScope105 = _scope584;
			NameScope nameScope106 = _scope585;
			NameScope nameScope107 = _scope586;
			NameScope nameScope108 = _scope587;
			NameScope nameScope109 = _scope588;
			NameScope nameScope110 = _scope589;
			NameScope nameScope111 = _scope590;
			NameScope nameScope112 = _scope591;
			NameScope nameScope113 = _scope592;
			NameScope nameScope114 = _scope593;
			NameScope nameScope115 = _scope594;
			NameScope nameScope116 = _scope595;
			NameScope nameScope117 = _scope596;
			NameScope nameScope118 = _scope597;
			NameScope nameScope119 = _scope598;
			NameScope nameScope120 = _scope599;
			NameScope nameScope121 = _scope600;
			NameScope nameScope122 = _scope601;
			NameScope nameScope123 = _scope602;
			NameScope nameScope124 = _scope603;
			NameScope nameScope125 = _scope604;
			NameScope nameScope126 = _scope605;
			NameScope nameScope127 = _scope606;
			NameScope nameScope128 = _scope607;
			NameScope nameScope129 = _scope608;
			NameScope nameScope130 = _scope609;
			NameScope nameScope131 = _scope610;
			NameScope nameScope132 = _scope611;
			NameScope nameScope133 = _scope612;
			NameScope nameScope134 = _scope613;
			NameScope nameScope135 = _scope614;
			NameScope nameScope136 = _scope615;
			NameScope nameScope137 = _scope616;
			NameScope nameScope138 = _scope617;
			NameScope nameScope139 = _scope618;
			NameScope nameScope140 = _scope619;
			NameScope nameScope141 = _scope620;
			NameScope nameScope142 = _scope621;
			NameScope nameScope143 = _scope622;
			NameScope nameScope144 = _scope623;
			NameScope nameScope145 = _scope624;
			NameScope nameScope146 = _scope625;
			NameScope nameScope147 = _scope626;
			NameScope nameScope148 = _scope627;
			NameScope nameScope149 = _scope628;
			NameScope nameScope150 = _scope629;
			NameScope nameScope151 = _scope630;
			NameScope nameScope152 = _scope631;
			NameScope nameScope153 = _scope632;
			NameScope nameScope154 = _scope633;
			NameScope nameScope155 = _scope634;
			NameScope nameScope156 = _scope635;
			NameScope nameScope157 = _scope636;
			NameScope nameScope158 = _scope637;
			NameScope nameScope159 = _scope638;
			NameScope nameScope160 = _scope639;
			NameScope nameScope161 = _scope640;
			NameScope nameScope162 = _scope641;
			NameScope nameScope163 = _scope642;
			NameScope nameScope164 = _scope643;
			NameScope nameScope165 = _scope644;
			NameScope nameScope166 = _scope645;
			NameScope nameScope167 = _scope646;
			NameScope nameScope168 = _scope647;
			NameScope nameScope169 = _scope648;
			NameScope nameScope170 = _scope649;
			NameScope nameScope171 = _scope650;
			NameScope nameScope172 = _scope651;
			NameScope nameScope173 = _scope652;
			NameScope nameScope174 = _scope653;
			NameScope nameScope175 = _scope654;
			NameScope nameScope176 = _scope655;
			NameScope nameScope177 = _scope656;
			NameScope nameScope178 = _scope657;
			NameScope nameScope179 = _scope658;
			NameScope nameScope180 = _scope659;
			NameScope nameScope181 = _scope660;
			NameScope nameScope182 = _scope661;
			NameScope nameScope183 = _scope662;
			NameScope nameScope184 = _scope663;
			NameScope nameScope185 = _scope664;
			NameScope nameScope186 = _scope665;
			NameScope nameScope187 = _scope666;
			NameScope nameScope188 = _scope667;
			NameScope nameScope189 = _scope668;
			NameScope nameScope190 = _scope669;
			NameScope nameScope191 = _scope670;
			NameScope nameScope192 = _scope671;
			NameScope nameScope193 = _scope672;
			NameScope nameScope194 = _scope673;
			NameScope nameScope195 = _scope674;
			NameScope nameScope196 = _scope675;
			NameScope nameScope197 = _scope676;
			NameScope nameScope198 = _scope677;
			NameScope nameScope199 = _scope678;
			NameScope nameScope200 = _scope679;
			NameScope nameScope201 = _scope680;
			NameScope nameScope202 = _scope681;
			NameScope nameScope203 = _scope682;
			NameScope nameScope204 = _scope683;
			NameScope nameScope205 = _scope684;
			NameScope nameScope206 = _scope685;
			NameScope nameScope207 = _scope686;
			NameScope nameScope208 = _scope687;
			NameScope nameScope209 = _scope688;
			NameScope nameScope210 = _scope689;
			NameScope nameScope211 = _scope690;
			NameScope nameScope212 = _scope691;
			NameScope nameScope213 = _scope692;
			NameScope nameScope214 = _scope693;
			NameScope nameScope215 = _scope694;
			NameScope nameScope216 = _scope695;
			NameScope nameScope217 = _scope696;
			NameScope nameScope218 = _scope697;
			NameScope nameScope219 = _scope698;
			NameScope nameScope220 = _scope699;
			NameScope nameScope221 = _scope700;
			NameScope nameScope222 = _scope701;
			NameScope nameScope223 = _scope702;
			NameScope nameScope224 = _scope703;
			NameScope nameScope225 = _scope704;
			NameScope nameScope226 = _scope705;
			NameScope nameScope227 = _scope706;
			NameScope nameScope228 = _scope707;
			NameScope nameScope229 = _scope708;
			NameScope nameScope230 = _scope709;
			NameScope nameScope231 = _scope710;
			NameScope nameScope232 = _scope711;
			NameScope nameScope233 = _scope712;
			NameScope nameScope234 = _scope713;
			NameScope nameScope235 = _scope714;
			NameScope nameScope236 = _scope715;
			NameScope nameScope237 = _scope716;
			NameScope nameScope238 = _scope717;
			NameScope nameScope239 = _scope718;
			NameScope nameScope240 = _scope719;
			NameScope nameScope241 = _scope720;
			NameScope nameScope242 = _scope721;
			NameScope nameScope243 = _scope722;
			NameScope nameScope244 = _scope723;
			NameScope nameScope245 = _scope724;
			NameScope nameScope246 = _scope725;
			NameScope nameScope247 = _scope726;
			NameScope nameScope248 = _scope727;
			NameScope nameScope249 = _scope728;
			NameScope nameScope250 = _scope729;
			NameScope nameScope251 = _scope730;
			NameScope nameScope252 = _scope731;
			NameScope nameScope253 = _scope732;
			NameScope nameScope254 = _scope733;
			NameScope nameScope255 = _scope734;
			NameScope nameScope256 = _scope735;
			NameScope nameScope257 = _scope736;
			NameScope nameScope258 = _scope737;
			NameScope nameScope259 = _scope738;
			NameScope nameScope260 = _scope739;
			NameScope nameScope261 = _scope740;
			NameScope nameScope262 = _scope741;
			NameScope nameScope263 = _scope742;
			NameScope nameScope264 = _scope743;
			NameScope nameScope265 = _scope744;
			NameScope nameScope266 = _scope745;
			NameScope nameScope267 = _scope746;
			NameScope nameScope268 = _scope747;
			NameScope nameScope269 = _scope748;
			NameScope nameScope270 = _scope749;
			NameScope nameScope271 = _scope750;
			NameScope nameScope272 = _scope751;
			NameScope nameScope273 = _scope752;
			NameScope nameScope274 = _scope753;
			NameScope nameScope275 = _scope754;
			NameScope nameScope276 = _scope755;
			NameScope nameScope277 = _scope756;
			NameScope nameScope278 = _scope757;
			NameScope nameScope279 = _scope758;
			NameScope nameScope280 = _scope759;
			NameScope nameScope281 = _scope760;
			NameScope nameScope282 = _scope761;
			NameScope nameScope283 = _scope762;
			NameScope nameScope284 = _scope763;
			NameScope nameScope285 = _scope764;
			NameScope nameScope286 = _scope765;
			NameScope nameScope287 = _scope766;
			NameScope nameScope288 = _scope767;
			NameScope nameScope289 = _scope768;
			NameScope nameScope290 = _scope769;
			NameScope nameScope291 = _scope770;
			NameScope nameScope292 = _scope771;
			NameScope nameScope293 = _scope772;
			NameScope nameScope294 = _scope773;
			NameScope nameScope295 = _scope774;
			NameScope nameScope296 = _scope775;
			NameScope nameScope297 = _scope776;
			NameScope nameScope298 = _scope777;
			NameScope nameScope299 = _scope778;
			NameScope nameScope300 = _scope779;
			NameScope nameScope301 = _scope780;
			NameScope nameScope302 = _scope781;
			NameScope nameScope303 = _scope782;
			NameScope nameScope304 = _scope783;
			NameScope nameScope305 = _scope784;
			NameScope nameScope306 = _scope785;
			NameScope nameScope307 = _scope786;
			NameScope nameScope308 = _scope787;
			NameScope nameScope309 = _scope788;
			NameScope nameScope310 = _scope789;
			NameScope nameScope311 = _scope790;
			NameScope nameScope312 = _scope791;
			NameScope nameScope313 = _scope792;
			NameScope nameScope314 = _scope793;
			NameScope nameScope315 = _scope794;
			NameScope nameScope316 = _scope795;
			NameScope nameScope317 = _scope796;
			NameScope nameScope318 = _scope797;
			NameScope nameScope319 = _scope798;
			NameScope nameScope320 = _scope799;
			NameScope nameScope321 = _scope800;
			NameScope nameScope322 = _scope801;
			NameScope nameScope323 = _scope802;
			NameScope nameScope324 = _scope803;
			NameScope nameScope325 = _scope804;
			NameScope nameScope326 = _scope805;
			NameScope nameScope327 = _scope806;
			NameScope nameScope328 = _scope807;
			NameScope nameScope329 = _scope808;
			NameScope nameScope330 = _scope809;
			NameScope nameScope331 = _scope810;
			NameScope nameScope332 = _scope811;
			NameScope nameScope333 = _scope812;
			NameScope nameScope334 = _scope813;
			NameScope nameScope335 = _scope814;
			NameScope nameScope336 = _scope815;
			NameScope nameScope337 = _scope816;
			NameScope nameScope338 = _scope817;
			NameScope nameScope339 = _scope818;
			NameScope nameScope340 = _scope819;
			NameScope nameScope341 = _scope820;
			NameScope nameScope342 = _scope821;
			NameScope nameScope343 = _scope822;
			NameScope nameScope344 = _scope823;
			NameScope nameScope345 = _scope824;
			NameScope nameScope346 = _scope825;
			NameScope nameScope347 = _scope826;
			NameScope nameScope348 = _scope827;
			NameScope nameScope349 = _scope828;
			NameScope nameScope350 = _scope829;
			NameScope nameScope351 = _scope830;
			NameScope nameScope352 = _scope831;
			NameScope nameScope353 = _scope832;
			NameScope nameScope354 = _scope833;
			NameScope nameScope355 = _scope834;
			NameScope nameScope356 = _scope835;
			NameScope nameScope357 = _scope836;
			NameScope nameScope358 = _scope837;
			NameScope nameScope359 = _scope838;
			NameScope nameScope360 = _scope839;
			NameScope nameScope361 = _scope840;
			NameScope nameScope362 = _scope841;
			NameScope nameScope363 = _scope842;
			NameScope nameScope364 = _scope843;
			NameScope nameScope365 = _scope844;
			NameScope nameScope366 = _scope845;
			NameScope nameScope367 = _scope846;
			NameScope nameScope368 = _scope847;
			NameScope nameScope369 = _scope848;
			NameScope nameScope370 = _scope849;
			NameScope nameScope371 = _scope850;
			NameScope nameScope372 = _scope851;
			NameScope nameScope373 = _scope852;
			NameScope nameScope374 = _scope853;
			NameScope nameScope375 = _scope854;
			NameScope nameScope376 = _scope855;
			NameScope nameScope377 = _scope856;
			NameScope nameScope378 = _scope857;
			NameScope nameScope379 = _scope858;
			NameScope nameScope380 = _scope859;
			NameScope nameScope381 = _scope860;
			NameScope nameScope382 = _scope861;
			NameScope nameScope383 = _scope862;
			NameScope nameScope384 = _scope863;
			NameScope nameScope385 = _scope864;
			NameScope nameScope386 = _scope865;
			NameScope nameScope387 = _scope866;
			NameScope nameScope388 = _scope867;
			NameScope nameScope389 = _scope868;
			NameScope nameScope390 = _scope869;
			NameScope nameScope391 = _scope870;
			NameScope nameScope392 = _scope871;
			NameScope nameScope393 = _scope872;
			NameScope nameScope394 = _scope873;
			NameScope nameScope395 = _scope874;
			NameScope nameScope396 = _scope875;
			NameScope nameScope397 = _scope876;
			NameScope nameScope398 = _scope877;
			NameScope nameScope399 = _scope878;
			NameScope nameScope400 = _scope879;
			NameScope nameScope401 = _scope880;
			NameScope nameScope402 = _scope881;
			NameScope nameScope403 = _scope882;
			NameScope nameScope404 = _scope883;
			NameScope nameScope405 = _scope884;
			NameScope nameScope406 = _scope885;
			NameScope nameScope407 = _scope886;
			NameScope nameScope408 = _scope887;
			NameScope nameScope409 = _scope888;
			NameScope nameScope410 = _scope889;
			NameScope nameScope411 = _scope890;
			NameScope nameScope412 = _scope891;
			NameScope nameScope413 = _scope892;
			NameScope nameScope414 = _scope893;
			NameScope nameScope415 = _scope894;
			NameScope nameScope416 = _scope895;
			NameScope nameScope417 = _scope896;
			NameScope nameScope418 = _scope897;
			NameScope nameScope419 = _scope898;
			NameScope nameScope420 = _scope899;
			NameScope nameScope421 = _scope900;
			NameScope nameScope422 = _scope901;
			NameScope nameScope423 = _scope902;
			NameScope nameScope424 = _scope903;
			NameScope nameScope425 = _scope904;
			NameScope nameScope426 = _scope905;
			NameScope nameScope427 = _scope906;
			NameScope nameScope428 = _scope907;
			NameScope nameScope429 = _scope908;
			NameScope nameScope430 = _scope909;
			NameScope nameScope431 = _scope910;
			NameScope nameScope432 = _scope911;
			NameScope nameScope433 = _scope912;
			NameScope nameScope434 = _scope913;
			NameScope nameScope435 = _scope914;
			NameScope nameScope436 = _scope915;
			NameScope nameScope437 = _scope916;
			NameScope nameScope438 = _scope917;
			NameScope nameScope439 = _scope918;
			NameScope nameScope440 = _scope919;
			NameScope nameScope441 = _scope920;
			NameScope nameScope442 = _scope921;
			NameScope nameScope443 = _scope922;
			NameScope nameScope444 = _scope923;
			NameScope nameScope445 = _scope924;
			NameScope nameScope446 = _scope925;
			NameScope nameScope447 = _scope926;
			NameScope nameScope448 = _scope927;
			NameScope nameScope449 = _scope928;
			NameScope nameScope450 = _scope929;
			NameScope nameScope451 = _scope930;
			NameScope nameScope452 = _scope931;
			NameScope nameScope453 = _scope932;
			NameScope nameScope454 = _scope933;
			NameScope nameScope455 = _scope934;
			NameScope nameScope456 = _scope935;
			NameScope nameScope457 = _scope936;
			NameScope nameScope458 = _scope937;
			NameScope nameScope459 = _scope938;
			NameScope nameScope460 = _scope939;
			NameScope nameScope461 = _scope940;
			NameScope nameScope462 = _scope941;
			NameScope nameScope463 = _scope942;
			NameScope nameScope464 = _scope943;
			NameScope nameScope465 = _scope944;
			NameScope nameScope466 = _scope945;
			NameScope nameScope467 = _scope946;
			NameScope nameScope468 = _scope947;
			NameScope nameScope469 = _scope948;
			NameScope nameScope470 = _scope949;
			NameScope nameScope471 = _scope950;
			NameScope nameScope472 = _scope951;
			NameScope nameScope473 = _scope952;
			NameScope nameScope474 = _scope953;
			NameScope nameScope475 = _scope954;
			NameScope nameScope476 = _scope955;
			NameScope nameScope477 = _scope956;
			NameScope nameScope478 = _scope957;
			NameScope nameScope479 = _scope958;
			NameScope nameScope480 = _scope959;
			NameScope nameScope481 = _scope960;
			NameScope nameScope482 = _scope961;
			BindingExtension bindingExtension52 = new BindingExtension();
			Label label7 = new Label();
			NameScope value4 = new NameScope();
			NameScope.SetNameScope(label7, value4);
			label7.SetValue(View.MarginProperty, new Thickness(0.0, 2.0));
			label7.SetValue(Label.PaddingProperty, new Thickness(0.0, 2.0));
			bindingExtension52.Mode = BindingMode.OneWay;
			bindingExtension52.Path = "TitleRaw";
			bindingExtension52.TypedBinding = new TypedBinding<MQBAdaptationOption, string>((MQBAdaptationOption P_0) => (P_0 != null) ? (P_0.TitleRaw, true) : default((string, bool)), null, new Tuple<Func<MQBAdaptationOption, object>, string>[1]
			{
				new Tuple<Func<MQBAdaptationOption, object>, string>((MQBAdaptationOption P_0) => P_0, "TitleRaw")
			});
			bindingExtension52.TypedBinding.Mode = bindingExtension52.Mode;
			bindingExtension52.TypedBinding.Converter = bindingExtension52.Converter;
			bindingExtension52.TypedBinding.ConverterParameter = bindingExtension52.ConverterParameter;
			bindingExtension52.TypedBinding.StringFormat = bindingExtension52.StringFormat;
			bindingExtension52.TypedBinding.Source = bindingExtension52.Source;
			bindingExtension52.TypedBinding.UpdateSourceEventName = bindingExtension52.UpdateSourceEventName;
			bindingExtension52.TypedBinding.FallbackValue = bindingExtension52.FallbackValue;
			bindingExtension52.TypedBinding.TargetNullValue = bindingExtension52.TargetNullValue;
			BindingBase typedBinding52 = bindingExtension52.TypedBinding;
			label7.SetBinding(Label.TextProperty, typedBinding52);
			return label7;
		};
		collectionView2.SetValue(ItemsView.ItemTemplateProperty, dataTemplate2);
		verticalStackLayout4.Children.Add(collectionView2);
		grid5.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid5.SetValue(Grid.ColumnSpacingProperty, 5.0);
		button5.SetValue(Grid.ColumnProperty, 0);
		button5.Clicked += customCodingEditor.btnAddOption_Clicked;
		button5.SetValue(Button.TextProperty, "Add");
		grid5.Children.Add(button5);
		button6.SetValue(Grid.ColumnProperty, 1);
		button6.Clicked += customCodingEditor.btnDelOption_Clicked;
		button6.SetValue(Button.TextProperty, "Del");
		grid5.Children.Add(button6);
		verticalStackLayout4.Children.Add(grid5);
		grid6.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid6.SetValue(Grid.ColumnSpacingProperty, 5.0);
		button7.SetValue(Grid.ColumnProperty, 0);
		button7.Clicked += customCodingEditor.btnUpOption_Clicked;
		button7.SetValue(Button.TextProperty, "Up");
		grid6.Children.Add(button7);
		button8.SetValue(Grid.ColumnProperty, 1);
		button8.Clicked += customCodingEditor.btnDownOption_Clicked;
		button8.SetValue(Button.TextProperty, "Down");
		grid6.Children.Add(button8);
		verticalStackLayout4.Children.Add(grid6);
		grid9.Children.Add(verticalStackLayout4);
		verticalStackLayout7.SetValue(Grid.ColumnProperty, 1);
		referenceExtension2.Name = "lvOptions";
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 7];
		array19[0] = bindingExtension33;
		array19[1] = verticalStackLayout7;
		array19[2] = grid9;
		array19[3] = verticalStackLayout8;
		array19[4] = verticalStackLayout11;
		array19[5] = scrollView;
		array19[6] = customCodingEditor;
		object obj29;
		xamlServiceProvider17.Add(typeFromHandle17, obj29 = new SimpleValueTargetProvider(array19, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj29);
		object source2 = ((IMarkupExtension)referenceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider17);
		bindingExtension33.Source = source2;
		bindingExtension33.Path = "SelectedItem";
		bindingExtension33.Mode = BindingMode.OneWay;
		bindingExtension33.TypedBinding = new TypedBinding<CollectionView, object>((CollectionView P_0) => (P_0 != null) ? (P_0.SelectedItem, true) : default((object, bool)), null, new Tuple<Func<CollectionView, object>, string>[1]
		{
			new Tuple<Func<CollectionView, object>, string>((CollectionView P_0) => P_0, "SelectedItem")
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
		verticalStackLayout7.SetBinding(BindableObject.BindingContextProperty, typedBinding33);
		staticResourceExtension16.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 6];
		array20[0] = verticalStackLayout7;
		array20[1] = grid9;
		array20[2] = verticalStackLayout8;
		array20[3] = verticalStackLayout11;
		array20[4] = scrollView;
		array20[5] = customCodingEditor;
		object obj30;
		xamlServiceProvider18.Add(typeFromHandle18, obj30 = new SimpleValueTargetProvider(array20, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(217, 25)));
		object obj31 = staticResourceExtension43.ProvideValue(xamlServiceProvider18);
		verticalStackLayout7.SetValue(VisualElement.StyleProperty, (obj31 == null || !typeof(BindingBase).IsAssignableFrom(obj31.GetType())) ? obj31 : obj31);
		settingsLongTextEntry16.SetValue(SettingsVerticalItemBase.TitleProperty, "Title:");
		bindingExtension34.Mode = BindingMode.TwoWay;
		bindingExtension34.Path = "TitleRaw";
		bindingExtension34.TypedBinding = new TypedBinding<MQBAdaptationOption, string>((MQBAdaptationOption P_0) => (P_0 != null) ? (P_0.TitleRaw, true) : default((string, bool)), (MQBAdaptationOption P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleRaw = P_1;
			}
		}, new Tuple<Func<MQBAdaptationOption, object>, string>[1]
		{
			new Tuple<Func<MQBAdaptationOption, object>, string>((MQBAdaptationOption P_0) => P_0, "TitleRaw")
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
		settingsLongTextEntry16.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding34);
		verticalStackLayout7.Children.Add(settingsLongTextEntry16);
		settingsLongTextEntry17.SetValue(SettingsVerticalItemBase.TitleProperty, "Value:");
		bindingExtension35.Mode = BindingMode.TwoWay;
		bindingExtension35.Path = "Value";
		bindingExtension35.TypedBinding = new TypedBinding<MQBAdaptationOption, string>((MQBAdaptationOption P_0) => (P_0 != null) ? (P_0.Value, true) : default((string, bool)), (MQBAdaptationOption P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Value = P_1;
			}
		}, new Tuple<Func<MQBAdaptationOption, object>, string>[1]
		{
			new Tuple<Func<MQBAdaptationOption, object>, string>((MQBAdaptationOption P_0) => P_0, "Value")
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
		settingsLongTextEntry17.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding35);
		verticalStackLayout7.Children.Add(settingsLongTextEntry17);
		settingsLongTextEntry18.SetValue(SettingsVerticalItemBase.TitleProperty, "Read only value:");
		bindingExtension36.Mode = BindingMode.TwoWay;
		bindingExtension36.Path = "ReadOnlyValue";
		bindingExtension36.TypedBinding = new TypedBinding<MQBAdaptationOption, string>((MQBAdaptationOption P_0) => (P_0 != null) ? (P_0.ReadOnlyValue, true) : default((string, bool)), (MQBAdaptationOption P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ReadOnlyValue = P_1;
			}
		}, new Tuple<Func<MQBAdaptationOption, object>, string>[1]
		{
			new Tuple<Func<MQBAdaptationOption, object>, string>((MQBAdaptationOption P_0) => P_0, "ReadOnlyValue")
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
		settingsLongTextEntry18.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding36);
		verticalStackLayout7.Children.Add(settingsLongTextEntry18);
		staticResourceExtension17.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 7];
		array21[0] = label6;
		array21[1] = verticalStackLayout7;
		array21[2] = grid9;
		array21[3] = verticalStackLayout8;
		array21[4] = verticalStackLayout11;
		array21[5] = scrollView;
		array21[6] = customCodingEditor;
		object obj32;
		xamlServiceProvider19.Add(typeFromHandle19, obj32 = new SimpleValueTargetProvider(array21, VisualElement.StyleProperty, new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(221, 32)));
		object obj33 = staticResourceExtension44.ProvideValue(xamlServiceProvider19);
		label6.SetValue(VisualElement.StyleProperty, (obj33 == null || !typeof(BindingBase).IsAssignableFrom(obj33.GetType())) ? obj33 : obj33);
		label6.SetValue(Label.TextProperty, "Translations:");
		verticalStackLayout7.Children.Add(label6);
		grid8.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(new GridLength(0.4, GridUnitType.Star)), new ColumnDefinition(new GridLength(0.6, GridUnitType.Star))));
		grid8.SetValue(Grid.ColumnSpacingProperty, 5.0);
		verticalStackLayout5.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension18.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 8];
		array22[0] = verticalStackLayout5;
		array22[1] = grid8;
		array22[2] = verticalStackLayout7;
		array22[3] = grid9;
		array22[4] = verticalStackLayout8;
		array22[5] = verticalStackLayout11;
		array22[6] = scrollView;
		array22[7] = customCodingEditor;
		object obj34;
		xamlServiceProvider20.Add(typeFromHandle20, obj34 = new SimpleValueTargetProvider(array22, VisualElement.StyleProperty, new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(226, 66)));
		object obj35 = staticResourceExtension45.ProvideValue(xamlServiceProvider20);
		verticalStackLayout5.SetValue(VisualElement.StyleProperty, (obj35 == null || !typeof(BindingBase).IsAssignableFrom(obj35.GetType())) ? obj35 : obj35);
		collectionView3.SetValue(VisualElement.HeightRequestProperty, 100.0);
		bindingExtension37.Path = "Translations";
		bindingExtension37.TypedBinding = new TypedBinding<MQBAdaptationOption, ObservableCollection<TranslationItem>>((MQBAdaptationOption P_0) => (P_0 != null) ? (P_0.Translations, true) : default((ObservableCollection<TranslationItem>, bool)), (MQBAdaptationOption P_0, ObservableCollection<TranslationItem> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Translations = P_1;
			}
		}, new Tuple<Func<MQBAdaptationOption, object>, string>[1]
		{
			new Tuple<Func<MQBAdaptationOption, object>, string>((MQBAdaptationOption P_0) => P_0, "Translations")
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
		collectionView3.SetBinding(ItemsView.ItemsSourceProperty, typedBinding37);
		collectionView3.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.Single);
		NameScope _scope962 = nameScope;
		NameScope _scope963 = nameScope;
		NameScope _scope964 = nameScope;
		NameScope _scope965 = nameScope;
		NameScope _scope966 = nameScope;
		NameScope _scope967 = nameScope;
		NameScope _scope968 = nameScope;
		NameScope _scope969 = nameScope;
		NameScope _scope970 = nameScope;
		NameScope _scope971 = nameScope;
		NameScope _scope972 = nameScope;
		NameScope _scope973 = nameScope;
		NameScope _scope974 = nameScope;
		NameScope _scope975 = nameScope;
		NameScope _scope976 = nameScope;
		NameScope _scope977 = nameScope;
		NameScope _scope978 = nameScope;
		NameScope _scope979 = nameScope;
		NameScope _scope980 = nameScope;
		NameScope _scope981 = nameScope;
		NameScope _scope982 = nameScope;
		NameScope _scope983 = nameScope;
		NameScope _scope984 = nameScope;
		NameScope _scope985 = nameScope;
		NameScope _scope986 = nameScope;
		NameScope _scope987 = nameScope;
		NameScope _scope988 = nameScope;
		NameScope _scope989 = nameScope;
		NameScope _scope990 = nameScope;
		NameScope _scope991 = nameScope;
		NameScope _scope992 = nameScope;
		NameScope _scope993 = nameScope;
		NameScope _scope994 = nameScope;
		NameScope _scope995 = nameScope;
		NameScope _scope996 = nameScope;
		NameScope _scope997 = nameScope;
		NameScope _scope998 = nameScope;
		NameScope _scope999 = nameScope;
		NameScope _scope1000 = nameScope;
		NameScope _scope1001 = nameScope;
		NameScope _scope1002 = nameScope;
		NameScope _scope1003 = nameScope;
		NameScope _scope1004 = nameScope;
		NameScope _scope1005 = nameScope;
		NameScope _scope1006 = nameScope;
		NameScope _scope1007 = nameScope;
		NameScope _scope1008 = nameScope;
		NameScope _scope1009 = nameScope;
		NameScope _scope1010 = nameScope;
		NameScope _scope1011 = nameScope;
		NameScope _scope1012 = nameScope;
		NameScope _scope1013 = nameScope;
		NameScope _scope1014 = nameScope;
		NameScope _scope1015 = nameScope;
		NameScope _scope1016 = nameScope;
		NameScope _scope1017 = nameScope;
		NameScope _scope1018 = nameScope;
		NameScope _scope1019 = nameScope;
		NameScope _scope1020 = nameScope;
		NameScope _scope1021 = nameScope;
		NameScope _scope1022 = nameScope;
		NameScope _scope1023 = nameScope;
		NameScope _scope1024 = nameScope;
		NameScope _scope1025 = nameScope;
		NameScope _scope1026 = nameScope;
		NameScope _scope1027 = nameScope;
		NameScope _scope1028 = nameScope;
		NameScope _scope1029 = nameScope;
		NameScope _scope1030 = nameScope;
		NameScope _scope1031 = nameScope;
		NameScope _scope1032 = nameScope;
		NameScope _scope1033 = nameScope;
		NameScope _scope1034 = nameScope;
		NameScope _scope1035 = nameScope;
		NameScope _scope1036 = nameScope;
		NameScope _scope1037 = nameScope;
		NameScope _scope1038 = nameScope;
		NameScope _scope1039 = nameScope;
		NameScope _scope1040 = nameScope;
		NameScope _scope1041 = nameScope;
		NameScope _scope1042 = nameScope;
		NameScope _scope1043 = nameScope;
		NameScope _scope1044 = nameScope;
		NameScope _scope1045 = nameScope;
		NameScope _scope1046 = nameScope;
		NameScope _scope1047 = nameScope;
		NameScope _scope1048 = nameScope;
		NameScope _scope1049 = nameScope;
		NameScope _scope1050 = nameScope;
		NameScope _scope1051 = nameScope;
		NameScope _scope1052 = nameScope;
		NameScope _scope1053 = nameScope;
		NameScope _scope1054 = nameScope;
		NameScope _scope1055 = nameScope;
		NameScope _scope1056 = nameScope;
		NameScope _scope1057 = nameScope;
		NameScope _scope1058 = nameScope;
		NameScope _scope1059 = nameScope;
		NameScope _scope1060 = nameScope;
		NameScope _scope1061 = nameScope;
		NameScope _scope1062 = nameScope;
		NameScope _scope1063 = nameScope;
		NameScope _scope1064 = nameScope;
		NameScope _scope1065 = nameScope;
		NameScope _scope1066 = nameScope;
		NameScope _scope1067 = nameScope;
		NameScope _scope1068 = nameScope;
		NameScope _scope1069 = nameScope;
		NameScope _scope1070 = nameScope;
		NameScope _scope1071 = nameScope;
		NameScope _scope1072 = nameScope;
		NameScope _scope1073 = nameScope;
		NameScope _scope1074 = nameScope;
		NameScope _scope1075 = nameScope;
		NameScope _scope1076 = nameScope;
		NameScope _scope1077 = nameScope;
		NameScope _scope1078 = nameScope;
		NameScope _scope1079 = nameScope;
		NameScope _scope1080 = nameScope;
		NameScope _scope1081 = nameScope;
		NameScope _scope1082 = nameScope;
		NameScope _scope1083 = nameScope;
		NameScope _scope1084 = nameScope;
		NameScope _scope1085 = nameScope;
		NameScope _scope1086 = nameScope;
		NameScope _scope1087 = nameScope;
		NameScope _scope1088 = nameScope;
		NameScope _scope1089 = nameScope;
		NameScope _scope1090 = nameScope;
		NameScope _scope1091 = nameScope;
		NameScope _scope1092 = nameScope;
		NameScope _scope1093 = nameScope;
		NameScope _scope1094 = nameScope;
		NameScope _scope1095 = nameScope;
		NameScope _scope1096 = nameScope;
		NameScope _scope1097 = nameScope;
		NameScope _scope1098 = nameScope;
		NameScope _scope1099 = nameScope;
		NameScope _scope1100 = nameScope;
		NameScope _scope1101 = nameScope;
		NameScope _scope1102 = nameScope;
		NameScope _scope1103 = nameScope;
		NameScope _scope1104 = nameScope;
		NameScope _scope1105 = nameScope;
		NameScope _scope1106 = nameScope;
		NameScope _scope1107 = nameScope;
		NameScope _scope1108 = nameScope;
		NameScope _scope1109 = nameScope;
		NameScope _scope1110 = nameScope;
		NameScope _scope1111 = nameScope;
		NameScope _scope1112 = nameScope;
		NameScope _scope1113 = nameScope;
		NameScope _scope1114 = nameScope;
		NameScope _scope1115 = nameScope;
		NameScope _scope1116 = nameScope;
		NameScope _scope1117 = nameScope;
		NameScope _scope1118 = nameScope;
		NameScope _scope1119 = nameScope;
		NameScope _scope1120 = nameScope;
		NameScope _scope1121 = nameScope;
		NameScope _scope1122 = nameScope;
		NameScope _scope1123 = nameScope;
		NameScope _scope1124 = nameScope;
		NameScope _scope1125 = nameScope;
		NameScope _scope1126 = nameScope;
		NameScope _scope1127 = nameScope;
		NameScope _scope1128 = nameScope;
		NameScope _scope1129 = nameScope;
		NameScope _scope1130 = nameScope;
		NameScope _scope1131 = nameScope;
		NameScope _scope1132 = nameScope;
		NameScope _scope1133 = nameScope;
		NameScope _scope1134 = nameScope;
		NameScope _scope1135 = nameScope;
		NameScope _scope1136 = nameScope;
		NameScope _scope1137 = nameScope;
		NameScope _scope1138 = nameScope;
		NameScope _scope1139 = nameScope;
		NameScope _scope1140 = nameScope;
		NameScope _scope1141 = nameScope;
		NameScope _scope1142 = nameScope;
		NameScope _scope1143 = nameScope;
		NameScope _scope1144 = nameScope;
		NameScope _scope1145 = nameScope;
		NameScope _scope1146 = nameScope;
		NameScope _scope1147 = nameScope;
		NameScope _scope1148 = nameScope;
		NameScope _scope1149 = nameScope;
		NameScope _scope1150 = nameScope;
		NameScope _scope1151 = nameScope;
		NameScope _scope1152 = nameScope;
		NameScope _scope1153 = nameScope;
		NameScope _scope1154 = nameScope;
		NameScope _scope1155 = nameScope;
		NameScope _scope1156 = nameScope;
		NameScope _scope1157 = nameScope;
		NameScope _scope1158 = nameScope;
		NameScope _scope1159 = nameScope;
		NameScope _scope1160 = nameScope;
		NameScope _scope1161 = nameScope;
		NameScope _scope1162 = nameScope;
		NameScope _scope1163 = nameScope;
		NameScope _scope1164 = nameScope;
		NameScope _scope1165 = nameScope;
		NameScope _scope1166 = nameScope;
		NameScope _scope1167 = nameScope;
		NameScope _scope1168 = nameScope;
		NameScope _scope1169 = nameScope;
		NameScope _scope1170 = nameScope;
		NameScope _scope1171 = nameScope;
		NameScope _scope1172 = nameScope;
		NameScope _scope1173 = nameScope;
		NameScope _scope1174 = nameScope;
		NameScope _scope1175 = nameScope;
		NameScope _scope1176 = nameScope;
		NameScope _scope1177 = nameScope;
		NameScope _scope1178 = nameScope;
		NameScope _scope1179 = nameScope;
		NameScope _scope1180 = nameScope;
		NameScope _scope1181 = nameScope;
		NameScope _scope1182 = nameScope;
		NameScope _scope1183 = nameScope;
		NameScope _scope1184 = nameScope;
		NameScope _scope1185 = nameScope;
		NameScope _scope1186 = nameScope;
		NameScope _scope1187 = nameScope;
		NameScope _scope1188 = nameScope;
		NameScope _scope1189 = nameScope;
		NameScope _scope1190 = nameScope;
		NameScope _scope1191 = nameScope;
		NameScope _scope1192 = nameScope;
		NameScope _scope1193 = nameScope;
		NameScope _scope1194 = nameScope;
		NameScope _scope1195 = nameScope;
		NameScope _scope1196 = nameScope;
		NameScope _scope1197 = nameScope;
		NameScope _scope1198 = nameScope;
		NameScope _scope1199 = nameScope;
		NameScope _scope1200 = nameScope;
		NameScope _scope1201 = nameScope;
		NameScope _scope1202 = nameScope;
		NameScope _scope1203 = nameScope;
		NameScope _scope1204 = nameScope;
		NameScope _scope1205 = nameScope;
		NameScope _scope1206 = nameScope;
		NameScope _scope1207 = nameScope;
		NameScope _scope1208 = nameScope;
		NameScope _scope1209 = nameScope;
		NameScope _scope1210 = nameScope;
		NameScope _scope1211 = nameScope;
		NameScope _scope1212 = nameScope;
		NameScope _scope1213 = nameScope;
		NameScope _scope1214 = nameScope;
		NameScope _scope1215 = nameScope;
		NameScope _scope1216 = nameScope;
		NameScope _scope1217 = nameScope;
		NameScope _scope1218 = nameScope;
		NameScope _scope1219 = nameScope;
		NameScope _scope1220 = nameScope;
		NameScope _scope1221 = nameScope;
		NameScope _scope1222 = nameScope;
		NameScope _scope1223 = nameScope;
		NameScope _scope1224 = nameScope;
		NameScope _scope1225 = nameScope;
		NameScope _scope1226 = nameScope;
		NameScope _scope1227 = nameScope;
		NameScope _scope1228 = nameScope;
		NameScope _scope1229 = nameScope;
		NameScope _scope1230 = nameScope;
		NameScope _scope1231 = nameScope;
		NameScope _scope1232 = nameScope;
		NameScope _scope1233 = nameScope;
		NameScope _scope1234 = nameScope;
		NameScope _scope1235 = nameScope;
		NameScope _scope1236 = nameScope;
		NameScope _scope1237 = nameScope;
		NameScope _scope1238 = nameScope;
		NameScope _scope1239 = nameScope;
		NameScope _scope1240 = nameScope;
		NameScope _scope1241 = nameScope;
		NameScope _scope1242 = nameScope;
		NameScope _scope1243 = nameScope;
		NameScope _scope1244 = nameScope;
		NameScope _scope1245 = nameScope;
		NameScope _scope1246 = nameScope;
		NameScope _scope1247 = nameScope;
		NameScope _scope1248 = nameScope;
		NameScope _scope1249 = nameScope;
		NameScope _scope1250 = nameScope;
		NameScope _scope1251 = nameScope;
		NameScope _scope1252 = nameScope;
		NameScope _scope1253 = nameScope;
		NameScope _scope1254 = nameScope;
		NameScope _scope1255 = nameScope;
		NameScope _scope1256 = nameScope;
		NameScope _scope1257 = nameScope;
		NameScope _scope1258 = nameScope;
		NameScope _scope1259 = nameScope;
		NameScope _scope1260 = nameScope;
		NameScope _scope1261 = nameScope;
		NameScope _scope1262 = nameScope;
		NameScope _scope1263 = nameScope;
		NameScope _scope1264 = nameScope;
		NameScope _scope1265 = nameScope;
		NameScope _scope1266 = nameScope;
		NameScope _scope1267 = nameScope;
		NameScope _scope1268 = nameScope;
		NameScope _scope1269 = nameScope;
		NameScope _scope1270 = nameScope;
		NameScope _scope1271 = nameScope;
		NameScope _scope1272 = nameScope;
		NameScope _scope1273 = nameScope;
		NameScope _scope1274 = nameScope;
		NameScope _scope1275 = nameScope;
		NameScope _scope1276 = nameScope;
		NameScope _scope1277 = nameScope;
		NameScope _scope1278 = nameScope;
		NameScope _scope1279 = nameScope;
		NameScope _scope1280 = nameScope;
		NameScope _scope1281 = nameScope;
		NameScope _scope1282 = nameScope;
		NameScope _scope1283 = nameScope;
		NameScope _scope1284 = nameScope;
		NameScope _scope1285 = nameScope;
		NameScope _scope1286 = nameScope;
		NameScope _scope1287 = nameScope;
		NameScope _scope1288 = nameScope;
		NameScope _scope1289 = nameScope;
		NameScope _scope1290 = nameScope;
		NameScope _scope1291 = nameScope;
		NameScope _scope1292 = nameScope;
		NameScope _scope1293 = nameScope;
		NameScope _scope1294 = nameScope;
		NameScope _scope1295 = nameScope;
		NameScope _scope1296 = nameScope;
		NameScope _scope1297 = nameScope;
		NameScope _scope1298 = nameScope;
		NameScope _scope1299 = nameScope;
		NameScope _scope1300 = nameScope;
		NameScope _scope1301 = nameScope;
		NameScope _scope1302 = nameScope;
		NameScope _scope1303 = nameScope;
		NameScope _scope1304 = nameScope;
		NameScope _scope1305 = nameScope;
		NameScope _scope1306 = nameScope;
		NameScope _scope1307 = nameScope;
		NameScope _scope1308 = nameScope;
		NameScope _scope1309 = nameScope;
		NameScope _scope1310 = nameScope;
		NameScope _scope1311 = nameScope;
		NameScope _scope1312 = nameScope;
		NameScope _scope1313 = nameScope;
		NameScope _scope1314 = nameScope;
		NameScope _scope1315 = nameScope;
		NameScope _scope1316 = nameScope;
		NameScope _scope1317 = nameScope;
		NameScope _scope1318 = nameScope;
		NameScope _scope1319 = nameScope;
		NameScope _scope1320 = nameScope;
		NameScope _scope1321 = nameScope;
		NameScope _scope1322 = nameScope;
		NameScope _scope1323 = nameScope;
		NameScope _scope1324 = nameScope;
		NameScope _scope1325 = nameScope;
		NameScope _scope1326 = nameScope;
		NameScope _scope1327 = nameScope;
		NameScope _scope1328 = nameScope;
		NameScope _scope1329 = nameScope;
		NameScope _scope1330 = nameScope;
		NameScope _scope1331 = nameScope;
		NameScope _scope1332 = nameScope;
		NameScope _scope1333 = nameScope;
		NameScope _scope1334 = nameScope;
		NameScope _scope1335 = nameScope;
		NameScope _scope1336 = nameScope;
		NameScope _scope1337 = nameScope;
		NameScope _scope1338 = nameScope;
		NameScope _scope1339 = nameScope;
		NameScope _scope1340 = nameScope;
		NameScope _scope1341 = nameScope;
		NameScope _scope1342 = nameScope;
		NameScope _scope1343 = nameScope;
		NameScope _scope1344 = nameScope;
		NameScope _scope1345 = nameScope;
		NameScope _scope1346 = nameScope;
		NameScope _scope1347 = nameScope;
		NameScope _scope1348 = nameScope;
		NameScope _scope1349 = nameScope;
		NameScope _scope1350 = nameScope;
		NameScope _scope1351 = nameScope;
		NameScope _scope1352 = nameScope;
		NameScope _scope1353 = nameScope;
		NameScope _scope1354 = nameScope;
		NameScope _scope1355 = nameScope;
		NameScope _scope1356 = nameScope;
		NameScope _scope1357 = nameScope;
		NameScope _scope1358 = nameScope;
		NameScope _scope1359 = nameScope;
		NameScope _scope1360 = nameScope;
		NameScope _scope1361 = nameScope;
		NameScope _scope1362 = nameScope;
		NameScope _scope1363 = nameScope;
		NameScope _scope1364 = nameScope;
		NameScope _scope1365 = nameScope;
		NameScope _scope1366 = nameScope;
		NameScope _scope1367 = nameScope;
		NameScope _scope1368 = nameScope;
		NameScope _scope1369 = nameScope;
		NameScope _scope1370 = nameScope;
		NameScope _scope1371 = nameScope;
		NameScope _scope1372 = nameScope;
		NameScope _scope1373 = nameScope;
		NameScope _scope1374 = nameScope;
		NameScope _scope1375 = nameScope;
		NameScope _scope1376 = nameScope;
		NameScope _scope1377 = nameScope;
		NameScope _scope1378 = nameScope;
		NameScope _scope1379 = nameScope;
		NameScope _scope1380 = nameScope;
		NameScope _scope1381 = nameScope;
		NameScope _scope1382 = nameScope;
		NameScope _scope1383 = nameScope;
		NameScope _scope1384 = nameScope;
		NameScope _scope1385 = nameScope;
		NameScope _scope1386 = nameScope;
		NameScope _scope1387 = nameScope;
		NameScope _scope1388 = nameScope;
		NameScope _scope1389 = nameScope;
		NameScope _scope1390 = nameScope;
		NameScope _scope1391 = nameScope;
		NameScope _scope1392 = nameScope;
		NameScope _scope1393 = nameScope;
		NameScope _scope1394 = nameScope;
		NameScope _scope1395 = nameScope;
		NameScope _scope1396 = nameScope;
		NameScope _scope1397 = nameScope;
		NameScope _scope1398 = nameScope;
		NameScope _scope1399 = nameScope;
		NameScope _scope1400 = nameScope;
		NameScope _scope1401 = nameScope;
		NameScope _scope1402 = nameScope;
		NameScope _scope1403 = nameScope;
		NameScope _scope1404 = nameScope;
		NameScope _scope1405 = nameScope;
		NameScope _scope1406 = nameScope;
		NameScope _scope1407 = nameScope;
		NameScope _scope1408 = nameScope;
		NameScope _scope1409 = nameScope;
		NameScope _scope1410 = nameScope;
		NameScope _scope1411 = nameScope;
		NameScope _scope1412 = nameScope;
		NameScope _scope1413 = nameScope;
		NameScope _scope1414 = nameScope;
		NameScope _scope1415 = nameScope;
		NameScope _scope1416 = nameScope;
		NameScope _scope1417 = nameScope;
		NameScope _scope1418 = nameScope;
		NameScope _scope1419 = nameScope;
		NameScope _scope1420 = nameScope;
		NameScope _scope1421 = nameScope;
		NameScope _scope1422 = nameScope;
		NameScope _scope1423 = nameScope;
		NameScope _scope1424 = nameScope;
		NameScope _scope1425 = nameScope;
		NameScope _scope1426 = nameScope;
		NameScope _scope1427 = nameScope;
		NameScope _scope1428 = nameScope;
		NameScope _scope1429 = nameScope;
		NameScope _scope1430 = nameScope;
		NameScope _scope1431 = nameScope;
		NameScope _scope1432 = nameScope;
		NameScope _scope1433 = nameScope;
		NameScope _scope1434 = nameScope;
		NameScope _scope1435 = nameScope;
		NameScope _scope1436 = nameScope;
		NameScope _scope1437 = nameScope;
		NameScope _scope1438 = nameScope;
		NameScope _scope1439 = nameScope;
		NameScope _scope1440 = nameScope;
		NameScope _scope1441 = nameScope;
		NameScope _scope1442 = nameScope;
		object[] array23 = new object[0 + 10];
		array23[0] = dataTemplate3;
		array23[1] = collectionView3;
		array23[2] = verticalStackLayout5;
		array23[3] = grid8;
		array23[4] = verticalStackLayout7;
		array23[5] = grid9;
		array23[6] = verticalStackLayout8;
		array23[7] = verticalStackLayout11;
		array23[8] = scrollView;
		array23[9] = customCodingEditor;
		object[] parentValues3 = array23;
		CustomCodingEditor root3 = customCodingEditor;
		dataTemplate3.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope962;
			NameScope nameScope3 = _scope963;
			NameScope nameScope4 = _scope964;
			NameScope nameScope5 = _scope965;
			NameScope nameScope6 = _scope966;
			NameScope nameScope7 = _scope967;
			NameScope nameScope8 = _scope968;
			NameScope nameScope9 = _scope969;
			NameScope nameScope10 = _scope970;
			NameScope nameScope11 = _scope971;
			NameScope nameScope12 = _scope972;
			NameScope nameScope13 = _scope973;
			NameScope nameScope14 = _scope974;
			NameScope nameScope15 = _scope975;
			NameScope nameScope16 = _scope976;
			NameScope nameScope17 = _scope977;
			NameScope nameScope18 = _scope978;
			NameScope nameScope19 = _scope979;
			NameScope nameScope20 = _scope980;
			NameScope nameScope21 = _scope981;
			NameScope nameScope22 = _scope982;
			NameScope nameScope23 = _scope983;
			NameScope nameScope24 = _scope984;
			NameScope nameScope25 = _scope985;
			NameScope nameScope26 = _scope986;
			NameScope nameScope27 = _scope987;
			NameScope nameScope28 = _scope988;
			NameScope nameScope29 = _scope989;
			NameScope nameScope30 = _scope990;
			NameScope nameScope31 = _scope991;
			NameScope nameScope32 = _scope992;
			NameScope nameScope33 = _scope993;
			NameScope nameScope34 = _scope994;
			NameScope nameScope35 = _scope995;
			NameScope nameScope36 = _scope996;
			NameScope nameScope37 = _scope997;
			NameScope nameScope38 = _scope998;
			NameScope nameScope39 = _scope999;
			NameScope nameScope40 = _scope1000;
			NameScope nameScope41 = _scope1001;
			NameScope nameScope42 = _scope1002;
			NameScope nameScope43 = _scope1003;
			NameScope nameScope44 = _scope1004;
			NameScope nameScope45 = _scope1005;
			NameScope nameScope46 = _scope1006;
			NameScope nameScope47 = _scope1007;
			NameScope nameScope48 = _scope1008;
			NameScope nameScope49 = _scope1009;
			NameScope nameScope50 = _scope1010;
			NameScope nameScope51 = _scope1011;
			NameScope nameScope52 = _scope1012;
			NameScope nameScope53 = _scope1013;
			NameScope nameScope54 = _scope1014;
			NameScope nameScope55 = _scope1015;
			NameScope nameScope56 = _scope1016;
			NameScope nameScope57 = _scope1017;
			NameScope nameScope58 = _scope1018;
			NameScope nameScope59 = _scope1019;
			NameScope nameScope60 = _scope1020;
			NameScope nameScope61 = _scope1021;
			NameScope nameScope62 = _scope1022;
			NameScope nameScope63 = _scope1023;
			NameScope nameScope64 = _scope1024;
			NameScope nameScope65 = _scope1025;
			NameScope nameScope66 = _scope1026;
			NameScope nameScope67 = _scope1027;
			NameScope nameScope68 = _scope1028;
			NameScope nameScope69 = _scope1029;
			NameScope nameScope70 = _scope1030;
			NameScope nameScope71 = _scope1031;
			NameScope nameScope72 = _scope1032;
			NameScope nameScope73 = _scope1033;
			NameScope nameScope74 = _scope1034;
			NameScope nameScope75 = _scope1035;
			NameScope nameScope76 = _scope1036;
			NameScope nameScope77 = _scope1037;
			NameScope nameScope78 = _scope1038;
			NameScope nameScope79 = _scope1039;
			NameScope nameScope80 = _scope1040;
			NameScope nameScope81 = _scope1041;
			NameScope nameScope82 = _scope1042;
			NameScope nameScope83 = _scope1043;
			NameScope nameScope84 = _scope1044;
			NameScope nameScope85 = _scope1045;
			NameScope nameScope86 = _scope1046;
			NameScope nameScope87 = _scope1047;
			NameScope nameScope88 = _scope1048;
			NameScope nameScope89 = _scope1049;
			NameScope nameScope90 = _scope1050;
			NameScope nameScope91 = _scope1051;
			NameScope nameScope92 = _scope1052;
			NameScope nameScope93 = _scope1053;
			NameScope nameScope94 = _scope1054;
			NameScope nameScope95 = _scope1055;
			NameScope nameScope96 = _scope1056;
			NameScope nameScope97 = _scope1057;
			NameScope nameScope98 = _scope1058;
			NameScope nameScope99 = _scope1059;
			NameScope nameScope100 = _scope1060;
			NameScope nameScope101 = _scope1061;
			NameScope nameScope102 = _scope1062;
			NameScope nameScope103 = _scope1063;
			NameScope nameScope104 = _scope1064;
			NameScope nameScope105 = _scope1065;
			NameScope nameScope106 = _scope1066;
			NameScope nameScope107 = _scope1067;
			NameScope nameScope108 = _scope1068;
			NameScope nameScope109 = _scope1069;
			NameScope nameScope110 = _scope1070;
			NameScope nameScope111 = _scope1071;
			NameScope nameScope112 = _scope1072;
			NameScope nameScope113 = _scope1073;
			NameScope nameScope114 = _scope1074;
			NameScope nameScope115 = _scope1075;
			NameScope nameScope116 = _scope1076;
			NameScope nameScope117 = _scope1077;
			NameScope nameScope118 = _scope1078;
			NameScope nameScope119 = _scope1079;
			NameScope nameScope120 = _scope1080;
			NameScope nameScope121 = _scope1081;
			NameScope nameScope122 = _scope1082;
			NameScope nameScope123 = _scope1083;
			NameScope nameScope124 = _scope1084;
			NameScope nameScope125 = _scope1085;
			NameScope nameScope126 = _scope1086;
			NameScope nameScope127 = _scope1087;
			NameScope nameScope128 = _scope1088;
			NameScope nameScope129 = _scope1089;
			NameScope nameScope130 = _scope1090;
			NameScope nameScope131 = _scope1091;
			NameScope nameScope132 = _scope1092;
			NameScope nameScope133 = _scope1093;
			NameScope nameScope134 = _scope1094;
			NameScope nameScope135 = _scope1095;
			NameScope nameScope136 = _scope1096;
			NameScope nameScope137 = _scope1097;
			NameScope nameScope138 = _scope1098;
			NameScope nameScope139 = _scope1099;
			NameScope nameScope140 = _scope1100;
			NameScope nameScope141 = _scope1101;
			NameScope nameScope142 = _scope1102;
			NameScope nameScope143 = _scope1103;
			NameScope nameScope144 = _scope1104;
			NameScope nameScope145 = _scope1105;
			NameScope nameScope146 = _scope1106;
			NameScope nameScope147 = _scope1107;
			NameScope nameScope148 = _scope1108;
			NameScope nameScope149 = _scope1109;
			NameScope nameScope150 = _scope1110;
			NameScope nameScope151 = _scope1111;
			NameScope nameScope152 = _scope1112;
			NameScope nameScope153 = _scope1113;
			NameScope nameScope154 = _scope1114;
			NameScope nameScope155 = _scope1115;
			NameScope nameScope156 = _scope1116;
			NameScope nameScope157 = _scope1117;
			NameScope nameScope158 = _scope1118;
			NameScope nameScope159 = _scope1119;
			NameScope nameScope160 = _scope1120;
			NameScope nameScope161 = _scope1121;
			NameScope nameScope162 = _scope1122;
			NameScope nameScope163 = _scope1123;
			NameScope nameScope164 = _scope1124;
			NameScope nameScope165 = _scope1125;
			NameScope nameScope166 = _scope1126;
			NameScope nameScope167 = _scope1127;
			NameScope nameScope168 = _scope1128;
			NameScope nameScope169 = _scope1129;
			NameScope nameScope170 = _scope1130;
			NameScope nameScope171 = _scope1131;
			NameScope nameScope172 = _scope1132;
			NameScope nameScope173 = _scope1133;
			NameScope nameScope174 = _scope1134;
			NameScope nameScope175 = _scope1135;
			NameScope nameScope176 = _scope1136;
			NameScope nameScope177 = _scope1137;
			NameScope nameScope178 = _scope1138;
			NameScope nameScope179 = _scope1139;
			NameScope nameScope180 = _scope1140;
			NameScope nameScope181 = _scope1141;
			NameScope nameScope182 = _scope1142;
			NameScope nameScope183 = _scope1143;
			NameScope nameScope184 = _scope1144;
			NameScope nameScope185 = _scope1145;
			NameScope nameScope186 = _scope1146;
			NameScope nameScope187 = _scope1147;
			NameScope nameScope188 = _scope1148;
			NameScope nameScope189 = _scope1149;
			NameScope nameScope190 = _scope1150;
			NameScope nameScope191 = _scope1151;
			NameScope nameScope192 = _scope1152;
			NameScope nameScope193 = _scope1153;
			NameScope nameScope194 = _scope1154;
			NameScope nameScope195 = _scope1155;
			NameScope nameScope196 = _scope1156;
			NameScope nameScope197 = _scope1157;
			NameScope nameScope198 = _scope1158;
			NameScope nameScope199 = _scope1159;
			NameScope nameScope200 = _scope1160;
			NameScope nameScope201 = _scope1161;
			NameScope nameScope202 = _scope1162;
			NameScope nameScope203 = _scope1163;
			NameScope nameScope204 = _scope1164;
			NameScope nameScope205 = _scope1165;
			NameScope nameScope206 = _scope1166;
			NameScope nameScope207 = _scope1167;
			NameScope nameScope208 = _scope1168;
			NameScope nameScope209 = _scope1169;
			NameScope nameScope210 = _scope1170;
			NameScope nameScope211 = _scope1171;
			NameScope nameScope212 = _scope1172;
			NameScope nameScope213 = _scope1173;
			NameScope nameScope214 = _scope1174;
			NameScope nameScope215 = _scope1175;
			NameScope nameScope216 = _scope1176;
			NameScope nameScope217 = _scope1177;
			NameScope nameScope218 = _scope1178;
			NameScope nameScope219 = _scope1179;
			NameScope nameScope220 = _scope1180;
			NameScope nameScope221 = _scope1181;
			NameScope nameScope222 = _scope1182;
			NameScope nameScope223 = _scope1183;
			NameScope nameScope224 = _scope1184;
			NameScope nameScope225 = _scope1185;
			NameScope nameScope226 = _scope1186;
			NameScope nameScope227 = _scope1187;
			NameScope nameScope228 = _scope1188;
			NameScope nameScope229 = _scope1189;
			NameScope nameScope230 = _scope1190;
			NameScope nameScope231 = _scope1191;
			NameScope nameScope232 = _scope1192;
			NameScope nameScope233 = _scope1193;
			NameScope nameScope234 = _scope1194;
			NameScope nameScope235 = _scope1195;
			NameScope nameScope236 = _scope1196;
			NameScope nameScope237 = _scope1197;
			NameScope nameScope238 = _scope1198;
			NameScope nameScope239 = _scope1199;
			NameScope nameScope240 = _scope1200;
			NameScope nameScope241 = _scope1201;
			NameScope nameScope242 = _scope1202;
			NameScope nameScope243 = _scope1203;
			NameScope nameScope244 = _scope1204;
			NameScope nameScope245 = _scope1205;
			NameScope nameScope246 = _scope1206;
			NameScope nameScope247 = _scope1207;
			NameScope nameScope248 = _scope1208;
			NameScope nameScope249 = _scope1209;
			NameScope nameScope250 = _scope1210;
			NameScope nameScope251 = _scope1211;
			NameScope nameScope252 = _scope1212;
			NameScope nameScope253 = _scope1213;
			NameScope nameScope254 = _scope1214;
			NameScope nameScope255 = _scope1215;
			NameScope nameScope256 = _scope1216;
			NameScope nameScope257 = _scope1217;
			NameScope nameScope258 = _scope1218;
			NameScope nameScope259 = _scope1219;
			NameScope nameScope260 = _scope1220;
			NameScope nameScope261 = _scope1221;
			NameScope nameScope262 = _scope1222;
			NameScope nameScope263 = _scope1223;
			NameScope nameScope264 = _scope1224;
			NameScope nameScope265 = _scope1225;
			NameScope nameScope266 = _scope1226;
			NameScope nameScope267 = _scope1227;
			NameScope nameScope268 = _scope1228;
			NameScope nameScope269 = _scope1229;
			NameScope nameScope270 = _scope1230;
			NameScope nameScope271 = _scope1231;
			NameScope nameScope272 = _scope1232;
			NameScope nameScope273 = _scope1233;
			NameScope nameScope274 = _scope1234;
			NameScope nameScope275 = _scope1235;
			NameScope nameScope276 = _scope1236;
			NameScope nameScope277 = _scope1237;
			NameScope nameScope278 = _scope1238;
			NameScope nameScope279 = _scope1239;
			NameScope nameScope280 = _scope1240;
			NameScope nameScope281 = _scope1241;
			NameScope nameScope282 = _scope1242;
			NameScope nameScope283 = _scope1243;
			NameScope nameScope284 = _scope1244;
			NameScope nameScope285 = _scope1245;
			NameScope nameScope286 = _scope1246;
			NameScope nameScope287 = _scope1247;
			NameScope nameScope288 = _scope1248;
			NameScope nameScope289 = _scope1249;
			NameScope nameScope290 = _scope1250;
			NameScope nameScope291 = _scope1251;
			NameScope nameScope292 = _scope1252;
			NameScope nameScope293 = _scope1253;
			NameScope nameScope294 = _scope1254;
			NameScope nameScope295 = _scope1255;
			NameScope nameScope296 = _scope1256;
			NameScope nameScope297 = _scope1257;
			NameScope nameScope298 = _scope1258;
			NameScope nameScope299 = _scope1259;
			NameScope nameScope300 = _scope1260;
			NameScope nameScope301 = _scope1261;
			NameScope nameScope302 = _scope1262;
			NameScope nameScope303 = _scope1263;
			NameScope nameScope304 = _scope1264;
			NameScope nameScope305 = _scope1265;
			NameScope nameScope306 = _scope1266;
			NameScope nameScope307 = _scope1267;
			NameScope nameScope308 = _scope1268;
			NameScope nameScope309 = _scope1269;
			NameScope nameScope310 = _scope1270;
			NameScope nameScope311 = _scope1271;
			NameScope nameScope312 = _scope1272;
			NameScope nameScope313 = _scope1273;
			NameScope nameScope314 = _scope1274;
			NameScope nameScope315 = _scope1275;
			NameScope nameScope316 = _scope1276;
			NameScope nameScope317 = _scope1277;
			NameScope nameScope318 = _scope1278;
			NameScope nameScope319 = _scope1279;
			NameScope nameScope320 = _scope1280;
			NameScope nameScope321 = _scope1281;
			NameScope nameScope322 = _scope1282;
			NameScope nameScope323 = _scope1283;
			NameScope nameScope324 = _scope1284;
			NameScope nameScope325 = _scope1285;
			NameScope nameScope326 = _scope1286;
			NameScope nameScope327 = _scope1287;
			NameScope nameScope328 = _scope1288;
			NameScope nameScope329 = _scope1289;
			NameScope nameScope330 = _scope1290;
			NameScope nameScope331 = _scope1291;
			NameScope nameScope332 = _scope1292;
			NameScope nameScope333 = _scope1293;
			NameScope nameScope334 = _scope1294;
			NameScope nameScope335 = _scope1295;
			NameScope nameScope336 = _scope1296;
			NameScope nameScope337 = _scope1297;
			NameScope nameScope338 = _scope1298;
			NameScope nameScope339 = _scope1299;
			NameScope nameScope340 = _scope1300;
			NameScope nameScope341 = _scope1301;
			NameScope nameScope342 = _scope1302;
			NameScope nameScope343 = _scope1303;
			NameScope nameScope344 = _scope1304;
			NameScope nameScope345 = _scope1305;
			NameScope nameScope346 = _scope1306;
			NameScope nameScope347 = _scope1307;
			NameScope nameScope348 = _scope1308;
			NameScope nameScope349 = _scope1309;
			NameScope nameScope350 = _scope1310;
			NameScope nameScope351 = _scope1311;
			NameScope nameScope352 = _scope1312;
			NameScope nameScope353 = _scope1313;
			NameScope nameScope354 = _scope1314;
			NameScope nameScope355 = _scope1315;
			NameScope nameScope356 = _scope1316;
			NameScope nameScope357 = _scope1317;
			NameScope nameScope358 = _scope1318;
			NameScope nameScope359 = _scope1319;
			NameScope nameScope360 = _scope1320;
			NameScope nameScope361 = _scope1321;
			NameScope nameScope362 = _scope1322;
			NameScope nameScope363 = _scope1323;
			NameScope nameScope364 = _scope1324;
			NameScope nameScope365 = _scope1325;
			NameScope nameScope366 = _scope1326;
			NameScope nameScope367 = _scope1327;
			NameScope nameScope368 = _scope1328;
			NameScope nameScope369 = _scope1329;
			NameScope nameScope370 = _scope1330;
			NameScope nameScope371 = _scope1331;
			NameScope nameScope372 = _scope1332;
			NameScope nameScope373 = _scope1333;
			NameScope nameScope374 = _scope1334;
			NameScope nameScope375 = _scope1335;
			NameScope nameScope376 = _scope1336;
			NameScope nameScope377 = _scope1337;
			NameScope nameScope378 = _scope1338;
			NameScope nameScope379 = _scope1339;
			NameScope nameScope380 = _scope1340;
			NameScope nameScope381 = _scope1341;
			NameScope nameScope382 = _scope1342;
			NameScope nameScope383 = _scope1343;
			NameScope nameScope384 = _scope1344;
			NameScope nameScope385 = _scope1345;
			NameScope nameScope386 = _scope1346;
			NameScope nameScope387 = _scope1347;
			NameScope nameScope388 = _scope1348;
			NameScope nameScope389 = _scope1349;
			NameScope nameScope390 = _scope1350;
			NameScope nameScope391 = _scope1351;
			NameScope nameScope392 = _scope1352;
			NameScope nameScope393 = _scope1353;
			NameScope nameScope394 = _scope1354;
			NameScope nameScope395 = _scope1355;
			NameScope nameScope396 = _scope1356;
			NameScope nameScope397 = _scope1357;
			NameScope nameScope398 = _scope1358;
			NameScope nameScope399 = _scope1359;
			NameScope nameScope400 = _scope1360;
			NameScope nameScope401 = _scope1361;
			NameScope nameScope402 = _scope1362;
			NameScope nameScope403 = _scope1363;
			NameScope nameScope404 = _scope1364;
			NameScope nameScope405 = _scope1365;
			NameScope nameScope406 = _scope1366;
			NameScope nameScope407 = _scope1367;
			NameScope nameScope408 = _scope1368;
			NameScope nameScope409 = _scope1369;
			NameScope nameScope410 = _scope1370;
			NameScope nameScope411 = _scope1371;
			NameScope nameScope412 = _scope1372;
			NameScope nameScope413 = _scope1373;
			NameScope nameScope414 = _scope1374;
			NameScope nameScope415 = _scope1375;
			NameScope nameScope416 = _scope1376;
			NameScope nameScope417 = _scope1377;
			NameScope nameScope418 = _scope1378;
			NameScope nameScope419 = _scope1379;
			NameScope nameScope420 = _scope1380;
			NameScope nameScope421 = _scope1381;
			NameScope nameScope422 = _scope1382;
			NameScope nameScope423 = _scope1383;
			NameScope nameScope424 = _scope1384;
			NameScope nameScope425 = _scope1385;
			NameScope nameScope426 = _scope1386;
			NameScope nameScope427 = _scope1387;
			NameScope nameScope428 = _scope1388;
			NameScope nameScope429 = _scope1389;
			NameScope nameScope430 = _scope1390;
			NameScope nameScope431 = _scope1391;
			NameScope nameScope432 = _scope1392;
			NameScope nameScope433 = _scope1393;
			NameScope nameScope434 = _scope1394;
			NameScope nameScope435 = _scope1395;
			NameScope nameScope436 = _scope1396;
			NameScope nameScope437 = _scope1397;
			NameScope nameScope438 = _scope1398;
			NameScope nameScope439 = _scope1399;
			NameScope nameScope440 = _scope1400;
			NameScope nameScope441 = _scope1401;
			NameScope nameScope442 = _scope1402;
			NameScope nameScope443 = _scope1403;
			NameScope nameScope444 = _scope1404;
			NameScope nameScope445 = _scope1405;
			NameScope nameScope446 = _scope1406;
			NameScope nameScope447 = _scope1407;
			NameScope nameScope448 = _scope1408;
			NameScope nameScope449 = _scope1409;
			NameScope nameScope450 = _scope1410;
			NameScope nameScope451 = _scope1411;
			NameScope nameScope452 = _scope1412;
			NameScope nameScope453 = _scope1413;
			NameScope nameScope454 = _scope1414;
			NameScope nameScope455 = _scope1415;
			NameScope nameScope456 = _scope1416;
			NameScope nameScope457 = _scope1417;
			NameScope nameScope458 = _scope1418;
			NameScope nameScope459 = _scope1419;
			NameScope nameScope460 = _scope1420;
			NameScope nameScope461 = _scope1421;
			NameScope nameScope462 = _scope1422;
			NameScope nameScope463 = _scope1423;
			NameScope nameScope464 = _scope1424;
			NameScope nameScope465 = _scope1425;
			NameScope nameScope466 = _scope1426;
			NameScope nameScope467 = _scope1427;
			NameScope nameScope468 = _scope1428;
			NameScope nameScope469 = _scope1429;
			NameScope nameScope470 = _scope1430;
			NameScope nameScope471 = _scope1431;
			NameScope nameScope472 = _scope1432;
			NameScope nameScope473 = _scope1433;
			NameScope nameScope474 = _scope1434;
			NameScope nameScope475 = _scope1435;
			NameScope nameScope476 = _scope1436;
			NameScope nameScope477 = _scope1437;
			NameScope nameScope478 = _scope1438;
			NameScope nameScope479 = _scope1439;
			NameScope nameScope480 = _scope1440;
			NameScope nameScope481 = _scope1441;
			NameScope nameScope482 = _scope1442;
			BindingExtension bindingExtension52 = new BindingExtension();
			Label label7 = new Label();
			NameScope value4 = new NameScope();
			NameScope.SetNameScope(label7, value4);
			label7.SetValue(View.MarginProperty, new Thickness(0.0, 2.0));
			label7.SetValue(Label.PaddingProperty, new Thickness(0.0, 2.0));
			bindingExtension52.Mode = BindingMode.OneWay;
			bindingExtension52.Path = "Language";
			bindingExtension52.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.Language, true) : default((string, bool)), null, new Tuple<Func<TranslationItem, object>, string>[1]
			{
				new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "Language")
			});
			bindingExtension52.TypedBinding.Mode = bindingExtension52.Mode;
			bindingExtension52.TypedBinding.Converter = bindingExtension52.Converter;
			bindingExtension52.TypedBinding.ConverterParameter = bindingExtension52.ConverterParameter;
			bindingExtension52.TypedBinding.StringFormat = bindingExtension52.StringFormat;
			bindingExtension52.TypedBinding.Source = bindingExtension52.Source;
			bindingExtension52.TypedBinding.UpdateSourceEventName = bindingExtension52.UpdateSourceEventName;
			bindingExtension52.TypedBinding.FallbackValue = bindingExtension52.FallbackValue;
			bindingExtension52.TypedBinding.TargetNullValue = bindingExtension52.TargetNullValue;
			BindingBase typedBinding52 = bindingExtension52.TypedBinding;
			label7.SetBinding(Label.TextProperty, typedBinding52);
			return label7;
		};
		collectionView3.SetValue(ItemsView.ItemTemplateProperty, dataTemplate3);
		verticalStackLayout5.Children.Add(collectionView3);
		grid7.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		settingsButton3.SetValue(SettingsItemBase.TitleProperty, "Add");
		settingsButton3.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension19.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 10];
		array24[0] = settingsButton3;
		array24[1] = grid7;
		array24[2] = verticalStackLayout5;
		array24[3] = grid8;
		array24[4] = verticalStackLayout7;
		array24[5] = grid9;
		array24[6] = verticalStackLayout8;
		array24[7] = verticalStackLayout11;
		array24[8] = scrollView;
		array24[9] = customCodingEditor;
		object obj36;
		xamlServiceProvider21.Add(typeFromHandle21, obj36 = new SimpleValueTargetProvider(array24, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, customCodingEditor));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(247, 41)));
		object obj37 = staticResourceExtension46.ProvideValue(xamlServiceProvider21);
		settingsButton3.SetValue(VisualElement.StyleProperty, (obj37 == null || !typeof(BindingBase).IsAssignableFrom(obj37.GetType())) ? obj37 : obj37);
		settingsButton3.Tapped += customCodingEditor.btnAddOptionTranslation_Tapped;
		grid7.Children.Add(settingsButton3);
		settingsButton4.SetValue(SettingsItemBase.TitleProperty, "Del");
		settingsButton4.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension20.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 10];
		array25[0] = settingsButton4;
		array25[1] = grid7;
		array25[2] = verticalStackLayout5;
		array25[3] = grid8;
		array25[4] = verticalStackLayout7;
		array25[5] = grid9;
		array25[6] = verticalStackLayout8;
		array25[7] = verticalStackLayout11;
		array25[8] = scrollView;
		array25[9] = customCodingEditor;
		object obj38;
		xamlServiceProvider22.Add(typeFromHandle22, obj38 = new SimpleValueTargetProvider(array25, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, customCodingEditor));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(253, 41)));
		object obj39 = staticResourceExtension47.ProvideValue(xamlServiceProvider22);
		settingsButton4.SetValue(VisualElement.StyleProperty, (obj39 == null || !typeof(BindingBase).IsAssignableFrom(obj39.GetType())) ? obj39 : obj39);
		settingsButton4.Tapped += customCodingEditor.btnDelOptionTranslation_Tapped;
		grid7.Children.Add(settingsButton4);
		verticalStackLayout5.Children.Add(grid7);
		grid8.Children.Add(verticalStackLayout5);
		verticalStackLayout6.SetValue(Grid.ColumnProperty, 1);
		referenceExtension3.Name = "lvOptionTranslations";
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 9];
		array26[0] = bindingExtension38;
		array26[1] = verticalStackLayout6;
		array26[2] = grid8;
		array26[3] = verticalStackLayout7;
		array26[4] = grid9;
		array26[5] = verticalStackLayout8;
		array26[6] = verticalStackLayout11;
		array26[7] = scrollView;
		array26[8] = customCodingEditor;
		object obj40;
		xamlServiceProvider23.Add(typeFromHandle23, obj40 = new SimpleValueTargetProvider(array26, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj40);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj40);
		object source3 = ((IMarkupExtension)referenceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider23);
		bindingExtension38.Source = source3;
		bindingExtension38.Path = "SelectedItem";
		bindingExtension38.Mode = BindingMode.OneWay;
		bindingExtension38.TypedBinding = new TypedBinding<CollectionView, object>((CollectionView P_0) => (P_0 != null) ? (P_0.SelectedItem, true) : default((object, bool)), null, new Tuple<Func<CollectionView, object>, string>[1]
		{
			new Tuple<Func<CollectionView, object>, string>((CollectionView P_0) => P_0, "SelectedItem")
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
		verticalStackLayout6.SetBinding(BindableObject.BindingContextProperty, typedBinding38);
		staticResourceExtension21.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 8];
		array27[0] = verticalStackLayout6;
		array27[1] = grid8;
		array27[2] = verticalStackLayout7;
		array27[3] = grid9;
		array27[4] = verticalStackLayout8;
		array27[5] = verticalStackLayout11;
		array27[6] = scrollView;
		array27[7] = customCodingEditor;
		object obj41;
		xamlServiceProvider24.Add(typeFromHandle24, obj41 = new SimpleValueTargetProvider(array27, VisualElement.StyleProperty, new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(261, 33)));
		object obj42 = staticResourceExtension48.ProvideValue(xamlServiceProvider24);
		verticalStackLayout6.SetValue(VisualElement.StyleProperty, (obj42 == null || !typeof(BindingBase).IsAssignableFrom(obj42.GetType())) ? obj42 : obj42);
		settingsLongTextEntry19.SetValue(SettingsVerticalItemBase.TitleProperty, "Language:");
		bindingExtension39.Mode = BindingMode.TwoWay;
		bindingExtension39.Path = "Language";
		bindingExtension39.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.Language, true) : default((string, bool)), (TranslationItem P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Language = P_1;
			}
		}, new Tuple<Func<TranslationItem, object>, string>[1]
		{
			new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "Language")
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
		settingsLongTextEntry19.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding39);
		verticalStackLayout6.Children.Add(settingsLongTextEntry19);
		settingsLongTextEntry20.SetValue(SettingsVerticalItemBase.TitleProperty, "Name:");
		bindingExtension40.Mode = BindingMode.TwoWay;
		bindingExtension40.Path = "Name";
		bindingExtension40.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (TranslationItem P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Name = P_1;
			}
		}, new Tuple<Func<TranslationItem, object>, string>[1]
		{
			new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "Name")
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
		settingsLongTextEntry20.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding40);
		verticalStackLayout6.Children.Add(settingsLongTextEntry20);
		settingsLongTextEntry21.SetValue(SettingsVerticalItemBase.TitleProperty, "Short name:");
		bindingExtension41.Mode = BindingMode.TwoWay;
		bindingExtension41.Path = "ShortName";
		bindingExtension41.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.ShortName, true) : default((string, bool)), (TranslationItem P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShortName = P_1;
			}
		}, new Tuple<Func<TranslationItem, object>, string>[1]
		{
			new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "ShortName")
		});
		bindingExtension41.TypedBinding.Mode = bindingExtension41.Mode;
		bindingExtension41.TypedBinding.Converter = bindingExtension41.Converter;
		bindingExtension41.TypedBinding.ConverterParameter = bindingExtension41.ConverterParameter;
		bindingExtension41.TypedBinding.StringFormat = bindingExtension41.StringFormat;
		bindingExtension41.TypedBinding.Source = bindingExtension41.Source;
		bindingExtension41.TypedBinding.UpdateSourceEventName = bindingExtension41.UpdateSourceEventName;
		bindingExtension41.TypedBinding.FallbackValue = bindingExtension41.FallbackValue;
		bindingExtension41.TypedBinding.TargetNullValue = bindingExtension41.TargetNullValue;
		BindingBase typedBinding41 = bindingExtension41.TypedBinding;
		settingsLongTextEntry21.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding41);
		verticalStackLayout6.Children.Add(settingsLongTextEntry21);
		settingsLongTextEntry22.SetValue(SettingsVerticalItemBase.TitleProperty, "Inner description:");
		bindingExtension42.Mode = BindingMode.TwoWay;
		bindingExtension42.Path = "AdditionalText";
		bindingExtension42.TypedBinding = new TypedBinding<TranslationItem, string>((TranslationItem P_0) => (P_0 != null) ? (P_0.AdditionalText, true) : default((string, bool)), (TranslationItem P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AdditionalText = P_1;
			}
		}, new Tuple<Func<TranslationItem, object>, string>[1]
		{
			new Tuple<Func<TranslationItem, object>, string>((TranslationItem P_0) => P_0, "AdditionalText")
		});
		bindingExtension42.TypedBinding.Mode = bindingExtension42.Mode;
		bindingExtension42.TypedBinding.Converter = bindingExtension42.Converter;
		bindingExtension42.TypedBinding.ConverterParameter = bindingExtension42.ConverterParameter;
		bindingExtension42.TypedBinding.StringFormat = bindingExtension42.StringFormat;
		bindingExtension42.TypedBinding.Source = bindingExtension42.Source;
		bindingExtension42.TypedBinding.UpdateSourceEventName = bindingExtension42.UpdateSourceEventName;
		bindingExtension42.TypedBinding.FallbackValue = bindingExtension42.FallbackValue;
		bindingExtension42.TypedBinding.TargetNullValue = bindingExtension42.TargetNullValue;
		BindingBase typedBinding42 = bindingExtension42.TypedBinding;
		settingsLongTextEntry22.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding42);
		verticalStackLayout6.Children.Add(settingsLongTextEntry22);
		grid8.Children.Add(verticalStackLayout6);
		verticalStackLayout7.Children.Add(grid8);
		grid9.Children.Add(verticalStackLayout7);
		verticalStackLayout8.Children.Add(grid9);
		verticalStackLayout11.Children.Add(verticalStackLayout8);
		bindingExtension43.Mode = BindingMode.OneWay;
		staticResourceExtension22.Key = "EnumValueToTrueConverter";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "EnumValueToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 5];
		array28[0] = bindingExtension43;
		array28[1] = verticalStackLayout9;
		array28[2] = verticalStackLayout11;
		array28[3] = scrollView;
		array28[4] = customCodingEditor;
		object obj43;
		xamlServiceProvider25.Add(typeFromHandle25, obj43 = new SimpleValueTargetProvider(array28, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj43);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj43);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(277, 17)));
		object converter4 = staticResourceExtension49.ProvideValue(xamlServiceProvider25);
		bindingExtension43.Converter = (IValueConverter)converter4;
		bindingExtension43.ConverterParameter = "1";
		bindingExtension43.Path = "ValueType";
		bindingExtension43.TypedBinding = new TypedBinding<CustomizableCodingTemplate, AdaptationValueTypes>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ValueType, true) : default((AdaptationValueTypes, bool)), null, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ValueType")
		});
		bindingExtension43.TypedBinding.Mode = bindingExtension43.Mode;
		bindingExtension43.TypedBinding.Converter = bindingExtension43.Converter;
		bindingExtension43.TypedBinding.ConverterParameter = bindingExtension43.ConverterParameter;
		bindingExtension43.TypedBinding.StringFormat = bindingExtension43.StringFormat;
		bindingExtension43.TypedBinding.Source = bindingExtension43.Source;
		bindingExtension43.TypedBinding.UpdateSourceEventName = bindingExtension43.UpdateSourceEventName;
		bindingExtension43.TypedBinding.FallbackValue = bindingExtension43.FallbackValue;
		bindingExtension43.TypedBinding.TargetNullValue = bindingExtension43.TargetNullValue;
		BindingBase typedBinding43 = bindingExtension43.TypedBinding;
		verticalStackLayout9.SetBinding(VisualElement.IsVisibleProperty, typedBinding43);
		staticResourceExtension23.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 4];
		array29[0] = verticalStackLayout9;
		array29[1] = verticalStackLayout11;
		array29[2] = scrollView;
		array29[3] = customCodingEditor;
		object obj44;
		xamlServiceProvider26.Add(typeFromHandle26, obj44 = new SimpleValueTargetProvider(array29, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj44);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj44);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(278, 17)));
		object obj45 = staticResourceExtension50.ProvideValue(xamlServiceProvider26);
		verticalStackLayout9.SetValue(VisualElement.StyleProperty, (obj45 == null || !typeof(BindingBase).IsAssignableFrom(obj45.GetType())) ? obj45 : obj45);
		settingsNumericEntry2.SetValue(SettingsEntryItemBase.TitleProperty, "Byte number (starting from 0):");
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension44.Mode = BindingMode.TwoWay;
		bindingExtension44.Path = "StartByteId";
		bindingExtension44.TypedBinding = new TypedBinding<CustomizableCodingTemplate, int>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.StartByteId, true) : default((int, bool)), (CustomizableCodingTemplate P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StartByteId = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "StartByteId")
		});
		bindingExtension44.TypedBinding.Mode = bindingExtension44.Mode;
		bindingExtension44.TypedBinding.Converter = bindingExtension44.Converter;
		bindingExtension44.TypedBinding.ConverterParameter = bindingExtension44.ConverterParameter;
		bindingExtension44.TypedBinding.StringFormat = bindingExtension44.StringFormat;
		bindingExtension44.TypedBinding.Source = bindingExtension44.Source;
		bindingExtension44.TypedBinding.UpdateSourceEventName = bindingExtension44.UpdateSourceEventName;
		bindingExtension44.TypedBinding.FallbackValue = bindingExtension44.FallbackValue;
		bindingExtension44.TypedBinding.TargetNullValue = bindingExtension44.TargetNullValue;
		BindingBase typedBinding44 = bindingExtension44.TypedBinding;
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding44);
		verticalStackLayout9.Children.Add(settingsNumericEntry2);
		settingsNumericEntry3.SetValue(SettingsEntryItemBase.TitleProperty, "Data Length:");
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension45.Mode = BindingMode.TwoWay;
		bindingExtension45.Path = "DataLength";
		bindingExtension45.TypedBinding = new TypedBinding<CustomizableCodingTemplate, int>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.DataLength, true) : default((int, bool)), (CustomizableCodingTemplate P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DataLength = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "DataLength")
		});
		bindingExtension45.TypedBinding.Mode = bindingExtension45.Mode;
		bindingExtension45.TypedBinding.Converter = bindingExtension45.Converter;
		bindingExtension45.TypedBinding.ConverterParameter = bindingExtension45.ConverterParameter;
		bindingExtension45.TypedBinding.StringFormat = bindingExtension45.StringFormat;
		bindingExtension45.TypedBinding.Source = bindingExtension45.Source;
		bindingExtension45.TypedBinding.UpdateSourceEventName = bindingExtension45.UpdateSourceEventName;
		bindingExtension45.TypedBinding.FallbackValue = bindingExtension45.FallbackValue;
		bindingExtension45.TypedBinding.TargetNullValue = bindingExtension45.TargetNullValue;
		BindingBase typedBinding45 = bindingExtension45.TypedBinding;
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding45);
		verticalStackLayout9.Children.Add(settingsNumericEntry3);
		settingsNumericEntry4.SetValue(SettingsEntryItemBase.TitleProperty, "Multiplier:");
		settingsNumericEntry4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 6);
		bindingExtension46.Mode = BindingMode.TwoWay;
		bindingExtension46.Path = "Multiplier";
		bindingExtension46.TypedBinding = new TypedBinding<CustomizableCodingTemplate, double>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Multiplier, true) : default((double, bool)), (CustomizableCodingTemplate P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Multiplier = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Multiplier")
		});
		bindingExtension46.TypedBinding.Mode = bindingExtension46.Mode;
		bindingExtension46.TypedBinding.Converter = bindingExtension46.Converter;
		bindingExtension46.TypedBinding.ConverterParameter = bindingExtension46.ConverterParameter;
		bindingExtension46.TypedBinding.StringFormat = bindingExtension46.StringFormat;
		bindingExtension46.TypedBinding.Source = bindingExtension46.Source;
		bindingExtension46.TypedBinding.UpdateSourceEventName = bindingExtension46.UpdateSourceEventName;
		bindingExtension46.TypedBinding.FallbackValue = bindingExtension46.FallbackValue;
		bindingExtension46.TypedBinding.TargetNullValue = bindingExtension46.TargetNullValue;
		BindingBase typedBinding46 = bindingExtension46.TypedBinding;
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding46);
		verticalStackLayout9.Children.Add(settingsNumericEntry4);
		settingsNumericEntry5.SetValue(SettingsEntryItemBase.TitleProperty, "Offset:");
		settingsNumericEntry5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 6);
		bindingExtension47.Mode = BindingMode.TwoWay;
		bindingExtension47.Path = "Offset";
		bindingExtension47.TypedBinding = new TypedBinding<CustomizableCodingTemplate, double>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Offset, true) : default((double, bool)), (CustomizableCodingTemplate P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Offset = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Offset")
		});
		bindingExtension47.TypedBinding.Mode = bindingExtension47.Mode;
		bindingExtension47.TypedBinding.Converter = bindingExtension47.Converter;
		bindingExtension47.TypedBinding.ConverterParameter = bindingExtension47.ConverterParameter;
		bindingExtension47.TypedBinding.StringFormat = bindingExtension47.StringFormat;
		bindingExtension47.TypedBinding.Source = bindingExtension47.Source;
		bindingExtension47.TypedBinding.UpdateSourceEventName = bindingExtension47.UpdateSourceEventName;
		bindingExtension47.TypedBinding.FallbackValue = bindingExtension47.FallbackValue;
		bindingExtension47.TypedBinding.TargetNullValue = bindingExtension47.TargetNullValue;
		BindingBase typedBinding47 = bindingExtension47.TypedBinding;
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding47);
		verticalStackLayout9.Children.Add(settingsNumericEntry5);
		settingsCheckBox3.SetValue(SettingsItemBase.TitleProperty, "Signed:");
		bindingExtension48.Mode = BindingMode.TwoWay;
		bindingExtension48.Path = "IsSigned";
		bindingExtension48.TypedBinding = new TypedBinding<CustomizableCodingTemplate, bool>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.IsSigned, true) : default((bool, bool)), (CustomizableCodingTemplate P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsSigned = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "IsSigned")
		});
		bindingExtension48.TypedBinding.Mode = bindingExtension48.Mode;
		bindingExtension48.TypedBinding.Converter = bindingExtension48.Converter;
		bindingExtension48.TypedBinding.ConverterParameter = bindingExtension48.ConverterParameter;
		bindingExtension48.TypedBinding.StringFormat = bindingExtension48.StringFormat;
		bindingExtension48.TypedBinding.Source = bindingExtension48.Source;
		bindingExtension48.TypedBinding.UpdateSourceEventName = bindingExtension48.UpdateSourceEventName;
		bindingExtension48.TypedBinding.FallbackValue = bindingExtension48.FallbackValue;
		bindingExtension48.TypedBinding.TargetNullValue = bindingExtension48.TargetNullValue;
		BindingBase typedBinding48 = bindingExtension48.TypedBinding;
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding48);
		verticalStackLayout9.Children.Add(settingsCheckBox3);
		settingsCheckBox4.SetValue(SettingsItemBase.TitleProperty, "Reversed byte order:");
		bindingExtension49.Mode = BindingMode.TwoWay;
		bindingExtension49.Path = "ReversedByteSet";
		bindingExtension49.TypedBinding = new TypedBinding<CustomizableCodingTemplate, bool>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ReversedByteSet, true) : default((bool, bool)), (CustomizableCodingTemplate P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ReversedByteSet = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ReversedByteSet")
		});
		bindingExtension49.TypedBinding.Mode = bindingExtension49.Mode;
		bindingExtension49.TypedBinding.Converter = bindingExtension49.Converter;
		bindingExtension49.TypedBinding.ConverterParameter = bindingExtension49.ConverterParameter;
		bindingExtension49.TypedBinding.StringFormat = bindingExtension49.StringFormat;
		bindingExtension49.TypedBinding.Source = bindingExtension49.Source;
		bindingExtension49.TypedBinding.UpdateSourceEventName = bindingExtension49.UpdateSourceEventName;
		bindingExtension49.TypedBinding.FallbackValue = bindingExtension49.FallbackValue;
		bindingExtension49.TypedBinding.TargetNullValue = bindingExtension49.TargetNullValue;
		BindingBase typedBinding49 = bindingExtension49.TypedBinding;
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding49);
		verticalStackLayout9.Children.Add(settingsCheckBox4);
		verticalStackLayout11.Children.Add(verticalStackLayout9);
		bindingExtension50.Mode = BindingMode.OneWay;
		staticResourceExtension24.Key = "EnumValueToTrueConverter";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "EnumValueToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 5];
		array30[0] = bindingExtension50;
		array30[1] = verticalStackLayout10;
		array30[2] = verticalStackLayout11;
		array30[3] = scrollView;
		array30[4] = customCodingEditor;
		object obj46;
		xamlServiceProvider27.Add(typeFromHandle27, obj46 = new SimpleValueTargetProvider(array30, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj46);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj46);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(303, 17)));
		object converter5 = staticResourceExtension51.ProvideValue(xamlServiceProvider27);
		bindingExtension50.Converter = (IValueConverter)converter5;
		bindingExtension50.ConverterParameter = "11";
		bindingExtension50.Path = "ValueType";
		bindingExtension50.TypedBinding = new TypedBinding<CustomizableCodingTemplate, AdaptationValueTypes>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.ValueType, true) : default((AdaptationValueTypes, bool)), null, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "ValueType")
		});
		bindingExtension50.TypedBinding.Mode = bindingExtension50.Mode;
		bindingExtension50.TypedBinding.Converter = bindingExtension50.Converter;
		bindingExtension50.TypedBinding.ConverterParameter = bindingExtension50.ConverterParameter;
		bindingExtension50.TypedBinding.StringFormat = bindingExtension50.StringFormat;
		bindingExtension50.TypedBinding.Source = bindingExtension50.Source;
		bindingExtension50.TypedBinding.UpdateSourceEventName = bindingExtension50.UpdateSourceEventName;
		bindingExtension50.TypedBinding.FallbackValue = bindingExtension50.FallbackValue;
		bindingExtension50.TypedBinding.TargetNullValue = bindingExtension50.TargetNullValue;
		BindingBase typedBinding50 = bindingExtension50.TypedBinding;
		verticalStackLayout10.SetBinding(VisualElement.IsVisibleProperty, typedBinding50);
		staticResourceExtension25.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array31 = new object[0 + 4];
		array31[0] = verticalStackLayout10;
		array31[1] = verticalStackLayout11;
		array31[2] = scrollView;
		array31[3] = customCodingEditor;
		object obj47;
		xamlServiceProvider28.Add(typeFromHandle28, obj47 = new SimpleValueTargetProvider(array31, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj47);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj47);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(304, 17)));
		object obj48 = staticResourceExtension52.ProvideValue(xamlServiceProvider28);
		verticalStackLayout10.SetValue(VisualElement.StyleProperty, (obj48 == null || !typeof(BindingBase).IsAssignableFrom(obj48.GetType())) ? obj48 : obj48);
		settingsNumericEntry6.SetValue(SettingsEntryItemBase.TitleProperty, "Byte number (starting from 0):");
		settingsNumericEntry6.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension51.Mode = BindingMode.TwoWay;
		bindingExtension51.Path = "StartByteId";
		bindingExtension51.TypedBinding = new TypedBinding<CustomizableCodingTemplate, int>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.StartByteId, true) : default((int, bool)), (CustomizableCodingTemplate P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StartByteId = P_1;
			}
		}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
		{
			new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "StartByteId")
		});
		bindingExtension51.TypedBinding.Mode = bindingExtension51.Mode;
		bindingExtension51.TypedBinding.Converter = bindingExtension51.Converter;
		bindingExtension51.TypedBinding.ConverterParameter = bindingExtension51.ConverterParameter;
		bindingExtension51.TypedBinding.StringFormat = bindingExtension51.StringFormat;
		bindingExtension51.TypedBinding.Source = bindingExtension51.Source;
		bindingExtension51.TypedBinding.UpdateSourceEventName = bindingExtension51.UpdateSourceEventName;
		bindingExtension51.TypedBinding.FallbackValue = bindingExtension51.FallbackValue;
		bindingExtension51.TypedBinding.TargetNullValue = bindingExtension51.TargetNullValue;
		BindingBase typedBinding51 = bindingExtension51.TypedBinding;
		settingsNumericEntry6.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding51);
		verticalStackLayout10.Children.Add(settingsNumericEntry6);
		verticalStackLayout11.Children.Add(verticalStackLayout10);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		xamlServiceProvider29.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(313, 17)));
		object obj49 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider29);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj49 == null || !typeof(BindingBase).IsAssignableFrom(obj49.GetType())) ? ((object)(bool)obj49) : obj49);
		staticResourceExtension26.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array32 = new object[0 + 5];
		array32[0] = appThemeBindingExtension;
		array32[1] = boxView;
		array32[2] = verticalStackLayout11;
		array32[3] = scrollView;
		array32[4] = customCodingEditor;
		object obj50;
		xamlServiceProvider30.Add(typeFromHandle29, obj50 = new SimpleValueTargetProvider(array32, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj50);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj50);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(316, 17)));
		object light = staticResourceExtension53.ProvideValue(xamlServiceProvider30);
		appThemeBindingExtension.Light = light;
		staticResourceExtension27.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array33 = new object[0 + 5];
		array33[0] = appThemeBindingExtension;
		array33[1] = boxView;
		array33[2] = verticalStackLayout11;
		array33[3] = scrollView;
		array33[4] = customCodingEditor;
		object obj51;
		xamlServiceProvider31.Add(typeFromHandle30, obj51 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, customCodingEditor));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj51);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj51);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(316, 17)));
		object dark = staticResourceExtension54.ProvideValue(xamlServiceProvider31);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		xamlServiceProvider32.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(316, 17)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider32);
		boxView.SetBinding(BoxView.ColorProperty, binding2);
		verticalStackLayout11.Children.Add(boxView);
		scrollView.Content = verticalStackLayout11;
		customCodingEditor.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
