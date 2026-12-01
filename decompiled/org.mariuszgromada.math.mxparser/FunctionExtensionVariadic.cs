using System;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public interface FunctionExtensionVariadic
{
	double calculate(params double[] parameters);

	FunctionExtensionVariadic clone();
}
