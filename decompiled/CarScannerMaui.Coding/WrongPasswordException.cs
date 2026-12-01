namespace CarScannerMaui.Coding;

public class WrongPasswordException : CodingException
{
	public WrongPasswordException(string Message, ExceptionConsequences ExceptionConsequence)
		: base(Message, ExceptionConsequence)
	{
	}
}
