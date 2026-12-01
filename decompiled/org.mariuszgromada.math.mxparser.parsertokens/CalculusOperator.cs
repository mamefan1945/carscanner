using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class CalculusOperator
{
	public const int TYPE_ID = 8;

	public const string TYPE_DESC = "Calculus Operator";

	public const int SUM_ID = 1;

	public const int PROD_ID = 3;

	public const int INT_ID = 5;

	public const int DER_ID = 6;

	public const int DER_LEFT_ID = 7;

	public const int DER_RIGHT_ID = 8;

	public const int DERN_ID = 9;

	public const int FORW_DIFF_ID = 10;

	public const int BACKW_DIFF_ID = 11;

	public const int AVG_ID = 12;

	public const int VAR_ID = 13;

	public const int STD_ID = 14;

	public const int MIN_ID = 15;

	public const int MAX_ID = 16;

	public const int SOLVE_ID = 17;

	public const string SUM_STR = "sum";

	public const string PROD_STR = "prod";

	public const string INT_STR = "int";

	public const string DER_STR = "der";

	public const string DER_LEFT_STR = "der-";

	public const string DER_RIGHT_STR = "der+";

	public const string DERN_STR = "dern";

	public const string FORW_DIFF_STR = "diff";

	public const string BACKW_DIFF_STR = "difb";

	public const string AVG_STR = "avg";

	public const string VAR_STR = "vari";

	public const string STD_STR = "stdi";

	public const string MIN_STR = "mini";

	public const string MAX_STR = "maxi";

	public const string SOLVE_STR = "solve";

	public const string SUM_SYN = "sum( i, from, to, expr , <by> )";

	public const string PROD_SYN = "prod( i, from, to, expr , <by> )";

	public const string INT_SYN = "int( expr, arg, from, to )";

	public const string DER_SYN = "der( expr, arg, <point> )";

	public const string DER_LEFT_SYN = "der-( expr, arg, <point> )";

	public const string DER_RIGHT_SYN = "der+( expr, arg, <point> )";

	public const string DERN_SYN = "dern( expr, n, arg )";

	public const string FORW_DIFF_SYN = "diff( expr, arg, <delta> )";

	public const string BACKW_DIFF_SYN = "difb( expr, arg, <delta> )";

	public const string AVG_SYN = "avg( i, from, to, expr , <by> )";

	public const string VAR_SYN = "vari( i, from, to, expr , <by> )";

	public const string STD_SYN = "stdi( i, from, to, expr , <by> )";

	public const string MIN_SYN = "mini( i, from, to, expr , <by> )";

	public const string MAX_SYN = "maxi( i, from, to, expr , <by> )";

	public const string SOLVE_SYN = "solve( expr, arg, from, to )";

	public const string SUM_DESC = "Summation operator - SIGMA";

	public const string PROD_DESC = "Product operator - PI";

	public const string INT_DESC = "Definite integral operator";

	public const string DER_DESC = "Derivative operator";

	public const string DER_LEFT_DESC = "Left derivative operator";

	public const string DER_RIGHT_DESC = "Right derivative operator";

	public const string DERN_DESC = "n-th derivative operator";

	public const string FORW_DIFF_DESC = "Forward difference operator";

	public const string BACKW_DIFF_DESC = "Backward difference operator";

	public const string AVG_DESC = "Average operator";

	public const string VAR_DESC = "Bias-corrected sample variance operator";

	public const string STD_DESC = "Bias-corrected sample standard deviation operator";

	public const string MIN_DESC = "Minimum value";

	public const string MAX_DESC = "Maximum value";

	public const string SOLVE_DESC = "f(x) = 0 equation solving, function root finding";

	public const string SUM_SINCE = "1.0";

	public const string PROD_SINCE = "1.0";

	public const string INT_SINCE = "1.0";

	public const string DER_SINCE = "1.0";

	public const string DER_LEFT_SINCE = "1.0";

	public const string DER_RIGHT_SINCE = "1.0";

	public const string DERN_SINCE = "1.0";

	public const string FORW_DIFF_SINCE = "1.0";

	public const string BACKW_DIFF_SINCE = "1.0";

	public const string AVG_SINCE = "2.4";

	public const string VAR_SINCE = "2.4";

	public const string STD_SINCE = "2.4";

	public const string MIN_SINCE = "2.4";

	public const string MAX_SINCE = "2.4";

	public const string SOLVE_SINCE = "4.0";
}
