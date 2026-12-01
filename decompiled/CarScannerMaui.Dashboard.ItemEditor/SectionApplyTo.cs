using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.DashboardPageTemplates;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Newtonsoft.Json;

namespace CarScannerMaui.Dashboard.ItemEditor;

[XamlFilePath("Dashboard\\ItemEditor\\SectionApplyTo.xaml")]
public class SectionApplyTo : ContentView
{
	private List<BaseDashboardPage> pages;

	private int currentPageIdx;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout layout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCopyStyle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnPasteStyle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyCurrentPage;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyToAllPages;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyToPageAllTypes;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyColorToPageAllTypes;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyColorToPage;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyColorToAllPagesSameType;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnApplyColorToAllPages;

	public SectionApplyTo(List<BaseDashboardPage> pages, int currentPageIdx)
	{
		this.pages = pages;
		this.currentPageIdx = currentPageIdx;
		InitializeComponent();
		if (string.IsNullOrEmpty(DashboardItemEditorPage.Clipboard))
		{
			btnPasteStyle.IsVisible = false;
		}
		else
		{
			btnPasteStyle.IsVisible = true;
		}
	}

	private void ElementVisible_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsVisible" && Content is VerticalStackLayout view)
		{
			view.InvalidateMeasure();
		}
	}

	private void btnApplyCurrentPage_Tapped(object sender, EventArgs e)
	{
		DashboardItemViewModel dashboardItemViewModel = BindingContext as DashboardItemViewModel;
		List<PropertyInfo> markedProperties = GetMarkedProperties<VisualStyleAttribute>(dashboardItemViewModel.Item.GetType());
		foreach (DashboardItemViewModel itemsModel in pages[currentPageIdx].ItemsModels)
		{
			if (itemsModel == BindingContext || itemsModel.ItemType != dashboardItemViewModel.ItemType)
			{
				continue;
			}
			foreach (PropertyInfo item in markedProperties)
			{
				object value = item.GetValue(dashboardItemViewModel.Item);
				itemsModel.GetType().GetProperty(item.Name)?.SetValue(itemsModel, value);
			}
		}
	}

	private void btnApplyToPageAllTypes_Tapped(object sender, EventArgs e)
	{
		DashboardItemViewModel dashboardItemViewModel = BindingContext as DashboardItemViewModel;
		List<PropertyInfo> markedProperties = GetMarkedProperties<VisualStyleAttribute>(dashboardItemViewModel.Item.GetType());
		foreach (DashboardItemViewModel itemsModel in pages[currentPageIdx].ItemsModels)
		{
			if (itemsModel == BindingContext)
			{
				continue;
			}
			itemsModel.ItemType = dashboardItemViewModel.ItemType;
			foreach (PropertyInfo item in markedProperties)
			{
				object value = item.GetValue(dashboardItemViewModel.Item);
				itemsModel.GetType().GetProperty(item.Name)?.SetValue(itemsModel, value);
			}
		}
	}

	private void btnApplyToAllPages_Tapped(object sender, EventArgs e)
	{
		DashboardItemViewModel dashboardItemViewModel = BindingContext as DashboardItemViewModel;
		List<PropertyInfo> markedProperties = GetMarkedProperties<VisualStyleAttribute>(dashboardItemViewModel.Item.GetType());
		foreach (BaseDashboardPage page in pages)
		{
			foreach (DashboardItemViewModel itemsModel in page.ItemsModels)
			{
				if (itemsModel == BindingContext || itemsModel.ItemType != dashboardItemViewModel.ItemType)
				{
					continue;
				}
				foreach (PropertyInfo item in markedProperties)
				{
					object value = item.GetValue(dashboardItemViewModel.Item);
					itemsModel.GetType().GetProperty(item.Name)?.SetValue(itemsModel, value);
				}
			}
		}
	}

	private void btnApplyColorToPageAllTypes_Tapped(object sender, EventArgs e)
	{
		DashboardItemViewModel dashboardItemViewModel = BindingContext as DashboardItemViewModel;
		List<PropertyInfo> markedProperties = GetMarkedProperties<ColorStyleAttribute>(dashboardItemViewModel.Item.GetType());
		foreach (DashboardItemViewModel itemsModel in pages[currentPageIdx].ItemsModels)
		{
			if (itemsModel == BindingContext)
			{
				continue;
			}
			foreach (PropertyInfo item in markedProperties)
			{
				object value = item.GetValue(dashboardItemViewModel.Item);
				itemsModel.GetType().GetProperty(item.Name)?.SetValue(itemsModel, value);
			}
		}
	}

	private void btnApplyColorToPage_Tapped(object sender, EventArgs e)
	{
		DashboardItemViewModel dashboardItemViewModel = BindingContext as DashboardItemViewModel;
		List<PropertyInfo> markedProperties = GetMarkedProperties<ColorStyleAttribute>(dashboardItemViewModel.Item.GetType());
		foreach (DashboardItemViewModel itemsModel in pages[currentPageIdx].ItemsModels)
		{
			if (itemsModel == BindingContext || itemsModel.ItemType != dashboardItemViewModel.ItemType)
			{
				continue;
			}
			foreach (PropertyInfo item in markedProperties)
			{
				object value = item.GetValue(dashboardItemViewModel.Item);
				itemsModel.GetType().GetProperty(item.Name)?.SetValue(itemsModel, value);
			}
		}
	}

	private void btnApplyColorToAllPagesSameType_Tapped(object sender, EventArgs e)
	{
		DashboardItemViewModel dashboardItemViewModel = BindingContext as DashboardItemViewModel;
		List<PropertyInfo> markedProperties = GetMarkedProperties<ColorStyleAttribute>(dashboardItemViewModel.Item.GetType());
		foreach (BaseDashboardPage page in pages)
		{
			foreach (DashboardItemViewModel itemsModel in page.ItemsModels)
			{
				if (itemsModel == BindingContext || itemsModel.ItemType != dashboardItemViewModel.ItemType)
				{
					continue;
				}
				foreach (PropertyInfo item in markedProperties)
				{
					object value = item.GetValue(dashboardItemViewModel.Item);
					itemsModel.GetType().GetProperty(item.Name)?.SetValue(itemsModel, value);
				}
			}
		}
	}

	private void btnApplyColorToAllPages_Tapped(object sender, EventArgs e)
	{
		DashboardItemViewModel dashboardItemViewModel = BindingContext as DashboardItemViewModel;
		List<PropertyInfo> markedProperties = GetMarkedProperties<ColorStyleAttribute>(dashboardItemViewModel.Item.GetType());
		foreach (BaseDashboardPage page in pages)
		{
			foreach (DashboardItemViewModel itemsModel in page.ItemsModels)
			{
				if (itemsModel == BindingContext)
				{
					continue;
				}
				foreach (PropertyInfo item in markedProperties)
				{
					object value = item.GetValue(dashboardItemViewModel.Item);
					itemsModel.GetType().GetProperty(item.Name)?.SetValue(itemsModel, value);
				}
			}
		}
	}

	private void btnCopyStyle_Tapped(object sender, EventArgs e)
	{
		if (BindingContext != null && BindingContext is DashboardItemViewModel dashboardItemViewModel)
		{
			DashboardItemEditorPage.Clipboard = JsonConvert.SerializeObject(dashboardItemViewModel.Item);
			btnPasteStyle.IsVisible = true;
			layout.InvalidateMeasure();
		}
	}

	private void btnPasteStyle_Tapped(object sender, EventArgs e)
	{
		if (BindingContext == null || !(BindingContext is DashboardItemViewModel dashboardItemViewModel) || string.IsNullOrEmpty(DashboardItemEditorPage.Clipboard))
		{
			return;
		}
		try
		{
			DashboardItem dashboardItem = JsonConvert.DeserializeObject<DashboardItem>(DashboardItemEditorPage.Clipboard);
			if (dashboardItem == null)
			{
				return;
			}
			List<PropertyInfo> markedProperties = GetMarkedProperties<VisualStyleAttribute>(dashboardItem.GetType());
			Type type = dashboardItemViewModel.GetType();
			foreach (PropertyInfo item in markedProperties)
			{
				type.GetProperty(item.Name)?.SetValue(dashboardItemViewModel, item.GetValue(dashboardItem));
			}
		}
		catch (Exception)
		{
		}
	}

	public static List<PropertyInfo> GetMarkedProperties<TAttr>(Type type) where TAttr : Attribute
	{
		return (from propertyInfo in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where propertyInfo.GetCustomAttributes(typeof(TAttr), inherit: false).Any((object attr) => attr.GetType() == typeof(TAttr))
			select propertyInfo).ToList();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("layout")]
	[MemberNotNull("btnCopyStyle")]
	[MemberNotNull("btnPasteStyle")]
	[MemberNotNull("btnApplyCurrentPage")]
	[MemberNotNull("btnApplyToAllPages")]
	[MemberNotNull("btnApplyToPageAllTypes")]
	[MemberNotNull("btnApplyColorToPageAllTypes")]
	[MemberNotNull("btnApplyColorToPage")]
	[MemberNotNull("btnApplyColorToAllPagesSameType")]
	[MemberNotNull("btnApplyColorToAllPages")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsButton settingsButton5 = new SettingsButton();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SettingsButton settingsButton6 = new SettingsButton();
		TranslateExtension translateExtension10 = new TranslateExtension();
		SettingsButton settingsButton7 = new SettingsButton();
		TranslateExtension translateExtension11 = new TranslateExtension();
		SettingsButton settingsButton8 = new SettingsButton();
		TranslateExtension translateExtension12 = new TranslateExtension();
		SettingsButton settingsButton9 = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		SectionApplyTo sectionApplyTo;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionApplyTo = this) ?? new NameScope());
		NameScope.SetNameScope(sectionApplyTo, nameScope);
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("layout", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "layout";
		}
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCopyStyle", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnCopyStyle";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPasteStyle", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnPasteStyle";
		}
		label3.transientNamescope = nameScope;
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyCurrentPage", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnApplyCurrentPage";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyToAllPages", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnApplyToAllPages";
		}
		settingsButton5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyToPageAllTypes", (object)settingsButton5);
		if (settingsButton5.StyleId == null)
		{
			settingsButton5.StyleId = "btnApplyToPageAllTypes";
		}
		settingsButton6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyColorToPageAllTypes", (object)settingsButton6);
		if (settingsButton6.StyleId == null)
		{
			settingsButton6.StyleId = "btnApplyColorToPageAllTypes";
		}
		settingsButton7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyColorToPage", (object)settingsButton7);
		if (settingsButton7.StyleId == null)
		{
			settingsButton7.StyleId = "btnApplyColorToPage";
		}
		settingsButton8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyColorToAllPagesSameType", (object)settingsButton8);
		if (settingsButton8.StyleId == null)
		{
			settingsButton8.StyleId = "btnApplyColorToAllPagesSameType";
		}
		settingsButton9.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyColorToAllPages", (object)settingsButton9);
		if (settingsButton9.StyleId == null)
		{
			settingsButton9.StyleId = "btnApplyColorToAllPages";
		}
		layout = verticalStackLayout;
		btnCopyStyle = settingsButton;
		btnPasteStyle = settingsButton2;
		btnApplyCurrentPage = settingsButton3;
		btnApplyToAllPages = settingsButton4;
		btnApplyToPageAllTypes = settingsButton5;
		btnApplyColorToPageAllTypes = settingsButton6;
		btnApplyColorToPage = settingsButton7;
		btnApplyColorToAllPagesSameType = settingsButton8;
		btnApplyColorToAllPages = settingsButton9;
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = verticalStackLayout;
		array[1] = sectionApplyTo;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionApplyTo));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 42)));
		object obj2 = staticResourceExtension5.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = sectionApplyTo;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionApplyTo));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 16)));
		object obj4 = staticResourceExtension6.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension.Text = "DashboardItemEditor_ApplyTo";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = label2;
		array3[1] = verticalStackLayout;
		array3[2] = sectionApplyTo;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionApplyTo));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(15, 16)));
		object obj6 = staticResourceExtension7.ProvideValue(xamlServiceProvider3);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension2.Text = "DashboardItemEditor_Clipboard";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label2);
		translateExtension3.Text = "DashboardItemEditor_CopyStyle";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsButton.Tapped += sectionApplyTo.btnCopyStyle_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension4.Text = "DashboardItemEditor_PasteStyle";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsButton2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsButton2.Tapped += sectionApplyTo.btnPasteStyle_Tapped;
		verticalStackLayout.Children.Add(settingsButton2);
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = label3;
		array4[1] = verticalStackLayout;
		array4[2] = sectionApplyTo;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionApplyTo));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 16)));
		object obj8 = staticResourceExtension8.ProvideValue(xamlServiceProvider4);
		label3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension5.Text = "DashboardItemEditor_ApplyToHeader";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label3);
		translateExtension6.Text = "DashboardItemEditor_ApplyToPage";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsButton3.Tapped += sectionApplyTo.btnApplyCurrentPage_Tapped;
		verticalStackLayout.Children.Add(settingsButton3);
		translateExtension7.Text = "DashboardItemEditor_ApplyToAllPages";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsButton4.Tapped += sectionApplyTo.btnApplyToAllPages_Tapped;
		verticalStackLayout.Children.Add(settingsButton4);
		translateExtension8.Text = "DashboardItemEditor_ApplyToPageAllTypes";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsButton5.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsButton5.Tapped += sectionApplyTo.btnApplyToPageAllTypes_Tapped;
		verticalStackLayout.Children.Add(settingsButton5);
		translateExtension9.Text = "DashboardItemEditor_ApplyColorToPageAllTypes";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsButton6.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsButton6.Tapped += sectionApplyTo.btnApplyColorToPageAllTypes_Tapped;
		verticalStackLayout.Children.Add(settingsButton6);
		translateExtension10.Text = "DashboardItemEditor_ApplyColorToPage";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsButton7.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsButton7.Tapped += sectionApplyTo.btnApplyColorToPage_Tapped;
		verticalStackLayout.Children.Add(settingsButton7);
		translateExtension11.Text = "DashboardItemEditor_ApplyColorToAllPagesSameType";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsButton8.SetBinding(SettingsItemBase.TitleProperty, binding11);
		settingsButton8.Tapped += sectionApplyTo.btnApplyColorToAllPagesSameType_Tapped;
		verticalStackLayout.Children.Add(settingsButton8);
		translateExtension12.Text = "DashboardItemEditor_ApplyColorToAllPages";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsButton9.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsButton9.Tapped += sectionApplyTo.btnApplyColorToAllPages_Tapped;
		verticalStackLayout.Children.Add(settingsButton9);
		sectionApplyTo.SetValue(ContentView.ContentProperty, verticalStackLayout);
	}
}
