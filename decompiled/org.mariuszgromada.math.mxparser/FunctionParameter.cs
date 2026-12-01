using System.Collections.Generic;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser;

internal class FunctionParameter
{
	internal List<Token> tokens;

	internal string paramStr;

	internal int fromIndex;

	internal int toIndex;

	internal FunctionParameter(List<Token> tokens, string paramStr, int fromIndex, int toIndex)
	{
		this.tokens = tokens;
		this.paramStr = paramStr;
		this.fromIndex = fromIndex;
		this.toIndex = toIndex;
	}
}
