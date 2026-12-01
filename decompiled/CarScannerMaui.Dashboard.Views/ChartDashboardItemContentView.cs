using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Controls.FastChart;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.ViewModels;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Converters;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.Views;

[XamlFilePath("Dashboard\\Views\\ChartDashboardItemContentView.xaml")]
public class ChartDashboardItemContentView : ContentView
{
	private sealed class MultiValueLabelPresenter
	{
		private readonly Label _label;

		private readonly FormattedString _formattedString = new FormattedString();

		private readonly List<ModelSpans> _spans = new List<ModelSpans>();

		private Span? _commonUnitsSpan;

		private Span? _commonUnitsSpaceSpan;

		public MultiValueLabelPresenter(Label label)
		{
			_label = label;
			_label.FormattedText = _formattedString;
		}

		public void Clear()
		{
			_formattedString.Spans.Clear();
			_spans.Clear();
			_commonUnitsSpan = null;
			_commonUnitsSpaceSpan = null;
		}

		public void Rebuild(DashboardItemViewModel vm, bool allUnitsSame, string commonUnits)
		{
			_formattedString.Spans.Clear();
			_spans.Clear();
			_commonUnitsSpan = null;
			_commonUnitsSpaceSpan = null;
			bool flag = IsVisibleFontSize(vm.ValueFontSize);
			bool flag2 = IsVisibleFontSize(vm.UnitsFontSize);
			if (!flag && !flag2)
			{
				return;
			}
			for (int num = 0; num < vm.LiveDataModels.Count; num++)
			{
				LiveDataChartModelV2 liveDataChartModelV = vm.LiveDataModels[num];
				if (!flag && (!flag2 || allUnitsSame || string.IsNullOrEmpty(liveDataChartModelV.Units)))
				{
					_spans.Add(new ModelSpans(liveDataChartModelV, null, null));
					continue;
				}
				if (_formattedString.Spans.Count > 0)
				{
					AddSeparator(vm, flag);
				}
				Span span = null;
				Span span2 = null;
				if (flag)
				{
					span = new Span
					{
						Text = (liveDataChartModelV.TextValue ?? string.Empty),
						TextColor = liveDataChartModelV.ItemColor,
						FontSize = vm.ValueFontSize,
						FontFamily = vm.ValueFontFamily,
						FontAttributes = vm.ValueFontAttributes
					};
					_formattedString.Spans.Add(span);
				}
				if (flag2 && !allUnitsSame && !string.IsNullOrEmpty(liveDataChartModelV.Units))
				{
					span2 = new Span
					{
						Text = (flag ? (" " + liveDataChartModelV.Units) : liveDataChartModelV.Units),
						TextColor = liveDataChartModelV.ItemColor,
						FontSize = vm.UnitsFontSize,
						FontFamily = vm.UnitsFontFamily,
						FontAttributes = vm.UnitsFontAttributes
					};
					_formattedString.Spans.Add(span2);
				}
				_spans.Add(new ModelSpans(liveDataChartModelV, span, span2));
			}
			if ((allUnitsSame & flag2) && !string.IsNullOrEmpty(commonUnits))
			{
				if (_formattedString.Spans.Count > 0)
				{
					_commonUnitsSpaceSpan = new Span
					{
						Text = " ",
						TextColor = vm.UnitsTextColor,
						FontSize = vm.UnitsFontSize,
						FontFamily = vm.UnitsFontFamily,
						FontAttributes = vm.UnitsFontAttributes
					};
					_formattedString.Spans.Add(_commonUnitsSpaceSpan);
				}
				_commonUnitsSpan = new Span
				{
					Text = commonUnits,
					TextColor = vm.UnitsTextColor,
					FontSize = vm.UnitsFontSize,
					FontFamily = vm.UnitsFontFamily,
					FontAttributes = vm.UnitsFontAttributes
				};
				_formattedString.Spans.Add(_commonUnitsSpan);
			}
		}

		private static bool IsVisibleFontSize(double fontSize)
		{
			if (double.IsFinite(fontSize))
			{
				return fontSize > 0.0;
			}
			return false;
		}

		private void AddSeparator(DashboardItemViewModel vm, bool useValueStyle)
		{
			_formattedString.Spans.Add(new Span
			{
				Text = " / ",
				TextColor = vm.UnitsTextColor,
				FontSize = (useValueStyle ? vm.ValueFontSize : vm.UnitsFontSize),
				FontFamily = (useValueStyle ? vm.ValueFontFamily : vm.UnitsFontFamily),
				FontAttributes = (useValueStyle ? vm.ValueFontAttributes : vm.UnitsFontAttributes)
			});
		}

		public void UpdateModelTextValue(LiveDataChartModelV2 model)
		{
			for (int num = 0; num < _spans.Count; num++)
			{
				ModelSpans modelSpans = _spans[num];
				if (modelSpans.Model != model)
				{
					continue;
				}
				if (modelSpans.ValueSpan != null)
				{
					string text = model.TextValue ?? string.Empty;
					if (modelSpans.ValueSpan.Text != text)
					{
						modelSpans.ValueSpan.Text = text;
					}
				}
				break;
			}
		}

		public void UpdateModelColor(LiveDataChartModelV2 model)
		{
			for (int num = 0; num < _spans.Count; num++)
			{
				ModelSpans modelSpans = _spans[num];
				if (modelSpans.Model == model)
				{
					if (modelSpans.ValueSpan != null)
					{
						modelSpans.ValueSpan.TextColor = model.ItemColor;
					}
					if (modelSpans.UnitsSpan != null)
					{
						modelSpans.UnitsSpan.TextColor = model.ItemColor;
					}
					break;
				}
			}
		}

		public void UpdateStyles(DashboardItemViewModel vm)
		{
			foreach (ModelSpans span in _spans)
			{
				if (span.ValueSpan != null)
				{
					span.ValueSpan.FontSize = vm.ValueFontSize;
					span.ValueSpan.FontFamily = vm.ValueFontFamily;
					span.ValueSpan.FontAttributes = vm.ValueFontAttributes;
				}
				if (span.UnitsSpan != null)
				{
					span.UnitsSpan.FontSize = vm.UnitsFontSize;
					span.UnitsSpan.FontFamily = vm.UnitsFontFamily;
					span.UnitsSpan.FontAttributes = vm.UnitsFontAttributes;
				}
			}
			if (_commonUnitsSpaceSpan != null)
			{
				_commonUnitsSpaceSpan.TextColor = vm.UnitsTextColor;
				_commonUnitsSpaceSpan.FontSize = vm.UnitsFontSize;
				_commonUnitsSpaceSpan.FontFamily = vm.UnitsFontFamily;
				_commonUnitsSpaceSpan.FontAttributes = vm.UnitsFontAttributes;
			}
			if (_commonUnitsSpan != null)
			{
				_commonUnitsSpan.TextColor = vm.UnitsTextColor;
				_commonUnitsSpan.FontSize = vm.UnitsFontSize;
				_commonUnitsSpan.FontFamily = vm.UnitsFontFamily;
				_commonUnitsSpan.FontAttributes = vm.UnitsFontAttributes;
			}
		}
	}

	private sealed record ModelSpans(LiveDataChartModelV2 Model, Span? ValueSpan, Span? UnitsSpan);

	private ChartItemTypes _currentChartType;

	private DashboardItemViewModel? _vm;

	private readonly List<MultiValueLabelPresenter> _multiValueLabels = new List<MultiValueLabelPresenter>();

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid topTitleValueGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbUnits;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label topMultiValueLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private FastLineChart Chart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label centerMultiValueLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid bottomTitleValueGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label bottomMultiValueLabel;

