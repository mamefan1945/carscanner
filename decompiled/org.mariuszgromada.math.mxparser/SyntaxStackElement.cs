namespace org.mariuszgromada.math.mxparser;

internal class SyntaxStackElement
{
	internal string tokenStr;

	internal int tokenLevel;

	internal SyntaxStackElement(string tokenStr, int tokenLevel)
	{
		this.tokenStr = tokenStr;
		this.tokenLevel = tokenLevel;
	}
}
