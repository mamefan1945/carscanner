using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings.SettingsPages;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Dashboard.ItemEditor;

[XamlFilePath("Dashboard\\ItemEditor\\SectionSingleDataSource.xaml")]
public class SectionSingleDataSource : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSelectSensor;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnSensorProperties;

	public SectionSingleDataSource()
	{
		InitializeComponent();
	}

	private async void btnSelectSensor_Tapped(object sender, EventArgs e)
	{
		if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext }) || !(bindingContext is DashboardItemViewModel dashVm))
		{
			return;
		}
		IPID iPID = null;
		switch (dashVm.ItemType)
		{
		case DashboardItemTypes.Chart:
		case DashboardItemTypes.Gauge:
		case DashboardItemTypes.LinearGauge:
		case DashboardItemTypes.MultiPidBarChart:
		case DashboardItemTypes.ColorIndicator:
			iPID = await PIDSelector.SelectPIDAsync(dashVm.FirstLiveDataModel.SelectedPID, (PID pID) => pID is IPIDFloatValue);
			break;
		case DashboardItemTypes.Action:
			iPID = await PIDSelector.SelectPIDAsync(dashVm.FirstLiveDataModel.SelectedPID, (PID pID) => pID is CustomPID customPID2 && customPID2.IsAction);
			break;
		case DashboardItemTypes.TextVertical:
		case DashboardItemTypes.TextHorizontal:
			iPID = await PIDSelector.SelectPIDAsync(dashVm.FirstLiveDataModel.SelectedPID, (PID pID) => !(pID is CustomPID customPID2) || !customPID2.IsAction);
			break;
		case DashboardItemTypes.EmptyPlace:
			iPID = await PIDSelector.SelectPIDAsync(dashVm.FirstLiveDataModel.SelectedPID);
			break;
		}
		if (iPID == null)
		{
			return;
		}
		dashVm.FirstLiveDataModel.SelectedPID = iPID;
		dashVm.CustomName = iPID.ShortName;
		dashVm.Minimum = iPID.Minimum;
		dashVm.Maximum = iPID.Maximum;
		if (dashVm.ItemType == DashboardItemTypes.EmptyPlace)
		{
			if (iPID is CustomPID { IsAction: not false })
			{
				dashVm.ItemType = DashboardItemTypes.Action;
			}
			else
			{
				dashVm.ItemType = DashboardItemTypes.TextVertical;
			}
		}
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private async void btnSensorProperties_Tapped(object sender, EventArgs e)
	{
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: DashboardItemViewModel bindingContext })
		{
			if (bindingContext.FirstLiveDataModel.SelectedPID == null || bindingContext.FirstLiveDataModel.SelectedPID == PID.Empty || !(bindingContext.FirstLiveDataModel.SelectedPID is CustomPID customPID) || !CustomPIDViewModel.CurrentCustom.PidCollection.Contains(customPID))
			{
				await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsPidOverridePage, new SettingsPidOverrideNavigationArgs(bindingContext.FirstLiveDataModel.SelectedPID));
			}
			else
			{
				await AppNavigation.GoToAsync(AppRoutes.Settings.CustomPIDEditor, new CustomPidEditorNavigationArgs(customPID));
			}
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("btnSelectSensor")]
	[MemberNotNull("btnSensorProperties")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		BindingExtension bindingExtension = new BindingExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		SectionSingleDataSource sectionSingleDataSource;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionSingleDataSource = this) ?? new NameScope());
		NameScope.SetNameScope(sectionSingleDataSource, nameScope);
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSelectSensor", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnSelectSensor";
		}
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSensorProperties", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnSensorProperties";
		}
		btnSelectSensor = settingsButton;
		btnSensorProperties = settingsAction;
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = verticalStackLayout;
		array[1] = sectionSingleDataSource;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionSingleDataSource));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(11, 26)));
		object obj2 = staticResourceExtension3.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = sectionSingleDataSource;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionSingleDataSource));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(12, 16)));
		object obj4 = staticResourceExtension4.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension.Text = "DashboardItemEditor_Sensor";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout.Children.Add(label);
		bindingExtension.Path = "FirstLiveDataModel.Name";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj5 = P_0;
			if (obj5 != null)
			{
				obj5 = ((DashboardItemViewModel)obj5).FirstLiveDataModel;
				if (obj5 != null)
				{
					return (((LiveDataBaseModel)obj5).Name, true);
				}
			}
			return ((string, bool))default;
		}, null, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "Name")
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
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, typedBinding);
		translateExtension2.Text = "DashboardItemEditor_TapToSelectSensor";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.DescriptionProperty, binding2);
		settingsButton.SetValue(SettingsItemBase.DescriptionAlignmentProperty, TextAlignment.Center);
		settingsButton.Tapped += sectionSingleDataSource.btnSelectSensor_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension3.Text = "DashboardItemEditor_ChangeSensorProperties";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsAction.Tapped += sectionSingleDataSource.btnSensorProperties_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		sectionSingleDataSource.SetValue(ContentView.ContentProperty, verticalStackLayout);
	}
}
