using System;
using System.Collections.Generic;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public class RecursiveArgument : Argument
{
	public const int TYPE_ID_RECURSIVE = 102;

	public const string TYPE_DESC_RECURSIVE = "User defined recursive argument";

	private List<double> baseValues;

	private int recursiveCounter;

	private int startingIndex;

	public RecursiveArgument(string argumentName, string recursiveExpressionString, string indexName)
		: base(argumentName, recursiveExpressionString)
	{
		if (argumentName.Equals(getArgumentName()))
		{
			argumentType = 3;
			baseValues = new List<double>();
			n = new Argument(indexName);
			argumentExpression.addArguments(n);
			argumentExpression.addArguments(this);
			argumentExpression.setDescription(argumentName);
			recursiveCounter = -1;
		}
	}

	public RecursiveArgument(string argumentName, string recursiveExpressionString, Argument n, params PrimitiveElement[] elements)
		: base(argumentName, recursiveExpressionString)
	{
		if (argumentName.Equals(getArgumentName()))
		{
			argumentType = 3;
			baseValues = new List<double>();
			base.n = n;
			argumentExpression.addArguments(n);
			argumentExpression.addArguments(this);
			argumentExpression.addDefinitions(elements);
			argumentExpression.setDescription(argumentName);
			recursiveCounter = -1;
		}
	}

	public RecursiveArgument(string argumentDefinitionString, params PrimitiveElement[] elements)
		: base(argumentDefinitionString)
	{
		if (mXparser.regexMatch(argumentDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			argumentType = 3;
			baseValues = new List<double>();
			recursiveCounter = -1;
			argumentExpression.addArguments(n);
			argumentExpression.addArguments(this);
			argumentExpression.addDefinitions(elements);
			argumentExpression.setDescription(argumentDefinitionString);
		}
		else
		{
			argumentExpression = new Expression();
			argumentExpression.setSyntaxStatus(syntaxStatus: false, "[" + argumentDefinitionString + "] Invalid argument definition (patterns: f(n) = f(n-1) ...  ).");
		}
	}

	public void addBaseCase(int index, double value)
	{
		int count = baseValues.Count;
		if (index > count - 1)
		{
			for (int i = count; i < index; i++)
			{
				baseValues.Add(double.NaN);
			}
			baseValues.Add(value);
		}
		else
		{
			baseValues[index] = value;
		}
	}

	public void resetAllCases()
	{
		baseValues.Clear();
		recursiveCounter = -1;
	}

	public double getArgumentValue(double index)
	{
		if (recursiveCounter == -1)
		{
			startingIndex = (int)Math.Round(index);
		}
		int count = baseValues.Count;
		int num = (int)Math.Round(index);
		recursiveCounter++;
		if (recursiveCounter <= startingIndex && num <= startingIndex)
		{
			if (num >= 0 && num < count && !double.IsNaN(baseValues[num]))
			{
				recursiveCounter--;
				return baseValues[num];
			}
			if (num >= 0)
			{
				n.setArgumentValue(num);
				Expression expression = new Expression(argumentExpression.expressionString, argumentExpression.argumentsList, argumentExpression.functionsList, argumentExpression.constantsList, i: true, argumentExpression.UDFExpression, argumentExpression.UDFVariadicParamsAtRunTime);
				expression.setDescription(getArgumentName());
				if (getVerboseMode())
				{
					expression.setVerboseMode();
				}
				double num2 = expression.calculate();
				addBaseCase(num, num2);
				recursiveCounter--;
				return num2;
			}
			recursiveCounter--;
			return double.NaN;
		}
		recursiveCounter--;
		return double.NaN;
	}
}
