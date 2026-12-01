using System;

namespace org.mariuszgromada.math.mxparser.parsertokens;

[CLSCompliant(true)]
public sealed class ConstantValue
{
	public const int TYPE_ID = 9;

	public const string TYPE_DESC = "Constant Value";

	public const int PI_ID = 1;

	public const int EULER_ID = 2;

	public const int EULER_MASCHERONI_ID = 3;

	public const int GOLDEN_RATIO_ID = 4;

	public const int PLASTIC_ID = 5;

	public const int EMBREE_TREFETHEN_ID = 6;

	public const int FEIGENBAUM_DELTA_ID = 7;

	public const int FEIGENBAUM_ALFA_ID = 8;

	public const int TWIN_PRIME_ID = 9;

	public const int MEISSEL_MERTEENS_ID = 10;

	public const int BRAUN_TWIN_PRIME_ID = 11;

	public const int BRAUN_PRIME_QUADR_ID = 12;

	public const int BRUIJN_NEWMAN_ID = 13;

	public const int CATALAN_ID = 14;

	public const int LANDAU_RAMANUJAN_ID = 15;

	public const int VISWANATH_ID = 16;

	public const int LEGENDRE_ID = 17;

	public const int RAMANUJAN_SOLDNER_ID = 18;

	public const int ERDOS_BORWEIN_ID = 19;

	public const int BERNSTEIN_ID = 20;

	public const int GAUSS_KUZMIN_WIRSING_ID = 21;

	public const int HAFNER_SARNAK_MCCURLEY_ID = 22;

	public const int GOLOMB_DICKMAN_ID = 23;

	public const int CAHEN_ID = 24;

	public const int LAPLACE_LIMIT_ID = 25;

	public const int ALLADI_GRINSTEAD_ID = 26;

	public const int LENGYEL_ID = 27;

	public const int LEVY_ID = 28;

	public const int APERY_ID = 29;

	public const int MILLS_ID = 30;

	public const int BACKHOUSE_ID = 31;

	public const int PORTER_ID = 32;

	public const int LIEB_QUARE_ICE_ID = 33;

	public const int NIVEN_ID = 34;

	public const int SIERPINSKI_ID = 35;

	public const int KHINCHIN_ID = 36;

	public const int FRANSEN_ROBINSON_ID = 37;

	public const int LANDAU_ID = 38;

	public const int PARABOLIC_ID = 39;

	public const int OMEGA_ID = 40;

	public const int MRB_ID = 41;

	public const int LI2_ID = 42;

	public const int GOMPERTZ_ID = 43;

	public const int LIGHT_SPEED_ID = 101;

	public const int GRAVITATIONAL_CONSTANT_ID = 102;

	public const int GRAVIT_ACC_EARTH_ID = 103;

	public const int PLANCK_CONSTANT_ID = 104;

	public const int PLANCK_CONSTANT_REDUCED_ID = 105;

	public const int PLANCK_LENGTH_ID = 106;

	public const int PLANCK_MASS_ID = 107;

	public const int PLANCK_TIME_ID = 108;

	public const int LIGHT_YEAR_ID = 201;

	public const int ASTRONOMICAL_UNIT_ID = 202;

	public const int PARSEC_ID = 203;

	public const int KILOPARSEC_ID = 204;

	public const int EARTH_RADIUS_EQUATORIAL_ID = 205;

	public const int EARTH_RADIUS_POLAR_ID = 206;

	public const int EARTH_RADIUS_MEAN_ID = 207;

	public const int EARTH_MASS_ID = 208;

	public const int EARTH_SEMI_MAJOR_AXIS_ID = 209;

	public const int MOON_RADIUS_MEAN_ID = 210;

	public const int MOON_MASS_ID = 211;

	public const int MONN_SEMI_MAJOR_AXIS_ID = 212;

	public const int SOLAR_RADIUS_ID = 213;

	public const int SOLAR_MASS_ID = 214;

	public const int MERCURY_RADIUS_MEAN_ID = 215;

	public const int MERCURY_MASS_ID = 216;

	public const int MERCURY_SEMI_MAJOR_AXIS_ID = 217;

