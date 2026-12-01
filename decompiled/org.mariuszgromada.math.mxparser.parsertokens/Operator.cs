using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class Operator
{
	public const int TYPE_ID = 1;

	public const string TYPE_DESC = "Operator";

	public const int PLUS_ID = 1;

	public const int MINUS_ID = 2;

	public const int MULTIPLY_ID = 3;

	public const int DIVIDE_ID = 4;

	public const int POWER_ID = 5;

	public const int FACT_ID = 6;

	public const int MOD_ID = 7;

	public const int PERC_ID = 8;

	public const int TETRATION_ID = 9;

	public const string PLUS_STR = "+";

	public const string MINUS_STR = "-";

	public const string MULTIPLY_STR = "*";

	public const string DIVIDE_STR = "/";

	public const string POWER_STR = "^";

	public const string FACT_STR = "!";

	public const string MOD_STR = "#";

	public const string PERC_STR = "%";

	public const string TETRATION_STR = "^^";

	public const string PLUS_SYN = "a + b";

	public const string MINUS_SYN = "a - b";

	public const string MULTIPLY_SYN = "a * b";

	public const string DIVIDE_SYN = "a / b";

	public const string POWER_SYN = "a^b";

	public const string FACT_SYN = "n!";

	public const string MOD_SYN = "a # b";

	public const string PERC_SYN = "n%";

	public const string TETRATION_SYN = "a^^n";

	public const string PLUS_DESC = "Addition";

	public const string MINUS_DESC = "Subtraction";

	public const string MULTIPLY_DESC = "Nultiplication";

	public const string DIVIDE_DESC = "Division";

	public const string POWER_DESC = "Exponentiation";

	public const string FACT_DESC = "Factorial";

	public const string MOD_DESC = "Modulo function";

	public const string PERC_DESC = "Percentage";

	public const string TETRATION_DESC = "Tetration (hyper-4, power tower, exponential tower)";

	public const string PLUS_SINCE = "1.0";

	public const string MINUS_SINCE = "1.0";

	public const string MULTIPLY_SINCE = "1.0";

	public const string DIVIDE_SINCE = "1.0";

	public const string POWER_SINCE = "1.0";

	public const string FACT_SINCE = "1.0";

	public const string MOD_SINCE = "1.0";

	public const string PERC_SINCE = "4.1";

	public const string TETRATION_SINCE = "4.2";
}
