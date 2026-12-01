using System;
using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class Float64Func : FunctionExtension
{
	private double A;

	private double B;

	private double C;

	private double D;

	private double E;

	private double F;

	private double G;

	private double H;

	public double calculate()
	{
		byte[] array = new byte[8]
		{
			(byte)A,
			(byte)B,
			(byte)C,
			(byte)D,
			(byte)E,
			(byte)F,
			(byte)G,
			(byte)H
		};
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToDouble(array, 0);
	}

	public FunctionExtension clone()
	{
		return new Float64Func();
	}

	public int getParametersNumber()
	{
		return 4;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		switch (parameterIndex)
		{
		case 0:
			A = parameterValue;
			break;
		case 1:
			B = parameterValue;
			break;
		case 2:
			C = parameterValue;
			break;
		case 3:
			D = parameterValue;
			break;
		case 4:
			E = parameterValue;
			break;
		case 5:
			F = parameterValue;
			break;
		case 6:
			G = parameterValue;
			break;
		case 7:
			H = parameterValue;
			break;
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
