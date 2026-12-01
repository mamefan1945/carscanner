namespace CarScannerMaui.Coding;

public class WrongDeviceException : CodingException
{
	public WrongDeviceException(string Message, ExceptionConsequences ExceptionConsequence)
		: base(Message, ExceptionConsequence)
	{
	}
}
