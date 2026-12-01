using System.Collections.Generic;

namespace CarScannerMaui.Common;

public class PagingList
{
	private List<List<KeyValuePair<string, int>>> pages = new List<List<KeyValuePair<string, int>>>();

	private List<KeyValuePair<string, int>> internalList;

	private int _CurrentPage;

	public int MaxPageCapacity { get; private set; } = 10;

	public int CurrentPage
	{
		get
		{
			return _CurrentPage;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (value >= pages.Count)
			{
				value = pages.Count - 1;
			}
			_CurrentPage = value;
		}
	}

	public int Count => pages.Count;

	public PagingList(List<KeyValuePair<string, int>> items, int maxPageCapacity, string prevPageTitle, string nextPageTitle)
	{
		internalList = new List<KeyValuePair<string, int>>(items);
		Queue<KeyValuePair<string, int>> queue = new Queue<KeyValuePair<string, int>>(items);
		if (items.Count < maxPageCapacity)
		{
			pages.Add(new List<KeyValuePair<string, int>>(items));
		}
		else
		{
			int num = maxPageCapacity - 1;
			List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(num + 1);
			for (int i = 0; i < num; i++)
			{
				list.Add(queue.Dequeue());
			}
			list.Add(new KeyValuePair<string, int>(nextPageTitle, int.MaxValue));
			pages.Add(list);
			while (queue.Count > 0)
			{
				if (queue.Count < maxPageCapacity - 1)
				{
					List<KeyValuePair<string, int>> list2 = new List<KeyValuePair<string, int>>(queue.Count + 1)
					{
						new KeyValuePair<string, int>(prevPageTitle, int.MinValue)
					};
					while (queue.Count > 0)
					{
						list2.Add(queue.Dequeue());
					}
					pages.Add(list2);
					continue;
				}
				List<KeyValuePair<string, int>> list3 = new List<KeyValuePair<string, int>>(maxPageCapacity - 2)
				{
					new KeyValuePair<string, int>(prevPageTitle, int.MinValue)
				};
				for (int j = 0; j < maxPageCapacity - 2; j++)
				{
					list3.Add(queue.Dequeue());
				}
				list3.Add(new KeyValuePair<string, int>(nextPageTitle, int.MaxValue));
				pages.Add(list3);
			}
		}
		CurrentPage = 0;
	}

	public void NextPage()
	{
		CurrentPage++;
	}

	public void PrevPage()
	{
		CurrentPage--;
	}

	public List<KeyValuePair<string, int>> GetCurrentPage()
	{
		if (pages.Count == 0)
		{
			return new List<KeyValuePair<string, int>>(0);
		}
		return pages[CurrentPage];
	}
}
