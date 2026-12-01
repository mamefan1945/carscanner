namespace org.mariuszgromada.math.mxparser.parsertokens;

public sealed class Unit
{
	public const int TYPE_ID = 12;

	public const string TYPE_DESC = "Unit";

	public const int PERC_ID = 1;

	public const int PROMIL_ID = 2;

	public const int YOTTA_ID = 101;

	public const int ZETTA_ID = 102;

	public const int EXA_ID = 103;

	public const int PETA_ID = 104;

	public const int TERA_ID = 105;

	public const int GIGA_ID = 106;

	public const int MEGA_ID = 107;

	public const int KILO_ID = 108;

	public const int HECTO_ID = 109;

	public const int DECA_ID = 110;

	public const int DECI_ID = 111;

	public const int CENTI_ID = 112;

	public const int MILLI_ID = 113;

	public const int MICRO_ID = 114;

	public const int NANO_ID = 115;

	public const int PICO_ID = 116;

	public const int FEMTO_ID = 117;

	public const int ATTO_ID = 118;

	public const int ZEPTO_ID = 119;

	public const int YOCTO_ID = 120;

	public const int METRE_ID = 201;

	public const int KILOMETRE_ID = 202;

	public const int CENTIMETRE_ID = 203;

	public const int MILLIMETRE_ID = 204;

	public const int INCH_ID = 205;

	public const int YARD_ID = 206;

	public const int FEET_ID = 207;

	public const int MILE_ID = 208;

	public const int NAUTICAL_MILE_ID = 209;

	public const int METRE2_ID = 301;

	public const int CENTIMETRE2_ID = 302;

	public const int MILLIMETRE2_ID = 303;

	public const int ARE_ID = 304;

	public const int HECTARE_ID = 305;

	public const int ACRE_ID = 306;

	public const int KILOMETRE2_ID = 307;

	public const int MILLIMETRE3_ID = 401;

	public const int CENTIMETRE3_ID = 402;

	public const int METRE3_ID = 403;

	public const int KILOMETRE3_ID = 404;

	public const int MILLILITRE_ID = 405;

	public const int LITRE_ID = 406;

	public const int GALLON_ID = 407;

	public const int PINT_ID = 408;

	public const int SECOND_ID = 501;

	public const int MILLISECOND_ID = 502;

	public const int MINUTE_ID = 503;

	public const int HOUR_ID = 504;

	public const int DAY_ID = 505;

	public const int WEEK_ID = 506;

	public const int JULIAN_YEAR_ID = 507;

	public const int KILOGRAM_ID = 508;

	public const int GRAM_ID = 509;

	public const int MILLIGRAM_ID = 510;

	public const int DECAGRAM_ID = 511;

	public const int TONNE_ID = 512;

	public const int OUNCE_ID = 513;

	public const int POUND_ID = 514;

	public const int BIT_ID = 601;

	public const int KILOBIT_ID = 602;

	public const int MEGABIT_ID = 603;

	public const int GIGABIT_ID = 604;

	public const int TERABIT_ID = 605;

	public const int PETABIT_ID = 606;

	public const int EXABIT_ID = 607;

	public const int ZETTABIT_ID = 608;

	public const int YOTTABIT_ID = 609;

	public const int BYTE_ID = 610;

	public const int KILOBYTE_ID = 611;

	public const int MEGABYTE_ID = 612;

	public const int GIGABYTE_ID = 613;

	public const int TERABYTE_ID = 614;

	public const int PETABYTE_ID = 615;

	public const int EXABYTE_ID = 616;

	public const int ZETTABYTE_ID = 617;

	public const int YOTTABYTE_ID = 618;

	public const int JOULE_ID = 701;

	public const int ELECTRONO_VOLT_ID = 702;

	public const int KILO_ELECTRONO_VOLT_ID = 703;

	public const int MEGA_ELECTRONO_VOLT_ID = 704;

	public const int GIGA_ELECTRONO_VOLT_ID = 705;

