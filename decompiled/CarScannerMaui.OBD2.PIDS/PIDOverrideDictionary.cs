using System;
using System.Collections.Generic;
using CarScannerMaui.ABRP;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.OBD2.PIDS;

internal class PIDOverrideDictionary : Dictionary<int, PIDOverride>
{
	private static PIDOverrideDictionary _Instance;

	public static PIDOverrideDictionary Instance
	{
		get
		{
			if (_Instance == null)
			{
				PIDOverrideDictionary pIDOverrideDictionary = new PIDOverrideDictionary();
				pIDOverrideDictionary.Load();
				_Instance = pIDOverrideDictionary;
			}
			return _Instance;
		}
	}

	private PIDOverrideDictionary()
	{
	}

	public void SetProperty(int Id, string propertyName, string value)
	{
		PIDOverride value2 = null;
		if (!TryGetValue(Id, out value2))
		{
			value2 = (base[Id] = new PIDOverride
			{
				ID = Id
			});
		}
		if (!(propertyName == "Name"))
		{
			if (propertyName == "ShortName")
			{
				value2.ShortName = value;
			}
		}
		else
		{
			value2.Name = value;
		}
		Save();
	}

	public void SetProperty(int Id, string propertyName, int value)
	{
		PIDOverride value2 = null;
		if (!TryGetValue(Id, out value2))
		{
			value2 = (base[Id] = new PIDOverride
			{
				ID = Id
			});
		}
		if (propertyName == "SkipCycles")
		{
			value2.SkipCycles = value;
		}
		Save();
	}

	public void SetProperty(int Id, string propertyName, Roles value)
	{
		PIDOverride value2 = null;
		if (!TryGetValue(Id, out value2))
		{
			value2 = (base[Id] = new PIDOverride
			{
				ID = Id
			});
		}
		if (propertyName == "Role")
		{
			value2.Role = value;
		}
		Save();
	}

	public void SetProperty(int Id, string propertyName, ABRPRoles value)
	{
		PIDOverride value2 = null;
		if (!TryGetValue(Id, out value2))
		{
			value2 = (base[Id] = new PIDOverride
			{
				ID = Id
			});
		}
		if (propertyName == "ABRPRole")
		{
			value2.ABRPRole = value;
		}
		Save();
	}

	public void SetProperty(int Id, string propertyName, UnitsHelper.Units value)
	{
		PIDOverride value2 = null;
		if (!TryGetValue(Id, out value2))
		{
			value2 = (base[Id] = new PIDOverride
			{
				ID = Id
			});
		}
		if (propertyName == "Unit")
		{
			value2.Unit = value;
		}
		Save();
	}

	public void Load()
	{
		Clear();
		if (string.IsNullOrEmpty(SharedSettings.Current.PIDOverridesData))
		{
			return;
		}
		try
		{
			Dictionary<int, PIDOverride> dictionary = JsonConvert.DeserializeObject<Dictionary<int, PIDOverride>>(SharedSettings.Current.PIDOverridesData);
			foreach (int key in dictionary.Keys)
			{
				base[key] = dictionary[key];
			}
		}
		catch (Exception)
		{
		}
	}

	public void Save()
	{
		string pIDOverridesData = JsonConvert.SerializeObject(this);
		SharedSettings.Current.PIDOverridesData = pIDOverridesData;
	}
}
