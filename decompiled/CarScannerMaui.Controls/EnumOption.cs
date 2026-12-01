namespace CarScannerMaui.Controls;

public class EnumOption<T>
{
	public T Value { get; }

	public string DisplayText { get; }

	public EnumOption(T value, string displayText)
	{
		Value = value;
		DisplayText = displayText;
	}

	public override string ToString()
	{
		return DisplayText;
	}
}
