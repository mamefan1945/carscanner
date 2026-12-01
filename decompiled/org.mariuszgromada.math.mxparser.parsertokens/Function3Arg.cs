using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class Function3Arg
{
	public const int TYPE_ID = 6;

	public const string TYPE_DESC = "3-args Function";

	public const int IF_CONDITION_ID = 1;

	public const int IF_ID = 2;

	public const int CHI_ID = 3;

	public const int CHI_LR_ID = 4;

	public const int CHI_L_ID = 5;

	public const int CHI_R_ID = 6;

	public const int PDF_UNIFORM_CONT_ID = 7;

	public const int CDF_UNIFORM_CONT_ID = 8;

	public const int QNT_UNIFORM_CONT_ID = 9;

	public const int PDF_NORMAL_ID = 10;

	public const int CDF_NORMAL_ID = 11;

	public const int QNT_NORMAL_ID = 12;

	public const int DIGIT_ID = 13;

	public const int INC_BETA_ID = 14;

	public const int REG_BETA_ID = 15;

	public const string IF_STR = "if";

	public const string CHI_STR = "chi";

	public const string CHI_LR_STR = "CHi";

	public const string CHI_L_STR = "Chi";

	public const string CHI_R_STR = "cHi";

	public const string PDF_UNIFORM_CONT_STR = "pUni";

	public const string CDF_UNIFORM_CONT_STR = "cUni";

	public const string QNT_UNIFORM_CONT_STR = "qUni";

	public const string PDF_NORMAL_STR = "pNor";

	public const string CDF_NORMAL_STR = "cNor";

	public const string QNT_NORMAL_STR = "qNor";

	public const string DIGIT_STR = "dig";

	public const string INC_BETA_STR = "BetaInc";

	public const string REG_BETA_STR = "BetaReg";

	public const string REG_BETA_I_STR = "BetaI";

	public const string IF_SYN = "if( cond, expr-if-true, expr-if-false )";

	public const string CHI_SYN = "chi(x, a, b)";

	public const string CHI_LR_SYN = "CHi(x, a, b)";

	public const string CHI_L_SYN = "Chi(x, a, b)";

	public const string CHI_R_SYN = "cHi(x, a, b)";

	public const string PDF_UNIFORM_CONT_SYN = "pUni(x, a, b)";

	public const string CDF_UNIFORM_CONT_SYN = "cUni(x, a, b)";

	public const string QNT_UNIFORM_CONT_SYN = "qUni(q, a, b)";

	public const string PDF_NORMAL_SYN = "pNor(x, mean, stdv)";

	public const string CDF_NORMAL_SYN = "cNor(x, mean, stdv)";

	public const string QNT_NORMAL_SYN = "qNor(q, mean, stdv)";

	public const string DIGIT_SYN = "dig(num, pos, base)";

	public const string INC_BETA_SYN = "BetaInc(x,a,b)";

	public const string REG_BETA_SYN = "BetaReg(x,a,b)";

	public const string REG_BETA_I_SYN = "BetaI(x,a,b)";

	public const string IF_DESC = "If function";

	public const string CHI_DESC = "Characteristic function for x in (a,b)";

	public const string CHI_LR_DESC = "Characteristic function for x in [a,b]";

	public const string CHI_L_DESC = "Characteristic function for x in [a,b)";

	public const string CHI_R_DESC = "Characteristic function for x in (a,b]";

	public const string PDF_UNIFORM_CONT_DESC = "Probability distribution function - Uniform continuous distribution U(a,b)";

	public const string CDF_UNIFORM_CONT_DESC = "Cumulative distribution function - Uniform continuous distribution U(a,b)";

	public const string QNT_UNIFORM_CONT_DESC = "Quantile function (inverse cumulative distribution function) - Uniform continuous distribution U(a,b)";

	public const string PDF_NORMAL_DESC = "Probability distribution function - Normal distribution N(m,s)";

	public const string CDF_NORMAL_DESC = "Cumulative distribution function - Normal distribution N(m,s)";

	public const string QNT_NORMAL_DESC = "Quantile function (inverse cumulative distribution function)";

	public const string DIGIT_DESC = "Digit at position 1 ... n (left -> right) or 0 ... -(n-1) (right -> left) - numeral system with given base";

	public const string INC_BETA_DESC = "The incomplete beta special function B(x; a, b), also called the incomplete Euler integral of the first kind";

	public const string REG_BETA_DESC = "The regularized incomplete beta (or regularized beta) special function I(x; a, b), also called the regularized incomplete Euler integral of the first kind";

	public const string IF_SINCE = "1.0";

	public const string CHI_SINCE = "1.0";

	public const string CHI_LR_SINCE = "1.0";

	public const string CHI_L_SINCE = "1.0";

	public const string CHI_R_SINCE = "1.0";

	public const string PDF_UNIFORM_CONT_SINCE = "3.0";

	public const string CDF_UNIFORM_CONT_SINCE = "3.0";

	public const string QNT_UNIFORM_CONT_SINCE = "3.0";

	public const string PDF_NORMAL_SINCE = "3.0";

	public const string CDF_NORMAL_SINCE = "3.0";

	public const string QNT_NORMAL_SINCE = "3.0";

	public const string DIGIT_SINCE = "4.1";

	public const string INC_BETA_SINCE = "4.2";

	public const string REG_BETA_SINCE = "4.2";

	public const string REG_BETA_I_SINCE = "4.2";
}
