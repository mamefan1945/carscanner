using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.Common;

public class ObservableRingBuffer<T> : RingBuffer<T>, INotifyCollectionChanged, INotifyPropertyChanged
{
	protected static NotifyCollectionChangedEventArgs CollectionChangedArgs_Reset = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);

	protected static PropertyChangedEventArgs PCEA_Count = new PropertyChangedEventArgs("Count");

	public bool ForceNotifyOnMainThread { get; set; }

	public event NotifyCollectionChangedEventHandler? CollectionChanged;

	public event PropertyChangedEventHandler? PropertyChanged;

	public ObservableRingBuffer(int capacity)
		: base(capacity)
	{
	}

	public ObservableRingBuffer()
		: base(128)
	{
	}

	private void RaisePropertyChanged(PropertyChangedEventArgs args)
	{
		if (PropertyChanged == null)
		{
			return;
		}
		if (ForceNotifyOnMainThread && !MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				PropertyChanged?.Invoke(this, args);
			});
		}
		else
		{
			PropertyChanged?.Invoke(this, args);
		}
	}

	public void NotifyCollectionReset()
	{
		if (ForceNotifyOnMainThread && !MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				CollectionChanged?.Invoke(this, CollectionChangedArgs_Reset);
			});
		}
		else
		{
			CollectionChanged?.Invoke(this, CollectionChangedArgs_Reset);
		}
		RaisePropertyChanged(PCEA_Count);
	}
}
