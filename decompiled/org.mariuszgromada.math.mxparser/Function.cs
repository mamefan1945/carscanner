using System;
using System.Collections.Generic;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public class Function : PrimitiveElement
{
	public const bool NO_SYNTAX_ERRORS = true;

	public const bool SYNTAX_ERROR_OR_STATUS_UNKNOWN = false;

	public const int NOT_FOUND = -1;

	public const int TYPE_ID = 103;

	public const string TYPE_DESC = "User defined function";

	public const int BODY_RUNTIME = 1;

	public const int BODY_EXTENDED = 2;

	private int functionBodyType;

	internal Expression functionExpression;

	private string functionName;

	private string description;

	internal bool isVariadic;

	private int parametersNumber;

	private FunctionExtension functionExtension;

	private FunctionExtensionVariadic functionExtensionVariadic;

	public Function(string functionName, string functionExpressionString, params PrimitiveElement[] elements)
		: base(103)
	{
		if (mXparser.regexMatch(functionName, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			this.functionName = functionName;
			functionExpression = new Expression(functionExpressionString, elements);
			functionExpression.setDescription(functionName);
			functionExpression.UDFExpression = true;
			isVariadic = false;
			parametersNumber = 0;
			description = "";
			functionBodyType = 1;
			addFunctions(this);
		}
		else
		{
			parametersNumber = 0;
			description = "";
			functionExpression = new Expression("");
			functionExpression.setSyntaxStatus(syntaxStatus: false, "[" + functionName + "]Invalid function name, pattern not matches: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*");
		}
	}

	public Function(string functionName, string functionExpressionString, params string[] argumentsNames)
		: base(103)
	{
		if (mXparser.regexMatch(functionName, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			this.functionName = functionName;
			functionExpression = new Expression(functionExpressionString);
			functionExpression.setDescription(functionName);
			functionExpression.UDFExpression = true;
			isVariadic = false;
			foreach (string argumentDefinitionString in argumentsNames)
			{
				functionExpression.addArguments(new Argument(argumentDefinitionString));
			}
			parametersNumber = argumentsNames.Length - countRecursiveArguments();
			description = "";
			functionBodyType = 1;
			addFunctions(this);
		}
		else
		{
			parametersNumber = 0;
			description = "";
			functionExpression = new Expression("");
			functionExpression.setSyntaxStatus(syntaxStatus: false, "[" + functionName + "]Invalid function name, pattern not matches: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*");
		}
	}

	public Function(string functionDefinitionString, params PrimitiveElement[] elements)
		: base(103)
	{
		parametersNumber = 0;
		if (mXparser.regexMatch(functionDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\(((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*,(\\s)*)*(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody = new HeadEqBody(functionDefinitionString);
			functionName = headEqBody.headTokens[0].tokenStr;
			functionExpression = new Expression(headEqBody.bodyStr, elements);
			functionExpression.setDescription(headEqBody.headStr);
			functionExpression.UDFExpression = true;
			isVariadic = false;
			if (headEqBody.headTokens.Count > 1)
			{
				for (int i = 1; i < headEqBody.headTokens.Count; i++)
				{
					Token token = headEqBody.headTokens[i];
					if (token.tokenTypeId != 20)
					{
						functionExpression.addArguments(new Argument(token.tokenStr));
					}
				}
			}
			parametersNumber = functionExpression.getArgumentsNumber() - countRecursiveArguments();
			description = "";
			functionBodyType = 1;
			addFunctions(this);
		}
		else if (mXparser.regexMatch(functionDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\((\\s)*\\.\\.\\.(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody2 = new HeadEqBody(functionDefinitionString);
			functionName = headEqBody2.headTokens[0].tokenStr;
			functionExpression = new Expression(headEqBody2.bodyStr, elements);
			functionExpression.setDescription(headEqBody2.headStr);
			functionExpression.UDFExpression = true;
			isVariadic = true;
			parametersNumber = -1;
			description = "";
			functionBodyType = 1;
			addFunctions(this);
		}
		else
		{
			functionExpression = new Expression();
			functionExpression.setDescription(functionDefinitionString);
			string text = "";
			text = text + "\n [" + functionDefinitionString + "] --> pattern not mathes: f(x1,...,xn) = ... reg exp: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\(((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*,(\\s)*)*(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*";
			functionExpression.setSyntaxStatus(syntaxStatus: false, text);
		}
	}

	public Function(string functionName, FunctionExtension functionExtension)
		: base(103)
	{
		if (mXparser.regexMatch(functionName, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			this.functionName = functionName;
			functionExpression = new Expression("{body-ext}");
			isVariadic = false;
			parametersNumber = functionExtension.getParametersNumber();
			description = "";
			this.functionExtension = functionExtension;
			functionBodyType = 2;
		}
		else
		{
			parametersNumber = 0;
			description = "";
			functionExpression = new Expression("");
			functionExpression.setSyntaxStatus(syntaxStatus: false, "[" + functionName + "]Invalid function name, pattern not matches: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*");
		}
	}

	public Function(string functionName, FunctionExtensionVariadic functionExtensionVariadic)
		: base(103)
	{
		if (mXparser.regexMatch(functionName, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			this.functionName = functionName;
			functionExpression = new Expression("{body-ext-var}");
			isVariadic = true;
			parametersNumber = -1;
			description = "";
			this.functionExtensionVariadic = functionExtensionVariadic;
			functionBodyType = 2;
		}
		else
		{
			parametersNumber = 0;
			description = "";
			functionExpression = new Expression("");
			functionExpression.setSyntaxStatus(syntaxStatus: false, "[" + functionName + "]Invalid function name, pattern not matches: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*");
		}
	}

	private Function(Function function)
		: base(103)
	{
		functionName = function.functionName;
		description = function.description;
		parametersNumber = function.parametersNumber;
		functionExpression = function.functionExpression.clone();
		functionBodyType = function.functionBodyType;
		isVariadic = function.isVariadic;
		if (functionBodyType == 2)
		{
			if (function.functionExtension != null)
			{
				functionExtension = function.functionExtension.clone();
			}
			if (function.functionExtensionVariadic != null)
			{
				functionExtensionVariadic = function.functionExtensionVariadic.clone();
			}
		}
	}

	public void setFunction(string functionDefinitionString, params PrimitiveElement[] elements)
	{
		parametersNumber = 0;
		if (mXparser.regexMatch(functionDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\(((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*,(\\s)*)*(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody = new HeadEqBody(functionDefinitionString);
			functionName = headEqBody.headTokens[0].tokenStr;
			functionExpression = new Expression(headEqBody.bodyStr, elements);
			functionExpression.setDescription(headEqBody.headStr);
			functionExpression.UDFExpression = true;
			isVariadic = false;
			if (headEqBody.headTokens.Count > 1)
			{
				for (int i = 1; i < headEqBody.headTokens.Count; i++)
				{
					Token token = headEqBody.headTokens[i];
					if (token.tokenTypeId != 20)
					{
						functionExpression.addArguments(new Argument(token.tokenStr));
					}
				}
			}
			parametersNumber = functionExpression.getArgumentsNumber() - countRecursiveArguments();
			description = "";
			functionBodyType = 1;
			addFunctions(this);
		}
		else if (mXparser.regexMatch(functionDefinitionString, "(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\((\\s)*\\.\\.\\.(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody2 = new HeadEqBody(functionDefinitionString);
			functionName = headEqBody2.headTokens[0].tokenStr;
			functionExpression = new Expression(headEqBody2.bodyStr, elements);
			functionExpression.setDescription(headEqBody2.headStr);
			functionExpression.UDFExpression = true;
			isVariadic = true;
			parametersNumber = -1;
			description = "";
			functionBodyType = 1;
			addFunctions(this);
		}
		else
		{
			functionExpression = new Expression();
			functionExpression.setDescription(functionDefinitionString);
			string text = "";
			text = text + "\n [" + functionDefinitionString + "] --> pattern not mathes: f(x1,...,xn) = ... reg exp: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*(\\s)*\\(((\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*,(\\s)*)*(\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*\\)(\\s)*=(\\s)*(.)+(\\s)*";
			functionExpression.setSyntaxStatus(syntaxStatus: false, text);
		}
	}

	public void setDescription(string description)
	{
		this.description = description;
	}

	public string getDescription()
	{
		return description;
	}

	public string getFunctionName()
	{
		return functionName;
	}

	public string getFunctionExpressionString()
	{
		return functionExpression.getExpressionString();
	}

	public void setFunctionName(string functionName)
	{
		if (mXparser.regexMatch(functionName, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
		{
			this.functionName = functionName;
			setExpressionModifiedFlags();
		}
		else
		{
			functionExpression.setSyntaxStatus(syntaxStatus: false, "[" + functionName + "]Invalid function name, pattern not matches: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*");
		}
	}

	public void setArgumentValue(int argumentIndex, double argumentValue)
	{
		if (!isVariadic)
		{
			if (functionBodyType == 1)
			{
				functionExpression.argumentsList[argumentIndex].argumentValue = argumentValue;
			}
			else if (!isVariadic)
			{
				functionExtension.setParameterValue(argumentIndex, argumentValue);
			}
		}
	}

	public int getFunctionBodyType()
	{
		return functionBodyType;
	}

	public bool checkSyntax()
	{
		bool result = true;
		if (functionBodyType != 2)
		{
			result = functionExpression.checkSyntax();
		}
		checkRecursiveMode();
		return result;
	}

	public string getErrorMessage()
	{
		return functionExpression.getErrorMessage();
	}

	internal Function clone()
	{
		return new Function(this);
	}

	public double calculate()
	{
		if (functionBodyType == 1)
		{
			return functionExpression.calculate();
		}
		if (!isVariadic)
		{
			return functionExtension.calculate();
		}
		List<double> uDFVariadicParamsAtRunTime = functionExpression.UDFVariadicParamsAtRunTime;
		if (uDFVariadicParamsAtRunTime != null)
		{
			int count = uDFVariadicParamsAtRunTime.Count;
			double[] array = new double[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = uDFVariadicParamsAtRunTime[i];
			}
			return functionExtensionVariadic.calculate(array);
		}
		return double.NaN;
	}

	public double calculate(params double[] parameters)
	{
		if (parameters.Length != 0)
		{
			functionExpression.UDFVariadicParamsAtRunTime = new List<double>();
			foreach (double item in parameters)
			{
				functionExpression.UDFVariadicParamsAtRunTime.Add(item);
			}
			if (isVariadic)
			{
				if (functionBodyType == 1)
				{
					return functionExpression.calculate();
				}
				return functionExtensionVariadic.calculate(parameters);
			}
			if (parameters.Length == getParametersNumber())
			{
				if (functionBodyType == 1)
				{
					for (int j = 0; j < parameters.Length; j++)
					{
						setArgumentValue(j, parameters[j]);
					}
					return functionExpression.calculate();
				}
				for (int k = 0; k < parameters.Length; k++)
				{
					functionExtension.setParameterValue(k, parameters[k]);
				}
				return functionExtension.calculate();
			}
			functionExpression.setSyntaxStatus(syntaxStatus: false, "[" + functionName + "] incorrect number of function parameters (expecting " + getParametersNumber() + ", provided " + parameters.Length + ")!");
			return double.NaN;
		}
		return double.NaN;
	}

	public double calculate(params Argument[] arguments)
	{
		if (arguments.Length != 0)
		{
			functionExpression.UDFVariadicParamsAtRunTime = new List<double>();
			double[] array = new double[arguments.Length];
			for (int i = 0; i < arguments.Length; i++)
			{
				double argumentValue = arguments[i].getArgumentValue();
				functionExpression.UDFVariadicParamsAtRunTime.Add(argumentValue);
				array[i] = argumentValue;
			}
			if (isVariadic)
			{
				if (functionBodyType == 1)
				{
					return functionExpression.calculate();
				}
				return functionExtensionVariadic.calculate(array);
			}
			if (arguments.Length == getParametersNumber())
			{
				if (functionBodyType == 1)
				{
					for (int j = 0; j < arguments.Length; j++)
					{
						setArgumentValue(j, arguments[j].getArgumentValue());
					}
					return functionExpression.calculate();
				}
				for (int k = 0; k < arguments.Length; k++)
				{
					functionExtension.setParameterValue(k, arguments[k].getArgumentValue());
				}
				return functionExtension.calculate();
			}
			functionExpression.setSyntaxStatus(syntaxStatus: false, "[" + functionName + "] incorrect number of function parameters (expecting " + getParametersNumber() + ", provided " + arguments.Length + ")!");
			return double.NaN;
		}
		return double.NaN;
	}

	public void addDefinitions(params PrimitiveElement[] elements)
	{
		if (functionBodyType == 1)
		{
			functionExpression.addDefinitions(elements);
		}
	}

	public void removeDefinitions(params PrimitiveElement[] elements)
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeDefinitions(elements);
		}
	}

	private int countRecursiveArguments()
	{
		int num = 0;
		if (functionBodyType == 1)
		{
			foreach (Argument arguments in functionExpression.argumentsList)
			{
				if (arguments.getArgumentType() == 3)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void addArguments(params Argument[] arguments)
	{
		if (functionBodyType == 1)
		{
			functionExpression.addArguments(arguments);
			parametersNumber = functionExpression.getArgumentsNumber() - countRecursiveArguments();
		}
	}

	public void defineArguments(params string[] argumentsNames)
	{
		if (functionBodyType == 1)
		{
			functionExpression.defineArguments(argumentsNames);
			parametersNumber = functionExpression.getArgumentsNumber() - countRecursiveArguments();
		}
	}

	public void defineArgument(string argumentName, double argumentValue)
	{
		if (functionBodyType == 1)
		{
			functionExpression.defineArgument(argumentName, argumentValue);
			parametersNumber = functionExpression.getArgumentsNumber() - countRecursiveArguments();
		}
	}

	public int getArgumentIndex(string argumentName)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getArgumentIndex(argumentName);
		}
		return -1;
	}

	public Argument getArgument(string argumentName)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getArgument(argumentName);
		}
		return null;
	}

	public Argument getArgument(int argumentIndex)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getArgument(argumentIndex);
		}
		return null;
	}

	public int getParametersNumber()
	{
		if (!isVariadic)
		{
			return parametersNumber;
		}
		if (functionExpression.UDFVariadicParamsAtRunTime != null)
		{
			return functionExpression.UDFVariadicParamsAtRunTime.Count;
		}
		return -1;
	}

	public void setParametersNumber(int parametersNumber)
	{
		if (functionBodyType == 1)
		{
			this.parametersNumber = parametersNumber;
			functionExpression.setExpressionModifiedFlag();
		}
	}

	public string getParameterName(int parameterIndex)
	{
		if (parameterIndex < 0)
		{
			return "";
		}
		if (parameterIndex >= parametersNumber)
		{
			return "";
		}
		if (functionBodyType == 1)
		{
			return getArgument(parameterIndex).getArgumentName();
		}
		if (functionBodyType == 2)
		{
			return functionExtension.getParameterName(parameterIndex);
		}
		return "";
	}

	public int getArgumentsNumber()
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getArgumentsNumber();
		}
		return 0;
	}

	public void removeArguments(params string[] argumentsNames)
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeArguments(argumentsNames);
			parametersNumber = functionExpression.getArgumentsNumber() - countRecursiveArguments();
		}
	}

	public void removeArguments(params Argument[] arguments)
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeArguments(arguments);
			parametersNumber = functionExpression.getArgumentsNumber() - countRecursiveArguments();
		}
	}

	public void removeAllArguments()
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeAllArguments();
			parametersNumber = 0;
		}
	}

	public void addConstants(params Constant[] constants)
	{
		if (functionBodyType == 1)
		{
			functionExpression.addConstants(constants);
		}
	}

	public void defineConstant(string constantName, double constantValue)
	{
		if (functionBodyType == 1)
		{
			functionExpression.defineConstant(constantName, constantValue);
		}
	}

	public int getConstantIndex(string constantName)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getConstantIndex(constantName);
		}
		return -1;
	}

	public Constant getConstant(string constantName)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getConstant(constantName);
		}
		return null;
	}

	public Constant getConstant(int constantIndex)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getConstant(constantIndex);
		}
		return null;
	}

	public int getConstantsNumber()
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getConstantsNumber();
		}
		return 0;
	}

	public void removeConstants(params string[] constantsNames)
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeConstants(constantsNames);
		}
	}

	public void removeConstants(params Constant[] constants)
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeConstants(constants);
		}
	}

	public void removeAllConstants()
	{
		functionExpression.removeAllConstants();
	}

	public void addFunctions(params Function[] functions)
	{
		if (functionBodyType == 1)
		{
			functionExpression.addFunctions(functions);
		}
	}

	public void defineFunction(string functionName, string functionExpressionString, params string[] argumentsNames)
	{
		if (functionBodyType == 1)
		{
			functionExpression.defineFunction(functionName, functionExpressionString, argumentsNames);
		}
	}

	public int getFunctionIndex(string functionName)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getFunctionIndex(functionName);
		}
		return -1;
	}

	public Function getFunction(string functionName)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getFunction(functionName);
		}
		return null;
	}

	public Function getFunction(int functionIndex)
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getFunction(functionIndex);
		}
		return null;
	}

	public int getFunctionsNumber()
	{
		if (functionBodyType == 1)
		{
			return functionExpression.getFunctionsNumber();
		}
		return 0;
	}

	public void removeFunctions(params string[] functionsNames)
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeFunctions(functionsNames);
		}
	}

	public void removeFunctions(params Function[] functions)
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeFunctions(functions);
		}
	}

	public void removeAllFunctions()
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeAllFunctions();
		}
	}

	public void setVerboseMode()
	{
		functionExpression.setVerboseMode();
	}

	public void setSilentMode()
	{
		functionExpression.setSilentMode();
	}

	public bool getVerboseMode()
	{
		return functionExpression.getVerboseMode();
	}

	internal void checkRecursiveMode()
	{
		if (functionBodyType != 1)
		{
			return;
		}
		List<Token> initialTokens = functionExpression.getInitialTokens();
		functionExpression.disableRecursiveMode();
		if (initialTokens == null)
		{
			return;
		}
		foreach (Token item in initialTokens)
		{
			if (item.tokenStr.Equals(functionName))
			{
				functionExpression.setRecursiveMode();
				break;
			}
		}
	}

	public bool getRecursiveMode()
	{
		return functionExpression.getRecursiveMode();
	}

	public double getComputingTime()
	{
		return functionExpression.getComputingTime();
	}

	internal void addRelatedExpression(Expression expression)
	{
		if (functionBodyType == 1)
		{
			functionExpression.addRelatedExpression(expression);
		}
	}

	internal void removeRelatedExpression(Expression expression)
	{
		if (functionBodyType == 1)
		{
			functionExpression.removeRelatedExpression(expression);
		}
	}

	internal void setExpressionModifiedFlags()
	{
		if (functionBodyType == 1)
		{
			functionExpression.setExpressionModifiedFlag();
		}
	}
}