	public const int TERA_ELECTRONO_VOLT_ID = 706;

	public const int METRE_PER_SECOND_ID = 801;

	public const int KILOMETRE_PER_HOUR_ID = 802;

	public const int MILE_PER_HOUR_ID = 803;

	public const int KNOT_ID = 804;

	public const int METRE_PER_SECOND2_ID = 901;

	public const int KILOMETRE_PER_HOUR2_ID = 902;

	public const int MILE_PER_HOUR2_ID = 903;

	public const int RADIAN_ARC_ID = 1001;

	public const int DEGREE_ARC_ID = 1002;

	public const int MINUTE_ARC_ID = 1003;

	public const int SECOND_ARC_ID = 1004;

	public const string PERC_STR = "[%]";

	public const string PROMIL_STR = "[%%]";

	public const string YOTTA_STR = "[Y]";

	public const string YOTTA_SEPT_STR = "[sept]";

	public const string ZETTA_STR = "[Z]";

	public const string ZETTA_SEXT_STR = "[sext]";

	public const string EXA_STR = "[E]";

	public const string EXA_QUINT_STR = "[quint]";

	public const string PETA_STR = "[P]";

	public const string PETA_QUAD_STR = "[quad]";

	public const string TERA_STR = "[T]";

	public const string TERA_TRIL_STR = "[tril]";

	public const string GIGA_STR = "[G]";

	public const string GIGA_BIL_STR = "[bil]";

	public const string MEGA_STR = "[M]";

	public const string MEGA_MIL_STR = "[mil]";

	public const string KILO_STR = "[k]";

	public const string KILO_TH_STR = "[th]";

	public const string HECTO_STR = "[hecto]";

	public const string HECTO_HUND_STR = "[hund]";

	public const string DECA_STR = "[deca]";

	public const string DECA_TEN_STR = "[ten]";

	public const string DECI_STR = "[deci]";

	public const string CENTI_STR = "[centi]";

	public const string MILLI_STR = "[milli]";

	public const string MICRO_STR = "[mic]";

	public const string NANO_STR = "[n]";

	public const string PICO_STR = "[p]";

	public const string FEMTO_STR = "[f]";

	public const string ATTO_STR = "[a]";

	public const string ZEPTO_STR = "[z]";

	public const string YOCTO_STR = "[y]";

	public const string METRE_STR = "[m]";

	public const string KILOMETRE_STR = "[km]";

	public const string CENTIMETRE_STR = "[cm]";

	public const string MILLIMETRE_STR = "[mm]";

	public const string INCH_STR = "[inch]";

	public const string YARD_STR = "[yd]";

	public const string FEET_STR = "[ft]";

	public const string MILE_STR = "[mile]";

	public const string NAUTICAL_MILE_STR = "[nmi]";

	public const string METRE2_STR = "[m2]";

	public const string CENTIMETRE2_STR = "[cm2]";

	public const string MILLIMETRE2_STR = "[mm2]";

	public const string ARE_STR = "[are]";

	public const string HECTARE_STR = "[ha]";

	public const string ACRE_STR = "[acre]";

	public const string KILOMETRE2_STR = "[km2]";

	public const string MILLIMETRE3_STR = "[mm3]";

	public const string CENTIMETRE3_STR = "[cm3]";

	public const string METRE3_STR = "[m3]";

	public const string KILOMETRE3_STR = "[km3]";

	public const string MILLILITRE_STR = "[ml]";

	public const string LITRE_STR = "[l]";

	public const string GALLON_STR = "[gall]";

	public const string PINT_STR = "[pint]";

	public const string SECOND_STR = "[s]";

	public const string MILLISECOND_STR = "[ms]";

	public const string MINUTE_STR = "[min]";

	public const string HOUR_STR = "[h]";

	public const string DAY_STR = "[day]";

	public const string WEEK_STR = "[week]";

	public const string JULIAN_YEAR_STR = "[yearj]";

	public const string KILOGRAM_STR = "[kg]";

