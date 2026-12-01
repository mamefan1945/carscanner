using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class Function2Arg
{
	public const int TYPE_ID = 5;

	public const string TYPE_DESC = "Binary Function";

	public const int LOG_ID = 1;

	public const int MOD_ID = 2;

	public const int BINOM_COEFF_ID = 3;

	public const int BERNOULLI_NUMBER_ID = 4;

	public const int STIRLING1_NUMBER_ID = 5;

	public const int STIRLING2_NUMBER_ID = 6;

	public const int WORPITZKY_NUMBER_ID = 7;

	public const int EULER_NUMBER_ID = 8;

	public const int KRONECKER_DELTA_ID = 9;

	public const int EULER_POLYNOMIAL_ID = 10;

	public const int HARMONIC_NUMBER_ID = 11;

	public const int RND_UNIFORM_CONT_ID = 12;

	public const int RND_UNIFORM_DISCR_ID = 13;

	public const int ROUND_ID = 14;

	public const int RND_NORMAL_ID = 15;

	public const int NDIG_ID = 16;

	public const int DIGIT10_ID = 17;

	public const int FACTVAL_ID = 18;

	public const int FACTEXP_ID = 19;

	public const int ROOT_ID = 20;

	public const int INC_GAMMA_LOWER_ID = 21;

	public const int INC_GAMMA_UPPER_ID = 22;

	public const int REG_GAMMA_LOWER_ID = 23;

	public const int REG_GAMMA_UPPER_ID = 24;

	public const int PERMUTATIONS_ID = 25;

	public const int BETA_ID = 26;

	public const int LOG_BETA_ID = 27;

	public const string LOG_STR = "log";

	public const string MOD_STR = "mod";

	public const string BINOM_COEFF_STR = "C";

	public const string BINOM_COEFF_NCK_STR = "nCk";

	public const string BERNOULLI_NUMBER_STR = "Bern";

	public const string STIRLING1_NUMBER_STR = "Stirl1";

	public const string STIRLING2_NUMBER_STR = "Stirl2";

	public const string WORPITZKY_NUMBER_STR = "Worp";

	public const string EULER_NUMBER_STR = "Euler";

	public const string KRONECKER_DELTA_STR = "KDelta";

	public const string EULER_POLYNOMIAL_STR = "EulerPol";

	public const string HARMONIC_NUMBER_STR = "Harm";

	public const string RND_UNIFORM_CONT_STR = "rUni";

	public const string RND_UNIFORM_DISCR_STR = "rUnid";

	public const string ROUND_STR = "round";

	public const string RND_NORMAL_STR = "rNor";

	public const string NDIG_STR = "ndig";

	public const string DIGIT10_STR = "dig10";

	public const string FACTVAL_STR = "factval";

	public const string FACTEXP_STR = "factexp";

	public const string ROOT_STR = "root";

	public const string INC_GAMMA_LOWER_STR = "GammaL";

	public const string INC_GAMMA_UPPER_STR = "GammaU";

	public const string REG_GAMMA_LOWER_STR = "GammaRegL";

	public const string REG_GAMMA_UPPER_STR = "GammaRegU";

	public const string REG_GAMMA_LOWER_P_STR = "GammaP";

	public const string REG_GAMMA_UPPER_Q_STR = "GammaQ";

	public const string PERMUTATIONS_STR = "nPk";

	public const string BETA_STR = "Beta";

	public const string LOG_BETA_STR = "logBeta";

	public const string LOG_SYN = "log(a, b)";

	public const string MOD_SYN = "mod(a, b)";

	public const string BINOM_COEFF_SYN = "C(n, k)";

	public const string BERNOULLI_NUMBER_SYN = "Bern(m, n)";

	public const string STIRLING1_NUMBER_SYN = "Stirl1(n, k)";

	public const string STIRLING2_NUMBER_SYN = "Stirl2(n, k)";

	public const string WORPITZKY_NUMBER_SYN = "Worp(n, k)";

	public const string EULER_NUMBER_SYN = "Euler(n, k)";

	public const string KRONECKER_DELTA_SYN = "KDelta(i, j)";

	public const string EULER_POLYNOMIAL_SYN = "EulerPol";

	public const string HARMONIC_NUMBER_SYN = "Harm(x, n)";

	public const string RND_UNIFORM_CONT_SYN = "rUni(a, b)";

	public const string RND_UNIFORM_DISCR_SYN = "rUnid(a, b)";

	public const string ROUND_SYN = "round(x, n)";

	public const string RND_NORMAL_SYN = "rNor(mean, stdv)";

	public const string NDIG_SYN = "ndig(number, base)";

	public const string DIGIT10_SYN = "dig10(num, pos)";

	public const string FACTVAL_SYN = "factval(number, factorid)";

	public const string FACTEXP_SYN = "factexp(number, factorid)";

	public const string ROOT_SYN = "root(rootorder, number)";

	public const string INC_GAMMA_LOWER_SYN = "GammaL(s,x)";

	public const string INC_GAMMA_UPPER_SYN = "GammaU(s,x)";

	public const string REG_GAMMA_LOWER_SYN = "GammaRegL(s,x)";

	public const string REG_GAMMA_UPPER_SYN = "GammaRegU(s,x)";

	public const string REG_GAMMA_LOWER_P_SYN = "GammaP(s,x)";

	public const string REG_GAMMA_UPPER_Q_SYN = "GammaQ(s,x)";

	public const string BINOM_COEFF_NCK_SYN = "nCk(n,k)";

	public const string PERMUTATIONS_SYN = "nPk(n,k)";

	public const string BETA_SYN = "Beta(x,y)";

	public const string LOG_BETA_SYN = "logBeta(x,y)";

	public const string LOG_DESC = "Logarithm function";

	public const string MOD_DESC = "Modulo function";

	public const string BINOM_COEFF_DESC = "Binomial coefficient function, number of k-combinations that can be drawn from n-elements set";

	public const string BERNOULLI_NUMBER_DESC = "Bernoulli numbers";

	public const string STIRLING1_NUMBER_DESC = "Stirling numbers of the first kind";

	public const string STIRLING2_NUMBER_DESC = "Stirling numbers of the second kind";

	public const string WORPITZKY_NUMBER_DESC = "Worpitzky number";

	public const string EULER_NUMBER_DESC = "Euler number";

	public const string KRONECKER_DELTA_DESC = "Kronecker delta";

	public const string EULER_POLYNOMIAL_DESC = "EulerPol";

	public const string HARMONIC_NUMBER_DESC = "Harmonic number";

	public const string RND_UNIFORM_CONT_DESC = "Random variable - Uniform continuous distribution U(a,b), usage example: 2*rUni(2,10)";

	public const string RND_UNIFORM_DISCR_DESC = "Random variable - Uniform discrete distribution U{a,b}, usage example: 2*rUnid(2,100)";

	public const string ROUND_DESC = "Half-up rounding, usage examples: round(2.2, 0) = 2, round(2.6, 0) = 3, round(2.66,1) = 2.7";

	public const string RND_NORMAL_DESC = "Random variable - Normal distribution N(m,s) m - mean, s - stddev, usage example: 3*rNor(0,1)";

	public const string NDIG_DESC = "Number of digits representing the number in numeral system with given base";

	public const string DIGIT10_DESC = "Digit at position 1 ... n (left -> right) or 0 ... -(n-1) (right -> left) - base 10 numeral system";

	public const string FACTVAL_DESC = "Prime decomposition - factor value at position between 1 ... nfact(n) - ascending order by factor value";

	public const string FACTEXP_DESC = "Prime decomposition - factor exponent / multiplicity at position between 1 ... nfact(n) - ascending order by factor value";

	public const string ROOT_DESC = "N-th order root of a number";

	public const string INC_GAMMA_LOWER_DESC = "Lower incomplete gamma special function";

	public const string INC_GAMMA_UPPER_DESC = "Upper incomplete Gamma special function";

	public const string REG_GAMMA_LOWER_DESC = "Lower regularized P gamma special function";

	public const string REG_GAMMA_UPPER_DESC = "Upper regularized Q Gamma special function";

	public const string PERMUTATIONS_DESC = "Number of k-permutations that can be drawn from n-elements set";

	public const string BETA_DESC = "The Beta special function B(x,y), also called the Euler integral of the first kind";

	public const string LOG_BETA_DESC = "The Log Beta special function ln B(x,y), also called the Log Euler integral of the first kind, ln B(x,y)";

	public const string LOG_SINCE = "1.0";

	public const string MOD_SINCE = "1.0";

	public const string BINOM_COEFF_SINCE = "1.0";

	public const string BINOM_COEFF_NCK_SINCE = "4.2";

	public const string BERNOULLI_NUMBER_SINCE = "1.0";

	public const string STIRLING1_NUMBER_SINCE = "1.0";

	public const string STIRLING2_NUMBER_SINCE = "1.0";

	public const string WORPITZKY_NUMBER_SINCE = "1.0";

	public const string EULER_NUMBER_SINCE = "1.0";

	public const string KRONECKER_DELTA_SINCE = "1.0";

	public const string EULER_POLYNOMIAL_SINCE = "1.0";

	public const string HARMONIC_NUMBER_SINCE = "1.0";

	public const string RND_UNIFORM_CONT_SINCE = "3.0";

	public const string RND_UNIFORM_DISCR_SINCE = "3.0";

	public const string ROUND_SINCE = "3.0";

	public const string RND_NORMAL_SINCE = "3.0";

	public const string NDIG_SINCE = "4.1";

	public const string DIGIT10_SINCE = "4.1";

	public const string FACTVAL_SINCE = "4.1";

	public const string FACTEXP_SINCE = "4.1";

	public const string ROOT_SINCE = "4.1";

	public const string INC_GAMMA_LOWER_SINCE = "4.2";

	public const string INC_GAMMA_UPPER_SINCE = "4.2";

	public const string REG_GAMMA_LOWER_SINCE = "4.2";

	public const string REG_GAMMA_UPPER_SINCE = "4.2";

	public const string PERMUTATIONS_SINCE = "4.2";

	public const string BETA_SINCE = "4.2";

	public const string LOG_BETA_SINCE = "4.2";
}
