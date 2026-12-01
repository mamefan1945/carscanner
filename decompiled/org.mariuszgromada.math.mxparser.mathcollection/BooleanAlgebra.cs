using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class BooleanAlgebra
{
	public const int FALSE = 0;

	public const int TRUE = 1;

	public const int NULL = 2;

	public const double F = 0.0;

	public const double T = 1.0;

	public const double N = double.NaN;

	public static readonly double[,] AND_TRUTH_TABLE = new double[3, 3]
	{
		{ 0.0, 0.0, 0.0 },
		{
			0.0,
			1.0,
			double.NaN
		},
		{
			0.0,
			double.NaN,
			double.NaN
		}
	};

	public static readonly double[,] NAND_TRUTH_TABLE = new double[3, 3]
	{
		{ 1.0, 1.0, 1.0 },
		{
			1.0,
			0.0,
			double.NaN
		},
		{
			1.0,
			double.NaN,
			double.NaN
		}
	};

	public static readonly double[,] OR_TRUTH_TABLE = new double[3, 3]
	{
		{
			0.0,
			1.0,
			double.NaN
		},
		{ 1.0, 1.0, 1.0 },
		{
			double.NaN,
			1.0,
			double.NaN
		}
	};

	public static readonly double[,] NOR_TRUTH_TABLE = new double[3, 3]
	{
		{
			1.0,
			0.0,
			double.NaN
		},
		{ 0.0, 0.0, 0.0 },
		{
			double.NaN,
			0.0,
			double.NaN
		}
	};

	public static readonly double[,] XOR_TRUTH_TABLE = new double[3, 3]
	{
		{
			0.0,
			1.0,
			double.NaN
		},
		{
			1.0,
			0.0,
			double.NaN
		},
		{
			double.NaN,
			double.NaN,
			double.NaN
		}
	};

	public static readonly double[,] XNOR_TRUTH_TABLE = new double[3, 3]
	{
		{
			1.0,
			0.0,
			double.NaN
		},
		{
			0.0,
			1.0,
			double.NaN
		},
		{
			double.NaN,
			double.NaN,
			double.NaN
		}
	};

	public static readonly double[,] IMP_TRUTH_TABLE = new double[3, 3]
	{
		{ 1.0, 1.0, 1.0 },
		{
			0.0,
			1.0,
			double.NaN
		},
		{
			double.NaN,
			1.0,
			double.NaN
		}
	};

	public static readonly double[,] CIMP_TRUTH_TABLE = new double[3, 3]
	{
		{
			1.0,
			0.0,
			double.NaN
		},
		{ 1.0, 1.0, 1.0 },
		{
			1.0,
			double.NaN,
			double.NaN
		}
	};

	public static readonly double[,] EQV_TRUTH_TABLE = new double[3, 3]
	{
		{
			1.0,
			0.0,
			double.NaN
		},
		{
			0.0,
			1.0,
			double.NaN
		},
		{
			double.NaN,
			double.NaN,
			double.NaN
		}
	};

	public static readonly double[,] NIMP_TRUTH_TABLE = new double[3, 3]
	{
		{ 0.0, 0.0, 0.0 },
		{
			1.0,
			0.0,
			double.NaN
		},
		{
			double.NaN,
			0.0,
			double.NaN
		}
	};

	public static readonly double[,] CNIMP_TRUTH_TABLE = new double[3, 3]
	{
		{
			0.0,
			1.0,
			double.NaN
		},
		{ 0.0, 0.0, 0.0 },
		{
			0.0,
			double.NaN,
			double.NaN
		}
	};

	public static readonly double[] NOT_TRUTH_TABLE = new double[3]
	{
		1.0,
		0.0,
		double.NaN
	};

	public static int double2IntBoolean(double a)
	{
		if (double.IsNaN(a))
		{
			return 2;
		}
		if (BinaryRelations.epsilonComparison)
		{
			if (MathFunctions.abs(a) > BinaryRelations.epsilon)
			{
				return 1;
			}
			return 0;
		}
		if (a != 0.0)
		{
			return 1;
		}
		return 0;
	}

	public static double and(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return AND_TRUTH_TABLE[num, num2];
	}

	public static double or(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return OR_TRUTH_TABLE[num, num2];
	}

	public static double xor(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return XOR_TRUTH_TABLE[num, num2];
	}

	public static double nand(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return NAND_TRUTH_TABLE[num, num2];
	}

	public static double nor(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return NOR_TRUTH_TABLE[num, num2];
	}

	public static double xnor(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return XNOR_TRUTH_TABLE[num, num2];
	}

	public static double imp(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return IMP_TRUTH_TABLE[num, num2];
	}

	public static double eqv(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return EQV_TRUTH_TABLE[num, num2];
	}

	public static double not(double a)
	{
		int num = double2IntBoolean(a);
		return NOT_TRUTH_TABLE[num];
	}

	public static double cimp(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return CIMP_TRUTH_TABLE[num, num2];
	}

	public static double nimp(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return NIMP_TRUTH_TABLE[num, num2];
	}

	public static double cnimp(double a, double b)
	{
		int num = double2IntBoolean(a);
		int num2 = double2IntBoolean(b);
		return CNIMP_TRUTH_TABLE[num, num2];
	}

	public static double andVariadic(params double[] values)
	{
		if (values == null)
		{
			return double.NaN;
		}
		if (values.Length == 0)
		{
			return double.NaN;
		}
		int num = 0;
		for (int num2 = 0; num2 < values.Length; num2++)
		{
			switch (double2IntBoolean(values[num2]))
			{
			case 0:
				return 0.0;
			case 1:
				num++;
				break;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		if (num == values.Length)
		{
			return 1.0;
		}
		return double.NaN;
	}

	public static double orVariadic(params double[] values)
	{
		if (values == null)
		{
			return double.NaN;
		}
		if (values.Length == 0)
		{
			return double.NaN;
		}
		int num = 0;
		for (int num2 = 0; num2 < values.Length; num2++)
		{
			switch (double2IntBoolean(values[num2]))
			{
			case 1:
				return 1.0;
			case 0:
				num++;
				break;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		if (num == values.Length)
		{
			return 0.0;
		}
		return double.NaN;
	}

	public static double xorVariadic(params double[] values)
	{
		if (values == null)
		{
			return double.NaN;
		}
		if (values.Length == 0)
		{
			return double.NaN;
		}
		int num = 0;
		for (int num2 = 0; num2 < values.Length; num2++)
		{
			int num3 = double2IntBoolean(values[num2]);
			if (num3 == 1)
			{
				num++;
				if (num > 1)
				{
					return 0.0;
				}
			}
			if (num3 == 2)
			{
				return double.NaN;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		if (num == 1)
		{
			return 1.0;
		}
		return 0.0;
	}
}
