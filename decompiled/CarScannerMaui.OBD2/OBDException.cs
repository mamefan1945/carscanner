using System;

namespace CarScannerMaui.OBD2;

public class OBDException : OperationCanceledException
{
	protected OBDException(string message)
		: base(message)
	{
	}

	protected OBDException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