	public const string GRAM_STR = "[gr]";

	public const string MILLIGRAM_STR = "[mg]";

	public const string DECAGRAM_STR = "[dag]";

	public const string TONNE_STR = "[t]";

	public const string OUNCE_STR = "[oz]";

	public const string POUND_STR = "[lb]";

	public const string BIT_STR = "[b]";

	public const string KILOBIT_STR = "[kb]";

	public const string MEGABIT_STR = "[Mb]";

	public const string GIGABIT_STR = "[Gb]";

	public const string TERABIT_STR = "[Tb]";

	public const string PETABIT_STR = "[Pb]";

	public const string EXABIT_STR = "[Eb]";

	public const string ZETTABIT_STR = "[Zb]";

	public const string YOTTABIT_STR = "[Yb]";

	public const string BYTE_STR = "[B]";

	public const string KILOBYTE_STR = "[kB]";

	public const string MEGABYTE_STR = "[MB]";

	public const string GIGABYTE_STR = "[GB]";

	public const string TERABYTE_STR = "[TB]";

	public const string PETABYTE_STR = "[PB]";

	public const string EXABYTE_STR = "[EB]";

	public const string ZETTABYTE_STR = "[ZB]";

	public const string YOTTABYTE_STR = "[YB]";

	public const string JOULE_STR = "[J]";

	public const string ELECTRONO_VOLT_STR = "[eV]";

	public const string KILO_ELECTRONO_VOLT_STR = "[keV]";

	public const string MEGA_ELECTRONO_VOLT_STR = "[MeV]";

	public const string GIGA_ELECTRONO_VOLT_STR = "[GeV]";

	public const string TERA_ELECTRONO_VOLT_STR = "[TeV]";

	public const string METRE_PER_SECOND_STR = "[m/s]";

	public const string KILOMETRE_PER_HOUR_STR = "[km/h]";

	public const string MILE_PER_HOUR_STR = "[mi/h]";

	public const string KNOT_STR = "[knot]";

	public const string METRE_PER_SECOND2_STR = "[m/s2]";

	public const string KILOMETRE_PER_HOUR2_STR = "[km/h2]";

	public const string MILE_PER_HOUR2_STR = "[mi/h2]";

	public const string RADIAN_ARC_STR = "[rad]";

	public const string DEGREE_ARC_STR = "[deg]";

	public const string MINUTE_ARC_STR = "[']";

	public const string SECOND_ARC_STR = "['']";

	public const string PERC_SYN = "[%]";

	public const string PROMIL_SYN = "[%%]";

	public const string YOTTA_SYN = "[Y]";

	public const string YOTTA_SEPT_SYN = "[sept]";

	public const string ZETTA_SYN = "[Z]";

	public const string ZETTA_SEXT_SYN = "[sext]";

	public const string EXA_SYN = "[E]";

	public const string EXA_QUINT_SYN = "[quint]";

	public const string PETA_SYN = "[P]";

	public const string PETA_QUAD_SYN = "[quad]";

	public const string TERA_SYN = "[T]";

	public const string TERA_TRIL_SYN = "[tril]";

	public const string GIGA_SYN = "[G]";

	public const string GIGA_BIL_SYN = "[bil]";

	public const string MEGA_SYN = "[M]";

	public const string MEGA_MIL_SYN = "[mil]";

	public const string KILO_SYN = "[k]";

	public const string KILO_TH_SYN = "[th]";

	public const string HECTO_SYN = "[hecto]";

	public const string HECTO_HUND_SYN = "[hund]";

	public const string DECA_SYN = "[deca]";

	public const string DECA_TEN_SYN = "[ten]";

	public const string DECI_SYN = "[deci]";

	public const string CENTI_SYN = "[centi]";

	public const string MILLI_SYN = "[milli]";

	public const string MICRO_SYN = "[mic]";

	public const string NANO_SYN = "[n]";

	public const string PICO_SYN = "[p]";

	public const string FEMTO_SYN = "[f]";