	public const int VENUS_RADIUS_MEAN_ID = 218;

	public const int VENUS_MASS_ID = 219;

	public const int VENUS_SEMI_MAJOR_AXIS_ID = 220;

	public const int MARS_RADIUS_MEAN_ID = 221;

	public const int MARS_MASS_ID = 222;

	public const int MARS_SEMI_MAJOR_AXIS_ID = 223;

	public const int JUPITER_RADIUS_MEAN_ID = 224;

	public const int JUPITER_MASS_ID = 225;

	public const int JUPITER_SEMI_MAJOR_AXIS_ID = 226;

	public const int SATURN_RADIUS_MEAN_ID = 227;

	public const int SATURN_MASS_ID = 228;

	public const int SATURN_SEMI_MAJOR_AXIS_ID = 229;

	public const int URANUS_RADIUS_MEAN_ID = 230;

	public const int URANUS_MASS_ID = 231;

	public const int URANUS_SEMI_MAJOR_AXIS_ID = 232;

	public const int NEPTUNE_RADIUS_MEAN_ID = 233;

	public const int NEPTUNE_MASS_ID = 234;

	public const int NEPTUNE_SEMI_MAJOR_AXIS_ID = 235;

	public const int TRUE_ID = 301;

	public const int FALSE_ID = 302;

	public const int NPAR_ID = 303;

	public const int NAN_ID = 999;

	public const int NaN = -1;

	public const string PI_STR = "pi";

	public const string EULER_STR = "e";

	public const string EULER_MASCHERONI_STR = "[gam]";

	public const string GOLDEN_RATIO_STR = "[phi]";

	public const string PLASTIC_STR = "[PN]";

	public const string EMBREE_TREFETHEN_STR = "[B*]";

	public const string FEIGENBAUM_DELTA_STR = "[F'd]";

	public const string FEIGENBAUM_ALFA_STR = "[F'a]";

	public const string TWIN_PRIME_STR = "[C2]";

	public const string MEISSEL_MERTEENS_STR = "[M1]";

	public const string BRAUN_TWIN_PRIME_STR = "[B2]";

	public const string BRAUN_PRIME_QUADR_STR = "[B4]";

	public const string BRUIJN_NEWMAN_STR = "[BN'L]";

	public const string CATALAN_STR = "[Kat]";

	public const string LANDAU_RAMANUJAN_STR = "[K*]";

	public const string VISWANATH_STR = "[K.]";

	public const string LEGENDRE_STR = "[B'L]";

	public const string RAMANUJAN_SOLDNER_STR = "[RS'm]";

	public const string ERDOS_BORWEIN_STR = "[EB'e]";

	public const string BERNSTEIN_STR = "[Bern]";

	public const string GAUSS_KUZMIN_WIRSING_STR = "[GKW'l]";

	public const string HAFNER_SARNAK_MCCURLEY_STR = "[HSM's]";

	public const string GOLOMB_DICKMAN_STR = "[lm]";

	public const string CAHEN_STR = "[Cah]";

	public const string LAPLACE_LIMIT_STR = "[Ll]";

	public const string ALLADI_GRINSTEAD_STR = "[AG]";

	public const string LENGYEL_STR = "[L*]";

	public const string LEVY_STR = "[L.]";

	public const string APERY_STR = "[Dz3]";

	public const string MILLS_STR = "[A3n]";

	public const string BACKHOUSE_STR = "[Bh]";

	public const string PORTER_STR = "[Pt]";

	public const string LIEB_QUARE_ICE_STR = "[L2]";

	public const string NIVEN_STR = "[Nv]";

	public const string SIERPINSKI_STR = "[Ks]";

	public const string KHINCHIN_STR = "[Kh]";

	public const string FRANSEN_ROBINSON_STR = "[FR]";

	public const string LANDAU_STR = "[La]";

	public const string PARABOLIC_STR = "[P2]";

	public const string OMEGA_STR = "[Om]";

	public const string MRB_STR = "[MRB]";

	public const string LI2_STR = "[li2]";

