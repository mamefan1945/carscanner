using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class BooleanOperator
{
	public const int TYPE_ID = 2;

	public const string TYPE_DESC = "Boolean Operator";

	public const int AND_ID = 1;

	public const int NAND_ID = 2;

	public const int OR_ID = 3;

	public const int NOR_ID = 4;

	public const int XOR_ID = 5;

	public const int IMP_ID = 6;

	public const int CIMP_ID = 7;

	public const int NIMP_ID = 8;

	public const int CNIMP_ID = 9;

	public const int EQV_ID = 10;

	public const int NEG_ID = 11;

	public const string NEG_STR = "~";

	public const string AND_STR = "&";

	public const string AND1_STR = "&&";

	public const string AND2_STR = "/\\";

	public const string NAND_STR = "~&";

	public const string NAND1_STR = "~&&";

	public const string NAND2_STR = "~/\\";

	public const string OR_STR = "|";

	public const string OR1_STR = "||";

	public const string OR2_STR = "\\/";

	public const string NOR_STR = "~|";

	public const string NOR1_STR = "~||";

	public const string NOR2_STR = "~\\/";

	public const string XOR_STR = "(+)";

	public const string IMP_STR = "-->";

	public const string CIMP_STR = "<--";

	public const string NIMP_STR = "-/>";

	public const string CNIMP_STR = "</-";

	public const string EQV_STR = "<->";

	public const string NEG_SYN = "~p";

	public const string AND_SYN = "p & q";

	public const string AND1_SYN = "p && q";

	public const string AND2_SYN = "p /\\ q";

	public const string NAND_SYN = "p ~& q";

	public const string NAND1_SYN = "p ~&& q";

	public const string NAND2_SYN = "p ~/\\ q";

	public const string OR_SYN = "p | q";

	public const string OR1_SYN = "p || q";

	public const string OR2_SYN = "p \\/ q";

	public const string NOR_SYN = "p ~| q";

	public const string NOR1_SYN = "p ~|| q";

	public const string NOR2_SYN = "p ~\\/ q";

	public const string XOR_SYN = "p (+) q";

	public const string IMP_SYN = "p --> q";

	public const string CIMP_SYN = "p <-- q";

	public const string NIMP_SYN = "p  -/> q";

	public const string CNIMP_SYN = "p </- q";

	public const string EQV_SYN = "p <-> q";

	public const string AND_DESC = "Logical conjunction (AND)";

	public const string OR_DESC = "Logical disjunction (OR)";

	public const string NEG_DESC = "Negation";

	public const string NAND_DESC = "NAND - Sheffer stroke";

	public const string NOR_DESC = "Logical NOR";

	public const string XOR_DESC = "Exclusive or (XOR)";

	public const string IMP_DESC = "Implication (IMP)";

	public const string CIMP_DESC = "Converse implication (CIMP)";

	public const string NIMP_DESC = "Material nonimplication (NIMP)";

	public const string CNIMP_DESC = "Converse nonimplication (CNIMP)";

	public const string EQV_DESC = "Logical biconditional (EQV)";

	public const string AND_SINCE = "1.0";

	public const string OR_SINCE = "1.0";

	public const string NEG_SINCE = "1.0";

	public const string NAND_SINCE = "1.0";

	public const string NOR_SINCE = "1.0";

	public const string XOR_SINCE = "1.0";

	public const string IMP_SINCE = "1.0";

	public const string CIMP_SINCE = "1.0";

	public const string NIMP_SINCE = "1.0";

	public const string CNIMP_SINCE = "1.0";

	public const string EQV_SINCE = "1.0";
}
