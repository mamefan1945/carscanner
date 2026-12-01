using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class BitwiseOperator
{
	public const int TYPE_ID = 11;

	public const string TYPE_DESC = "Bitwise Operator";

	public const int COMPL_ID = 1;

	public const int AND_ID = 2;

	public const int XOR_ID = 3;

	public const int OR_ID = 4;

	public const int LEFT_SHIFT_ID = 5;

	public const int RIGHT_SHIFT_ID = 6;

	public const string COMPL_STR = "@~";

	public const string AND_STR = "@&";

	public const string XOR_STR = "@^";

	public const string OR_STR = "@|";

	public const string LEFT_SHIFT_STR = "@<<";

	public const string RIGHT_SHIFT_STR = "@>>";

	public const string COMPL_SYN = "@~a";

	public const string AND_SYN = "a @& b";

	public const string XOR_SYN = "a @^ b";

	public const string OR_SYN = "a @| b";

	public const string LEFT_SHIFT_SYN = "a @<< b";

	public const string RIGHT_SHIFT_SYN = "a @>> b";

	public const string COMPL_DESC = "Bitwise unary complement";

	public const string AND_DESC = "Bitwise AND";

	public const string XOR_DESC = "Bitwise exclusive OR";

	public const string OR_DESC = "Bitwise inclusive OR";

	public const string LEFT_SHIFT_DESC = "Signed left shift";

	public const string RIGHT_SHIFT_DESC = "Signed right shift";

	public const string COMPL_SINCE = "4.0";

	public const string AND_SINCE = "4.0";

	public const string XOR_SINCE = "4.0";

	public const string OR_SINCE = "4.0";

	public const string LEFT_SHIFT_SINCE = "4.0";

	public const string RIGHT_SHIFT_SINCE = "4.0";
}