	public const string ATTO_SYN = "[a]";

	public const string ZEPTO_SYN = "[z]";

	public const string YOCTO_SYN = "[y]";

	public const string METRE_SYN = "[m]";

	public const string KILOMETRE_SYN = "[km]";

	public const string CENTIMETRE_SYN = "[cm]";

	public const string MILLIMETRE_SYN = "[mm]";

	public const string INCH_SYN = "[inch]";

	public const string YARD_SYN = "[yd]";

	public const string FEET_SYN = "[ft]";

	public const string MILE_SYN = "[mile]";

	public const string NAUTICAL_MILE_SYN = "[nmi]";

	public const string METRE2_SYN = "[m2]";

	public const string CENTIMETRE2_SYN = "[cm2]";

	public const string MILLIMETRE2_SYN = "[mm2]";

	public const string ARE_SYN = "[are]";

	public const string HECTARE_SYN = "[ha]";

	public const string ACRE_SYN = "[acre]";

	public const string KILOMETRE2_SYN = "[km2]";

	public const string MILLIMETRE3_SYN = "[mm3]";

	public const string CENTIMETRE3_SYN = "[cm3]";

	public const string METRE3_SYN = "[m3]";

	public const string KILOMETRE3_SYN = "[km3]";

	public const string MILLILITRE_SYN = "[ml]";

	public const string LITRE_SYN = "[l]";

	public const string GALLON_SYN = "[gall]";

	public const string PINT_SYN = "[pint]";

	public const string SECOND_SYN = "[s]";

	public const string MILLISECOND_SYN = "[ms]";

	public const string MINUTE_SYN = "[min]";

	public const string HOUR_SYN = "[h]";

	public const string DAY_SYN = "[day]";

	public const string WEEK_SYN = "[week]";

	public const string JULIAN_YEAR_SYN = "[yearj]";

	public const string KILOGRAM_SYN = "[kg]";

	public const string GRAM_SYN = "[gr]";

	public const string MILLIGRAM_SYN = "[mg]";

	public const string DECAGRAM_SYN = "[dag]";

	public const string TONNE_SYN = "[t]";

	public const string OUNCE_SYN = "[oz]";

	public const string POUND_SYN = "[lb]";

	public const string BIT_SYN = "[b]";

	public const string KILOBIT_SYN = "[kb]";

	public const string MEGABIT_SYN = "[Mb]";

	public const string GIGABIT_SYN = "[Gb]";

	public const string TERABIT_SYN = "[Tb]";

	public const string PETABIT_SYN = "[Pb]";

	public const string EXABIT_SYN = "[Eb]";

	public const string ZETTABIT_SYN = "[Zb]";

	public const string YOTTABIT_SYN = "[Yb]";

	public const string BYTE_SYN = "[B]";

	public const string KILOBYTE_SYN = "[kB]";

	public const string MEGABYTE_SYN = "[MB]";

	public const string GIGABYTE_SYN = "[GB]";

	public const string TERABYTE_SYN = "[TB]";

	public const string PETABYTE_SYN = "[PB]";

	public const string EXABYTE_SYN = "[EB]";

	public const string ZETTABYTE_SYN = "[ZB]";

	public const string YOTTABYTE_SYN = "[YB]";

	public const string JOULE_SYN = "[J]";

	public const string ELECTRONO_VOLT_SYN = "[eV]";

	public const string KILO_ELECTRONO_VOLT_SYN = "[keV]";

	public const string MEGA_ELECTRONO_VOLT_SYN = "[MeV]";

	public const string GIGA_ELECTRONO_VOLT_SYN = "[GeV]";

	public const string TERA_ELECTRONO_VOLT_SYN = "[TeV]";

	public const string METRE_PER_SECOND_SYN = "[m/s]";

	public const string KILOMETRE_PER_HOUR_SYN = "[km/h]";

	public const string MILE_PER_HOUR_SYN = "[mi/h]";

	public const string KNOT_SYN = "[knot]";

