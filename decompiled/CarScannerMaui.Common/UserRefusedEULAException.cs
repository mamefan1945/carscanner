using System;

namespace CarScannerMaui.Common;

public class UserRefusedEULAException : Exception
{
	public UserRefusedEULAException(string message)
		: base(message)
	{
	}
}
