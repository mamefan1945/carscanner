using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.Common;

public class FastObservableCollection<T> : List<T>, INotifyCollectionChanged, INotifyPropertyChanged
{
	public bool ForceNotifyOnMainThread { get; set; } = true;

	public event NotifyCollectionChangedEventHandler? CollectionChanged;

	public event PropertyChangedEventHandler? PropertyChanged;

	private void RaisePropertyChanged(string propertyName)
	{
		if (ForceNotifyOnMainThread && !IsMainThread())
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			});
		}
		else
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public void NotifyCollectionReset()
	{
		NotifyCollectionChangedEventArgs args = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
		if (ForceNotifyOnMainThread && !IsMainThread())
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				CollectionChanged?.Invoke(this, args);
			});
		}
		else
		{
			CollectionChanged?.Invoke(this, args);
		}
		RaisePropertyChanged("Count");
	}

	private bool IsMainThread()
	{
		return MainThread.IsMainThread;
	}
}
