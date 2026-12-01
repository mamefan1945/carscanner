using System;

namespace CarScannerMaui.OBD2;

public class GeneralWriteException : OBDException
{
	public GeneralWriteException(string message)
		: base(message)
	{
	}

	public GeneralWriteException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