	public const string METRE_PER_SECOND2_SYN = "[m/s2]";

	public const string KILOMETRE_PER_HOUR2_SYN = "[km/h2]";

	public const string MILE_PER_HOUR2_SYN = "[mi/h2]";

	public const string RADIAN_ARC_SYN = "[rad]";

	public const string DEGREE_ARC_SYN = "[deg]";

	public const string MINUTE_ARC_SYN = "[']";

	public const string SECOND_ARC_SYN = "['']";

	public const string PERC_DESC = "<Ratio, Fraction> Percentage = 0.01";

	public const string PROMIL_DESC = "<Ratio, Fraction> Promil, Per mille = 0.001";

	public const string YOTTA_DESC = "<Metric prefix> Septillion / Yotta = 10^24";

	public const string ZETTA_DESC = "<Metric prefix> Sextillion / Zetta = 10^21";

	public const string EXA_DESC = "<Metric prefix> Quintillion / Exa = 10^18";

	public const string PETA_DESC = "<Metric prefix> Quadrillion / Peta = 10^15";

	public const string TERA_DESC = "<Metric prefix> Trillion / Tera = 10^12";

	public const string GIGA_DESC = "<Metric prefix> Billion / Giga = 10^9";

	public const string MEGA_DESC = "<Metric prefix> Million / Mega = 10^6";

	public const string KILO_DESC = "<Metric prefix> Thousand / Kilo = 10^3";

	public const string HECTO_DESC = "<Metric prefix> Hundred / Hecto = 10^2";

	public const string DECA_DESC = "<Metric prefix> Ten / Deca = 10";

	public const string DECI_DESC = "<Metric prefix> Tenth / Deci = 0.1";

	public const string CENTI_DESC = "<Metric prefix> Hundredth / Centi = 0.01";

	public const string MILLI_DESC = "<Metric prefix> Thousandth / Milli = 0.001";

	public const string MICRO_DESC = "<Metric prefix> Millionth / Micro = 10^-6";

	public const string NANO_DESC = "<Metric prefix> Billionth / Nano = 10^-9";

	public const string PICO_DESC = "<Metric prefix> Trillionth / Pico = 10^-12";

	public const string FEMTO_DESC = "<Metric prefix> Quadrillionth / Femto = 10^-15";

	public const string ATTO_DESC = "<Metric prefix> Quintillionth / Atoo = 10^-18";

	public const string ZEPTO_DESC = "<Metric prefix> Sextillionth / Zepto = 10^-21";

	public const string YOCTO_DESC = "<Metric prefix> Septillionth / Yocto = 10^-24";

	public const string METRE_DESC = "<Unit of length> Metre / Meter (m=1)";

	public const string KILOMETRE_DESC = "<Unit of length> Kilometre / Kilometer (m=1)";

	public const string CENTIMETRE_DESC = "<Unit of length> Centimetre / Centimeter (m=1)";

	public const string MILLIMETRE_DESC = "<Unit of length> Millimetre / Millimeter (m=1)";

	public const string INCH_DESC = "<Unit of length> Inch (m=1)";

	public const string YARD_DESC = "<Unit of length> Yard (m=1)";

	public const string FEET_DESC = "<Unit of length> Feet (m=1)";

	public const string MILE_DESC = "<Unit of length> Mile (m=1)";

	public const string NAUTICAL_MILE_DESC = "<Unit of length> Nautical mile (m=1)";

	public const string METRE2_DESC = "<Unit of area> Square metre / Square meter (m=1)";

	public const string CENTIMETRE2_DESC = "<Unit of area> Square centimetre / Square centimeter (m=1)";

	public const string MILLIMETRE2_DESC = "<Unit of area> Square millimetre / Square millimeter (m=1)";

	public const string ARE_DESC = "<Unit of area> Are (m=1)";

	public const string HECTARE_DESC = "<Unit of area> Hectare (m=1)";

	public const string ACRE_DESC = "<Unit of area> Acre (m=1)";