	public const string GOMPERTZ_STR = "[EG]";

	public const string LIGHT_SPEED_STR = "[c]";

	public const string GRAVITATIONAL_CONSTANT_STR = "[G.]";

	public const string GRAVIT_ACC_EARTH_STR = "[g]";

	public const string PLANCK_CONSTANT_STR = "[hP]";

	public const string PLANCK_CONSTANT_REDUCED_STR = "[h-]";

	public const string PLANCK_LENGTH_STR = "[lP]";

	public const string PLANCK_MASS_STR = "[mP]";

	public const string PLANCK_TIME_STR = "[tP]";

	public const string LIGHT_YEAR_STR = "[ly]";

	public const string ASTRONOMICAL_UNIT_STR = "[au]";

	public const string PARSEC_STR = "[pc]";

	public const string KILOPARSEC_STR = "[kpc]";

	public const string EARTH_RADIUS_EQUATORIAL_STR = "[Earth-R-eq]";

	public const string EARTH_RADIUS_POLAR_STR = "[Earth-R-po]";

	public const string EARTH_RADIUS_MEAN_STR = "[Earth-R]";

	public const string EARTH_MASS_STR = "[Earth-M]";

	public const string EARTH_SEMI_MAJOR_AXIS_STR = "[Earth-D]";

	public const string MOON_RADIUS_MEAN_STR = "[Moon-R]";

	public const string MOON_MASS_STR = "[Moon-M]";

	public const string MONN_SEMI_MAJOR_AXIS_STR = "[Moon-D]";

	public const string SOLAR_RADIUS_STR = "[Solar-R]";

	public const string SOLAR_MASS_STR = "[Solar-M]";

	public const string MERCURY_RADIUS_MEAN_STR = "[Mercury-R]";

	public const string MERCURY_MASS_STR = "[Mercury-M]";

	public const string MERCURY_SEMI_MAJOR_AXIS_STR = "[Mercury-D]";

	public const string VENUS_RADIUS_MEAN_STR = "[Venus-R]";

	public const string VENUS_MASS_STR = "[Venus-M]";

	public const string VENUS_SEMI_MAJOR_AXIS_STR = "[Venus-D]";

	public const string MARS_RADIUS_MEAN_STR = "[Mars-R]";

	public const string MARS_MASS_STR = "[Mars-M]";

	public const string MARS_SEMI_MAJOR_AXIS_STR = "[Mars-D]";

	public const string JUPITER_RADIUS_MEAN_STR = "[Jupiter-R]";

	public const string JUPITER_MASS_STR = "[Jupiter-M]";

	public const string JUPITER_SEMI_MAJOR_AXIS_STR = "[Jupiter-D]";

	public const string SATURN_RADIUS_MEAN_STR = "[Saturn-R]";

	public const string SATURN_MASS_STR = "[Saturn-M]";

	public const string SATURN_SEMI_MAJOR_AXIS_STR = "[Saturn-D]";

	public const string URANUS_RADIUS_MEAN_STR = "[Uranus-R]";

	public const string URANUS_MASS_STR = "[Uranus-M]";

	public const string URANUS_SEMI_MAJOR_AXIS_STR = "[Uranus-D]";

	public const string NEPTUNE_RADIUS_MEAN_STR = "[Neptune-R]";

	public const string NEPTUNE_MASS_STR = "[Neptune-M]";

	public const string NEPTUNE_SEMI_MAJOR_AXIS_STR = "[Neptune-D]";

	public const string TRUE_STR = "[true]";

	public const string FALSE_STR = "[false]";

	public const string NPAR_STR = "[npar]";

	public const string NAN_STR = "[NaN]";

	public const string PI_SYN = "pi";

	public const string EULER_SYN = "e";

	public const string EULER_MASCHERONI_SYN = "[gam]";

	public const string GOLDEN_RATIO_SYN = "[phi]";

	public const string PLASTIC_SYN = "[PN]";

	public const string EMBREE_TREFETHEN_SYN = "[B*]";

	public const string FEIGENBAUM_DELTA_SYN = "[F'd]";

	public const string FEIGENBAUM_ALFA_SYN = "[F'a]";

