using System;

namespace CarScannerMaui.OBD2;

public class WriteDataTimeoutException : OBDException
{
	public WriteDataTimeoutException(string message)
		: base(message)
	{
	}

	public WriteDataTimeoutException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
