using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.InApp;

[XamlFilePath("InApp\\PageEULA.xaml")]
public class PageEULA : ContentPage
{
	private bool eulaUpdated;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbEULA;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame eulaActivityFrame;

	public PageEULA()
	{
		InitializeComponent();
		if (PlatformHelper.AppMarket == Markets.RUS)
		{
			if (!eulaUpdated)
			{
				SetEULARus();
			}
		}
		else if (PlatformHelper.AppMarket == Markets.Rustore)
		{
			if (!eulaUpdated)
			{
				SetEULARustore();
			}
		}
		else
		{
			lbEULA.Text = string.Format(Translate.GetString("welcome_EULA"), PlatformHelper.AppMarketTitle);
		}
	}

	private async void SetEULARustore()
	{
		LifecycleLogger.LogFire("SetEULARustore", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\PageEULA.xaml.cs", 37);
		eulaActivityFrame.IsVisible = true;
		lbEULA.Text = "";
		string text = await HttpDownloader.Get("https://www.carscanner.info/eula_rustore.txt");
		if (!string.IsNullOrEmpty(text))
		{
			lbEULA.Text = text;
			eulaUpdated = true;
		}
		else
		{
			using StreamReader streamReader = new StreamReader(await FileSystem.Current.OpenAppPackageFileAsync("rustore_eula.txt"));
			byte[] bytes = Convert.FromBase64String(streamReader.ReadToEnd().Trim());
			string text2 = Encoding.UTF8.GetString(bytes);
			lbEULA.Text = text2;
		}
		eulaActivityFrame.IsVisible = false;
	}

	private async void SetEULARus()
	{
		LifecycleLogger.LogFire("SetEULARus", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\InApp\\PageEULA.xaml.cs", 63);
		eulaActivityFrame.IsVisible = true;
		lbEULA.Text = "";
		string text = await HttpDownloader.Get("https://ru.carscanner.info/eula_ru.txt");
		if (!string.IsNullOrEmpty(text))
		{
			lbEULA.Text = text;
			eulaUpdated = true;
		}
		else
		{
			using StreamReader streamReader = new StreamReader(await FileSystem.Current.OpenAppPackageFileAsync("rus_eula.txt"));
			byte[] bytes = Convert.FromBase64String(streamReader.ReadToEnd().Trim());
			string text2 = Encoding.UTF8.GetString(bytes);
			lbEULA.Text = text2;
		}
		eulaActivityFrame.IsVisible = false;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("lbEULA")]
	[MemberNotNull("eulaActivityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		ScrollView scrollView = new ScrollView();
		PageEULA pageEULA;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(pageEULA = this) ?? new NameScope());
		NameScope.SetNameScope(pageEULA, nameScope);
		scrollView.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbEULA", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lbEULA";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("eulaActivityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "eulaActivityFrame";
		}
		lbEULA = label;
		eulaActivityFrame = activityFrame;
		translateExtension.Text = "welcome_EULA_Title";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		pageEULA.SetBinding(Page.TitleProperty, binding);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = label;
		array[1] = grid;
		array[2] = scrollView;
		array[3] = pageEULA;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Label.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, pageEULA));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 17)));
		object obj2 = staticResourceExtension2.ProvideValue(xamlServiceProvider);
		label.SetValue(Label.FontSizeProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
		translateExtension2.Text = "welcome_EULA";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		grid.Children.Add(label);
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		scrollView.Content = grid;
		pageEULA.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
