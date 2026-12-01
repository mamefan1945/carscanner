using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace CarScannerMaui;

public class SmartCollection<T> : ObservableCollection<T>
{
	public SmartCollection()
	{
	}

	public SmartCollection(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public SmartCollection(List<T> list)
		: base(list)
	{
	}

	public void AddRange(IEnumerable<T> range)
	{
		foreach (T item in range)
		{
			Items.Add(item);
		}
		NotifyCollectionChanged();
	}

	public void NotifyCollectionChanged()
	{
		OnPropertyChanged(new PropertyChangedEventArgs("Count"));
		OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}

	public void NotifyCollectionReplaced()
	{
		OnPropertyChanged(new PropertyChangedEventArgs("Count"));
		OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, this, 0));
	}

	public void Reset(IEnumerable<T> range)
	{
		Items.Clear();
		AddRange(range);
	}

	public void AddWithoutNotification(T item)
	{
		Items.Add(item);
	}
}
