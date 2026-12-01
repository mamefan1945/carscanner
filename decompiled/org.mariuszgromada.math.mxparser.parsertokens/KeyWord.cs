using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public class KeyWord
{
	public const int NO_DEFINITION = -1;

	public string wordString;

	public int wordId;

	public int wordTypeId;

	public string description;

	public string syntax;

	public string since;

	public KeyWord()
	{
		wordString = "";
		wordId = -1;
		wordTypeId = -1;
		description = "";
		syntax = "";
		since = "";
	}

	public KeyWord(string wordString, string description, int wordId, string syntax, string since, int wordTypeId)
	{
		this.wordString = wordString;
		this.wordId = wordId;
		this.wordTypeId = wordTypeId;
		this.description = description;
		this.syntax = syntax;
		this.since = since;
	}
}
