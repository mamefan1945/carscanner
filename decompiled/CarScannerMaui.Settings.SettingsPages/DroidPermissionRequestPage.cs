using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\DroidPermissionRequestPage.xaml")]
public class DroidPermissionRequestPage : ContentPage
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private PermissionsRequestControl permissionsUC;

	public DroidPermissionRequestPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\DroidPermissionRequestPage.xaml.cs", 7);
		InitializeComponent();
	}

	private async void permissionsUC_NextClicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("permissionsUC_NextClicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\DroidPermissionRequestPage.xaml.cs", 13);
		try
		{
			if (Navigation.ModalStack.Contains(this))
			{
				await (Shell.Current?.Navigation?.PopModalAsync());
			}
			else
			{
				await (Shell.Current?.Navigation?.PopAsync());
			}
		}
		catch (Exception)
		{
		}
	}

	private void ContentPage_Appearing(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ContentPage_Appearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\DroidPermissionRequestPage.xaml.cs", 33);
		permissionsUC.AndroidUpdatePermissionsStatus();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("permissionsUC")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		PermissionsRequestControl permissionsRequestControl = new PermissionsRequestControl();
		DroidPermissionRequestPage droidPermissionRequestPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(droidPermissionRequestPage = this) ?? new NameScope());
		NameScope.SetNameScope(droidPermissionRequestPage, nameScope);
		permissionsRequestControl.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("permissionsUC", (object)permissionsRequestControl);
		if (permissionsRequestControl.StyleId == null)
		{
			permissionsRequestControl.StyleId = "permissionsUC";
		}
		permissionsUC = permissionsRequestControl;
		translateExtension.Text = "common_AppPermissions";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		droidPermissionRequestPage.SetBinding(Page.TitleProperty, binding);
		droidPermissionRequestPage.Appearing += droidPermissionRequestPage.ContentPage_Appearing;
		permissionsRequestControl.NextClicked += droidPermissionRequestPage.permissionsUC_NextClicked;
		droidPermissionRequestPage.SetValue(ContentPage.ContentProperty, permissionsRequestControl);
	}
}
