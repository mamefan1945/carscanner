using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class MathConstants
{
	public const double PI = Math.PI;

	public const double E = Math.E;

	public const double EULER_MASCHERONI = 0.5772156649015329;

	public const double GOLDEN_RATIO = 1.618033988749895;

	public const double PLASTIC = 1.324717957244746;

	public const double EMBREE_TREFETHEN = 0.70258;

	public const double FEIGENBAUM_DELTA = 4.66920160910299;

	public const double FEIGENBAUM_ALFA = 2.5029078750958926;

	public const double TWIN_PRIME = 0.6601618158468696;

	public const double MEISSEL_MERTEENS = 0.26149721284764277;

	public const double BRAUN_TWIN_PRIME = 1.9021605823;

	public const double BRAUN_PRIME_QUADR = 0.87058838;

	public const double BRUIJN_NEWMAN = -2.7E-09;

	public const double CATALAN = 0.915965594177219;

	public const double LANDAU_RAMANUJAN = 0.7642236535892206;

	public const double VISWANATH = 1.13198824;

	public const double LEGENDRE = 1.0;

	public const double RAMANUJAN_SOLDNER = 1.451369234883381;

	public const double ERDOS_BORWEIN = 1.6066951524152917;

	public const double BERNSTEIN = 0.2801694990238691;

	public const double GAUSS_KUZMIN_WIRSING = 0.30366300289873266;

	public const double HAFNER_SARNAK_MCCURLEY = 0.353236371854996;

	public const double GOLOMB_DICKMAN = 0.6243299885435508;

	public const double CAHEN = 0.6434105463;

	public const double LAPLACE_LIMIT = 0.6627434193491816;

	public const double ALLADI_GRINSTEAD = 0.8093940205;

	public const double LENGYEL = 1.0986858055;

	public const double LEVY = 3.2758229187218113;

	public const double APERY = 1.2020569031595942;

	public const double MILLS = 1.3063778838630806;

	public const double BACKHOUSE = 1.4560749485826896;

	public const double PORTER = 1.4670780794;

	public const double LIEB_QUARE_ICE = 1.5396007178;

	public const double NIVEN = 1.7052111401053678;

	public const double SIERPINSKI = 2.5849817595792532;

	public const double KHINCHIN = 2.6854520010653062;

	public const double FRANSEN_ROBINSON = 2.8077702420285195;

	public const double LANDAU = 0.5;

	public const double PARABOLIC = 2.295587149392638;

	public const double OMEGA = 0.5671432904097838;

	public const double MRB = 0.187859;

	public const double LI2 = 1.045163780117493;

	public const double GOMPERTZ = 0.5963473623231941;

	public const double SQRT2 = 1.4142135623730951;

	public const double SQRTPi = 1.772453850905516;

	public const double SQRT2Pi = 2.5066282746310007;

	public static readonly double LNPI = MathFunctions.ln(Math.PI);

	public static readonly double EXP_MINUS_E = Math.Pow(Math.E, -Math.E);

	public static readonly double EXP_1_OVER_E = Math.Pow(Math.E, 1.0 / Math.E);

	public const double EXP_MINUS_1 = 1.0 / Math.E;

	public static double LN_SQRT2 = MathFunctions.ln(1.4142135623730951);

	public const double NOT_A_NUMBER = double.NaN;
}
