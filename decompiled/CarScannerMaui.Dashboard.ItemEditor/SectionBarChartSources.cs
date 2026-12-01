using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.ViewModels;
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

[XamlFilePath("Dashboard\\ItemEditor\\SectionBarChartSources.xaml")]
public class SectionBarChartSources : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSelectSensor;

	public SectionBarChartSources()
	{
		InitializeComponent();
	}

	private async void btnSelectSensor_Tapped(object sender, EventArgs e)
	{
		if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext }) || !(bindingContext is DashboardItemViewModel { LiveDataModels: var liveDataModels } dashVm))
		{
			return;
		}
		List<IPID> list = await PIDSelector.SelectMultiplePIDsAsync(liveDataModels.Select((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.SelectedPID).ToList(), (PID pID) => pID is IPIDFloatValue, 1000);
		if (list == null)
		{
			return;
		}
		dashVm.LiveDataModels.Clear();
		foreach (IPID item in list)
		{
			dashVm.LiveDataModels.Add(new LiveDataChartModelV2
			{
				SelectedPID = item
			});
		}
		if (dashVm.LiveDataModels.Count == 0)
		{
			dashVm.LiveDataModels.Add(new LiveDataChartModelV2
			{
				SelectedPID = PID.Empty
			});
		}
		else
		{
			List<LiveDataChartModelV2> source = dashVm.LiveDataModels.Where((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.SelectedPID != null && double.IsFinite(liveDataChartModelV.SelectedPID.Maximum)).ToList();
			double maximum = source.Max((LiveDataChartModelV2 lvm) => lvm.SelectedPID.Maximum);
			double minimum = source.Min((LiveDataChartModelV2 lvm) => lvm.SelectedPID.Minimum);
			dashVm.Minimum = minimum;
			dashVm.Maximum = maximum;
		}
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("btnSelectSensor")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension2 = new TranslateExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		SectionBarChartSources sectionBarChartSources;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionBarChartSources = this) ?? new NameScope());
		NameScope.SetNameScope(sectionBarChartSources, nameScope);
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSelectSensor", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnSelectSensor";
		}
		btnSelectSensor = settingsButton;
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = verticalStackLayout;
		array[1] = sectionBarChartSources;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionBarChartSources));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 26)));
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
		array2[2] = sectionBarChartSources;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionBarChartSources));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(11, 16)));
		object obj4 = staticResourceExtension4.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension.Text = "DashboardItemEditor_Sensor";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout.Children.Add(label);
		translateExtension2.Text = "DashboardItemEditor_SelectMultiple";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding2);
		translateExtension3.Text = "DashboardItemEditor_TapToSelectSensor";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.DescriptionProperty, binding3);
		settingsButton.SetValue(SettingsItemBase.DescriptionAlignmentProperty, TextAlignment.Center);
		settingsButton.Tapped += sectionBarChartSources.btnSelectSensor_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		sectionBarChartSources.SetValue(ContentView.ContentProperty, verticalStackLayout);
	}
}
