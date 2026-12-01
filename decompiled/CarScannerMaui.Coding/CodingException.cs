using System;

namespace CarScannerMaui.Coding;

public class CodingException : Exception
{
	public ExceptionConsequences ExceptionConsequence { get; protected set; }

	protected CodingException(string Message, ExceptionConsequences ExceptionConsequence)
		: base(Message)
	{
		this.ExceptionConsequence = ExceptionConsequence;
	}
}
