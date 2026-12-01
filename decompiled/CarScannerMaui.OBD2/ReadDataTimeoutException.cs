using System;

namespace CarScannerMaui.OBD2;

public class ReadDataTimeoutException : OBDException
{
	public ReadDataTimeoutException(string message)
		: base(message)
	{
	}

	public ReadDataTimeoutException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
