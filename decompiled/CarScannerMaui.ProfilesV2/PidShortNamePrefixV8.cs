using System;

namespace CarScannerMaui.ProfilesV2;

internal static class PidShortNamePrefixV8
{
	public static string? TryStrip(string? name)
	{
		if (string.IsNullOrEmpty(name) || name[0] != '[')
		{
			return null;
		}
		int num = name.IndexOf(']', 1);
		if (num <= 1 || num >= name.Length - 1)
		{
			return null;
		}
		if (name.AsSpan(1, num - 1).IndexOf('[') >= 0)
		{
			return null;
		}
		int i;
		for (i = num + 1; i < name.Length && char.IsWhiteSpace(name[i]); i++)
		{
		}
		if (i == name.Length)
		{
			return null;
		}
		return name.Substring(i);
	}

	public static string StripOrOriginal(string? name)
	{
		return TryStrip(name) ?? name ?? "";
	}
}
