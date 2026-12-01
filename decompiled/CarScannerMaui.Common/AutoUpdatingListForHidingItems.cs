using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace CarScannerMaui.Common;

internal class AutoUpdatingListForHidingItems<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionChanged, INotifyPropertyChanged, IDisposable where T : IIsVisibleCollectionItem
{
	private List<T> fullList = new List<T>();

	private List<T> visibleList = new List<T>();

	public IReadOnlyList<T> FullList => fullList;

	public IReadOnlyList<T> VisibleList => visibleList;

	public int Count => visibleList.Count;

	public int FullCount => fullList.Count;

	public bool IsReadOnly => false;

	public T this[int index]
	{
		get
		{
			return visibleList[index];
		}
		set
		{
			T item = visibleList[index];
			int index2 = fullList.IndexOf(item);
			ref T reference = ref item;
			T val = default;
			if (val == null)
			{
				val = reference;
				reference = ref val;
			}
			PropertyChangedEventHandler value2 = AutoUpdatingListForHidingItems_PropertyChanged;
			reference.PropertyChanged -= value2;
			visibleList[index] = value;
			fullList[index2] = value;
			ref T reference2 = ref value;
			val = default;
			if (val == null)
			{
				val = reference2;
				reference2 = ref val;
			}
			PropertyChangedEventHandler value3 = AutoUpdatingListForHidingItems_PropertyChanged;
			reference2.PropertyChanged -= value3;
			ref T reference3 = ref value;
			val = default;
			if (val == null)
			{
				val = reference3;
				reference3 = ref val;
			}
			PropertyChangedEventHandler value4 = AutoUpdatingListForHidingItems_PropertyChanged;
			reference3.PropertyChanged += value4;
		}
	}

	public event NotifyCollectionChangedEventHandler? CollectionChanged;

	public event PropertyChangedEventHandler? PropertyChanged;

	public AutoUpdatingListForHidingItems()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (Count <= 0)
		{
			return;
		}
		using IEnumerator<T> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			T current = enumerator.Current;
			ref T reference = ref current;
			T val = default;
			if (val == null)
			{
				val = reference;
				reference = ref val;
			}
			PropertyChangedEventHandler value = AutoUpdatingListForHidingItems_PropertyChanged;
			reference.PropertyChanged -= value;
			ref T reference2 = ref current;
			val = default;
			if (val == null)
			{
				val = reference2;
				reference2 = ref val;
			}
			PropertyChangedEventHandler value2 = AutoUpdatingListForHidingItems_PropertyChanged;
			reference2.PropertyChanged += value2;
		}
	}

	private void AutoUpdatingListForHidingItems_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsVisible" && sender is T val)
		{
			if (val.IsVisible)
			{
				visibleList.Add(val);
				CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, val));
			}
			else
			{
				visibleList.Remove(val);
				CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, val));
			}
		}
	}

	public int IndexOf(T item)
	{
		return fullList.IndexOf(item);
	}

	public void Insert(int index, T item)
	{
		fullList.Insert(index, item);
		if (item.IsVisible)
		{
			if (index > visibleList.Count)
			{
				visibleList.Insert(visibleList.Count, item);
			}
			else
			{
				visibleList.Insert(index, item);
			}
			CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, visibleList.Skip(index + 1).ToList()));
		}
		ref T reference = ref item;
		T val = default;
		if (val == null)
		{
			val = reference;
			reference = ref val;
		}
		PropertyChangedEventHandler value = AutoUpdatingListForHidingItems_PropertyChanged;
		reference.PropertyChanged -= value;
		ref T reference2 = ref item;
		val = default;
		if (val == null)
		{
			val = reference2;
			reference2 = ref val;
		}
		PropertyChangedEventHandler value2 = AutoUpdatingListForHidingItems_PropertyChanged;
		reference2.PropertyChanged += value2;
	}

	public void RemoveAt(int index)
	{
		T val = visibleList[index];
		val.PropertyChanged -= AutoUpdatingListForHidingItems_PropertyChanged;
		visibleList.Remove(val);
		fullList.Remove(val);
		CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, val));
	}

	public void Add(T item)
	{
		fullList.Add(item);
		if (item.IsVisible)
		{
			visibleList.Add(item);
			CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item));
		}
		ref T reference = ref item;
		T val = default;
		if (val == null)
		{
			val = reference;
			reference = ref val;
		}
		PropertyChangedEventHandler value = AutoUpdatingListForHidingItems_PropertyChanged;
		reference.PropertyChanged -= value;
		ref T reference2 = ref item;
		val = default;
		if (val == null)
		{
			val = reference2;
			reference2 = ref val;
		}
		PropertyChangedEventHandler value2 = AutoUpdatingListForHidingItems_PropertyChanged;
		reference2.PropertyChanged += value2;
	}

	public void Clear()
	{
		foreach (T full in fullList)
		{
			T current = full;
			current.PropertyChanged -= AutoUpdatingListForHidingItems_PropertyChanged;
		}
		fullList.Clear();
		visibleList.Clear();
		CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}

	public bool Contains(T item)
	{
		return fullList.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		fullList.CopyTo(array, arrayIndex);
	}

	public bool Remove(T item)
	{
		item.PropertyChanged -= AutoUpdatingListForHidingItems_PropertyChanged;
		if (visibleList.Contains(item))
		{
			visibleList.Remove(item);
			CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item));
		}
		return fullList.Remove(item);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return visibleList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return visibleList.GetEnumerator();
	}

	public void Dispose()
	{
		foreach (T full in fullList)
		{
			T current = full;
			current.PropertyChanged -= AutoUpdatingListForHidingItems_PropertyChanged;
		}
		fullList.Clear();
		visibleList.Clear();
	}
}
