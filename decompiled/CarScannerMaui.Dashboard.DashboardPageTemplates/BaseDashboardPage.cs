using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Dashboard.Views;
using CarScannerMaui.Settings;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using MR.Gestures;

namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public abstract class BaseDashboardPage : MR.Gestures.Grid
{
	public enum GestureModes
	{
		None,
		Move,
		ResizeWidth,
		ResizeHeight,
		ResizeBoth,
		ResizeWidthOrHeight,
		MoveAndResize
	}

	private bool isVertical = true;

	public List<DashboardItemViewModel> ItemsModels = new List<DashboardItemViewModel>();

	public ObservableCollection<BaseDashboardItemView> ViewsItems = new ObservableCollection<BaseDashboardItemView>();

	private bool _EditMode;

	private BaseDashboardItemView itemForSwap;

	private int _PageIndex;

	public string Title
	{
		get
		{
			return PageModel.Title;
		}
		set
		{
			if (PageModel.Title != value)
			{
				PageModel.Title = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public DashboardPageModel PageModel { get; protected set; }

	public virtual int ItemsCount { get; protected set; }

	public bool WasLoaded { get; set; }

	public bool EditMode
	{
		get
		{
			return _EditMode;
		}
		set
		{
			if (_EditMode != value)
			{
				_EditMode = value;
				OnPropertyChanged("EditMode");
				_ = _EditMode;
			}
		}
	}

	public bool UpdateInBackground
	{
		get
		{
			return PageModel.UpdateInBackground;
		}
		set
		{
			if (PageModel.UpdateInBackground != value)
			{
				PageModel.UpdateInBackground = value;
				OnPropertyChanged("UpdateInBackground");
			}
		}
	}

	public virtual string PreviewFile { get; }

	public GestureModes GestureMode { get; set; }

	public virtual DashboardTypes DashboardType { get; }

	public int PageIndex
	{
		get
		{
			return _PageIndex;
		}
		set
		{
			if (_PageIndex != value)
			{
				_PageIndex = value;
				OnPropertyChanged("PageIndex");
				OnPropertyChanged("PageIndexPlusOne");
			}
		}
	}

	public int PageIndexPlusOne => PageIndex + 1;

	public CarPlayDashboardStyle CarPlayStyle
	{
		get
		{
			return PageModel.CarPlayStyle;
		}
		set
		{
			PageModel.CarPlayStyle = value;
			OnPropertyChanged("CarPlayStyle");
		}
	}

	public event EventHandler PageLoaded;

	protected BaseDashboardPage()
	{
		SizeChanged += BaseDashboardPage_SizeChanged;
		SafeAreaEdges = SafeAreaEdges.None;
		FlowDirection = FlowDirection.LeftToRight;
	}

	protected virtual void OnPageLoaded()
	{
		PageLoaded?.Invoke(this, EventArgs.Empty);
	}

	private void BaseDashboardPage_SizeChanged(object? sender, EventArgs e)
	{
		if (!SharedSettings.Current.DashboardRearrangeOnRotation || ViewsItems == null || ViewsItems.Count < ItemsCount)
		{
			return;
		}
		bool flag = Height >= Width;
		if (flag != isVertical)
		{
			isVertical = flag;
			if (isVertical)
			{
				RotateVertical();
			}
			else
			{
				RotateHorizontal();
			}
		}
	}

	protected virtual void RotateHorizontal()
	{
	}

	protected virtual void RotateVertical()
	{
	}

	public virtual void SetItemPosition(int ItemIdx, int row, int col, int rowSpan, int colSpan)
	{
		if (ItemIdx < ViewsItems.Count)
		{
			BaseDashboardItemView bindable = ViewsItems[ItemIdx];
			Microsoft.Maui.Controls.Grid.SetRow((BindableObject)bindable, row);
			Microsoft.Maui.Controls.Grid.SetColumn((BindableObject)bindable, col);
			Microsoft.Maui.Controls.Grid.SetRowSpan((BindableObject)bindable, rowSpan);
			Microsoft.Maui.Controls.Grid.SetColumnSpan((BindableObject)bindable, colSpan);
		}
	}

	public virtual void SetItemPosition(int ItemIdx, int row, int col)
	{
		SetItemPosition(ItemIdx, row, col, 1, 1);
	}

	protected void SetRowsAndColumns(int rows, int columns)
	{
		ColumnDefinitions.Clear();
		RowDefinitions.Clear();
		for (int num = 0; num < rows; num++)
		{
			RowDefinition rowDefinition = new RowDefinition();
			rowDefinition.Height = GridLength.Star;
			RowDefinitions.Add(rowDefinition);
		}
		for (int num2 = 0; num2 < columns; num2++)
		{
			ColumnDefinition columnDefinition = new ColumnDefinition();
			columnDefinition.Width = GridLength.Star;
			ColumnDefinitions.Add(columnDefinition);
		}
	}

	protected override void OnParentSet()
	{
		base.OnParentSet();
		if (!WasLoaded)
		{
			WasLoaded = true;
			LoadControls();
		}
	}

	public virtual void LoadControls()
	{
		ViewsItems.Clear();
		foreach (DashboardItemViewModel itemsModel in ItemsModels)
		{
			BaseDashboardItemView baseDashboardItemView = new BaseDashboardItemView();
			baseDashboardItemView.BindingContext = itemsModel;
			ViewsItems.Add(baseDashboardItemView);
		}
		if (Width > Height)
		{
			RotateHorizontal();
		}
		else
		{
			RotateVertical();
		}
		foreach (BaseDashboardItemView viewsItem in ViewsItems)
		{
			Children.Add(viewsItem);
		}
		OnPageLoaded();
	}

	public static BaseDashboardPage BuildPageFromModel(DashboardPageModel model)
	{
		if (model == null)
		{
			throw new ArgumentException("model == null");
		}
		BaseDashboardPage baseDashboardPage = null;
		switch (model.DashboardType)
		{
		case DashboardTypes.Just1:
			baseDashboardPage = new Dash_just1();
			break;
		case DashboardTypes.Just2:
			baseDashboardPage = new Dash_just2();
			break;
		case DashboardTypes.Custom:
			baseDashboardPage = new Dash_CustomPage();
			break;
		case DashboardTypes.Dash_1_6:
			baseDashboardPage = new Dash_1_6();
			break;
		case DashboardTypes.OneAndTwo:
			baseDashboardPage = new Dash_1big2small();
			break;
		case DashboardTypes.FiveBigTop:
			baseDashboardPage = new Dash_1big4small_top();
			break;
		case DashboardTypes.Dash_2_1_1_2table:
			baseDashboardPage = new Dash_2_1_1_2table();
			break;
		case DashboardTypes.Dash_2_1_2_2:
			baseDashboardPage = new Dash_2_1_2_2();
			break;
		case DashboardTypes.Dash_3_1_1_3:
			baseDashboardPage = new Dash_3_1_1_3table();
			break;
		case DashboardTypes.Dash_3_1_2_2:
			baseDashboardPage = new Dash_3_1_2_2();
			break;
		case DashboardTypes.Dash_3_1_2_3:
			baseDashboardPage = new Dash_3_1_2_3();
			break;
		case DashboardTypes.Dash_3_1_3_3:
			baseDashboardPage = new Dash_3_1_3_3();
			break;
		case DashboardTypes.Dash_3_1_3:
			baseDashboardPage = new Dash_3_1_3table();
			break;
		case DashboardTypes.Dash_3_2_3:
			baseDashboardPage = new Dash_3_2_3();
			break;
		case DashboardTypes.Dash_3_3_1_3_3:
			baseDashboardPage = new Dash_3_3_1_3_3();
			break;
		case DashboardTypes.ThreeInARow:
			baseDashboardPage = new Dash_3vertical();
			break;
		case DashboardTypes.Dash_3x3:
			baseDashboardPage = new Dash_3x3();
			break;
		case DashboardTypes.Dash_3x3_w_vert_spaces:
			baseDashboardPage = new Dash_3x3_w_vert_spaces();
			break;
		case DashboardTypes.Dash_3x4:
			baseDashboardPage = new Dash_3x4table();
			break;
		case DashboardTypes.Dash_3x5table:
			baseDashboardPage = new Dash_3x5table();
			break;
		case DashboardTypes.Dash_4square_6lines:
			baseDashboardPage = new Dash_4square_6lines();
			break;
		case DashboardTypes.FourTable:
			baseDashboardPage = new Dash_4table();
			break;
		case DashboardTypes.FourVertical:
			baseDashboardPage = new Dash_4vertical();
			break;
		case DashboardTypes.Dash_4x4:
			baseDashboardPage = new Dash_4x4();
			break;
		case DashboardTypes.Dash_4x5:
			baseDashboardPage = new Dash_4x5();
			break;
		case DashboardTypes.Dash_4x6:
			baseDashboardPage = new Dash_4x6();
			break;
		case DashboardTypes.FiveBigCenter:
			baseDashboardPage = new Dash_5_big_in_center();
			break;
		case DashboardTypes.Dash_5Vertical:
			baseDashboardPage = new Dash_5vertical();
			break;
		case DashboardTypes.Dash_5x2:
			baseDashboardPage = new Dash_5x2();
			break;
		case DashboardTypes.Dash_5x5:
			baseDashboardPage = new Dash_5x5();
			break;
		case DashboardTypes.Dash_6_2_1_2_1:
			baseDashboardPage = new Dash_6_2_1_2_1();
			break;
		case DashboardTypes.SixTable:
			baseDashboardPage = new Dash_6table();
			break;
		case DashboardTypes.Dash_6x5:
			baseDashboardPage = new Dash_6x5();
			break;
		case DashboardTypes.EightTable:
			baseDashboardPage = new Dash_8table();
			break;
		case DashboardTypes.Dash_8vertical:
			baseDashboardPage = new Dash_8vertical();
			break;
		default:
			model.DashboardType = DashboardTypes.Custom;
			baseDashboardPage = new Dash_CustomPage();
			break;
		}
		baseDashboardPage.PageModel = model;
		foreach (DashboardItem item4 in model.Items)
		{
			DashboardItemViewModel item = new DashboardItemViewModel(item4);
			baseDashboardPage.ItemsModels.Add(item);
		}
		if (model.DashboardType != DashboardTypes.Custom && model.Items.Count < baseDashboardPage.ItemsCount)
		{
			int num = baseDashboardPage.ItemsCount - model.Items.Count;
			for (int num2 = 0; num2 < num; num2++)
			{
				DashboardItem item2 = new DashboardItem
				{
					ItemType = DashboardItemTypes.EmptyPlace,
					CustomName = App.LocalizationManager["pid_Empty"]
				};
				switch (SharedSettings.Current.DashboardTheme)
				{
				case DashboardThemes.Light:
					item2.ApplyLightTheme();
					break;
				case DashboardThemes.Dark:
					item2.ApplyDarkTheme();
					break;
				case DashboardThemes.CarScanner:
					item2.ApplyCarScannerTheme();
					break;
				}
				DashboardItemViewModel item3 = new DashboardItemViewModel(item2);
				baseDashboardPage.ItemsModels.Add(item3);
			}
		}
		return baseDashboardPage;
	}

	internal async void StartItemSwap(BaseDashboardItemView dashItemView)
	{
		if (itemForSwap != null)
		{
			foreach (IView child in Children)
			{
				if (child is BaseDashboardItemView baseDashboardItemView)
				{
					baseDashboardItemView.Tapped -= _targetDashItem_TappedForSwap;
					baseDashboardItemView.HideDragResizeOrSwapFrame();
				}
			}
			itemForSwap = null;
		}
		itemForSwap = dashItemView;
		foreach (IView child2 in Children)
		{
			if (child2 is BaseDashboardItemView baseDashboardItemView2)
			{
				baseDashboardItemView2.Tapped -= _targetDashItem_TappedForSwap;
				baseDashboardItemView2.Tapped += _targetDashItem_TappedForSwap;
				if (baseDashboardItemView2 != dashItemView)
				{
					baseDashboardItemView2.ShowSwapFrame();
				}
			}
		}
	}

	private void _targetDashItem_TappedForSwap(object? sender, TapEventArgs e)
	{
		foreach (IView child in Children)
		{
			if (child is BaseDashboardItemView baseDashboardItemView)
			{
				baseDashboardItemView.Tapped -= _targetDashItem_TappedForSwap;
				baseDashboardItemView.HideDragResizeOrSwapFrame();
			}
		}
		if (itemForSwap != null && sender is BaseDashboardItemView item)
		{
			if (sender == itemForSwap)
			{
				itemForSwap = null;
				return;
			}
			int index = Children.IndexOf(itemForSwap);
			int index2 = Children.IndexOf(item);
			Swap(ItemsModels, index, index2);
			ReloadControls();
			DashboardXamlPage.Instance?.SaveDashboardConfiguration();
		}
	}

	public virtual void ReloadControls()
	{
		DashboardXamlPage.Instance?.UnsubscribeFromDashboardItemsEvents(this);
		Children.Clear();
		LoadControls();
		DashboardXamlPage.Instance?.SubscribeForDashboardItemsEvents(this);
	}

	public static void Swap<T>(IList<T> list, int index1, int index2)
	{
		if (index1 != index2 && index1 >= 0 && index2 >= 0 && index1 < list.Count && index2 < list.Count)
		{
			T value = list[index1];
			list[index1] = list[index2];
			list[index2] = value;
		}
	}

	internal virtual void ClearResources()
	{
		foreach (IView child in Children)
		{
			if (child is BaseDashboardItemView baseDashboardItemView)
			{
				baseDashboardItemView.ClearResources();
				baseDashboardItemView.Tapped -= _targetDashItem_TappedForSwap;
			}
			if (!(child is Layout layout))
			{
				continue;
			}
			foreach (IView item in layout)
			{
				if (item is BaseDashboardItemView baseDashboardItemView2)
				{
					baseDashboardItemView2.ClearResources();
				}
			}
		}
		Children.Clear();
		ViewsItems.Clear();
	}
}
