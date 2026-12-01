using System;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public interface FunctionExtension
{
	int getParametersNumber();

	void setParameterValue(int parameterIndex, double parameterValue);

	string getParameterName(int parameterIndex);

	double calculate();

	FunctionExtension clone();
}
