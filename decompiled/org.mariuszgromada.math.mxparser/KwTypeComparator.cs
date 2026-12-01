using System.Collections.Generic;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser;

internal class KwTypeComparator : IComparer<KeyWord>
{
	public int Compare(KeyWord kw1, KeyWord kw2)
	{
		int num = kw1.wordTypeId * 1000000 + kw1.wordId * 1000 + kw1.wordString.Length;
		int num2 = kw2.wordTypeId * 1000000 + kw2.wordId * 1000 + kw2.wordString.Length;
		return num - num2;
	}
}
