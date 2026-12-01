using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class FunctionVariadic
{
	public const int TYPE_ID = 7;

	public const string TYPE_DESC = "Variadic Function";

	public const int IFF_ID = 1;

	public const int MIN_ID = 2;

	public const int MAX_ID = 3;

	public const int CONT_FRAC_ID = 4;

	public const int CONT_POL_ID = 5;

	public const int GCD_ID = 6;

	public const int LCM_ID = 7;

	public const int SUM_ID = 8;

	public const int PROD_ID = 9;

	public const int AVG_ID = 10;

	public const int VAR_ID = 11;

	public const int STD_ID = 12;

	public const int RND_LIST_ID = 13;

	public const int COALESCE_ID = 14;

	public const int OR_ID = 15;

	public const int AND_ID = 16;

	public const int XOR_ID = 17;

	public const int ARGMIN_ID = 18;

	public const int ARGMAX_ID = 19;

	public const int MEDIAN_ID = 20;

	public const int MODE_ID = 21;

	public const int BASE_ID = 22;

	public const int NDIST_ID = 23;

	public const string IFF_STR = "iff";

	public const string MIN_STR = "min";

	public const string MAX_STR = "max";

	public const string CONT_FRAC_STR = "ConFrac";

	public const string CONT_POL_STR = "ConPol";

	public const string GCD_STR = "gcd";

	public const string LCM_STR = "lcm";

	public const string SUM_STR = "add";

	public const string PROD_STR = "multi";

	public const string AVG_STR = "mean";

	public const string VAR_STR = "var";

	public const string STD_STR = "std";

	public const string RND_LIST_STR = "rList";

	public const string COALESCE_STR = "coalesce";

	public const string OR_STR = "or";

	public const string AND_STR = "and";

	public const string XOR_STR = "xor";

	public const string ARGMIN_STR = "argmin";

	public const string ARGMAX_STR = "argmax";

	public const string MEDIAN_STR = "med";

	public const string MODE_STR = "mode";

	public const string BASE_STR = "base";

	public const string NDIST_STR = "ndist";

	public const string IFF_SYN = "iff( cond-1, expr-1; ... ; cond-n, expr-n )";

	public const string MIN_SYN = "min(a1, ..., an)";

	public const string MAX_SYN = "max(a1, ..., an)";

	public const string CONT_FRAC_SYN = "ConFrac(a1, ..., an)";

	public const string CONT_POL_SYN = "ConPol(a1, ..., an)";

	public const string GCD_SYN = "gcd(a1, ..., an)";

	public const string LCM_SYN = "lcm(a1, ..., an)";

	public const string SUM_SYN = "add(a1, ..., an)";

	public const string PROD_SYN = "multi(a1, ..., an)";

	public const string AVG_SYN = "mean(a1, ..., an)";

	public const string VAR_SYN = "var(a1, ..., an)";

	public const string STD_SYN = "std(a1, ..., an)";

	public const string RND_LIST_SYN = "rList(a1, ..., an)";

	public const string COALESCE_SYN = "coalesce(a1, ..., an)";

	public const string OR_SYN = "or(a1, ..., an)";

	public const string AND_SYN = "and(a1, ..., an)";

	public const string XOR_SYN = "xor(a1, ..., an)";

	public const string ARGMIN_SYN = "argmin(a1, ..., an)";

	public const string ARGMAX_SYN = "argmax(a1, ..., an)";

	public const string MEDIAN_SYN = "med(a1, ..., an)";

	public const string MODE_SYN = "mode(a1, ..., an)";

	public const string BASE_SYN = "base(b, d1, ..., dn)";

	public const string NDIST_SYN = "ndist(v1, ..., vn)";

	public const string IFF_DESC = "If function";

	public const string MIN_DESC = "Minimum function";

	public const string MAX_DESC = "Maximum function";

	public const string CONT_FRAC_DESC = "Continued fraction";

	public const string CONT_POL_DESC = "Continued polynomial";

	public const string GCD_DESC = "Greatest common divisor";

	public const string LCM_DESC = "Least common multiple";

	public const string SUM_DESC = "Summation operator";

	public const string PROD_DESC = "Multiplication";

	public const string AVG_DESC = "Mean / average value";

	public const string VAR_DESC = "Bias-corrected sample variance";

	public const string STD_DESC = "Bias-corrected sample standard deviation";

	public const string RND_LIST_DESC = "Random number from given list of numbers";

	public const string COALESCE_DESC = "Returns the first non-NaN value";

	public const string OR_DESC = "Logical disjunction (OR) - variadic";

	public const string AND_DESC = "Logical conjunction (AND) - variadic";

	public const string XOR_DESC = "Exclusive or (XOR) - variadic";

	public const string ARGMIN_DESC = "Arguments / indices of the minima";

	public const string ARGMAX_DESC = "Arguments / indices of the maxima";

	public const string MEDIAN_DESC = "The sample median";

	public const string MODE_DESC = "Mode - the value that appears most often";

	public const string BASE_DESC = "Returns number in given numeral system base represented by list of digits";

	public const string NDIST_DESC = "Number of distinct values";

	public const string IFF_SINCE = "1.0";

	public const string MIN_SINCE = "1.0";

	public const string MAX_SINCE = "1.0";

	public const string CONT_FRAC_SINCE = "1.0";

	public const string CONT_POL_SINCE = "1.0";

	public const string GCD_SINCE = "1.0";

	public const string LCM_SINCE = "1.0";

	public const string SUM_SINCE = "2.4";

	public const string PROD_SINCE = "2.4";

	public const string AVG_SINCE = "2.4";

	public const string VAR_SINCE = "2.4";

	public const string STD_SINCE = "2.4";

	public const string RND_LIST_SINCE = "3.0";

	public const string COALESCE_SINCE = "4.1";

	public const string OR_SINCE = "4.1";

	public const string AND_SINCE = "4.1";

	public const string XOR_SINCE = "4.1";

	public const string ARGMIN_SINCE = "4.1";

	public const string ARGMAX_SINCE = "4.1";

	public const string MEDIAN_SINCE = "4.1";

	public const string MODE_SINCE = "4.1";

	public const string BASE_SINCE = "4.1";

	public const string NDIST_SINCE = "4.1";
}
