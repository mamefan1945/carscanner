using System;

namespace CarScannerMaui.OBD2;

public class ReadDataWithoutEndingException : OBDException
{
	public ReadDataWithoutEndingException(string message)
		: base(message)
	{
	}

	public ReadDataWithoutEndingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