	public const string TWIN_PRIME_SYN = "[C2]";

	public const string MEISSEL_MERTEENS_SYN = "[M1]";

	public const string BRAUN_TWIN_PRIME_SYN = "[B2]";

	public const string BRAUN_PRIME_QUADR_SYN = "[B4]";

	public const string BRUIJN_NEWMAN_SYN = "[BN'L]";

	public const string CATALAN_SYN = "[Kat]";

	public const string LANDAU_RAMANUJAN_SYN = "[K*]";

	public const string VISWANATH_SYN = "[K.]";

	public const string LEGENDRE_SYN = "[B'L]";

	public const string RAMANUJAN_SOLDNER_SYN = "[RS'm]";

	public const string ERDOS_BORWEIN_SYN = "[EB'e]";

	public const string BERNSTEIN_SYN = "[Bern]";

	public const string GAUSS_KUZMIN_WIRSING_SYN = "[GKW'l]";

	public const string HAFNER_SARNAK_MCCURLEY_SYN = "[HSM's]";

	public const string GOLOMB_DICKMAN_SYN = "[lm]";

	public const string CAHEN_SYN = "[Cah]";

	public const string LAPLACE_LIMIT_SYN = "[Ll]";

	public const string ALLADI_GRINSTEAD_SYN = "[AG]";

	public const string LENGYEL_SYN = "[L*]";

	public const string LEVY_SYN = "[L.]";

	public const string APERY_SYN = "[Dz3]";

	public const string MILLS_SYN = "[A3n]";

	public const string BACKHOUSE_SYN = "[Bh]";

	public const string PORTER_SYN = "[Pt]";

	public const string LIEB_QUARE_ICE_SYN = "[L2]";

	public const string NIVEN_SYN = "[Nv]";

	public const string SIERPINSKI_SYN = "[Ks]";

	public const string KHINCHIN_SYN = "[Kh]";

	public const string FRANSEN_ROBINSON_SYN = "[FR]";

	public const string LANDAU_SYN = "[La]";

	public const string PARABOLIC_SYN = "[P2]";

	public const string OMEGA_SYN = "[Om]";

	public const string MRB_SYN = "[MRB]";

	public const string LI2_SYN = "[li2]";

	public const string GOMPERTZ_SYN = "[EG]";

	public const string LIGHT_SPEED_SYN = "[c]";

	public const string GRAVITATIONAL_CONSTANT_SYN = "[G.]";

	public const string GRAVIT_ACC_EARTH_SYN = "[g]";

	public const string PLANCK_CONSTANT_SYN = "[hP]";

	public const string PLANCK_CONSTANT_REDUCED_SYN = "[h-]";

	public const string PLANCK_LENGTH_SYN = "[lP]";

	public const string PLANCK_MASS_SYN = "[mP]";

	public const string PLANCK_TIME_SYN = "[tP]";

	public const string LIGHT_YEAR_SYN = "[ly]";

	public const string ASTRONOMICAL_UNIT_SYN = "[au]";

	public const string PARSEC_SYN = "[pc]";

	public const string KILOPARSEC_SYN = "[kpc]";

	public const string EARTH_RADIUS_EQUATORIAL_SYN = "[Earth-R-eq]";

	public const string EARTH_RADIUS_POLAR_SYN = "[Earth-R-po]";

	public const string EARTH_RADIUS_MEAN_SYN = "[Earth-R]";

	public const string EARTH_MASS_SYN = "[Earth-M]";

	public const string EARTH_SEMI_MAJOR_AXIS_SYN = "[Earth-D]";

	public const string MOON_RADIUS_MEAN_SYN = "[Moon-R]";

	public const string MOON_MASS_SYN = "[Moon-M]";

	public const string MONN_SEMI_MAJOR_AXIS_SYN = "[Moon-D]";

	public const string SOLAR_RADIUS_SYN = "[Solar-R]";

	public const string SOLAR_MASS_SYN = "[Solar-M]";

	public const string MERCURY_RADIUS_MEAN_SYN = "[Mercury-R]";

