namespace CarScannerMaui.Coding;

public class WrongInputDataException : CodingException
{
	public WrongInputDataException(string Message, ExceptionConsequences ExceptionConsequence)
		: base(Message, ExceptionConsequence)
	{
	}
}
