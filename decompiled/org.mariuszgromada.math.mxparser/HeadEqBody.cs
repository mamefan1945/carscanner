using System.Collections.Generic;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser;

internal class HeadEqBody
{
	private const bool ONLY_PARSER_KEYWORDS = true;

	internal string headStr;

	internal string bodyStr;

	internal int eqPos;

	internal List<Token> headTokens;

	internal bool definitionError;

	internal HeadEqBody(string definitionString)
	{
		eqPos = 0;
		int num = -1;
		definitionError = false;
		do
		{
			if (definitionString[eqPos] == '=')
			{
				num = 0;
			}
			else
			{
				eqPos++;
			}
		}
		while (eqPos < definitionString.Length && num == -1);
		if (num == 0 && eqPos > 0 && eqPos <= definitionString.Length - 2)
		{
			headStr = definitionString.Substring(0, eqPos);
			bodyStr = definitionString.Substring(eqPos + 1);
			Expression expression = new Expression(headStr, parserKeyWordsOnly: true);
			headTokens = expression.getCopyOfInitialTokens();
		}
		else
		{
			definitionError = true;
			headStr = "";
			bodyStr = "";
			headTokens = null;
			eqPos = -1;
		}
	}
}