	public const string KILOMETRE2_DESC = "<Unit of area> Square kilometre / Square kilometer (m=1)";

	public const string MILLIMETRE3_DESC = "<Unit of volume> Cubic millimetre / Cubic millimeter (m=1)";

	public const string CENTIMETRE3_DESC = "<Unit of volume> Cubic centimetre / Cubic centimeter (m=1)";

	public const string METRE3_DESC = "<Unit of volume> Cubic metre / Cubic meter (m=1)";

	public const string KILOMETRE3_DESC = "<Unit of volume> Cubic kilometre / Cubic kilometer (m=1)";

	public const string MILLILITRE_DESC = "<Unit of volume> Millilitre / Milliliter (m=1)";

	public const string LITRE_DESC = "<Unit of volume> Litre / Liter (m=1)";

	public const string GALLON_DESC = "<Unit of volume> Gallon (m=1)";

	public const string PINT_DESC = "<Unit of volume> Pint (m=1)";

	public const string SECOND_DESC = "<Unit of time> Second (s=1)";

	public const string MILLISECOND_DESC = "<Unit of time> Millisecond (s=1)";

	public const string MINUTE_DESC = "<Unit of time> Minute (s=1)";

	public const string HOUR_DESC = "<Unit of time> Hour (s=1)";

	public const string DAY_DESC = "<Unit of time> Day (s=1)";

	public const string WEEK_DESC = "<Unit of time> Week (s=1)";

	public const string JULIAN_YEAR_DESC = "<Unit of time> Julian year = 365.25 days (s=1)";

	public const string KILOGRAM_DESC = "<Unit of mass> Kilogram (kg=1)";

	public const string GRAM_DESC = "<Unit of mass> Gram (kg=1)";

	public const string MILLIGRAM_DESC = "<Unit of mass> Milligram (kg=1)";

	public const string DECAGRAM_DESC = "<Unit of mass> Decagram (kg=1)";

	public const string TONNE_DESC = "<Unit of mass> Tonne (kg=1)";

	public const string OUNCE_DESC = "<Unit of mass> Ounce (kg=1)";

	public const string POUND_DESC = "<Unit of mass> Pound (kg=1)";

	public const string BIT_DESC = "<Unit of information> Bit (bit=1)";

	public const string KILOBIT_DESC = "<Unit of information> Kilobit (bit=1)";

	public const string MEGABIT_DESC = "<Unit of information> Megabit (bit=1)";

	public const string GIGABIT_DESC = "<Unit of information> Gigabit (bit=1)";

	public const string TERABIT_DESC = "<Unit of information> Terabit (bit=1)";

	public const string PETABIT_DESC = "<Unit of information> Petabit (bit=1)";

	public const string EXABIT_DESC = "<Unit of information> Exabit (bit=1)";

	public const string ZETTABIT_DESC = "<Unit of information> Zettabit (bit=1)";

	public const string YOTTABIT_DESC = "<Unit of information> Yottabit (bit=1)";

	public const string BYTE_DESC = "<Unit of information> Byte (bit=1)";

	public const string KILOBYTE_DESC = "<Unit of information> Kilobyte (bit=1)";

	public const string MEGABYTE_DESC = "<Unit of information> Megabyte (bit=1)";

	public const string GIGABYTE_DESC = "<Unit of information> Gigabyte (bit=1)";

	public const string TERABYTE_DESC = "<Unit of information> Terabyte (bit=1)";

	public const string PETABYTE_DESC = "<Unit of information> Petabyte (bit=1)";

	public const string EXABYTE_DESC = "<Unit of information> Exabyte (bit=1)";

	public const string ZETTABYTE_DESC = "<Unit of information> Zettabyte (bit=1)";

	public const string YOTTABYTE_DESC = "<Unit of information> Yottabyte (bit=1)";

	public const string JOULE_DESC = "<Unit of energy> Joule (m=1, kg=1, s=1)";

	public const string ELECTRONO_VOLT_DESC = "<Unit of energy> Electronovolt (m=1, kg=1, s=1)";

