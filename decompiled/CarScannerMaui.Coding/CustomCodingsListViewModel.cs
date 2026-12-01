using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

public class CustomCodingsListViewModel : ObservableCollection<CustomizableCodingTemplate>
{
	public void Load()
	{
		Clear();
		try
		{
			foreach (CustomizableCodingTemplate item in JsonConvert.DeserializeObject<List<CustomizableCodingTemplate>>(SharedSettings.Current.CustomCodings))
			{
				Add(item);
			}
		}
		catch (Exception)
		{
		}
	}

	public void Save()
	{
		string customCodings = JsonConvert.SerializeObject(this);
		SharedSettings.Current.CustomCodings = customCodings;
	}
}