	public const string MERCURY_MASS_SYN = "[Mercury-M]";

	public const string MERCURY_SEMI_MAJOR_AXIS_SYN = "[Mercury-D]";

	public const string VENUS_RADIUS_MEAN_SYN = "[Venus-R]";

	public const string VENUS_MASS_SYN = "[Venus-M]";

	public const string VENUS_SEMI_MAJOR_AXIS_SYN = "[Venus-D]";

	public const string MARS_RADIUS_MEAN_SYN = "[Mars-R]";

	public const string MARS_MASS_SYN = "[Mars-M]";

	public const string MARS_SEMI_MAJOR_AXIS_SYN = "[Mars-D]";

	public const string JUPITER_RADIUS_MEAN_SYN = "[Jupiter-R]";

	public const string JUPITER_MASS_SYN = "[Jupiter-M]";

	public const string JUPITER_SEMI_MAJOR_AXIS_SYN = "[Jupiter-D]";

	public const string SATURN_RADIUS_MEAN_SYN = "[Saturn-R]";

	public const string SATURN_MASS_SYN = "[Saturn-M]";

	public const string SATURN_SEMI_MAJOR_AXIS_SYN = "[Saturn-D]";

	public const string URANUS_RADIUS_MEAN_SYN = "[Uranus-R]";

	public const string URANUS_MASS_SYN = "[Uranus-M]";

	public const string URANUS_SEMI_MAJOR_AXIS_SYN = "[Uranus-D]";

	public const string NEPTUNE_RADIUS_MEAN_SYN = "[Neptune-R]";

	public const string NEPTUNE_MASS_SYN = "[Neptune-M]";

	public const string NEPTUNE_SEMI_MAJOR_AXIS_SYN = "[Neptune-D]";

	public const string TRUE_SYN = "[true]";

	public const string FALSE_SYN = "[false]";

	public const string NPAR_SYN = "[npar]";

	public const string NAN_SYN = "[NaN]";

	public const string PI_DESC = "Pi, Archimedes' constant or Ludolph's number";

	public const string EULER_DESC = "Napier's constant, or Euler's number, base of Natural logarithm";

	public const string EULER_MASCHERONI_DESC = "Euler-Mascheroni constant";

	public const string GOLDEN_RATIO_DESC = "Golden ratio";

	public const string PLASTIC_DESC = "Plastic constant";

	public const string EMBREE_TREFETHEN_DESC = "Embree-Trefethen constant";

	public const string FEIGENBAUM_DELTA_DESC = "Feigenbaum constant alfa";

	public const string FEIGENBAUM_ALFA_DESC = "Feigenbaum constant delta";

	public const string TWIN_PRIME_DESC = "Twin prime constant";

	public const string MEISSEL_MERTEENS_DESC = "Meissel-Mertens constant";

	public const string BRAUN_TWIN_PRIME_DESC = "Brun's constant for twin primes";

	public const string BRAUN_PRIME_QUADR_DESC = "Brun's constant for prime quadruplets";

	public const string BRUIJN_NEWMAN_DESC = "de Bruijn-Newman constant";

	public const string CATALAN_DESC = "Catalan's constant";

	public const string LANDAU_RAMANUJAN_DESC = "Landau-Ramanujan constant";

	public const string VISWANATH_DESC = "Viswanath's constant";

	public const string LEGENDRE_DESC = "Legendre's constant";

	public const string RAMANUJAN_SOLDNER_DESC = "Ramanujan-Soldner constant";

	public const string ERDOS_BORWEIN_DESC = "Erdos-Borwein constant";

	public const string BERNSTEIN_DESC = "Bernstein's constant";

	public const string GAUSS_KUZMIN_WIRSING_DESC = "Gauss-Kuzmin-Wirsing constant";

	public const string HAFNER_SARNAK_MCCURLEY_DESC = "Hafner-Sarnak-McCurley constant";

	public const string GOLOMB_DICKMAN_DESC = "Golomb-Dickman constant";

	public const string CAHEN_DESC = "Cahen's constant";

	public const string LAPLACE_LIMIT_DESC = "Laplace limit";

