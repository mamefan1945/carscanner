using System.Collections.Generic;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser;

internal class KwStrComparator : IComparer<KeyWord>
{
	public int Compare(KeyWord kw1, KeyWord kw2)
	{
		string wordString = kw1.wordString;
		string wordString2 = kw2.wordString;
		return wordString.CompareTo(wordString2);
	}
}
