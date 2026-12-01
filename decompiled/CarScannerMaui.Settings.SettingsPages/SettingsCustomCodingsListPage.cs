using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using CarScannerMaui.Coding;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml")]
public class SettingsCustomCodingsListPage : ContentPage
{
	private volatile bool wasLoaded;

	private volatile bool loadStarted;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnImportFromFile;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnExportAsFile;

	public CustomCodingsListViewModel Model { get; private set; }

	public SettingsCustomCodingsListPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 14);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_CustomCodings");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 36);
			InitializeComponent();
			ToolbarItems.Add(new ToolbarItem("", "toolbar_add.png", () =>
			{
				AddNewCustomCoding();
			}));
			ToolbarItems.Add(new ToolbarItem("", "toolbar_recycle.png", () =>
			{
				DeleteAllCustomCoding();
			}));
			Model = new CustomCodingsListViewModel();
			Model.Load();
			cv.ItemsSource = Model;
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		if (!wasLoaded)
		{
			return;
		}
		base.OnSizeAllocated(width, height);
		cv.InvalidateMeasure();
		foreach (SettingsAction item in cv.GetVisualTreeDescendants().OfType<SettingsAction>())
		{
			item.InvalidateMeasure();
		}
	}

	private async void DeleteAllCustomCoding()
	{
		if (await DisplayAlert("Delete ALL codings?", "", "OK", Translate.GetString("common_Cancel")))
		{
			Model.Clear();
			Model.Save();
		}
	}

	private void AddNewCustomCoding()
	{
		CustomizableCodingTemplate item = new CustomizableCodingTemplate
		{
			Name = "New coding"
		};
		Model.Add(item);
		Model.Save();
	}

	private async void SettingsAction_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsAction_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 89);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: CustomizableCodingTemplate bindingContext })
		{
			await AppNavigation.GoToAsync(AppRoutes.Settings.CustomCodingEditor, new CustomCodingEditorNavigationArgs(Model, bindingContext));
		}
	}

	private async void SettingsAction_LongPressed(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsAction_LongPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 98);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext } && bindingContext is CustomizableCodingTemplate coding)
		{
			string del = Translate.GetString("common_Delete");
			if (await this.DisplayActionSheetCustom(del) == del)
			{
				Model.Remove(coding);
				Model.Save();
			}
		}
	}

	private async void btnImportFromFile_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnImportFromFile_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 113);
		try
		{
			FileResult fileResult = await FilePicker.PickAsync();
			if (fileResult == null || !fileResult.FileName.EndsWith("csc", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			using Stream stream = await fileResult.OpenReadAsync();
			using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			foreach (CustomizableCodingTemplate item in JsonConvert.DeserializeObject<List<CustomizableCodingTemplate>>(streamReader.ReadToEnd()))
			{
				Model.Add(item);
			}
			Model.Save();
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log(ex.ToString(), "btnImportFromFile_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 140);
		}
	}

	private async void btnExportAsFile_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnExportAsFile_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 146);
		string cacheDirectory = FileSystem.CacheDirectory;
		string path = "customcodings.csc";
		string text = Path.Combine(cacheDirectory, path);
		string value = JsonConvert.SerializeObject(Model);
		try
		{
			using StreamWriter streamWriter = new StreamWriter(text, append: false, Encoding.UTF8);
			streamWriter.WriteLine(value);
			streamWriter.Flush();
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log(ex.ToString(), "btnExportAsFile_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 162);
		}
		try
		{
			await Share.RequestAsync(new ShareFileRequest
			{
				Title = "Custom Codings",
				File = new ShareFile(text)
			});
		}
		catch (Exception ex2)
		{
			LifecycleLogger.Log(ex2.ToString(), "btnExportAsFile_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsCustomCodingsListPage.xaml.cs", 175);
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("cv")]
	[MemberNotNull("btnImportFromFile")]
	[MemberNotNull("btnExportAsFile")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension3 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		Grid grid = new Grid();
		Grid grid2 = new Grid();
		SettingsCustomCodingsListPage settingsCustomCodingsListPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsCustomCodingsListPage = this) ?? new NameScope());
		NameScope.SetNameScope(settingsCustomCodingsListPage, nameScope);
		((INameScope)nameScope).RegisterName("me", (object)settingsCustomCodingsListPage);
		if (settingsCustomCodingsListPage.StyleId == null)
		{
			settingsCustomCodingsListPage.StyleId = "me";
		}
		grid2.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		grid.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnImportFromFile", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnImportFromFile";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnExportAsFile", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnExportAsFile";
		}
		me = settingsCustomCodingsListPage;
		cv = collectionView;
		btnImportFromFile = settingsButton;
		btnExportAsFile = settingsButton2;
		translateExtension.Text = "settingsRoot_CustomCodings";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsCustomCodingsListPage.SetBinding(Page.TitleProperty, binding);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(Grid.RowProperty, 0);
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = collectionView;
		array[1] = grid2;
		array[2] = settingsCustomCodingsListPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, View.MarginProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsCustomCodingsListPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 13)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		collectionView.SetValue(View.MarginProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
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
		object[] array2 = new object[0 + 4];
		array2[0] = dataTemplate;
		array2[1] = collectionView;
		array2[2] = grid2;
		array2[3] = settingsCustomCodingsListPage;
		object[] parentValues = array2;
		SettingsCustomCodingsListPage root = settingsCustomCodingsListPage;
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
			BindingExtension bindingExtension = new BindingExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			SettingsAction settingsAction = new SettingsAction();
			NameScope value = new NameScope();
			NameScope.SetNameScope(settingsAction, value);
			bindingExtension.Path = "Name";
			bindingExtension.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Name = P_1;
				}
			}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
			{
				new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Name")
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
			settingsAction.SetBinding(SettingsItemBase.TitleProperty, typedBinding);
			settingsAction.SetValue(View.MarginProperty, new Thickness(0.0, 3.0));
			bindingExtension2.Path = "Description";
			bindingExtension2.TypedBinding = new TypedBinding<CustomizableCodingTemplate, string>((CustomizableCodingTemplate P_0) => (P_0 != null) ? (P_0.Description, true) : default((string, bool)), (CustomizableCodingTemplate P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Description = P_1;
				}
			}, new Tuple<Func<CustomizableCodingTemplate, object>, string>[1]
			{
				new Tuple<Func<CustomizableCodingTemplate, object>, string>((CustomizableCodingTemplate P_0) => P_0, "Description")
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
			settingsAction.SetBinding(SettingsItemBase.DescriptionProperty, typedBinding2);
			settingsAction.LongPressed += root.SettingsAction_LongPressed;
			settingsAction.Tapped += root.SettingsAction_Tapped;
			return settingsAction;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid2.Children.Add(collectionView);
		grid.SetValue(Grid.RowProperty, 1);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		translateExtension2.Text = "common_Import";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsButton.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension2.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = settingsButton;
		array3[1] = grid;
		array3[2] = grid2;
		array3[3] = settingsCustomCodingsListPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsCustomCodingsListPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 17)));
		object obj4 = staticResourceExtension5.ProvideValue(xamlServiceProvider2);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		settingsButton.Tapped += settingsCustomCodingsListPage.btnImportFromFile_Tapped;
		grid.Children.Add(settingsButton);
		translateExtension3.Text = "common_Export";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsButton2.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension3.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = settingsButton2;
		array4[1] = grid;
		array4[2] = grid2;
		array4[3] = settingsCustomCodingsListPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsCustomCodingsListPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 17)));
		object obj6 = staticResourceExtension6.ProvideValue(xamlServiceProvider3);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton2.Tapped += settingsCustomCodingsListPage.btnExportAsFile_Tapped;
		grid.Children.Add(settingsButton2);
		grid2.Children.Add(grid);
		settingsCustomCodingsListPage.SetValue(ContentPage.ContentProperty, grid2);
	}
}