	public const string ALLADI_GRINSTEAD_DESC = "Alladi-Grinstead constant";

	public const string LENGYEL_DESC = "Lengyel's constant";

	public const string LEVY_DESC = "Levy's constant";

	public const string APERY_DESC = "Apery's constant";

	public const string MILLS_DESC = "Mills' constant";

	public const string BACKHOUSE_DESC = "Backhouse's constant";

	public const string PORTER_DESC = "Porter's constant";

	public const string LIEB_QUARE_ICE_DESC = "Lieb's square ice constant";

	public const string NIVEN_DESC = "Niven's constant";

	public const string SIERPINSKI_DESC = "Sierpinski's constant";

	public const string KHINCHIN_DESC = "Khinchin's constant";

	public const string FRANSEN_ROBINSON_DESC = "Fransen-Robinson constant";

	public const string LANDAU_DESC = "Landau's constant";

	public const string PARABOLIC_DESC = "Parabolic constant";

	public const string OMEGA_DESC = "Omega constant";

	public const string MRB_DESC = "MRB constant";

	public const string LI2_DESC = "li(2) - Logarithmic integral function at x=2";

	public const string GOMPERTZ_DESC = "Gompertz constant";

	public const string LIGHT_SPEED_DESC = "<Physical Constant> Light speed in vacuum [m/s] (m=1, s=1)";

	public const string GRAVITATIONAL_CONSTANT_DESC = "<Physical Constant> Gravitational constant (m=1, kg=1, s=1)]";

	public const string GRAVIT_ACC_EARTH_DESC = "<Physical Constant> Gravitational acceleration on Earth [m/s^2] (m=1, s=1)";

	public const string PLANCK_CONSTANT_DESC = "<Physical Constant> Planck constant (m=1, kg=1, s=1)";

	public const string PLANCK_CONSTANT_REDUCED_DESC = "<Physical Constant> Reduced Planck constant / Dirac constant (m=1, kg=1, s=1)]";

	public const string PLANCK_LENGTH_DESC = "<Physical Constant> Planck length [m] (m=1)";

	public const string PLANCK_MASS_DESC = "<Physical Constant> Planck mass [kg] (kg=1)";

	public const string PLANCK_TIME_DESC = "<Physical Constant> Planck time [s] (s=1)";

	public const string LIGHT_YEAR_DESC = "<Astronomical Constant> Light year [m] (m=1)";

	public const string ASTRONOMICAL_UNIT_DESC = "<Astronomical Constant> Astronomical unit [m] (m=1)";

	public const string PARSEC_DESC = "<Astronomical Constant> Parsec [m] (m=1)";

	public const string KILOPARSEC_DESC = "<Astronomical Constant> Kiloparsec [m] (m=1)";

	public const string EARTH_RADIUS_EQUATORIAL_DESC = "<Astronomical Constant> Earth equatorial radius [m] (m=1)";

	public const string EARTH_RADIUS_POLAR_DESC = "<Astronomical Constant> Earth polar radius [m] (m=1)";

	public const string EARTH_RADIUS_MEAN_DESC = "<Astronomical Constant> Earth mean radius (m=1)";

	public const string EARTH_MASS_DESC = "<Astronomical Constant> Earth mass [kg] (kg=1)";

	public const string EARTH_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Earth-Sun distance - semi major axis [m] (m=1)";

	public const string MOON_RADIUS_MEAN_DESC = "<Astronomical Constant> Moon mean radius [m] (m=1)";

	public const string MOON_MASS_DESC = "<Astronomical Constant> Moon mass [kg] (kg=1)";

	public const string MONN_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Moon-Earth distance - semi major axis [m] (m=1)";

	public const string SOLAR_RADIUS_DESC = "<Astronomical Constant> Solar mean radius [m] (m=1)";

	public const string SOLAR_MASS_DESC = "<Astronomical Constant> Solar mass [kg] (kg=1)";

	public const string MERCURY_RADIUS_MEAN_DESC = "<Astronomical Constant> Mercury mean radius [m] (m=1)";

