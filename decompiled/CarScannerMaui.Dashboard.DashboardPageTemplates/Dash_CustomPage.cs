using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Dashboard.Views;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.Settings.SettingsPages;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using MR.Gestures;

namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_CustomPage : BaseDashboardPage
{
	public new enum GestureModes
	{
		None,
		MoveAndResize
	}

	private enum PanModes
	{
		None,
		Move,
		ResizeUp,
		ResizeDown,
		ResizeLeft,
		ResizeRight,
		ResizeTopLeft,
		ResizeTopRight,
		ResizeBottomLeft,
		ResizeBottomRight
	}

	public enum Orientations
	{
		Vertical,
		Horizontal
	}

	private MR.Gestures.AbsoluteLayout absLayout;

	private Microsoft.Maui.Controls.Label lbHint;

	private const double AlignStep = 10.0;

	private double min_size = 50.0;

	private PanModes _panMode;

	private BaseDashboardItemView _DraggingControl;

	private GestureModes _GestureMode;

	private bool _panStarted;

	private double _panStartPointX;

	private double _panStartPointY;

	public override string PreviewFile => "dash_custom.png";

	public Orientations Orientation
	{
		get
		{
			if (Width > Height)
			{
				return Orientations.Horizontal;
			}
			return Orientations.Vertical;
		}
	}

	public override int ItemsCount => ViewsItems.Count;

	public BaseDashboardItemView DraggingControl
	{
		get
		{
			return _DraggingControl;
		}
		set
		{
			if (value != _DraggingControl)
			{
				_DraggingControl?.HideDragResizeOrSwapFrame();
				_DraggingControl = value;
				if (value == null)
				{
					GestureMode = GestureModes.None;
					EditMode = false;
					DashboardXamlPage.Instance?.SaveDashboardConfiguration();
				}
				else
				{
					GestureMode = GestureModes.MoveAndResize;
					_DraggingControl.ShowDragResizeFrame();
					EditMode = true;
				}
			}
		}
	}

	public override DashboardTypes DashboardType => DashboardTypes.Custom;

	public new GestureModes GestureMode
	{
		get
		{
			return _GestureMode;
		}
		private set
		{
			try
			{
				_GestureMode = value;
				OnPropertyChanged("GestureMode");
				LifecycleLogger.Log("GestureMode=" + GestureMode, "GestureMode", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardPageTemplates\\Dash_CustomPage.cs", 202);
				switch (value)
				{
				case GestureModes.None:
				{
					BaseDashboardItemView draggingControl2 = DraggingControl;
					if (draggingControl2 != null)
					{
						draggingControl2.Panned -= DashboardItemView_Panned;
						draggingControl2.Panning -= DashboardItemView_Panning;
						draggingControl2.Pinching -= AbsLayout_Pinching;
						draggingControl2.Pinched -= AbsLayout_Pinched;
					}
					EditMode = false;
					break;
				}
				case GestureModes.MoveAndResize:
				{
					BaseDashboardItemView draggingControl = DraggingControl;
					if (draggingControl != null)
					{
						draggingControl.Panned -= DashboardItemView_Panned;
						draggingControl.Panning -= DashboardItemView_Panning;
						draggingControl.Panned += DashboardItemView_Panned;
						draggingControl.Panning += DashboardItemView_Panning;
						draggingControl.Pinching -= AbsLayout_Pinching;
						draggingControl.Pinched -= AbsLayout_Pinched;
						draggingControl.Pinching += AbsLayout_Pinching;
						draggingControl.Pinched += AbsLayout_Pinched;
					}
					EditMode = true;
					break;
				}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public Dash_CustomPage()
	{
		absLayout = new MR.Gestures.AbsoluteLayout();
		absLayout.HorizontalOptions = LayoutOptions.Fill;
		absLayout.VerticalOptions = LayoutOptions.Fill;
		lbHint = new Microsoft.Maui.Controls.Label
		{
			Text = Translate.GetString("Dashboard_DoubleTapToAddNew"),
			InputTransparent = true,
			VerticalTextAlignment = TextAlignment.Center,
			HorizontalTextAlignment = TextAlignment.Center,
			TextColor = Colors.Red,
			FontAttributes = FontAttributes.Bold,
			LineBreakMode = LineBreakMode.WordWrap,
			IsVisible = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		lbHint.FontSize = (double)Application.Current.Resources["HeaderFontSize"];
		absLayout.ChildAdded += AbsLayout_ChildAdded;
		absLayout.ChildRemoved += AbsLayout_ChildRemoved;
		absLayout.Tapped += AbsLayout_Tapped;
		absLayout.DoubleTapped += AbsLayout_DoubleTapped;
		RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Star
		});
		ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		Microsoft.Maui.Controls.Grid.SetRow((BindableObject)absLayout, 0);
		Microsoft.Maui.Controls.Grid.SetColumn((BindableObject)absLayout, 0);
		Children.Add(absLayout);
		Microsoft.Maui.Controls.Grid.SetRow((BindableObject)lbHint, 0);
		Microsoft.Maui.Controls.Grid.SetColumn((BindableObject)lbHint, 0);
		Children.Add(lbHint);
		SizeChanged += Dash_CustomPage_SizeChanged;
	}

	private void AbsLayout_ChildRemoved(object sender, ElementEventArgs e)
	{
		UpdateLabelHint();
	}

	private void AbsLayout_ChildAdded(object sender, ElementEventArgs e)
	{
		UpdateLabelHint();
	}

	private void UpdateLabelHint()
	{
		if (absLayout.Children.Count > 0)
		{
			lbHint.IsVisible = false;
		}
		else
		{
			lbHint.IsVisible = true;
		}
	}

	public override void LoadControls()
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
			absLayout.Children.Add(viewsItem);
		}
		UpdateLabelHint();
		OnPageLoaded();
	}

	public void UpdateViewItem(BaseDashboardItemView view)
	{
		if (view.BindingContext is DashboardItemViewModel { PositionX: var num, PositionY: var num2, DesiredWidth: var desiredWidth, DesiredHeight: var desiredHeight } dashboardItemViewModel)
		{
			if (Orientation == Orientations.Horizontal)
			{
				num2 = dashboardItemViewModel.PositionX;
				num = dashboardItemViewModel.PositionY;
			}
			if (num2 + desiredHeight > Height)
			{
				num2 = Height - desiredHeight;
			}
			if (num + desiredWidth > Width)
			{
				num = Width - desiredWidth;
			}
			if (num2 < 0.0)
			{
				num2 = 0.0;
			}
			if (num < 0.0)
			{
				num = 0.0;
			}
			Microsoft.Maui.Controls.AbsoluteLayout.SetLayoutBounds((BindableObject)view, new Rect(num, num2, Microsoft.Maui.Controls.AbsoluteLayout.AutoSize, Microsoft.Maui.Controls.AbsoluteLayout.AutoSize));
			view.WidthRequest = desiredWidth;
			view.HeightRequest = desiredHeight;
		}
	}

	private async void AbsLayout_DoubleTapped(object sender, TapEventArgs e)
	{
		LifecycleLogger.LogFire("AbsLayout_DoubleTapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardPageTemplates\\Dash_CustomPage.cs", 275);
		if (!absLayout.Children.Any((IView view) => (view as VisualElement).Bounds.Contains(e.Center)) && e.NumberOfTaps == 2)
		{
			await AskUserToAddNewItemAsync(e.Center);
		}
	}

	public async Task AskUserToAddNewItemAsync(Point center)
	{
		LifecycleLogger.LogFire("AskUserToAddNewItemAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardPageTemplates\\Dash_CustomPage.cs", 287);
		IPID pid_selected = await PIDSelector.SelectPIDAsync();
		if (pid_selected == null)
		{
			return;
		}
		DashboardItem dashboardItem = await DashboardItemTypeSelector.SelectItemType(pid_selected);
		if (dashboardItem != null)
		{
			dashboardItem.DataSources = new List<DashboardItemDataSource>
			{
				new DashboardItemDataSource
				{
					PID_Id = pid_selected.Id,
					ItemColor = Colors.Red
				}
			};
			dashboardItem.Minimum = (double.IsFinite(pid_selected.Minimum) ? pid_selected.Minimum : 0.0);
			dashboardItem.Maximum = (double.IsFinite(pid_selected.Maximum) ? pid_selected.Maximum : 100.0);
			switch (SharedSettings.Current.DashboardTheme)
			{
			case DashboardThemes.CarScanner:
				dashboardItem.ApplyCarScannerTheme();
				break;
			case DashboardThemes.Dark:
				dashboardItem.ApplyDarkTheme();
				break;
			case DashboardThemes.Light:
				dashboardItem.ApplyLightTheme();
				break;
			}
			double num = Math.Round(((DeviceDisplay.MainDisplayInfo.Width > DeviceDisplay.MainDisplayInfo.Height) ? DeviceDisplay.MainDisplayInfo.Height : DeviceDisplay.MainDisplayInfo.Width) / DeviceDisplay.MainDisplayInfo.Density / 2.5, 0);
			dashboardItem.PositionX = center.X;
			dashboardItem.PositionY = center.Y;
			dashboardItem.DesiredWidth = num;
			dashboardItem.DesiredHeight = num;
			double num2 = ((Width > Height) ? Width : Height);
			double num3 = ((Height > Width) ? Height : Width);
			if (dashboardItem.PositionX + dashboardItem.DesiredWidth > num2)
			{
				dashboardItem.PositionX = num2 - dashboardItem.DesiredWidth;
			}
			if (dashboardItem.PositionY + dashboardItem.DesiredHeight > num2)
			{
				dashboardItem.PositionY = num3 - dashboardItem.DesiredHeight;
			}
			DashboardItemViewModel bindingContext = new DashboardItemViewModel(dashboardItem);
			BaseDashboardItemView item = new BaseDashboardItemView
			{
				BindingContext = bindingContext
			};
			AddNewItem(item);
			DashboardXamlPage.Instance?.SaveDashboardConfiguration();
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
		}
	}

	public void AddNewItem(BaseDashboardItemView item)
	{
		ViewsItems.Add(item);
		absLayout.Children.Add(item);
		ItemsModels.Add(item.VM);
		UpdateViewItem(item);
		DashboardXamlPage.Instance?.UpdatePage();
	}

	private void AbsLayout_Pinched(object sender, PinchEventArgs e)
	{
		if (DraggingControl != null)
		{
			if (SharedSettings.Current.DashboardAlignItemsToGrid)
			{
				DraggingControl.VM.DesiredWidth = Math.Round(DraggingControl.VM.DesiredWidth / 10.0) * 10.0;
				DraggingControl.VM.DesiredHeight = Math.Round(DraggingControl.VM.DesiredHeight / 10.0) * 10.0;
				UpdateViewItem(DraggingControl);
			}
			DashboardXamlPage.Instance?.SaveDashboardConfiguration();
		}
	}

	private void AbsLayout_Pinching(object sender, PinchEventArgs e)
	{
		if (GestureMode == GestureModes.None || e.Touches == null || e.Touches.Length != 2 || DraggingControl == null || !double.IsFinite(e.DeltaScale))
		{
			return;
		}
		if (GestureMode == GestureModes.MoveAndResize)
		{
			bool flag = false;
			double num = Bounds.Height - DraggingControl.Y;
			double num2 = Bounds.Width - DraggingControl.X;
			double num3 = DraggingControl.VM.DesiredHeight * e.DeltaScale;
			if (num3 < min_size)
			{
				num3 = min_size;
				flag = true;
			}
			if (num3 > num)
			{
				num3 = num;
				flag = true;
			}
			double num4 = DraggingControl.VM.DesiredWidth * e.DeltaScale;
			if (num4 < min_size)
			{
				num4 = min_size;
				flag = true;
			}
			if (num4 > num2)
			{
				num4 = num2;
				flag = true;
			}
			if (!flag)
			{
				DraggingControl.VM.DesiredHeight = Math.Round(num3, 0);
				DraggingControl.VM.DesiredWidth = Math.Round(num4, 0);
			}
		}
		UpdateViewItem(DraggingControl);
	}

	private void Dash_CustomPage_SizeChanged(object sender, EventArgs e)
	{
		foreach (BaseDashboardItemView viewsItem in ViewsItems)
		{
			UpdateViewItem(viewsItem);
		}
	}

	private void AbsLayout_Tapped(object sender, TapEventArgs e)
	{
		if (absLayout != null)
		{
			absLayout.Children.Any((IView view) => view != null && view is VisualElement { Bounds: var bounds } && bounds.Contains(e.Center));
			if (DraggingControl != null)
			{
				DraggingControl = null;
				DashboardXamlPage.Instance?.SaveDashboardConfiguration();
			}
			if (e != null && e.NumberOfTaps == 1)
			{
				DashboardXamlPage.Instance?.ShowTopBarAsync();
			}
		}
	}

	public void DisableMoveAndResizeMode()
	{
		if (DraggingControl != null)
		{
			DraggingControl = null;
			DashboardXamlPage.Instance?.SaveDashboardConfiguration();
		}
	}

	private void DashboardItemView_Panned(object sender, PanEventArgs e)
	{
		_panStarted = false;
		_panMode = PanModes.None;
		_panStartPointX = 0.0;
		_panStartPointY = 0.0;
		if (DraggingControl != null && DraggingControl.BindingContext != null && DraggingControl.BindingContext is DashboardItemViewModel dashboardItemViewModel)
		{
			if (SharedSettings.Current.DashboardAlignItemsToGrid)
			{
				dashboardItemViewModel.PositionX = Math.Round(dashboardItemViewModel.PositionX / 10.0) * 10.0;
				dashboardItemViewModel.PositionY = Math.Round(dashboardItemViewModel.PositionY / 10.0) * 10.0;
				UpdateViewItem(DraggingControl);
			}
			DashboardXamlPage.Instance?.SaveDashboardConfiguration();
		}
	}

	private async void DashboardItemView_Panning(object sender, PanEventArgs e)
	{
		if (e.Touches == null || e.Touches.Length != 1 || DraggingControl == null || !double.IsFinite(e.DeltaDistance.X) || !double.IsFinite(e.DeltaDistance.Y) || DraggingControl.BindingContext == null || DraggingControl.VM == null)
		{
			return;
		}
		Point point = e.Touches[0];
		Rect rect = new Rect(DraggingControl.Width * 0.33, DraggingControl.Height * 0.33, DraggingControl.Width * 0.33, DraggingControl.Height * 0.33);
		Rect rect2 = new Rect(DraggingControl.Width * 0.25, DraggingControl.Height * -0.25, DraggingControl.Width * 0.5, DraggingControl.Height * 0.5);
		Rect rect3 = new Rect(DraggingControl.Width * 0.25, DraggingControl.Height * 0.75, DraggingControl.Width * 0.5, DraggingControl.Height * 0.5);
		Rect rect4 = new Rect(DraggingControl.Width * -0.25, DraggingControl.Height * 0.25, DraggingControl.Width * 0.5, DraggingControl.Height * 0.5);
		Rect rect5 = new Rect(DraggingControl.Width * 0.75, DraggingControl.Height * 0.25, DraggingControl.Width * 0.5, DraggingControl.Height * 0.5);
		Rect rect6 = new Rect(DraggingControl.Width * -0.25, DraggingControl.Height * -0.25, DraggingControl.Width * 0.25, DraggingControl.Height * 0.25);
		Rect rect7 = new Rect(DraggingControl.Width * 0.75, DraggingControl.Height * -0.25, DraggingControl.Width * 1.25, DraggingControl.Height * 0.25);
		Rect rect8 = new Rect(DraggingControl.Width * -0.25, DraggingControl.Height * 0.75, DraggingControl.Width * 0.25, DraggingControl.Height * 1.25);
		Rect rect9 = new Rect(DraggingControl.Width * 0.75, DraggingControl.Height * 0.75, DraggingControl.Width * 1.25, DraggingControl.Height * 1.25);
		if (!_panStarted)
		{
			if (rect.Contains(point))
			{
				_panMode = PanModes.Move;
				_panStarted = true;
			}
			else if (rect2.Contains(point))
			{
				_panMode = PanModes.ResizeUp;
				_panStarted = true;
			}
			else if (rect3.Contains(point))
			{
				_panMode = PanModes.ResizeDown;
				_panStarted = true;
			}
			else if (rect4.Contains(point))
			{
				_panMode = PanModes.ResizeLeft;
				_panStarted = true;
			}
			else if (rect5.Contains(point))
			{
				_panMode = PanModes.ResizeRight;
				_panStarted = true;
			}
			else if (rect6.Contains(point))
			{
				_panMode = PanModes.ResizeTopLeft;
				_panStarted = true;
			}
			else if (rect7.Contains(point))
			{
				_panMode = PanModes.ResizeTopRight;
				_panStarted = true;
			}
			else if (rect8.Contains(point))
			{
				_panMode = PanModes.ResizeBottomLeft;
				_panStarted = true;
			}
			else if (rect9.Contains(point))
			{
				_panMode = PanModes.ResizeBottomRight;
				_panStarted = true;
			}
			if (_panStarted)
			{
				_panStartPointX = point.X;
				_panStartPointY = point.Y;
			}
		}
		if (!_panStarted)
		{
			return;
		}
		switch (_panMode)
		{
		case PanModes.Move:
			Panning_Move(e, point);
			break;
		case PanModes.ResizeRight:
		{
			double num15 = point.X;
			if (num15 < min_size)
			{
				num15 = min_size;
			}
			double num16 = Width - DraggingControl.VM.PositionX;
			if (num15 > num16)
			{
				num15 = num16;
			}
			DraggingControl.VM.DesiredWidth = num15;
			UpdateViewItem(DraggingControl);
			break;
		}
		case PanModes.ResizeLeft:
		{
			double num25 = DraggingControl.VM.DesiredWidth - point.X;
			if (num25 < min_size)
			{
				num25 = min_size;
			}
			if (Orientation == Orientations.Vertical)
			{
				double positionX2 = DraggingControl.VM.PositionX + point.X;
				DraggingControl.VM.PositionX = positionX2;
				DraggingControl.VM.DesiredWidth = num25;
			}
			else
			{
				double positionY2 = DraggingControl.VM.PositionY + point.X;
				DraggingControl.VM.PositionY = positionY2;
				DraggingControl.VM.DesiredWidth = num25;
			}
			UpdateViewItem(DraggingControl);
			break;
		}
		case PanModes.ResizeDown:
		{
			double num7 = point.Y;
			if (num7 < min_size)
			{
				num7 = min_size;
			}
			double num8 = Height - DraggingControl.VM.PositionY;
			if (Orientation == Orientations.Horizontal)
			{
				num8 = Height - DraggingControl.VM.PositionX;
			}
			if (num7 > num8)
			{
				num7 = num8;
			}
			DraggingControl.VM.DesiredHeight = num7;
			UpdateViewItem(DraggingControl);
			break;
		}
		case PanModes.ResizeUp:
			if (Orientation == Orientations.Vertical)
			{
				if (DraggingControl.VM.PositionY + point.Y < 0.0)
				{
					DraggingControl.VM.DesiredHeight = DraggingControl.VM.PositionY + DraggingControl.VM.DesiredHeight;
					DraggingControl.VM.PositionY = 0.0;
				}
				else
				{
					double num9 = DraggingControl.VM.DesiredHeight - point.Y;
					if (num9 < min_size)
					{
						num9 = min_size;
					}
					double num10 = DraggingControl.VM.PositionY + point.Y;
					double num11 = Height - DraggingControl.VM.PositionY;
					if (num9 > num11)
					{
						num9 = num11;
					}
					if (num10 < 0.0)
					{
						num10 = 0.0;
					}
					DraggingControl.VM.PositionY = num10;
					DraggingControl.VM.DesiredHeight = num9;
				}
			}
			else if (DraggingControl.VM.PositionX + point.Y < 0.0)
			{
				DraggingControl.VM.DesiredHeight = DraggingControl.VM.PositionX + DraggingControl.VM.DesiredHeight;
				DraggingControl.VM.PositionX = 0.0;
			}
			else
			{
				double num12 = DraggingControl.VM.DesiredHeight - point.Y;
				if (num12 < min_size)
				{
					num12 = min_size;
				}
				double num13 = DraggingControl.VM.PositionX + point.Y;
				double num14 = Height - DraggingControl.VM.PositionX;
				if (num12 > num14)
				{
					num12 = num14;
				}
				if (num13 < 0.0)
				{
					num13 = 0.0;
				}
				DraggingControl.VM.PositionX = num13;
				DraggingControl.VM.DesiredHeight = num12;
			}
			UpdateViewItem(DraggingControl);
			break;
		case PanModes.ResizeBottomRight:
			if (Orientation == Orientations.Vertical)
			{
				double num34 = point.Y;
				if (num34 < min_size)
				{
					num34 = min_size;
				}
				double num35 = Height - DraggingControl.VM.PositionY;
				if (num34 > num35)
				{
					num34 = num35;
				}
				DraggingControl.VM.DesiredHeight = num34;
				double num36 = point.X;
				if (num36 < min_size)
				{
					num36 = min_size;
				}
				num35 = Width - DraggingControl.VM.PositionX;
				if (num36 > num35)
				{
					num36 = num35;
				}
				DraggingControl.VM.DesiredWidth = num36;
			}
			else
			{
				double num37 = point.Y;
				if (num37 < min_size)
				{
					num37 = min_size;
				}
				double num38 = Height - DraggingControl.VM.PositionX;
				if (num37 > num38)
				{
					num37 = num38;
				}
				DraggingControl.VM.DesiredHeight = num37;
				double num39 = point.X;
				if (num39 < min_size)
				{
					num39 = min_size;
				}
				num38 = Width - DraggingControl.VM.PositionY;
				if (num39 > num38)
				{
					num39 = num38;
				}
				DraggingControl.VM.DesiredWidth = num39;
			}
			UpdateViewItem(DraggingControl);
			break;
		case PanModes.ResizeTopRight:
			if (Orientation == Orientations.Vertical)
			{
				double num17 = point.X;
				if (num17 < min_size)
				{
					num17 = min_size;
				}
				double num18 = Width - DraggingControl.VM.PositionX;
				if (num17 > num18)
				{
					num17 = num18;
				}
				DraggingControl.VM.DesiredWidth = num17;
				if (DraggingControl.VM.PositionY + point.Y < 0.0)
				{
					DraggingControl.VM.DesiredHeight = DraggingControl.VM.PositionY + DraggingControl.VM.DesiredHeight;
					DraggingControl.VM.PositionY = 0.0;
				}
				else
				{
					double num19 = DraggingControl.VM.DesiredHeight - point.Y;
					if (num19 < min_size)
					{
						num19 = min_size;
					}
					double num20 = DraggingControl.VM.PositionY + point.Y;
					num18 = Height - DraggingControl.VM.PositionY;
					if (num19 > num18)
					{
						num19 = num18;
					}
					if (num20 < 0.0)
					{
						num20 = 0.0;
					}
					DraggingControl.VM.PositionY = num20;
					DraggingControl.VM.DesiredHeight = num19;
				}
			}
			else
			{
				double num21 = point.X;
				if (num21 < min_size)
				{
					num21 = min_size;
				}
				double num22 = Width - DraggingControl.VM.PositionY;
				if (num21 > num22)
				{
					num21 = num22;
				}
				DraggingControl.VM.DesiredWidth = num21;
				if (DraggingControl.VM.PositionX + point.Y < 0.0)
				{
					DraggingControl.VM.DesiredHeight = DraggingControl.VM.PositionX + DraggingControl.VM.DesiredHeight;
					DraggingControl.VM.PositionX = 0.0;
				}
				else
				{
					double num23 = DraggingControl.VM.DesiredHeight - point.Y;
					if (num23 < min_size)
					{
						num23 = min_size;
					}
					double num24 = DraggingControl.VM.PositionX + point.Y;
					num22 = Height - DraggingControl.VM.PositionX;
					if (num23 > num22)
					{
						num23 = num22;
					}
					if (num24 < 0.0)
					{
						num24 = 0.0;
					}
					DraggingControl.VM.PositionX = num24;
					DraggingControl.VM.DesiredHeight = num23;
				}
			}
			UpdateViewItem(DraggingControl);
			break;
		case PanModes.ResizeTopLeft:
			if (Orientation == Orientations.Vertical)
			{
				double num26 = DraggingControl.VM.DesiredWidth - point.X;
				if (num26 < min_size)
				{
					num26 = min_size;
				}
				double positionX3 = DraggingControl.VM.PositionX + point.X;
				DraggingControl.VM.PositionX = positionX3;
				DraggingControl.VM.DesiredWidth = num26;
				if (DraggingControl.VM.PositionY + point.Y < 0.0)
				{
					DraggingControl.VM.DesiredHeight = DraggingControl.VM.PositionY + DraggingControl.VM.DesiredHeight;
					DraggingControl.VM.PositionY = 0.0;
				}
				else
				{
					double num27 = DraggingControl.VM.DesiredHeight - point.Y;
					if (num27 < min_size)
					{
						num27 = min_size;
					}
					double num28 = DraggingControl.VM.PositionY + point.Y;
					double num29 = Height - DraggingControl.VM.PositionY;
					if (num27 > num29)
					{
						num27 = num29;
					}
					if (num28 < 0.0)
					{
						num28 = 0.0;
					}
					DraggingControl.VM.PositionY = num28;
					DraggingControl.VM.DesiredHeight = num27;
				}
			}
			else
			{
				double num30 = DraggingControl.VM.DesiredWidth - point.X;
				if (num30 < min_size)
				{
					num30 = min_size;
				}
				double positionY3 = DraggingControl.VM.PositionY + point.X;
				DraggingControl.VM.PositionY = positionY3;
				DraggingControl.VM.DesiredWidth = num30;
				if (DraggingControl.VM.PositionX + point.Y < 0.0)
				{
					DraggingControl.VM.DesiredHeight = DraggingControl.VM.PositionX + DraggingControl.VM.DesiredHeight;
					DraggingControl.VM.PositionX = 0.0;
				}
				else
				{
					double num31 = DraggingControl.VM.DesiredHeight - point.Y;
					if (num31 < min_size)
					{
						num31 = min_size;
					}
					double num32 = DraggingControl.VM.PositionX + point.Y;
					double num33 = Height - DraggingControl.VM.PositionX;
					if (num31 > num33)
					{
						num31 = num33;
					}
					if (num32 < 0.0)
					{
						num32 = 0.0;
					}
					DraggingControl.VM.PositionX = num32;
					DraggingControl.VM.DesiredHeight = num31;
				}
			}
			UpdateViewItem(DraggingControl);
			break;
		case PanModes.ResizeBottomLeft:
			if (Orientation == Orientations.Vertical)
			{
				double num = DraggingControl.VM.DesiredWidth - point.X;
				if (num < min_size)
				{
					num = min_size;
				}
				double positionX = DraggingControl.VM.PositionX + point.X;
				DraggingControl.VM.PositionX = positionX;
				DraggingControl.VM.DesiredWidth = num;
				double num2 = point.Y;
				if (num2 < min_size)
				{
					num2 = min_size;
				}
				double num3 = Height - DraggingControl.VM.PositionY;
				if (num2 > num3)
				{
					num2 = num3;
				}
				DraggingControl.VM.DesiredHeight = num2;
			}
			else
			{
				double num4 = DraggingControl.VM.DesiredWidth - point.X;
				if (num4 < min_size)
				{
					num4 = min_size;
				}
				double positionY = DraggingControl.VM.PositionY + point.X;
				DraggingControl.VM.PositionY = positionY;
				DraggingControl.VM.DesiredWidth = num4;
				double num5 = point.Y;
				if (num5 < min_size)
				{
					num5 = min_size;
				}
				double num6 = Height - DraggingControl.VM.PositionX;
				if (num5 > num6)
				{
					num5 = num6;
				}
				DraggingControl.VM.DesiredHeight = num5;
			}
			UpdateViewItem(DraggingControl);
			break;
		}
	}

	private void Panning_Move(PanEventArgs e, Point touchPoint)
	{
		if (Orientation == Orientations.Vertical)
		{
			double num = DraggingControl.VM.PositionX + touchPoint.X - _panStartPointX;
			double num2 = DraggingControl.VM.PositionY + touchPoint.Y - _panStartPointY;
			if (num < 0.0)
			{
				num = 0.0;
			}
			if (num2 < 0.0)
			{
				num2 = 0.0;
			}
			double num3 = Width - DraggingControl.Width;
			double num4 = Height - DraggingControl.Height;
			if (num > num3)
			{
				num = num3;
			}
			if (num2 > num4)
			{
				num2 = num4;
			}
			DraggingControl.VM.PositionX = num;
			DraggingControl.VM.PositionY = num2;
		}
		else
		{
			double num5 = DraggingControl.VM.PositionY + touchPoint.X - _panStartPointX;
			double num6 = DraggingControl.VM.PositionX + touchPoint.Y - _panStartPointY;
			if (num5 < 0.0)
			{
				num5 = 0.0;
			}
			if (num6 < 0.0)
			{
				num6 = 0.0;
			}
			double num7 = Width - DraggingControl.Width;
			double num8 = Height - DraggingControl.Height;
			if (num5 > num7)
			{
				num5 = num7;
			}
			if (num6 > num8)
			{
				num6 = num8;
			}
			DraggingControl.VM.PositionY = num5;
			DraggingControl.VM.PositionX = num6;
		}
		UpdateViewItem(DraggingControl);
	}

	public void MoveItemUp(BaseDashboardItemView itemView)
	{
		LifecycleLogger.LogFire("MoveItemUp", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardPageTemplates\\Dash_CustomPage.cs", 980);
		try
		{
			int num = absLayout.Children.IndexOf(itemView);
			if (num != absLayout.Children.Count - 1 && num >= 0)
			{
				absLayout.Children.Remove(itemView);
				absLayout.Children.Insert(num + 1, itemView);
				BaseDashboardItemView item = ViewsItems[num];
				ViewsItems.Remove(item);
				ViewsItems.Insert(num + 1, itemView);
				DashboardItemViewModel item2 = ItemsModels[num];
				ItemsModels.Remove(item2);
				ItemsModels.Insert(num + 1, item2);
			}
		}
		catch (Exception)
		{
		}
	}

	public void MoveItemDown(BaseDashboardItemView itemView)
	{
		LifecycleLogger.LogFire("MoveItemDown", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardPageTemplates\\Dash_CustomPage.cs", 1006);
		try
		{
			int num = absLayout.Children.IndexOf(itemView);
			if (num > 0)
			{
				absLayout.Children.Remove(itemView);
				absLayout.Children.Insert(num - 1, itemView);
				BaseDashboardItemView item = ViewsItems[num];
				ViewsItems.Remove(item);
				ViewsItems.Insert(num - 1, itemView);
				DashboardItemViewModel item2 = ItemsModels[num];
				ItemsModels.Remove(item2);
				ItemsModels.Insert(num - 1, item2);
			}
		}
		catch (Exception)
		{
		}
	}

	public void DeleteItem(BaseDashboardItemView itemView)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			try
			{
				LifecycleLogger.LogFire("DeleteItem", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardPageTemplates\\Dash_CustomPage.cs", 1034);
				if (absLayout != null && absLayout.Children != null && absLayout.Children.Count != 0)
				{
					int num = absLayout.Children.IndexOf(itemView);
					if (num >= 0)
					{
						absLayout.Children.Remove(itemView);
						if (ViewsItems != null && ViewsItems.Count != 0 && ViewsItems.Count > num)
						{
							ViewsItems.RemoveAt(num);
							if (ItemsModels != null && ItemsModels.Count != 0 && ItemsModels.Count > num)
							{
								ItemsModels.RemoveAt(num);
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		});
	}

	internal override void ClearResources()
	{
		GestureMode = GestureModes.None;
		base.ClearResources();
	}

	public override void ReloadControls()
	{
		BaseDashboardItemView[] source = ViewsItems.ToArray();
		ViewsItems.Clear();
		foreach (DashboardItemViewModel model in ItemsModels)
		{
			BaseDashboardItemView baseDashboardItemView = source.FirstOrDefault((BaseDashboardItemView baseDashboardItemView2) => baseDashboardItemView2.VM == model);
			if (baseDashboardItemView != null)
			{
				ViewsItems.Add(baseDashboardItemView);
			}
		}
		absLayout.Children.Clear();
		foreach (BaseDashboardItemView viewsItem in ViewsItems)
		{
			absLayout.Children.Add(viewsItem);
		}
	}
}