	public const string KILO_ELECTRONO_VOLT_DESC = "<Unit of energy> Kiloelectronovolt (m=1, kg=1, s=1)";

	public const string MEGA_ELECTRONO_VOLT_DESC = "<Unit of energy> Megaelectronovolt (m=1, kg=1, s=1)";

	public const string GIGA_ELECTRONO_VOLT_DESC = "<Unit of energy> Gigaelectronovolt (m=1, kg=1, s=1)";

	public const string TERA_ELECTRONO_VOLT_DESC = "<Unit of energy> Teraelectronovolt (m=1, kg=1, s=1)";

	public const string METRE_PER_SECOND_DESC = "<Unit of speed> Metre / Meter per second (m=1, s=1)";

	public const string KILOMETRE_PER_HOUR_DESC = "<Unit of speed> Kilometre / Kilometer per hour (m=1, s=1)";

	public const string MILE_PER_HOUR_DESC = "<Unit of speed> Mile per hour (m=1, s=1)";

	public const string KNOT_DESC = "<Unit of speed> Knot (m=1, s=1)";

	public const string METRE_PER_SECOND2_DESC = "<Unit of acceleration> Metre / Meter per square second (m=1, s=1)";

	public const string KILOMETRE_PER_HOUR2_DESC = "<Unit of acceleration> Kilometre / Kilometer per square hour (m=1, s=1)";

	public const string MILE_PER_HOUR2_DESC = "<Unit of acceleration> Mile per square hour (m=1, s=1)";

	public const string RADIAN_ARC_DESC = "<Unit of angle> Radian (rad=1)";

	public const string DEGREE_ARC_DESC = "<Unit of angle> Degree of arc (rad=1)";

	public const string MINUTE_ARC_DESC = "<Unit of angle> Minute of arc (rad=1)";

	public const string SECOND_ARC_DESC = "<Unit of angle> Second of arc (rad=1)";

	public const string PERC_SINCE = "4.0";

	public const string PROMIL_SINCE = "4.0";

	public const string YOTTA_SINCE = "4.0";

	public const string YOTTA_SEPT_SINCE = "4.0";

	public const string ZETTA_SINCE = "4.0";

	public const string ZETTA_SEXT_SINCE = "4.0";

	public const string EXA_SINCE = "4.0";

	public const string EXA_QUINT_SINCE = "4.0";

	public const string PETA_SINCE = "4.0";

	public const string PETA_QUAD_SINCE = "4.0";

	public const string TERA_SINCE = "4.0";

	public const string TERA_TRIL_SINCE = "4.0";

	public const string GIGA_SINCE = "4.0";

	public const string GIGA_BIL_SINCE = "4.0";

	public const string MEGA_SINCE = "4.0";

	public const string MEGA_MIL_SINCE = "4.0";

	public const string KILO_SINCE = "4.0";

	public const string KILO_TH_SINCE = "4.0";

	public const string HECTO_SINCE = "4.0";

	public const string HECTO_HUND_SINCE = "4.0";

	public const string DECA_SINCE = "4.0";

	public const string DECA_TEN_SINCE = "4.0";

	public const string DECI_SINCE = "4.0";

	public const string CENTI_SINCE = "4.0";

	public const string MILLI_SINCE = "4.0";

	public const string MICRO_SINCE = "4.0";

	public const string NANO_SINCE = "4.0";

	public const string PICO_SINCE = "4.0";

	public const string FEMTO_SINCE = "4.0";

	public const string ATTO_SINCE = "4.0";

	public const string ZEPTO_SINCE = "4.0";

	public const string YOCTO_SINCE = "4.0";

	public const string METRE_SINCE = "4.0";

	public const string KILOMETRE_SINCE = "4.0";

	public const string CENTIMETRE_SINCE = "4.0";

	public const string MILLIMETRE_SINCE = "4.0";

	public const string INCH_SINCE = "4.0";

