using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CarScannerMaui.Controls;
using CommunityToolkit.Maui.Extensions;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.DriveCyclesV2;

[XamlFilePath("DriveCyclesV2\\DateTimeIntervalSelectorPopup.xaml")]
public class DateTimeIntervalSelectorPopup : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private DatePicker dateStart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private TimePicker timeStart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private DatePicker dateFinish;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private TimePicker timeFinish;

	public event EventHandler<(DateTime, DateTime)> PeriodSelected;

	public DateTimeIntervalSelectorPopup(DateTime startDate, DateTime currentFrom, DateTime currentTo)
	{
		InitializeComponent();
		dateStart.MinimumDate = new DateTime(startDate.Ticks);
		dateStart.MaximumDate = DateTime.Now;
		timeStart.Time = TimeSpan.Zero;
		dateFinish.MinimumDate = new DateTime(startDate.Ticks);
		dateFinish.MaximumDate = DateTime.Now;
		timeFinish.Time = new TimeSpan(23, 59, 0);
		dateStart.Date = currentFrom.Date;
		dateFinish.Date = currentTo.Date;
	}

	private void SettingsButton_Tapped(object sender, EventArgs e)
	{
		DateTime dateTime = dateStart.Date.Value;
		DateTime dateTime2 = dateFinish.Date.Value;
		TimeSpan timeSpan = timeStart.Time.Value;
		TimeSpan timeSpan2 = timeFinish.Time.Value;
		if (dateTime > dateTime2)
		{
			DateTime dateTime3 = dateTime;
			dateTime = dateTime2;
			dateTime2 = dateTime3;
		}
		if (dateTime == dateTime2 && timeSpan > timeSpan2)
		{
			TimeSpan timeSpan3 = timeSpan;
			timeSpan = timeSpan2;
			timeSpan2 = timeSpan3;
		}
		DateTime item = new DateTime(dateTime.Date.Ticks + timeSpan.Ticks);
		DateTime item2 = new DateTime(dateTime2.Date.Ticks + timeSpan2.Ticks);
		PeriodSelected?.Invoke(this, (item, item2));
		App.GetCurrentPage()?.ClosePopupAsync();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("dateStart")]
	[MemberNotNull("timeStart")]
	[MemberNotNull("dateFinish")]
	[MemberNotNull("timeFinish")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		DatePicker datePicker = new DatePicker();
		TimePicker timePicker = new TimePicker();
		HorizontalStackLayout horizontalStackLayout = new HorizontalStackLayout();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label2 = new Label();
		DatePicker datePicker2 = new DatePicker();
		TimePicker timePicker2 = new TimePicker();
		HorizontalStackLayout horizontalStackLayout2 = new HorizontalStackLayout();
		TranslateExtension translateExtension3 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		DateTimeIntervalSelectorPopup dateTimeIntervalSelectorPopup;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dateTimeIntervalSelectorPopup = this) ?? new NameScope());
		NameScope.SetNameScope(dateTimeIntervalSelectorPopup, nameScope);
		verticalStackLayout.transientNamescope = nameScope;
		horizontalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		datePicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("dateStart", (object)datePicker);
		if (datePicker.StyleId == null)
		{
			datePicker.StyleId = "dateStart";
		}
		timePicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("timeStart", (object)timePicker);
		if (timePicker.StyleId == null)
		{
			timePicker.StyleId = "timeStart";
		}
		horizontalStackLayout2.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		datePicker2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("dateFinish", (object)datePicker2);
		if (datePicker2.StyleId == null)
		{
			datePicker2.StyleId = "dateFinish";
		}
		timePicker2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("timeFinish", (object)timePicker2);
		if (timePicker2.StyleId == null)
		{
			timePicker2.StyleId = "timeFinish";
		}
		settingsButton.transientNamescope = nameScope;
		dateStart = datePicker;
		timeStart = timePicker;
		dateFinish = datePicker2;
		timeFinish = timePicker2;
		staticResourceExtension.Key = "LightNavBarBackground";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "LightNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = appThemeBindingExtension;
		array[1] = dateTimeIntervalSelectorPopup;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[3] { nameScope, nameScope, nameScope }, dateTimeIntervalSelectorPopup));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(8, 5)));
		object light = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Light = light;
		staticResourceExtension2.Key = "DarkNavBarBackground";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "DarkNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 2];
		array2[0] = appThemeBindingExtension;
		array2[1] = dateTimeIntervalSelectorPopup;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[3] { nameScope, nameScope, nameScope }, dateTimeIntervalSelectorPopup));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(8, 5)));
		object dark = staticResourceExtension5.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(dateTimeIntervalSelectorPopup, VisualElement.BackgroundProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(8, 5)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		dateTimeIntervalSelectorPopup.SetBinding(VisualElement.BackgroundProperty, binding);
		verticalStackLayout.SetValue(View.MarginProperty, new Thickness(10.0));
		verticalStackLayout.SetValue(StackBase.SpacingProperty, 4.0);
		horizontalStackLayout.SetValue(StackBase.SpacingProperty, 4.0);
		translateExtension.Text = "TripsPage_CustomPeriodStart";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout.Children.Add(label);
		datePicker.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout.Children.Add(datePicker);
		timePicker.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout.Children.Add(timePicker);
		verticalStackLayout.Children.Add(horizontalStackLayout);
		horizontalStackLayout2.SetValue(StackBase.SpacingProperty, 4.0);
		translateExtension2.Text = "TripsPage_CustomPeriodFinish";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding3);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout2.Children.Add(label2);
		datePicker2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout2.Children.Add(datePicker2);
		timePicker2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout2.Children.Add(timePicker2);
		verticalStackLayout.Children.Add(horizontalStackLayout2);
		translateExtension3.Text = "common_Apply";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding4);
		staticResourceExtension3.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = settingsButton;
		array3[1] = verticalStackLayout;
		array3[2] = dateTimeIntervalSelectorPopup;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dateTimeIntervalSelectorPopup));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 13)));
		object obj4 = staticResourceExtension6.ProvideValue(xamlServiceProvider4);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		settingsButton.Tapped += dateTimeIntervalSelectorPopup.SettingsButton_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		dateTimeIntervalSelectorPopup.SetValue(ContentView.ContentProperty, verticalStackLayout);
	}
}
