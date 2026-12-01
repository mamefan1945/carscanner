using System;

namespace CarScannerMaui;

public class Translate
{
	public const string KEY_NOT_FOUND = "TRANSLATION MANAGER KEY NOT FOUND";

	public static string GetString(string key)
	{
		try
		{
			if (key == null)
			{
				return null;
			}
			string text = App.LocalizationManager[key];
			if (text == "TRANSLATION MANAGER KEY NOT FOUND")
			{
				if (key.EndsWith("_Short"))
				{
					return null;
				}
				return key;
			}
			return text;
		}
		catch (Exception)
		{
			return key;
		}
	}

	public static bool HasString(string key, out string target)
	{
		string text = App.LocalizationManager[key];
		if (text == "TRANSLATION MANAGER KEY NOT FOUND")
		{
			target = key;
			return false;
		}
		target = text;
		return true;
	}

	public static bool HasString(string key)
	{
		if (GetString(key) == null)
		{
			return false;
		}
		return true;
	}
}
