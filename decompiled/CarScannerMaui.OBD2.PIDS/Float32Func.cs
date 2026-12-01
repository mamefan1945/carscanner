using System;
using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class Float32Func : FunctionExtension
{
	private double A;

	private double B;

	private double C;

	private double D;

	public double calculate()
	{
		byte[] array = new byte[4]
		{
			(byte)A,
			(byte)B,
			(byte)C,
			(byte)D
		};
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToSingle(array, 0);
	}

	public FunctionExtension clone()
	{
		return new Float32Func();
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
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
