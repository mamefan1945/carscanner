using System;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public class Argument : PrimitiveElement
{
	public const bool NO_SYNTAX_ERRORS = true;

	public const bool SYNTAX_ERROR_OR_STATUS_UNKNOWN = false;

	public const double ARGUMENT_INITIAL_VALUE = double.NaN;

	public const int NOT_FOUND = -1;

	public const int FREE_ARGUMENT = 1;

	public const int DEPENDENT_ARGUMENT = 2;

	public const int RECURSIVE_ARGUMENT = 3;

	public const int TYPE_ID = 101;

	public const string TYPE_DESC = "User defined argument";

	private string description;

	internal Expression argumentExpression;

	private string argumentName;

	internal int argumentType;

	internal double argumentValue;

	protected Argument n;

	public Argument(string argumentDefinitionString, params PrimitiveElement[] elements)
		: base(101)
	{
		if (mXparser.regexMatch(argumentDefinitionString, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			argumentName = argumentDefinitionString;
			argumentValue = double.NaN;
			argumentType = 1;
			argumentExpression = new Expression(elements);
		}
		else if (mXparser.regexMatch(argumentDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody = new HeadEqBody(argumentDefinitionString);
			argumentName = headEqBody.headTokens[0].tokenStr;
			Expression expression = new Expression(headEqBody.bodyStr);
			double num = expression.calculate();
			if (expression.getSyntaxStatus() && num != double.NaN)
			{
				argumentExpression = new Expression();
				argumentValue = num;
				argumentType = 1;
			}
			else
			{
				argumentExpression = expression;
				addDefinitions(elements);
				argumentType = 2;
			}
		}
		else if (mXparser.regexMatch(argumentDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\(((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*,(\\s)*)*(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody2 = new HeadEqBody(argumentDefinitionString);
			argumentName = headEqBody2.headTokens[0].tokenStr;
			argumentExpression = new Expression(headEqBody2.bodyStr, elements);
			argumentExpression.setDescription(headEqBody2.headStr);
			argumentValue = double.NaN;
			argumentType = 2;
			n = new Argument(headEqBody2.headTokens[2].tokenStr);
		}
		else
		{
			argumentValue = double.NaN;
			argumentType = 1;
			argumentExpression = new Expression();
			argumentExpression.setSyntaxStatus(syntaxStatus: false, "[" + argumentDefinitionString + "] Invalid argument definition (patterns: 'x', 'x=5', 'x=5+3/2', 'x=2*y').");
		}
		setSilentMode();
		description = "";
	}

	public Argument(string argumentDefinitionString, bool forceDependent, params PrimitiveElement[] elements)
		: base(101)
	{
		if (mXparser.regexMatch(argumentDefinitionString, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			argumentName = argumentDefinitionString;
			argumentValue = double.NaN;
			argumentType = 1;
			argumentExpression = new Expression(elements);
		}
		else if (mXparser.regexMatch(argumentDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody = new HeadEqBody(argumentDefinitionString);
			argumentName = headEqBody.headTokens[0].tokenStr;
			Expression expression = new Expression(headEqBody.bodyStr);
			if (forceDependent)
			{
				argumentExpression = expression;
				addDefinitions(elements);
				argumentType = 2;
			}
			else
			{
				double num = expression.calculate();
				if (expression.getSyntaxStatus() && num != double.NaN)
				{
					argumentExpression = new Expression();
					argumentValue = num;
					argumentType = 1;
				}
				else
				{
					argumentExpression = expression;
					addDefinitions(elements);
					argumentType = 2;
				}
			}
		}
		else if (mXparser.regexMatch(argumentDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\(((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*,(\\s)*)*(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody2 = new HeadEqBody(argumentDefinitionString);
			argumentName = headEqBody2.headTokens[0].tokenStr;
			argumentExpression = new Expression(headEqBody2.bodyStr, elements);
			argumentExpression.setDescription(headEqBody2.headStr);
			argumentValue = double.NaN;
			argumentType = 2;
			n = new Argument(headEqBody2.headTokens[2].tokenStr);
		}
		else
		{
			argumentValue = double.NaN;
			argumentType = 1;
			argumentExpression = new Expression();
			argumentExpression.setSyntaxStatus(syntaxStatus: false, "[" + argumentDefinitionString + "] Invalid argument definition (patterns: 'x', 'x=5', 'x=5+3/2', 'x=2*y').");
		}
		setSilentMode();
		description = "";
	}

	public Argument(string argumentName, double argumentValue)
		: base(101)
	{
		argumentExpression = new Expression();
		if (mXparser.regexMatch(argumentName, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			this.argumentName = argumentName ?? "";
			this.argumentValue = argumentValue;
			argumentType = 1;
		}
		else
		{
			this.argumentValue = double.NaN;
			argumentExpression.setSyntaxStatus(syntaxStatus: false, "[" + argumentName + "] Invalid argument name, pattern not match: ([a-zA-Z_])+([a-zA-Z0-9_])*");
		}
		setSilentMode();
		description = "";
	}

	public Argument(string argumentName, string argumentExpressionString, params PrimitiveElement[] elements)
		: base(101)
	{
		if (mXparser.regexMatch(argumentName, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			this.argumentName = argumentName ?? "";
			argumentValue = double.NaN;
			argumentExpression = new Expression(argumentExpressionString, elements);
			argumentExpression.setDescription(argumentName);
			argumentType = 2;
		}
		else
		{
			argumentValue = double.NaN;
			argumentExpression = new Expression();
			argumentExpression.setSyntaxStatus(syntaxStatus: false, "[" + argumentName + "] Invalid argument name, pattern not match: ([a-zA-Z_])+([a-zA-Z0-9_])*");
		}
		setSilentMode();
		description = "";
	}

	public void setDescription(string description)
	{
		this.description = description;
	}

	public string getDescription()
	{
		return description;
	}

	public void setVerboseMode()
	{
		argumentExpression.setVerboseMode();
	}

	public void setSilentMode()
	{
		argumentExpression.setSilentMode();
	}

	public bool getVerboseMode()
	{
		return argumentExpression.getVerboseMode();
	}

	public bool getRecursiveMode()
	{
		return argumentExpression.getRecursiveMode();
	}

	public double getComputingTime()
	{
		return argumentExpression.getComputingTime();
	}

	public void setArgumentName(string argumentName)
	{
		if (mXparser.regexMatch(argumentName, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			this.argumentName = argumentName;
			setExpressionModifiedFlags();
		}
		else if (argumentExpression != null)
		{
			argumentExpression.setSyntaxStatus(syntaxStatus: false, "[" + argumentName + "] Invalid argument name, pattern not match: ([a-zA-Z_])+([a-zA-Z0-9_])*");
		}
	}

	public void setArgumentExpressionString(string argumentExpressionString)
	{
		argumentExpression.setExpressionString(argumentExpressionString);
		if (argumentType == 1)
		{
			argumentType = 2;
		}
	}

	public string getArgumentName()
	{
		return argumentName;
	}

	public string getArgumentExpressionString()
	{
		return argumentExpression.getExpressionString();
	}

	public int getArgumentType()
	{
		return argumentType;
	}

	public void setArgumentValue(double argumentValue)
	{
		if (argumentType == 2)
		{
			argumentType = 1;
			argumentExpression.setExpressionString("");
		}
		this.argumentValue = argumentValue;
	}

	public bool checkSyntax()
	{
		if (argumentType == 1)
		{
			return true;
		}
		return argumentExpression.checkSyntax();
	}

	public string getErrorMessage()
	{
		return argumentExpression.getErrorMessage();
	}

	public double getArgumentValue()
	{
		if (argumentType == 1)
		{
			return argumentValue;
		}
		return argumentExpression.calculate();
	}

	public void addDefinitions(params PrimitiveElement[] elements)
	{
		argumentExpression.addDefinitions(elements);
	}

	public void removeDefinitions(params PrimitiveElement[] elements)
	{
		argumentExpression.removeDefinitions(elements);
	}

	public void addArguments(params Argument[] arguments)
	{
		argumentExpression.addArguments(arguments);
	}

	public void defineArguments(params string[] argumentsNames)
	{
		argumentExpression.defineArguments(argumentsNames);
	}

	public void defineArgument(string argumentName, double argumentValue)
	{
		argumentExpression.defineArgument(argumentName, argumentValue);
	}

	public int getArgumentIndex(string argumentName)
	{
		return argumentExpression.getArgumentIndex(argumentName);
	}

	public Argument getArgument(string argumentName)
	{
		return argumentExpression.getArgument(argumentName);
	}

	public Argument getArgument(int argumentIndex)
	{
		return argumentExpression.getArgument(argumentIndex);
	}

	public int getArgumentsNumber()
	{
		return argumentExpression.getArgumentsNumber();
	}

	public void removeArguments(params string[] argumentsNames)
	{
		argumentExpression.removeArguments(argumentsNames);
	}

	public void removeArguments(params Argument[] arguments)
	{
		argumentExpression.removeArguments(arguments);
	}

	public void removeAllArguments()
	{
		argumentExpression.removeAllArguments();
	}

	public void addConstants(params Constant[] constants)
	{
		argumentExpression.addConstants(constants);
	}

	public void defineConstant(string constantName, double constantValue)
	{
		argumentExpression.defineConstant(constantName, constantValue);
	}

	public int getConstantIndex(string constantName)
	{
		return argumentExpression.getConstantIndex(constantName);
	}

	public Constant getConstant(string constantName)
	{
		return argumentExpression.getConstant(constantName);
	}

	public Constant getConstant(int constantIndex)
	{
		return argumentExpression.getConstant(constantIndex);
	}

	public int getConstantsNumber()
	{
		return argumentExpression.getConstantsNumber();
	}

	public void removeConstants(params string[] constantsNames)
	{
		argumentExpression.removeConstants(constantsNames);
	}

	public void removeConstants(params Constant[] constants)
	{
		argumentExpression.removeConstants(constants);
	}

	public void removeAllConstants()
	{
		argumentExpression.removeAllConstants();
	}

	public void addFunctions(params Function[] functions)
	{
		argumentExpression.addFunctions(functions);
	}

	public void defineFunction(string functionName, string functionExpressionString, params string[] argumentsNames)
	{
		argumentExpression.defineFunction(functionName, functionExpressionString, argumentsNames);
	}

	public int getFunctionIndex(string functionName)
	{
		return argumentExpression.getFunctionIndex(functionName);
	}

	public Function getFunction(string functionName)
	{
		return argumentExpression.getFunction(functionName);
	}

	public Function getFunction(int functionIndex)
	{
		return argumentExpression.getFunction(functionIndex);
	}

	public int getFunctionsNumber()
	{
		return argumentExpression.getFunctionsNumber();
	}

	public void removeFunctions(params string[] functionsNames)
	{
		argumentExpression.removeFunctions(functionsNames);
	}

	public void removeFunctions(params Function[] functions)
	{
		argumentExpression.removeFunctions(functions);
	}

	public void removeAllFunctions()
	{
		argumentExpression.removeAllFunctions();
	}

	internal void addRelatedExpression(Expression expression)
	{
		argumentExpression.addRelatedExpression(expression);
	}

	internal void removeRelatedExpression(Expression expression)
	{
		argumentExpression.removeRelatedExpression(expression);
	}

	internal void setExpressionModifiedFlags()
	{
		argumentExpression.setExpressionModifiedFlag();
	}

	public Argument clone()
	{
		return new Argument(argumentName)
		{
			argumentExpression = argumentExpression,
			argumentType = argumentType,
			argumentValue = argumentValue,
			description = description,
			n = n
		};
	}
}