	public const string MERCURY_MASS_DESC = "<Astronomical Constant> Mercury mass [kg] (kg=1)";

	public const string MERCURY_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Mercury-Sun distance - semi major axis [m] (m=1)";

	public const string VENUS_RADIUS_MEAN_DESC = "<Astronomical Constant> Venus mean radius [m] (m=1)";

	public const string VENUS_MASS_DESC = "<Astronomical Constant> Venus mass [kg] (kg=1)";

	public const string VENUS_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Venus-Sun distance - semi major axis [m] (m=1)";

	public const string MARS_RADIUS_MEAN_DESC = "<Astronomical Constant> Mars mean radius [m] (m=1)";

	public const string MARS_MASS_DESC = "<Astronomical Constant> Mars mass [kg] (kg=1)";

	public const string MARS_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Mars-Sun distance - semi major axis [m] (m=1)";

	public const string JUPITER_RADIUS_MEAN_DESC = "<Astronomical Constant> Jupiter mean radius [m] (m=1)";

	public const string JUPITER_MASS_DESC = "<Astronomical Constant> Jupiter mass [kg] (kg=1)";

	public const string JUPITER_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Jupiter-Sun distance - semi major axis [m] (m=1)";

	public const string SATURN_RADIUS_MEAN_DESC = "<Astronomical Constant> Saturn mean radius [m] (m=1)";

	public const string SATURN_MASS_DESC = "<Astronomical Constant> Saturn mass [kg] (kg=1)";

	public const string SATURN_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Saturn-Sun distance - semi major axis [m] (m=1)";

	public const string URANUS_RADIUS_MEAN_DESC = "<Astronomical Constant> Uranus mean radius [m] (m=1)";

	public const string URANUS_MASS_DESC = "<Astronomical Constant> Uranus mass [kg] (kg=1)";

	public const string URANUS_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Uranus-Sun distance - semi major axis [m] (m=1)";

	public const string NEPTUNE_RADIUS_MEAN_DESC = "<Astronomical Constant> Neptune mean radius [m] (m=1)";

	public const string NEPTUNE_MASS_DESC = "<Astronomical Constant> Neptune mass [kg] (kg=1)";

	public const string NEPTUNE_SEMI_MAJOR_AXIS_DESC = "<Astronomical Constant> Neptune-Sun distance - semi major axis [m] (m=1)";

	public const string TRUE_DESC = "Boolean True represented as double, [true] = 1";

	public const string FALSE_DESC = "Boolean False represented as double, [false] = 0";

	public const string NPAR_DESC = "Automatically generated constant for user defined functions, returns number of given function parameters";

	public const string NAN_DESC = "Not-a-Number";

	public const string PI_SINCE = "1.0";

	public const string EULER_SINCE = "1.0";

	public const string EULER_MASCHERONI_SINCE = "1.0";

	public const string GOLDEN_RATIO_SINCE = "1.0";

	public const string PLASTIC_SINCE = "1.0";

	public const string EMBREE_TREFETHEN_SINCE = "1.0";

	public const string FEIGENBAUM_DELTA_SINCE = "1.0";

	public const string FEIGENBAUM_ALFA_SINCE = "1.0";

	public const string TWIN_PRIME_SINCE = "1.0";

	public const string MEISSEL_MERTEENS_SINCE = "1.0";

	public const string BRAUN_TWIN_PRIME_SINCE = "1.0";

	public const string BRAUN_PRIME_QUADR_SINCE = "1.0";

	public const string BRUIJN_NEWMAN_SINCE = "1.0";

	public const string CATALAN_SINCE = "1.0";

	public const string LANDAU_RAMANUJAN_SINCE = "1.0";

	public const string VISWANATH_SINCE = "1.0";

	public const string LEGENDRE_SINCE = "1.0";

	public const string RAMANUJAN_SOLDNER_SINCE = "1.0";

	public const string ERDOS_BORWEIN_SINCE = "1.0";

	public const string BERNSTEIN_SINCE = "1.0";

	public const string GAUSS_KUZMIN_WIRSING_SINCE = "1.0";

	public const string HAFNER_SARNAK_MCCURLEY_SINCE = "1.0";

