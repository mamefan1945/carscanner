using System.Collections.Generic;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser;

internal class DescKwLenComparator : IComparer<KeyWord>
{
	public int Compare(KeyWord kw1, KeyWord kw2)
	{
		int length = kw1.wordString.Length;
		return kw2.wordString.Length - length;
	}
}
