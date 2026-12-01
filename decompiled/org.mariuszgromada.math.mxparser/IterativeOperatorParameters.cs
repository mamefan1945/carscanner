using System.Collections.Generic;

namespace org.mariuszgromada.math.mxparser;

internal class IterativeOperatorParameters
{
	internal FunctionParameter indexParam;

	internal FunctionParameter fromParam;

	internal FunctionParameter toParam;

	internal FunctionParameter funParam;

	internal FunctionParameter deltaParam;

	internal Expression fromExp;

	internal Expression toExp;

	internal Expression funExp;

	internal Expression deltaExp;

	internal double from;

	internal double to;

	internal double delta;

	internal bool withDelta;

	internal IterativeOperatorParameters(List<FunctionParameter> functionParameters)
	{
		indexParam = functionParameters[0];
		fromParam = functionParameters[1];
		toParam = functionParameters[2];
		funParam = functionParameters[3];
		deltaParam = null;
		withDelta = false;
		if (functionParameters.Count == 5)
		{
			deltaParam = functionParameters[4];
			withDelta = true;
		}
	}
}
