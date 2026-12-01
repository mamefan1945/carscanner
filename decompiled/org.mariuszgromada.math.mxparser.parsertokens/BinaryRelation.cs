using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class BinaryRelation
{
	public const int TYPE_ID = 3;

	public const string TYPE_DESC = "Binary Relation";

	public const int EQ_ID = 1;

	public const int NEQ_ID = 2;

	public const int LT_ID = 3;

	public const int GT_ID = 4;

	public const int LEQ_ID = 5;

	public const int GEQ_ID = 6;

	public const string EQ_STR = "=";

	public const string EQ1_STR = "==";

	public const string NEQ_STR = "<>";

	public const string NEQ1_STR = "~=";

	public const string NEQ2_STR = "!=";

	public const string LT_STR = "<";

	public const string GT_STR = ">";

	public const string LEQ_STR = "<=";

	public const string GEQ_STR = ">=";

	public const string EQ_SYN = "a = b";

	public const string EQ1_SYN = "a == b";

	public const string NEQ_SYN = "a <> b";

	public const string NEQ1_SYN = "a ~= b";

	public const string NEQ2_SYN = "a != b";

	public const string LT_SYN = "a < b";

	public const string GT_SYN = "a > b";

	public const string LEQ_SYN = "a <= b";

	public const string GEQ_SYN = "a >= b";

	public const string EQ_DESC = "Equality";

	public const string NEQ_DESC = "Inequation";

	public const string LT_DESC = "Lower than";

	public const string GT_DESC = "Greater than";

	public const string LEQ_DESC = "Lower or equal";

	public const string GEQ_DESC = "Greater or equal";

	public const string EQ_SINCE = "1.0";

	public const string NEQ_SINCE = "1.0";

	public const string LT_SINCE = "1.0";

	public const string GT_SINCE = "1.0";

	public const string LEQ_SINCE = "1.0";

	public const string GEQ_SINCE = "1.0";
}
