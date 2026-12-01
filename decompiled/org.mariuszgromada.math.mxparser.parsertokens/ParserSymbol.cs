using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class ParserSymbol
{
	public const string DIGIT = "[0-9]";

	public const string DIGIT_B1 = "1";

	public const string DIGIT_B2 = "[01]";

	public const string DIGIT_B3 = "[0-2]";

	public const string DIGIT_B4 = "[0-3]";

	public const string DIGIT_B5 = "[0-4]";

	public const string DIGIT_B6 = "[0-5]";

	public const string DIGIT_B7 = "[0-6]";

	public const string DIGIT_B8 = "[0-7]";

	public const string DIGIT_B9 = "[0-8]";

	public const string DIGIT_B10 = "[0-9]";

	public const string DIGIT_B11 = "[0-9aA]";

	public const string DIGIT_B12 = "[0-9a-bA-B]";

	public const string DIGIT_B13 = "[0-9a-cA-C]";

	public const string DIGIT_B14 = "[0-9a-dA-D]";

	public const string DIGIT_B15 = "[0-9a-eA-E]";

	public const string DIGIT_B16 = "[0-9a-fA-F]";

	public const string DIGIT_B17 = "[0-9a-gA-G]";

	public const string DIGIT_B18 = "[0-9a-hA-H]";

	public const string DIGIT_B19 = "[0-9a-iA-I]";

	public const string DIGIT_B20 = "[0-9a-jA-J]";

	public const string DIGIT_B21 = "[0-9a-kA-K]";

	public const string DIGIT_B22 = "[0-9a-lA-L]";

	public const string DIGIT_B23 = "[0-9a-mA-M]";

	public const string DIGIT_B24 = "[0-9a-nA-N]";

	public const string DIGIT_B25 = "[0-9a-oA-O]";

	public const string DIGIT_B26 = "[0-9a-pA-P]";

	public const string DIGIT_B27 = "[0-9a-qA-Q]";

	public const string DIGIT_B28 = "[0-9a-rA-R]";

	public const string DIGIT_B29 = "[0-9a-sA-S]";

	public const string DIGIT_B30 = "[0-9a-tA-T]";

	public const string DIGIT_B31 = "[0-9a-uA-U]";

	public const string DIGIT_B32 = "[0-9a-vA-V]";

	public const string DIGIT_B33 = "[0-9a-wA-W]";

	public const string DIGIT_B34 = "[0-9a-xA-X]";

	public const string DIGIT_B35 = "[0-9a-yA-Y]";

	public const string DIGIT_B36 = "[0-9a-zA-Z]";

	public const string INTEGER = "[0-9]([0-9])*";

	public const string DEC_FRACT = "([0-9]([0-9])*)?\\.[0-9]([0-9])*";

	public const string DEC_FRACT_OR_INT = "(([0-9]([0-9])*)?\\.[0-9]([0-9])*|[0-9]([0-9])*)";

	public const string DECIMAL_REG_EXP = "[+-]?(([0-9]([0-9])*)?\\.[0-9]([0-9])*|[0-9]([0-9])*)([eE][+-]?[0-9]([0-9])*)?";

	public const string DECIMAL_SCIENTIFIC_REG_EXP = "[+-]?(([0-9]([0-9])*)?\\.[0-9]([0-9])*|[0-9]([0-9])*)([eE][+-]?[0-9]([0-9])*)";

	public const string BASE1_REG_EXP = "[+-]?[bB]1\\.(1)*";

	public const string BASE2_REG_EXP = "[+-]?[bB][2]?\\.[01]([01])*";

	public const string BASE3_REG_EXP = "[+-]?[bB]3\\.[0-2]([0-2])*";

	public const string BASE4_REG_EXP = "[+-]?[bB]4\\.[0-3]([0-3])*";

	public const string BASE5_REG_EXP = "[+-]?[bB]5\\.[0-4]([0-4])*";

	public const string BASE6_REG_EXP = "[+-]?[bB]6\\.[0-5]([0-5])*";

	public const string BASE7_REG_EXP = "[+-]?[bB]7\\.[0-6]([0-6])*";

	public const string BASE8_REG_EXP = "[+-]?([bB]8|[oO])\\.[0-7]([0-7])*";

	public const string BASE9_REG_EXP = "[+-]?[bB]9\\.[0-8]([0-8])*";

	public const string BASE10_REG_EXP = "[+-]?[bB]10\\.[0-9]([0-9])*";

	public const string BASE11_REG_EXP = "[+-]?[bB]11\\.[0-9aA]([0-9aA])*";

	public const string BASE12_REG_EXP = "[+-]?[bB]12\\.[0-9a-bA-B]([0-9a-bA-B])*";

	public const string BASE13_REG_EXP = "[+-]?[bB]13\\.[0-9a-cA-C]([0-9a-cA-C])*";

	public const string BASE14_REG_EXP = "[+-]?[bB]14\\.[0-9a-dA-D]([0-9a-dA-D])*";

	public const string BASE15_REG_EXP = "[+-]?[bB]15\\.[0-9a-eA-E]([0-9a-eA-E])*";

	public const string BASE16_REG_EXP = "[+-]?([bB]16|[hH])\\.[0-9a-fA-F]([0-9a-fA-F])*";

	public const string BASE17_REG_EXP = "[+-]?[bB]17\\.[0-9a-gA-G]([0-9a-gA-G])*";

	public const string BASE18_REG_EXP = "[+-]?[bB]18\\.[0-9a-hA-H]([0-9a-hA-H])*";

	public const string BASE19_REG_EXP = "[+-]?[bB]19\\.[0-9a-iA-I]([0-9a-iA-I])*";

	public const string BASE20_REG_EXP = "[+-]?[bB]20\\.[0-9a-jA-J]([0-9a-jA-J])*";

	public const string BASE21_REG_EXP = "[+-]?[bB]21\\.[0-9a-kA-K]([0-9a-kA-K])*";

	public const string BASE22_REG_EXP = "[+-]?[bB]22\\.[0-9a-lA-L]([0-9a-lA-L])*";

	public const string BASE23_REG_EXP = "[+-]?[bB]23\\.[0-9a-mA-M]([0-9a-mA-M])*";

	public const string BASE24_REG_EXP = "[+-]?[bB]24\\.[0-9a-nA-N]([0-9a-nA-N])*";

	public const string BASE25_REG_EXP = "[+-]?[bB]25\\.[0-9a-oA-O]([0-9a-oA-O])*";

	public const string BASE26_REG_EXP = "[+-]?[bB]26\\.[0-9a-pA-P]([0-9a-pA-P])*";

	public const string BASE27_REG_EXP = "[+-]?[bB]27\\.[0-9a-qA-Q]([0-9a-qA-Q])*";

	public const string BASE28_REG_EXP = "[+-]?[bB]28\\.[0-9a-rA-R]([0-9a-rA-R])*";

	public const string BASE29_REG_EXP = "[+-]?[bB]29\\.[0-9a-sA-S]([0-9a-sA-S])*";

	public const string BASE30_REG_EXP = "[+-]?[bB]30\\.[0-9a-tA-T]([0-9a-tA-T])*";

	public const string BASE31_REG_EXP = "[+-]?[bB]31\\.[0-9a-uA-U]([0-9a-uA-U])*";

	public const string BASE32_REG_EXP = "[+-]?[bB]32\\.[0-9a-vA-V]([0-9a-vA-V])*";

	public const string BASE33_REG_EXP = "[+-]?[bB]33\\.[0-9a-wA-W]([0-9a-wA-W])*";

	public const string BASE34_REG_EXP = "[+-]?[bB]34\\.[0-9a-xA-X]([0-9a-xA-X])*";

	public const string BASE35_REG_EXP = "[+-]?[bB]35\\.[0-9a-yA-Y]([0-9a-yA-Y])*";

	public const string BASE36_REG_EXP = "[+-]?[bB]36\\.[0-9a-zA-Z]([0-9a-zA-Z])*";

	public const string FRACTION = "([0-9]([0-9])*_)?[0-9]([0-9])*_[0-9]([0-9])*";

	public const string nameOnlyTokenRegExp = "([a-zA-Z_])+([a-zA-Z0-9_])*";

	public const string unitOnlyTokenRegExp = "\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\]";

	public const string nameOnlyTokenOptBracketsRegExp = "(([a-zA-Z_])+([a-zA-Z0-9_])*|\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\])";

	public const string nameTokenRegExp = "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*";

	public const string nameTokenOptBracketsRegExp = "(\\s)*(([a-zA-Z_])+([a-zA-Z0-9_])*|\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\])(\\s)*";

	public const string paramsTokenRegeExp = "(\\s)*\\(((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*,(\\s)*)*(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*\\)(\\s)*";

	public const string constArgDefStrRegExp = "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*=(\\s)*(.)+(\\s)*";

	public const string constUnitgDefStrRegExp = "(\\s)*(([a-zA-Z_])+([a-zA-Z0-9_])*|\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\])(\\s)*=(\\s)*(.)+(\\s)*";

	public const string functionDefStrRegExp = "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\(((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*,(\\s)*)*(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*";

	public const string function1ArgDefStrRegExp = "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*";

	public const string functionVariadicDefStrRegExp = "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\((\\s)*\\.\\.\\.(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*";

	public const int TYPE_ID = 20;

	public const string TYPE_DESC = "Parser Symbol";

	public const int LEFT_PARENTHESES_ID = 1;

	public const int RIGHT_PARENTHESES_ID = 2;

	public const int COMMA_ID = 3;

	public const int BLANK_ID = 4;

	public const int NUMBER_ID = 1;

	public const int NUMBER_TYPE_ID = 0;

	public const string LEFT_PARENTHESES_STR = "(";

	public const string RIGHT_PARENTHESES_STR = ")";

	public const string COMMA_STR = ",";

	public const string SEMI_STR = ";";

	public const string BLANK_STR = " ";

	public const string NUMBER_STR = "_num_";

	public const string LEFT_PARENTHESES_SYN = "( ... )";

	public const string RIGHT_PARENTHESES_SYN = "( ... )";

	public const string COMMA_SYN = "(a1, ... ,an)";

	public const string SEMI_SYN = "(a1; ... ;an)";

	public const string BLANK_SYN = " ";

	public const string NUMBER_SYN = "Integer (since v.1.0): 1, -2; Decimal (since v.1.0): 0.2, -0.3, 1.2; Leading zero (since v.4.1): 001, -002.1; Scientific notation (since v.4.2): 1.2e-10, 1.2e+10, 2.3e10; No leading zero (since v.4.2): .2, -.212; Fractions (since v.4.2): 1_2, 2_1_3, 14_3; Other systems (since v.4.1): b1.111, b2.1001, b3.12021, b16.af12, h.af1, b.1001, o.0127";

	public const string LEFT_PARENTHESES_DESC = "Left parentheses";

	public const string RIGHT_PARENTHESES_DESC = "Right parentheses";

	public const string COMMA_DESC = "Comma (function parameters)";

	public const string SEMI_DESC = "Semicolon (function parameters)";

	public const string BLANK_DESC = "Blank (whitespace) character";

	public const string NUMBER_DESC = "Decimal number";

	public const string NUMBER_REG_DESC = "Regullar expression for decimal numbers";

	public const string LEFT_PARENTHESES_SINCE = "1.0";

	public const string RIGHT_PARENTHESES_SINCE = "1.0";

	public const string COMMA_SINCE = "1.0";

	public const string SEMI_SINCE = "1.0";

	public const string BLANK_SINCE = "4.2";

	public const string NUMBER_SINCE = "1.0";
}
