using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public class Token
{
	public const int NOT_MATCHED = -1;

	public string tokenStr;

	public string keyWord;

	public int tokenId;

	public int tokenTypeId;

	public int tokenLevel;

	public double tokenValue;

	public string looksLike;

	public Token()
	{
		tokenStr = "";
		keyWord = "";
		tokenId = -1;
		tokenTypeId = -1;
		tokenLevel = -1;
		tokenValue = double.NaN;
		looksLike = "";
	}

	public Token clone()
	{
		return new Token
		{
			keyWord = keyWord,
			tokenStr = tokenStr,
			tokenId = tokenId,
			tokenLevel = tokenLevel,
			tokenTypeId = tokenTypeId,
			tokenValue = tokenValue,
			looksLike = looksLike
		};
	}
}