	public ChartDashboardItemContentView()
	{
		InitializeComponent();
		FlowDirection flowDirection = App.GetFlowDirection();
		if (topTitleValueGrid.FlowDirection != flowDirection)
		{
			topTitleValueGrid.FlowDirection = flowDirection;
		}
		if (bottomTitleValueGrid.FlowDirection != flowDirection)
		{
			bottomTitleValueGrid.FlowDirection = flowDirection;
		}
		_multiValueLabels.Add(new MultiValueLabelPresenter(topMultiValueLabel));
		_multiValueLabels.Add(new MultiValueLabelPresenter(centerMultiValueLabel));
		_multiValueLabels.Add(new MultiValueLabelPresenter(bottomMultiValueLabel));
	}

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		DetachVm();
		_vm = BindingContext as DashboardItemViewModel;
		if (_vm != null)
		{
			_vm.PropertyChanged += Vm_PropertyChanged;
			if (_vm.LiveDataModels != null)
			{
				_vm.LiveDataModels.CollectionChanged += LiveDataModels_CollectionChanged;
				foreach (LiveDataChartModelV2 liveDataModel in _vm.LiveDataModels)
				{
					AttachModel(liveDataModel);
				}
			}
		}
		RebuildMultiValueLabels();
	}

	private void DetachVm()
	{
		if (_vm == null)
		{
			return;
		}
		_vm.PropertyChanged -= Vm_PropertyChanged;
		if (_vm.LiveDataModels != null)
		{
			_vm.LiveDataModels.CollectionChanged -= LiveDataModels_CollectionChanged;
			foreach (LiveDataChartModelV2 liveDataModel in _vm.LiveDataModels)
			{
				DetachModel(liveDataModel);
			}
		}
		_vm = null;
	}

	private void LiveDataModels_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (LiveDataChartModelV2 oldItem in e.OldItems)
			{
				DetachModel(oldItem);
			}
		}
		if (e.NewItems != null)
		{
			foreach (LiveDataChartModelV2 newItem in e.NewItems)
			{
				AttachModel(newItem);
			}
		}
		RebuildMultiValueLabels();
	}

	private void AttachModel(LiveDataChartModelV2 model)
	{
		model.PropertyChanged -= Model_PropertyChanged;
		model.PropertyChanged += Model_PropertyChanged;
	}

	private void DetachModel(LiveDataChartModelV2 model)
	{
		model.PropertyChanged -= Model_PropertyChanged;
	}

	private void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (_vm != null)
		{
			if (e.PropertyName == "ValueFontSize" || e.PropertyName == "UnitsFontSize" || e.PropertyName == "UnitsTextColor")
			{
				RebuildMultiValueLabels();
			}
			else if (e.PropertyName == "ValueFontFamily" || e.PropertyName == "UnitsFontFamily" || e.PropertyName == "ValueFontAttributes" || e.PropertyName == "UnitsFontAttributes")
			{
				UpdateMultiValueSpanStyles();
			}
		}
	}

	private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (_vm != null && sender is LiveDataChartModelV2 model && _vm.LiveDataModels.Count > 1)
		{
			if (e.PropertyName == "TextValue")
			{
				UpdateModelTextValue(model);
			}
			else if (e.PropertyName == "Units")
			{
				RebuildMultiValueLabels();
			}
			else if (e.PropertyName == "ItemColor")
			{
				UpdateModelColor(model);
			}
		}
	}

	private void RebuildMultiValueLabels()
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(RebuildMultiValueLabels);
			return;
		}
		if (_vm == null || _vm.LiveDataModels == null || _vm.LiveDataModels.Count <= 1)
		{
			foreach (MultiValueLabelPresenter multiValueLabel in _multiValueLabels)
			{
				multiValueLabel.Clear();
			}
			return;
		}
		bool flag = AreAllUnitsSame(_vm);
		string commonUnits = (flag ? (_vm.LiveDataModels[0].Units ?? string.Empty) : string.Empty);
		foreach (MultiValueLabelPresenter multiValueLabel2 in _multiValueLabels)
		{
			multiValueLabel2.Rebuild(_vm, flag, commonUnits);
		}
	}

	private static bool AreAllUnitsSame(DashboardItemViewModel vm)
	{
		if (vm.LiveDataModels.Count <= 1)
		{
			return true;
		}
		string text = vm.LiveDataModels[0].Units ?? string.Empty;
		for (int num = 1; num < vm.LiveDataModels.Count; num++)
		{
			string text2 = vm.LiveDataModels[num].Units ?? string.Empty;
			if (!string.Equals(text, text2, StringComparison.Ordinal))
			{
				return false;
			}
		}
		return true;
	}

	private void UpdateModelTextValue(LiveDataChartModelV2 model)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				UpdateModelTextValue(model);
			});
			return;
		}
		foreach (MultiValueLabelPresenter multiValueLabel in _multiValueLabels)
		{
			multiValueLabel.UpdateModelTextValue(model);
		}
	}

	private void UpdateModelColor(LiveDataChartModelV2 model)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				UpdateModelColor(model);
			});
			return;
		}
		foreach (MultiValueLabelPresenter multiValueLabel in _multiValueLabels)
		{
			multiValueLabel.UpdateModelColor(model);
		}
	}

	private void UpdateMultiValueSpanStyles()
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(UpdateMultiValueSpanStyles);
		}
		else
		{
			if (_vm == null)
			{
				return;
			}
			foreach (MultiValueLabelPresenter multiValueLabel in _multiValueLabels)
			{
				multiValueLabel.UpdateStyles(_vm);
			}
		}
	}

	protected override void OnHandlerChanged()
	{
		base.OnHandlerChanged();
		if (Handler == null)
		{
			DetachVm();
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("topTitleValueGrid")]
	[MemberNotNull("lbValue")]
	[MemberNotNull("lbUnits")]
	[MemberNotNull("topMultiValueLabel")]
	[MemberNotNull("Chart")]
	[MemberNotNull("centerMultiValueLabel")]
	[MemberNotNull("bottomTitleValueGrid")]
	[MemberNotNull("bottomMultiValueLabel")]
	private void InitializeComponent()
	{
		EnumValueToTrueConverter enumValueToTrueConverter = new EnumValueToTrueConverter();
		DashboardTitlePositionsTopOrInsideToTrueConverter dashboardTitlePositionsTopOrInsideToTrueConverter = new DashboardTitlePositionsTopOrInsideToTrueConverter();
		PositiveDoubleToBoolConverter value = new PositiveDoubleToBoolConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		Label label = new Label();
		BindingExtension bindingExtension10 = new BindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		Label label2 = new Label();
		BindingExtension bindingExtension18 = new BindingExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		Label label3 = new Label();
		HorizontalStackLayout horizontalStackLayout = new HorizontalStackLayout();
		BindingExtension bindingExtension25 = new BindingExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		Label label4 = new Label();
		Grid grid = new Grid();
		BindingExtension bindingExtension27 = new BindingExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		BindingExtension bindingExtension36 = new BindingExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		BindingExtension bindingExtension38 = new BindingExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		BindingExtension bindingExtension40 = new BindingExtension();
		BindingExtension bindingExtension41 = new BindingExtension();
		BindingExtension bindingExtension42 = new BindingExtension();
		BindingExtension bindingExtension43 = new BindingExtension();
		BindingExtension bindingExtension44 = new BindingExtension();
		BindingExtension bindingExtension45 = new BindingExtension();
		BindingExtension bindingExtension46 = new BindingExtension();
		BindingExtension bindingExtension47 = new BindingExtension();
		BindingExtension bindingExtension48 = new BindingExtension();
		BindingExtension bindingExtension49 = new BindingExtension();
		BindingExtension bindingExtension50 = new BindingExtension();
		BindingExtension bindingExtension51 = new BindingExtension();
		BindingExtension bindingExtension52 = new BindingExtension();
		BindingExtension bindingExtension53 = new BindingExtension();
		BindingExtension bindingExtension54 = new BindingExtension();
		BindingExtension bindingExtension55 = new BindingExtension();
		BindingExtension bindingExtension56 = new BindingExtension();
		FastLineChart fastLineChart = new FastLineChart();
		BindingExtension bindingExtension57 = new BindingExtension();
		BindingExtension bindingExtension58 = new BindingExtension();
		BindingExtension bindingExtension59 = new BindingExtension();
		BindingExtension bindingExtension60 = new BindingExtension();
		BindingExtension bindingExtension61 = new BindingExtension();
		BindingExtension bindingExtension62 = new BindingExtension();
		BindingExtension bindingExtension63 = new BindingExtension();
		BindingExtension bindingExtension64 = new BindingExtension();
		BindingExtension bindingExtension65 = new BindingExtension();
		Label label5 = new Label();
		BindingExtension bindingExtension66 = new BindingExtension();
		BindingExtension bindingExtension67 = new BindingExtension();
		BindingExtension bindingExtension68 = new BindingExtension();
		BindingExtension bindingExtension69 = new BindingExtension();
		BindingExtension bindingExtension70 = new BindingExtension();
		BindingExtension bindingExtension71 = new BindingExtension();
		BindingExtension bindingExtension72 = new BindingExtension();
		Label label6 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		BindingExtension bindingExtension73 = new BindingExtension();
		BindingExtension bindingExtension74 = new BindingExtension();
		Label label7 = new Label();
		Grid grid2 = new Grid();
		BindingExtension bindingExtension75 = new BindingExtension();
		BindingExtension bindingExtension76 = new BindingExtension();
		BindingExtension bindingExtension77 = new BindingExtension();
		BindingExtension bindingExtension78 = new BindingExtension();
		BindingExtension bindingExtension79 = new BindingExtension();
		Label label8 = new Label();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension80 = new BindingExtension();
		BindingExtension bindingExtension81 = new BindingExtension();
		BindingExtension bindingExtension82 = new BindingExtension();
		BindingExtension bindingExtension83 = new BindingExtension();
		BindingExtension bindingExtension84 = new BindingExtension();
		BindingExtension bindingExtension85 = new BindingExtension();
		BindingExtension bindingExtension86 = new BindingExtension();
		BindingExtension bindingExtension87 = new BindingExtension();
		BindingExtension bindingExtension88 = new BindingExtension();
		Label label9 = new Label();
		BindingExtension bindingExtension89 = new BindingExtension();
		BindingExtension bindingExtension90 = new BindingExtension();
		BindingExtension bindingExtension91 = new BindingExtension();
		BindingExtension bindingExtension92 = new BindingExtension();
		BindingExtension bindingExtension93 = new BindingExtension();
		BindingExtension bindingExtension94 = new BindingExtension();
		BindingExtension bindingExtension95 = new BindingExtension();
		BindingExtension bindingExtension96 = new BindingExtension();
		Label label10 = new Label();
		BindingExtension bindingExtension97 = new BindingExtension();
		BindingExtension bindingExtension98 = new BindingExtension();
		BindingExtension bindingExtension99 = new BindingExtension();
		BindingExtension bindingExtension100 = new BindingExtension();
		BindingExtension bindingExtension101 = new BindingExtension();
		BindingExtension bindingExtension102 = new BindingExtension();
		BindingExtension bindingExtension103 = new BindingExtension();
		Label label11 = new Label();
		HorizontalStackLayout horizontalStackLayout2 = new HorizontalStackLayout();
		BindingExtension bindingExtension104 = new BindingExtension();
		BindingExtension bindingExtension105 = new BindingExtension();
		Label label12 = new Label();
		Grid grid3 = new Grid();
		BindingExtension bindingExtension106 = new BindingExtension();
		BindingExtension bindingExtension107 = new BindingExtension();
		BindingExtension bindingExtension108 = new BindingExtension();
		BindingExtension bindingExtension109 = new BindingExtension();
		BindingExtension bindingExtension110 = new BindingExtension();
		Label label13 = new Label();
		BindingExtension bindingExtension111 = new BindingExtension();
		BindingExtension bindingExtension112 = new BindingExtension();
		BindingExtension bindingExtension113 = new BindingExtension();
		BindingExtension bindingExtension114 = new BindingExtension();
		BindingExtension bindingExtension115 = new BindingExtension();
		Label label14 = new Label();
		BindingExtension bindingExtension116 = new BindingExtension();
		BindingExtension bindingExtension117 = new BindingExtension();
		BindingExtension bindingExtension118 = new BindingExtension();
		BindingExtension bindingExtension119 = new BindingExtension();
		BindingExtension bindingExtension120 = new BindingExtension();
		Label label15 = new Label();
		Grid grid4 = new Grid();
		Grid grid5 = new Grid();
		ChartDashboardItemContentView chartDashboardItemContentView;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(chartDashboardItemContentView = this) ?? new NameScope());
		NameScope.SetNameScope(chartDashboardItemContentView, nameScope);
		grid5.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("topTitleValueGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "topTitleValueGrid";
		}
		label.transientNamescope = nameScope;
		horizontalStackLayout.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbValue", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "lbValue";
		}
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbUnits", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "lbUnits";
		}
		label4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("topMultiValueLabel", (object)label4);
		if (label4.StyleId == null)
		{
			label4.StyleId = "topMultiValueLabel";
		}
		fastLineChart.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("Chart", (object)fastLineChart);
		if (fastLineChart.StyleId == null)
		{
			fastLineChart.StyleId = "Chart";
		}
		grid2.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("centerMultiValueLabel", (object)label7);
		if (label7.StyleId == null)
		{
			label7.StyleId = "centerMultiValueLabel";
		}
		label8.transientNamescope = nameScope;
		grid3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("bottomTitleValueGrid", (object)grid3);
		if (grid3.StyleId == null)
		{
			grid3.StyleId = "bottomTitleValueGrid";
		}
		label9.transientNamescope = nameScope;
		horizontalStackLayout2.transientNamescope = nameScope;
		label10.transientNamescope = nameScope;
		label11.transientNamescope = nameScope;
		label12.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("bottomMultiValueLabel", (object)label12);
		if (label12.StyleId == null)
		{
			label12.StyleId = "bottomMultiValueLabel";
		}
		grid4.transientNamescope = nameScope;
		label13.transientNamescope = nameScope;
		label14.transientNamescope = nameScope;
		label15.transientNamescope = nameScope;
		topTitleValueGrid = grid;
		lbValue = label2;
		lbUnits = label3;
		topMultiValueLabel = label4;
		Chart = fastLineChart;
		centerMultiValueLabel = label7;
		bottomTitleValueGrid = grid3;
		bottomMultiValueLabel = label12;
		chartDashboardItemContentView.SetValue(ContentView.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		chartDashboardItemContentView.Resources.Add("EnumValueToTrueConverter", enumValueToTrueConverter);
		chartDashboardItemContentView.Resources.Add("DashboardTitlePositionsTopOrInsideToTrueConverter", dashboardTitlePositionsTopOrInsideToTrueConverter);
		chartDashboardItemContentView.Resources.Add("PositiveDoubleToBoolConverter", value);
		grid5.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		grid5.SetValue(Grid.RowSpacingProperty, 0.0);
		grid5.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		grid.SetValue(Grid.RowProperty, 0);
		grid.SetValue(View.MarginProperty, new Thickness(0.0));
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		staticResourceExtension.Key = "DashboardTitlePositionsTopOrInsideToTrueConverter";
		bindingExtension.Converter = dashboardTitlePositionsTopOrInsideToTrueConverter;
		bindingExtension.Path = "DashboardItemTitlePosition";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, DashboardItemTitlePositions>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.DashboardItemTitlePosition, true) : default((DashboardItemTitlePositions, bool)), (DashboardItemViewModel P_0, DashboardItemTitlePositions P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardItemTitlePosition = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "DashboardItemTitlePosition")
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
		grid.SetBinding(VisualElement.IsVisibleProperty, typedBinding);
		grid.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "TitleFontAttributes";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontAttributes")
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
		label.SetBinding(Label.FontAttributesProperty, typedBinding2);
		bindingExtension3.Mode = BindingMode.OneTime;
		bindingExtension3.Path = "FontAutoScalingDashboard";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
		bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
		bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
		bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
		bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
		bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
		bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
		bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
		BindingBase typedBinding3 = bindingExtension3.TypedBinding;
		label.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding3);
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "TitleFontFamily";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontFamily")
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
		label.SetBinding(Label.FontFamilyProperty, typedBinding4);
		bindingExtension5.Path = "TitleFontSize";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontSize")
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
		label.SetBinding(Label.FontSizeProperty, typedBinding5);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "IsTitleVisibleOnTopOrInside";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsTitleVisibleOnTopOrInside, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsTitleVisibleOnTopOrInside")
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
		label.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		label.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		bindingExtension7.Mode = BindingMode.OneWay;
		bindingExtension7.Path = "TitleMaxLines";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleMaxLines, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleMaxLines")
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
		label.SetBinding(Label.MaxLinesProperty, typedBinding7);
		bindingExtension8.Path = "Title";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Title")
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
		label.SetBinding(Label.TextProperty, typedBinding8);
		bindingExtension9.Path = "TitleTextColor";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleTextColor")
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
		label.SetBinding(Label.TextColorProperty, typedBinding9);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label);
		horizontalStackLayout.SetValue(Grid.ColumnProperty, 1);
		horizontalStackLayout.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		horizontalStackLayout.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension10.Path = "ShowSingleChartValueNotCenter";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowSingleChartValueNotCenter, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowSingleChartValueNotCenter")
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
		horizontalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		horizontalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		horizontalStackLayout.SetValue(StackBase.SpacingProperty, 4.0);
		horizontalStackLayout.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "ValueFontAttributes";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontAttributes")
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
		label2.SetBinding(Label.FontAttributesProperty, typedBinding11);
		bindingExtension12.Mode = BindingMode.OneTime;
		bindingExtension12.Path = "FontAutoScalingDashboard";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
		bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
		bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
		bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
		bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
		bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
		bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
		bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
		BindingBase typedBinding12 = bindingExtension12.TypedBinding;
		label2.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding12);
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "ValueFontFamily";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontFamily")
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
		label2.SetBinding(Label.FontFamilyProperty, typedBinding13);
		bindingExtension14.Mode = BindingMode.OneWay;
		bindingExtension14.Path = "ValueFontSize";
		bindingExtension14.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontSize")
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
		label2.SetBinding(Label.FontSizeProperty, typedBinding14);
		bindingExtension15.Mode = BindingMode.OneWay;
		bindingExtension15.Path = "IsValueVisible";
		bindingExtension15.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsValueVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsValueVisible")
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
		label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		bindingExtension16.Path = "FirstLiveDataModel.TextValue";
		bindingExtension16.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataBaseModel)obj).TextValue, true);
				}
			}
			return ((string, bool))default;
		}, (DashboardItemViewModel P_0, string P_1) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					((LiveDataBaseModel)obj).TextValue = P_1;
				}
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "TextValue")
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
		label2.SetBinding(Label.TextProperty, typedBinding16);
		bindingExtension17.Path = "ValueColor";
		bindingExtension17.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueColor")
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
		label2.SetBinding(Label.TextColorProperty, typedBinding17);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout.Children.Add(label2);
		label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension18.Mode = BindingMode.OneWay;
		bindingExtension18.Path = "UnitsFontAttributes";
		bindingExtension18.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontAttributes")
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
		label3.SetBinding(Label.FontAttributesProperty, typedBinding18);
		bindingExtension19.Mode = BindingMode.OneTime;
		bindingExtension19.Path = "FontAutoScalingDashboard";
		bindingExtension19.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension19.TypedBinding;
		label3.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding19);
		bindingExtension20.Mode = BindingMode.OneWay;
		bindingExtension20.Path = "UnitsFontFamily";
		bindingExtension20.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontFamily")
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
		label3.SetBinding(Label.FontFamilyProperty, typedBinding20);
		bindingExtension21.Path = "UnitsFontSize";
		bindingExtension21.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontSize")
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
		label3.SetBinding(Label.FontSizeProperty, typedBinding21);
		bindingExtension22.Mode = BindingMode.OneWay;
		bindingExtension22.Path = "IsUnitsVisible";
		bindingExtension22.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsUnitsVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsUnitsVisible")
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
		label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding22);
		bindingExtension23.Path = "FirstLiveDataModel.Units";
		bindingExtension23.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataChartModelV2)obj).Units, true);
				}
			}
			return ((string, bool))default;
		}, (DashboardItemViewModel P_0, string P_1) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					((LiveDataChartModelV2)obj).Units = P_1;
				}
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "Units")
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
		label3.SetBinding(Label.TextProperty, typedBinding23);
		bindingExtension24.Path = "UnitsTextColor";
		bindingExtension24.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsTextColor")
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
		label3.SetBinding(Label.TextColorProperty, typedBinding24);
		label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout.Children.Add(label3);
		grid.Children.Add(horizontalStackLayout);
		label4.SetValue(Grid.ColumnProperty, 1);
		label4.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension25.Mode = BindingMode.OneTime;
		bindingExtension25.Path = "FontAutoScalingDashboard";
		bindingExtension25.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding25 = bindingExtension25.TypedBinding;
		label4.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding25);
		label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension26.Path = "ShowMultiChartValueNotCenter";
		bindingExtension26.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMultiChartValueNotCenter, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMultiChartValueNotCenter")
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
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding26);
		label4.SetValue(Label.LineBreakModeProperty, LineBreakMode.TailTruncation);
		label4.SetValue(Label.MaxLinesProperty, 1);
		label4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label4);
		grid5.Children.Add(grid);
		fastLineChart.SetValue(Grid.RowProperty, 1);
		bindingExtension27.Mode = BindingMode.OneWay;
		bindingExtension27.Path = "ChartGridLinesColor";
		bindingExtension27.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartGridLinesColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartGridLinesColor")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisGridLineColorProperty, typedBinding27);
		bindingExtension28.Mode = BindingMode.OneWay;
		bindingExtension28.Path = "ChartGridLinesThickness";
		bindingExtension28.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartGridLinesThickness, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartGridLinesThickness")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisGridLineThicknessProperty, typedBinding28);
		bindingExtension29.Mode = BindingMode.OneWay;
		bindingExtension29.Path = "GaugeLabelColor";
		bindingExtension29.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelColor")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisLabelColorProperty, typedBinding29);
		bindingExtension30.Mode = BindingMode.OneWay;
		bindingExtension30.Path = "GaugeLabelFontSize";
		bindingExtension30.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelFontSize")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisLabelFontSizeProperty, typedBinding30);
		bindingExtension31.Mode = BindingMode.OneWay;
		bindingExtension31.Path = "DoubleFormat";
		bindingExtension31.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.DoubleFormat, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "DoubleFormat")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisLabelFormatProperty, typedBinding31);
		bindingExtension32.Mode = BindingMode.OneWay;
		bindingExtension32.Path = "ChartAxisLineThickness";
		bindingExtension32.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartAxisLineThickness, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartAxisLineThickness")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisLineThicknessProperty, typedBinding32);
		bindingExtension33.Mode = BindingMode.OneWay;
		bindingExtension33.Path = "SecondaryYAxisMaximum";
		bindingExtension33.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.SecondaryYAxisMaximum, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "SecondaryYAxisMaximum")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisManualMaxProperty, typedBinding33);
		bindingExtension34.Mode = BindingMode.OneWay;
		bindingExtension34.Path = "SecondaryYAxisMinimum";
		bindingExtension34.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.SecondaryYAxisMinimum, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "SecondaryYAxisMinimum")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisManualMinProperty, typedBinding34);
		bindingExtension35.Mode = BindingMode.OneWay;
		bindingExtension35.Path = "AdditionalYAxisUnits";
		bindingExtension35.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.AdditionalYAxisUnits, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "AdditionalYAxisUnits")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisUnitsProperty, typedBinding35);
		bindingExtension36.Mode = BindingMode.OneWay;
		bindingExtension36.Path = "IsSecondaryYAxisVisible";
		bindingExtension36.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsSecondaryYAxisVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsSecondaryYAxisVisible")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisVisibilityProperty, typedBinding36);
		bindingExtension37.Mode = BindingMode.OneWay;
		bindingExtension37.Path = "ChartLineWidth";
		bindingExtension37.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartLineWidth, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartLineWidth")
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
		fastLineChart.SetBinding(FastLineChart.ChartLineWidthProperty, typedBinding37);
		bindingExtension38.Mode = BindingMode.OneWay;
		bindingExtension38.Path = "ChartItemType";
		bindingExtension38.TypedBinding = new TypedBinding<DashboardItemViewModel, ChartItemTypes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartItemType, true) : default((ChartItemTypes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartItemType")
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
		fastLineChart.SetBinding(FastLineChart.ChartTypeProperty, typedBinding38);
		bindingExtension39.Mode = BindingMode.OneWay;
		bindingExtension39.Path = "LiveDataShowTime";
		bindingExtension39.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LiveDataShowTime, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LiveDataShowTime")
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
		fastLineChart.SetBinding(FastLineChart.DisplayedTimeRangeSecondsProperty, typedBinding39);
		bindingExtension40.Path = "ChartLines";
		bindingExtension40.TypedBinding = new TypedBinding<DashboardItemViewModel, SmartCollection<ChartLineSource>>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartLines, true) : default((SmartCollection<ChartLineSource>, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartLines")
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
		fastLineChart.SetBinding(FastLineChart.LinesProperty, typedBinding40);
		bindingExtension41.Mode = BindingMode.OneWay;
		bindingExtension41.Path = "ChartGridLinesColor";
		bindingExtension41.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartGridLinesColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartGridLinesColor")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisGridLineColorProperty, typedBinding41);
		bindingExtension42.Mode = BindingMode.OneWay;
		bindingExtension42.Path = "ChartGridLinesThickness";
		bindingExtension42.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartGridLinesThickness, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartGridLinesThickness")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisGridLineThicknessProperty, typedBinding42);
		bindingExtension43.Mode = BindingMode.OneWay;
		bindingExtension43.Path = "GaugeLabelColor";
		bindingExtension43.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelColor")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisLabelColorProperty, typedBinding43);
		bindingExtension44.Mode = BindingMode.OneWay;
		bindingExtension44.Path = "GaugeLabelFontSize";
		bindingExtension44.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelFontSize")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisLabelFontSizeProperty, typedBinding44);
		bindingExtension45.Mode = BindingMode.OneWay;
		bindingExtension45.Path = "DoubleFormat";
		bindingExtension45.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.DoubleFormat, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "DoubleFormat")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisLabelFormatProperty, typedBinding45);
		bindingExtension46.Mode = BindingMode.OneWay;
		bindingExtension46.Path = "ChartAxisLineThickness";
		bindingExtension46.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartAxisLineThickness, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartAxisLineThickness")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisLineThicknessProperty, typedBinding46);
		bindingExtension47.Mode = BindingMode.OneWay;
		bindingExtension47.Path = "MainYAxisMaximum";
		bindingExtension47.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MainYAxisMaximum, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MainYAxisMaximum")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisManualMaxProperty, typedBinding47);
		bindingExtension48.Mode = BindingMode.OneWay;
		bindingExtension48.Path = "MainYAxisMinimum";
		bindingExtension48.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MainYAxisMinimum, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MainYAxisMinimum")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisManualMinProperty, typedBinding48);
		bindingExtension49.Mode = BindingMode.OneWay;
		bindingExtension49.Path = "MainYAxisUnits";
		bindingExtension49.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MainYAxisUnits, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MainYAxisUnits")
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
		fastLineChart.SetBinding(FastLineChart.MainYAxisUnitsProperty, typedBinding49);
		bindingExtension50.Mode = BindingMode.OneWay;
		bindingExtension50.Path = "ChartGridLinesColor";
		bindingExtension50.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartGridLinesColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartGridLinesColor")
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
		fastLineChart.SetBinding(FastLineChart.XAxisGridLineColorProperty, typedBinding50);
		bindingExtension51.Mode = BindingMode.OneWay;
		bindingExtension51.Path = "ChartGridLinesThickness";
		bindingExtension51.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartGridLinesThickness, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartGridLinesThickness")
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
		fastLineChart.SetBinding(FastLineChart.XAxisGridLineThicknessProperty, typedBinding51);
		bindingExtension52.Mode = BindingMode.OneWay;
		bindingExtension52.Path = "GaugeLabelColor";
		bindingExtension52.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelColor")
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
		fastLineChart.SetBinding(FastLineChart.XAxisLabelColorProperty, typedBinding52);
		bindingExtension53.Mode = BindingMode.OneWay;
		bindingExtension53.Path = "GaugeLabelFontSize";
		bindingExtension53.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelFontSize")
		});
		bindingExtension53.TypedBinding.Mode = bindingExtension53.Mode;
		bindingExtension53.TypedBinding.Converter = bindingExtension53.Converter;
		bindingExtension53.TypedBinding.ConverterParameter = bindingExtension53.ConverterParameter;
		bindingExtension53.TypedBinding.StringFormat = bindingExtension53.StringFormat;
		bindingExtension53.TypedBinding.Source = bindingExtension53.Source;
		bindingExtension53.TypedBinding.UpdateSourceEventName = bindingExtension53.UpdateSourceEventName;
		bindingExtension53.TypedBinding.FallbackValue = bindingExtension53.FallbackValue;
		bindingExtension53.TypedBinding.TargetNullValue = bindingExtension53.TargetNullValue;
		BindingBase typedBinding53 = bindingExtension53.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.XAxisLabelFontSizeProperty, typedBinding53);
		bindingExtension54.Mode = BindingMode.OneWay;
		bindingExtension54.Path = "ChartAxisLineThickness";
		bindingExtension54.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartAxisLineThickness, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartAxisLineThickness")
		});
		bindingExtension54.TypedBinding.Mode = bindingExtension54.Mode;
		bindingExtension54.TypedBinding.Converter = bindingExtension54.Converter;
		bindingExtension54.TypedBinding.ConverterParameter = bindingExtension54.ConverterParameter;
		bindingExtension54.TypedBinding.StringFormat = bindingExtension54.StringFormat;
		bindingExtension54.TypedBinding.Source = bindingExtension54.Source;
		bindingExtension54.TypedBinding.UpdateSourceEventName = bindingExtension54.UpdateSourceEventName;
		bindingExtension54.TypedBinding.FallbackValue = bindingExtension54.FallbackValue;
		bindingExtension54.TypedBinding.TargetNullValue = bindingExtension54.TargetNullValue;
		BindingBase typedBinding54 = bindingExtension54.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.XAxisLineThicknessProperty, typedBinding54);
		bindingExtension55.Mode = BindingMode.OneWay;
		bindingExtension55.Path = "CustomInterval";
		bindingExtension55.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.CustomInterval, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "CustomInterval")
		});
		bindingExtension55.TypedBinding.Mode = bindingExtension55.Mode;
		bindingExtension55.TypedBinding.Converter = bindingExtension55.Converter;
		bindingExtension55.TypedBinding.ConverterParameter = bindingExtension55.ConverterParameter;
		bindingExtension55.TypedBinding.StringFormat = bindingExtension55.StringFormat;
		bindingExtension55.TypedBinding.Source = bindingExtension55.Source;
		bindingExtension55.TypedBinding.UpdateSourceEventName = bindingExtension55.UpdateSourceEventName;
		bindingExtension55.TypedBinding.FallbackValue = bindingExtension55.FallbackValue;
		bindingExtension55.TypedBinding.TargetNullValue = bindingExtension55.TargetNullValue;
		BindingBase typedBinding55 = bindingExtension55.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.YAxisCustomIntervalProperty, typedBinding55);
		bindingExtension56.Mode = BindingMode.OneWay;
		bindingExtension56.Path = "UseCustomInterval";
		bindingExtension56.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomInterval, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomInterval")
		});
		bindingExtension56.TypedBinding.Mode = bindingExtension56.Mode;
		bindingExtension56.TypedBinding.Converter = bindingExtension56.Converter;
		bindingExtension56.TypedBinding.ConverterParameter = bindingExtension56.ConverterParameter;
		bindingExtension56.TypedBinding.StringFormat = bindingExtension56.StringFormat;
		bindingExtension56.TypedBinding.Source = bindingExtension56.Source;
		bindingExtension56.TypedBinding.UpdateSourceEventName = bindingExtension56.UpdateSourceEventName;
		bindingExtension56.TypedBinding.FallbackValue = bindingExtension56.FallbackValue;
		bindingExtension56.TypedBinding.TargetNullValue = bindingExtension56.TargetNullValue;
		BindingBase typedBinding56 = bindingExtension56.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.YAxisUseCustomIntervalProperty, typedBinding56);
		grid5.Children.Add(fastLineChart);
		grid2.SetValue(Grid.RowProperty, 1);
		grid2.SetValue(View.MarginProperty, new Thickness(0.0, 12.0, 0.0, 0.0));
		grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		grid2.SetValue(VisualElement.InputTransparentProperty, true);
		bindingExtension57.Path = "ChartValuePositionCenter";
		bindingExtension57.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartValuePositionCenter, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartValuePositionCenter = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartValuePositionCenter")
		});
		bindingExtension57.TypedBinding.Mode = bindingExtension57.Mode;
		bindingExtension57.TypedBinding.Converter = bindingExtension57.Converter;
		bindingExtension57.TypedBinding.ConverterParameter = bindingExtension57.ConverterParameter;
		bindingExtension57.TypedBinding.StringFormat = bindingExtension57.StringFormat;
		bindingExtension57.TypedBinding.Source = bindingExtension57.Source;
		bindingExtension57.TypedBinding.UpdateSourceEventName = bindingExtension57.UpdateSourceEventName;
		bindingExtension57.TypedBinding.FallbackValue = bindingExtension57.FallbackValue;
		bindingExtension57.TypedBinding.TargetNullValue = bindingExtension57.TargetNullValue;
		BindingBase typedBinding57 = bindingExtension57.TypedBinding;
		grid2.SetBinding(VisualElement.IsVisibleProperty, typedBinding57);
		grid2.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		bindingExtension58.Path = "ShowSingleChartValueCenter";
		bindingExtension58.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowSingleChartValueCenter, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowSingleChartValueCenter")
		});
		bindingExtension58.TypedBinding.Mode = bindingExtension58.Mode;
		bindingExtension58.TypedBinding.Converter = bindingExtension58.Converter;
		bindingExtension58.TypedBinding.ConverterParameter = bindingExtension58.ConverterParameter;
		bindingExtension58.TypedBinding.StringFormat = bindingExtension58.StringFormat;
		bindingExtension58.TypedBinding.Source = bindingExtension58.Source;
		bindingExtension58.TypedBinding.UpdateSourceEventName = bindingExtension58.UpdateSourceEventName;
		bindingExtension58.TypedBinding.FallbackValue = bindingExtension58.FallbackValue;
		bindingExtension58.TypedBinding.TargetNullValue = bindingExtension58.TargetNullValue;
		BindingBase typedBinding58 = bindingExtension58.TypedBinding;
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding58);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		label5.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension59.Mode = BindingMode.OneWay;
		bindingExtension59.Path = "ValueFontAttributes";
		bindingExtension59.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontAttributes")
		});
		bindingExtension59.TypedBinding.Mode = bindingExtension59.Mode;
		bindingExtension59.TypedBinding.Converter = bindingExtension59.Converter;
		bindingExtension59.TypedBinding.ConverterParameter = bindingExtension59.ConverterParameter;
		bindingExtension59.TypedBinding.StringFormat = bindingExtension59.StringFormat;
		bindingExtension59.TypedBinding.Source = bindingExtension59.Source;
		bindingExtension59.TypedBinding.UpdateSourceEventName = bindingExtension59.UpdateSourceEventName;
		bindingExtension59.TypedBinding.FallbackValue = bindingExtension59.FallbackValue;
		bindingExtension59.TypedBinding.TargetNullValue = bindingExtension59.TargetNullValue;
		BindingBase typedBinding59 = bindingExtension59.TypedBinding;
		label5.SetBinding(Label.FontAttributesProperty, typedBinding59);
		bindingExtension60.Mode = BindingMode.OneTime;
		bindingExtension60.Path = "FontAutoScalingDashboard";
		bindingExtension60.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension60.TypedBinding.Mode = bindingExtension60.Mode;
		bindingExtension60.TypedBinding.Converter = bindingExtension60.Converter;
		bindingExtension60.TypedBinding.ConverterParameter = bindingExtension60.ConverterParameter;
		bindingExtension60.TypedBinding.StringFormat = bindingExtension60.StringFormat;
		bindingExtension60.TypedBinding.Source = bindingExtension60.Source;
		bindingExtension60.TypedBinding.UpdateSourceEventName = bindingExtension60.UpdateSourceEventName;
		bindingExtension60.TypedBinding.FallbackValue = bindingExtension60.FallbackValue;
		bindingExtension60.TypedBinding.TargetNullValue = bindingExtension60.TargetNullValue;
		BindingBase typedBinding60 = bindingExtension60.TypedBinding;
		label5.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding60);
		bindingExtension61.Mode = BindingMode.OneWay;
		bindingExtension61.Path = "ValueFontFamily";
		bindingExtension61.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontFamily")
		});
		bindingExtension61.TypedBinding.Mode = bindingExtension61.Mode;
		bindingExtension61.TypedBinding.Converter = bindingExtension61.Converter;
		bindingExtension61.TypedBinding.ConverterParameter = bindingExtension61.ConverterParameter;
		bindingExtension61.TypedBinding.StringFormat = bindingExtension61.StringFormat;
		bindingExtension61.TypedBinding.Source = bindingExtension61.Source;
		bindingExtension61.TypedBinding.UpdateSourceEventName = bindingExtension61.UpdateSourceEventName;
		bindingExtension61.TypedBinding.FallbackValue = bindingExtension61.FallbackValue;
		bindingExtension61.TypedBinding.TargetNullValue = bindingExtension61.TargetNullValue;
		BindingBase typedBinding61 = bindingExtension61.TypedBinding;
		label5.SetBinding(Label.FontFamilyProperty, typedBinding61);
		bindingExtension62.Path = "ValueFontSize";
		bindingExtension62.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontSize")
		});
		bindingExtension62.TypedBinding.Mode = bindingExtension62.Mode;
		bindingExtension62.TypedBinding.Converter = bindingExtension62.Converter;
		bindingExtension62.TypedBinding.ConverterParameter = bindingExtension62.ConverterParameter;
		bindingExtension62.TypedBinding.StringFormat = bindingExtension62.StringFormat;
		bindingExtension62.TypedBinding.Source = bindingExtension62.Source;
		bindingExtension62.TypedBinding.UpdateSourceEventName = bindingExtension62.UpdateSourceEventName;
		bindingExtension62.TypedBinding.FallbackValue = bindingExtension62.FallbackValue;
		bindingExtension62.TypedBinding.TargetNullValue = bindingExtension62.TargetNullValue;
		BindingBase typedBinding62 = bindingExtension62.TypedBinding;
		label5.SetBinding(Label.FontSizeProperty, typedBinding62);
		label5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension63.Mode = BindingMode.OneWay;
		bindingExtension63.Path = "IsValueVisible";
		bindingExtension63.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsValueVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsValueVisible")
		});
		bindingExtension63.TypedBinding.Mode = bindingExtension63.Mode;
		bindingExtension63.TypedBinding.Converter = bindingExtension63.Converter;
		bindingExtension63.TypedBinding.ConverterParameter = bindingExtension63.ConverterParameter;
		bindingExtension63.TypedBinding.StringFormat = bindingExtension63.StringFormat;
		bindingExtension63.TypedBinding.Source = bindingExtension63.Source;
		bindingExtension63.TypedBinding.UpdateSourceEventName = bindingExtension63.UpdateSourceEventName;
		bindingExtension63.TypedBinding.FallbackValue = bindingExtension63.FallbackValue;
		bindingExtension63.TypedBinding.TargetNullValue = bindingExtension63.TargetNullValue;
		BindingBase typedBinding63 = bindingExtension63.TypedBinding;
		label5.SetBinding(VisualElement.IsVisibleProperty, typedBinding63);
		bindingExtension64.Path = "FirstLiveDataModel.TextValue";
		bindingExtension64.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataBaseModel)obj).TextValue, true);
				}
			}
			return ((string, bool))default;
		}, (DashboardItemViewModel P_0, string P_1) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					((LiveDataBaseModel)obj).TextValue = P_1;
				}
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "TextValue")
		});
		bindingExtension64.TypedBinding.Mode = bindingExtension64.Mode;
		bindingExtension64.TypedBinding.Converter = bindingExtension64.Converter;
		bindingExtension64.TypedBinding.ConverterParameter = bindingExtension64.ConverterParameter;
		bindingExtension64.TypedBinding.StringFormat = bindingExtension64.StringFormat;
		bindingExtension64.TypedBinding.Source = bindingExtension64.Source;
		bindingExtension64.TypedBinding.UpdateSourceEventName = bindingExtension64.UpdateSourceEventName;
		bindingExtension64.TypedBinding.FallbackValue = bindingExtension64.FallbackValue;
		bindingExtension64.TypedBinding.TargetNullValue = bindingExtension64.TargetNullValue;
		BindingBase typedBinding64 = bindingExtension64.TypedBinding;
		label5.SetBinding(Label.TextProperty, typedBinding64);
		bindingExtension65.Path = "ValueColor";
		bindingExtension65.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueColor")
		});
		bindingExtension65.TypedBinding.Mode = bindingExtension65.Mode;
		bindingExtension65.TypedBinding.Converter = bindingExtension65.Converter;
		bindingExtension65.TypedBinding.ConverterParameter = bindingExtension65.ConverterParameter;
		bindingExtension65.TypedBinding.StringFormat = bindingExtension65.StringFormat;
		bindingExtension65.TypedBinding.Source = bindingExtension65.Source;
		bindingExtension65.TypedBinding.UpdateSourceEventName = bindingExtension65.UpdateSourceEventName;
		bindingExtension65.TypedBinding.FallbackValue = bindingExtension65.FallbackValue;
		bindingExtension65.TypedBinding.TargetNullValue = bindingExtension65.TargetNullValue;
		BindingBase typedBinding65 = bindingExtension65.TypedBinding;
		label5.SetBinding(Label.TextColorProperty, typedBinding65);
		verticalStackLayout.Children.Add(label5);
		bindingExtension66.Mode = BindingMode.OneWay;
		bindingExtension66.Path = "UnitsFontAttributes";
		bindingExtension66.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontAttributes")
		});
		bindingExtension66.TypedBinding.Mode = bindingExtension66.Mode;
		bindingExtension66.TypedBinding.Converter = bindingExtension66.Converter;
		bindingExtension66.TypedBinding.ConverterParameter = bindingExtension66.ConverterParameter;
		bindingExtension66.TypedBinding.StringFormat = bindingExtension66.StringFormat;
		bindingExtension66.TypedBinding.Source = bindingExtension66.Source;
		bindingExtension66.TypedBinding.UpdateSourceEventName = bindingExtension66.UpdateSourceEventName;
		bindingExtension66.TypedBinding.FallbackValue = bindingExtension66.FallbackValue;
		bindingExtension66.TypedBinding.TargetNullValue = bindingExtension66.TargetNullValue;
		BindingBase typedBinding66 = bindingExtension66.TypedBinding;
		label6.SetBinding(Label.FontAttributesProperty, typedBinding66);
		bindingExtension67.Mode = BindingMode.OneTime;
		bindingExtension67.Path = "FontAutoScalingDashboard";
		bindingExtension67.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension67.TypedBinding.Mode = bindingExtension67.Mode;
		bindingExtension67.TypedBinding.Converter = bindingExtension67.Converter;
		bindingExtension67.TypedBinding.ConverterParameter = bindingExtension67.ConverterParameter;
		bindingExtension67.TypedBinding.StringFormat = bindingExtension67.StringFormat;
		bindingExtension67.TypedBinding.Source = bindingExtension67.Source;
		bindingExtension67.TypedBinding.UpdateSourceEventName = bindingExtension67.UpdateSourceEventName;
		bindingExtension67.TypedBinding.FallbackValue = bindingExtension67.FallbackValue;
		bindingExtension67.TypedBinding.TargetNullValue = bindingExtension67.TargetNullValue;
		BindingBase typedBinding67 = bindingExtension67.TypedBinding;
		label6.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding67);
		bindingExtension68.Mode = BindingMode.OneWay;
		bindingExtension68.Path = "UnitsFontFamily";
		bindingExtension68.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontFamily")
		});
		bindingExtension68.TypedBinding.Mode = bindingExtension68.Mode;
		bindingExtension68.TypedBinding.Converter = bindingExtension68.Converter;
		bindingExtension68.TypedBinding.ConverterParameter = bindingExtension68.ConverterParameter;
		bindingExtension68.TypedBinding.StringFormat = bindingExtension68.StringFormat;
		bindingExtension68.TypedBinding.Source = bindingExtension68.Source;
		bindingExtension68.TypedBinding.UpdateSourceEventName = bindingExtension68.UpdateSourceEventName;
		bindingExtension68.TypedBinding.FallbackValue = bindingExtension68.FallbackValue;
		bindingExtension68.TypedBinding.TargetNullValue = bindingExtension68.TargetNullValue;
		BindingBase typedBinding68 = bindingExtension68.TypedBinding;
		label6.SetBinding(Label.FontFamilyProperty, typedBinding68);
		bindingExtension69.Path = "UnitsFontSize";
		bindingExtension69.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontSize")
		});
		bindingExtension69.TypedBinding.Mode = bindingExtension69.Mode;
		bindingExtension69.TypedBinding.Converter = bindingExtension69.Converter;
		bindingExtension69.TypedBinding.ConverterParameter = bindingExtension69.ConverterParameter;
		bindingExtension69.TypedBinding.StringFormat = bindingExtension69.StringFormat;
		bindingExtension69.TypedBinding.Source = bindingExtension69.Source;
		bindingExtension69.TypedBinding.UpdateSourceEventName = bindingExtension69.UpdateSourceEventName;
		bindingExtension69.TypedBinding.FallbackValue = bindingExtension69.FallbackValue;
		bindingExtension69.TypedBinding.TargetNullValue = bindingExtension69.TargetNullValue;
		BindingBase typedBinding69 = bindingExtension69.TypedBinding;
		label6.SetBinding(Label.FontSizeProperty, typedBinding69);
		label6.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension70.Mode = BindingMode.OneWay;
		bindingExtension70.Path = "IsUnitsVisible";
		bindingExtension70.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsUnitsVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsUnitsVisible")
		});
		bindingExtension70.TypedBinding.Mode = bindingExtension70.Mode;
		bindingExtension70.TypedBinding.Converter = bindingExtension70.Converter;
		bindingExtension70.TypedBinding.ConverterParameter = bindingExtension70.ConverterParameter;
		bindingExtension70.TypedBinding.StringFormat = bindingExtension70.StringFormat;
		bindingExtension70.TypedBinding.Source = bindingExtension70.Source;
		bindingExtension70.TypedBinding.UpdateSourceEventName = bindingExtension70.UpdateSourceEventName;
		bindingExtension70.TypedBinding.FallbackValue = bindingExtension70.FallbackValue;
		bindingExtension70.TypedBinding.TargetNullValue = bindingExtension70.TargetNullValue;
		BindingBase typedBinding70 = bindingExtension70.TypedBinding;
		label6.SetBinding(VisualElement.IsVisibleProperty, typedBinding70);
		bindingExtension71.Path = "FirstLiveDataModel.Units";
		bindingExtension71.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataChartModelV2)obj).Units, true);
				}
			}
			return ((string, bool))default;
		}, (DashboardItemViewModel P_0, string P_1) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					((LiveDataChartModelV2)obj).Units = P_1;
				}
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "Units")
		});
		bindingExtension71.TypedBinding.Mode = bindingExtension71.Mode;
		bindingExtension71.TypedBinding.Converter = bindingExtension71.Converter;
		bindingExtension71.TypedBinding.ConverterParameter = bindingExtension71.ConverterParameter;
		bindingExtension71.TypedBinding.StringFormat = bindingExtension71.StringFormat;
		bindingExtension71.TypedBinding.Source = bindingExtension71.Source;
		bindingExtension71.TypedBinding.UpdateSourceEventName = bindingExtension71.UpdateSourceEventName;
		bindingExtension71.TypedBinding.FallbackValue = bindingExtension71.FallbackValue;
		bindingExtension71.TypedBinding.TargetNullValue = bindingExtension71.TargetNullValue;
		BindingBase typedBinding71 = bindingExtension71.TypedBinding;
		label6.SetBinding(Label.TextProperty, typedBinding71);
		bindingExtension72.Path = "UnitsTextColor";
		bindingExtension72.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsTextColor")
		});
		bindingExtension72.TypedBinding.Mode = bindingExtension72.Mode;
		bindingExtension72.TypedBinding.Converter = bindingExtension72.Converter;
		bindingExtension72.TypedBinding.ConverterParameter = bindingExtension72.ConverterParameter;
		bindingExtension72.TypedBinding.StringFormat = bindingExtension72.StringFormat;
		bindingExtension72.TypedBinding.Source = bindingExtension72.Source;
		bindingExtension72.TypedBinding.UpdateSourceEventName = bindingExtension72.UpdateSourceEventName;
		bindingExtension72.TypedBinding.FallbackValue = bindingExtension72.FallbackValue;
		bindingExtension72.TypedBinding.TargetNullValue = bindingExtension72.TargetNullValue;
		BindingBase typedBinding72 = bindingExtension72.TypedBinding;
		label6.SetBinding(Label.TextColorProperty, typedBinding72);
		verticalStackLayout.Children.Add(label6);
		grid2.Children.Add(verticalStackLayout);
		label7.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension73.Mode = BindingMode.OneTime;
		bindingExtension73.Path = "FontAutoScalingDashboard";
		bindingExtension73.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension73.TypedBinding.Mode = bindingExtension73.Mode;
		bindingExtension73.TypedBinding.Converter = bindingExtension73.Converter;
		bindingExtension73.TypedBinding.ConverterParameter = bindingExtension73.ConverterParameter;
		bindingExtension73.TypedBinding.StringFormat = bindingExtension73.StringFormat;
		bindingExtension73.TypedBinding.Source = bindingExtension73.Source;
		bindingExtension73.TypedBinding.UpdateSourceEventName = bindingExtension73.UpdateSourceEventName;
		bindingExtension73.TypedBinding.FallbackValue = bindingExtension73.FallbackValue;
		bindingExtension73.TypedBinding.TargetNullValue = bindingExtension73.TargetNullValue;
		BindingBase typedBinding73 = bindingExtension73.TypedBinding;
		label7.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding73);
		label7.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension74.Path = "ShowMultiChartValueCenter";
		bindingExtension74.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMultiChartValueCenter, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMultiChartValueCenter")
		});
		bindingExtension74.TypedBinding.Mode = bindingExtension74.Mode;
		bindingExtension74.TypedBinding.Converter = bindingExtension74.Converter;
		bindingExtension74.TypedBinding.ConverterParameter = bindingExtension74.ConverterParameter;
		bindingExtension74.TypedBinding.StringFormat = bindingExtension74.StringFormat;
		bindingExtension74.TypedBinding.Source = bindingExtension74.Source;
		bindingExtension74.TypedBinding.UpdateSourceEventName = bindingExtension74.UpdateSourceEventName;
		bindingExtension74.TypedBinding.FallbackValue = bindingExtension74.FallbackValue;
		bindingExtension74.TypedBinding.TargetNullValue = bindingExtension74.TargetNullValue;
		BindingBase typedBinding74 = bindingExtension74.TypedBinding;
		label7.SetBinding(VisualElement.IsVisibleProperty, typedBinding74);
		label7.SetValue(Label.LineBreakModeProperty, LineBreakMode.TailTruncation);
		label7.SetValue(Label.MaxLinesProperty, 1);
		label7.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid2.Children.Add(label7);
		grid5.Children.Add(grid2);
		label8.SetValue(Grid.RowProperty, 0);
		label8.SetValue(Grid.ColumnProperty, 0);
		bindingExtension75.Mode = BindingMode.OneTime;
		bindingExtension75.Path = "FontAutoScalingDashboard";
		bindingExtension75.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension75.TypedBinding.Mode = bindingExtension75.Mode;
		bindingExtension75.TypedBinding.Converter = bindingExtension75.Converter;
		bindingExtension75.TypedBinding.ConverterParameter = bindingExtension75.ConverterParameter;
		bindingExtension75.TypedBinding.StringFormat = bindingExtension75.StringFormat;
		bindingExtension75.TypedBinding.Source = bindingExtension75.Source;
		bindingExtension75.TypedBinding.UpdateSourceEventName = bindingExtension75.UpdateSourceEventName;
		bindingExtension75.TypedBinding.FallbackValue = bindingExtension75.FallbackValue;
		bindingExtension75.TypedBinding.TargetNullValue = bindingExtension75.TargetNullValue;
		BindingBase typedBinding75 = bindingExtension75.TypedBinding;
		label8.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding75);
		bindingExtension76.Mode = BindingMode.OneWay;
		bindingExtension76.Path = "MinMaxAvgFontSize";
		bindingExtension76.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension76.TypedBinding.Mode = bindingExtension76.Mode;
		bindingExtension76.TypedBinding.Converter = bindingExtension76.Converter;
		bindingExtension76.TypedBinding.ConverterParameter = bindingExtension76.ConverterParameter;
		bindingExtension76.TypedBinding.StringFormat = bindingExtension76.StringFormat;
		bindingExtension76.TypedBinding.Source = bindingExtension76.Source;
		bindingExtension76.TypedBinding.UpdateSourceEventName = bindingExtension76.UpdateSourceEventName;
		bindingExtension76.TypedBinding.FallbackValue = bindingExtension76.FallbackValue;
		bindingExtension76.TypedBinding.TargetNullValue = bindingExtension76.TargetNullValue;
		BindingBase typedBinding76 = bindingExtension76.TypedBinding;
		label8.SetBinding(Label.FontSizeProperty, typedBinding76);
		label8.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension77.Mode = BindingMode.OneWay;
		bindingExtension77.Path = "ShowPing";
		bindingExtension77.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowPing")
		});
		bindingExtension77.TypedBinding.Mode = bindingExtension77.Mode;
		bindingExtension77.TypedBinding.Converter = bindingExtension77.Converter;
		bindingExtension77.TypedBinding.ConverterParameter = bindingExtension77.ConverterParameter;
		bindingExtension77.TypedBinding.StringFormat = bindingExtension77.StringFormat;
		bindingExtension77.TypedBinding.Source = bindingExtension77.Source;
		bindingExtension77.TypedBinding.UpdateSourceEventName = bindingExtension77.UpdateSourceEventName;
		bindingExtension77.TypedBinding.FallbackValue = bindingExtension77.FallbackValue;
		bindingExtension77.TypedBinding.TargetNullValue = bindingExtension77.TargetNullValue;
		BindingBase typedBinding77 = bindingExtension77.TypedBinding;
		label8.SetBinding(VisualElement.IsVisibleProperty, typedBinding77);
		bindingExtension78.StringFormat = "Ping: {0} ms";
		bindingExtension78.Mode = BindingMode.OneWay;
		bindingExtension78.Path = "FirstLiveDataModel.Ping";
		bindingExtension78.TypedBinding = new TypedBinding<DashboardItemViewModel, long>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataBaseModel)obj).Ping, true);
				}
			}
			return ((long, bool))default;
		}, null, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "Ping")
		});
		bindingExtension78.TypedBinding.Mode = bindingExtension78.Mode;
		bindingExtension78.TypedBinding.Converter = bindingExtension78.Converter;
		bindingExtension78.TypedBinding.ConverterParameter = bindingExtension78.ConverterParameter;
		bindingExtension78.TypedBinding.StringFormat = bindingExtension78.StringFormat;
		bindingExtension78.TypedBinding.Source = bindingExtension78.Source;
		bindingExtension78.TypedBinding.UpdateSourceEventName = bindingExtension78.UpdateSourceEventName;
		bindingExtension78.TypedBinding.FallbackValue = bindingExtension78.FallbackValue;
		bindingExtension78.TypedBinding.TargetNullValue = bindingExtension78.TargetNullValue;
		BindingBase typedBinding78 = bindingExtension78.TypedBinding;
		label8.SetBinding(Label.TextProperty, typedBinding78);
		bindingExtension79.Mode = BindingMode.OneWay;
		bindingExtension79.Path = "MinMaxAvgColor";
		bindingExtension79.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension79.TypedBinding.Mode = bindingExtension79.Mode;
		bindingExtension79.TypedBinding.Converter = bindingExtension79.Converter;
		bindingExtension79.TypedBinding.ConverterParameter = bindingExtension79.ConverterParameter;
		bindingExtension79.TypedBinding.StringFormat = bindingExtension79.StringFormat;
		bindingExtension79.TypedBinding.Source = bindingExtension79.Source;
		bindingExtension79.TypedBinding.UpdateSourceEventName = bindingExtension79.UpdateSourceEventName;
		bindingExtension79.TypedBinding.FallbackValue = bindingExtension79.FallbackValue;
		bindingExtension79.TypedBinding.TargetNullValue = bindingExtension79.TargetNullValue;
		BindingBase typedBinding79 = bindingExtension79.TypedBinding;
		label8.SetBinding(Label.TextColorProperty, typedBinding79);
		label8.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid5.Children.Add(label8);
		grid3.SetValue(Grid.RowProperty, 2);
		grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		staticResourceExtension2.Key = "EnumValueToTrueConverter";
		bindingExtension80.Converter = enumValueToTrueConverter;
		bindingExtension80.ConverterParameter = "2";
		bindingExtension80.Path = "DashboardItemTitlePosition";
		bindingExtension80.TypedBinding = new TypedBinding<DashboardItemViewModel, DashboardItemTitlePositions>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.DashboardItemTitlePosition, true) : default((DashboardItemTitlePositions, bool)), (DashboardItemViewModel P_0, DashboardItemTitlePositions P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardItemTitlePosition = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "DashboardItemTitlePosition")
		});
		bindingExtension80.TypedBinding.Mode = bindingExtension80.Mode;
		bindingExtension80.TypedBinding.Converter = bindingExtension80.Converter;
		bindingExtension80.TypedBinding.ConverterParameter = bindingExtension80.ConverterParameter;
		bindingExtension80.TypedBinding.StringFormat = bindingExtension80.StringFormat;
		bindingExtension80.TypedBinding.Source = bindingExtension80.Source;
		bindingExtension80.TypedBinding.UpdateSourceEventName = bindingExtension80.UpdateSourceEventName;
		bindingExtension80.TypedBinding.FallbackValue = bindingExtension80.FallbackValue;
		bindingExtension80.TypedBinding.TargetNullValue = bindingExtension80.TargetNullValue;
		BindingBase typedBinding80 = bindingExtension80.TypedBinding;
		grid3.SetBinding(VisualElement.IsVisibleProperty, typedBinding80);
		grid3.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		bindingExtension81.Mode = BindingMode.OneWay;
		bindingExtension81.Path = "TitleFontAttributes";
		bindingExtension81.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontAttributes")
		});
		bindingExtension81.TypedBinding.Mode = bindingExtension81.Mode;
		bindingExtension81.TypedBinding.Converter = bindingExtension81.Converter;
		bindingExtension81.TypedBinding.ConverterParameter = bindingExtension81.ConverterParameter;
		bindingExtension81.TypedBinding.StringFormat = bindingExtension81.StringFormat;
		bindingExtension81.TypedBinding.Source = bindingExtension81.Source;
		bindingExtension81.TypedBinding.UpdateSourceEventName = bindingExtension81.UpdateSourceEventName;
		bindingExtension81.TypedBinding.FallbackValue = bindingExtension81.FallbackValue;
		bindingExtension81.TypedBinding.TargetNullValue = bindingExtension81.TargetNullValue;
		BindingBase typedBinding81 = bindingExtension81.TypedBinding;
		label9.SetBinding(Label.FontAttributesProperty, typedBinding81);
		bindingExtension82.Mode = BindingMode.OneTime;
		bindingExtension82.Path = "FontAutoScalingDashboard";
		bindingExtension82.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension82.TypedBinding.Mode = bindingExtension82.Mode;
		bindingExtension82.TypedBinding.Converter = bindingExtension82.Converter;
		bindingExtension82.TypedBinding.ConverterParameter = bindingExtension82.ConverterParameter;
		bindingExtension82.TypedBinding.StringFormat = bindingExtension82.StringFormat;
		bindingExtension82.TypedBinding.Source = bindingExtension82.Source;
		bindingExtension82.TypedBinding.UpdateSourceEventName = bindingExtension82.UpdateSourceEventName;
		bindingExtension82.TypedBinding.FallbackValue = bindingExtension82.FallbackValue;
		bindingExtension82.TypedBinding.TargetNullValue = bindingExtension82.TargetNullValue;
		BindingBase typedBinding82 = bindingExtension82.TypedBinding;
		label9.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding82);
		bindingExtension83.Mode = BindingMode.OneWay;
		bindingExtension83.Path = "TitleFontFamily";
		bindingExtension83.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontFamily")
		});
		bindingExtension83.TypedBinding.Mode = bindingExtension83.Mode;
		bindingExtension83.TypedBinding.Converter = bindingExtension83.Converter;
		bindingExtension83.TypedBinding.ConverterParameter = bindingExtension83.ConverterParameter;
		bindingExtension83.TypedBinding.StringFormat = bindingExtension83.StringFormat;
		bindingExtension83.TypedBinding.Source = bindingExtension83.Source;
		bindingExtension83.TypedBinding.UpdateSourceEventName = bindingExtension83.UpdateSourceEventName;
		bindingExtension83.TypedBinding.FallbackValue = bindingExtension83.FallbackValue;
		bindingExtension83.TypedBinding.TargetNullValue = bindingExtension83.TargetNullValue;
		BindingBase typedBinding83 = bindingExtension83.TypedBinding;
		label9.SetBinding(Label.FontFamilyProperty, typedBinding83);
		bindingExtension84.Path = "TitleFontSize";
		bindingExtension84.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontSize")
		});
		bindingExtension84.TypedBinding.Mode = bindingExtension84.Mode;
		bindingExtension84.TypedBinding.Converter = bindingExtension84.Converter;
		bindingExtension84.TypedBinding.ConverterParameter = bindingExtension84.ConverterParameter;
		bindingExtension84.TypedBinding.StringFormat = bindingExtension84.StringFormat;
		bindingExtension84.TypedBinding.Source = bindingExtension84.Source;
		bindingExtension84.TypedBinding.UpdateSourceEventName = bindingExtension84.UpdateSourceEventName;
		bindingExtension84.TypedBinding.FallbackValue = bindingExtension84.FallbackValue;
		bindingExtension84.TypedBinding.TargetNullValue = bindingExtension84.TargetNullValue;
		BindingBase typedBinding84 = bindingExtension84.TypedBinding;
		label9.SetBinding(Label.FontSizeProperty, typedBinding84);
		label9.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension85.Mode = BindingMode.OneWay;
		bindingExtension85.Path = "IsTitleVisibleBottom";
		bindingExtension85.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsTitleVisibleBottom, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsTitleVisibleBottom")
		});
		bindingExtension85.TypedBinding.Mode = bindingExtension85.Mode;
		bindingExtension85.TypedBinding.Converter = bindingExtension85.Converter;
		bindingExtension85.TypedBinding.ConverterParameter = bindingExtension85.ConverterParameter;
		bindingExtension85.TypedBinding.StringFormat = bindingExtension85.StringFormat;
		bindingExtension85.TypedBinding.Source = bindingExtension85.Source;
		bindingExtension85.TypedBinding.UpdateSourceEventName = bindingExtension85.UpdateSourceEventName;
		bindingExtension85.TypedBinding.FallbackValue = bindingExtension85.FallbackValue;
		bindingExtension85.TypedBinding.TargetNullValue = bindingExtension85.TargetNullValue;
		BindingBase typedBinding85 = bindingExtension85.TypedBinding;
		label9.SetBinding(VisualElement.IsVisibleProperty, typedBinding85);
		label9.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
		bindingExtension86.Mode = BindingMode.OneWay;
		bindingExtension86.Path = "TitleMaxLines";
		bindingExtension86.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleMaxLines, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleMaxLines")
		});
		bindingExtension86.TypedBinding.Mode = bindingExtension86.Mode;
		bindingExtension86.TypedBinding.Converter = bindingExtension86.Converter;
		bindingExtension86.TypedBinding.ConverterParameter = bindingExtension86.ConverterParameter;
		bindingExtension86.TypedBinding.StringFormat = bindingExtension86.StringFormat;
		bindingExtension86.TypedBinding.Source = bindingExtension86.Source;
		bindingExtension86.TypedBinding.UpdateSourceEventName = bindingExtension86.UpdateSourceEventName;
		bindingExtension86.TypedBinding.FallbackValue = bindingExtension86.FallbackValue;
		bindingExtension86.TypedBinding.TargetNullValue = bindingExtension86.TargetNullValue;
		BindingBase typedBinding86 = bindingExtension86.TypedBinding;
		label9.SetBinding(Label.MaxLinesProperty, typedBinding86);
		bindingExtension87.Path = "Title";
		bindingExtension87.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Title")
		});
		bindingExtension87.TypedBinding.Mode = bindingExtension87.Mode;
		bindingExtension87.TypedBinding.Converter = bindingExtension87.Converter;
		bindingExtension87.TypedBinding.ConverterParameter = bindingExtension87.ConverterParameter;
		bindingExtension87.TypedBinding.StringFormat = bindingExtension87.StringFormat;
		bindingExtension87.TypedBinding.Source = bindingExtension87.Source;
		bindingExtension87.TypedBinding.UpdateSourceEventName = bindingExtension87.UpdateSourceEventName;
		bindingExtension87.TypedBinding.FallbackValue = bindingExtension87.FallbackValue;
		bindingExtension87.TypedBinding.TargetNullValue = bindingExtension87.TargetNullValue;
		BindingBase typedBinding87 = bindingExtension87.TypedBinding;
		label9.SetBinding(Label.TextProperty, typedBinding87);
		bindingExtension88.Path = "TitleTextColor";
		bindingExtension88.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleTextColor")
		});
		bindingExtension88.TypedBinding.Mode = bindingExtension88.Mode;
		bindingExtension88.TypedBinding.Converter = bindingExtension88.Converter;
		bindingExtension88.TypedBinding.ConverterParameter = bindingExtension88.ConverterParameter;
		bindingExtension88.TypedBinding.StringFormat = bindingExtension88.StringFormat;
		bindingExtension88.TypedBinding.Source = bindingExtension88.Source;
		bindingExtension88.TypedBinding.UpdateSourceEventName = bindingExtension88.UpdateSourceEventName;
		bindingExtension88.TypedBinding.FallbackValue = bindingExtension88.FallbackValue;
		bindingExtension88.TypedBinding.TargetNullValue = bindingExtension88.TargetNullValue;
		BindingBase typedBinding88 = bindingExtension88.TypedBinding;
		label9.SetBinding(Label.TextColorProperty, typedBinding88);
		label9.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid3.Children.Add(label9);
		horizontalStackLayout2.SetValue(Grid.ColumnProperty, 1);
		horizontalStackLayout2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		horizontalStackLayout2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension89.Path = "ShowSingleChartValueNotCenter";
		bindingExtension89.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowSingleChartValueNotCenter, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowSingleChartValueNotCenter")
		});
		bindingExtension89.TypedBinding.Mode = bindingExtension89.Mode;
		bindingExtension89.TypedBinding.Converter = bindingExtension89.Converter;
		bindingExtension89.TypedBinding.ConverterParameter = bindingExtension89.ConverterParameter;
		bindingExtension89.TypedBinding.StringFormat = bindingExtension89.StringFormat;
		bindingExtension89.TypedBinding.Source = bindingExtension89.Source;
		bindingExtension89.TypedBinding.UpdateSourceEventName = bindingExtension89.UpdateSourceEventName;
		bindingExtension89.TypedBinding.FallbackValue = bindingExtension89.FallbackValue;
		bindingExtension89.TypedBinding.TargetNullValue = bindingExtension89.TargetNullValue;
		BindingBase typedBinding89 = bindingExtension89.TypedBinding;
		horizontalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding89);
		horizontalStackLayout2.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		horizontalStackLayout2.SetValue(StackBase.SpacingProperty, 4.0);
		horizontalStackLayout2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label10.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension90.Mode = BindingMode.OneWay;
		bindingExtension90.Path = "ValueFontAttributes";
		bindingExtension90.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontAttributes")
		});
		bindingExtension90.TypedBinding.Mode = bindingExtension90.Mode;
		bindingExtension90.TypedBinding.Converter = bindingExtension90.Converter;
		bindingExtension90.TypedBinding.ConverterParameter = bindingExtension90.ConverterParameter;
		bindingExtension90.TypedBinding.StringFormat = bindingExtension90.StringFormat;
		bindingExtension90.TypedBinding.Source = bindingExtension90.Source;
		bindingExtension90.TypedBinding.UpdateSourceEventName = bindingExtension90.UpdateSourceEventName;
		bindingExtension90.TypedBinding.FallbackValue = bindingExtension90.FallbackValue;
		bindingExtension90.TypedBinding.TargetNullValue = bindingExtension90.TargetNullValue;
		BindingBase typedBinding90 = bindingExtension90.TypedBinding;
		label10.SetBinding(Label.FontAttributesProperty, typedBinding90);
		bindingExtension91.Mode = BindingMode.OneTime;
		bindingExtension91.Path = "FontAutoScalingDashboard";
		bindingExtension91.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension91.TypedBinding.Mode = bindingExtension91.Mode;
		bindingExtension91.TypedBinding.Converter = bindingExtension91.Converter;
		bindingExtension91.TypedBinding.ConverterParameter = bindingExtension91.ConverterParameter;
		bindingExtension91.TypedBinding.StringFormat = bindingExtension91.StringFormat;
		bindingExtension91.TypedBinding.Source = bindingExtension91.Source;
		bindingExtension91.TypedBinding.UpdateSourceEventName = bindingExtension91.UpdateSourceEventName;
		bindingExtension91.TypedBinding.FallbackValue = bindingExtension91.FallbackValue;
		bindingExtension91.TypedBinding.TargetNullValue = bindingExtension91.TargetNullValue;
		BindingBase typedBinding91 = bindingExtension91.TypedBinding;
		label10.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding91);
		bindingExtension92.Mode = BindingMode.OneWay;
		bindingExtension92.Path = "ValueFontFamily";
		bindingExtension92.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontFamily")
		});
		bindingExtension92.TypedBinding.Mode = bindingExtension92.Mode;
		bindingExtension92.TypedBinding.Converter = bindingExtension92.Converter;
		bindingExtension92.TypedBinding.ConverterParameter = bindingExtension92.ConverterParameter;
		bindingExtension92.TypedBinding.StringFormat = bindingExtension92.StringFormat;
		bindingExtension92.TypedBinding.Source = bindingExtension92.Source;
		bindingExtension92.TypedBinding.UpdateSourceEventName = bindingExtension92.UpdateSourceEventName;
		bindingExtension92.TypedBinding.FallbackValue = bindingExtension92.FallbackValue;
		bindingExtension92.TypedBinding.TargetNullValue = bindingExtension92.TargetNullValue;
		BindingBase typedBinding92 = bindingExtension92.TypedBinding;
		label10.SetBinding(Label.FontFamilyProperty, typedBinding92);
		bindingExtension93.Mode = BindingMode.OneWay;
		bindingExtension93.Path = "ValueFontSize";
		bindingExtension93.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontSize")
		});
		bindingExtension93.TypedBinding.Mode = bindingExtension93.Mode;
		bindingExtension93.TypedBinding.Converter = bindingExtension93.Converter;
		bindingExtension93.TypedBinding.ConverterParameter = bindingExtension93.ConverterParameter;
		bindingExtension93.TypedBinding.StringFormat = bindingExtension93.StringFormat;
		bindingExtension93.TypedBinding.Source = bindingExtension93.Source;
		bindingExtension93.TypedBinding.UpdateSourceEventName = bindingExtension93.UpdateSourceEventName;
		bindingExtension93.TypedBinding.FallbackValue = bindingExtension93.FallbackValue;
		bindingExtension93.TypedBinding.TargetNullValue = bindingExtension93.TargetNullValue;
		BindingBase typedBinding93 = bindingExtension93.TypedBinding;
		label10.SetBinding(Label.FontSizeProperty, typedBinding93);
		bindingExtension94.Mode = BindingMode.OneWay;
		bindingExtension94.Path = "IsValueVisible";
		bindingExtension94.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsValueVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsValueVisible")
		});
		bindingExtension94.TypedBinding.Mode = bindingExtension94.Mode;
		bindingExtension94.TypedBinding.Converter = bindingExtension94.Converter;
		bindingExtension94.TypedBinding.ConverterParameter = bindingExtension94.ConverterParameter;
		bindingExtension94.TypedBinding.StringFormat = bindingExtension94.StringFormat;
		bindingExtension94.TypedBinding.Source = bindingExtension94.Source;
		bindingExtension94.TypedBinding.UpdateSourceEventName = bindingExtension94.UpdateSourceEventName;
		bindingExtension94.TypedBinding.FallbackValue = bindingExtension94.FallbackValue;
		bindingExtension94.TypedBinding.TargetNullValue = bindingExtension94.TargetNullValue;
		BindingBase typedBinding94 = bindingExtension94.TypedBinding;
		label10.SetBinding(VisualElement.IsVisibleProperty, typedBinding94);
		bindingExtension95.Path = "FirstLiveDataModel.TextValue";
		bindingExtension95.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataBaseModel)obj).TextValue, true);
				}
			}
			return ((string, bool))default;
		}, (DashboardItemViewModel P_0, string P_1) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					((LiveDataBaseModel)obj).TextValue = P_1;
				}
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "TextValue")
		});
		bindingExtension95.TypedBinding.Mode = bindingExtension95.Mode;
		bindingExtension95.TypedBinding.Converter = bindingExtension95.Converter;
		bindingExtension95.TypedBinding.ConverterParameter = bindingExtension95.ConverterParameter;
		bindingExtension95.TypedBinding.StringFormat = bindingExtension95.StringFormat;
		bindingExtension95.TypedBinding.Source = bindingExtension95.Source;
		bindingExtension95.TypedBinding.UpdateSourceEventName = bindingExtension95.UpdateSourceEventName;
		bindingExtension95.TypedBinding.FallbackValue = bindingExtension95.FallbackValue;
		bindingExtension95.TypedBinding.TargetNullValue = bindingExtension95.TargetNullValue;
		BindingBase typedBinding95 = bindingExtension95.TypedBinding;
		label10.SetBinding(Label.TextProperty, typedBinding95);
		bindingExtension96.Path = "ValueColor";
		bindingExtension96.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueColor")
		});
		bindingExtension96.TypedBinding.Mode = bindingExtension96.Mode;
		bindingExtension96.TypedBinding.Converter = bindingExtension96.Converter;
		bindingExtension96.TypedBinding.ConverterParameter = bindingExtension96.ConverterParameter;
		bindingExtension96.TypedBinding.StringFormat = bindingExtension96.StringFormat;
		bindingExtension96.TypedBinding.Source = bindingExtension96.Source;
		bindingExtension96.TypedBinding.UpdateSourceEventName = bindingExtension96.UpdateSourceEventName;
		bindingExtension96.TypedBinding.FallbackValue = bindingExtension96.FallbackValue;
		bindingExtension96.TypedBinding.TargetNullValue = bindingExtension96.TargetNullValue;
		BindingBase typedBinding96 = bindingExtension96.TypedBinding;
		label10.SetBinding(Label.TextColorProperty, typedBinding96);
		label10.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout2.Children.Add(label10);
		label11.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension97.Mode = BindingMode.OneWay;
		bindingExtension97.Path = "UnitsFontAttributes";
		bindingExtension97.TypedBinding = new TypedBinding<DashboardItemViewModel, FontAttributes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontAttributes, true) : default((FontAttributes, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontAttributes")
		});
		bindingExtension97.TypedBinding.Mode = bindingExtension97.Mode;
		bindingExtension97.TypedBinding.Converter = bindingExtension97.Converter;
		bindingExtension97.TypedBinding.ConverterParameter = bindingExtension97.ConverterParameter;
		bindingExtension97.TypedBinding.StringFormat = bindingExtension97.StringFormat;
		bindingExtension97.TypedBinding.Source = bindingExtension97.Source;
		bindingExtension97.TypedBinding.UpdateSourceEventName = bindingExtension97.UpdateSourceEventName;
		bindingExtension97.TypedBinding.FallbackValue = bindingExtension97.FallbackValue;
		bindingExtension97.TypedBinding.TargetNullValue = bindingExtension97.TargetNullValue;
		BindingBase typedBinding97 = bindingExtension97.TypedBinding;
		label11.SetBinding(Label.FontAttributesProperty, typedBinding97);
		bindingExtension98.Mode = BindingMode.OneTime;
		bindingExtension98.Path = "FontAutoScalingDashboard";
		bindingExtension98.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension98.TypedBinding.Mode = bindingExtension98.Mode;
		bindingExtension98.TypedBinding.Converter = bindingExtension98.Converter;
		bindingExtension98.TypedBinding.ConverterParameter = bindingExtension98.ConverterParameter;
		bindingExtension98.TypedBinding.StringFormat = bindingExtension98.StringFormat;
		bindingExtension98.TypedBinding.Source = bindingExtension98.Source;
		bindingExtension98.TypedBinding.UpdateSourceEventName = bindingExtension98.UpdateSourceEventName;
		bindingExtension98.TypedBinding.FallbackValue = bindingExtension98.FallbackValue;
		bindingExtension98.TypedBinding.TargetNullValue = bindingExtension98.TargetNullValue;
		BindingBase typedBinding98 = bindingExtension98.TypedBinding;
		label11.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding98);
		bindingExtension99.Mode = BindingMode.OneWay;
		bindingExtension99.Path = "UnitsFontFamily";
		bindingExtension99.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontFamily, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontFamily")
		});
		bindingExtension99.TypedBinding.Mode = bindingExtension99.Mode;
		bindingExtension99.TypedBinding.Converter = bindingExtension99.Converter;
		bindingExtension99.TypedBinding.ConverterParameter = bindingExtension99.ConverterParameter;
		bindingExtension99.TypedBinding.StringFormat = bindingExtension99.StringFormat;
		bindingExtension99.TypedBinding.Source = bindingExtension99.Source;
		bindingExtension99.TypedBinding.UpdateSourceEventName = bindingExtension99.UpdateSourceEventName;
		bindingExtension99.TypedBinding.FallbackValue = bindingExtension99.FallbackValue;
		bindingExtension99.TypedBinding.TargetNullValue = bindingExtension99.TargetNullValue;
		BindingBase typedBinding99 = bindingExtension99.TypedBinding;
		label11.SetBinding(Label.FontFamilyProperty, typedBinding99);
		bindingExtension100.Mode = BindingMode.OneWay;
		bindingExtension100.Path = "UnitsFontSize";
		bindingExtension100.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontSize")
		});
		bindingExtension100.TypedBinding.Mode = bindingExtension100.Mode;
		bindingExtension100.TypedBinding.Converter = bindingExtension100.Converter;
		bindingExtension100.TypedBinding.ConverterParameter = bindingExtension100.ConverterParameter;
		bindingExtension100.TypedBinding.StringFormat = bindingExtension100.StringFormat;
		bindingExtension100.TypedBinding.Source = bindingExtension100.Source;
		bindingExtension100.TypedBinding.UpdateSourceEventName = bindingExtension100.UpdateSourceEventName;
		bindingExtension100.TypedBinding.FallbackValue = bindingExtension100.FallbackValue;
		bindingExtension100.TypedBinding.TargetNullValue = bindingExtension100.TargetNullValue;
		BindingBase typedBinding100 = bindingExtension100.TypedBinding;
		label11.SetBinding(Label.FontSizeProperty, typedBinding100);
		bindingExtension101.Mode = BindingMode.OneWay;
		bindingExtension101.Path = "IsUnitsVisible";
		bindingExtension101.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsUnitsVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsUnitsVisible")
		});
		bindingExtension101.TypedBinding.Mode = bindingExtension101.Mode;
		bindingExtension101.TypedBinding.Converter = bindingExtension101.Converter;
		bindingExtension101.TypedBinding.ConverterParameter = bindingExtension101.ConverterParameter;
		bindingExtension101.TypedBinding.StringFormat = bindingExtension101.StringFormat;
		bindingExtension101.TypedBinding.Source = bindingExtension101.Source;
		bindingExtension101.TypedBinding.UpdateSourceEventName = bindingExtension101.UpdateSourceEventName;
		bindingExtension101.TypedBinding.FallbackValue = bindingExtension101.FallbackValue;
		bindingExtension101.TypedBinding.TargetNullValue = bindingExtension101.TargetNullValue;
		BindingBase typedBinding101 = bindingExtension101.TypedBinding;
		label11.SetBinding(VisualElement.IsVisibleProperty, typedBinding101);
		bindingExtension102.Path = "FirstLiveDataModel.Units";
		bindingExtension102.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					return (((LiveDataChartModelV2)obj).Units, true);
				}
			}
			return ((string, bool))default;
		}, (DashboardItemViewModel P_0, string P_1) =>
		{
			object obj = P_0;
			if (obj != null)
			{
				obj = ((DashboardItemViewModel)obj).FirstLiveDataModel;
				if (obj != null)
				{
					((LiveDataChartModelV2)obj).Units = P_1;
				}
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[2]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FirstLiveDataModel"),
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0.FirstLiveDataModel, "Units")
		});
		bindingExtension102.TypedBinding.Mode = bindingExtension102.Mode;
		bindingExtension102.TypedBinding.Converter = bindingExtension102.Converter;
		bindingExtension102.TypedBinding.ConverterParameter = bindingExtension102.ConverterParameter;
		bindingExtension102.TypedBinding.StringFormat = bindingExtension102.StringFormat;
		bindingExtension102.TypedBinding.Source = bindingExtension102.Source;
		bindingExtension102.TypedBinding.UpdateSourceEventName = bindingExtension102.UpdateSourceEventName;
		bindingExtension102.TypedBinding.FallbackValue = bindingExtension102.FallbackValue;
		bindingExtension102.TypedBinding.TargetNullValue = bindingExtension102.TargetNullValue;
		BindingBase typedBinding102 = bindingExtension102.TypedBinding;
		label11.SetBinding(Label.TextProperty, typedBinding102);
		bindingExtension103.Path = "UnitsTextColor";
		bindingExtension103.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsTextColor")
		});
		bindingExtension103.TypedBinding.Mode = bindingExtension103.Mode;
		bindingExtension103.TypedBinding.Converter = bindingExtension103.Converter;
		bindingExtension103.TypedBinding.ConverterParameter = bindingExtension103.ConverterParameter;
		bindingExtension103.TypedBinding.StringFormat = bindingExtension103.StringFormat;
		bindingExtension103.TypedBinding.Source = bindingExtension103.Source;
		bindingExtension103.TypedBinding.UpdateSourceEventName = bindingExtension103.UpdateSourceEventName;
		bindingExtension103.TypedBinding.FallbackValue = bindingExtension103.FallbackValue;
		bindingExtension103.TypedBinding.TargetNullValue = bindingExtension103.TargetNullValue;
		BindingBase typedBinding103 = bindingExtension103.TypedBinding;
		label11.SetBinding(Label.TextColorProperty, typedBinding103);
		label11.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		horizontalStackLayout2.Children.Add(label11);
		grid3.Children.Add(horizontalStackLayout2);
		label12.SetValue(Grid.ColumnProperty, 1);
		label12.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension104.Mode = BindingMode.OneTime;
		bindingExtension104.Path = "FontAutoScalingDashboard";
		bindingExtension104.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension104.TypedBinding.Mode = bindingExtension104.Mode;
		bindingExtension104.TypedBinding.Converter = bindingExtension104.Converter;
		bindingExtension104.TypedBinding.ConverterParameter = bindingExtension104.ConverterParameter;
		bindingExtension104.TypedBinding.StringFormat = bindingExtension104.StringFormat;
		bindingExtension104.TypedBinding.Source = bindingExtension104.Source;
		bindingExtension104.TypedBinding.UpdateSourceEventName = bindingExtension104.UpdateSourceEventName;
		bindingExtension104.TypedBinding.FallbackValue = bindingExtension104.FallbackValue;
		bindingExtension104.TypedBinding.TargetNullValue = bindingExtension104.TargetNullValue;
		BindingBase typedBinding104 = bindingExtension104.TypedBinding;
		label12.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding104);
		label12.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension105.Path = "ShowMultiChartValueNotCenter";
		bindingExtension105.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMultiChartValueNotCenter, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMultiChartValueNotCenter")
		});
		bindingExtension105.TypedBinding.Mode = bindingExtension105.Mode;
		bindingExtension105.TypedBinding.Converter = bindingExtension105.Converter;
		bindingExtension105.TypedBinding.ConverterParameter = bindingExtension105.ConverterParameter;
		bindingExtension105.TypedBinding.StringFormat = bindingExtension105.StringFormat;
		bindingExtension105.TypedBinding.Source = bindingExtension105.Source;
		bindingExtension105.TypedBinding.UpdateSourceEventName = bindingExtension105.UpdateSourceEventName;
		bindingExtension105.TypedBinding.FallbackValue = bindingExtension105.FallbackValue;
		bindingExtension105.TypedBinding.TargetNullValue = bindingExtension105.TargetNullValue;
		BindingBase typedBinding105 = bindingExtension105.TypedBinding;
		label12.SetBinding(VisualElement.IsVisibleProperty, typedBinding105);
		label12.SetValue(Label.LineBreakModeProperty, LineBreakMode.TailTruncation);
		label12.SetValue(Label.MaxLinesProperty, 1);
		label12.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid3.Children.Add(label12);
		grid5.Children.Add(grid3);
		grid4.SetValue(Grid.RowProperty, 3);
		grid4.SetValue(View.MarginProperty, new Thickness(0.0));
		grid4.SetValue(VisualElement.InputTransparentProperty, true);
		grid4.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		label13.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension106.Mode = BindingMode.OneTime;
		bindingExtension106.Path = "FontAutoScalingDashboard";
		bindingExtension106.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension106.TypedBinding.Mode = bindingExtension106.Mode;
		bindingExtension106.TypedBinding.Converter = bindingExtension106.Converter;
		bindingExtension106.TypedBinding.ConverterParameter = bindingExtension106.ConverterParameter;
		bindingExtension106.TypedBinding.StringFormat = bindingExtension106.StringFormat;
		bindingExtension106.TypedBinding.Source = bindingExtension106.Source;
		bindingExtension106.TypedBinding.UpdateSourceEventName = bindingExtension106.UpdateSourceEventName;
		bindingExtension106.TypedBinding.FallbackValue = bindingExtension106.FallbackValue;
		bindingExtension106.TypedBinding.TargetNullValue = bindingExtension106.TargetNullValue;
		BindingBase typedBinding106 = bindingExtension106.TypedBinding;
		label13.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding106);
		bindingExtension107.Path = "MinMaxAvgFontSize";
		bindingExtension107.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension107.TypedBinding.Mode = bindingExtension107.Mode;
		bindingExtension107.TypedBinding.Converter = bindingExtension107.Converter;
		bindingExtension107.TypedBinding.ConverterParameter = bindingExtension107.ConverterParameter;
		bindingExtension107.TypedBinding.StringFormat = bindingExtension107.StringFormat;
		bindingExtension107.TypedBinding.Source = bindingExtension107.Source;
		bindingExtension107.TypedBinding.UpdateSourceEventName = bindingExtension107.UpdateSourceEventName;
		bindingExtension107.TypedBinding.FallbackValue = bindingExtension107.FallbackValue;
		bindingExtension107.TypedBinding.TargetNullValue = bindingExtension107.TargetNullValue;
		BindingBase typedBinding107 = bindingExtension107.TypedBinding;
		label13.SetBinding(Label.FontSizeProperty, typedBinding107);
		label13.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension108.Path = "ShowAvg";
		bindingExtension108.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowAvg, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowAvg = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowAvg")
		});
		bindingExtension108.TypedBinding.Mode = bindingExtension108.Mode;
		bindingExtension108.TypedBinding.Converter = bindingExtension108.Converter;
		bindingExtension108.TypedBinding.ConverterParameter = bindingExtension108.ConverterParameter;
		bindingExtension108.TypedBinding.StringFormat = bindingExtension108.StringFormat;
		bindingExtension108.TypedBinding.Source = bindingExtension108.Source;
		bindingExtension108.TypedBinding.UpdateSourceEventName = bindingExtension108.UpdateSourceEventName;
		bindingExtension108.TypedBinding.FallbackValue = bindingExtension108.FallbackValue;
		bindingExtension108.TypedBinding.TargetNullValue = bindingExtension108.TargetNullValue;
		BindingBase typedBinding108 = bindingExtension108.TypedBinding;
		label13.SetBinding(VisualElement.IsVisibleProperty, typedBinding108);
		label13.SetValue(Label.MaxLinesProperty, 1);
		bindingExtension109.Path = "AvgText";
		bindingExtension109.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.AvgText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "AvgText")
		});
		bindingExtension109.TypedBinding.Mode = bindingExtension109.Mode;
		bindingExtension109.TypedBinding.Converter = bindingExtension109.Converter;
		bindingExtension109.TypedBinding.ConverterParameter = bindingExtension109.ConverterParameter;
		bindingExtension109.TypedBinding.StringFormat = bindingExtension109.StringFormat;
		bindingExtension109.TypedBinding.Source = bindingExtension109.Source;
		bindingExtension109.TypedBinding.UpdateSourceEventName = bindingExtension109.UpdateSourceEventName;
		bindingExtension109.TypedBinding.FallbackValue = bindingExtension109.FallbackValue;
		bindingExtension109.TypedBinding.TargetNullValue = bindingExtension109.TargetNullValue;
		BindingBase typedBinding109 = bindingExtension109.TypedBinding;
		label13.SetBinding(Label.TextProperty, typedBinding109);
		bindingExtension110.Path = "MinMaxAvgColor";
		bindingExtension110.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension110.TypedBinding.Mode = bindingExtension110.Mode;
		bindingExtension110.TypedBinding.Converter = bindingExtension110.Converter;
		bindingExtension110.TypedBinding.ConverterParameter = bindingExtension110.ConverterParameter;
		bindingExtension110.TypedBinding.StringFormat = bindingExtension110.StringFormat;
		bindingExtension110.TypedBinding.Source = bindingExtension110.Source;
		bindingExtension110.TypedBinding.UpdateSourceEventName = bindingExtension110.UpdateSourceEventName;
		bindingExtension110.TypedBinding.FallbackValue = bindingExtension110.FallbackValue;
		bindingExtension110.TypedBinding.TargetNullValue = bindingExtension110.TargetNullValue;
		BindingBase typedBinding110 = bindingExtension110.TypedBinding;
		label13.SetBinding(Label.TextColorProperty, typedBinding110);
		label13.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid4.Children.Add(label13);
		label14.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension111.Mode = BindingMode.OneTime;
		bindingExtension111.Path = "FontAutoScalingDashboard";
		bindingExtension111.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension111.TypedBinding.Mode = bindingExtension111.Mode;
		bindingExtension111.TypedBinding.Converter = bindingExtension111.Converter;
		bindingExtension111.TypedBinding.ConverterParameter = bindingExtension111.ConverterParameter;
		bindingExtension111.TypedBinding.StringFormat = bindingExtension111.StringFormat;
		bindingExtension111.TypedBinding.Source = bindingExtension111.Source;
		bindingExtension111.TypedBinding.UpdateSourceEventName = bindingExtension111.UpdateSourceEventName;
		bindingExtension111.TypedBinding.FallbackValue = bindingExtension111.FallbackValue;
		bindingExtension111.TypedBinding.TargetNullValue = bindingExtension111.TargetNullValue;
		BindingBase typedBinding111 = bindingExtension111.TypedBinding;
		label14.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding111);
		bindingExtension112.Path = "MinMaxAvgFontSize";
		bindingExtension112.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension112.TypedBinding.Mode = bindingExtension112.Mode;
		bindingExtension112.TypedBinding.Converter = bindingExtension112.Converter;
		bindingExtension112.TypedBinding.ConverterParameter = bindingExtension112.ConverterParameter;
		bindingExtension112.TypedBinding.StringFormat = bindingExtension112.StringFormat;
		bindingExtension112.TypedBinding.Source = bindingExtension112.Source;
		bindingExtension112.TypedBinding.UpdateSourceEventName = bindingExtension112.UpdateSourceEventName;
		bindingExtension112.TypedBinding.FallbackValue = bindingExtension112.FallbackValue;
		bindingExtension112.TypedBinding.TargetNullValue = bindingExtension112.TargetNullValue;
		BindingBase typedBinding112 = bindingExtension112.TypedBinding;
		label14.SetBinding(Label.FontSizeProperty, typedBinding112);
		label14.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		bindingExtension113.Path = "ShowMinMax";
		bindingExtension113.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMinMax, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMax = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMinMax")
		});
		bindingExtension113.TypedBinding.Mode = bindingExtension113.Mode;
		bindingExtension113.TypedBinding.Converter = bindingExtension113.Converter;
		bindingExtension113.TypedBinding.ConverterParameter = bindingExtension113.ConverterParameter;
		bindingExtension113.TypedBinding.StringFormat = bindingExtension113.StringFormat;
		bindingExtension113.TypedBinding.Source = bindingExtension113.Source;
		bindingExtension113.TypedBinding.UpdateSourceEventName = bindingExtension113.UpdateSourceEventName;
		bindingExtension113.TypedBinding.FallbackValue = bindingExtension113.FallbackValue;
		bindingExtension113.TypedBinding.TargetNullValue = bindingExtension113.TargetNullValue;
		BindingBase typedBinding113 = bindingExtension113.TypedBinding;
		label14.SetBinding(VisualElement.IsVisibleProperty, typedBinding113);
		label14.SetValue(Label.MaxLinesProperty, 1);
		bindingExtension114.Path = "MaxText";
		bindingExtension114.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MaxText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MaxText")
		});
		bindingExtension114.TypedBinding.Mode = bindingExtension114.Mode;
		bindingExtension114.TypedBinding.Converter = bindingExtension114.Converter;
		bindingExtension114.TypedBinding.ConverterParameter = bindingExtension114.ConverterParameter;
		bindingExtension114.TypedBinding.StringFormat = bindingExtension114.StringFormat;
		bindingExtension114.TypedBinding.Source = bindingExtension114.Source;
		bindingExtension114.TypedBinding.UpdateSourceEventName = bindingExtension114.UpdateSourceEventName;
		bindingExtension114.TypedBinding.FallbackValue = bindingExtension114.FallbackValue;
		bindingExtension114.TypedBinding.TargetNullValue = bindingExtension114.TargetNullValue;
		BindingBase typedBinding114 = bindingExtension114.TypedBinding;
		label14.SetBinding(Label.TextProperty, typedBinding114);
		bindingExtension115.Path = "MinMaxAvgColor";
		bindingExtension115.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension115.TypedBinding.Mode = bindingExtension115.Mode;
		bindingExtension115.TypedBinding.Converter = bindingExtension115.Converter;
		bindingExtension115.TypedBinding.ConverterParameter = bindingExtension115.ConverterParameter;
		bindingExtension115.TypedBinding.StringFormat = bindingExtension115.StringFormat;
		bindingExtension115.TypedBinding.Source = bindingExtension115.Source;
		bindingExtension115.TypedBinding.UpdateSourceEventName = bindingExtension115.UpdateSourceEventName;
		bindingExtension115.TypedBinding.FallbackValue = bindingExtension115.FallbackValue;
		bindingExtension115.TypedBinding.TargetNullValue = bindingExtension115.TargetNullValue;
		BindingBase typedBinding115 = bindingExtension115.TypedBinding;
		label14.SetBinding(Label.TextColorProperty, typedBinding115);
		label14.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid4.Children.Add(label14);
		label15.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		bindingExtension116.Mode = BindingMode.OneTime;
		bindingExtension116.Path = "FontAutoScalingDashboard";
		bindingExtension116.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FontAutoScalingDashboard, true) : default((bool, bool)), null, null);
		bindingExtension116.TypedBinding.Mode = bindingExtension116.Mode;
		bindingExtension116.TypedBinding.Converter = bindingExtension116.Converter;
		bindingExtension116.TypedBinding.ConverterParameter = bindingExtension116.ConverterParameter;
		bindingExtension116.TypedBinding.StringFormat = bindingExtension116.StringFormat;
		bindingExtension116.TypedBinding.Source = bindingExtension116.Source;
		bindingExtension116.TypedBinding.UpdateSourceEventName = bindingExtension116.UpdateSourceEventName;
		bindingExtension116.TypedBinding.FallbackValue = bindingExtension116.FallbackValue;
		bindingExtension116.TypedBinding.TargetNullValue = bindingExtension116.TargetNullValue;
		BindingBase typedBinding116 = bindingExtension116.TypedBinding;
		label15.SetBinding(Label.FontAutoScalingEnabledProperty, typedBinding116);
		bindingExtension117.Path = "MinMaxAvgFontSize";
		bindingExtension117.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgFontSize")
		});
		bindingExtension117.TypedBinding.Mode = bindingExtension117.Mode;
		bindingExtension117.TypedBinding.Converter = bindingExtension117.Converter;
		bindingExtension117.TypedBinding.ConverterParameter = bindingExtension117.ConverterParameter;
		bindingExtension117.TypedBinding.StringFormat = bindingExtension117.StringFormat;
		bindingExtension117.TypedBinding.Source = bindingExtension117.Source;
		bindingExtension117.TypedBinding.UpdateSourceEventName = bindingExtension117.UpdateSourceEventName;
		bindingExtension117.TypedBinding.FallbackValue = bindingExtension117.FallbackValue;
		bindingExtension117.TypedBinding.TargetNullValue = bindingExtension117.TargetNullValue;
		BindingBase typedBinding117 = bindingExtension117.TypedBinding;
		label15.SetBinding(Label.FontSizeProperty, typedBinding117);
		label15.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		bindingExtension118.Path = "ShowMinMax";
		bindingExtension118.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMinMax, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMax = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMinMax")
		});
		bindingExtension118.TypedBinding.Mode = bindingExtension118.Mode;
		bindingExtension118.TypedBinding.Converter = bindingExtension118.Converter;
		bindingExtension118.TypedBinding.ConverterParameter = bindingExtension118.ConverterParameter;
		bindingExtension118.TypedBinding.StringFormat = bindingExtension118.StringFormat;
		bindingExtension118.TypedBinding.Source = bindingExtension118.Source;
		bindingExtension118.TypedBinding.UpdateSourceEventName = bindingExtension118.UpdateSourceEventName;
		bindingExtension118.TypedBinding.FallbackValue = bindingExtension118.FallbackValue;
		bindingExtension118.TypedBinding.TargetNullValue = bindingExtension118.TargetNullValue;
		BindingBase typedBinding118 = bindingExtension118.TypedBinding;
		label15.SetBinding(VisualElement.IsVisibleProperty, typedBinding118);
		label15.SetValue(Label.MaxLinesProperty, 1);
		bindingExtension119.Path = "MinText";
		bindingExtension119.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinText, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinText")
		});
		bindingExtension119.TypedBinding.Mode = bindingExtension119.Mode;
		bindingExtension119.TypedBinding.Converter = bindingExtension119.Converter;
		bindingExtension119.TypedBinding.ConverterParameter = bindingExtension119.ConverterParameter;
		bindingExtension119.TypedBinding.StringFormat = bindingExtension119.StringFormat;
		bindingExtension119.TypedBinding.Source = bindingExtension119.Source;
		bindingExtension119.TypedBinding.UpdateSourceEventName = bindingExtension119.UpdateSourceEventName;
		bindingExtension119.TypedBinding.FallbackValue = bindingExtension119.FallbackValue;
		bindingExtension119.TypedBinding.TargetNullValue = bindingExtension119.TargetNullValue;
		BindingBase typedBinding119 = bindingExtension119.TypedBinding;
		label15.SetBinding(Label.TextProperty, typedBinding119);
		bindingExtension120.Path = "MinMaxAvgColor";
		bindingExtension120.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxAvgColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxAvgColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxAvgColor")
		});
		bindingExtension120.TypedBinding.Mode = bindingExtension120.Mode;
		bindingExtension120.TypedBinding.Converter = bindingExtension120.Converter;
		bindingExtension120.TypedBinding.ConverterParameter = bindingExtension120.ConverterParameter;
		bindingExtension120.TypedBinding.StringFormat = bindingExtension120.StringFormat;
		bindingExtension120.TypedBinding.Source = bindingExtension120.Source;
		bindingExtension120.TypedBinding.UpdateSourceEventName = bindingExtension120.UpdateSourceEventName;
		bindingExtension120.TypedBinding.FallbackValue = bindingExtension120.FallbackValue;
		bindingExtension120.TypedBinding.TargetNullValue = bindingExtension120.TargetNullValue;
		BindingBase typedBinding120 = bindingExtension120.TypedBinding;
		label15.SetBinding(Label.TextColorProperty, typedBinding120);
		label15.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid4.Children.Add(label15);
		grid5.Children.Add(grid4);
		chartDashboardItemContentView.SetValue(ContentView.ContentProperty, grid5);
	}
}
