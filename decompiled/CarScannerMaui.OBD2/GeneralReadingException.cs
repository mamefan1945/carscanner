using System;

namespace CarScannerMaui.OBD2;

public class GeneralReadingException : OBDException
{
	public GeneralReadingException(string message)
		: base(message)
	{
	}

	public GeneralReadingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
