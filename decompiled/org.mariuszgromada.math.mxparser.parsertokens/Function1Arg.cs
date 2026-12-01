using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class Function1Arg
{
	public const int TYPE_ID = 4;

	public const string TYPE_DESC = "Unary Function";

	public const int SIN_ID = 1;

	public const int COS_ID = 2;

	public const int TAN_ID = 3;

	public const int CTAN_ID = 4;

	public const int SEC_ID = 5;

	public const int COSEC_ID = 6;

	public const int ASIN_ID = 7;

	public const int ACOS_ID = 8;

	public const int ATAN_ID = 9;

	public const int ACTAN_ID = 10;

	public const int LN_ID = 11;

	public const int LOG2_ID = 12;

	public const int LOG10_ID = 13;

	public const int RAD_ID = 14;

	public const int EXP_ID = 15;

	public const int SQRT_ID = 16;

	public const int SINH_ID = 17;

	public const int COSH_ID = 18;

	public const int TANH_ID = 19;

	public const int COTH_ID = 20;

	public const int SECH_ID = 21;

	public const int CSCH_ID = 22;

	public const int DEG_ID = 23;

	public const int ABS_ID = 24;

	public const int SGN_ID = 25;

	public const int FLOOR_ID = 26;

	public const int CEIL_ID = 27;

	public const int NOT_ID = 29;

	public const int ARSINH_ID = 30;

	public const int ARCOSH_ID = 31;

	public const int ARTANH_ID = 32;

	public const int ARCOTH_ID = 33;

	public const int ARSECH_ID = 34;

	public const int ARCSCH_ID = 35;

	public const int SA_ID = 36;

	public const int SINC_ID = 37;

	public const int BELL_NUMBER_ID = 38;

	public const int LUCAS_NUMBER_ID = 39;

	public const int FIBONACCI_NUMBER_ID = 40;

	public const int HARMONIC_NUMBER_ID = 41;

	public const int IS_PRIME_ID = 42;

	public const int PRIME_COUNT_ID = 43;

	public const int EXP_INT_ID = 44;

	public const int LOG_INT_ID = 45;

	public const int OFF_LOG_INT_ID = 46;

	public const int GAUSS_ERF_ID = 47;

	public const int GAUSS_ERFC_ID = 48;

	public const int GAUSS_ERF_INV_ID = 49;

	public const int GAUSS_ERFC_INV_ID = 50;

	public const int ULP_ID = 51;

	public const int ISNAN_ID = 52;

	public const int NDIG10_ID = 53;

	public const int NFACT_ID = 54;

	public const int ARCSEC_ID = 55;

	public const int ARCCSC_ID = 56;

	public const int GAMMA_ID = 57;

	public const int LAMBERT_W0_ID = 58;

	public const int LAMBERT_W1_ID = 59;

	public const int SGN_GAMMA_ID = 60;

	public const int LOG_GAMMA_ID = 61;

	public const int DI_GAMMA_ID = 62;

	public const int PARAM_ID = 63;

	public const string SIN_STR = "sin";

	public const string COS_STR = "cos";

	public const string TAN_STR = "tan";

	public const string TG_STR = "tg";

	public const string CTAN_STR = "ctan";

	public const string CTG_STR = "ctg";

	public const string COT_STR = "cot";

	public const string SEC_STR = "sec";

	public const string COSEC_STR = "cosec";

	public const string CSC_STR = "csc";

	public const string ASIN_STR = "asin";

	public const string ARSIN_STR = "arsin";

	public const string ARCSIN_STR = "arcsin";

	public const string ACOS_STR = "acos";

	public const string ARCOS_STR = "arcos";

	public const string ARCCOS_STR = "arccos";

	public const string ATAN_STR = "atan";

	public const string ARCTAN_STR = "arctan";

	public const string ATG_STR = "atg";

	public const string ARCTG_STR = "arctg";

	public const string ACTAN_STR = "actan";

	public const string ARCCTAN_STR = "arcctan";

	public const string ACTG_STR = "actg";

	public const string ARCCTG_STR = "arcctg";

	public const string ACOT_STR = "acot";

	public const string ARCCOT_STR = "arccot";

	public const string LN_STR = "ln";

	public const string LOG2_STR = "log2";

	public const string LOG10_STR = "log10";

	public const string RAD_STR = "rad";

	public const string EXP_STR = "exp";

	public const string SQRT_STR = "sqrt";

	public const string SINH_STR = "sinh";

	public const string COSH_STR = "cosh";

	public const string TANH_STR = "tanh";

	public const string TGH_STR = "tgh";

	public const string CTANH_STR = "ctanh";

	public const string COTH_STR = "coth";

	public const string CTGH_STR = "ctgh";

	public const string SECH_STR = "sech";

	public const string CSCH_STR = "csch";

	public const string COSECH_STR = "cosech";

	public const string DEG_STR = "deg";

	public const string ABS_STR = "abs";

	public const string SGN_STR = "sgn";

	public const string FLOOR_STR = "floor";

	public const string CEIL_STR = "ceil";

	public const string NOT_STR = "not";

	public const string ASINH_STR = "asinh";

	public const string ARSINH_STR = "arsinh";

	public const string ARCSINH_STR = "arcsinh";

	public const string ACOSH_STR = "acosh";

	public const string ARCOSH_STR = "arcosh";

	public const string ARCCOSH_STR = "arccosh";

	public const string ATANH_STR = "atanh";

	public const string ARCTANH_STR = "arctanh";

	public const string ATGH_STR = "atgh";

	public const string ARCTGH_STR = "arctgh";

	public const string ACTANH_STR = "actanh";

	public const string ARCCTANH_STR = "arcctanh";

	public const string ACOTH_STR = "acoth";

	public const string ARCOTH_STR = "arcoth";

	public const string ARCCOTH_STR = "arccoth";

	public const string ACTGH_STR = "actgh";

	public const string ARCCTGH_STR = "arcctgh";

	public const string ASECH_STR = "asech";

	public const string ARSECH_STR = "arsech";

	public const string ARCSECH_STR = "arcsech";

	public const string ACSCH_STR = "acsch";

	public const string ARCSCH_STR = "arcsch";

	public const string ARCCSCH_STR = "arccsch";

	public const string ACOSECH_STR = "acosech";

	public const string ARCOSECH_STR = "arcosech";

	public const string ARCCOSECH_STR = "arccosech";

	public const string SA_STR = "sinc";

	public const string SA1_STR = "Sa";

	public const string SINC_STR = "Sinc";

	public const string BELL_NUMBER_STR = "Bell";

	public const string LUCAS_NUMBER_STR = "Luc";

	public const string FIBONACCI_NUMBER_STR = "Fib";

	public const string HARMONIC_NUMBER_STR = "harm";

	public const string IS_PRIME_STR = "ispr";

	public const string PRIME_COUNT_STR = "Pi";

	public const string EXP_INT_STR = "Ei";

	public const string LOG_INT_STR = "li";

	public const string OFF_LOG_INT_STR = "Li";

	public const string GAUSS_ERF_STR = "erf";

	public const string GAUSS_ERFC_STR = "erfc";

	public const string GAUSS_ERF_INV_STR = "erfInv";

	public const string GAUSS_ERFC_INV_STR = "erfcInv";

	public const string ULP_STR = "ulp";

	public const string ISNAN_STR = "isNaN";

	public const string NDIG10_STR = "ndig10";

	public const string NFACT_STR = "nfact";

	public const string ARCSEC_STR = "arcsec";

	public const string ARCCSC_STR = "arccsc";

	public const string GAMMA_STR = "Gamma";

	public const string LAMBERT_W0_STR = "LambW0";

	public const string LAMBERT_W1_STR = "LambW1";

	public const string SGN_GAMMA_STR = "sgnGamma";

	public const string LOG_GAMMA_STR = "logGamma";

	public const string DI_GAMMA_STR = "diGamma";

	public const string PARAM_STR = "par";

	public const string SIN_SYN = "sin(x)";

	public const string COS_SYN = "cos(x)";

	public const string TAN_SYN = "tan(x)";

	public const string TG_SYN = "tg(x)";

	public const string CTAN_SYN = "ctan(x)";

	public const string CTG_SYN = "ctg(x)";

	public const string COT_SYN = "cot(x)";

	public const string SEC_SYN = "sec(x)";

	public const string COSEC_SYN = "cosec(x)";

	public const string CSC_SYN = "csc(x)";

	public const string ASIN_SYN = "asin(x)";

	public const string ARSIN_SYN = "arsin(x)";

	public const string ARCSIN_SYN = "arcsin(x)";

	public const string ACOS_SYN = "acos(x)";

	public const string ARCOS_SYN = "arcos(x)";

	public const string ARCCOS_SYN = "arccos(x)";

	public const string ATAN_SYN = "atan(x)";

	public const string ARCTAN_SYN = "arctan(x)";

	public const string ATG_SYN = "atg(x)";

	public const string ARCTG_SYN = "arctg(x)";

	public const string ACTAN_SYN = "actan(x)";

	public const string ARCCTAN_SYN = "arcctan(x)";

	public const string ACTG_SYN = "actg(x)";

	public const string ARCCTG_SYN = "arcctg(x)";

	public const string ACOT_SYN = "acot(x)";

	public const string ARCCOT_SYN = "arccot(x)";

	public const string LN_SYN = "ln(x)";

	public const string LOG2_SYN = "log2(x)";

	public const string LOG10_SYN = "log10(x)";

	public const string RAD_SYN = "rad(x)";

	public const string EXP_SYN = "exp(x)";

	public const string SQRT_SYN = "sqrt(x)";

	public const string SINH_SYN = "sinh(x)";

	public const string COSH_SYN = "cosh(x)";

	public const string TANH_SYN = "tanh(x)";

	public const string TGH_SYN = "tgh(x)";

	public const string CTANH_SYN = "ctanh(x)";

	public const string COTH_SYN = "coth(x)";

	public const string CTGH_SYN = "ctgh(x)";

	public const string SECH_SYN = "sech(x)";

	public const string CSCH_SYN = "csch(x)";

	public const string COSECH_SYN = "cosech(x)";

	public const string DEG_SYN = "deg(x)";

	public const string ABS_SYN = "abs(x)";

	public const string SGN_SYN = "sgn(x)";

	public const string FLOOR_SYN = "floor(x)";

	public const string CEIL_SYN = "ceil(x)";

	public const string NOT_SYN = "not(x)";

	public const string ASINH_SYN = "asinh(x)";

	public const string ARSINH_SYN = "arsinh(x)";

	public const string ARCSINH_SYN = "arcsinh(x)";

	public const string ACOSH_SYN = "acosh(x)";

	public const string ARCOSH_SYN = "arcosh(x)";

	public const string ARCCOSH_SYN = "arccosh(x)";

	public const string ATANH_SYN = "atanh(x)";

	public const string ARCTANH_SYN = "arctanh(x)";

	public const string ATGH_SYN = "atgh(x)";

	public const string ARCTGH_SYN = "arctgh(x)";

	public const string ACTANH_SYN = "actanh(x)";

	public const string ARCCTANH_SYN = "arcctanh(x)";

	public const string ACOTH_SYN = "acoth(x)";

	public const string ARCOTH_SYN = "arcoth(x)";

	public const string ARCCOTH_SYN = "arccoth(x)";

	public const string ACTGH_SYN = "actgh(x)";

	public const string ARCCTGH_SYN = "arcctgh(x)";

	public const string ASECH_SYN = "asech(x)";

	public const string ARSECH_SYN = "arsech(x)";

	public const string ARCSECH_SYN = "arcsech(x)";

	public const string ACSCH_SYN = "acsch(x)";

	public const string ARCSCH_SYN = "arcsch(x)";

	public const string ARCCSCH_SYN = "arccsch(x)";

	public const string ACOSECH_SYN = "acosech(x)";

	public const string ARCOSECH_SYN = "arcosech(x)";

	public const string ARCCOSECH_SYN = "arccosech(x)";

	public const string SA_SYN = "sinc(x)";

	public const string SA1_SYN = "Sa(x)";

	public const string SINC_SYN = "Sinc(x)";

	public const string BELL_NUMBER_SYN = "Bell(n)";

	public const string LUCAS_NUMBER_SYN = "Luc(n)";

	public const string FIBONACCI_NUMBER_SYN = "Fib(n)";

	public const string HARMONIC_NUMBER_SYN = "harm(n)";

	public const string IS_PRIME_SYN = "ispr(n)";

	public const string PRIME_COUNT_SYN = "Pi(n)";

	public const string EXP_INT_SYN = "Ei(x)";

	public const string LOG_INT_SYN = "li(x)";

	public const string OFF_LOG_INT_SYN = "Li(x)";

	public const string GAUSS_ERF_SYN = "erf(x)";

	public const string GAUSS_ERFC_SYN = "erfc(x)";

	public const string GAUSS_ERF_INV_SYN = "erfInv(x)";

	public const string GAUSS_ERFC_INV_SYN = "erfcInv(x)";

	public const string ULP_SYN = "ulp(x)";

	public const string ISNAN_SYN = "isNaN(x)";

	public const string NDIG10_SYN = "ndig10(x)";

	public const string NFACT_SYN = "nfact(x)";

	public const string ARCSEC_SYN = "arcsec(x)";

	public const string ARCCSC_SYN = "arccsc(x)";

	public const string GAMMA_SYN = "Gamma(x)";

	public const string LAMBERT_W0_SYN = "LambW0(x)";

	public const string LAMBERT_W1_SYN = "LambW1(x)";

	public const string SGN_GAMMA_SYN = "sgnGamma(x)";

	public const string LOG_GAMMA_SYN = "logGamma(x)";

	public const string DI_GAMMA_SYN = "diGamma(x)";

	public const string PARAM_SYN = "par(i)";

	public const string SIN_DESC = "Trigonometric sine function";

	public const string COS_DESC = "Trigonometric cosine function";

	public const string TAN_DESC = "Trigonometric tangent function";

	public const string CTAN_DESC = "Trigonometric cotangent function";

	public const string SEC_DESC = "Trigonometric secant function";

	public const string COSEC_DESC = "Trigonometric cosecant function";

	public const string ASIN_DESC = "Inverse trigonometric sine function";

	public const string ACOS_DESC = "Inverse trigonometric cosine function";

	public const string ATAN_DESC = "Inverse trigonometric tangent function";

	public const string ACTAN_DESC = "Inverse trigonometric cotangent function";

	public const string LN_DESC = "Natural logarithm function (base e)";

	public const string LOG2_DESC = "Binary logarithm function (base 2)";

	public const string LOG10_DESC = "Common logarithm function (base 10)";

	public const string RAD_DESC = "Degrees to radians function";

	public const string EXP_DESC = "Exponential function";

	public const string SQRT_DESC = "Squre root function";

	public const string SINH_DESC = "Hyperbolic sine function";

	public const string COSH_DESC = "Hyperbolic cosine function";

	public const string TANH_DESC = "Hyperbolic tangent function";

	public const string COTH_DESC = "Hyperbolic cotangent function";

	public const string SECH_DESC = "Hyperbolic secant function";

	public const string CSCH_DESC = "Hyperbolic cosecant function";

	public const string DEG_DESC = "Radians to degrees function";

	public const string ABS_DESC = "Absolut value function";

	public const string SGN_DESC = "Signum function";

	public const string FLOOR_DESC = "Floor function";

	public const string CEIL_DESC = "Ceiling function";

	public const string NOT_DESC = "Negation function";

	public const string ARSINH_DESC = "Inverse hyperbolic sine function";

	public const string ARCOSH_DESC = "Inverse hyperbolic cosine function";

	public const string ARTANH_DESC = "Inverse hyperbolic tangent function";

	public const string ARCOTH_DESC = "Inverse hyperbolic cotangent function";

	public const string ARSECH_DESC = "Inverse hyperbolic secant function";

	public const string ARCSCH_DESC = "Inverse hyperbolic cosecant function";

	public const string SA_DESC = "Sinc function (normalized)";

	public const string SINC_DESC = "Sinc function (unnormalized)";

	public const string BELL_NUMBER_DESC = "Bell number";

	public const string LUCAS_NUMBER_DESC = "Lucas number";

	public const string FIBONACCI_NUMBER_DESC = "Fibonacci number";

	public const string HARMONIC_NUMBER_DESC = "Harmonic number";

	public const string IS_PRIME_DESC = "Prime number test (is number a prime?)";

	public const string PRIME_COUNT_DESC = "Prime-counting function - Pi(x)";

	public const string EXP_INT_DESC = "Exponential integral function (non-elementary special function) - usage example: Ei(x)";

	public const string LOG_INT_DESC = "Logarithmic integral function (non-elementary special function) - usage example: li(x)";

	public const string OFF_LOG_INT_DESC = "Offset logarithmic integral function (non-elementary special function) - usage example: Li(x)";

	public const string GAUSS_ERF_DESC = "Gauss error function (non-elementary special function) - usage example: 2 + erf(x)";

	public const string GAUSS_ERFC_DESC = "Gauss complementary error function (non-elementary special function) - usage example: 1 - erfc(x)";

	public const string GAUSS_ERF_INV_DESC = "Inverse Gauss error function (non-elementary special function) - usage example: erfInv(x)";

	public const string GAUSS_ERFC_INV_DESC = "Inverse Gauss complementary error function (non-elementary special function) - usage example: erfcInv(x)";

	public const string ULP_DESC = "Unit in The Last Place - ulp(0.1)";

	public const string ISNAN_DESC = "Returns true = 1 if value is a Not-a-Number (NaN), false = 0 otherwise - usage example: isNaN(x)";

	public const string NDIG10_DESC = "Number of digits in numeral system with base 10";

	public const string NFACT_DESC = "Prime decomposition - number of distinct prime factors";

	public const string ARCSEC_DESC = "Inverse trigonometric secant";

	public const string ARCCSC_DESC = "Inverse trigonometric cosecant";

	public const string GAMMA_DESC = "Gamma special function Γ(s)";

	public const string LAMBERT_W0_DESC = "Lambert-W special function, principal branch 0, also called the omega function or product logarithm";

	public const string LAMBERT_W1_DESC = "Lambert-W special function, branch -1, also called the omega function or product logarithm";

	public const string SGN_GAMMA_DESC = "Signum of Gamma special function, Γ(s)";

	public const string LOG_GAMMA_DESC = "Log Gamma special function, lnΓ(s)";

	public const string DI_GAMMA_DESC = "Digamma function as the logarithmic derivative of the Gamma special function, ψ(x)";

	public const string PARAM_DESC = "Automatically generated function for user defined functions, returns function parameter value at index 'i'";

	public const string SIN_SINCE = "1.0";

	public const string COS_SINCE = "1.0";

	public const string TAN_SINCE = "1.0";

	public const string CTAN_SINCE = "1.0";

	public const string SEC_SINCE = "1.0";

	public const string COSEC_SINCE = "1.0";

	public const string ASIN_SINCE = "1.0";

	public const string ACOS_SINCE = "1.0";

	public const string ATAN_SINCE = "1.0";

	public const string ACTAN_SINCE = "1.0";

	public const string LN_SINCE = "1.0";

	public const string LOG2_SINCE = "1.0";

	public const string LOG10_SINCE = "1.0";

	public const string RAD_SINCE = "1.0";

	public const string EXP_SINCE = "1.0";

	public const string SQRT_SINCE = "1.0";

	public const string SINH_SINCE = "1.0";

	public const string COSH_SINCE = "1.0";

	public const string TANH_SINCE = "1.0";

	public const string COTH_SINCE = "1.0";

	public const string SECH_SINCE = "1.0";

	public const string CSCH_SINCE = "1.0";

	public const string DEG_SINCE = "1.0";

	public const string ABS_SINCE = "1.0";

	public const string SGN_SINCE = "1.0";

	public const string FLOOR_SINCE = "1.0";

	public const string CEIL_SINCE = "1.0";

	public const string NOT_SINCE = "1.0";

	public const string ARSINH_SINCE = "1.0";

	public const string ARCOSH_SINCE = "1.0";

	public const string ARTANH_SINCE = "1.0";

	public const string ARCOTH_SINCE = "1.0";

	public const string ARSECH_SINCE = "1.0";

	public const string ARCSCH_SINCE = "1.0";

	public const string SA_SINCE = "1.0";

	public const string SINC_SINCE = "1.0";

	public const string BELL_NUMBER_SINCE = "1.0";

	public const string LUCAS_NUMBER_SINCE = "1.0";

	public const string FIBONACCI_NUMBER_SINCE = "1.0";

	public const string HARMONIC_NUMBER_SINCE = "1.0";

	public const string IS_PRIME_SINCE = "2.3";

	public const string PRIME_COUNT_SINCE = "2.3";

	public const string EXP_INT_SINCE = "2.3";

	public const string LOG_INT_SINCE = "2.3";

	public const string OFF_LOG_INT_SINCE = "2.3";

	public const string GAUSS_ERF_SINCE = "3.0";

	public const string GAUSS_ERFC_SINCE = "3.0";

	public const string GAUSS_ERF_INV_SINCE = "3.0";

	public const string GAUSS_ERFC_INV_SINCE = "3.0";

	public const string ULP_SINCE = "3.0";

	public const string ISNAN_SINCE = "4.1";

	public const string NDIG10_SINCE = "4.1";

	public const string NFACT_SINCE = "4.1";

	public const string ARCSEC_SINCE = "4.1";

	public const string ARCCSC_SINCE = "4.1";

	public const string GAMMA_SINCE = "4.2";

	public const string LAMBERT_W0_SINCE = "4.2";

	public const string LAMBERT_W1_SINCE = "4.2";

	public const string SGN_GAMMA_SINCE = "4.2";

	public const string LOG_GAMMA_SINCE = "4.2";

	public const string DI_GAMMA_SINCE = "4.2";

	public const string PARAM_SINCE = "4.2";
}
