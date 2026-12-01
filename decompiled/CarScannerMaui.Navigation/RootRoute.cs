using System;

namespace CarScannerMaui.Navigation;

public sealed class RootRoute
{
	public string Value { get; }

	public RootRoute(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Root route must not be empty.", "value");
		}
		if (!value.StartsWith("//", StringComparison.Ordinal))
		{
			throw new ArgumentException("Root route must start with '//'.", "value");
		}
		Value = value;
	}

	public override string ToString()
	{
		return Value;
	}
}