	public const string GOLOMB_DICKMAN_SINCE = "1.0";

	public const string CAHEN_SINCE = "1.0";

	public const string LAPLACE_LIMIT_SINCE = "1.0";

	public const string ALLADI_GRINSTEAD_SINCE = "1.0";

	public const string LENGYEL_SINCE = "1.0";

	public const string LEVY_SINCE = "1.0";

	public const string APERY_SINCE = "1.0";

	public const string MILLS_SINCE = "1.0";

	public const string BACKHOUSE_SINCE = "1.0";

	public const string PORTER_SINCE = "1.0";

	public const string LIEB_QUARE_ICE_SINCE = "1.0";

	public const string NIVEN_SINCE = "1.0";

	public const string SIERPINSKI_SINCE = "1.0";

	public const string KHINCHIN_SINCE = "1.0";

	public const string FRANSEN_ROBINSON_SINCE = "1.0";

	public const string LANDAU_SINCE = "1.0";

	public const string PARABOLIC_SINCE = "1.0";

	public const string OMEGA_SINCE = "1.0";

	public const string MRB_SINCE = "1.0";

	public const string LI2_SINCE = "2.3";

	public const string GOMPERTZ_SINCE = "2.3";

	public const string LIGHT_SPEED_SINCE = "4.0";

	public const string GRAVITATIONAL_CONSTANT_SINCE = "4.0";

	public const string GRAVIT_ACC_EARTH_SINCE = "4.0";

	public const string PLANCK_CONSTANT_SINCE = "4.0";

	public const string PLANCK_CONSTANT_REDUCED_SINCE = "4.0";

	public const string PLANCK_LENGTH_SINCE = "4.0";

	public const string PLANCK_MASS_SINCE = "4.0";

	public const string PLANCK_TIME_SINCE = "4.0";

	public const string LIGHT_YEAR_SINCE = "4.0";

	public const string ASTRONOMICAL_UNIT_SINCE = "4.0";

	public const string PARSEC_SINCE = "4.0";

	public const string KILOPARSEC_SINCE = "4.0";

	public const string EARTH_RADIUS_EQUATORIAL_SINCE = "4.0";

	public const string EARTH_RADIUS_POLAR_SINCE = "4.0";

	public const string EARTH_RADIUS_MEAN_SINCE = "4.0";

	public const string EARTH_MASS_SINCE = "4.0";

	public const string EARTH_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string MOON_RADIUS_MEAN_SINCE = "4.0";

	public const string MOON_MASS_SINCE = "4.0";

	public const string MONN_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string SOLAR_RADIUS_SINCE = "4.0";

	public const string SOLAR_MASS_SINCE = "4.0";

	public const string MERCURY_RADIUS_MEAN_SINCE = "4.0";

	public const string MERCURY_MASS_SINCE = "4.0";

	public const string MERCURY_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string VENUS_RADIUS_MEAN_SINCE = "4.0";

	public const string VENUS_MASS_SINCE = "4.0";

	public const string VENUS_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string MARS_RADIUS_MEAN_SINCE = "4.0";

	public const string MARS_MASS_SINCE = "4.0";

	public const string MARS_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string JUPITER_RADIUS_MEAN_SINCE = "4.0";

	public const string JUPITER_MASS_SINCE = "4.0";

	public const string JUPITER_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string SATURN_RADIUS_MEAN_SINCE = "4.0";

	public const string SATURN_MASS_SINCE = "4.0";

	public const string SATURN_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string URANUS_RADIUS_MEAN_SINCE = "4.0";

	public const string URANUS_MASS_SINCE = "4.0";

	public const string URANUS_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string NEPTUNE_RADIUS_MEAN_SINCE = "4.0";

	public const string NEPTUNE_MASS_SINCE = "4.0";

	public const string NEPTUNE_SEMI_MAJOR_AXIS_SINCE = "4.0";

	public const string TRUE_SINCE = "4.1";

	public const string FALSE_SINCE = "4.1";

	public const string NPAR_SINCE = "4.2";

	public const string NAN_SINCE = "4.1";
}