	public const string YARD_SINCE = "4.0";

	public const string FEET_SINCE = "4.0";

	public const string MILE_SINCE = "4.0";

	public const string NAUTICAL_MILE_SINCE = "4.0";

	public const string METRE2_SINCE = "4.0";

	public const string CENTIMETRE2_SINCE = "4.0";

	public const string MILLIMETRE2_SINCE = "4.0";

	public const string ARE_SINCE = "4.0";

	public const string HECTARE_SINCE = "4.0";

	public const string ACRE_SINCE = "4.0";

	public const string KILOMETRE2_SINCE = "4.0";

	public const string MILLIMETRE3_SINCE = "4.0";

	public const string CENTIMETRE3_SINCE = "4.0";

	public const string METRE3_SINCE = "4.0";

	public const string KILOMETRE3_SINCE = "4.0";

	public const string MILLILITRE_SINCE = "4.0";

	public const string LITRE_SINCE = "4.0";

	public const string GALLON_SINCE = "4.0";

	public const string PINT_SINCE = "4.0";

	public const string SECOND_SINCE = "4.0";

	public const string MILLISECOND_SINCE = "4.0";

	public const string MINUTE_SINCE = "4.0";

	public const string HOUR_SINCE = "4.0";

	public const string DAY_SINCE = "4.0";

	public const string WEEK_SINCE = "4.0";

	public const string JULIAN_YEAR_SINCE = "4.0";

	public const string KILOGRAM_SINCE = "4.0";

	public const string GRAM_SINCE = "4.0";

	public const string MILLIGRAM_SINCE = "4.0";

	public const string DECAGRAM_SINCE = "4.0";

	public const string TONNE_SINCE = "4.0";

	public const string OUNCE_SINCE = "4.0";

	public const string POUND_SINCE = "4.0";

	public const string BIT_SINCE = "4.0";

	public const string KILOBIT_SINCE = "4.0";

	public const string MEGABIT_SINCE = "4.0";

	public const string GIGABIT_SINCE = "4.0";

	public const string TERABIT_SINCE = "4.0";

	public const string PETABIT_SINCE = "4.0";

	public const string EXABIT_SINCE = "4.0";

	public const string ZETTABIT_SINCE = "4.0";

	public const string YOTTABIT_SINCE = "4.0";

	public const string BYTE_SINCE = "4.0";

	public const string KILOBYTE_SINCE = "4.0";

	public const string MEGABYTE_SINCE = "4.0";

	public const string GIGABYTE_SINCE = "4.0";

	public const string TERABYTE_SINCE = "4.0";

	public const string PETABYTE_SINCE = "4.0";

	public const string EXABYTE_SINCE = "4.0";

	public const string ZETTABYTE_SINCE = "4.0";

	public const string YOTTABYTE_SINCE = "4.0";

	public const string JOULE_SINCE = "4.0";

	public const string ELECTRONO_VOLT_SINCE = "4.0";

	public const string KILO_ELECTRONO_VOLT_SINCE = "4.0";

	public const string MEGA_ELECTRONO_VOLT_SINCE = "4.0";

	public const string GIGA_ELECTRONO_VOLT_SINCE = "4.0";

	public const string TERA_ELECTRONO_VOLT_SINCE = "4.0";

	public const string METRE_PER_SECOND_SINCE = "4.0";

	public const string KILOMETRE_PER_HOUR_SINCE = "4.0";

	public const string MILE_PER_HOUR_SINCE = "4.0";

	public const string KNOT_SINCE = "4.0";

	public const string METRE_PER_SECOND2_SINCE = "4.0";

	public const string KILOMETRE_PER_HOUR2_SINCE = "4.0";

	public const string MILE_PER_HOUR2_SINCE = "4.0";

	public const string RADIAN_ARC_SINCE = "4.0";

	public const string DEGREE_ARC_SINCE = "4.0";

	public const string MINUTE_ARC_SINCE = "4.0";

	public const string SECOND_ARC_SINCE = "4.0";
}
