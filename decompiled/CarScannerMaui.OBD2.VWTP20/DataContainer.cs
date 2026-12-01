namespace CarScannerMaui.OBD2.VWTP20;

internal class DataContainer<T>
{
	public T Value { get; set; }

	public DataContainer(T val)
	{
		Value = val;
	}
}
